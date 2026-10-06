# Production TCP wanted combat acceptance

NEW isolated acceptance fixtures. Every task begins with task1100=0, no selection,
triggers, world entities or completion. Each scenario registers random local accounts,
imports explicit actors and known player state into a stopped private store, logs in,
selects the actor, accepts the actual source officer quest, then uses the host-only
trusted movement seam to arrive at the source-selected map and raw coordinates.
Nothing adds movement, clock, RNG, damage, death or task-completion network controls.

The default fixture explicitly imports the NEW acceptance-player-1500 profile with
MaxHp1500; every other statistic comes from the versioned provisional test profile.
Its XP100, next-level threshold10000000 and six LingShi counters7 are explicit fixture
observations. This is neither original player state nor a production default. A
separate scenario uses the unchanged 180HP test profile and actual NPC attacks to
verify downing and no relogin revival. Combat RNG is never overridden. Only protected
source RNG draws use the existing friend-test seam to choose defeat/companions,
surrender, and repeatable source rewards.

The TCP suite covers owner/anonymous/stale/entity-generation rejection, strict wire
fields, attack cooldown and exact replay, real HP reduction and main/companion death,
source rewards and officer turn-in, surrender without death rewards, expiry after a
real fight, logout/relogin and a new production host with disk reload. TCP validation
alone makes no rendering, original NPC model, original UI or GS parity claim.

Build under the shared serial build lease, with the required API1 death native runtime:

```sh
dotnet build tests/WantedCombatHost/WantedCombatHost.Tests.csproj
LD_LIBRARY_PATH=/path/to/runtime/wanted-death-native-api1-20261006 \
  dotnet tests/WantedCombatHost/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll \
  /absolute/repository/root /path/to/maps_s.pak /fresh/report/output
```

Run the already-built real Godot production controller and real host:

```sh
python3 tests/WantedCombatHost/run_godot_live.py \
  --dotnet /path/to/dotnet --godot /path/to/Godot \
  --native-directory /path/to/runtime/wanted-death-native-api1-20261006 \
  --maps /path/to/maps_s.pak --output /fresh/report/output --mode all
```

Add `--render` from a shell with the actual cloud display and the same network namespace
for host and client. It uses the QA display/video launcher, captures only the game
window, and retains real model screenshots and a video in each mode's capture directory.
The rendered scene uses original player1011 resources for a NEW provisional target
mapping and display layout; it is not original NPC appearance or original map projection.

The serve fixture receives `accepted\n` only after the client completes real source
acceptance; it validates the actual warrant/task/timer before trusted arrival. For
expiry it later receives `expire\n`, checks the actual fighting target, and advances
only the host fixture clock. Credentials, wire dialogue tokens, saves and raw logs stay
inside a mode0700 temporary directory. Connection configuration is mode0600. The runner
removes them and exports only sanitized reports plus source/binary hashes and optional
rendered captures. Each mode requires persisted terminal validation and a fresh host
login before success is reported.

## Verified checkpoint

The first current-code run built with zero warnings/errors and passed all five TCP
scenarios (97 assertions). Evidence is in `results/tcp-20261006-1/report.json` with
117 source, binary and native fingerprints beside it. Assertion totals can vary with
actual combat RNG; no combat outcome was obtained by retrying a failed fixture or by
changing its RNG. Rendered/live-controller results are separate runner artifacts.

The real production Godot controller then passed all three live modes against the
separate production TCP host: defeat142, surrender33 and expiry29 assertions (204
in total). That historical intermediate run (not included in this final package) verified stable sources/binaries,
terminal disk reload and restarted login for every mode, and removal of all private
credentials/configuration/save/signal files. This run was headless; it does not prove
rendering or manual input. Actual display/video evidence is recorded separately.

## Final repaired client verification

The queued-target retirement fix was followed by the final rendered defeat run (148 assertions) and the same client DLL against surrender (33) and expiry (29). All three final runs preserve matching source/binary fingerprints, independent stopped-store reload, restarted authentication and private-fixture cleanup. See `results/verification.json` and `client/QA/WantedCombatVerification.json`. The earlier 204-assertion headless checkpoint above is historical, not the repaired client build.

Verbose sanitized controller traces and the full affected-host provenance are stored losslessly as `.json.gz`; use `gzip -dc FILE.json.gz` to inspect the original JSON. `results/compressed-evidence.json` records original and compressed sizes and SHA-256 values. Video/screenshots are delivered through Library; repository evidence retains their hashes rather than another media copy. No runtime libraries, credentials, save snapshots or private connection files are published.
