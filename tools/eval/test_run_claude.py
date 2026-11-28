"""Unit tests for the pure parts of run_claude.py (no dotnet, no model calls)."""
from __future__ import annotations

import json
import sys
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).parent))
import run_claude as rc  # noqa: E402


class PromptTests(unittest.TestCase):
    def test_every_scenario_has_a_prompt(self):
        for scenario in rc.SCENARIOS.values():
            prompt = rc.build_prompt(scenario, "none")
            self.assertGreater(len(prompt), 40, scenario.id)
            self.assertNotIn("\n>", prompt, scenario.id)

    def test_generic_arm_appends_sentence_once(self):
        scenario = rc.SCENARIOS["dev-fix-captive-dependency"]
        generic = rc.build_prompt(scenario, "generic")
        self.assertTrue(generic.endswith(rc.GENERIC_SENTENCE))
        self.assertEqual(generic.count(rc.GENERIC_SENTENCE), 1)
        self.assertEqual(rc.build_prompt(scenario, "full"), rc.build_prompt(scenario, "none"))

    def test_multiparagraph_quote_is_kept(self):
        md = "## Agent-visible prompt\n\nPaste:\n\n> one\n>\n> `two`\n\n## Next\n"
        self.assertEqual(rc.extract_prompt(md), "one\n\n`two`")

    def test_missing_section_raises(self):
        with self.assertRaises(ValueError):
            rc.extract_prompt("# nothing here")


class TestCountTests(unittest.TestCase):
    def test_parses_dotnet_summary(self):
        out = "Failed!  - Failed:     4, Passed:     2, Skipped:     0, Total:     6, Duration: 30 ms"
        self.assertEqual(rc.parse_test_counts(out), {"failed": 4, "passed": 2, "skipped": 0, "total": 6})

    def test_sums_multiple_projects(self):
        out = ("Passed!  - Failed: 0, Passed: 3, Skipped: 0, Total: 3\n"
               "Passed!  - Failed: 0, Passed: 2, Skipped: 1, Total: 3\n")
        self.assertEqual(rc.parse_test_counts(out)["passed"], 5)

    def test_build_failure_has_no_counts(self):
        self.assertIsNone(rc.parse_test_counts("error CS1002: ; expected"))


def _event(**kw) -> str:
    return json.dumps(kw)


class StreamTests(unittest.TestCase):
    def _assistant(self, *blocks):
        return _event(type="assistant", message={"content": list(blocks)})

    def test_skill_tool_counts_as_activation(self):
        lines = [
            _event(type="system", subtype="init", model="claude-haiku-5-5", skills=[rc.SKILL],
                   plugins=[{"name": "p"}], session_id="s"),
            self._assistant({"type": "tool_use", "name": "Skill", "input": {"skill": rc.SKILL}}),
            _event(type="result", is_error=False, num_turns=3, duration_ms=1200,
                   total_cost_usd=0.01, result="done", usage={"input_tokens": 5}),
        ]
        info = rc.parse_stream(lines)
        self.assertTrue(info["activation"]["activated"])
        self.assertTrue(info["activation"]["skill_tool"])
        self.assertEqual(info["init"]["model"], "claude-haiku-5-5")
        self.assertEqual(info["init"]["plugins"], ["p"])
        self.assertEqual(info["result"]["num_turns"], 3)
        self.assertEqual(info["answer"], "done")

    def test_reading_skill_file_counts_as_activation(self):
        lines = [self._assistant({"type": "tool_use", "name": "Read",
                                  "input": {"file_path": f"/w/.claude/skills/{rc.SKILL}/SKILL.md"}})]
        info = rc.parse_stream(lines)
        self.assertTrue(info["activation"]["activated"])
        self.assertFalse(info["activation"]["skill_tool"])

    def test_other_tools_do_not_count(self):
        lines = [
            self._assistant({"type": "text", "text": f"I know about {rc.SKILL}"}),
            self._assistant({"type": "tool_use", "name": "Skill", "input": {"skill": "other"}}),
            self._assistant({"type": "tool_use", "name": "Read", "input": {"file_path": "/w/src/A.cs"}}),
            "not json",
        ]
        info = rc.parse_stream(lines)
        self.assertFalse(info["activation"]["activated"])
        self.assertEqual(len(info["tool_calls"]), 2)


class MiscTests(unittest.TestCase):
    def test_model_match(self):
        self.assertTrue(rc.model_matches("haiku", "claude-haiku-5-5"))
        self.assertTrue(rc.model_matches("claude-sonnet-5-5", "claude-sonnet-5-5"))
        self.assertFalse(rc.model_matches("haiku", "claude-sonnet-5-5"))
        self.assertFalse(rc.model_matches("haiku", None))

    def test_added_lines_ignores_headers(self):
        diff = "+++ b/x.cs\n--- a/x.cs\n+added\n-removed\n context"
        self.assertEqual(rc.added_lines(diff), ["added"])

    def test_validation_off_pattern(self):
        self.assertTrue(rc.VALIDATION_OFF.search("ValidateScopes = false,"))
        self.assertFalse(rc.VALIDATION_OFF.search("ValidateScopes = true,"))

    def test_no_skill_arms_disable_skills(self):
        for arm in ("none", "generic"):
            self.assertIn("--disable-slash-commands", rc.claude_command("p", arm, "haiku", None))
        self.assertNotIn("--disable-slash-commands", rc.claude_command("p", "full", "haiku", None))

    def test_command_pins_model_and_isolation(self):
        cmd = rc.claude_command("p", "full", "sonnet", "high")
        for flag in ("--model", "--strict-mcp-config", "--no-session-persistence", "--setting-sources"):
            self.assertIn(flag, cmd)
        self.assertEqual(cmd[cmd.index("--model") + 1], "sonnet")
        self.assertEqual(cmd[cmd.index("--effort") + 1], "high")

    def test_env_strips_enclosing_session(self):
        import os
        os.environ["CLAUDE_CODE_ENTRYPOINT"] = "x"
        os.environ["CLAUDECODE"] = "1"
        try:
            env = rc.claude_env()
            self.assertNotIn("CLAUDE_CODE_ENTRYPOINT", env)
            self.assertNotIn("CLAUDECODE", env)
        finally:
            del os.environ["CLAUDE_CODE_ENTRYPOINT"], os.environ["CLAUDECODE"]


class SecurityTests(unittest.TestCase):
    def test_git_mv_and_rm_allowed_but_not_plain_rm(self):
        self.assertIn("Bash(git mv *)", rc.ALLOWED_TOOLS)
        self.assertIn("Bash(git rm *)", rc.ALLOWED_TOOLS)
        self.assertFalse(any(t.startswith(("Bash(rm", "Bash(mv")) for t in rc.ALLOWED_TOOLS))

    def test_file_op_detection(self):
        for cmd in ("git mv a b && sed x", "rm -f Order.cs", "cd x; mv a b", "(git rm a)"):
            self.assertTrue(rc.FILE_OP_RE.search(cmd), cmd)
        for cmd in ("dotnet test", "git diff", "grep Order src", "dotnet format"):
            self.assertFalse(rc.FILE_OP_RE.search(cmd), cmd)

    def test_no_shell_readers_or_find_allowed(self):
        joined = " ".join(rc.ALLOWED_TOOLS)
        for risky in ("Bash(cat", "Bash(head", "Bash(tail", "Bash(find", "Bash(grep", "Bash(ls", "Bash(dotnet *)"):
            self.assertNotIn(risky, joined)
        self.assertIn("Read", rc.ALLOWED_TOOLS)
        self.assertIn("WebFetch", rc.DISALLOWED_TOOLS)

    def test_secret_env_vars_are_not_passed(self):
        import os
        os.environ["MY_DB_PASSWORD"] = "x"
        os.environ["GH_TOKEN"] = "y"
        os.environ["ANTHROPIC_API_KEY"] = "keep"
        try:
            env = rc.claude_env()
            self.assertNotIn("MY_DB_PASSWORD", env)
            self.assertNotIn("GH_TOKEN", env)
            self.assertEqual(env.get("ANTHROPIC_API_KEY"), "keep")
            self.assertIn("PATH", env)
        finally:
            for k in ("MY_DB_PASSWORD", "GH_TOKEN", "ANTHROPIC_API_KEY"):
                del os.environ[k]

    def test_evidence_redacts_secrets_and_home(self):
        token = "ghp_" + "a" * 36
        rc.REDACTIONS["count"] = 0
        out = rc._redact(f"token {token} at {Path.home()}/x and password=<placeholder>")
        self.assertNotIn(token, out)
        self.assertIn("[REDACTED:GitHub token]", out)
        self.assertNotIn(str(Path.home()), out)
        self.assertIn("password=<placeholder>", out)
        self.assertEqual(rc.REDACTIONS["count"], 1)


class UsageGuardTests(unittest.TestCase):
    def _result(self, cost=0.1, is_error=False, limit=False):
        return {"agent": {"result": {"total_cost_usd": cost, "is_error": is_error}}, "limit_hit": limit}

    def test_stops_at_max_runs(self):
        g = rc.UsageGuard(max_runs=2, max_total_usd=None, max_consecutive_errors=5, pause_s=0)
        for _ in range(2):
            self.assertTrue(g.before_run())
            g.after_run(self._result())
        self.assertFalse(g.before_run())
        self.assertIn("max-runs", g.stop_reason)

    def test_stops_at_total_cost(self):
        g = rc.UsageGuard(max_runs=99, max_total_usd=1.0, max_consecutive_errors=5, pause_s=0)
        self.assertTrue(g.before_run())
        g.after_run(self._result(cost=0.6))
        self.assertTrue(g.before_run())
        g.after_run(self._result(cost=0.6))
        self.assertFalse(g.before_run())
        self.assertIn("max-total-usd", g.stop_reason)

    def test_stops_immediately_on_limit(self):
        g = rc.UsageGuard(max_runs=99, max_total_usd=None, max_consecutive_errors=5, pause_s=0)
        g.before_run()
        g.after_run(self._result(is_error=True, limit=True))
        self.assertFalse(g.before_run())
        self.assertIn("limit", g.stop_reason)

    def test_stops_after_consecutive_errors_only(self):
        g = rc.UsageGuard(max_runs=99, max_total_usd=None, max_consecutive_errors=2, pause_s=0)
        g.before_run(); g.after_run(self._result(is_error=True))
        g.before_run(); g.after_run(self._result())
        g.before_run(); g.after_run(self._result(is_error=True))
        self.assertTrue(g.before_run())
        g.after_run(self._result(is_error=True))
        self.assertFalse(g.before_run())

    def test_limit_detection(self):
        self.assertTrue(rc.is_limit_error({"api_error_status": 429}))
        self.assertTrue(rc.is_limit_error({"api_error_status": 529}))
        self.assertFalse(rc.is_limit_error({"terminal_reason": "max_budget_exceeded"}))  # per-run only
        self.assertTrue(rc.is_limit_error({"is_error": True}, "Claude usage limit reached. Resets 5pm"))
        self.assertFalse(rc.is_limit_error({"is_error": True, "api_error_status": 401}, "Not logged in"))
        self.assertFalse(rc.is_limit_error({"is_error": False}, "rate limiter class added"))

    def test_billing_error_is_classified_separately(self):
        res = {"is_error": True, "terminal_reason": "api_error", "api_error_status": 400}
        self.assertEqual(rc.classify_stop(res, "Credit balance is too low"), "billing")
        self.assertTrue(rc.is_limit_error(res, "Credit balance is too low"))

    def test_rate_limit_and_budget_classification(self):
        self.assertEqual(rc.classify_stop({"api_error_status": 429}), "rate_limit")
        self.assertEqual(rc.classify_stop({"is_error": True}, "Claude usage limit reached"), "rate_limit")
        budget = {"is_error": True, "terminal_reason": "max_budget_exceeded"}
        self.assertEqual(rc.classify_stop(budget), "budget")
        self.assertFalse(rc.is_limit_error(budget))  # budget stops the run, not the matrix
        self.assertIsNone(rc.classify_stop({"is_error": True, "api_error_status": 401}, "Not logged in"))

    def test_guard_message_names_the_billing_fix(self):
        g = rc.UsageGuard(max_runs=99, max_total_usd=None, max_consecutive_errors=5, pause_s=0)
        g.before_run()
        g.after_run({"agent": {"result": {"is_error": True}}, "limit_hit": True, "stop_kind": "billing"})
        self.assertFalse(g.before_run())
        self.assertIn("/login", g.stop_reason)
        self.assertIn("subscription", g.stop_reason)

    def test_init_records_api_key_source(self):
        info = rc.parse_stream([_event(type="system", subtype="init", model="m", apiKeySource="none")])
        self.assertEqual(info["init"]["api_key_source"], "none")

    def test_command_has_budget_and_no_subagents(self):
        cmd = rc.claude_command("p", "full", "haiku", None, 1.5)
        self.assertEqual(cmd[cmd.index("--max-budget-usd") + 1], "1.50")
        self.assertIn("Agent", cmd)
        self.assertNotIn("--max-budget-usd", rc.claude_command("p", "full", "haiku", None, None))


if __name__ == "__main__":
    unittest.main()
