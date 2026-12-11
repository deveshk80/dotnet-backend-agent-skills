# AGENTS.md template

Fill this in from confirmed facts and answers. Remove any section or line with nothing
project-specific. Replace every `<…>`; never leave a placeholder in the written file.
Target: under about 150 lines.

````markdown
# AGENTS.md — <project name>

> Written with the project-context skill on <YYYY-MM-DD> from a scan of the code and
> answers from the maintainer. Edit freely. Re-running `/project-context update` keeps
> the "Your notes" section unchanged.

## What this is

<Q1 answer, one or two sentences.>

## Layout

- <project path> — <what it is (API / worker / tests)>
- New features go in <path pattern>. Copy the shape of <representative file>.

## Build and check

Run before saying a task is done:

```bash
<build command>
<test command>
<format/lint command, if any>
```

<Services tests need (e.g. Docker for Testcontainers), if any.>

## Conventions for new code

- Data access: <Q4 answer or the only library found>.
- Calling other services: <Q5 answer>; create clients through `IHttpClientFactory`.
- Errors returned to callers: <Q6 answer>, as in <example file>.
- Logging: <Q7 answer>.
- Packages: <"versions live in Directory.Packages.props", if central package management>.
- Tests: <Q3 answer and location>.

## Reliability rules

- <Q8: duplicate-message rule and how dedupe is done here.>
- <One bad message must not stop the receive loop; settle after the work is recorded.>
- <Q9: background work rule; new scope per unit of work for scoped services.>

## Ask before you

- <each Q10 item, one per line>

## Known pitfalls

- <Q12 answers, in the user's words>

## Your notes

<Leave empty on first write. Never changed by re-runs.>
````

## Rules for filling it

- One fact per bullet. Concrete beats complete.
- Cite real paths. A rule with a path to copy is followed far more reliably than a description.
- Don't restate general .NET advice or anything `.editorconfig` / analyzers already enforce.
- Don't include secrets, connection strings, hostnames or personal data.
- If an answer was "skip", omit the line. Don't invent a default.
