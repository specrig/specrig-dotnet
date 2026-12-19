## Rule #11 — red-green

Step 3 of Rule #11 in `specrig.md`, for redgreen mode and the second half of auto mode.
{{writer}} writes this file with {{version}}, and an edit here is lost on the next run.

### 3. Red-green

The specification is **frozen** at approval. Red-green has two halves in one
order: bind the cases and run them red, then change production code until they
are green.

{{binding}}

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
formatted the wrong way — as a defect in the {{what}}. Read the failure before believing
it: a step defect that survives makes the case green while it tests nothing.

### Changing an approved specification

Only through the human who approved it, whatever the reason. **Never on your own
judgement.** Two triggers:

- an **internal logical conflict**: two approved cases cannot both hold. State
  the conflict and stop.
- an **external constraint**: the case needs data this {{what}} does not own, or
  an ordering the transport does not guarantee. State the constraint and stop.

The human decides what changes — the specification, the scope, or the design.
