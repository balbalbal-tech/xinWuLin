# Genuine native-client acceptance harness

This Linux/Godot harness uses a legitimately earned pre-cast fixture, production
authentication and the original game UI. The fixture must come from a completely
passing LiveRabbitHost journey, with no edited balances, seeds, quest receipts or
profile state. Fixture saves and login files stay private and are never published.

## Local prerequisites

Build the client and rebuilt host, then perform a clean Godot import. Install
.NET, the matching Godot Mono version, FFmpeg and FFprobe locally. Supply your
rebuilt library named exactly `libbusiness_lua.so`, with the ordinary-growth API, and the original
`maps_s.pak`. Use trusted expected SHA256 values for those two files.

`render-tools.json` is a portable example, not a machine configuration. It contains
PATH command names and null values for caller-supplied files/hashes. Copy it to a
private location if you want to save your own paths. File paths in that private
config are relative to its directory; explicit CLI file paths are relative to
the working directory. CLI flags override config values. Arbitrary environment
variable injection through the config is rejected; the runner derives
`LD_LIBRARY_PATH` from the native library you supply.

Supply `--import-proof` with the clean-import JSON you produced locally. Its
required fields are `passed: true`, `cleanCandidateImport: true`, and `entries`.
Each entry contains repository-relative `source`, `settings` and `cache` paths
plus `sourceSha256`, `settingsSha256` and `cacheSha256`. The runner verifies these
actual bytes before starting the host. This report and generated import caches
are local prerequisites, not published build outputs.

## Invocation

Set the variables below to your own executable, file and trusted hash values.
There are no deployment-specific defaults in this example:

```sh
python3 tests/LiveRabbitClientWire/run_native.py \
  validation/native-local "$EARNED_FIXTURE" \
  --config tests/LiveRabbitClientWire/render-tools.json \
  --godot "$GODOT_EXE" --dotnet "$DOTNET_EXE" \
  --ffmpeg "$FFMPEG_EXE" --ffprobe "$FFPROBE_EXE" \
  --native-library "$LUA_LIBRARY" --native-sha256 "$NATIVE_SHA256" \
  --maps "$MAPS_FILE" --maps-sha256 "$MAPS_SHA256" \
  --import-proof "$IMPORT_PROOF" --check-config
```

`--check-config` checks executable resolution, file existence, expected native/maps
hashes and original maps size only. It does not launch any executable, create an
output directory, copy a fixture or claim gameplay acceptance. Remove that flag
and add `--lease-granted` only when this job has exclusive test/render capacity.
The output directory must be new. The old three-positional-argument invocation is
no longer supported.

For visible capture, use an existing X11 display and set
`LIVE_RABBIT_NATIVE_VIDEO=1`. Only the actual game viewport is recorded after
successful login and fixture checks. Authentication/terminal frames must not be
included in shared footage. `--headless` is a diagnostic option and cannot prove
rendering or visual placement. Keep generated logs, copies of private saves and
local configuration private.

## Verification scope

The runner preserves the input fixture, checks durable gas/EXP/rabbit/item
changes, confirms source/binary identities, and shuts down its own processes.
Native acceptance covers original pointer/slot input, borrowed rabbit identity,
practice/rabbit selection, source root49 followed by child1 death, explicit pickup,
and relog without effect/reward replay. Source and transactional fault coverage
belongs to the separate full server suite.

The recorded native r3 result predates the portable launcher-configuration change.
Its tested client/host binaries and game sources are unchanged. The public CLI
plumbing is separately checked by `check_portable_runner.py`; that read-only
configuration test does not rerun or replace the 98-check native evidence.
