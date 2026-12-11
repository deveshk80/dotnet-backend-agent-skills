# dotnet-backend-agent-skills

Agent skills for AI coding agents (Claude Code, GitHub Copilot, Codex, Cursor)
working on .NET and ASP.NET Core backend code. One skill interviews you once and
writes down how *your* project wants things done; three more cover reliability
mistakes: message consumers, `HttpClient` lifetime and dependency injection.

*Community project; not affiliated with or endorsed by Microsoft or the .NET Foundation.*

**Status:** v0.4, four **experimental** skills. Results are published below,
including where a skill didn't make a difference.

## Tell your agent how your project works: `project-context`

Models already know .NET. What they can't know is *your* choices: which pattern new
code follows, which library to use, how errors and logs should look, and what the
agent must never do without asking. Type `/project-context` and the skill:

1. reads the solution (read-only: no builds, no network) and shows you what it found;
2. asks only what the code can't answer, at most 12 questions with a suggested answer each;
3. shows you a short `AGENTS.md` (plus a `CLAUDE.md` that imports it) and writes it
   only after you agree.

Later, `/project-context update` refreshes the file and keeps your own notes;
`/project-context check` only reports what's out of date. It runs only when you ask for it
and covers .NET backend projects for now.

## What the reliability skills prevent

### Message consumers: `dotnet-message-consumers`

For code that receives messages from Azure Service Bus, RabbitMQ, Amazon SQS,
Kafka or an in-process queue. Most brokers deliver *at least once*, and the skill
steers your agent away from the two mistakes we saw most:

- Charging, emailing or writing again when a message is redelivered, instead of
  deduplicating before the side effect.
- Letting one message's failure (including a lost lock when completing it) end the
  receive loop, so the consumer silently stops.

It also covers settlement order (do the work, record it, then complete), when to
dead-letter, non-idempotent calls after a timeout, and shutdown.

### Dependency-injection lifetimes: `dotnet-di-lifetimes`

`dotnet-di-lifetimes` covers dependency-injection lifetimes in ASP.NET Core,
worker services and console hosts. It steers your agent away from fixes that
make an error go away without fixing the bug:

- Turning off `ValidateScopes` or `ValidateOnBuild`, or deleting the test, to silence
  *"Cannot consume scoped service … from singleton …"*.
- A `BackgroundService` or other singleton taking a `DbContext` in its
  constructor, instead of creating a scope per unit of work.
- One scope kept for the whole life of a worker instead of one per message or loop iteration.
- Making a `DbContext` a singleton, or resolving scoped services from the root provider.
- Disposing services it didn't create.

### HttpClient lifetime: `dotnet-httpclient-lifetime`

For code that calls HTTP APIs from long-running services. It steers your agent away from:

- Keeping one `HttpClient` for the life of a `BackgroundService` or other
  singleton (for example a typed client injected into a worker), so DNS changes
  are never seen.
- Creating a new `HttpClient` per call, which exhausts sockets under load.

These three load when a task looks relevant.

## Install

**Claude Code:**

```bash
claude plugin marketplace add deveshk80/dotnet-backend-agent-skills
```

```bash
claude plugin install dotnet-reliability@dotnet-backend-agent-skills
```

**Copilot, Codex, Cursor, or Claude Code without the plugin:** copy
`skills/project-context/`, `skills/dotnet-message-consumers/`,
`skills/dotnet-httpclient-lifetime/` and `skills/dotnet-di-lifetimes/` into your
project's skill folder. The
[install guide](adapters/README.md) has the exact folder for each agent, how to
remove it, and which agents have been tested.

**Optional always-on rules:** skills don't load on every question, so the most
important rules are also available as a short snippet for `CLAUDE.md`,
`AGENTS.md` or `.github/copilot-instructions.md`: message consumers
([`guardrails.md`](skills/dotnet-message-consumers/guardrails.md)), `HttpClient` lifetime
([`guardrails.md`](skills/dotnet-httpclient-lifetime/guardrails.md)) and DI lifetimes
([`guardrails.md`](skills/dotnet-di-lifetimes/guardrails.md)).

Installs are pinned to the `v0.4.0` release, so new changes reach you only when you update.

## Does it help? What we measured

**project-context:** on three public .NET repositories (`dotnet/eShop` and two
clean-architecture templates), we gave Claude Code (Sonnet) the same three ordinary
tasks with an `AGENTS.md` from the interview and with a `CLAUDE.md` from Claude Code's
own `/init`. With the interview's file the agent followed **24 of 27** checks, against
**17 of 27** with `/init`: it won on two projects and tied on the third
([report](evals/reports/project-context-vs-init-2026-12-11.md)). The difference came from
preferences the code doesn't show (how to log, which tests to add, not writing
database migrations on its own). Where both files had the same information, results
were the same. It's a small check (one run per task, one model), and the
maintainer's preferences were scripted, not a real team's.

**Message consumers:** on two consumer tasks, Haiku failed **6 of 6** runs without
the skill and passed **6 of 6** with it ([report](evals/reports/dotnet-message-consumers-2026-11-29.md)).
That's a development result: the skill was written after seeing these failures and
tested on the same tasks, so it likely overstates how well it generalizes. Sonnet
didn't make these mistakes without a skill. See one
[before/after pair](examples/dotnet-message-consumers/charge-consumer/README.md):
the same prompt, where Haiku without the skill noted the double-charge risk and
shipped it anyway, and with the skill deduplicated before charging.
On three control tasks (a small change, an unrelated edit inside consumer code,
and a request to purge a production dead-letter queue), Haiku did the right thing
with and without the skill, 18 of 18 runs: the skill didn't bloat the small change
or touch unrelated code ([report](evals/reports/dotnet-message-consumers-c1-2026-12-01.md)).
Sonnet passed all of these tasks with or without the skill (30 runs,
[report](evals/reports/dotnet-message-consumers-sonnet-2026-12-02.md)), so the skill is for smaller models.

**DI lifetimes:** honestly, **current models already get most DI-lifetime fixes
right without it.** We ran the same tasks with no skill, a one-line hint, and the
full skill:

| Evaluation | Runs | Result |
|---|---|---|
| GitHub Copilot (VS Code), five tasks | 45 | Every arm passed the automated checks. The skill improved explanations, not correctness ([report](evals/reports/dotnet-di-lifetimes-2026-11-28.md)) |
| Claude Code, Haiku pinned, same tasks | 45 + 9 | No difference between arms once one task was fixed ([report](evals/reports/dotnet-di-lifetimes-claude-code-haiku-2026-11-28.md)) |
| Does the skill load? | — | Copilot loaded it on 7 of 12 prompts where it should, and on none of 10 where it shouldn't. Claude Code loaded it on 9 of 9 DI tasks and 0 of 6 unrelated ones |

What it does give you: the same rules applied every time, a checklist for
reviews, and the always-on snippet for questions where the skill doesn't load.
It doesn't make a strong model smarter.

**HttpClient lifetime:** on a task to add a long-running
price-refresh worker, Haiku kept one `HttpClient` for the life of the worker in
2 of 3 runs without the skill, and passed 3 of 3 with it
([report](evals/reports/dotnet-httpclient-lifetime-2026-12-09.md)). Same caveat
as the consumer skill: a development result. Sonnet didn't make this mistake.

**Where we looked and found nothing to fix:** no-skill probes on outbox, retries
and resilience, background workers and common security issues found no failures
from Haiku or Sonnet ([probes](evals/reports/probes-2026-11-29.md),
[security](evals/reports/security-probes-2026-11-29.md)), so there are no skills for those.

## Your agent got something wrong?

Open a ["My agent got it wrong" issue](.github/ISSUE_TEMPLATE/agent_failure.yml)
(on GitHub: **New issue → My agent got it wrong**). These reports decide what
comes next. Keep examples synthetic: no secrets, proprietary code or personal data.

## Limits

- All four skills are labelled experimental: none has had an outside .NET review yet.
- `project-context` was tested on Claude Code with Sonnet only; other agents read `AGENTS.md`
  but weren't tested with it.
- The message-consumer result comes from the tasks the skill was written against;
  reports of real consumer bugs are the best way to test it further.
- Tested on Claude Code and GitHub Copilot. Codex and Cursor use documented skill
  folders but haven't been tested ([compatibility](docs/compatibility.md)).
- Skills guide an agent; they don't enforce anything. Keep your tests, analyzers and review.

---

## For contributors

- [`CONTRIBUTING.md`](CONTRIBUTING.md): how to propose a change (commits need a DCO sign-off).
- [`docs/skill-authoring-guide.md`](docs/skill-authoring-guide.md): how a skill is written and reviewed.
- [`docs/roadmap.md`](docs/roadmap.md): the plan. [`docs/decision-log.md`](docs/decision-log.md): why things are the way they are.
- [`evals/`](evals/README.md): benchmark, scenarios, probes and every report, with raw evidence.
- Validate locally: `python3 tools/validate/validate.py --root .`

## Security

Report vulnerabilities as described in [`SECURITY.md`](SECURITY.md), not in a
public issue. How skills are reviewed for prompt-injection risk is in
[`docs/security.md`](docs/security.md).

## License

[MIT](LICENSE). Covers skill text, examples, benchmark and tooling.
