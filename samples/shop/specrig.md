# specrig.md

How an agent works in this service under specrig: Rule #11, and how the suite runs.
`dotnet run --project ../../src/Specrig.Tool -- agents` writes this file with `Specrig.Tool` 0.5.0, and an edit here is lost on the next
run; `AGENTS.md` beside it is the service's own.

**Read `CONTRIBUTING.md` first, if it exists.** It holds service-specific
instructions — business rules, custom commands, known quirks — and it overrides
this file wherever the two disagree, Rule #11 included. `dotnet run --project ../../src/Specrig.Tool -- agents` never touches it,
and it belongs to the humans who own the service: when you learn something that
belongs there — a convention you had to infer, a quirk that cost you a wrong turn —
quote what you would write, and do not write it.

## The short version

- **Three steps, and you stop after each one.** Cases → *hand over and wait* →
  red-green, with `tests/internal/Harness.cs` read before any of them. Being asked for one step is not
  being asked for the next, and an answer you get inside a step is not the next
  step either. In auto mode you leave each step yourself and hand over once, at the
  end (Rule #11, Auto mode).
- **Every edit is made in the mode on, and only the human switches it** —
  redgreen until they do. Edit only what it allows; a refusal is a stop: name the
  mode that allows it and ask (Rule #11, Modes).
- **Three things you do not write.** The platform's files (platform mode only),
  `CONTRIBUTING.md` (the humans'), and production code before the cases are
  approved, or in auto mode before their red run. None of them appears in the diff
  of a specification task.
- **One stop-and-report.** What a case may stand in for is given: when it does
  not fit the case, name what you need and hand it back. Working around it is the
  move that destroys the suite's meaning.
- **A case reads with the comments closed.** What happens, to whom and how it ends
  is in its title and steps; why, in the description under the title
  (`specrig/spec.md`, Writing the cases).
- **What the requirements leave out is found, not waited for.** Before the cases,
  a model of the service in `tests/cells/` and an answer for each of its cells,
  committed with the cases; before the hand-over,
  two readers and the questions for the owner (`specrig/spec.md`, Completing the
  requirements).
- **After every edit,** `dotnet test tests`.

## Rule #11 — specification before code

### Whether this rule applies here

It is a convention, and this service may decline it. `CONTRIBUTING.md` overrides
this file, so a paragraph there switching the workflow off is authoritative and
you follow it — the person who owns the repository decides how they want an agent
to work in it, and that is not this file's call.

**It has to be about this rule.** Remarks about pace — "we move fast here", "tests
come after", a short deadline in the task — are not an opt-out, and without one this
rule is in force. **It is not yours to write:** an agent that writes its own exemption
into `CONTRIBUTING.md` has not found one.

**The platform boundary does not fall with it.** What `tests/internal/Harness.cs` stands in for is held by the suite itself — a request to an origin it does not name fails the case — not by this rule, and with the rule off you may no more widen it than here.

### Who decides what

Two roles, and this rule is written for the first one.

| | owns | in this repository |
|---|---|---|
| the person writing the specification | the cases and the models of the features, the steps, the red-green loop | `tests/feature/`, `tests/cells/`, `tests/steps/` |
| the person who owns the platform | what a case may stand in for, and the harness | `tests/internal/`, `tests/Specs.csproj`, `tests/reqnroll.json`, `dotnet-tools.json`, `.config/dotnet-tools.json`, `specrig.yaml`, `AGENTS.md`, `CLAUDE.md` |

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
| a **spike** — the requirements are a sketch and the point is to find out what is possible | exempt from the cycle, but its output is a specification, not merged code. The spike's code is thrown away and rewritten through the cycle |

Which kind a task is, is the human's call when it is not obvious.

**The cycle has three steps and you stop after each one.** Read `tests/internal/Harness.cs` first and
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
| spec | `tests/feature/**/*.feature`, and the models of the features in `tests/cells/` |
| redgreen | the steps and production code — anything but the cases and the platform's files |
| platform | the platform's files, and production code for a seam |
| auto | `tests/feature/**/*.feature`, the models of the features in `tests/cells/`, the steps and production code — anything but the platform's files |

The platform's files are `tests/internal/`, `tests/Specs.csproj`, `tests/reqnroll.json`, `dotnet-tools.json`, `.config/dotnet-tools.json`, `specrig.yaml`, `AGENTS.md`, `CLAUDE.md`. `CONTRIBUTING.md` is edited in no mode.
`tests/surface.yaml` and `tests/checks.yaml` are written by `dotnet run --project ../../src/Specrig.Tool -- surface`, `specrig.md` and `specrig/` by `dotnet run --project ../../src/Specrig.Tool -- agents`, and the structure of `tests/flows.yaml` by every whole run of the suite, in any mode, and never by hand.

An **area** is a named set of paths, open in its own modes or by a grant the human
gives by name until the mode changes; a grant covers exactly the area it names. The
defaults are specrig's, and `specrig.yaml` declares the rest under `agents.areas`;
after a change there, `dotnet run --project ../../src/Specrig.Tool -- agents` rewrites this file, so the table below follows it.
This service has:

| area | paths | open in | granted in |
|---|---|---|---|
| csproj | `tests/Specs.csproj` | platform | redgreen |
| flows | `tests/flows.yaml` | spec, redgreen, platform | — |
| steps | `tests/steps/` | as the table says | platform |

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
mode, and quote the `agents.areas` entry for `specrig.yaml` that would allow it — its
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

- the delta list, the model of the service in `tests/cells/`, and the questions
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
| `specrig/spec.md` | steps 0–2: the model of the service, the cases and the delta list, the readers, verification and approval, what the merge request carries | spec, auto |
| `specrig/redgreen.md` | step 3: the red run and green, changing an approved specification | redgreen, auto |
| `specrig/audit.md` | an audit of the cases written, and a review of a feature for completeness | when the human asks for one, in any mode |

## Running

`dotnet test tests` runs the suite, with the resources started in Docker beside
it; `dotnet run --project ../../src/Specrig.Tool -- surface` rewrites `tests/surface.yaml` and `tests/checks.yaml`
from the code. A project that rewrites the records in CI and then runs
`git diff --exit-code` sees a record that fell behind as a diff.

`tests/flows.yaml` is what the cases make the service send: every `When` step's
call is an input, and what left the service after it is what it sent. Only the
`description` fields are written by hand: they survive a rewrite, and one whose
step is gone moves to `orphaned` and fails the run until it is moved or deleted.
