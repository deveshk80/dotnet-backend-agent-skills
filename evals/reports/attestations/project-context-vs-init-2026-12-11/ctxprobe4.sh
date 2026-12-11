#!/bin/bash
# Verify each arm workspace's instruction file is loaded before the task runs.
Q='Without tools: quote the first line of the project instructions in your context (CLAUDE.md, and AGENTS.md if imported), and the logging rule if there is one. If none, reply NONE.'
for p in eshop jt ardalis; do for a in init pc; do
  printf '%-14s ' "$p/$a"
  (cd "$HOME/eas-work/pc-2026-12-11/$p/$a" && env -u ANTHROPIC_BASE_URL -u ANTHROPIC_AUTH_TOKEN claude -p "$Q" --model claude-sonnet-5-5 --setting-sources project --strict-mcp-config --tools "" 2>&1 | tr '\n' ' ' | cut -c1-160); echo
done; done
