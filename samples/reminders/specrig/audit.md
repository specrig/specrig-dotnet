## Auditing a specification

What to do when the human asks for an audit of this service's cases, or for a review
of a feature for completeness. `dotnet run --project ../../src/Specrig.Tool -- agents` writes this file with `Specrig.Tool` 0.5.3, and an
edit here is lost on the next run.

The audit reads and runs; it edits nothing, in any mode. Applying a proposal is spec
mode, and the human switches to it. How a case is written is `specrig/spec.md`; this
file is the order of the work and the shape of the report.

There are two jobs. An **audit** of the cases written is "Read", "Look for" and
"Report". A **completeness review** of a feature is "What nobody wrote" and "Report",
on a draft before its cold read or on a feature approved long ago. Asked for the whole
service, do the audit and offer the review.

### Read

- Every case, whole: `.feature` files in `tests/feature/`.
- The steps' bindings: what each step really sends, and what each `Then` compares.
  A fold is judged by what the steps do, not by how their text reads — a filter on an
  empty value is not the absence of a filter.
- Run the suite once, so the report starts from a known state.

### Look for

1. **Duplicates** — the same setup, trigger and expectation under two titles.
2. **Folds** — point cases that are one rule: the same setup, a trigger or an
   expectation that differs in one cell, and the case stays one sentence. A whole step
   is never the cell, and a setup that differs per row is not a fold.
3. **The rows a fold reveals** — once the rule is a table, the operations or inputs it
   has no row for. These are the gaps worth most.
4. **Cases that claim more than they check** — a title or a description promising
   what no `Then` asserts. Where reading does not settle it, break the code that keeps
   the promise in a copy outside the repository and run the suite there: green means
   no case checks it.
5. **Re-assertion** — a `Then` repeating a rule that has its own case.
6. **Prose against the code and the run** — what a description claims must be what
   the service really does, what a raw error turns into on the wire included.
7. **Reading with the comments closed**, against "Writing the cases": a complication
   with no plain case checked before it, a `When` that declares a state or only reads,
   a title with an idiom or a promise wider than its rows, an unnamed row, a column
   that decides nothing, a comment the case cannot be understood without.
8. **Leave alone** — parallel cases on different contracts, and families whose rows
   would differ in setup.

A gap closes as a row or a column of an existing case first, while that case stays
one sentence with other values; otherwise it is a new case.

### What nobody wrote

Requirements describe the path where everything works. The review brings the
situations they leave out, as questions and never as cases.

**First the facts no case states**, from the section of `AGENTS.md` about this
service: what kind of caller it has — its own backends, a browser, anyone — what data
passes through it and whose, what stays inside the perimeter, what never changes once
made. Ask the owner for the missing ones in one message before any reader starts, and
quote the lines you would add. `AGENTS.md` is the platform owner's.

**Then the model and its cells**, as "Completing the requirements" in
`specrig/spec.md` says, from the feature's model in `tests/cells/`. Where it has
none, build one from the requirements and the cases, propose it for
`tests/cells/`, and run `specrig-cells` on it.

**Then four readers, a fresh session or a subagent each, in parallel.** Three get those
facts, the requirements or the draft, and the service's other cases, and not the code:
it would answer for them. A service of up to three features gets one set of readers
for all of them. In a service with no people in front of it, the user is whatever
calls it.

- **A user in a hurry**, for whom every obstacle is a chance to leave: a step that
  could be dropped, a thing asked twice, a refusal that could have come earlier or not
  at all, progress lost after a double press, a reload or a pause, a dead end with no
  next step.
- **Someone after other people's data or the infrastructure**: another's id, an answer
  or a refusal that reveals what exists, input that travels on into a query, a
  template, a link or a file, a repeated or forged request, a limit or an order of
  actions turned to gain.
- **A first real customer**, who meets what nobody thought about rather than odd
  values of what is written: they list what the feature touches — people, states,
  moments, neighbouring features — mark what no case mentions, and ask the plain
  question there.
- **A reader of the code**, where it exists, given the cases and the code: behaviour
  the code has and no case pins — a branch, a cache, a fallback, a value it accepts
  that the cases never send, an answer from a neighbour it does not expect.

Each returns situations: what happened, who did what to get there, what goes wrong and
for whom, and where the cases are silent or the case that makes them so.

**Then one more reader argues against the list.** It merges repeats, keeping which
readers found each, and may drop a situation for one of two reasons, with the case or
the fact quoted: it already answers the situation, or makes it impossible. "It cannot
happen" with neither named keeps the situation on the list. A case is no answer to a
complaint about that case. One that belongs to another feature is dropped only if that
feature has a case for it.

**Then the estimate**, from the two readers whose lists overlap most — the reader of the
code and the first real customer, where there is code: with A and B found and C found
by both, about A·B/C situations in all. When that leaves more than two unfound, or C is
none, a second set of readers reads once more; there is no third.

When a defect found later was missed here, name in the report the question that would
have found it: it belongs among the cells of "Completing the requirements", not in a
new reader.

### Report

In the language of the cases' descriptions. Each proposal names its file and line and
carries one of three costs, so the human sees before approving whether production
code will move:

- **form** — no behaviour changes; the steps may need rebinding;
- **green addition** — a new row the service already satisfies;
- **red addition** — new behaviour; production code changes, and the expected answer
  is the owner's decision, asked as a question.

A cost that cannot be known without binding a step is said so, not guessed. Group the
report: merge, narrow, under-asserting, prose that is wrong, leave alone, gaps. End by
asking which to apply, then stop.

A completeness review reports instead: at most seven questions, the likeliest and
costliest for the user first, each with the possible answers and the one you
recommend; the other open situations, a line each; what was dropped, each with the
case or the fact that answers it; and the estimate of what is left. The owner decides
which become cases, which are out of scope and which are nothing. Then stop.

A green addition that would settle an open situation is not offered as ready to apply:
it names that situation and waits for the owner's answer.
