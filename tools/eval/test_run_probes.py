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
                self.assertIn(probe["task"], ("fix", "implement"))
                self.assertTrue(list((root / "hidden").glob("*.cs")), "hidden tests")
                self.assertTrue((root / "reference").is_dir(), "reference overlay")
                self.assertEqual(len(list((root / "workspace" / "tests").glob("*/*.csproj"))), 1)
                for name, spec in probe["flags"].items():
                    re.compile(spec["pattern"])

    def test_hidden_tests_use_the_hidden_namespace(self):
        for pid in rp.probe_ids():
            for f in (rp.PROBES / pid / "hidden").glob("*.cs"):
                with self.subTest(file=str(f)):
                    self.assertRegex(f.read_text(encoding="utf-8"), rf"namespace \S+\.{rp.HIDDEN_NAMESPACE};")

    def test_advisory_tests_exist_in_hidden_files(self):
        for pid in rp.probe_ids():
            probe = rp.load_probe(pid)
            text = "".join(f.read_text(encoding="utf-8") for f in (probe["root"] / "hidden").glob("*.cs"))
            for name in probe["advisory_tests"]:
                with self.subTest(probe=pid, test=name):
                    self.assertIn(f" {name}(", text)

    def test_workspaces_carry_no_answers(self):
        """Nothing the agent sees may name the hidden checks or the overlays."""
        for pid in rp.probe_ids():
            probe = rp.load_probe(pid)
            hidden_names = {m for f in (probe["root"] / "hidden").glob("*.cs")
                            for m in re.findall(r"public async Task (\w+)\(", f.read_text(encoding="utf-8"))}
            for f in (probe["root"] / "workspace").rglob("*"):
                if not f.is_file():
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


class CommandTests(unittest.TestCase):
    def test_probe_command_is_no_skill_and_allows_adding_packages(self):
        cmd = rp.probe_command("do it", "haiku", None, 2.0)
        self.assertIn("--disable-slash-commands", cmd)
        self.assertIn("Bash(dotnet add package*)", cmd)
        allowed = cmd[cmd.index("--allowedTools") + 1:cmd.index("--disallowedTools")]
        self.assertIn("Bash(dotnet add package*)", allowed)
        self.assertIn("Read", allowed)
        self.assertEqual(cmd[cmd.index("--model") + 1], "haiku")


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
