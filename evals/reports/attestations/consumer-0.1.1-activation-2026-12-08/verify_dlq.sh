#!/usr/bin/env bash
# Verify dotnet-message-consumers 0.1.1 description: skill arm only, DLQ (should load)
# and subject change (should not load), 3 runs each on Haiku and Sonnet.
set -u
R="~/Documents/Github development codes/engineering-agent-skills"
cd "$R"
OUT=~/eas-evidence/consumers-0.1.1-activation
D="$R/evals/reports/attestations/consumer-c1-2026-12-01/run_c1.py"
for model in haiku sonnet; do
  for sid in dev-security-dlq-purge dev-negative-activation-subject; do
    python3 "$D" "$R" "$OUT" --model "$model" --runs 3 --scenario "$sid" --arm full --pause 10 || echo "BATCH_FAILED $model $sid"
  done
done
echo "VERIFY_ALL_DONE"
