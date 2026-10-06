# NEW manual downed recovery acceptance

This suite tests the approved NEW manual policy against the production host and
production Godot controller. It does not claim original GS resurrection behavior.

The success path starts with stopped, explicit NEW observations: actor1 at the
held safe station GS100/(1607,2970), FightState0, level86, HP1/known MaxHp1500,
Dodge1, deterministic RNG seed1 and a fixed UTC clock. The player is alive; no
assignment, warrant, entity, arrival, downed state or recovery checkpoint is
imported. Source acceptance records the current assignment's safe return point;
the genuine source-created inventory warrant and opaque item dialogue perform
NewWorld then SetFightState; normal deferred arrival creates the target. The
original target dialogue starts combat. Real production NPC attack arithmetic
reduces HP1 to zero. The normal recovery packet then invokes original cancellation,
retires the owned encounter, returns actual world membership to the saved station
and restores full known MaxHp. Repeat attacks, ticks and replay requests must not
award or damage. The two terminal modes, already-expired/already-cancelled cases, all six NEW
phase-failure cases, and the live controller terminal outcome are reopened by an
authenticated fresh OS process using ephemeral random credentials. Return-to-play,
cooldown and source-prefix cases do not make that separate-process claim.

The earned scenario additionally uses an explicitly declared Attack500 test
profile to kill the primary target through the real attack operation before its
NPC cadence. Original death source sets task state2, grants 88752EXP and creates
companions. Their actual attacks down the player. A separately declared initial
owned GDP(2,2,8) inventory item provides a preexisting-item retention check; it is
not claimed as a newly earned drop. Recovery retains that item and earned EXP,
adds no turn-in award, charges no cash, and applies the original cancellation
penalty once. Original task1112 and player attack cooldown fields remain unchanged.

The pinned officer source computes nCoolTime = 1 - (GetTime() - task1112), although
its adjacent comment/help text says five minutes. Tests preserve the executable
one-second source rule. An immediate source cancel/reaccept attempt is denied
before one second, and advancing only the declared trusted clock by two seconds
allows a fresh capture. Genuine downing takes the existing1500ms NPC cadence,
so that source gate has already elapsed after recovery. The return-to-play case
therefore immediately accepts a new real assignment, records a different source
operation/region capture, uses its real warrant for travel and lands a fresh
authoritative damage strike. No new post-recovery wait is imposed.

Coverage includes living/in-combat rejection, every request revision fence,
foreign ownership, request replay, old accepted profiles with no point remaining
Unknown, already-expired/cancelled source without a second penalty, every NEW
phase durable-write fault, and every actual source-cancellation durable-write
prefix. Storage faults remain active through host disposal. Restart verifies the
real disk prefix: a cancellation not yet durably source-reserved may execute once; an interrupted
source prefix remains blocked with no blind replay, return or HP restoration.
Pending/blocked operations must not admit old NPC attacks or rewards.

Unsafe/cross-assignment point and capacity boundary tests are maintained by the
recovery authority lane. Their separate report is required for those claims.

The dedicated WantedRecoveryLiveAcceptance scene calls actual BusinessMain and
GameConnection methods, authenticates and selects the real account-owned actor,
and uses no injected replies. It repeats recovery input while pending, checks
actual recovery view text and button availability, verifies actor cache updates,
and logs out/reselects/reloads after completion. This is headless scripted
production-controller acceptance. Original rendered UI and manual mouse behavior
remain independent gaps.

Use the lead's shared serial lease for all builds, host processes and Godot runs.
The runners accept already-built binaries and the approved SDK/native/map inputs:

```
dotnet build tests/WantedRecoveryHost/WantedRecoveryHost.Tests.csproj --disable-build-servers -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
python3 tests/WantedRecoveryHost/run_tcp.py --dotnet /approved/dotnet --native-directory /approved/native --maps /approved/maps_s.pak --output /fresh/tcp
python3 tests/WantedRecoveryHost/run_godot_live.py --dotnet /approved/dotnet --godot /approved/Godot --native-directory /approved/native --maps /approved/maps_s.pak --output /fresh/live
```

Credentials, saves and raw process output remain in0700 private temporary folders
with0600 credential files. Reports are sanitized and include source/binary hashes.
Only successful fresh runner output establishes executed verification. No original
GS, stopped NPC16 or oldLua branch is run.

Final executed qualification is recorded in results/VALIDATION.md and
results/recovery-live-evidence.json: final-v2 TCP33scenarios/650assertions and
production Godot20assertions passed against the final compatibility-fixed sources.
The evidence manifest's exact publication allowlist excludes historical first/v1
runs. Runtime/test scope and original-UI limitations above are unchanged.
