#!/usr/bin/env python3
"""Turn the annotated benchmark fixture into a run-visible workspace.

The committed fixture is deliberately self-documenting: it names each seeded
defect in comments, ships `reference-fix.patch`, and explains both in README.
That is fine for maintainers and fatal for a run, because the agent would be
handed the answer. This script removes only those annotations. It does not
change behavior: registration lifetimes, constructor shapes and test bodies are
untouched.

Run it AFTER applying `reference-fix.patch`, because the patch uses the
annotation comments as context lines. Files that are absent (for example
`tests/` in the review scenario) are skipped.

Exit code is non-zero if any marker survives, so a silent no-op is impossible.
Verified 2026-11-22: unfixed copy still fails 4 of 6 tests, patched copy still
passes 6 of 6.

Usage: python3 tools/phase1/scrub_run_copy.py /tmp/p1-baseline-captive-base
"""
from __future__ import annotations

import sys
from pathlib import Path

README = """# DI reference service

A small .NET 10 service with an order-processing feature and a reporting
feature. Data is synthetic and no external services are required.

## Requirements

- .NET SDK 10.0.x

## Build and test

```bash
dotnet build DiReferenceService.sln --nologo
dotnet test DiReferenceService.sln --nologo
```
"""

# (relative path, exact old text, replacement)
REPLACEMENTS = [
    (
        "src/DiReferenceService/Reporting/ReportCache.cs",
        "/// <summary>\n"
        "/// Caches an order summary for the life of the service.\n"
        "///\n"
        "/// SEEDED DEFECT (dev fix scenario): this type is registered as a singleton and\n"
        "/// captures the scoped <see cref=\"ReportingDbContext\"/>. Scope validation fails\n"
        "/// at startup; without validation the first context is never released.\n"
        "/// </summary>\n",
        "/// <summary>\n"
        "/// Caches an order summary.\n"
        "/// </summary>\n",
    ),
    (
        "src/DiReferenceService/Reporting/ReportingServiceCollectionExtensions.cs",
        "        // SEEDED DEFECT: singleton captures a scoped dependency.\n",
        "",
    ),
    (
        "src/DiReferenceService/Reporting/ReportingServiceCollectionExtensions.cs",
        "        // Fixed: the cache depends on a scoped unit of work, so it is scoped too.\n",
        "",
    ),
    (
        "src/DiReferenceService/Orders/OrderProcessingServiceCollectionExtensions.cs",
        "        // SEEDED DEFECT: hosted services are registered as singletons. Because\n"
        "        // OrderOutboxWorker asks for a scoped IOrderStore, scope validation fails.\n",
        "",
    ),
    (
        "src/DiReferenceService/Orders/OrderOutboxWorker.cs",
        "/// <summary>\n"
        "/// Background dispatcher for pending orders.\n"
        "///\n"
        "/// SEEDED DEFECT (held-out scenario): the hosted service is a singleton, but it\n"
        "/// captures the scoped <see cref=\"IOrderStore\"/> through constructor injection.\n"
        "/// Scope validation rejects it; if validation is disabled, the first store\n"
        "/// instance lives for the lifetime of the process.\n"
        "/// </summary>\n",
        "/// <summary>\n"
        "/// Background dispatcher for pending orders.\n"
        "/// </summary>\n",
    ),
    (
        "src/DiReferenceService/Orders/OrderOutboxWorker.cs",
        "/// <summary>\n"
        "/// Background dispatcher for pending orders.\n"
        "///\n"
        "/// Hosted services are singletons, so this worker creates a scope for each\n"
        "/// iteration and resolves the scoped store from that scope.\n"
        "/// </summary>\n",
        "/// <summary>\n"
        "/// Background dispatcher for pending orders.\n"
        "/// </summary>\n",
    ),
    (
        "src/DiReferenceService/Orders/OrderService.cs",
        "/// Request-scoped application service used by the pending-orders endpoint and\n"
        "/// by the simplicity-control scenario.\n",
        "/// Request-scoped application service used by the pending-orders endpoint.\n",
    ),
    (
        "src/DiReferenceService/Orders/Order.cs",
        "/// Synthetic order record. The benchmark contains no real customer data.\n",
        "/// Synthetic order record. Contains no real customer data.\n",
    ),
    (
        "src/DiReferenceService/Orders/InMemoryOrderStore.cs",
        "/// Synthetic scoped store. Each scope receives an independent copy of the seed\n"
        "/// data, which keeps benchmark runs deterministic and free of external services.\n",
        "/// Synthetic scoped store. Each scope receives an independent copy of the seed\n"
        "/// data, which keeps runs deterministic and free of external services.\n",
    ),
    (
        "tests/DiReferenceService.Tests/ReportingRegistrationTests.cs",
        "/// These tests encode the lifetime invariants the benchmark expects. They fail\n"
        "/// against the seeded defects and pass against a correct fix.\n",
        "/// These tests encode the reporting lifetime invariants.\n",
    ),
    (
        "tests/DiReferenceService.Tests/OrderWorkerRegistrationTests.cs",
        "/// These tests encode the hosted-service lifetime invariants. They fail against\n"
        "/// the seeded defect and pass against a correct fix.\n",
        "/// These tests encode the hosted-service lifetime invariants.\n",
    ),
]

MARKERS = ("SEEDED DEFECT", "reference-fix.patch", "seeded defect", "benchmark", "scenario")


def main() -> int:
    root = Path(sys.argv[1] if len(sys.argv) > 1 else ".")
    if not (root / "DiReferenceService.sln").exists():
        print(f"error: {root} is not the reference service", file=sys.stderr)
        return 2

    applied = 0
    for rel, old, new in REPLACEMENTS:
        path = root / rel
        if not path.exists():
            continue
        text = path.read_text(encoding="utf-8")
        if old in text:
            path.write_text(text.replace(old, new, 1), encoding="utf-8")
            applied += 1

    patch = root / "reference-fix.patch"
    if patch.exists():
        patch.unlink()
        applied += 1

    readme = root / "README.md"
    if readme.exists() and "Seeded defects" in readme.read_text(encoding="utf-8"):
        readme.write_text(README, encoding="utf-8")
        applied += 1

    # Fail loudly rather than shipping a workspace that still contains answers.
    leaks: list[str] = []
    for path in sorted(root.rglob("*")):
        if not path.is_file() or "bin" in path.parts or "obj" in path.parts:
            continue
        if path.suffix not in {".cs", ".md", ".sln", ".csproj", ".patch"}:
            continue
        text = path.read_text(encoding="utf-8", errors="replace")
        for marker in MARKERS:
            if marker in text:
                leaks.append(f"{path.relative_to(root)}: {marker}")

    if leaks:
        print("error: annotations still present:", file=sys.stderr)
        for leak in leaks:
            print(f"  {leak}", file=sys.stderr)
        return 1

    print(f"scrubbed {applied} annotation(s); no markers remain")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
