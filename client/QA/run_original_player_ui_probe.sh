#!/usr/bin/env bash
# Run only while holding the project's serial client build/Godot lease.
set -euo pipefail
if [[ -n "${GAME_DEV_ENV:-}" ]]; then source "$GAME_DEV_ENV"; fi
: "${DOTNET:?Set DOTNET to the approved SDK executable}"
: "${GODOT_BIN:?Set GODOT_BIN to the approved Godot executable}"
root="$(cd "$(dirname "$0")/../.." && pwd)"
output="${ORIGINAL_PLAYER_UI_OUTPUT:-$root/client/QA/original-player-ui-results}"
mkdir -p "$output"
snapshot_inputs() {
  python3 - "$root" "$1" <<'PY'
import hashlib, json, pathlib, sys
root, target = pathlib.Path(sys.argv[1]), pathlib.Path(sys.argv[2])
files = set()
for directory in ["client/UI", "client/World", "client/SkillVisual", "client/Business", "client/assets/ui", "client/assets/fonts"]:
    files.update(p for p in (root / directory).rglob("*") if p.is_file() and p.suffix in {".cs", ".json", ".png", ".ttf", ".otf"})
for name in ["manifest.json", "player_unity_1011.gltf", "player_unity_1011.bin", "textures/af1faf2ca7b9174e.png", "textures/4f4ab5e83064641f.png", "textures/4b84bbe1fba37b93.png", "textures/3ed8a31e4e6956c4.png"]:
    files.add(root / "client/assets/characters" / name)
for name in ["OriginalPlayerUiProbe.cs", "OriginalPlayerUiProbe.tscn", "run_original_player_ui_probe.sh"]:
    files.add(root / "client/QA" / name)
files.add(root / "client/assets/maps/catalog.json")
rows = [{"path": str(p.relative_to(root)), "bytes": p.stat().st_size, "sha256": hashlib.sha256(p.read_bytes()).hexdigest()} for p in sorted(files)]
target.write_text(json.dumps(rows, indent=2) + "\n")
PY
}
snapshot_inputs "$output/inputs-before.json"
if [[ -n "${ORIGINAL_PLAYER_UI_REUSE_CLIENT_SHA256:-}" ]]; then
  : "${ORIGINAL_PLAYER_UI_REUSE_SHARED_SHA256:?A preserved shared-assembly identity is also required when reusing a build}"
  client_sha="$(sha256sum "$root/client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll")"
  shared_sha="$(sha256sum "$root/client/.godot/mono/temp/bin/Debug/Jianxia2.Shared.dll")"
  [[ "${client_sha%% *}" == "$ORIGINAL_PLAYER_UI_REUSE_CLIENT_SHA256" ]] || { echo "Preserved client binary mismatch" >&2; exit 1; }
  [[ "${shared_sha%% *}" == "$ORIGINAL_PLAYER_UI_REUSE_SHARED_SHA256" ]] || { echo "Preserved shared binary mismatch" >&2; exit 1; }
  printf 'Reused the explicitly pinned combined build; no dotnet build was run.\nClient SHA-256: %s\nShared SHA-256: %s\n' "$ORIGINAL_PLAYER_UI_REUSE_CLIENT_SHA256" "$ORIGINAL_PLAYER_UI_REUSE_SHARED_SHA256" > "$output/build.log"
else
  "$DOTNET" build "$root/client/Jianxia2.Client.csproj" -m:1 -v:minimal -p:UseSharedCompilation=false > "$output/build.log" 2>&1
fi
sha256sum "$root/client/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll" "$root/client/.godot/mono/temp/bin/Debug/Jianxia2.Shared.dll" > "$output/binaries.sha256"
export ORIGINAL_PLAYER_UI_CAPTURE="$output"
# Use the current approved rendered display (for example DISPLAY=:99). This is
# intentionally not --headless because preview pixels must be inspected.
status=0
timeout 180 "$GODOT_BIN" --path "$root/client" --audio-driver Dummy res://QA/OriginalPlayerUiProbe.tscn > "$output/engine.log" 2>&1 || status=$?
snapshot_inputs "$output/inputs-after.json"
sha256sum --check "$output/binaries.sha256" > "$output/binary-verification.log"
if ! cmp -s "$output/inputs-before.json" "$output/inputs-after.json"; then
  echo "Original UI probe inputs changed during execution; evidence cannot establish a fixed source revision" >&2
  exit 1
fi
if [[ "$status" != 0 ]]; then tail -70 "$output/engine.log"; exit "$status"; fi
if rg '(^ERROR:|Unhandled exception|PROBE FAIL)' "$output/engine.log"; then exit 1; fi
rg 'ORIGINAL_PLAYER_UI_PROBE PASS' "$output/engine.log"
