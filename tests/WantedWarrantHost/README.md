# Owned warrant source travel acceptance

This suite exercises the production authenticated TCP host, the pinned original
`tongjiling.lua` item menu and callback through the bounded modern Lua adapter,
real actor/world membership, the durable map-entry scheduler, and the existing
source encounter/combat/reward/turn-in workflow.

The fixture begins with two independently authenticated idle actors. It imports
no warrant, assignment, timer, region, arrival receipt, target, death or reward.
The original officer acceptance must create the actual GDP(2,0,338) item. `Use`
echoes its exact canonical inventory Key, and `Choose` echoes only the opaque
source menu identity. The source determines the destination and adds +3/+3.
There is no host arrival signal, direct fixture movement, client coordinate
write or injected network response in this success chain.

All initial observations are explicitly **NEW isolated test data**:

- Actual level86, the current `new-wanted-acceptance-player-1500-v1` own combat
  profile,1500HP, XP100, declared next threshold10000000 and six spirit counters7
- Known FightState0 and no party, so actual source Fight1 is independently visible
- Task1300=0 and exact task1301 under `new-utc-unix-seconds-int32-v1`, fixed UTC
  epoch2026-10-06T12:00:00Z with explicit test advancement or real elapsed time
- VIP/non-VIP/expired observations are imported only while stopped and idle;
  the Unknown fixture has no VIP observation. Nothing grants production VIP
- The existing source draw seam selects the minimum branch. Real combat RNG,
  damage, HP death, source rewards and inventories are not injected or edited

At the source SetFightState host call, the fixture independently reads the
committed disk snapshot. It requires the actor at the actual source destination,
FightState0, one real map-entry receipt and zero entities. This proves NewWorld
was durable and encounter dispatch did not reenter the borrowed item VM. After
the callback returns, the normal scheduler must create exactly one source target.

The TCP suite covers trusted-import atomicity, missing observations, stale
generations, live exclusive store ownership, anonymous/unselected/foreign
clients, wrong item identity, strict unknown/duplicate JSON fields, lifecycle/
actor/warrant revision fences, old/closed/replaced/logout menus, repeat choices
with the same and new request IDs, VIP expiry and quest deadline equality,
same-map with and without a real encounter, resource failure before and inside
NewWorld, source HP combat, three companion deaths, original officer rewards,
disk reopening and authenticated restart.

Six persistent save failures stop at Reserved, NewWorldPending,
NewWorldApplied, FightPending, FightApplied and Finished. The write fault stays
installed through shutdown. Tests reopen the exact last successful disk prefix,
verify pending is not treated as applied, never rerun the source tail, recover
only genuinely durable map-entry receipts and confirm lifecycle expiry still
works. Resource-disappearance tests use an explicitly restrictive friend-test
gate, which cannot make an unavailable real catalog resource available.

The final success save is also verified in an actual separate OS process. That
process reopens the stopped save, starts a new production host, logs in over TCP,
and verifies no source travel is rerun. This is distinct from in-process server
reconstruction. The Godot fixture performs this check before reporting success.

## Running under the shared serial lease

Do not build or run concurrently with another owner. Runners execute already
built outputs and require fresh output directories:

```sh
dotnet build tests/WantedWarrantHost/WantedWarrantHost.Tests.csproj \
  -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
python3 tests/WantedWarrantHost/run_tcp.py \
  --dotnet /approved/dotnet --native-directory /approved/warrant-native \
  --maps /approved/maps_s.pak --output /fresh/results/tcp
python3 tests/WantedWarrantHost/run_godot_live.py \
  --dotnet /approved/dotnet --godot /approved/Godot \
  --native-directory /approved/warrant-native --maps /approved/maps_s.pak \
  --output /fresh/results/live --mode all
```

`--persistence-only` runs the bounded resource/failure-prefix subset. Godot modes
are `vip`, `nonvip`, `expired`, `unknown` and `all`. The live scene invokes the
production BusinessMain/GameConnection item and dialogue controls, then queries
the actual encounter and uses the existing talk/attack/turn-in path. Repeated
use/choose/attack input must produce one in-flight production request.

Headless Godot acceptance does not prove rendered or manual mouse/key UI input.
Optional `--render` uses the available real display and captures the already
declared NEW encounter layout/model mapping. The missing original UI closure is
not replaced or claimed restored. No run claims original GS runtime, collision,
walking, original UI/model parity or a GS-to-Unity coordinate conversion.

## Privacy and provenance

Every fixture uses random ephemeral credentials in0700 temporary directories;
connection and subprocess-verification JSON files are0600. Credentials, opaque
tokens, saves, raw stdout/stderr and private configuration paths are never
exported. Runners retain only sanitized reports, source/binary/native hashes,
cleanup checks and optional rendered captures. The authorized source package is
read-only. A runner succeeds only if its own assertions, host disk/process
verification, source/binary stability and private-directory cleanup all succeed.

This README is a test contract. An executed result is established only by a
successful report in a fresh `results/` directory; implementation alone is not
validation evidence.
