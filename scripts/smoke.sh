#!/usr/bin/env bash
# Starts the headless tModLoader server on a fresh small world, waits for the mod load checks, then stops it.
set -euo pipefail
export SDL_AUDIODRIVER=dummy ALSOFT_DRIVERS=null # every game, server and Steam started here stays silent
cd "$(dirname "$0")/.."
tml=${TML_DIR:-${TMODLOADER_PATH:-$HOME/.local/share/Steam/steamapps/common/tModLoader}}
# tModLoader loads FNA3D and SDL2 from its own Native folder, as its launcher does; CI runners have no system SDL2.
export LD_LIBRARY_PATH="$tml/Libraries/Native/Linux${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
if [[ ! -f $tml/tModLoader.dll ]]; then
  echo "tModLoader not found at $tml (set TML_DIR to your tModLoader install)" >&2
  exit 1
fi
if [[ ! -f dist/tweaks-for-terraria.tmod ]]; then
  echo "dist/tweaks-for-terraria.tmod not found: run scripts/gate.sh first" >&2
  exit 1
fi
export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}"
export PATH="$DOTNET_ROOT:$PATH"
save=$PWD/.tml-save
mkdir -p "$save/Mods" "$save/Worlds"
cp dist/tweaks-for-terraria.tmod "$save/Mods/TweaksForTerraria.tmod"
printf '[\n  "TweaksForTerraria"\n]\n' > "$save/Mods/enabled.json"
log=$save/smoke.log
world=TweaksForTerrariaSmoke
rm -f "$log" "$save/Worlds/$world.wld" "$save/Worlds/$world.twld"
fifo=$save/smoke.stdin
rm -f "$fifo"
mkfifo "$fifo"
exec 3<>"$fifo"
port=$((20000 + (RANDOM % 20000)))
# tModLoader reads enabled.json from the mod path, so the save folder holds both.
modpath=$save/Mods
# Mod.Logger writes to tModLoader's own server log, not to stdout. Concurrent servers on the same
# tModLoader install get numbered server logs, so find ours by its unique port.
logdir=$tml/tModLoader-Logs
tmllog=""
( cd "$tml" && exec env TWEAKS_FOR_TERRARIA_TEST=1 dotnet "$tml/tModLoader.dll" -server -nosteam -tmlsavedirectory "$save" -modpath "$modpath" -world "$save/Worlds/$world.wld" -autocreate 1 -worldname "$world" -port "$port" ) <&3 > "$log" 2>&1 &
pid=$!
cleanup() {
  if kill -0 "$pid" 2>/dev/null; then
    printf 'exit\n' >&3 2>/dev/null || true
    sleep 1
    kill "$pid" 2>/dev/null || true
    wait "$pid" 2>/dev/null || true
  fi
  exec 3>&- 2>/dev/null || true
  rm -f "$fifo"
}
trap cleanup EXIT
deadline=$((SECONDS + 240))
ready=0
tested=0
while (( SECONDS < deadline )); do
  if ! kill -0 "$pid" 2>/dev/null; then
    echo "server exited before the smoke test finished" >&2
    tail -n 80 "$log" >&2 || true
    exit 1
  fi
  if grep -q 'Server started' "$log" 2>/dev/null; then ready=1; fi
  if [[ -z $tmllog ]]; then
    tmllog=$(grep -lF -- "-port $port" "$logdir"/server*.log 2>/dev/null | head -n 1 || true)
  fi
  if [[ -n $tmllog ]] && grep -q 'TWEAKS_FOR_TERRARIA_TEST DONE' "$tmllog" 2>/dev/null; then tested=1; fi
  if (( ready && tested )); then break; fi
  sleep 1
done
if (( ! ready || ! tested )); then
  echo "timed out waiting for the server and mod checks" >&2
  tail -n 120 "$log" >&2 || true
  exit 1
fi
printf 'exit\n' >&3 2>/dev/null || true
for _ in 1 2 3 4 5; do
  if ! kill -0 "$pid" 2>/dev/null; then break; fi
  sleep 1
done
if kill -0 "$pid" 2>/dev/null; then kill "$pid" 2>/dev/null || true; fi
wait "$pid" 2>/dev/null || true
trap - EXIT
exec 3>&- 2>/dev/null || true
rm -f "$fifo"
if [[ -z $tmllog || ! -f $tmllog ]]; then
  echo "could not find the server log for port $port" >&2
  exit 1
fi
if grep -q 'TWEAKS_FOR_TERRARIA_TEST FAIL' "$tmllog"; then
  grep 'TWEAKS_FOR_TERRARIA_TEST FAIL' "$tmllog" >&2
  exit 1
fi
if ! grep -q 'TWEAKS_FOR_TERRARIA_TEST DONE pass=[0-9][0-9]* fail=0' "$tmllog"; then
  echo "mod checks did not finish cleanly" >&2
  grep 'TWEAKS_FOR_TERRARIA_TEST' "$tmllog" >&2 || true
  exit 1
fi
# tModLoader logs harmless caught exceptions as WARN, so only ERROR and FATAL lines fail the smoke.
if grep -Eq '/(ERROR|FATAL)\]' "$tmllog"; then
  echo "tModLoader logged an error" >&2
  grep -En '/(ERROR|FATAL)\]' "$tmllog" >&2 | head -20 || true
  exit 1
fi
echo "smoke passed: the server loaded Tinkerer's Tweaks and all checks passed"
