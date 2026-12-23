## Rule #11 — the specification

Steps 0–2 of Rule #11 in `specrig.md`, for spec mode and the first half of auto mode.
`dotnet run --project ../../src/Specrig.Tool -- agents` writes this file with `Specrig.Tool` 0.6.1, and an edit here is lost on the next run.

### 0. When the code came first

This service has behaviour nobody wrote down. Derive a **baseline** from the code
first: what it does today, per declared contract, in the notation the cases will use, for
an owner who need not read the code. It inherits the code's defects, so the owner gives
**every case a verdict**, and none is a boundary until it has one:

- **✓** confirmed as intended — a regression boundary.
- **✗** confirmed defect — its case asserts the *intended* behaviour and is red until
  the fix lands; then it is ✓, and its prose says how the service works now.
- **?** no verdict. Do not guess, and do not mark ✓ because the code is old: a
  deliberate business rule reads exactly like a defect.

The baseline and its verdicts are not committed: no scenario has a verdict for a tag, as
`@defect`, and nothing points at the baseline or its numbering.

### 1. Requirements in, specification out

Produce these and nothing else yet:

- **an executable specification** — `.feature` files in `tests/feature/`. The **minimum** set from which a reader
  can tell what the service does and that pins down what the requirements left open.
- **the model of each feature** it changes, in `tests/cells/`, every cell answered.
- **a delta list** — every place the specification says something the source document
  does not, each pointing at the place it fills in, and what was deliberately left
  **out** of scope.

For a **design defect** the deliverable is the set of cases that cannot all pass at
once. A contradiction that cannot be written as two cases is not yet understood.

**One notation per service,** and no Markdown description beside it. Follow whatever is
already there; if nothing is, the choice is the human's, not yours.

### Completing the requirements

What the requirements leave out is found by asking, at every cell of a model of the
feature, what happens there. Build the model before the cases, one file per feature in
`tests/cells/`, or change the one the feature has. Its `model` holds:

- **actors** — who starts each action, a calling service included, and who else is
  touched by it;
- **states** — of each thing the feature changes, and each event that moves it, the
  passing of time included;
- **rules** — each statement the feature keeps, written as a `Rule` of the cases is, with
  its `whose`: the owner, the ticket, the contract. One that only the code says has none.
  Once cases stand under it, the sentence moves to their `Rule`, and the model names it by
  its file and title;
- **inputs** — each operation the feature serves and each event it takes, and each
  field of them it reads; in an app, each page and what its user does there;
- **neighbours** — each operation it calls and each event it publishes.

You write the cells of two kinds:

- **state × event** — what the event does to a thing in that state, one deleted,
  disabled, expired or already done included;
- **rule × conditions** — each combination of the conditions a rule names, and of the
  rules that meet on one thing.

`specrig-cells`, released with specrig-go, writes the rest: list the feature's
operations, events and, in an app, pages under `touches`, and it adds what can go wrong
at each. `specrig-cells --help` gives the format.
Every cell is answered, by one of:

- **case** — the case that pins it, by its file and title;
- **as** — another cell or case whose answer holds here, named;
- **fact** — what makes the cell impossible, or a break no difference to anyone outside,
  quoted from the contract, the code or the platform; with none quoted it is a question;
- **out** — the owner's decision that it is out of scope, and whose it is;
- **question** — for the owner, until they answer.

The model is whole and the cases stay the minimum: most cells are answered by `as` or a
fact.

The tool checks the answers too: run it before the readers and before the hand-over,
where it may fail on the questions alone, and never answer one yourself to make it pass.
Where the neighbours are in the same repository, `--system <root>` adds the refusals their
cases and this service's disagree on. Where it cannot run, say so and hand the models over
unchecked.

**What the service already does and nobody agreed to is asked too, after the model is built
from the requirements.** Name the code the feature changes under `touches` as `code`: its
files, and of a file it shares its own part, `<file> × <the line it stands under>`.
`--coverage`, given a run of the whole suite recorded as "Running" in `specrig.md` says,
adds a cell for each place no case ran. It shows what to ask, never what the answer is, and
no feature starts from it. Answer it by the situation that leads there, in the words of the
requirements; where nothing does, name the code at the hand-over as code to take out.

**The rules nobody has agreed to, of those the change adds or touches, and the questions go
to the owner in one message, before the cases**, in the order "Which find comes first" in
`specrig.md` gives; what the readers add goes in another, before the hand-over. With neither, go on, and in auto mode go
on with both open, for the hand-over. A rule the owner agrees to gets its `whose`; one they
pass over gets none, and one reworded since loses it.

A question says what happened, who did what to get there, what goes wrong and for whom, and
the possible answers with what follows from each, or that they are equal. Say whether you
have a recommendation, not which, in the cell too: the owner answers first, and where yours
differs you give it then, with the reason. An answer turns the cell into a case, an `out` or
a fact, with whose it is in the cell's `whose`.

**One question gets one answer across features.** `specrig-cells --rules tests/rules.md .`
writes the page of rules, with the answers to one kind of cell side by side; a project may
keep one page of all its services instead. Read it before asking: a question another feature
has an answer to names that answer, and two answers that go different ways, with no rule
saying why, are a question themselves.

### Writing the cases

**A case is verified against the requirements, not the code.** The code tells whether a
case is red and which names reach the wire, never what the answer is: a case that
disagrees with it is a red case to report. With no requirements in the conversation, ask
what the cases are to be verified against before reading the code for answers.

**A case for a known defect asserts the behaviour you want, so it is red.** Before
handing over, **the number of red cases equals the number of known defects**: a mismatch
means a defect got frozen or a case is wrong.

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

#### How a file reads

**With the comments closed, someone who has not read the code can tell what the
service does** — what happens, to whom, and how it ends. What may stay as a comment is a
line before a complication saying why it is checked.

**A file answers one question its reader has, and opens with its use case** in the
description of the `Feature`: who or what acts and why, without paths or operation
names. The main path comes first, refusals and special cases after it.

**A `Rule` is a statement that can be false, and it is true as written.** `A later
version starts tomorrow at the earliest`, not `Reading the table back`. An exception
that cancels it is named in it and stands beside it, not in another `Rule`. Its
description holds only what is true of all its cases.

**A `Background` is three or four steps at most.** A `Rule`'s holds what all its cases
repeat; a `Feature`'s only what is true of all its rules.

**A title says what happens and to whom, what goes wrong for them included.**
`An interrupted save leaves the administrator unaware`, not the branch of the code,
`Save aborted midway`, and not a number. It holds one rule, whole, promises no more than
its `Then`s check, and is true of every row of its table.

**A description is the case's reason, where its title and steps do not say it;** most
cases and rules need none. A sentence or two, in the present tense: the situation behind
the case and what the steps cannot show, a law or a partner's quirk included — the reason
itself, not a pointer to where it was argued, a retelling of the steps or a log of dates,
fixes and counts. A rule that changes is rewritten, not appended to. A red case reads as if
the service already kept it: that it does not yet goes in the hand-over.

**Plain words, and one word for one thing** — the same in titles, steps and tables. No
idioms, no metaphors, no names from the code. A title whose translation into the
language of the requirements is not a sentence anyone would say is rewritten. A word of
the service's own is defined once, in the `Feature` that introduces it; a neighbour's
is neither redefined nor replaced.

**Language.** Step text and case titles are English. Descriptions and the delta list are
in the language of the requirements they are verified against. Domain identifiers are
never translated.

#### How a case is built

**A `Given` is the situation, a `When` is what happens, a `Then` is an observation.** A
`Given` is a situation its reader recognises, not a branch of the code, and never already
holds the change; a step that only sets defaults stays in the bindings. Reading a result
is a `Then`, even through the service itself: `tests/flows.yaml` counts only what a
`When` sends.

**A case grows from simple to hard.** The plain case and its `Then` first, then the
complication — a repeat, another process — and its own `Then`. Several `When`/`Then`
blocks about one rule are the normal form, identical steps in a row included.

**Only what decides the outcome shows, and all of it does.** A value that does not
change it and that no `Then` reads goes to a `Background` or the step's default; a
participant is named by role once introduced.

**The negative is written, never implied.** "No reminder is sent" is a `Then`.

**An outline is one sentence with different values.** Cases that differ in one value are
one outline; cases that differ in the setup are not. Read a row aloud with its title: if
that is not a sentence, it is not a row, and the title tells the rows apart. A cell holds
a value or a phrase, never a whole step. Every column is substituted somewhere; two result
columns that always change together are one, and a row that alone needs a column is a case
of its own.

**A step's table holds values that all matter** — a matrix of transitions, an answer read
back, several records. When one cell of it matters, say that fact in the step instead:
`a contract paid until yesterday`.

**A case must not quietly re-assert a rule that has its own case.** Leaving a field out
of a request and asserting the default it acquired tests the default again. Fill the
field.

**State the contract facts your cases lean on.** That writing the same key again edits
rather than refuses is a rule the reviewer has to approve: give it a case or, where one
implies it, a sentence in the description of that case or its `Rule`.

**A case says what its reader would see, not how the code holds it.** "The contract holds
terms at 50 percent", not "the contract holds version 1"; a value or a text, not a position
or an id. What reaches a neighbour is said the same way: the path, the event and the field
are the binding's, unless the name is itself the contract being approved, as a routing key
or an error code another service reads. A call to a neighbour is an outcome only where the
effect lies there; one that only feeds the service's own decision shows as what the
decision does for its user. Where an order is itself the rule, as with nothing leaving the
process inside a transaction, the `Rule` names it and the steps show it.

**Name what the case excludes.** For a case of the form "X comes from Y", name in the
delta list the implementation that would also pass it and should not. Where there is one,
the example needs variation — two facilities configured differently rather than one — and
stays the smallest that shows the rule, not data the reader has to solve. What it still
cannot exclude is named there as a gap.

**A case holds the service's rules, not a standard's.** A JWT's claims and signature, an
HTTP method's semantics or a hash is checked by whoever implements it; a case says what
the service decides with it: who is let in, for how long, what ends a session.

### 2. Verification, then approval

**Before the cold read, two readers look for what the cases miss, each on their own** —
a fresh session or a subagent each, given the requirements, the model with its answers
and the draft, and not the other's list. Where the service's code exists, one of them
reads it too, with the list of what no case ran, and lists behaviour no case pins; the
other does not, and lists the questions nobody asked — what a user in a hurry, someone
after other people's data and a first real customer would run into. Each reports
situations, told as a question is, and where the cases are silent.

Merge the two lists, marking what both found; every situation is answered like a cell.
Where they share nothing, two more readers read the draft as it now stands; there is no
third round. Say at the hand-over how many both found and how many one: the more of these,
the more is left.

**Then someone with no context reads the file and retells it** — a fresh session or a
subagent, told to open nothing but where the project defines its words. A retelling that
says the service does what it does not, a title false by its own steps and two places
that contradict each other are fixed in the cases. A doubt is listed at the hand-over,
not answered in the file.

**Hand over and wait;** in auto mode, at the end. Say what is red and why, that the numbers
in the cases were read from the code and not run, what you need decided — the open
questions first — and what the readers found. Write the page of rules again: its diff is
what the human reads first, then the cases, the models, the source document and the delta
list, and corrects or approves. After an earlier approval, lead with what changed since.
**Approval is the human switching from spec mode to redgreen**, and there is no production
code before it.

### What the merge request carries

The **specification**, the **models** of the features it changes and the **page of rules**,
as a diff, and a **link to the ticket** where the delta list was argued. Outside auto mode
no production file is in it: red-green is a hand-over of its own.
