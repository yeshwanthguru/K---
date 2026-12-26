#!/usr/bin/env bash
# Keeps building the APK without stopping. Run it on the Ubuntu laptop, in the repo folder.
#   nohup systemd-inhibit --what=idle:sleep bash tools/build_all.sh > build_all.out 2>&1 &
# Each round: pull the latest code, build the APK, and run the edit-mode tests.
# A failed round is logged and retried after a pause. The script never exits on its own;
# stop it with: kill $(cat build_all.pid)
set -u

REPO="$(cd "$(dirname "$0")/.." && pwd)"
cd "$REPO" || exit 1

LOGDIR="$REPO/build_logs"
mkdir -p "$LOGDIR"
echo $$ > "$REPO/build_all.pid"

# Find the newest installed Unity editor if UNITY_BIN is not set.
if [ -z "${UNITY_BIN:-}" ]; then
  UNITY_BIN="$(ls -d "$HOME"/Unity/Hub/Editor/*/Editor/Unity 2>/dev/null | sort -V | tail -1)"
fi
if [ -z "$UNITY_BIN" ] || [ ! -x "$UNITY_BIN" ]; then
  echo "Unity not found. Set UNITY_BIN to the Unity executable and run again."
  exit 1
fi

PAUSE_OK=900      # seconds between good rounds (15 minutes)
PAUSE_FAIL=300    # seconds before retrying a failed round (5 minutes)
round=0

while true; do
  round=$((round + 1))
  stamp="$(date +%Y%m%d-%H%M%S)"
  log="$LOGDIR/round-$round-$stamp.log"
  echo "[$(date)] round $round start"

  # 1. Get the latest code. A failed pull does not stop the build; it builds what is here.
  git pull --ff-only >> "$log" 2>&1 || echo "git pull failed, building local copy" >> "$log"

  # 2. Build the APK (batch mode, no window).
  "$UNITY_BIN" -batchmode -nographics -quit -projectPath "$REPO" \
    -executeMethod BuildScript.BuildAndroid -logFile "$LOGDIR/unity-build-$round.log" >> "$log" 2>&1
  build_rc=$?

  # 3. Run the edit-mode tests, if the Test Framework package is installed.
  "$UNITY_BIN" -batchmode -nographics -quit -projectPath "$REPO" \
    -runTests -testPlatform EditMode -testResults "$LOGDIR/tests-$round.xml" \
    -logFile "$LOGDIR/unity-test-$round.log" >> "$log" 2>&1
  test_rc=$?

  if [ $build_rc -eq 0 ] && [ -f "$REPO/Builds/Android/KabaddiTNCup.apk" ]; then
    cp "$REPO/Builds/Android/KabaddiTNCup.apk" "$LOGDIR/KabaddiTNCup-latest.apk"
    status="BUILD OK"
    pause=$PAUSE_OK
  else
    status="BUILD FAILED (exit $build_rc)"
    pause=$PAUSE_FAIL
  fi

  echo "[$(date)] round $round: $status, tests exit $test_rc, log $log" | tee -a "$LOGDIR/status.txt"
  sleep "$pause"
done
