#!/bin/bash
# Which condition stops CLAUDE.md loading in claude -p? Marker word: ZEBRA42.
Q='Without tools: if a CLAUDE.md is in your context, reply with the marker word it contains; otherwise reply NONE.'
mk() { rm -rf "$1"; mkdir -p "$1"; printf '# Test\n\nMarker word: ZEBRA42\n' > "$1/CLAUDE.md"; (cd "$1" && git init -q); }
H=$HOME/eas-evidence/ctxtest; T=$(dirname "$0")/ctxtest
mk "$H"; mk "$T"
run() { local dir=$1; shift; printf '%-55s ' "$(basename "$(dirname "$dir")")/$(basename "$dir") $*"; (cd "$dir" && env -u ANTHROPIC_BASE_URL -u ANTHROPIC_AUTH_TOKEN claude -p "$Q" --model claude-sonnet-5-5 --strict-mcp-config "$@" 2>&1 | tr '\n' ' ' | cut -c1-80); echo; }
run "$H" --setting-sources project --tools ""
run "$H" --tools ""
run "$H" --setting-sources project,local
run "$T" --setting-sources project --tools ""
run "$T" --setting-sources user,project,local
