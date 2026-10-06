# Owned warrant and source ordinary EXP composition

This isolated acceptance suite enables `WantedWarrantRoot` and
`WantedExperienceRoot` together on the production `BusinessServer`. It introduces
only tests and dedicated client QA. Production code and all prior tests/reports
are checked against the pre-work SHA256 manifest.

The complete path is real authenticated TCP: idle actor → original officer
acceptance → actual owned GDP(2,0,338) inventory item → opaque item dialogue
choice → original `NewWorld` and `SetFightState` → normal deferred durable
map-entry dispatch → source-created entity → source dialogue → actual HP combat
→ original main/companion death scripts → ordinary source EXP projection →
original officer turn-in → stopped disk reopen and authenticated restart in a
separate OS process. No arrival injection, `SetPositionFromServer`, direct live
state write, client position request or injected network response is used.

Only the initial NEW test observations are imported, while the store is stopped
and exclusively held. These include actual level86, explicit FightState0/no party,
the existing provisional 1500HP acceptance profile, experience balance, known
selector0/predicates5 and6, configured level cap, and known VIP task observations.
Source EXP import derives T(87)=477764379 from the pinned original catalog. The
second actor has no source EXP facts. The negative case has no VIP observation;
installing source EXP must not grant travel access or default Unknown to zero.

| TCP case | Before | Source requested | Applied | After |
| --- | ---: | ---: | ---: | ---: |
| Exact level86 threshold | 477675627 | 88752 | 88752 | 477764379 |
| Already ready | 477764379 | 88752 | 88752 | 477853131 |
| Storage saturation | 1999999999 | 88752 | 1 | 2000000000 |
| Already capped | 2000000000 | 88752 | 0 | 2000000000 |
| Configured level cap86 | 477675627 | 88752 | 0 | 477675627 |

All positive cases retain actual level86 and the visible
`source-ordinary-exp-v1` policy. They check the original source branch after
`ModifyExp`, all three companion deaths, exact source rewards, consumed warrant,
replay rejection, foreign ownership, relogin, disk reopen and a genuinely new OS
process. Configured EXP denial still permits the original quest/companion/reward
sequence. The source draw seam chooses the minimum permitted branch; combat RNG,
damage and HP death are unmodified.

At `SetFightState`, a separate read of the committed save must show the source
destination plus3/plus3, FightState0, one real map-entry receipt and zero entities.
Only after the item VM unwinds does the normal scheduler create its target. This
checks that adding source EXP does not alter travel durability or dispatch order.

## Dedicated Godot composition

`client/QA/WantedWarrantExperienceLiveAcceptance.tscn` uses production
`BusinessMain`/`GameConnection` methods for two workflows: exact threshold and
storage saturation. It uses the same combined host fixture, performs actual owned
item use and opaque travel, fights the real source entities, turns in, logs out
and logs in again. It checks the production source EXP text, readiness, actual
level86, policy and unsupported manual-level-up message. Repeated use, travel,
attack and turn-in input must preserve one production request in flight.

The headless check is controller/TCP acceptance. It does not claim rendered UI,
manual mouse input, original NPC appearance, walking, collision, coordinate
conversion, full native bookkeeping, or original GS execution. The original GS,
stopped NPC16 and oldLua branches are not executed.

## Shared serial build/runtime lease

Use the approved SDK/cache paths and fresh result directories. Never run another
host, client or build concurrently with this suite.

```sh
dotnet build tests/WantedWarrantExperienceHost/WantedWarrantExperienceHost.Tests.csproj \
  --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet build client/Jianxia2.Client.csproj \
  --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
python3 tests/WantedWarrantExperienceHost/run_tcp.py \
  --dotnet /approved/dotnet --native-directory /approved/warrant-native \
  --maps /approved/maps_s.pak --output /fresh/results/tcp
python3 tests/WantedWarrantExperienceHost/run_godot_live.py \
  --dotnet /approved/dotnet --godot /approved/Godot \
  --native-directory /approved/warrant-native --maps /approved/maps_s.pak \
  --output /fresh/results/live --mode all
```

The new project source-links the unchanged TCP transport, character/combat
imports, warrant fixture and experience fixture. Its dedicated workflow helpers
are adapted from the existing warrant and experience suites. `CompositionFixture`
performs the combined stopped imports and constructs the host with both roots;
it never calls the legacy-arrival experience workflow.

Ephemeral random credentials and raw saves stay in0700 temporary directories;
connection/reopen configuration files use0600. Reports retain only sanitized
results and SHA256 closure, and success requires private-directory cleanup.
Native and map hashes are independently pinned in `results/verified-inputs.json`.
Only successful fresh runner reports establish executed verification.
