## Rule #11 — specification before code

### Whether this rule applies here

A paragraph in `CONTRIBUTING.md` switching the workflow off is authoritative, and you
follow it. **It has to be about this rule:** "we move fast here", "tests come after" or a
short deadline in the task is not an opt-out. **It is not yours to write.**

**The platform boundary does not fall with it.** {{boundary}}

### Who decides what

| | owns | in this repository |
|---|---|---|
| the person writing the specification | the cases and the models of the features, the steps, the red-green loop | {{spec-paths}} |
| the person who owns the platform | what a case may stand in for, and the harness | {{platform-paths}} |

**You work for the first,** and the platform is a given.

### Which task this is

| task | what to do |
|---|---|
| a feature, or a **design defect** — an internal contradiction in behaviour that was specified | the full cycle |
| a **rewrite of cases** that changes no behaviour | the full cycle, with every case proved as Green in `specrig/redgreen.md` says: none goes red by itself |
| a **code defect** at the level of a function — code that broke, not behaviour that was contradictory | a test where the defect is, then the fix. None of the cycle |
{{tasks}}
| a **spike** — the requirements are a sketch and the point is to find out what is possible | exempt from the cycle: its output is a specification, and its code is thrown away and rewritten through the cycle |

Which kind a task is, is the human's call when it is not obvious.

**A defect people met went past every check.** Name at the hand-over the cell of a model that
should have asked about it, or say that no kind of cell does.

**The cycle** is the three steps above, once {{cut}} is seen to cover what the contract
needs. Being asked for one step is not being asked for the next, and an answer to your
question — "add it", "do B" — settles a row, not the step: the human leaves a step by
switching the mode.

### Which find comes first

Defects, gaps and questions are listed by how one gets there, not by the loss alone. Say of
each who does what, step by step, until it happens, and put it in the first group that fits:

1. **in ordinary use** — a user, a caller or a timer does what they always do;
2. **when something fails or overlaps** — a lost connection, a repeat by a client or a
   queue, a second tab, two at once;
3. **only past the interface** — by a request no page or caller of its own sends.

The group is the priority, so only the first holds the highest. Inside a group, what cannot
be undone comes first. A find by which nobody loses money, data or work goes after all three,
however often it happens: a wrong word or number on the screen, a step a reload gives back.

**What stands in the way counts once a case holds it:** a locked button puts a second
payment in the third group when you name its case and have looked for a way round it that is
no attack, such as a repeat after a lost connection. With no case, say so and leave the find
where it would be without the button.

**Someone after other people's money or data needs no interface:** what they would gain by
is in the first group. A find whose path you cannot tell says so and is not in the first.
None is dropped for coming last.

### Modes

**Only the human switches the mode** — by a command where the tool has one, otherwise by
naming the mode in words: "spec mode", "platform mode". One mode holds for every service
the task names, a service the task does not name is closed whole, and with no mode
switched on every service is in redgreen.

| mode | may be edited |
|---|---|
{{modes}}

The platform's files are {{platform-files}}. `CONTRIBUTING.md` is edited in no mode.
{{generated}} `tests/rules.md`, the page of rules, is written by `specrig-cells --rules`.

An **area** is a named set of paths, open in its own modes or by a grant the human
gives by name until the mode changes; a grant covers exactly the area it names. The
defaults are {{tool}}'s, and {{config}} declares the rest under `agents.areas`;
after a change there, {{writer}} rewrites this file. This {{what}} has:

| area | paths | open in | granted in |
|---|---|---|---|
{{areas}}

**An edit the mode does not allow is refused, and a refusal is a stop.** The specrig
plugin refuses it before it happens, where your agent has one; without it, the
tables above are yours to hold. Name the mode or the grant that would allow the edit, and
ask the human. When none does, quote the `agents.areas` entry for {{config}} that would:
its name, the paths, and the modes it opens in or is granted in. Adding it is the platform
owner's, in platform mode.

**A step edited on the `steps` grant follows a platform change and nothing else.**
Hand over which cases were red and which green before the change and after it: a case that
changed colour goes back to the human as a change to what the case checks. A contract
another service reads is changed in spec mode.

### Auto mode

The whole cycle without a stop, reviewed at the end. Only the human switches it on;
nothing here offers it, and no refusal names it. Two things differ: you leave each step
yourself, in the same order, and nothing is frozen, so a case or a step may change after the
red run. Every area open in spec or redgreen is open in auto, and a grant the human may give
in either they may give in auto.

One hand-over at the end holds all that `specrig/spec.md` and `specrig/redgreen.md` ask to
be handed over at each stop, and every case and step changed after the red run, with why.

The merge request carries the specification and the code together, says it was made in
auto mode, and is approved after the fact.

### Where each step is written

Read the file for the mode on before its first edit, and the other when the mode changes:

- `specrig/spec.md` in spec and auto — steps 0–2: the model, the cases, their approval;
- `specrig/redgreen.md` in redgreen and auto — step 3: the red run, green, changing an
  approved specification;
- `specrig/audit.md` in any mode, when the human asks for an audit of the cases written or a
  review of a feature for completeness.
