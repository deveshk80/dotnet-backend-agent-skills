# Question bank (.NET backend)

Ask a question only when its **Ask only if** condition holds. Offer the **Suggest** answer
first. Reword to fit what you found: quote real paths and names from the scan.

At most 12 in total. If more qualify, priority is: Q1, Q3, conflicts (Q2, Q4, Q6), Q10, Q11,
then the rest.

## Project basics

**Q1. Purpose.** "In one sentence, what does this service do, and who or what calls it?"
- Ask only if: always, unless an existing agent file or the README already says so clearly.
- Suggest: a sentence drafted from the README / project names, for the user to correct.

**Q2. Layout for new code.** "New code follows which pattern: `<pattern A at path>` or `<pattern B at path>`?"
- Ask only if: the scan found more than one layout pattern.
- Suggest: the pattern used by most recent or most code.

**Q3. Tests for new code.** "When an agent adds an endpoint or a feature, what tests do you
expect it to add: unit, functional/integration (e.g. `<functional test project found>`), both,
or none unless asked?"
- Ask only if: always. Existing test projects show *where* tests go, not *what you expect*
  an agent to add, so this is an expectation question, not a fact the scan can settle.
- Suggest: what the existing test projects imply (e.g. "a functional test per new endpoint").

## Choices for new code

**Q4. Data access.** "New data access uses: EF Core / Dapper / match the surrounding code?"
- Ask only if: both EF Core and Dapper are present.

**Q5. Calling other services.** "When new code calls another HTTP service, use:
`Microsoft.Extensions.Http.Resilience` (standard handler) / Polly directly / no retries?"
- Ask only if: there are outgoing HTTP calls and no clear single approach.
- Suggest: what the existing `AddHttpClient` registrations use; otherwise the built-in
  resilience handler.
- Also note (no question needed): create clients through `IHttpClientFactory` / typed
  clients, not `new HttpClient()` per call or one client held for ever in a singleton.

**Q6. Errors from the API.** "Errors returned to callers use: `ProblemDetails` / the shape
in `<path>` / something else?"
- Ask only if: the scan found more than one shape, or none.

**Q7. Logging.** "Any fields every log line or event must carry (e.g. correlation ID,
tenant ID, order ID)? Any data that must never be logged?"
- Ask only if: always worth one question unless an agent file already covers it.

## Reliability (from this repository's skills)

**Q8. Duplicate messages.** "Messages can be delivered more than once. Must every handler
be safe to run twice? How do you dedupe: `<store found>` / message ID table / natural
idempotency / not needed?"
- Ask only if: a messaging package is present.
- Also note when relevant: one bad message must not stop the receive loop; settle
  (complete, abandon, dead-letter) after the work is recorded.

**Q9. Background work.** "Is adding a new `BackgroundService` OK, or should background
work use `<job library found>` / something else?"
- Ask only if: workers or a job library are present.
- Also note: services with a scoped lifetime (like `DbContext`) are resolved from a new
  scope per unit of work, not injected into the worker's constructor.

## Boundaries

**Q10. Never without asking.** "What must an agent never do here without asking you first?"
(multi-select)
- Options: add or upgrade packages · create or edit EF migrations · change public API
  contracts (routes, request/response shapes) · edit CI/CD files · change production
  config · delete or skip tests · other.
- Ask only if: always.
- Suggest: the first four.

**Q11. Definition of done.** "Before saying a task is done, an agent should run: `<commands from CI>`. Right?"
- Ask only if: always (confirming is quick). Use the commands found in CI or build scripts.

**Q12. Known pitfalls.** "Anything agents keep getting wrong in this project?" (free text, optional)
- Ask only if: always, last.

## Questions not to ask

- Anything the scan answered with no conflict (target framework, test framework, which broker).
- General C#/.NET style the model already follows, or that `.editorconfig` and analyzers enforce.
- Preferences that don't change how code is written (editor, OS, git client).
