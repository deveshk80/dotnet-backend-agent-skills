# Design: `project-context` — interview the user, write the project's AI handbook

**Status:** DECIDED (D23, 2026-12-11). v0.1.0 skill: `skills/project-context/`, experimental, not yet compared with `/init` (section 9).
**Date:** 2026-12-11

## 1. Why

External feedback (2026-12-11), paraphrased: the problems our skills cover are general
software-engineering problems, and models already know .NET well. What models don't know is
*how a particular project wants things done*. Skills should capture that.

Our own evidence agrees: no measurable effect for `dotnet-di-lifetimes`, Sonnet 8/8 on the
first probe round, 10/10 on the security probes, and only Haiku gaps on message consumers
and `HttpClient` lifetime.

The maintainer has no team rules to write down, so instead of shipping *our* conventions,
we ship a tool that helps **each user write down theirs**.

## 2. What it does, in one paragraph

The user types one command in their agent chat (e.g. `/project-context`). The agent reads
the project, tells the user what it found, asks a short set of questions about things the
code can't tell it (preferences, intent, things to avoid), and writes one short file,
`AGENTS.md`, that every later agent session reads automatically. Running the command again
later updates the file instead of starting over.

## 3. What already exists, and how this is different

| Existing tool | What it does | Gap |
|---|---|---|
| Claude Code `/init` | Reads the repo, writes `CLAUDE.md` | Describes what *is* there; asks nothing |
| Copilot / Cursor instruction generators | Same idea for their own files | Same; each tool writes its own file |
| Hand-written `AGENTS.md` | Whatever the author writes | Most people don't know what to write |

**Our difference:** we ask about what the code can't show — which of two patterns is the
right one, which library to use for new code, what the agent must never do — and we know
which questions matter for a .NET backend. Our existing skills become questions
("Must message handlers be safe to run twice?") instead of lectures.

If a v1 turns out to be no better than `/init` in practice (section 9), we stop.

## 4. The flow

1. **Scan** — read the project quietly (section 5). No questions yet.
2. **Confirm** — show a short summary: "This looks like a .NET 10 Web API, EF Core +
   PostgreSQL, xUnit, feature folders. Anything wrong?" The user fixes mistakes in one reply.
3. **Ask** — only the questions the scan couldn't answer (section 6). Target: **≤ 12
   questions, about 5 minutes.** Multiple choice with a suggested answer, always with
   "skip" and "other". In Claude Code use the question tool; on other agents ask in chat,
   a few at a time.
4. **Write** — show the draft `AGENTS.md`, write it only after the user says yes (section 7).
5. **Update (later runs)** — re-scan, show what changed since last time, ask only about
   the changes (section 8).

## 5. Scan: what to detect in a .NET project

Read-only. No builds, no package restores, no network.

- **Shape:** `.sln`/`.slnx`, projects and their types (Web API, worker, class library,
  tests), `TargetFramework`, `global.json` SDK pin.
- **Build rules:** `Directory.Build.props`, `Directory.Packages.props` (central package
  management), `Nullable`, `TreatWarningsAsErrors`, `.editorconfig`.
- **Layout pattern:** layered (`Domain` / `Application` / `Infrastructure` / `Api`),
  feature folders / vertical slices (`Features/…`), or flat. Note when **more than one**
  pattern is present — that becomes a question.
- **Key packages** (from `.csproj` / central package file):
  - Data: EF Core (+ provider), Dapper; migrations folder present?
  - Messaging: MassTransit, NServiceBus, Azure.Messaging.ServiceBus, RabbitMQ.Client, Confluent.Kafka
  - HTTP and resilience: `IHttpClientFactory` usage, Refit, Polly, Microsoft.Extensions.Http.Resilience
  - Mediator and validation: MediatR, FluentValidation
  - Logging and telemetry: Serilog, OpenTelemetry
  - Tests: xUnit / NUnit / MSTest, assertion library, Testcontainers, WebApplicationFactory
- **Error style:** `ProblemDetails` usage, custom exception middleware, result types.
- **Operations:** Dockerfile, CI workflow files, health checks.
- **Existing agent files:** `AGENTS.md`, `CLAUDE.md`, `.github/copilot-instructions.md`,
  `.cursor/rules`. If present, read them and treat them as the starting point.

## 6. Questions (draft bank)

Each question has a condition — ask it **only if** the scan couldn't settle it. Each has a
suggested default. Wording below is draft.

**Project basics**
1. *What is this service for, in one sentence?* (Always ask — the code never says why.)
2. *Two layout styles found (layers in `Orders/`, feature folders in `Billing/`). Which
   should new code follow?* — only if mixed.
3. *Where do new tests go, and what kind do you want for a new feature?* (unit / integration
   with Testcontainers / both) — only if unclear from existing tests.

**Choices for new code**
4. *Data access for new code:* EF Core / Dapper / follow the surrounding code — only if both found.
5. *Calling other services:* which resilience approach (built-in .NET resilience / Polly /
   no retries)? — only if HTTP calls exist and no clear choice.
6. *Errors returned from the API:* ProblemDetails / custom shape (show example) — only if
   mixed or none found.
7. *Logging:* structured fields you always include (e.g. `OrderId`, correlation ID)?

**Reliability (from our existing skills)**
8. *Messages can arrive twice. Must handlers be safe to run twice, and how do you dedupe?*
   — only if a messaging package is present.
9. *Background work:* is a new `BackgroundService` OK, or is there a preferred host/job
   library? — only if workers exist.

**Boundaries**
10. *What must the agent never do without asking?* Multi-select: add packages, change
    migrations, change public API contracts, edit CI, touch `appsettings.Production.json`, other.
11. *How do you check work is done?* Suggest the commands found (`dotnet build`,
    `dotnet test`, format check); user confirms or edits.
12. *Anything the agent keeps getting wrong in this project?* (Free text, optional.)

## 7. Output

**`AGENTS.md` at the repo root** — read by many agents (Codex, Copilot coding agent,
Cursor and others). Rules:

- **Short:** aim for under 150 lines. Long files get less attention.
- **Concrete:** each rule says what to do and gives one tiny example or a path to copy
  ("New endpoints: copy the shape of `src/Api/Features/Orders/CreateOrder.cs`").
- **Sections:** Purpose · Layout · How to build and test · Conventions for new code ·
  Reliability rules · Never do without asking · Known pitfalls.
- **Generated vs hand-written:** a visible line at the top says which run wrote the file, and a
  final "Your notes" section is never changed by re-runs. No hidden HTML comments: agents read
  them but people don't see them, so we keep everything visible.

**Pointers for agents that don't read `AGENTS.md` directly:**

- `CLAUDE.md` containing `@AGENTS.md` (Claude Code import). If `CLAUDE.md` already exists,
  add the line; never overwrite.
- `.github/copilot-instructions.md`: offer a one-line pointer; only if the user uses Copilot.

**Never overwrite** an existing file silently: show the diff and ask first.

## 8. Re-running (keeping it fresh)

The doc goes stale when the project changes. On a later run:

- Re-scan and compare with what `AGENTS.md` says (new packages, new projects, a layout
  that no longer matches, build commands that changed).
- Show only the differences and ask only about those.
- Optionally, a light check the user can run any time: "Does `AGENTS.md` still match the
  code?" — read-only, reports mismatches, changes nothing.

## 9. How we'll know it works (small, per D16)

No new eval tooling. Manual and small:

- **3 projects:** one of the maintainer's own, plus two public .NET backends (e.g. a
  sample app and one real-world service).
- For each: run `/init` alone vs. our command, then give the agent the same 3 ordinary
  tasks ("add an endpoint", "add a queue handler", "add a test").
- **Yes/no checks per task:** right folder? right library? right error shape? ran the right
  test command? respected the "never do" list?
- **Also record:** number of questions asked, minutes spent, and whether the maintainer
  would keep the file.

Ship v1 only if our file wins on the checks for at least 2 of 3 projects.

## 10. Packaging

- A new skill in this repo, e.g. `skills/project-context/SKILL.md`, user-invoked (the user
  runs it by command; it should not load on its own — check the current Claude Code
  frontmatter option for this before building).
- The .NET question bank and scan list in `references/` files, so other stacks can be
  added later as separate files.
- Same copy-install guides as the other skills for Copilot, Codex and Cursor.
- The scan and write steps are instructions to the agent, not scripts (consistent with D9:
  no scripts).

## 11. Not in v1

- Languages other than .NET (design leaves room; build later if v1 works).
- Team-wide sync, shared config servers, or anything with network access.
- Auto-updating `AGENTS.md` without the user running the command.
- Enforcing rules (linters, CI checks). v1 only writes guidance.

## 12. Decisions (D23, 2026-12-11)

1. **Name and command:** `project-context`.
2. **Scope:** .NET backend projects only for v1; other stacks later as separate reference files.
3. **Existing three skills:** keep shipping unchanged; reuse their rules as interview questions.
4. **Where it lives:** this repository, a new skill in the same plugin.
5. **Knowledge probe rounds:** paused, including the unmerged third round.
