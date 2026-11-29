# dotnet-reliability-skills

Agent skills that help AI coding agents (Claude Code, GitHub Copilot, Codex,
Cursor) avoid reliability mistakes in .NET backend code.

*Community project; not affiliated with or endorsed by Microsoft or the .NET Foundation.*

**Status:** v0.1, one **experimental** skill. Results are published below,
including where the skill didn't make a difference.

## What it prevents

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

The skill loads when a task looks relevant. It explains when each lifetime fits,
how to fix the common errors, and how to test lifetimes with validation turned on.

## Install

**Claude Code:**

```bash
claude plugin marketplace add deveshk80/dotnet-reliability-skills
```

```bash
claude plugin install dotnet-reliability@dotnet-reliability-skills
```

**Copilot, Codex, Cursor, or Claude Code without the plugin:** copy
`skills/dotnet-di-lifetimes/` into your project's skill folder. The
[install guide](adapters/README.md) has the exact folder for each agent, how to
remove it, and which agents have been tested.

**Optional always-on rules:** skills don't load on every question, so the most
important rules are also available as a short snippet for `CLAUDE.md`,
`AGENTS.md` or `.github/copilot-instructions.md`:
[`guardrails.md`](skills/dotnet-di-lifetimes/guardrails.md).

Installs are pinned to the `v0.1.0` release, so new changes reach you only when you update.

## Does it help? What we measured

Honestly: **current models already get most DI-lifetime fixes right without
it.** We ran the same tasks with no skill, a one-line hint, and the full skill:

| Evaluation | Runs | Result |
|---|---|---|
| GitHub Copilot (VS Code), five tasks | 45 | Every arm passed the automated checks. The skill improved explanations, not correctness ([report](evals/reports/dotnet-di-lifetimes-2026-11-28.md)) |
| Claude Code, Haiku pinned, same tasks | 45 + 9 | No difference between arms once one task was fixed ([report](evals/reports/dotnet-di-lifetimes-claude-code-haiku-2026-11-28.md)) |
| Does the skill load? | — | Copilot loaded it on 7 of 12 prompts where it should, and on none of 10 where it shouldn't. Claude Code loaded it on 9 of 9 DI tasks and 0 of 6 unrelated ones |

What it does give you: the same rules applied every time, a checklist for
reviews, and the always-on snippet for questions where the skill doesn't load.
It doesn't make a strong model smarter.

**Where skills look more useful:** in no-skill probes across four reliability
topics, the only consistent failures were in **message consumers**. Haiku charged a
customer twice on a redelivered message, and let a lost message lock stop the
consumer, in 3 of 6 runs ([probe report](evals/reports/probes-2026-11-29.md)).
That's the next skill.

## Your agent got something wrong?

Open a ["My agent got it wrong" issue](.github/ISSUE_TEMPLATE/agent_failure.yml)
(on GitHub: **New issue → My agent got it wrong**). These reports decide what
comes next. Keep examples synthetic: no secrets, proprietary code or personal data.

## Limits

- One skill, labelled experimental: it hasn't had an outside .NET review yet.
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
