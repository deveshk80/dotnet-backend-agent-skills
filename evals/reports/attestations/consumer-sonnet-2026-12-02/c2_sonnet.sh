#!/usr/bin/env bash
# C2: dotnet-message-consumers on Sonnet. Consumer probes + C1 scenarios, both arms, 3 runs each.
set -u
R="~/Documents/Github development codes/engineering-agent-skills"
cd "$R"
P=~/eas-evidence/c2-sonnet-probes
C=~/eas-evidence/c2-sonnet-c1
for probe in mc-implement-charge-consumer mc-fix-duplicate-emails; do
  for arm in none dotnet-message-consumers; do
    python3 tools/eval/run_probes.py run --model sonnet --probe "$probe" --arm "$arm" --runs 3 --out "$P" --pause 10 || echo "PROBE_BATCH_FAILED $probe $arm"
  done
done
python3 tools/eval/run_probes.py summarize "$P" > "$P/summary.md" 2>&1
python3 "$R/evals/reports/attestations/consumer-c1-2026-12-01/run_c1.py" "$R" "$C" --model sonnet --runs 3 --pause 10 || echo "C1_BATCH_FAILED"
echo "C2_ALL_DONE"
