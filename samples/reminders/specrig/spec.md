## Rule #11 — the specification

Steps 0–2 of Rule #11 in `specrig.md`, for spec mode and the first half of auto mode.
`dotnet run --project ../../src/Specrig.Tool -- agents` writes this file with `Specrig.Tool` 0.5.1, and an edit here is lost on the next run.

### 0. When the code came first

This service has behaviour nobody wrote down, so the first change to touch it has
nothing to sit inside. Derive a **baseline** from the code first: what it does
today, per declared contract, in the notation the cases will use, and for the
human who gives the verdicts — they own the behaviour and need not read the code.

A baseline read out of code inherits the code's defects, so **every case carries
a verdict**, and none is a boundary until it has one:

- **✓** confirmed as intended — a regression boundary.
- **✗** confirmed defect — the case that pins it asserts the *intended*
  behaviour and is therefore red until the fix lands.
- **?** no verdict, so not part of the boundary. Only the human who owns the
  behaviour moves it. Do not guess, and do not mark ✓ because the code is old.

**The verdict belongs to the baseline, not to the specification.** It is the
state of a review, and the baseline is not committed: no verdict tags on scenarios
— `@open`, `@intended`, `@defect` — no legend for them, and nothing that points at
the baseline or its numbering.

What the committed case carries instead is its reason, as `Writing the cases` says.

**Adjudication is the human's.** Deriving cases is the cheap half, and expect to
be wrong about which are defects — a deliberate business rule reads exactly like
one.

**When a defect is fixed the case flips ✗ → ✓ in the baseline** and its prose is
rewritten to describe the behaviour as it now stands. What used to be wrong is
kept only as what goes wrong for the user without the rule, in the present tense,
and not as a note about a past state.

### 1. Requirements in, specification out

Produce these and nothing else yet:

- **an executable specification** — `.feature` files in `tests/feature/`. The **minimum** set from which a reader
  can tell what the service does and that pins down what the requirements left open,
  not an exhaustive matrix.
- **the model of each feature** it changes, in `tests/cells/`, with the answer to each
  of its cells, as the next section says.
- **a delta list** — every place the specification says something the source
  document does not, each pointing at the place it fills in. Include what was
  deliberately left **out** of scope: comparing two documents catches a wrong
  answer and misses a missing question.

They go to different places. The specification and the models are committed: the
cases keep only the answers that are cases, and the next change to a feature starts
from its model. The delta list belongs with the ticket, because it is finished at
approval.

For a **design defect** the deliverable is the set of cases that cannot all pass
at once. If the contradiction cannot be written as two cases, it is not yet
understood.

**The specification is one artifact, not prose plus code:** no Markdown description
beside an implementation, because the second comparison is the one nobody does.

**One notation per service.** Follow whatever is already there; if nothing is, the
choice is the human's, not yours.

### Completing the requirements

Requirements arrive in fragments, and what they leave out is not found by reading
them again. It is found by walking a model of the service and asking at every cell
what happens there. Build the model before the cases, one file per feature in
`tests/cells/`; where the feature has one, start from it and change it with the
feature:

- **actors** — who starts each action, a calling service included, and who else is
  touched by it;
- **states** — of each thing the feature changes, and each event that moves it, the
  passing of time included;
- **inputs** — each operation the feature serves and each event it takes, and each
  field of them it reads;
- **neighbours** — each operation it calls and each event it publishes.

Then every cell gets an answer:

| cell | what is asked |
|---|---|
| state × event | what the event does to a thing in that state — one deleted, disabled, expired or already done included |
| rule × conditions | each combination of the conditions a rule names, and of the rules that meet on one thing |
| input × kind | zero or negative, empty or missing, enormous, malformed, unknown or someone else's, the same request again, two at the same time |
| call × failure | no answer, a refusal, nonsense, the work done and the answer lost, the service stopping between the call and its record |
| event taken × failure | delivered twice, out of order, malformed, naming what does not exist, failing while it is handled |
| event published × failure | the record saved and the publish failed, published and the record not saved |

A cell is answered by one of:

- **case** — the case that pins it, by its file and title;
- **as** — another cell or case whose answer holds here, named;
- **fact** — what makes the cell impossible, quoted from the contract, the code or the
  platform;
- **out** — the owner's decision that it is out of scope, and whose it is;
- **question** — for the owner, until they answer.

"It cannot happen" with no fact quoted is a question. The model is whole; the cases
stay the minimum, because most cells are answered by `as` or a fact.

`specrig-cells`, released with specrig-go for each platform, writes the input, call and
event cells from `tests/surface.yaml` for the operations the model names, and checks
that every cell has an answer and that every `case` names one that exists:
`specrig-cells --help` gives its format. Run it before the readers and before the
hand-over; a cell it lists as open is open. Where it cannot run, say so at the
hand-over and hand the models over unchecked: a check of your own does not stand in
for it. It fails while a question is open, and
it should: the specification is not finished until the owner answers. Hand it over
failing on the questions alone — never answer one yourself to make it pass.

**The questions go to the owner in one message, before the hand-over**, the costliest
first. Each says what happened, who did what to get there, what goes wrong and for
whom, the possible answers and the one you recommend. An answer turns the cell into
a case, an `out` or a fact, with whose it is in the cell's `whose`.

### Writing the cases

**A case is verified against the requirements, not the code.** The code tells you
whether a case is red and which names reach the wire; it is the thing under test,
not the answer. A case that disagrees with the code is a red case to report,
never one to align with it. With no requirements in the conversation, ask what
the cases are to be verified against before reading the code for answers.

**A case for a known defect asserts the behaviour you want, so it is red.**
Writing what the code currently does turns a defect into a green regression
boundary. Mechanical check before handing anything over: **the number of red
cases equals the number of known defects.** A mismatch means a defect got frozen
or a case is wrong.

**A case describes what the service's callers see and what reaches its
neighbours** — an answer, an event, a request to a neighbour — not its classes or
its tables.

**A neighbour answers what the case declared.** A number in a case comes from a
fixture, never computed inside a step. A neighbour's error codes are contract,
held by a case.

**An event is said as what happened.** `The contract gets locked`, not `the event
arrives` under a `Given` that already holds the change. The step's binding makes the
neighbour answer accordingly and sends the message; the step says it in its reader's
words, not as a neighbour's answer. Where what changed does not matter, because the
service reads the state again, `the contract changes` is the whole of it and the state
stays in the `Given`. A bare delivery is written only where the delivery is the case: a
repeat, a broken message.

**What lands during an operation is a `Given`.** `That invoice gets paid while the move
is being priced` is a situation its reader recognises; which call opens the window is
the binding's.

**A specification reads as documentation.** Close the comments, and a case still
says what happens, to whom, and how it ends: someone who has not read the code can
tell what the service does from the cases alone.

**A file answers one question its reader has, and opens with its use case** — in
the description of the `Feature`: who or what acts and why, without paths or operation
names. The first case is the main path; refusals and special cases come after it.

**A `Rule` is a statement that can be false, and it is true as written.** `A later
version starts tomorrow at the earliest`, not `Reading the table back`. An exception
that cancels it is named in it and stands beside it, not in another `Rule`. Its
description holds only what is true of all its cases, and most need none.

**A `Background` is three or four steps at most.** A `Rule`'s holds what all its cases
repeat; a `Feature`'s only what is true of all its rules.

**A case's reason is its own description**, where its title and steps do not already
say it; most need none. A sentence or two under the title: the situation behind the
case and what the steps cannot show, a fact from outside such as a law or a partner's
quirk included — the reason itself, not a pointer to where it was argued. It does not
retell the steps, and the case still reads with it closed. A comment takes no part in
understanding: what may stay as one is a line before a complication saying why it is
checked.

**A description is not a log.** It speaks in the present tense: no dated decision
entries, no "fixed on <date>" lines, and no count you will not maintain — "22 cases, 6
defects" is wrong within two edits. A rule that changes is **rewritten**, not appended
to.

**A red case carries no status.** Its title and description speak in the present
tense, as if the service already kept it — a new feature and a known defect alike.
That the service does not yet is what the red run says, and it goes in the hand-over,
where the red cases are listed with why each is red.

**A title says what happens and to whom, what goes wrong for them included.**
`An interrupted save leaves the administrator unaware` — not the branch of the
code that gets there, `Save aborted midway`, and not a number, `F2 Create refuses
an empty code`. It holds one rule, whole, promises no more than its `Then`s check,
and is true of every row of its table.

**Plain words, and one word for one thing** — the same in titles, steps and tables.
No idioms, no metaphors, no names from the code but one that is itself the contract
being approved. A title is rewritten if its translation into the language of the
requirements is not a sentence anyone would say.
A word of the service's own is defined once, in the description of the `Feature` that
introduces it; a neighbour's is neither redefined nor replaced by a synonym.

**A case reads without the code.** A `Given` is a situation its reader recognises
— what someone did, what happened — not a branch of the code; an example is a
value or a text they would see, not a position or an id; and nothing in the case
needs knowing how the code works inside — the order it saves in, how one save
becomes several requests. Where the order is itself the rule, as with nothing leaving
the process inside a transaction, the `Rule` names it and the steps show it.

**A `Given` is the situation, a `When` is what happens, a `Then` is an observation.** A
step that only sets defaults for other steps is not a `Given`: it stays in the bindings.
The reader looks for what happened where it happens, not in a `Given` that already holds
the change. Reading a result is a `Then`, even through the service itself:
`tests/flows.yaml` counts only what a `When` sends.

**A case grows from simple to hard.** The plain case and its `Then` first, then the
complication — a repeat, another process — and its own `Then`. Several `When`/`Then`
blocks about one rule are the normal form and spare a case per complication;
identical steps in a row are fine once the plain case is checked above them.

**Only what decides the outcome shows.** A value that does not change it and that no
`Then` reads goes to a `Background` or the step's default, and a participant is named
by role once introduced. The reverse holds too: a step does not hide what decides the
outcome. A table's columns change the result and its rows read on their own: a matrix
of transitions, an answer read back, several records whose values all matter. When one
cell of it matters, say that fact in a step instead: `a contract paid until yesterday`.

**Name what the case excludes.** For a case of the form "X comes from Y", answer
which implementation would also pass it and should not. If one exists, the case
does not discriminate, and it needs variation — two facilities configured
differently rather than one. Put the answer in the delta list: a reviewer can
judge a named alternative, but not imagine the whole space of them. The variation
stays readable: the smallest example that shows the rule, not data the reader has to
solve. What such an example cannot exclude is named in the delta list as a gap.

**The negative is written, never implied.** "No reminder is sent" is a `Then`. An
assertion that exists only as a missing line cannot be reviewed.

**Fold duplicates along one axis only.** Two real cases that differ in one value are
one outline. Differing in the *setup* is not: merging leaves a column empty on most
rows, and a sparse column means two questions were forced into one table.

**An outline is one sentence with different values.** Read a row aloud with its title:
if that is not a sentence, it is not a row. A cell holds a value, or a phrase in the
place the sentence leaves for it, never a whole step. A row that alone needs a column
is a case of its own. One result column is a matrix; two that always change together
say one thing twice. A row is named through its title, and every column is substituted
somewhere: a column nobody reads is a placeholder someone forgot to wire.

**A case must not quietly re-assert a rule that has its own case.** Leaving a
field out of a request and then asserting the default it acquired tests the
default rule for a second time, in a case about something else — so when the
default changes, an unrelated case fails. Fill the cell.

**State the contract facts your cases lean on.** A case whose outcome depends on
something the contract does and no case says — that writing the same key again
edits rather than refuses, that a version is identified by a date — smuggles
that fact in. The reader cannot tell whether it is a rule or an accident, and
the reviewer cannot approve it. Either give it a case of its own or, when
another case already implies it, say it in the description of that case or of its
`Rule`.

**Assert the meaning, not the representation.** "The contract holds version 1"
pins how a link is stored; "the contract holds terms at 50 percent" pins what
has to survive, and it fails for the right reason when a later version is used
instead. Where both are available, the second is the case and the first is an
implementation detail the specification should not fix. What reaches a neighbour
is said the same way: the step's text says what the neighbour was told, and the
path, the event and the field are the binding's — unless the name is itself the
contract being approved, as an event's routing key or an error code another
service reads. A call to a neighbour is an outcome only where the effect lies with
that neighbour. A call that only feeds the service's own decision is not: the case
says what that decision does for its user, and a case about the call alone has
nothing to say.

**A case holds the service's rules, not a standard's.** What a standard defines —
a JWT's claims and signature, an HTTP method's semantics, a hash — is checked by
whoever implements it, and a case restating it tests the library. A case says what
the service decides with it: who is let in, for how long, what ends a session. How
the token is built belongs to the steps.

**Language.** Step text and case titles are English — a closed vocabulary. The
**reasoning** — descriptions and the delta list — is written in the language of the
requirements it is verified against, because a translation inside that comparison is
unaudited. Domain identifiers are never translated: they are the names on the wire.

### 2. Verification, then approval

**Say at the gate that the arithmetic was read, not run.** Every number in the cases
came from reading the code, and about one in a hundred will be wrong.

**Before the cold read, two readers look for what the cases miss, each on their own.**
Each is a fresh
session or a subagent, given the requirements, the model with its answers and the
draft, and neither sees the other's list. Where the service's code exists, one of them
reads it too and lists behaviour no case pins; the other does not, and lists the
questions nobody asked — what a user in a hurry, someone after other people's data
and a first real customer would run into. Each reports situations: what happened, who
did what to get there, what goes wrong and for whom, and where the cases are silent.

Merge the two lists, marking what both found, and estimate how many situations neither
found: with A and B found and C found by both, about A·B/C in all. When that leaves
more than two unfound, or C is none, two more readers read the draft as it now
stands; what is left after them is said at the hand-over as the estimate. Every
situation found is answered like a cell.

**Before handing over, someone with no context reads the file and retells it** — a
fresh session or a subagent, told to open nothing but where the project defines its
words. A retelling that says the service does what it does not, a title false by its
own steps and two places that contradict each other are fixed in the cases. A doubt is
listed at hand-over, not answered in the file: what it is worth is the human's call.

A human reads the cases, the models, the source document and the delta list, then
corrects or approves. **No production code before approval.**

**Approval is the human switching from spec mode to redgreen, and it has not
happened yet.** Hand over what you have, say what is red and why, list what you need
decided — the open questions first — with what the readers found and the estimate of
what is left, and wait.

### What the merge request carries

The **specification** and the **models** of the features it changes, as a diff,
and a **link to the ticket** where the delta list was argued.

**What the diff must not carry.** Files a reviewer can check without reading
anything else:

- **the platform's files** — `tests/internal/`, `tests/Specs.csproj`, `tests/reqnroll.json`, `dotnet-tools.json`, `.config/dotnet-tools.json`, `specrig.yaml`, `AGENTS.md`, `CLAUDE.md`. Their presence means the task
  granted itself the permissions it was working under.
- **any production file**, outside auto mode. Red-green is a separate hand-over
  with a diff of its own; production code arriving together with the cases means
  the code moved before anyone approved what it should do.
- **`CONTRIBUTING.md`.** It is the file that can switch this rule off, which
  makes it the most valuable one to edit and the one nobody should find edited
  here.
