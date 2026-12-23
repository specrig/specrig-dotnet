## Rule #11 — red-green

Step 3 of Rule #11 in `specrig.md`, for redgreen mode and the second half of auto mode.
`dotnet run --project ../../src/Specrig.Tool -- agents` writes this file with `Specrig.Tool` 0.6.1, and an edit here is lost on the next run.

### 3. Red-green

The specification is **frozen** at approval. Bind the cases and run them red, then change
production code until they are green.

**Bind at the service's edge, as its callers do.** A step sends a request through
`harness.Http` or `harness.Grpc<TClient>()`, delivers an event through
`harness.Bus.Deliver`, runs a job with `harness.Run<TJob>()` or a command with
`harness.Command(...)`. A `Given` writes fixtures through the container's own
repositories in `harness.Scope()`; a `Then` reads back through them, not out of
the answer.

**The harness** is specrig, set up by `tests/internal/Harness.cs`. Steps receive
it, with a property for each neighbour `Harness.cs` names. One over HTTP takes:

- `harness.<Neighbour>.Reply(method, path, status, body, headers)` — what it
  answers; a segment in braces, `/orders/{id}`, takes any value here and in every
  call below, and the exact path wins;
- `harness.<Neighbour>.ReplyTo(method, path, query, status, body)` — the same,
  for a request whose query has these values;
- `harness.<Neighbour>.ReplyWith(method, path, answer)` — the answer worked out
  from each request, `(status, body)`;
- `harness.<Neighbour>.TimeOut(method, path)` — it not answering in time, until
  `harness.<Neighbour>.Heal()`;
- `harness.<Neighbour>.Requests(method, path)` — what reached it, for a `Then`.

One over gRPC takes:

- `harness.<Neighbour>.Reply(method, answer)` — what it answers, the method named
  `Method`, or `Service.Method` where two of its services share the name;
- `harness.<Neighbour>.Fail(method, code, reason, message)` — it refusing:
  `reason` is the code it puts in the rich status's `ErrorInfo`, which names
  the refusal in the record, and `message` the text it sends beside it;
- `harness.<Neighbour>.Requests<TRequest>(method)` — what reached it, for a
  `Then`.

A call to a neighbour no step answered fails the test, and so does a request to
an origin `Harness.cs` does not name. An HTTP neighbour `Harness.cs` names a
contract for is held to it: every answer a step declares, and every body the
service sends, is checked against it, and a route, a status or a body the
contract does not have fails the test; one without is checked by nothing but the
cases. A gRPC neighbour's contract is its services' descriptors: a method they
do not have, or an answer of a type the method does not return, fails the test.

**An outage is not a replacement.** `harness.<Resource>.FailWith()` takes the
database, the cache or the bus away until the next case. A write that fails
halfway is not an outage: `harness.<Database>.Refuse(table)` makes one table
refuse writes, `RefuseAfter(table, rows)` lets that many rows through first, and
reads keep working, so a `Then` can check what the failed write left;
`RefuseCommit(table)`, on Postgres, fails only the commit. `Heal()` is the
database coming back: it ends the fault and every refusal and keeps the rows.

**What may be stood in for is given, not chosen.** `tests/internal/` is
read-only. A case that needs another neighbour, or an answer the stand-in cannot
give, is a stop: name the neighbour or the behaviour, and the assertion it would
carry.

**The boot test comes before any case.** `tests/internal/Boot.cs` boots the
service on an empty cut and asserts nothing about behaviour; one run of it tells
you what the harness is missing instead of an hour inside a half-written suite.

**Time.** Set fixture dates relative to today — most cases need no clock. A case
that needs a fixed date sets it in its own `Given` with `harness.Clock`.

**A value one case depends on — a setting included — is set by that case's step,
never in the harness.**

**A field or type a step reads is shape, and the first production code you
write.** Add it empty, so the case fails on the value, not on the compiler. A shape
another service reads is a contract: that is a return to spec mode.

**The red half is done when every case is red for its own reason** — not because a step
reads no column or the suite does not compile. **No behaviour before that run:** it is the
one moment every case is seen to fail.

#### Green

The cases stay as approved, as the hand-over says, and **a step changed after the red
run is named there**, with which cases were red and which green before the change and
after it.

Never reach green by weakening an assertion, widening a matcher, deleting a case
or relaxing a fixture. If a case cannot go green without touching the
specification, stop: see the next section.

**A case that was never red has not been shown to fail** — one whose fix landed with it,
and every case rewritten with no defect behind it. Show it on a broken copy of a file,
outside the repository: `specrig-cells --swap <file>=<copy> . -- <its feature's cases>` runs
that command with the copy in place of the file and changes nothing. Break it by the old
value, by each implementation the delta list names, then by whatever breaks the rule of a
case not yet seen to fail, until every case has been: exactly that case fails, for its own
reason. Say at hand-over that you did, and name there an implementation no case catches.

**Every production file in the diff is named by a case that went red.** Say at hand-over,
file by file, which case failed on it. Then ask it of the conditions, once the suite is
green: `specrig-cells --breaks --since <the target branch> --first "<the feature's cases>"
. -- <the whole suite>`, both stopping at a failure, makes each one in the diff always true
and always false and names those no case noticed. Such a condition, like a file with no
answer, does more than was approved, lacks its case, or changes nothing anyone outside can
see. Take the first out, and stop and ask about the others, or about the time where breaks
are left.

**An app is asked what it does without a field its backends need not send,** where the diff
changes what it calls or shows: `specrig-cells --bare . -- <the whole suite>`, which must not
stop at a failure, names each field the page breaks without. Where the backend can leave the
field out, or you cannot tell, the specification lacks a case: stop and ask what the page
shows then. Where it never does, say in the hand-over that its contract is looser than it is.

**Hand over what each `Then` this task bound or changed asserts:** what it reads
from the step's text or table, and what it compares it with — the answer, a
read-back through the repository, a request that reached a neighbour. A `Then` that
reads less than its text says passes on less than was approved.

**A step can be the thing that is wrong.** Read a failure not on the expected list before
believing it: a column not read or a value formatted the wrong way is as likely as a
defect in the service, and makes the case green while it tests nothing.

### Changing an approved specification

Only through the human who approved it. **Never on your own judgement.** At either of
two triggers you state it and stop:

- an **internal logical conflict**: two approved cases cannot both hold;
- an **external constraint**: the case needs data this service does not own, or
  an ordering the transport does not guarantee.

The human decides what changes — the specification, the scope, or the design.
