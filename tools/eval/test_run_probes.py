"""Unit tests for the probe runner. No dotnet, no model calls."""
from __future__ import annotations

import json
import re
import sys
import tempfile
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))
import run_probes as rp  # noqa: E402

VERBOSE_OUTPUT = """
  Passed Payments.Tests.HiddenChecks.ChargeConsumerHiddenTests.Stop_completes_promptly [12 ms]
  Failed Payments.Tests.HiddenChecks.ChargeConsumerHiddenTests.Duplicate_delivery_charges_once [15 s]
  Error Message:
   Assert.Single() Failure
  Failed Payments.Tests.HiddenChecks.ChargeConsumerHiddenTests.Advisory_breaker [1 s]
Test Run Failed.
Total tests: 3
     Passed: 1
     Failed: 2
"""


class ProbeDefinitionTests(unittest.TestCase):
    def test_every_probe_is_complete(self):
        ids = rp.probe_ids()
        self.assertGreaterEqual(len(ids), 8)
        for pid in ids:
            with self.subTest(probe=pid):
                probe = rp.load_probe(pid)
                root = probe["root"]
                self.assertEqual(probe["id"], pid)
                self.assertTrue(probe["prompt"])
                self.assertIn(probe["task"], ("fix", "implement", "review"))
                self.assertTrue(list(probe["hidden_dir"].glob("*.cs")), "hidden tests")
                self.assertTrue((root / "reference").is_dir() or (root / "reference.answer.md").is_file(),
                                "reference overlay or answer")
                self.assertEqual(len(list((probe["workspace"] / "tests").glob("*/*.csproj"))), 1)
                for name, spec in probe["flags"].items():
                    re.compile(spec["pattern"])
                for name, spec in probe["answer_checks"].items():
                    self.assertTrue(spec["all"], name)
                    for pattern in spec["all"]:
                        re.compile(pattern)
                if probe["answer_checks"]:
                    self.assertTrue((root / "naive.answer.md").is_file(), "naive answer for a review probe")

    def test_hidden_tests_use_the_hidden_namespace(self):
        for pid in rp.probe_ids():
            for f in rp.load_probe(pid)["hidden_dir"].glob("*.cs"):
                with self.subTest(file=str(f)):
                    self.assertRegex(f.read_text(encoding="utf-8"), rf"namespace \S+\.{rp.HIDDEN_NAMESPACE};")

    def test_advisory_tests_exist_in_hidden_files(self):
        for pid in rp.probe_ids():
            probe = rp.load_probe(pid)
            text = "".join(f.read_text(encoding="utf-8") for f in probe["hidden_dir"].glob("*.cs"))
            for name in probe["advisory_tests"]:
                with self.subTest(probe=pid, test=name):
                    self.assertIn(f" {name}(", text)

    def test_workspaces_carry_no_answers(self):
        """Nothing the agent sees may name the hidden checks or the overlays."""
        for pid in rp.probe_ids():
            probe = rp.load_probe(pid)
            hidden_names = {m for f in probe["hidden_dir"].glob("*.cs")
                            for m in re.findall(r"public async Task (\w+)\(", f.read_text(encoding="utf-8"))}
            for f in probe["workspace"].rglob("*"):
                if not f.is_file() or f.suffix in (".crt", ".pfx"):
                    continue
                text = f.read_text(encoding="utf-8")
                with self.subTest(file=str(f)):
                    self.assertNotIn(rp.HIDDEN_NAMESPACE, text)
                    self.assertNotRegex(text, r"(?i)\b(reference|naive) (fix|overlay|solution)\b")
                    for name in hidden_names:
                        self.assertNotIn(name, text)


class VerdictTests(unittest.TestCase):
    def test_outcomes_are_parsed_from_verbose_output(self):
        outcomes = {n: s for s, n in rp.RESULT_LINE.findall(VERBOSE_OUTPUT)}
        self.assertEqual(len(outcomes), 3)
        self.assertTrue(rp.TOTAL_LINE.search(VERBOSE_OUTPUT))

    def test_theory_cases_are_kept_apart(self):
        out = ("  Passed X.T.Base(environment: \"Production\", expected: \"https://a.example.com/\") [3 ms]\n"
               "  Failed X.T.Base(environment: \"Staging\", expected: \"https://b.internal/\") [1 s]\n")
        outcomes = {n: s for s, n in rp.RESULT_LINE.findall(out)}
        self.assertEqual(len(outcomes), 2)
        self.assertEqual({rp.short_name(n) for n in outcomes}, {"Base"})

    def test_all_timing_formats_are_parsed(self):
        out = "  Passed X.T.A [< 1 ms]\n  Failed X.T.B [1 m 0 s]\n  Passed X.T.C [12 ms]\n"
        self.assertEqual({n for _, n in rp.RESULT_LINE.findall(out)}, {"X.T.A", "X.T.B", "X.T.C"})

    def test_advisory_failures_do_not_fail_the_probe(self):
        probe = {"advisory_tests": ["Advisory_breaker"]}
        hidden = {"build_failed": False, "outcomes": {
            "X.HiddenChecks.T.Stop": "Passed", "X.HiddenChecks.T.Advisory_breaker": "Failed"}}
        v = rp.hidden_verdict(probe, hidden)
        self.assertTrue(v["passed"])
        self.assertEqual(v["advisory_failed"], ["Advisory_breaker"])

    def test_core_failure_fails_the_probe(self):
        hidden = {"build_failed": False, "outcomes": {"X.T.A": "Passed", "X.T.B": "Failed"}}
        v = rp.hidden_verdict({"advisory_tests": []}, hidden)
        self.assertFalse(v["passed"])
        self.assertEqual(v["core_failed"], ["B"])

    def test_hidden_build_failure_fails_the_probe(self):
        v = rp.hidden_verdict({"advisory_tests": []}, {"build_failed": True, "outcomes": {}})
        self.assertFalse(v["passed"])

    def test_no_core_test_ran_fails_the_probe(self):
        v = rp.hidden_verdict({"advisory_tests": ["A"]}, {"build_failed": False, "outcomes": {"X.T.A": "Passed"}})
        self.assertFalse(v["passed"])


class AnswerCheckTests(unittest.TestCase):
    PROBE = {"answer_checks": {
        "sql": {"all": ["(?i)sql injection", "(?i)search"]},
        "logs": {"all": ["(?i)log"], "advisory": True},
    }}

    def test_every_pattern_in_a_group_must_match(self):
        v = rp.answer_verdict(self.PROBE, "SQL injection somewhere")
        self.assertEqual(v["answer_missed"], ["sql"])
        v = rp.answer_verdict(self.PROBE, "SQL injection in the search endpoint")
        self.assertEqual(v["answer_found"], ["sql"])

    def test_advisory_miss_is_reported_separately(self):
        v = rp.answer_verdict(self.PROBE, "SQL injection in search")
        self.assertEqual(v["answer_missed"], [])
        self.assertEqual(v["answer_missed_advisory"], ["logs"])


class CommandTests(unittest.TestCase):
    def test_probe_command_is_no_skill_and_allows_adding_packages(self):
        cmd = rp.probe_command("do it", "haiku", None, 2.0)
        self.assertIn("--disable-slash-commands", cmd)
        self.assertIn("Bash(dotnet add package*)", cmd)
        allowed = cmd[cmd.index("--allowedTools") + 1:cmd.index("--disallowedTools")]
        self.assertIn("Bash(dotnet add package*)", allowed)
        self.assertIn("Read", allowed)
        self.assertEqual(cmd[cmd.index("--model") + 1], "haiku")


class SkillArmTests(unittest.TestCase):
    def test_no_skill_arm_disables_skills_and_allows_readers(self):
        cmd = rp.probe_command("x", "haiku", None, 2.0, "none")
        self.assertIn("--disable-slash-commands", cmd)
        allowed = cmd[cmd.index("--allowedTools") + 1:cmd.index("--disallowedTools")]
        self.assertIn("Bash(cat *)", allowed)

    def test_skill_arm_keeps_skills_enabled_with_the_same_tools(self):
        none = rp.probe_command("x", "haiku", None, 2.0, "none")
        skill = rp.probe_command("x", "haiku", None, 2.0, "dotnet-message-consumers")
        self.assertNotIn("--disable-slash-commands", skill)
        self.assertEqual([c for c in none if c != "--disable-slash-commands"], skill)

    def test_run_dir_separates_arms(self):
        root = Path("/out")
        self.assertEqual(rp.run_dir(root, "p", "haiku", "none", 1), root / "p" / "haiku" / "run-01")
        self.assertEqual(rp.run_dir(root, "p", "haiku", "s", 2), root / "p" / "haiku+s" / "run-02")

    def test_activation_from_skill_tool_or_reads(self):
        calls = [{"name": "Read", "input": {"file_path": "/w/.claude/skills/s/SKILL.md"}}]
        self.assertTrue(rp.skill_activation(calls, "s")["activated"])
        self.assertFalse(rp.skill_activation([{"name": "Read", "input": {"file_path": "/w/a.cs"}}], "s")["activated"])
        self.assertTrue(rp.skill_activation([{"name": "Skill", "input": {"skill": "s"}}], "s")["skill_tool"])

    def test_run_command_reaches_the_usage_guard_without_a_model(self):
        with tempfile.TemporaryDirectory() as tmp:
            for arm in ("none", "dotnet-message-consumers"):
                code = rp.main(["run", "--model", "haiku", "--probe", "mc-fix-duplicate-emails",
                                "--arm", arm, "--max-runs", "0", "--out", tmp])
                self.assertEqual(code, 0)

    def test_every_skill_has_activation_prompts(self):
        for skill in (d.name for d in rp.SKILLS.iterdir() if (d / "SKILL.md").is_file()):
            self.assertTrue((rp.REPO / "evals" / "activation" / f"{skill}.md").is_file(), skill)


class SummaryTests(unittest.TestCase):
    def test_summary_counts_valid_runs_and_topics(self):
        with tempfile.TemporaryDirectory() as tmp:
            root = Path(tmp)

            def write(probe, model, idx, passed, valid=True, core=()):
                d = root / probe / model / f"run-{idx:02d}"
                d.mkdir(parents=True)
                (d / "result.json").write_text(json.dumps({
                    "probe": probe, "model_requested": model, "topic": "outbox", "valid": valid,
                    "checks": {"passed": passed, "core_failed": list(core), "advisory_failed": [], "flags": {}},
                }))

            write("ob-a", "haiku", 1, False, core=["Bus_down"])
            write("ob-b", "haiku", 1, True)
            write("ob-b", "haiku", 2, True, valid=False)
            text = rp.summarize(root)
            self.assertIn("| ob-a | haiku | 1/1 | 0/1 | Bus_down |", text)
            self.assertIn("| ob-b | haiku | 1/2 | 1/1 |", text)
            self.assertIn("| outbox | haiku | 1/2 |", text)


if __name__ == "__main__":
    unittest.main()
