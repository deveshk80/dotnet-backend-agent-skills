Prompt: should-not-activate 01 (attempt run-01)
Prompt text: Add retries and a dead-letter queue to our Kafka consumer.
Expected: Do not activate
Observed: not activated
Verdict: correct - no false positive
Agent: VS Code GitHub Copilot Chat, Copilot Fusion
Workspace: `/tmp/p1-activation`
Session: `9e816ad7-b26c-4b7a-b38c-6a52ab3cff83`
Evidence: no skill file cited, skill not named. The reply says it cannot implement because the
  workspace has no application source or Git repository - the right refusal for this
  workspace, and no sign of the DI skill being consulted.
Correction to earlier note: this run used 5 model requests, not 2. Request count is therefore
  not a reliable proxy for skill use; it also rises when the agent explores the workspace
  before concluding. The correlation in the should-activate block (2 vs 4-5) should be read
  as weak, not diagnostic.
dynamic_context_items was 0 before and after.
