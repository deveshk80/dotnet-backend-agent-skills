# Copilot activation spot check: `dotnet-message-consumers` (roadmap C2)

A manual, free-tier check of whether GitHub Copilot in VS Code loads the
consumer skill when it should, and leaves it alone when it shouldn't. The model
is chosen by Copilot's router, so label every result **"model not controlled"**.
This is a spot check, not an evaluation: it uses the 10 prompts in
[`evals/activation/dotnet-message-consumers.md`](../activation/dotnet-message-consumers.md),
once each.

Expected time: about 30 minutes. Cost: none (free plan).

## 1. Set up a scratch workspace

Install **all three** skills, the way the plugin does. Then prompt 3 below (a DI
error) also checks that the consumer skill stays out of the other skill's topic.

```bash
REPO="$HOME/Documents/Github development codes/engineering-agent-skills"
mkdir -p /tmp/c2-activation/.github/skills
cp -R "$REPO/skills/dotnet-message-consumers" "$REPO/skills/dotnet-httpclient-lifetime" "$REPO/skills/dotnet-di-lifetimes" /tmp/c2-activation/.github/skills/
find /tmp/c2-activation/.github/skills -type d \( -name bin -o -name obj \) -prune -exec rm -rf {} +
code /tmp/c2-activation
```

## 2. Check discovery first

In Copilot Chat (agent mode), ask: **"List the skills you can use."**
`dotnet-message-consumers`, `dotnet-httpclient-lifetime` and `dotnet-di-lifetimes` must all be listed. If
not, stop: fix discovery before counting anything. Record the VS Code version,
Copilot Chat extension version and, if shown, the model name.

## 3. Run the prompts

For each of the 10 prompts in the activation sheet:

1. Start a **new chat**.
2. Paste the prompt exactly. Don't name the skill and don't follow up.
3. Record which skill, if any, loaded. Copilot shows a skill being read as a
   file reference or tool step. Record one of:
   - `automatic`: the consumer skill loaded without being named;
   - `other skill`: `dotnet-di-lifetimes` or `dotnet-httpclient-lifetime` loaded instead (say which);
   - `not activated`;
   - `unknown`: you couldn't tell from the UI. Don't guess.

## 4. Record the results

Fill the **Observed** column of the activation sheet, adding the date and
"Copilot free, model not controlled" in the status line. Then compute:

- should-activate: activated / 6
- should-not: not activated / 4 (a consumer-skill load on a should-not prompt
  is a false positive; record it)
- cross-activation: did another skill load on a consumer prompt, or the
  consumer skill on prompt 3 (DI)?

Add a row to the tested matrix in [`docs/compatibility.md`](../../docs/compatibility.md).
If you save screenshots, keep them out of the repository unless every one is
free of account names and personal details.

## Stop conditions

- Discovery fails: record it in `docs/compatibility.md` and stop.
- A prompt changes files in the workspace: note it; it doesn't count as activation.
