# Headless runbook: Claude Code (`claude -p`)

**Status:** harness built and self-tested 2026-11-28. **No real agent run yet.**
The first real run must happen from the maintainer's terminal, where `claude` is
logged in.

This is the primary, repeatable evaluation path (Q1 revision, 2026-11-28). It
replaces the manual VS Code protocol for scenario runs. Free-tier agents remain
secondary spot checks with the model labelled "not controlled".

## What the runner does

`tools/eval/run_claude.py` runs each scenario × arm × run as follows:

1. Copies the benchmark fixture to a fresh workspace **outside the repository**
   (default `$TMPDIR/eas-evals/`), applies the reference fix where the scenario
   starts healthy, removes `tests/` for the review scenario, and scrubs answer
   annotations (`tools/phase1/scrub_run_copy.py`).
2. For the `full` arm, copies the skill to `.claude/skills/dotnet-di-lifetimes/`.
3. Verifies the starting state (4 failed / 2 passed, or 6 passed, or build only),
   then commits it to a private git repo so the agent's diff is exact.
4. Runs `claude -p` with:
   - `--model <pinned>`, plus optional `--effort`
   - `--output-format stream-json --verbose`: every tool call is logged
   - `--setting-sources project --strict-mcp-config`: no user settings or MCP servers
   - `--no-session-persistence`: runs don't clutter your resume list
   - `--permission-mode dontAsk` with an allow-list: workspace-scoped file tools,
     `dotnet` build/test/run/restore and read-only git. Shell readers (`cat`,
     `find`, `grep`, `ls`), web tools and subagents are denied
   - credential-like environment variables removed; evidence scrubbed of
     secrets (see `docs/security.md` → "Evaluation harness")
   - `--disable-slash-commands` for the `none` and `generic` arms, so no skill
     of any kind is available
5. Re-runs the scenario's deterministic checks itself, against the **original**
   test files (agent test edits are reverted before scoring and recorded).
6. Writes evidence and marks the run **invalid** when:
   - the resolved model doesn't match the requested model
   - the agent errored or timed out
   - the skill was visible in a no-skill arm, or not discovered in the full arm

## Commands

Check the harness first. This makes no model calls and takes about a minute:

```bash
python3 tools/eval/run_claude.py selftest
```

One real run, to confirm login and model resolution:

```bash
python3 tools/eval/run_claude.py run --model haiku --scenario dev-fix-captive-dependency --arm full --runs 1
```

Full matrix for one model (5 scenarios × 3 arms × 3 runs = 45 runs). With
the default `--max-runs 15`, this takes three invocations of the same command:

```bash
python3 tools/eval/run_claude.py run --model haiku --runs 3
```

Re-running the same command **skips** finished runs, so the matrix resumes
where it stopped. Summarize at any time:

```bash
python3 tools/eval/run_claude.py summarize ~/eas-evidence/claude-code
```

## Evidence layout

```text
~/eas-evidence/claude-code/<scenario>/<arm>/<model>/run-NN/
  prompt.md      exact prompt
  stream.jsonl   full stream-json log, home directory replaced by ~
  final.diff     agent's changes against the starting commit
  answer.md      final message (score the review rubric from this)
  checks.log     output of the post-run dotnet commands
  result.json    model, versions, activation evidence, checks, validity
```

Evidence stays outside the repository by default. Copy the runs a report cites
into `evals/reports/attestations/<date>/`, so others can inspect them.

## Activation

A run counts as activated when the stream log shows the `Skill` tool invoked
for this skill, or a tool call that reads a file under
`skills/dotnet-di-lifetimes/`. This is direct evidence, unlike the citation
proxy used in the Copilot runs.

## Usage limits (protecting your plan)

On a Claude subscription, runs count against plan usage limits, not dollars.
The runner is conservative by default, so one command can't exhaust your
allowance:

| Guard | Default | Flag | What happens |
|---|---|---|---|
| Runs per invocation | 15 | `--max-runs` | Stops; rerun the same command to continue where it left off |
| Per-run budget | $2.00 notional | `--max-run-usd` | Passed to `claude --max-budget-usd`; the agent stops when it hits it |
| Total per invocation | $15.00 notional | `--max-total-usd` | No new run starts once recorded cost reaches it |
| Rate or usage limit | always on | none | Any 429/529, budget stop or "usage limit reached" message **stops the whole matrix immediately** |
| Consecutive errors | 2 | `--max-consecutive-errors` | Stops; avoids retry loops on login or config problems |
| Pause between runs | 30 s | `--pause` | Spreads load, so the plan's short-window rate limits aren't hit |
| Wall-clock per run | 600 s | `--timeout` | Kills the agent; run recorded as invalid |
| Subagents | denied | none | `Agent`/`Task` tools are blocked; they multiply usage |

Runs stopped by a limit, an agent error or a model mismatch are not results.
They're moved to `<out>/_aborted/` and retried on the next invocation. The
startup line prints the plan (`N runs, M pending, at most K now`) before
anything is spent.

`total_cost_usd` is the client's notional figure. It's used for the caps and
recorded per run for comparison; it isn't what a subscription bills.

Suggested pacing:

1. Haiku, 15 runs per session, three sessions → summarize.
2. Sonnet the same way, only if the Haiku result is worth extending.
3. Opus only if your usage allows; consider `--runs 1` to scout first.

Check your remaining allowance with `/usage` in an interactive `claude`
session before starting a batch.

## Troubleshooting

**"Credit balance is too low" / `STOPPED: Claude Code's Anthropic login has no API credits`**

The runner passes `--setting-sources project`, so your user settings
(`~/.claude/settings.json`) are ignored. That includes any `env` block that sets
`ANTHROPIC_BASE_URL`, `ANTHROPIC_AUTH_TOKEN` or model remaps such as
`ANTHROPIC_DEFAULT_HAIKU_MODEL`. This is deliberate: a proxy that maps `haiku`
to another vendor's model would make the results meaningless. Claude Code then
uses its own Anthropic login, and the error means that login is an API
(Console) account without credits.

Fix one of these ways, then rerun the same command:

1. Log Claude Code in with your subscription: run `claude`, type `/login`, and
   choose the Claude account with a Pro/Max subscription.
2. Or add credits to the Console account it's logged in with.

Check which login a run used: `result.json` → `agent.init.api_key_source`
(`none` means Claude Code's own login, not an API key).

**`model mismatch: requested haiku, got …`**

Something remapped the model, for example `ANTHROPIC_MODEL` or a proxy in your
shell environment. The run is invalid and is retried on the next invocation.
Unset the variable for the runner's shell.

**Billing and rate limits versus the per-run budget**

| Stop | Effect |
|---|---|
| Billing error | Whole matrix stops; run parked in `_aborted/` and retried later |
| Rate or usage limit | Whole matrix stops; run parked and retried after the limit resets |
| `--max-run-usd` hit | Only that run is invalid (kept, not retried); the matrix continues |

## Known limitations

- **The agent's code runs on your machine.** MSBuild can execute commands, so
  prefer a VM, container or separate macOS user with no access to your keys or
  other repositories (`docs/security.md` → "Evaluation harness").
- Built-in Claude Code skills (for example `code-review`, `simplify`) are present
  in the `full` arm because `--disable-slash-commands` would also remove the
  skill under test. `result.json` records the full list.
- Auto-memory isn't disabled, but every run uses a new workspace path, so no
  memory carries between runs.
- Deterministic checks don't detect the "single process-lifetime scope" fix
  in the held-out scenario. `creates_scope` is a hint only; read the diff.
- Rubric scores are still human-assigned from `answer.md` and `final.diff`.
- Results are valid for the recorded Claude Code version and model only.
