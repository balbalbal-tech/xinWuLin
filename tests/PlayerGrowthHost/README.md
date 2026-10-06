# NEW manual player growth: real host acceptance

This isolated suite drives the production BusinessServer through authenticated
TCP and the production BusinessMain/GameConnection Godot controller. Every
initial player value is an explicit NEW fixture observation. Canonical actor1
has no imported assignment, arrival, entity, death, completed task or reward.
The separate mixed-service compatibility cases explicitly import a legacy logical
target and held warrant for actor2; neither is used by the canonical reward path.

The base suite's reward cases use a trusted private host arrival. A separately
selected `--warrant-only` TCP / `--mode warrant` Godot case starts with explicit
NEW known VIP and FightState0 observations, uses the source-created actual held
warrant and its opaque VIP menu, and proves durable NewWorld at row+3 before
SetFightState. It uses no trusted arrival signal. Its later normal source Close
may replace the latest receipt without undoing the verified travel state.

The admitted operation is one manual86→87 upgrade. It consumes the pinned
477764379 EXP, adds11 to actual known potential37, and derives the next threshold
554206680. The refresh rule is explicitly NEW: existing base profile plus
MaxHp120, Attack12, Hit10, Dodge2 and fixed-defense1, preserving current HP.
The actual pinned Lua callback reads task3510=23 without writing it and produces
97 destiny attack and100 poison resistance under declared NEW host semantics.
The typed production damage filter respects that resistance; there is no poison
attack scheduler. Actual physical NPC strikes still use the same filter.

The source's timer is a declared NEW one-shot1000ms online timer. Tests use
explicit behavior17, owner-bound equipped book7/slot11, numeric-zero subdata,
read-speed3, task1538=0x01020304 and task2499=fixture-time-minus10. Numeric zero and
true are Lua-truthy; false and nil retain read-speed3. The selected NEW byte rule
clears the low byte of task1538. Neither timer nor byte behavior claims original
GS runtime parity.

Coverage includes:

- Exact and surplus balances; insufficient, forbidden and absent context
- Trusted import owner/revision/fact validation and atomic rejection
- All five request revision fences, cross-owner requests, unknown wire fields,
  repeated IDs and fresh-ID replay
- Real source-started fighting and actual NPC downing refusals; explicit PK,
  potential/revision limits and pending attack cooldown
- Same-snapshot actor87, potential48, preserved HP, refreshed combat profile,
  effects, tasks and revisions
- Actual source callback order, task3510 read-only and timer Lua truthiness
- Actual next source wanted acceptance, target dialogue and HP combat: the
  original death source reads real87 and awards90828 EXP, creates companions,
  and original officer turn-in preserves its other rewards
- Every observed growth/timer durable write prefix, held failed through host
  shutdown and reopened by a separate authenticated OS process
- Production Godot navigation, double input, pending controls, actual cache and
  UI state, next wanted reward, logout/reselection and separate host restart

Private0700 directories and0600 connection files contain random credentials,
saves, dialogue tokens and raw process output. Runners remove all such files and
export only sanitized reports and source/binary/native/map fingerprints.

Use only the lead's shared serial build/runtime lease:

```
dotnet build tests/PlayerGrowthHost/PlayerGrowthHost.Tests.csproj --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
python3 tests/PlayerGrowthHost/run_tcp.py --dotnet /approved/dotnet --native-directory /approved/native --maps /approved/maps_s.pak --output /fresh/tcp
python3 tests/PlayerGrowthHost/run_godot_live.py --dotnet /approved/dotnet --godot /approved/Godot --native-directory /approved/native --maps /approved/maps_s.pak --output /fresh/live
```

The default TCP run and Godot `--mode all` select the base scenarios. Add
`--warrant-only` to the TCP runner or select `--mode warrant` in the Godot runner
for the finite actual-source-travel composition. Always use a fresh output path.
The exact qualified runs and publication allowlist are in `results/VALIDATION.md`
and `results/PUBLISHED_EVIDENCE.json`.

This is scripted headless controller acceptance. Missing original UI resources
and manual rendered interaction remain separate. The original GS and stopped
NPC16/oldLua failure branches are never executed. Only successful fresh runner
reports establish that these tests were actually run.
