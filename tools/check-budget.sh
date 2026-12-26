#!/usr/bin/env bash
# Checks the Assets folder against simple size limits before a build.
# Limits: no single file over 5 MB, and the whole Assets folder under 50 MB.
# Usage: bash tools/check-budget.sh   (run from the project root)
set -u
ROOT="${1:-.}"
MAX_FILE=$((5 * 1024 * 1024))
MAX_TOTAL=$((50 * 1024 * 1024))
fail=0
while IFS= read -r -d '' f; do
  size=$(stat -c %s "$f")
  if [ "$size" -gt "$MAX_FILE" ]; then
    echo "TOO BIG: $f ($size bytes)"
    fail=1
  fi
done < <(find "$ROOT/Assets" -type f -print0)
total=$(find "$ROOT/Assets" -type f -exec stat -c %s {} + | awk '{s += $1} END {print s + 0}')
echo "Assets total: $total bytes (limit $MAX_TOTAL)"
if [ "$total" -gt "$MAX_TOTAL" ]; then
  echo "OVER BUDGET"
  fail=1
fi
[ "$fail" -eq 0 ] && echo "Budget check passed."
exit $fail
