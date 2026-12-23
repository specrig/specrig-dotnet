## Auditing a specification

`dotnet run --project ../../src/Specrig.Tool -- agents` writes this file with `Specrig.Tool` 0.6.0, and an edit here is lost on the next run.

When the human asks for an **audit** of the cases written, do "Read", "Look for" and
"Report"; for a **completeness review** of a feature, a draft before its cold read or one
approved long ago, "What nobody wrote" and "Report". Asked for the whole service, do the
audit and offer the review.

The audit reads and runs; it edits nothing. Applying a proposal is spec mode.

### Read

- "Completing the requirements" and "Writing the cases" in `specrig/spec.md`.
- Every case, whole: `.feature` files in `tests/feature/`.
- The steps' bindings: what each step really sends, and what each `Then` compares.
  A fold is judged by what the steps do, not by how their text reads — a filter on an
  empty value is not the absence of a filter.
- Run the suite once, so the report starts from a known state.

### Look for

1. **Duplicates** — the same setup, trigger and expectation under two titles.
2. **Folds** — point cases that are one outline.
3. **The rows a fold reveals** — once the rule is a table, the operations or inputs it
   has no row for. These are the gaps worth most.
4. **Cases that claim more than they check** — a title or a description promising
   what no `Then` asserts. Where reading does not settle it, break the code that keeps
   the promise with `specrig-cells --swap`, as Green in `specrig/redgreen.md` says.
5. **Prose against the code and the run** — what a description claims must be what
   the service really does, what a raw error turns into on the wire included.
6. **Answers no neighbour gives** — a refusal under `never_given` in the system's index
   where this service is the sender: the case is wrong, or the neighbour lacks one.
7. **What "Writing the cases" asks for and a case does not keep**, read with the comments
   closed.
8. **Leave alone** — parallel cases on different contracts, and families whose rows
   would differ in setup.

A gap closes as a row or a column of an existing case first, while that case stays
one sentence with other values; otherwise it is a new case.

### What nobody wrote

**First the facts no case states**, from the section of `AGENTS.md` about this
service: what kind of caller it has — its own backends, a browser, anyone — what data
passes through it and whose, what stays inside the perimeter, what never changes once
made. Ask the owner for the missing ones in one message before any reader starts, and
quote the lines you would add. `AGENTS.md` is the platform owner's.

**Then the model and its cells**, as "Completing the requirements" in
`specrig/spec.md` says; a feature with no model gets one from the requirements and the
cases, proposed for `tests/cells/`. Then read the page of rules, "Asked alike" above all:
two answers that go different ways, with no rule saying why, are a situation to report.

**Then four readers, a fresh session or a subagent each, in parallel.** Three get those
facts, the requirements or the draft, and the service's other cases, and not the code:
it would answer for them. A service of up to three features gets one set of readers
for all of them. In a service with no people in front of it, the user is whatever
calls it.

- **A user in a hurry**: a step that could be dropped, a thing asked twice, a refusal
  that could have come earlier or not at all, progress lost after a double press, a
  reload or a pause, a dead end with no next step.
- **Someone after other people's data or the infrastructure**: another's id, an answer
  or a refusal that reveals what exists, input that travels on into a query, a
  template, a link or a file, a repeated or forged request, a limit or an order of
  actions turned to gain.
- **A first real customer**, who meets what nobody thought about, not odd values of what
  is written: they list what the feature touches — people, states, moments, neighbouring
  features — mark what no case mentions, and ask the plain question there.
- **A reader of the code**, where it exists, given the cases, the code and what no case ran
  or noticed broken, as `specrig-cells` lists it with `--coverage` and `--breaks`: behaviour
  no case pins — a branch, a cache, a fallback, a value it accepts that the cases never
  send, an answer from a neighbour it does not expect.

Each returns situations, told as a question in `specrig/spec.md` is, and where the cases
are silent or the case that makes them so.

**Then one more reader argues against the list.** It merges repeats, keeping which
readers found each, and drops a situation only with the case or the fact quoted that
answers it or makes it impossible. A case is no answer to a complaint about that case,
and one that belongs to another feature is dropped only if that feature has a case for
it. Where no two readers found the same situation, a second set of readers reads once
more; there is no third.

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

A completeness review reports instead: at most seven questions, in the order "Which
find comes first" in `specrig.md` gives, each written as "Completing the requirements" says; the
other open situations, a line each; what was dropped, each with the case or the fact
that answers it; and how many situations only one reader found. The owner decides which
become cases, which are out of scope and which are nothing. Then stop.

A green addition that would settle an open situation is not offered as ready to apply:
it names that situation and waits for the owner's answer.
