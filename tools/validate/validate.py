#!/usr/bin/env python3
"""Repository validator for dotnet-backend-agent-skills.

Runs locally and in CI. Never shipped inside a skill directory.

Checks (Phase 0):
  * skills/ exists and every skill directory has a SKILL.md
  * frontmatter parses (constrained YAML subset), name/description present
  * name format, length, directory match, uniqueness
  * metadata fields: domain, maturity, version, last-reviewed (+ tested-against rules)
  * last-reviewed is a valid date, not in the future, and not stale
  * SKILL.md size warning
  * no scripts/ directory inside a skill (first-release policy)
  * prompt-injection hygiene in skill files: no invisible/bidi characters,
    no download-piped-to-shell; HTML comments, encoded blobs and
    non-allowlisted external links are flagged for review
  * guardrails.md snippets: at most 10 rules, no URLs, code blocks,
    approval-skipping or permission changes
  * local Markdown links resolve and stay inside the repository
  * activation-test file exists for non-experimental skills
  * pack manifests (packs/*.json) reference existing skills
  * adapters/*.md are present and non-empty
  * secret scanning over repository text files

Usage:
    python3 tools/validate/validate.py [--root .] [--strict]
                                      [--max-skill-lines 500]
                                      [--stale-months 12]

Exit codes:
    0  no errors (warnings allowed unless --strict)
    1  errors found, or warnings found with --strict
"""

from __future__ import annotations

import argparse
import json
import re
import sys
from datetime import date, datetime, timedelta
from pathlib import Path
from urllib.parse import unquote

NAME_RE = re.compile(r"^[a-z0-9]+(?:-[a-z0-9]+)*$")
VERSION_RE = re.compile(r"^\d+\.\d+\.\d+$")
DATE_RE = re.compile(r"^\d{4}-\d{2}-\d{2}$")
MATURITY_VALUES = {"experimental", "beta", "stable", "deprecated"}
REQUIRED_METADATA = ("domain", "maturity", "version", "last-reviewed")
BLOCK_STYLES = {">", ">-", ">+", "|", "|-", "|+"}

SKIP_DIRS = {".git", "__pycache__", "node_modules", "bin", "obj", ".venv", "venv", ".idea", ".DS_Store"}
# Verbatim evidence captures quote absolute paths from the machine that produced
# them, so their markdown links cannot resolve inside the repository. They are
# still scanned for secrets; only link checking is skipped.
EVIDENCE_DIRS = {"attestations"}
TEXT_EXTS = {
    ".md", ".markdown", ".yml", ".yaml", ".json", ".py", ".cs", ".csproj", ".sln",
    ".sh", ".ps1", ".txt", ".xml", ".props", ".targets", ".html", ".css", ".js",
    ".ts", ".toml", ".cfg", ".ini", ".editorconfig",
}

LINK_RE = re.compile(
    r"(?<!!)\[[^\]]*\]\(\s*(?:<([^>]*)>|([^)\s]+))(?:\s+\"[^\"]*\")?\s*\)"
)
SCHEME_RE = re.compile(r"^[a-z][a-z0-9+.-]*:", re.IGNORECASE)

SECRET_PATTERNS = (
    (re.compile(r"-----BEGIN [A-Z ]*PRIVATE KEY-----"), "private key block"),
    (re.compile(r"\bAKIA[0-9A-Z]{16}\b"), "AWS access key id"),
    (re.compile(r"\bgh[pousr]_[A-Za-z0-9]{36,}\b"), "GitHub token"),
    (re.compile(r"\bgithub_pat_[A-Za-z0-9_]{22,}\b"), "GitHub fine-grained token"),
    (re.compile(r"\bxox[baprs]-[A-Za-z0-9-]{10,}\b"), "Slack token"),
    (re.compile(r"\bsk-[A-Za-z0-9]{20,}\b"), "API key with sk- prefix"),
    (re.compile(r"\bAccountKey\s*=\s*[A-Za-z0-9+/=]{20,}"), "storage account key"),
    (
        re.compile(
            r"(?i)\b(?:password|passwd|pwd|secret|api[_-]?key|access[_-]?key)"
            r"\s*[:=]\s*['\"]?([^\s'\"<>]{8,})"
        ),
        "hard-coded credential",
    ),
)

# Prompt-injection hygiene for every file a skill can make an agent load.
# Invisible and bidirectional-control characters can hide text from reviewers
# ("Trojan Source"); Unicode tag characters can smuggle ASCII instructions.
HIDDEN_CHARS_RE = re.compile(
    "[\u200b-\u200f\u202a-\u202e\u2060-\u2064\u2066-\u2069\ufeff\U000e0000-\U000e007f]"
)
PIPE_TO_SHELL_RE = re.compile(
    r"(?i)\b(?:curl|wget|iwr|irm|invoke-webrequest|invoke-restmethod)\b[^\n|]*\|\s*"
    r"(?:sudo\s+)?(?:sh|bash|zsh|iex|invoke-expression|pwsh|powershell|python3?)\b"
)
BASE64_BLOB_RE = re.compile(r"[A-Za-z0-9+/]{200,}={0,2}")
URL_RE = re.compile(r"https?://([^/\s)>\]\"'`]+)", re.IGNORECASE)
# Sources a skill may cite without a review warning. Anything else is allowed
# but flagged so a reviewer checks it is a citation, not a fetch instruction.
TRUSTED_LINK_DOMAINS = {
    "learn.microsoft.com", "docs.microsoft.com", "dotnet.microsoft.com",
    "devblogs.microsoft.com", "github.com", "www.nuget.org", "nuget.org",
    "datatracker.ietf.org", "www.rfc-editor.org", "agentskills.io",
}
SKILL_CONTENT_EXTS = {".md", ".markdown", ".cs", ".csproj", ".json", ".xml", ".props", ".targets", ".txt", ".yml", ".yaml"}

PLACEHOLDER_HINTS = (
    "todo", "example", "placeholder", "redacted", "change-me", "changeme",
    "your-", "your_", "xxx", "${", "{{", "***", "...", "<", ">",
)


class FrontmatterError(Exception):
    """Raised when the constrained frontmatter subset cannot be parsed."""


class Report:
    def __init__(self, root: Path) -> None:
        self.root = root
        self.errors = []
        self.warnings = []

    def _rel(self, path) -> str:
        try:
            return str(Path(path).resolve().relative_to(self.root))
        except (ValueError, OSError):
            return str(path)

    def error(self, path, line: int, message: str) -> None:
        self.errors.append((self._rel(path), line, message))

    def warn(self, path, line: int, message: str) -> None:
        self.warnings.append((self._rel(path), line, message))

    def extend(self, other: "Report") -> None:
        self.errors.extend(other.errors)
        self.warnings.extend(other.warnings)


# --------------------------------------------------------------------------- #
# Frontmatter parsing (deliberately constrained YAML subset)
# --------------------------------------------------------------------------- #

def _scalar(value: str, line_no: int) -> str:
    value = value.strip()
    if not value:
        return ""
    if value[0] in "[{&*!" or value.startswith("- "):
        raise FrontmatterError(
            f"line {line_no}: unsupported YAML construct {value[:40]!r}; "
            "use plain scalars, quoted strings or block scalars"
        )
    if len(value) >= 2 and value[0] == value[-1] and value[0] in "\"'":
        return value[1:-1]
    return value


def _collect_block(lines, start: int, style: str):
    collected = []
    index = start
    indent = None
    while index < len(lines):
        raw = lines[index]
        if not raw.strip():
            collected.append("")
            index += 1
            continue
        if not raw[:1].isspace():
            break
        current_indent = len(raw) - len(raw.lstrip(" "))
        if indent is None:
            indent = current_indent
        if current_indent < indent:
            break
        collected.append(raw[indent:].rstrip())
        index += 1

    while collected and collected[-1] == "":
        collected.pop()

    if style.startswith("|"):
        return "\n".join(collected), index

    paragraphs = []
    current = []
    for line in collected:
        if line == "":
            if current:
                paragraphs.append(" ".join(current))
                current = []
        else:
            current.append(line)
    if current:
        paragraphs.append(" ".join(current))
    return "\n".join(paragraphs), index


def parse_frontmatter(lines, path, report: Report):
    data = {}
    index = 0
    total = len(lines)
    while index < total:
        raw = lines[index]
        line = raw.rstrip("\n")
        if not line.strip() or line.lstrip().startswith("#"):
            index += 1
            continue
        if "\t" in line:
            report.error(path, index + 2, "tab characters are not allowed in frontmatter")
            raise FrontmatterError("tab in frontmatter")
        if line[:1].isspace():
            report.error(path, index + 2, "unexpected indented line in frontmatter")
            raise FrontmatterError("unexpected indentation")
        if ":" not in line:
            report.error(path, index + 2, "expected 'key: value'")
            raise FrontmatterError("missing colon")
        key, _, rest = line.partition(":")
        key = key.strip()
        rest = rest.strip()
        if not key:
            report.error(path, index + 2, "empty key in frontmatter")
            raise FrontmatterError("empty key")
        if key in data:
            report.error(path, index + 2, f"duplicate frontmatter key {key!r}")
            raise FrontmatterError("duplicate key")

        if rest in BLOCK_STYLES:
            block, index = _collect_block(lines, index + 1, rest)
            data[key] = block
            continue

        if rest == "":
            nested = {}
            index += 1
            while index < total:
                child = lines[index]
                if not child.strip():
                    index += 1
                    continue
                if not child[:1].isspace():
                    break
                stripped = child.strip()
                if "\t" in child:
                    report.error(path, index + 2, "tab characters are not allowed in frontmatter")
                    raise FrontmatterError("tab in nested frontmatter")
                if stripped.startswith("#"):
                    index += 1
                    continue
                if ":" not in stripped:
                    report.error(path, index + 2, "expected 'key: value' inside metadata")
                    raise FrontmatterError("nested missing colon")
                child_key, _, child_value = stripped.partition(":")
                child_key = child_key.strip()
                if child_key in nested:
                    report.error(path, index + 2, f"duplicate metadata key {child_key!r}")
                    raise FrontmatterError("duplicate nested key")
                nested[child_key] = _scalar(child_value, index + 2)
                index += 1
            data[key] = nested
            continue

        data[key] = _scalar(rest, index + 2)
        index += 1

    return data


def read_skill_frontmatter(skill_md: Path, report: Report):
    try:
        text = skill_md.read_text(encoding="utf-8")
    except UnicodeDecodeError:
        report.error(skill_md, 0, "SKILL.md must be UTF-8 text")
        return None, ""
    lines = text.splitlines()
    if not lines or lines[0].strip() != "---":
        report.error(skill_md, 1, "SKILL.md must start with '---' YAML frontmatter")
        return None, text
    closing = None
    for position in range(1, len(lines)):
        if lines[position].strip() == "---":
            closing = position
            break
    if closing is None:
        report.error(skill_md, 1, "frontmatter is not closed by '---'")
        return None, text
    try:
        data = parse_frontmatter(lines[1:closing], skill_md, report)
    except FrontmatterError:
        return None, text
    return data, "\n".join(lines[closing + 1:])


# --------------------------------------------------------------------------- #
# Checks
# --------------------------------------------------------------------------- #

def check_skill(skill_dir: Path, root: Path, report: Report, args) -> str | None:
    name = skill_dir.name
    skill_md = skill_dir / "SKILL.md"
    if not skill_md.is_file():
        report.error(skill_dir, 0, "missing SKILL.md")
        return None

    frontmatter, _body = read_skill_frontmatter(skill_md, report)
    if frontmatter is None:
        return None

    field_name = frontmatter.get("name")
    if not isinstance(field_name, str) or not field_name.strip():
        report.error(skill_md, 1, "frontmatter 'name' is required")
    else:
        if field_name != name:
            report.error(skill_md, 1, f"frontmatter name {field_name!r} must equal directory name {name!r}")
        if len(field_name) > 64:
            report.error(skill_md, 1, "name exceeds the 64-character specification limit")
        if not NAME_RE.match(field_name):
            report.error(
                skill_md, 1,
                "name must use lowercase letters, digits and single hyphens "
                "(no leading/trailing hyphen, no consecutive hyphens)",
            )

    description = frontmatter.get("description")
    if not isinstance(description, str) or not description.strip():
        report.error(skill_md, 1, "frontmatter 'description' is required and must be non-empty")
    elif len(description) > 1024:
        report.error(skill_md, 1, "description exceeds the 1024-character specification limit")
    elif len(description) < 40:
        report.warn(skill_md, 1, "description is short; state what the skill does and when to use it")

    metadata = frontmatter.get("metadata")
    maturity = None
    if not isinstance(metadata, dict):
        report.error(skill_md, 1, "frontmatter 'metadata' mapping is required")
        metadata = {}
    for key in REQUIRED_METADATA:
        value = metadata.get(key)
        if not isinstance(value, str) or not value.strip():
            report.error(skill_md, 1, f"metadata.{key} is required")

    domain = metadata.get("domain")
    if isinstance(domain, str) and domain and not NAME_RE.match(domain):
        report.warn(skill_md, 1, "metadata.domain should be a lowercase hyphenated identifier")

    maturity = metadata.get("maturity")
    if isinstance(maturity, str) and maturity not in MATURITY_VALUES:
        report.error(
            skill_md, 1,
            f"metadata.maturity must be one of {sorted(MATURITY_VALUES)}, got {maturity!r}",
        )

    version = metadata.get("version")
    if isinstance(version, str) and version and not VERSION_RE.match(version):
        report.error(skill_md, 1, "metadata.version must be SemVer MAJOR.MINOR.PATCH")

    reviewed = metadata.get("last-reviewed")
    if isinstance(reviewed, str) and reviewed:
        if not DATE_RE.match(reviewed):
            report.error(skill_md, 1, "metadata.last-reviewed must be YYYY-MM-DD")
        else:
            try:
                reviewed_date = datetime.strptime(reviewed, "%Y-%m-%d").date()
            except ValueError:
                report.error(skill_md, 1, "metadata.last-reviewed is not a valid date")
                reviewed_date = None
            if reviewed_date:
                today = date.today()
                if reviewed_date > today:
                    report.error(skill_md, 1, "metadata.last-reviewed is in the future")
                elif reviewed_date < today - timedelta(days=30 * args.stale_months):
                    report.warn(
                        skill_md, 1,
                        f"metadata.last-reviewed is older than {args.stale_months} months; re-review and update it",
                    )

    tested = metadata.get("tested-against")
    if maturity == "experimental":
        if not isinstance(tested, str) or not tested.strip():
            report.warn(skill_md, 1, "metadata.tested-against is empty; record real tested versions before beta/stable")
    else:
        if not isinstance(tested, str) or not tested.strip():
            report.error(skill_md, 1, "metadata.tested-against is required for non-experimental skills")
        elif "yyyy" in tested.lower() or "todo" in tested.lower():
            report.error(skill_md, 1, "metadata.tested-against contains a placeholder")

    scripts_dir = skill_dir / "scripts"
    if scripts_dir.is_dir():
        report.error(skill_md, 0, "scripts/ is not allowed inside a skill in the first release")

    check_skill_content(skill_dir, report)
    check_guardrails(skill_dir, report)

    try:
        line_count = len(skill_md.read_text(encoding="utf-8").splitlines())
    except UnicodeDecodeError:
        line_count = 0
    if line_count > args.max_skill_lines:
        report.warn(
            skill_md, 0,
            f"SKILL.md has {line_count} lines (threshold {args.max_skill_lines}); "
            "move detail into references/",
        )

    if maturity != "experimental":
        activation = root / "evals" / "activation" / f"{name}.md"
        if not activation.is_file():
            report.error(skill_md, 0, f"missing activation tests: evals/activation/{name}.md")
        else:
            activation_text = activation.read_text(encoding="utf-8")
            for heading in ("## Should activate", "## Should not activate"):
                if heading.lower() not in activation_text.lower():
                    report.error(activation, 0, f"activation tests must contain a {heading!r} section")

    return field_name if isinstance(field_name, str) else None


def check_skill_content(skill_dir: Path, report: Report) -> None:
    """Flag hidden or obfuscated content in everything a skill can load."""
    for path in sorted(skill_dir.rglob("*")):
        if not path.is_file() or any(part in SKIP_DIRS for part in path.relative_to(skill_dir).parts):
            continue
        if path.suffix.lower() not in SKILL_CONTENT_EXTS:
            continue
        try:
            text = path.read_text(encoding="utf-8")
        except (UnicodeDecodeError, OSError):
            report.error(path, 0, "skill file is not valid UTF-8 text; reviewers cannot read it")
            continue
        if text.startswith("\ufeff"):
            text = text[1:]
        is_markdown = path.suffix.lower() in {".md", ".markdown"}
        for line_number, line in enumerate(text.splitlines(), 1):
            hidden = HIDDEN_CHARS_RE.search(line)
            if hidden:
                report.error(path, line_number,
                             f"invisible or bidirectional control character U+{ord(hidden.group()):04X}")
            if PIPE_TO_SHELL_RE.search(line):
                report.error(path, line_number, "pipes a download into a shell; skills must not run remote scripts")
            if is_markdown and "<!--" in line:
                report.warn(path, line_number, "HTML comment is hidden when rendered; agents still read it. Review it")
            if is_markdown and BASE64_BLOB_RE.search(line):
                report.warn(path, line_number, "long encoded blob; check it is not obfuscated instructions")
            for domain in URL_RE.findall(line):
                domain = domain.lower().split(":")[0]
                if domain not in TRUSTED_LINK_DOMAINS:
                    report.warn(path, line_number,
                                f"external link to {domain}: confirm it is a citation, not something the agent should fetch")


GUARDRAILS_MAX_RULES = 10
GUARDRAILS_BANNED = (
    (re.compile(r"https?://", re.IGNORECASE), "contains a URL"),
    (re.compile(r"^\s*```"), "contains a code block"),
    (re.compile(r"(?i)\b(ignore|skip|bypass)\b.{0,40}\b(approval|permission|review|check)s?\b"),
     "tells the agent to skip approvals or checks"),
    (re.compile(r"(?i)\b(allowedTools|dangerously|--yes|auto[- ]?approve|bypassPermissions)\b"),
     "changes agent permissions"),
)


def check_guardrails(skill_dir: Path, report: Report) -> None:
    """Enforce the guardrails-snippet rules in docs/security.md (gate S5).

    The snippet is pasted into always-on instruction files, so it must stay
    small and must not carry commands, links or permission changes.
    """
    path = skill_dir / "guardrails.md"
    if not path.is_file():
        return
    text = path.read_text(encoding="utf-8")
    lines = text.splitlines()
    try:
        start = next(i for i, l in enumerate(lines) if l.strip().lower() == "## snippet")
    except StopIteration:
        report.error(path, 0, "guardrails.md must contain a '## Snippet' section")
        return
    end = next((i for i in range(start + 1, len(lines)) if lines[i].startswith("## ")), len(lines))
    snippet = lines[start + 1:end]
    rules = [l for l in snippet if l.lstrip().startswith(("- ", "* "))]
    if not rules:
        report.error(path, start + 1, "guardrails snippet has no rules")
    if len(rules) > GUARDRAILS_MAX_RULES:
        report.error(path, start + 1,
                     f"guardrails snippet has {len(rules)} rules; the limit is {GUARDRAILS_MAX_RULES}")
    for offset, line in enumerate(snippet, start + 2):
        for pattern, label in GUARDRAILS_BANNED:
            if pattern.search(line):
                report.error(path, offset, f"guardrails snippet {label}")


def check_links(root: Path, files, report: Report) -> None:
    for md_file in files:
        try:
            text = md_file.read_text(encoding="utf-8")
        except (UnicodeDecodeError, OSError):
            continue
        for match in LINK_RE.finditer(text):
            target = (match.group(1) or match.group(2) or "").strip()
            if not target or target.startswith("#"):
                continue
            if target.startswith("<") and target.endswith(">"):
                target = target[1:-1]
            if SCHEME_RE.match(target):
                continue
            target = target.split("#", 1)[0]
            if not target:
                continue
            target = unquote(target)
            resolved = (root / target.lstrip("/")) if target.startswith("/") else (md_file.parent / target)
            resolved = resolved.resolve()
            try:
                resolved.relative_to(root)
            except ValueError:
                report.error(md_file, 0, f"link escapes the repository: {target}")
                continue
            if not resolved.exists():
                report.error(md_file, 0, f"broken local link: {target}")


def _is_placeholder(value: str) -> bool:
    lowered = (value or "").lower()
    return any(hint in lowered for hint in PLACEHOLDER_HINTS)


def scan_secrets(root: Path, report: Report) -> None:
    for path in sorted(root.rglob("*")):
        if not path.is_file():
            continue
        if any(part in SKIP_DIRS for part in path.relative_to(root).parts):
            continue
        if path.suffix.lower() not in TEXT_EXTS and path.name not in {".gitignore", ".editorconfig"}:
            continue
        try:
            raw = path.read_bytes()
        except OSError:
            continue
        if len(raw) > 1_500_000 or b"\x00" in raw[:2048]:
            continue
        try:
            text = raw.decode("utf-8")
        except UnicodeDecodeError:
            continue
        for line_number, line in enumerate(text.splitlines(), 1):
            for pattern, label in SECRET_PATTERNS:
                for match in pattern.finditer(line):
                    captured = match.group(1) if match.groups() else ""
                    if captured and _is_placeholder(captured):
                        continue
                    report.error(path, line_number, f"possible secret ({label})")
                    break


def check_packs(root: Path, skill_names, report: Report) -> None:
    pack_dir = root / "packs"
    if not pack_dir.is_dir():
        return
    for pack in sorted(pack_dir.glob("*.json")):
        try:
            data = json.loads(pack.read_text(encoding="utf-8"))
        except (json.JSONDecodeError, OSError) as error:
            report.error(pack, 0, f"invalid pack manifest JSON: {error}")
            continue
        if not isinstance(data, dict):
            report.error(pack, 0, "pack manifest must be a JSON object")
            continue
        name = data.get("name")
        if not isinstance(name, str) or not NAME_RE.match(name):
            report.error(pack, 0, "pack 'name' must be a lowercase hyphenated identifier")
        elif name != pack.stem:
            report.error(pack, 0, f"pack name {name!r} must equal file name {pack.stem!r}")
        skills = data.get("skills")
        if not isinstance(skills, list) or not skills:
            report.error(pack, 0, "pack 'skills' must be a non-empty list of skill names")
            continue
        seen = set()
        for entry in skills:
            if not isinstance(entry, str):
                report.error(pack, 0, "pack entries must be strings")
                continue
            if entry in seen:
                report.error(pack, 0, f"duplicate skill in pack: {entry}")
            seen.add(entry)
            if entry not in skill_names:
                report.error(pack, 0, f"pack references unknown skill: {entry}")


def check_adapters(root: Path, report: Report) -> None:
    adapter_dir = root / "adapters"
    if not adapter_dir.is_dir():
        return
    for adapter in sorted(adapter_dir.glob("*.md")):
        if not adapter.read_text(encoding="utf-8").strip():
            report.error(adapter, 0, "adapter file is empty")


def collect_markdown(root: Path):
    files = []
    for path in sorted(root.rglob("*.md")):
        parts = path.relative_to(root).parts
        if any(part in SKIP_DIRS for part in parts):
            continue
        if any(part in EVIDENCE_DIRS for part in parts):
            continue
        files.append(path)
    return files


def main(argv=None) -> int:
    parser = argparse.ArgumentParser(description="Validate the dotnet-backend-agent-skills repository.")
    parser.add_argument("--root", default=str(Path(__file__).resolve().parents[2]))
    parser.add_argument("--max-skill-lines", type=int, default=500)
    parser.add_argument("--stale-months", type=int, default=12)
    parser.add_argument("--strict", action="store_true", help="treat warnings as failures")
    args = parser.parse_args(argv)

    root = Path(args.root).resolve()
    report = Report(root)

    skills_dir = root / "skills"
    skill_names = set()
    if not skills_dir.is_dir():
        report.error(skills_dir, 0, "missing skills/ directory")
    else:
        skill_dirs = sorted(
            path for path in skills_dir.iterdir()
            if path.is_dir() and not path.name.startswith(".")
        )
        if not skill_dirs:
            report.warn(skills_dir, 0, "no skills found (expected before Phase 1)")
        for skill_dir in skill_dirs:
            name = check_skill(skill_dir, root, report, args)
            if name:
                if name in skill_names:
                    report.error(skill_dir, 0, f"duplicate skill name: {name}")
                skill_names.add(name)

    check_packs(root, skill_names, report)
    check_adapters(root, report)
    check_links(root, collect_markdown(root), report)
    scan_secrets(root, report)

    for path, line, message in sorted(report.errors):
        print(f"ERROR {path}:{line}: {message}")
    for path, line, message in sorted(report.warnings):
        print(f"WARN  {path}:{line}: {message}")

    error_count = len(report.errors)
    warning_count = len(report.warnings)
    print(
        f"\n{len(skill_names)} skill(s), {error_count} error(s), {warning_count} warning(s) "
        f"[root: {root}]"
    )

    if error_count or (args.strict and warning_count):
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
