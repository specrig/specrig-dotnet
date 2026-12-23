# The records

What specrig's records hold and how each writer names what it saw. Each stack has
its writer — specrig-go for a Go service, specrig-js for a web app, specrig-php for a
PHP service, specrig-dotnet for a .NET service — and `specrig-flows` reads them all
as [one system](system.md), joining services by the names in them. A name one writer spells differently from another is a link lost,
so this page is what they agree on.

Each record says first what it is, as an OpenAPI document does under `openapi:`, and
a reader refuses a record of a version newer than it reads.

## tests/surface.yaml — `specrig: surface/1`

What the code can serve, consume, publish and call, read from the code.

```yaml
specrig: surface/1
service: shop
publishes:
  - reminders.sent
consumes:
  - invoices.paid
serves:
  - /shop.Orders/Get
  - GET /orders/{id}
calls:
  - /customers.Customers/OfOrder
  - GET /invoices/{}
clients:
  Shop.Billing:
    - GET /invoices/{}
```

| key | what | named |
|---|---|---|
| `publishes` | events the service publishes | the routing key, or the topic |
| `consumes` | events it takes | the routing key it binds, as bound: a wildcard stays one |
| `serves` | HTTP routes and gRPC methods it answers | `GET /orders/{id}` with the parameter's own name and no constraint, a catch-all `*`; `/<package>.<Service>/<Method>` |
| `calls` | HTTP requests and gRPC methods it sends | `GET /invoices/{}` with every varying segment `{}`; `GET external` when no part of the path is constant |
| `clients` | the HTTP requests above, by the client that sends them | keyed by where the client lives in the code |
| `domains` | in a modular monolith, calls between its own domains | `rent → invoice: Invoices.Issue` |

Every list is sorted by bytes and holds each entry once; a key with nothing under it
is left out.

## tests/flows.yaml — `specrig: flows/2`

What the cases make the service send, written from the trace of a whole run.
`flows/1` is `flows/2` without `together`, and a reader of one reads both.

```yaml
specrig: flows/2
service: shop
inputs:
  - message: http GET /orders/{id}
    fields:
      - page[]
    needs:
      http POST /payments:
        - card.id
    branches:
      - sends:
          - http GET /invoices/{orderId}
        sent:
          http GET /invoices/{orderId}:
            - order
        answered: HTTP 200
        cases:
          - "orders.feature: The customer sees what is left to pay"
      - refused: HTTP 404 order_not_found
        cases:
          - "orders.feature: An order the shop does not have is refused"
outputs:
  - message: http GET /invoices/{orderId}
    answers:
      - HTTP 200
      - HTTP 404 invoice_not_found
```

A **message** is the kind and the name: `http GET /orders/{id}`, `grpc /shop.Orders/Get`,
`event invoices.paid`, `command SendReminders`.

| kind | in, named | out, named |
|---|---|---|
| `http` | by the route the request matched | by the route of the neighbour's contract that takes it, else as sent |
| `grpc` | `/<package>.<Service>/<Method>` | the same |
| `event` | the routing key delivered | the routing key published |
| `command` | a command's verb; a job's class, without its namespace | — |
| `ui` | a web app's `When` step, as written | — |

A path sent as it is names its values too. Where one of them is new on every run — a key
in a file storage — so is the record, until the neighbour has a contract with that route.

An **input** is what reached the service while a `When` step acted; what a `Given`
sets up and a `Then` reads is not one. What left the service after an input, until
the next input, is what it **sends**.

A **branch** is the cases that, having received the input, sent the same messages in
the same order and were answered or refused the same way. A block sent again straight after
itself is one pass of a loop, so the number of items a case had does not split its
branch.

Calls made side by side go out in an order of chance — the goroutines a loop
starts, the requests a page sends as answers come in — so they are written as a
`together`: the sequences that ran side by side, each in the order it sent in, and
each holding a `together` of its own where it started more. A sequence the same as
another in the list is written once, so the number of carriers quoted does not split
a branch either, and a list left with one sequence is that sequence, in its place.

```yaml
      - sends:
          - http GET /workday
          - together:
              - - http POST /rates
                - http GET /codes
              - - http POST /rates
                - http GET /codes
                - http GET /currency
```

A writer that can tell threads apart knows the thread of each call and the threads
that started it. The input's thread is the root, and every other thread is a
sequence of its own calls and of what it started; one whose chain stops short of the
root counts as started by the root. The threads one thread starts between two of its
own calls run together, in the place of the first call any of them made. A thread
that sends while the threads it started still send leaves its calls in an order of
chance against theirs. A writer whose stand-ins answer in rounds — what they are
asked waits until the service is quiet, then is answered all at once — knows the
round of each call: the calls of one round run together, each a sequence of its own,
and what a round's answers cause is the next round, as is what the user's next press
or key causes. Any other writer keeps the order the calls began in.

A sequence is spelled as its messages comma-separated, and a `together` as its
sequences in brackets separated by ` & `: `http GET /workday, [http POST /rates,
http GET /codes & http POST /rates, http GET /codes, http GET /currency]`. A
**refusal** is named by its status and what the service says it is:
`HTTP 404 order_not_found` from the body's `type` — not a URI — and
`NotFound order_not_found` from gRPC's code, as Go's `codes.String()` spells it
(`Canceled`), and the lowercased reason of the status's `ErrorInfo`. An HTTP request the service did not refuse is **answered** by
its status, `HTTP 201`, since a client reads the body of a 200 and not of a 204; a
gRPC call has one way to succeed and carries none. An event a
consumer did not acknowledge is `requeued` or `dropped`. A job or a command that
throws is named by the short name of what it threw — `RuntimeException` — and a
command that exits otherwise than with 0 by `exit <code>`.

**Fields** are leaf paths, arrays folded into `[]`: `items[].sku`. A null or an empty
container carries none. An input's `fields` are those of every case of it; a branch's
`sent` are those of what it sent, by message; an output's `fields` are those of every
case that sent it. An input's `needs` names, by message it sends, the fields carried
in every case of the answered branches sending the message and in no case of the
others: anything weaker is the fixtures' habits.

An output's `answers` are what the neighbour's stand-in answered it in every case, named
as an input's: `HTTP 200`, `HTTP 404 invoice_not_found`, `NotFound order_not_found`; `OK`
for a gRPC call that was not refused, `no answer` for an HTTP request left without one.
An event has none.

A run narrowed to some cases writes nothing: it saw part of the service. Every whole
run rewrites the record whole, a failing one included, and nothing in it is written by
hand.

Inputs are sorted by message, branches by what they sent, spelled, with
` (answered <status>)` or ` (refused <refusal>)` after it, the sequences of a
`together` by their spelling, cases, fields, outputs, answers and the keys of
`needs` and `sent` by bytes. Keys in a mapping keep the order above.

## tests/checks.yaml — `specrig: checks/1`

What a service's boot is checked against, read from its code beside
`surface.yaml`. `specrig-flows` does not read it.

```yaml
specrig: checks/1
service: reminders
settings:
  - Billing:BaseUrl
  - ConnectionStrings:Rabbit
optional:
  - Reminders:Limit
sections:
  - Billing
consumers:
  - Reminders.InvoicesPaid
```

`settings` are read with no fallback, `optional` with one, `sections` whole;
`consumers` are what binds a queue and so has to run in a case. Each stack names
them as its code reads them:

| stack | settings, optional | sections | consumers |
|---|---|---|---|
| .NET | configuration keys: `Billing:BaseUrl` | the sections read whole | the hosted services |
| PHP | environment variables: `BILLING_URL` | none | the console commands |

Laravel's `env()` always falls back, to null if to nothing else, so a Laravel
service has only `optional`; Symfony's `%env(X)%` without a `default:` processor and
`#[Autowire(env: 'X')]` are `settings`.

## specrig.yaml

Beside the service, what neither the records nor the tools can learn from the
code.

```yaml
guard: [dotnet, specrig]
flows:
  clients:
    Shop.Billing: billing
  prefixes:
    - transport/http.router.prefix
agents:
  areas:
    events:
      paths: [../../shared/api/events/]
      modes: [spec, platform]
```

| key | what |
|---|---|
| `guard` | the service's tool, as its arguments, which prints the service's [rules](guard.md#rules1); it marks the directory as a service |
| `flows.clients` | the host of a client the set cannot tell |
| `flows.prefixes` | the group prefixes configuration sets |
| `agents.areas` | the service's own [areas](guard.md#areas), and replacements for the defaults its tool ships |

A `flows` key that is not needed fails the check rather than lingers.

## The trace

The fixtures under `fixtures/records/` hold runs as a writer traces them — the
input to the record — so a writer in any language can run the same files.

```json
[
  {
    "case": "orders.feature: An order the shop does not have is refused",
    "records": [
      { "seq": 1, "dir": "in", "kind": "http", "name": "GET /orders/{id}", "step": "Action", "error": "HTTP 404 order_not_found" }
    ]
  }
]
```

| field | what |
|---|---|
| `case` | `<feature file>: <scenario title>`; each row of an outline's examples is a case of its own, titled with every `<column>` filled from the row |
| `seq` | the order the records were made in, across the case |
| `dir` | `in` for what reached the service, `out` for what it sent |
| `kind`, `name` | the message, as the table above names it |
| `step` | what the step that was acting is for: `Context` for a `Given`, `Action` for a `When`, `Outcome` for a `Then` |
| `request` | the body, decoded; its leaf paths are the fields |
| `error` | the refusal, the service's own or, of an `out` call, the neighbour's, named as above |
| `answered` | what an HTTP input or an `out` call was answered with, named as above |
| `round` | the round of answers an `out` call was answered in, from a writer whose stand-ins answer in rounds |
| `threads` | the thread a record was made on, then the one that started it, and so on as far as the writer knows, from a writer that tells threads apart |

`<name>.trace.json` is a whole run, and `<name>.flows.yaml` the record it comes out
as, byte for byte. A writer runs every fixture but one holding what it never sees:
`threads` for a writer that cannot tell threads apart, `round` for one whose
stand-ins do not answer in rounds, `answered` on an input for one that takes no HTTP
input.
