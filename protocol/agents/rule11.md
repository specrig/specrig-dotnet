## Rule #11 — specification before code

### Whether this rule applies here

It is a convention, and this {{what}} may decline it. `CONTRIBUTING.md` overrides
this file, so a paragraph there switching the workflow off is authoritative and
you follow it — the person who owns the repository decides how they want an agent
to work in it, and that is not this file's call.

**It has to be about this rule.** Remarks about pace — "we move fast here", "tests
come after", a short deadline in the task — are not an opt-out, and without one this
rule is in force. **It is not yours to write:** an agent that writes its own exemption
into `CONTRIBUTING.md` has not found one.

**The platform boundary does not fall with it.** {{boundary}}

### Who decides what

Two roles, and this rule is written for the first one.

| | owns | in this repository |
|---|---|---|
| the person writing the specification | the cases and the models of the features, the steps, the red-green loop | {{spec-paths}} |
| the person who owns the platform | what a case may stand in for, and the harness | {{platform-paths}} |

**You work for the first.** The platform is a given: read it, use it, and when it
does not fit the case, say so and stop. Changing a seam to make a case pass
substitutes your judgement for the platform owner's, in the one place where the
whole suite's meaning is fixed.

### Which task this is

| task | what to do |
|---|---|
| a feature, or a **design defect** — an internal contradiction in behaviour that was specified | the full cycle, whose steps "Where each step is written" names |
| a **rewrite of cases** that changes no behaviour | the full cycle, with every case proved as Green in `specrig/redgreen.md` says: none goes red by itself |
| a **code defect** at the level of a function — code that broke, not behaviour that was contradictory | a test where the defect is, then the fix. None of the cycle |
{{tasks}}
| a **spike** — the requirements are a sketch and the point is to find out what is possible | exempt from the cycle, but its output is a specification, not merged code. The spike's code is thrown away and rewritten through the cycle |

Which kind a task is, is the human's call when it is not obvious.

**The cycle has three steps and you stop after each one.** Read {{cut}} first and
check that it covers what the contract needs; write the cases; hand them over and
wait; only then red-green — the steps, then the code. A stop is where a person can
change the answer for the price of a conversation instead of a rewrite.

### Modes

Every edit is made in a mode, and **only the human switches it** — by a command
where the tool has one, otherwise by naming the mode in words: "spec mode",
"platform mode". One mode holds for every service the task names, a service the
task does not name is closed whole, and with no mode switched on every service is in
redgreen.

| mode | may be edited |
|---|---|
{{modes}}

The platform's files are {{platform-files}}. `CONTRIBUTING.md` is edited in no mode.
{{generated}}

An **area** is a named set of paths, open in its own modes or by a grant the human
gives by name until the mode changes; a grant covers exactly the area it names. The
defaults are {{tool}}'s, and {{config}} declares the rest under `agents.areas`;
after a change there, {{writer}} rewrites this file, so the table below follows it.
This {{what}} has:

| area | paths | open in | granted in |
|---|---|---|---|
{{areas}}

**An edit the mode does not allow is refused, and a refusal is a stop.** The specrig
plugin refuses it before it happens, where your agent has one; without it, the
tables above are yours to hold. Name the mode or the grant the refusal says would
allow the edit, and ask the human. Leaving a step of the cycle is the human's call,
made by switching the mode: being asked for one step is not being asked for the
next, and an answer to your question — "add it", "do B" — settles a row, not the
step.

**A step edited on the `steps` grant follows a platform change and nothing else.**
Hand over which cases were red and which green before the change and after it:
they match. A case that changed colour means the edit was not a migration, and it
goes back to the human as a change to what the case checks. A contract another
service reads is changed in spec mode, because it is part of what gets approved.

**When no mode and no grant fits the work,** say which path you need and in which
mode, and quote the `agents.areas` entry for {{config}} that would allow it — its
name, paths, and the modes it opens in or is granted in. Adding it is the platform
owner's, in platform mode; the quote is what lets them decide in one read.

### Auto mode

Auto mode is the whole cycle without a stop, reviewed all at once at the end. Only
the human switches it on; nothing here offers it, and no refusal names it.
Everything in this rule holds but two things. Each step is left by you: the
order is the same — the cases and the delta list, the steps, the red run, the code.
And nothing is frozen: a case or a step may change after the red run. Every area
open in spec or redgreen in the table above is open in auto too, and every grant
taken in either is taken in auto.

What each stop would have shown goes into one hand-over at the end:

- the delta list, the model of the {{what}} in `tests/cells/`, and the questions
  still open;
- what the readers found, the estimate of what is left, and what the cold read
  doubted;
- the cases that were red before the code and why each was, and their number
  against the known defects;
- the proof for a case that was never red;
- each production file in the diff, named by the case that went red on it;
- what each `Then` this task bound or changed asserts;
- every case and every step changed after the red run, and why.

The merge request carries the specification and the code together, says it was
made in auto mode, and is approved after the fact. The platform's files stay
closed: what a case may stand in for is not the agent's to change.

### Where each step is written

The steps are in files beside this one, written by the same command. Read the one
for the mode on before its first edit — the answer to the human's switch names it
too — and the other when the mode changes.

| file | what | read in |
|---|---|---|
| `specrig/spec.md` | steps 0–2: the model of the {{what}}, the cases and the delta list, the readers, verification and approval, what the merge request carries | spec, auto |
| `specrig/redgreen.md` | step 3: the red run and green, changing an approved specification | redgreen, auto |
| `specrig/audit.md` | an audit of the cases written, and a review of a feature for completeness | when the human asks for one, in any mode |
