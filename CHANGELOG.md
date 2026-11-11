# Changelog

All notable changes to this project are documented here. Format based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/); versioning policy is not yet decided (D10). No release exists.

## [Unreleased]

### Added

- Phase-wise implementation plan (`docs/IMPLEMENTATION_PLAN.md`).
- Decision log with open decisions, adopted assumptions, consequences and research notes (`docs/decision-log.md`).
- Repository skeleton: `skills/`, `packs/`, `evals/`, `examples/`, `adapters/`, `tools/validate/`, `docs/`, `.github/`.
- Repository validator (`tools/validate/validate.py`) covering structure, naming, metadata, staleness, links, activation files, packs, adapters and secret patterns; 22 self-tests.
- CI workflow to run the validator and its self-tests (authored but not executed on a remote runner).
- Authoring guide, evaluation methodology, architecture, compatibility and security documentation.
- Community files: `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`, `SECURITY.md`, `SUPPORT.md`.
- Issue templates and pull-request template.

### Not yet present

- Any skill, benchmark scenario, activation result, evaluation report or compatibility test.
- `LICENSE` (D2 open).
- Final contributor terms (D3 drafted, not selected).
- Final public name (D11 open).

## Release policy

No version has been released. Versioning, breaking-change communication and experimental labeling are open decisions (D10). Do not tag or announce a release without maintainer approval.
