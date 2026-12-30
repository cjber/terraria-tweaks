#!/usr/bin/env bash
# Rebuilds docs/screenshots from a fresh fixed-seed world with the mod and the test-only capture helper loaded.
# Runs the tModLoader client on its own Xvfb display with a repo-local profile; never the user's display or saves.
set -euo pipefail
# Steam needs a D-Bus session bus. When the caller has none and dbus-daemon is
# available, start and own a private no-fork session daemon, export its address,
# and stop and reap it from cleanup. The daemon PID is $!, never parsed text.
private_bus_pid=
private_bus_address=
bus_address_file=
cleanup_private_bus() {
  if [[ ${private_bus_pid:-} =~ ^[0-9]+$ ]]; then
    kill -TERM "$private_bus_pid" 2>/dev/null || true
    wait "$private_bus_pid" 2>/dev/null || true
  fi
  private_bus_pid=
  if [[ -n ${bus_address_file:-} ]]; then
    rm -f "$bus_address_file"
    bus_address_file=
  fi
}
if [[ -z ${DBUS_SESSION_BUS_ADDRESS:-} ]] && command -v dbus-daemon >/dev/null 2>&1; then
  private_bus_pending=
  request_private_bus_stop() {
    private_bus_pending=$1
    if [[ ${private_bus_pid:-} =~ ^[0-9]+$ ]]; then
      kill -TERM "$private_bus_pid" 2>/dev/null || true
    fi
  }
  trap cleanup_private_bus EXIT
  trap 'request_private_bus_stop 130' INT
  trap 'request_private_bus_stop 143' TERM
  bus_address_file=$(mktemp "${TMPDIR:-/tmp}/capture-dbus-address.XXXXXX")
  dbus-daemon --session --nofork --print-address=1 > "$bus_address_file" 2>/dev/null &
  private_bus_pid=$!
  trap 'cleanup_private_bus; exit 130' INT
  trap 'cleanup_private_bus; exit 143' TERM
  if [[ -n ${private_bus_pending:-} ]]; then
    cleanup_private_bus
    exit "$private_bus_pending"
  fi
  set +e
  for _ in {1..200}; do
    [[ -s $bus_address_file ]] && break
    kill -0 "$private_bus_pid" 2>/dev/null || break
    sleep 0.05
  done
  if [[ -s $bus_address_file ]]; then
    if ! IFS= read -r private_bus_address < "$bus_address_file"; then
      private_bus_address=
    fi
  fi
  set -e
  rm -f "$bus_address_file"
  bus_address_file=
  if [[ -z ${private_bus_address:-} || ! ${private_bus_pid:-} =~ ^[0-9]+$ ]]; then
    cleanup_private_bus
    echo "could not start private D-Bus session" >&2
    exit 1
  fi
  export DBUS_SESSION_BUS_ADDRESS="$private_bus_address"
fi
cd "$(dirname "$0")/.."

export DOTNET_ROOT="${DOTNET_ROOT:-$HOME/.dotnet}"
export PATH="$DOTNET_ROOT:$PATH"
export SDL_AUDIODRIVER=dummy
export ALSOFT_DRIVERS=null
tml=${TML_DIR:-$HOME/.local/share/Steam/steamapps/common/tModLoader}
if [[ ! -f $tml/tModLoader.dll || ! -f $tml/tMLMod.targets ]]; then
  echo "tModLoader not found at $tml (set TML_DIR to your tModLoader install)" >&2
  exit 1
fi
if [[ ! -f dist/tweaks-for-terraria.tmod ]]; then
  echo "dist/tweaks-for-terraria.tmod not found: run scripts/gate.sh first" >&2
  exit 1
fi
if ! command -v xrandr >/dev/null 2>&1; then
  echo "xrandr not found: the capture display mode needs it" >&2
  exit 1
fi
if [[ -n $(find TweaksForTerraria -type f -newer dist/tweaks-for-terraria.tmod ! -path '*/bin/*' ! -path '*/obj/*' -print -quit) ]]; then
  echo "dist/tweaks-for-terraria.tmod is older than the mod sources: run scripts/gate.sh first" >&2
  exit 1
fi


shots=(ammo-effects ninja-dash soapy-boots slide-strike soap-bar suds-rink soap-launcher tinkerer-prefixes horseshoe-accessories greater-stink-potion galebound-armor config header)
# CAPTURE_SHOTS=slide-strike,soap-bar restages only those shots, to iterate on a scene; a full run rewrites the gallery.
[[ -n ${CAPTURE_SHOTS:-} ]] && read -ra shots <<< "${CAPTURE_SHOTS//,/ }"
save=$PWD/.cache/capture
out=$save/out
build_dir=$PWD/.build/TweaksForTerrariaCapture
world=TweaksForTerrariaCapture
rm -rf "$save" "$build_dir"
mkdir -p "$save/Mods" "$save/Worlds" "$save/home/.steam" "$out"

# Isolate tModLoader's logs and runtime directory under the repo-local capture save.
run_tml=$save/tml
mkdir -p "$run_tml/tModLoader-Logs"
for entry in "$tml"/*; do
  if [[ $(basename "$entry") == tModLoader-Logs ]]; then
    continue
  fi
  ln -s "$entry" "$run_tml/$(basename "$entry")"
done
rm "$run_tml/tModLoader.dll"
cp "$tml/tModLoader.dll" "$run_tml/tModLoader.dll"

# Build the test-only capture helper mod into the capture save; it is never part of dist/.
dotnet build tests/capture/TweaksForTerrariaCapture/TweaksForTerrariaCapture.csproj -c Debug \
  -p:UseSharedCompilation=false -p:TmlDir="$tml" "-p:ExtraBuildModFlags=-tmlsavedirectory $save" > "$save/helper-build.log" 2>&1 || {
  tail -n 60 "$save/helper-build.log" >&2
  exit 1
}
if [[ ! -f $save/Mods/TweaksForTerrariaCapture.tmod ]]; then
  echo "capture helper did not build into $save/Mods" >&2
  exit 1
fi

cp dist/tweaks-for-terraria.tmod "$save/Mods/TweaksForTerraria.tmod"
printf '[\n  "TweaksForTerraria",\n  "TweaksForTerrariaCapture"\n]\n' > "$save/Mods/enabled.json"
tml_version=$(sed -n 's/^tml_version=//p' scripts/tml-version.txt)
if [[ -z $tml_version ]]; then
  echo "tml_version is missing from scripts/tml-version.txt" >&2
  exit 1
fi
cat > "$save/config.json" <<EOF
{
  "Language": "en-US",
  "Fullscreen": false,
  "WindowMaximized": false,
  "WindowBorderless": true,
  "DisplayWidth": 1600,
  "DisplayHeight": 900,
  "UIScale": 1.0,
  "Zoom": 2.0,
  "MapEnabled": false,
  "AutoSave": false,
  "ShowItemText": true,
  "SeenFirstLaunchModderWelcomeMessage": true,
  "ShowFirstLaunchWelcomeMessage": false,
  "BetaUpgradeWelcomed144": true,
  "LastLaunchedTModLoaderVersion": "$tml_version"
}
EOF
ln -sfn "$HOME/.local/share/Steam/linux64" "$save/home/.steam/sdk64"

export LD_LIBRARY_PATH="$tml/Libraries/Native/Linux${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"

steam_display=
steam_xvfb_pid=
steam_start_pid=
started_steam=0
gen_pid=
client_pid=
cleanup() {
  set +e
  trap '' INT TERM
  trap - EXIT
  if [[ -n ${gen_pid:-} ]] && kill -0 "$gen_pid" 2>/dev/null; then
    kill "$gen_pid" 2>/dev/null
    wait "$gen_pid" 2>/dev/null
  fi
  if [[ -n ${client_pid:-} ]]; then
    kill -TERM -- -"$client_pid" 2>/dev/null || true
    sleep 2
    kill -KILL -- -"$client_pid" 2>/dev/null || true
  fi
  if (( started_steam )); then
    DISPLAY=":$steam_display" steam -shutdown >/dev/null 2>&1 || true
    sleep 4
    if [[ -n ${steam_start_pid:-} ]]; then
      kill -TERM -- -"$steam_start_pid" 2>/dev/null || true
      sleep 2
      kill -KILL -- -"$steam_start_pid" 2>/dev/null || true
    fi
    if [[ -n ${steam_xvfb_pid:-} ]] && kill -0 "$steam_xvfb_pid" 2>/dev/null; then
      kill "$steam_xvfb_pid" 2>/dev/null || true
      wait "$steam_xvfb_pid" 2>/dev/null || true
    fi
  fi
  cleanup_private_bus
}
trap cleanup EXIT
trap 'exit 130' INT
trap 'exit 143' TERM

# tModLoader's client needs a running Steam client. Start a temporary headless one on its own Xvfb
# when none is running, and stop only the processes started here.
if ! ps -eo comm= | grep -qx steamwebhelper; then
  started_steam=1
  for n in $(seq 150 199); do
    if [[ ! -e /tmp/.X11-unix/X$n && ! -e /tmp/.X$n-lock ]]; then
      steam_display=$n
      break
    fi
  done
  if [[ -z $steam_display ]]; then
    echo "no free X display for Steam" >&2
    exit 1
  fi
  Xvfb ":$steam_display" -screen 0 1024x768x24 -nolisten tcp > "$save/steam-xvfb.log" 2>&1 &
  steam_xvfb_pid=$!
  sleep 1
  setsid env DISPLAY=":$steam_display" steam -silent -nobrowser -noreactlogin -nobootstrapupdate -skipinitialbootstrap \
    > "$save/steam.log" 2>&1 &
  steam_start_pid=$!
  deadline=$((SECONDS + 60))
  while (( SECONDS < deadline )); do
    if ps -eo comm= | grep -qx steamwebhelper; then
      sleep 25
      break
    fi
    sleep 1
  done
  if ! ps -eo comm= | grep -qx steamwebhelper; then
    echo "temporary Steam did not start" >&2
    tail -n 40 "$save/steam.log" >&2 || true
    exit 1
  fi
fi


# Generate a fresh small world on a dedicated server so the client opens the same fixed scene.
genlog=$save/gen.log
fifo=$save/gen.stdin
mkfifo "$fifo"
exec 3<>"$fifo"
port=$((20000 + (RANDOM % 20000)))
( cd "$run_tml" && exec env -u TWEAKS_FOR_TERRARIA_CAPTURE dotnet "$run_tml/tModLoader.dll" \
    -server -nosteam -tmlsavedirectory "$save" -modpath "$save/Mods" \
    -world "$save/Worlds/$world.wld" -autocreate 1 -seed terraria-tweaks-capture -worldname "$world" -port "$port" ) \
  <&3 > "$genlog" 2>&1 &
gen_pid=$!
deadline=$((SECONDS + 180))
ready=0
while (( SECONDS < deadline )); do
  if ! kill -0 "$gen_pid" 2>/dev/null; then
    echo "world generation server exited early" >&2
    tail -n 60 "$genlog" >&2 || true
    exit 1
  fi
  if grep -q 'Server started' "$genlog" 2>/dev/null; then
    ready=1
    break
  fi
  sleep 1
done
if (( ! ready )); then
  echo "timed out generating the capture world" >&2
  tail -n 80 "$genlog" >&2 || true
  exit 1
fi
printf 'exit\n' >&3
wait "$gen_pid" || true
gen_pid=
exec 3>&-
rm -f "$fifo"
printf '[\n  "TweaksForTerraria",\n  "TweaksForTerrariaCapture"\n]\n' > "$save/Mods/enabled.json"

export CAPTURE_SAVE="$save" CAPTURE_TML="$run_tml"
export CAPTURE_WORLD="$world" CAPTURE_OUT="$out"
CAPTURE_SHOT_FILES=$(printf "%s.png," "${shots[@]}")
export CAPTURE_SHOT_FILES=${CAPTURE_SHOT_FILES%,}
if [[ -z ${CAPTURE_SHOTS:-} ]]; then CAPTURE_SHOT_FILES=; fi
clientlog=$run_tml/tModLoader-Logs/client.log

# The client must run on the 1600x900 Xvfb: the offscreen driver or another mode photographs a cropped, black frame.
display_ok() {
  ! grep -q 'SDL Video Diver: offscreen' "$clientlog" 2>/dev/null &&
    grep -q 'DisplayMode: {{Width:1600 Height:900' "$clientlog" 2>/dev/null
}

run_client() {
  local logfile=$1
  local player_only=$2
  export CAPTURE_PLAYER_ONLY="$player_only"
  local attempt
  for attempt in 1 2; do
  rm -f "$clientlog"
  setsid timeout "${CAPTURE_CLIENT_TIMEOUT:-900}" xvfb-run -n $((300 + RANDOM % 600)) -a -s "-screen 0 1600x900x24 -nolisten tcp -noreset" bash -c '
    # Some Xvfb builds advertise only 1280x1024, so add a 1600x900 RandR mode when it is missing and select it.
    if ! xrandr | grep -q "^ *1600x900 "; then
      xrandr --newmode 1600x900 118.25 1600 1688 1856 2112 900 903 908 934 -hsync +vsync || exit 1
      xrandr --addmode screen 1600x900 || exit 1
    fi
    xrandr --output screen --mode 1600x900 || exit 1
    export HOME="$CAPTURE_SAVE/home"
    export XDG_DATA_HOME="$CAPTURE_SAVE/home/.local/share"
    export XDG_CONFIG_HOME="$CAPTURE_SAVE/home/.config"
    export XDG_CACHE_HOME="$CAPTURE_SAVE/home/.cache"
    export LD_LIBRARY_PATH="$CAPTURE_TML/Libraries/Native/Linux${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
    # tModLoader opens two audio devices and its bundled SDL 2.28 dummy driver allows one, so the client writes audio to /dev/null.
    export SDL_AUDIODRIVER=disk SDL_DISKAUDIOFILE=/dev/null ALSOFT_DRIVERS=null SDL_VIDEODRIVER=x11 GDK_BACKEND=x11 XDG_SESSION_TYPE=x11
    export TWEAKS_FOR_TERRARIA_CAPTURE=1
    export TWEAKS_FOR_TERRARIA_CAPTURE_PLAYER_ONLY="$CAPTURE_PLAYER_ONLY"
    export TWEAKS_FOR_TERRARIA_CAPTURE_DIR="$CAPTURE_OUT"
    export TWEAKS_FOR_TERRARIA_CAPTURE_SHOTS="$CAPTURE_SHOT_FILES"
    unset WAYLAND_DISPLAY
    cd "$CAPTURE_TML"
    if [[ $CAPTURE_PLAYER_ONLY == 1 ]]; then
      exec dotnet "$CAPTURE_TML/tModLoader.dll" -nosteam -nosound \
        -tmlsavedirectory "$CAPTURE_SAVE" -modpath "$CAPTURE_SAVE/Mods"
    else
      exec dotnet "$CAPTURE_TML/tModLoader.dll" -nosteam -nosound \
        -tmlsavedirectory "$CAPTURE_SAVE" -modpath "$CAPTURE_SAVE/Mods" \
        -skipselect "Capture:$CAPTURE_WORLD"
    fi
  ' > "$logfile" 2>&1 &
  client_pid=$!
  # An Xvfb that died under the client leaves tModLoader on the offscreen driver and never loads mods: retry once.
  while kill -0 "$client_pid" 2>/dev/null; do
    if grep -q 'SDL Video Diver: offscreen' "$clientlog" 2>/dev/null; then
      kill -TERM -- -"$client_pid" 2>/dev/null || true
      sleep 2
      kill -KILL -- -"$client_pid" 2>/dev/null || true
      break
    fi
    sleep 2
  done
  wait "$client_pid" 2>/dev/null || true
  client_pid=
  display_ok && break
  done
  if ! display_ok; then
    echo "the client never got a 1600x900 X display" >&2
    tail -n 40 "$logfile" >&2 || true
    exit 1
  fi
  if grep -q 'TWEAKS_FOR_TERRARIA_CAPTURE FAIL' "$clientlog" 2>/dev/null; then
    echo "capture mode reported a failure" >&2
    grep 'TWEAKS_FOR_TERRARIA_CAPTURE' "$clientlog" >&2 || true
    exit 1
  fi
  if ! grep -q 'TWEAKS_FOR_TERRARIA_CAPTURE DONE' "$clientlog" 2>/dev/null; then
    echo "timed out waiting for the capture run" >&2
    tail -n 100 "$clientlog" >&2 || true
    tail -n 40 "$logfile" >&2 || true
    exit 1
  fi
}

# First client pass creates the Capture player at PostSetupContent, then exits from the main menu.
run_client "$save/player.stdout.log" 1
run_client "$save/client.stdout.log" 0

python3 - "$out" "${shots[@]}" <<'PY'
import shutil
import sys
from pathlib import Path
from PIL import Image, ImageStat

out = Path(sys.argv[1])
dest = Path("docs/screenshots")
names = [f"{shot}.png" for shot in sys.argv[2:]]
failed = set()
# Passing shots are copied even when others fail.
for name in names:
    path = out / name
    if not path.is_file():
        print(f"missing capture {path}", file=sys.stderr)
        failed.add(name)
        continue
    im = Image.open(path).convert("RGB")
    w, h = im.size
    stat = ImageStat.Stat(im)
    mean = sum(stat.mean) / 3.0
    spread = max(stat.stddev)
    pixels = list(im.resize((160, 90)).getdata())
    dark = sum(1 for r, g, b in pixels if (r + g + b) / 3.0 < 20) / len(pixels)
    print(f"{name}: {w}x{h} mean={mean:.1f} spread={spread:.1f} dark={dark:.2f}")
    if w != 1600 or h != 900:
        print(f"  rejected: expected 1600x900, got {im.size}", file=sys.stderr)
        failed.add(name)
    # The indoor inventory shots are deliberately dim, so only near-black or flat frames count as blank.
    if mean < 30.0 or spread < 20.0:
        print("  rejected: dark or blank", file=sys.stderr)
        failed.add(name)
    quadrants = [im.crop((x, y, x + w // 2, y + h // 2)) for x in (0, w // 2) for y in (0, h // 2)]
    for quadrant in quadrants:
        flat = list(quadrant.getdata())
        black = sum(1 for r, g, b in flat if r + g + b <= 6) / len(flat)
        if black > 0.6:
            print(f"  rejected: a quadrant is {black:.0%} pure black", file=sys.stderr)
            failed.add(name)
    if dark > 0.15:
        print(f"  rejected: more than 15 percent dark pixels ({dark:.2f})", file=sys.stderr)
        failed.add(name)
dest.mkdir(parents=True, exist_ok=True)
passed = [name for name in names if name not in failed]
for name in passed:
    if name == "header.png":
        # The store banner is a 3:1 crop of the scene that keeps the title and the ground.
        Path("media").mkdir(exist_ok=True)
        Image.open(out / name).crop((0, 280, 1600, 813)).save("media/header.png")
    else:
        shutil.copyfile(out / name, dest / name)
print("captured docs/screenshots/" + ", ".join(passed))
rejected = [name[:-4] for name in names if name in failed]
if rejected:
    sys.exit(f"rejected: {', '.join(rejected)}; redo with CAPTURE_SHOTS={','.join(rejected)}")
PY
