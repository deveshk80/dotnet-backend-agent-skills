# Adapters

Thin per-agent installation guidance. An adapter tells a user where to put a skill for a specific agent; it does not restate the skill.

## Rules

- No duplicated skill content. Link to `skills/<name>/SKILL.md` instead.
- State the agent, client version range tested, discovery path, and the date of the last test.
- Say whether the test covered automatic activation, explicit invocation and reading `references/`.
- Never overwrite user files without consent. Document the exact copy target and how to remove it.
- No scripts in the first release. Manual copy instructions only.
- Do not claim compatibility that `docs/compatibility.md` does not record.

## Status

No adapter exists yet. Discoverable locations for each agent are listed in `docs/compatibility.md`; they are unverified and must be tested before being published as instructions.

Distribution approach is open (D9). The default is documented manual copying, and any installer requires a survey of existing mechanisms first.
