## Rule #11 — red-green

Step 3 of Rule #11 in `specrig.md`, for redgreen mode and the second half of auto mode.
`dotnet run --project ../../src/Specrig.Tool -- agents` writes this file with `Specrig.Tool` 0.5.1, and an edit here is lost on the next run.

### 3. Red-green

The specification is **frozen** at approval. Red-green has two halves in one
order: bind the cases and run them red, then change production code until they
are green.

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
- `harness.<Neighbour>.Fail(method, code, reason)` — it refusing, the reason in
  the rich status's `ErrorInfo`;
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
never in the harness.** The harness is suite-wide and the platform's; putting a
case's decision there hides it from the reviewer.

**A field or type a step reads is shape, and the first production code you
write.** Add it empty, with no behaviour behind it, so the suite builds and the
case fails on the value rather than on the compiler. A shape another service
reads is a contract, and it is not yours: that is a return to spec mode.

**The red half is done when every case is red for its own reason.** A case red
because a step reads no column, or a suite that does not compile, is not that.
**No behaviour before that run** — it is the one moment every case is seen to
fail, and code written earlier takes it away.

#### Green

The loop changes production code. The cases stay as approved, and **a step
changed after the red run is named at hand-over**, with which cases were red and
which green before the change and after it.

Never reach green by weakening an assertion, widening a matcher, deleting a case
or relaxing a fixture. If the test cannot go green without touching the
specification, stop — that is the next section, not a licence.

**A case that was never red has not been shown to fail,** and the red count above
cannot notice it. That is a case whose fix landed with it — a value moved into
configuration, a condition widened — and every case rewritten with no defect behind it.
The proof is a change to the code, put in for one run and taken out again: the old
value back, each implementation the delta list names, then whatever breaks the rule of
a case not yet seen to fail, until every case has been. Exactly that case fails, for
its own reason. Say at the gate that you will and afterwards that you did, and name at
hand-over an implementation no case catches.

**Every production file in the diff is named by a case that went red.** Walk the diff
file by file at hand-over and say which case failed on it. A file with no answer is
either unnecessary or a behaviour change nothing pins.

**Hand over what each `Then` this task bound or changed asserts:** what it reads
from the step's text or table, and what it compares it with — the answer, a
read-back through the repository, a request that reached a neighbour. A `Then` that
reads less than its text says — the status and not the body, two columns of three —
passes on less than was approved.

**A step can be the thing that is wrong.** A failure not on the expected list is as
likely to be a step that does not send what the case says — a column not read, a value
formatted the wrong way — as a defect in the service. Read the failure before believing
it: a step defect that survives makes the case green while it tests nothing.

### Changing an approved specification

Only through the human who approved it, whatever the reason. **Never on your own
judgement.** Two triggers:

- an **internal logical conflict**: two approved cases cannot both hold. State
  the conflict and stop.
- an **external constraint**: the case needs data this service does not own, or
  an ordering the transport does not guarantee. State the constraint and stop.

The human decides what changes — the specification, the scope, or the design.
