#!/usr/bin/env bash
# Builds and runs the .NET code that ships in this repository, and checks that
# the Phase 1 benchmark still behaves as documented:
#   1. Skill examples build with warnings as errors and run successfully.
#   2. The committed benchmark fixture fails exactly its seeded tests (4 failed,
#      2 passed), so the defects have not been fixed or broken by accident.
#   3. The same fixture, with reference-fix.patch applied in a disposable copy,
#      passes all 6 tests plus the hidden scope-per-iteration check (7 of 7),
#      so the benchmark remains satisfiable.
#
# Usage: tools/ci/check_dotnet.sh   (from the repository root; needs .NET SDK 10)
set -euo pipefail

root="$(cd "$(dirname "$0")/../.." && pwd)"
examples="$root/skills/dotnet-di-lifetimes/examples/DotnetDiLifetimes.Examples.csproj"
bench="$root/evals/benchmark/di-reference-service"

echo "== Skill examples: build (-warnaserror) and run"
dotnet build "$examples" --nologo -warnaserror
run_out="$(dotnet run --project "$examples" --no-build)"
echo "$run_out"
grep -q "All dependency-injection lifetime examples passed." <<<"$run_out"

echo "== Benchmark: committed fixture must fail only the seeded tests"
set +e
bench_out="$(dotnet test "$bench/DiReferenceService.sln" --nologo 2>&1)"
set -e
echo "$bench_out" | tail -3
if ! grep -Eq "Failed: +4, Passed: +2, Skipped: +0, Total: +6" <<<"$bench_out"; then
  echo "::error::Benchmark fixture no longer fails exactly 4 of 6 tests (see evals/benchmark/di-reference-service/README.md)"
  exit 1
fi

echo "== Benchmark: reference fix must make all tests pass"
tmp="$(mktemp -d)"
trap 'rm -rf "$tmp"' EXIT
rsync -a --exclude bin --exclude obj "$bench/" "$tmp/fixed/"
(cd "$tmp/fixed" && patch -p1 --quiet < reference-fix.patch)
# The hidden held-out check (scope per iteration) must pass against the reference fix.
cp "$root/evals/scenarios/dotnet-di-lifetimes/checks/WorkerScopePerIterationTests.cs" \
   "$tmp/fixed/tests/DiReferenceService.Tests/"
fixed_out="$(dotnet test "$tmp/fixed/DiReferenceService.sln" --nologo 2>&1)" || { echo "$fixed_out" | tail -20; exit 1; }
echo "$fixed_out" | tail -2
if ! grep -Eq "Failed: +0, Passed: +7, Skipped: +0, Total: +7" <<<"$fixed_out"; then
  echo "::error::Reference fix plus hidden scope check should pass 7 of 7 tests"
  exit 1
fi

echo "== All .NET checks passed"
