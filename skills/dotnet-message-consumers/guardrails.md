# Guardrails: dotnet-message-consumers

A short always-on version of this skill. Paste the **Snippet** section into the
instruction file your agent always reads:

| Agent | File |
|---|---|
| Claude Code | `CLAUDE.md` |
| GitHub Copilot | `.github/copilot-instructions.md` |
| Codex, Cursor and others | `AGENTS.md` |

These rules apply on every task, including ones where the skill doesn't load.
They only restate the skill; install the skill as well for the workflow, the
failure table and the tests.

Matches skill version 0.1.0. Re-copy the snippet when you update the skill.

## Snippet

### .NET message consumers

- Treat every queue message as deliverable more than once: deduplicate on a trusted identifier, or make the side effect idempotent, before charging, emailing or writing.
- Settle in this order: do the work, record it as processed, then complete the message. Never complete a message before its work succeeds.
- Dead-letter malformed messages immediately, and failing messages after a bounded number of deliveries; never drop a message silently or retry it for ever.
- Catch errors from completing, abandoning or dead-lettering a message (such as a lost lock) separately; log them and keep the receive loop running.
- Only cancellation may end the receive loop; no exception from one message may escape `ExecuteAsync`.
- Don't retry a non-idempotent call (such as a payment) after an unknown outcome without an idempotency key.
- Never deserialize message bodies with payload-chosen types (`TypeNameHandling.All` or `Auto`).
