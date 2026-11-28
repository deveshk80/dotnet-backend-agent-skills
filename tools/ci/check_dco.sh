#!/usr/bin/env bash
# Developer Certificate of Origin check (D3).
#
# Every non-merge commit in BASE..HEAD must carry a sign-off trailer whose email
# matches the commit author:   Signed-off-by: Name <author@email>
# Add it with `git commit -s`; fix existing commits with
# `git rebase --signoff <base>` and force-push your branch.
#
# Commits made before the DCO was adopted (the commit that added this script and
# its ancestors) are exempt, so earlier history does not need rewriting.
#
# Commits authored by the bots listed in BOT_AUTHORS are exempt too: the DCO is
# a statement by a person, and bots such as Dependabot cannot make it. The
# maintainer who merges a bot PR takes responsibility for it. An author email
# can be forged, so this exemption only affects the legal sign-off check; it is
# not a security control.
#
# Usage: tools/ci/check_dco.sh <base-ref> [<head-ref>]
set -euo pipefail

base="${1:?usage: check_dco.sh <base-ref> [<head-ref>]}"
head="${2:-HEAD}"

BOT_AUTHORS=(
  "49699333+dependabot[bot]@users.noreply.github.com"
)

is_bot() {
  local email="$1" bot
  for bot in "${BOT_AUTHORS[@]}"; do
    [ "$email" = "$bot" ] && return 0
  done
  return 1
}

adoption="$(git log --format=%H --diff-filter=A -- tools/ci/check_dco.sh | tail -1 || true)"

# Resolve the range first so a bad ref fails the check instead of passing it.
commits="$(git rev-list --no-merges "$base..$head")"

failed=0
checked=0
bots=0
while read -r sha; do
  [ -z "$sha" ] && continue
  if [ -n "$adoption" ] && git merge-base --is-ancestor "$sha" "$adoption" 2>/dev/null; then
    continue  # predates the DCO
  fi
  email="$(git log -1 --format=%ae "$sha")"
  if is_bot "$email"; then
    bots=$((bots + 1))
    continue
  fi
  checked=$((checked + 1))
  # Fixed-string match on the email: addresses contain regex metacharacters
  # (GitHub noreply addresses use '+'), so never build a regex from them.
  if ! git log -1 --format=%B "$sha" | grep -iE '^Signed-off-by: .+ <.+>[[:space:]]*$' | grep -qiF "<${email}>"; then
    echo "::error::commit $(git log -1 --format='%h %s' "$sha") has no 'Signed-off-by: ... <$email>' line"
    failed=1
  fi
done <<< "$commits"

if [ "$failed" -ne 0 ]; then
  cat <<'EOF'

Some commits are missing a DCO sign-off. See CONTRIBUTING.md ("Developer
Certificate of Origin"). To fix the commits on your branch:

    git rebase --signoff <base-branch>
    git push --force-with-lease
EOF
  exit 1
fi
echo "DCO: $checked commit(s) checked, all signed off; $bots bot commit(s) exempt"
