# Packs

A pack is a **manifest**, not a folder: a JSON file listing skill names that belong together.

## Schema

```json
{
  "name": "core-reliability",
  "description": "Consumer reliability and outbox skills.",
  "skills": ["reliable-message-consumer", "transactional-outbox-inbox"]
}
```

## Rules

- File name equals `name` (for example `packs/core-reliability.json`).
- `skills` is a non-empty list of existing skill directory names.
- No duplicates within a pack.
- A pack adds no new content. It only references skills that already exist and pass validation.
- Packs are optional. None exists: D18 (2026-12-02) keeps the skills separate with no pack, because the `dotnet-reliability` plugin already installs them together. Revisit at 4+ skills or when someone asks to install a subset.

The validator checks every `packs/*.json` file against the skills on disk. Do not create a pack that references planned skills.
