# Durable mobile practice root retirement

## Status and scope

Local verification completed on 2026-10-18: the unchanged production baseline reproduced the durable-pending block (93 checks); the two-production-leaf fix passed the same death/reconstruction chain plus Logout and socket-finally retirement (112 checks). Both successful chains compiled with zero warnings/errors and exited naturally0. The original failed attempts below remain part of the record.

The defect is an accepted root left durably pending after Unselect removes its in-memory context. The matching world/UID/creation pending guard then correctly prevents a source-due NPC replacement. This patch must close the root, not weaken that guard.

## Approved minimum production change

Two production leaves: a new `BusinessServer.MobilePracticeRetirement.cs` partial and precise `BusinessServer.cs` hooks. The explicit Unselect entry cancels a captured current root before RetireMobileSelection. Generic RetireMobileSelection stays unchanged because bounded portals invoke it inside their existing whole-transition publication.

The retirement operation is not a new gameplay admission. It captures exact peer selection, account-owned character/generation, current player lease/root, registry/handle, durable metric and root sequence/operation/target creation. Only this synchronous retirement path may operate while its socket is already closing. Ordinary cast admission remains unchanged. No target lookup can rebind the stored root to a new creation.

A private proposal uses the existing StageMobilePracticeCancel. Existing wholecommit performs fingerprint/CAS and publication. MP/Gas debits, impacts, RNG receipts and all prior records are retained. No late176 or owner197 is invented during departure; the existing scope/83 cleanup remains authoritative. Repeated Unselect after a terminal root is a no-write operation.

If the store is not safely saved, identity checks fail, or any commit fails, enter the existing global recovery mode and retire the selection. No successful leave/logout acknowledgement should be sent after recovery. No background retry, tombstone queue, receipt deletion or automatic refund is added.

## Finite verification

One ordinary two-peer profile, original fresh creation, Task261/622/learned35+46, whole original47 navigation and actual49 stop-token/SpatialReady gates. No NPC/HP/RNG/position/save edits. A accepts46/188 with real MP8 then leaves before impact. B kills the same creation using bounded actual35 results. Baseline explicitly captures action6 due with delay540 and recovered boundary0x5bf215, yet the old creation remains blocked by A's pending receipt. A successful baseline run proves that defect; it is not a passing fix.

The fixed run repeats the same chain and requires durable cancelled status, preserved full accepted history, and actual83→82/new creation/HP144. Two additional short roots cover Logout and socket-finally; the latter closes after one actual35 impact and requires that exact committed impact remain, without a second hit or repeated cancellation write. These use the same pair and do not repeat the death/respawn matrix.

Only actual source death/deadline and existing NEW reconstruction are claimed.540 is the pinned finite configuration field, not a guessed wall-clock timer; the unrecovered GS continuation remains unknown. The current one/three/29 target lists and writer/AOI capacities do not change. The blade-action demo remains no-damage.

No Godot, new resources, additional writer, original protocol changes or GS successor research are required.

## Actual result and recovery history

- Before the environment reset, the first build was observed to exit1 with two CS1061 errors: the fixture read a nonexistent `due.DelayFrames` property. The test was corrected to the existing `ReadPracticeRespawnDelay()` API. The old raw log/lock were lost in the reset; only the observed tool result and exact recovered candidate bytes remain. No hash readback of that lost log is claimed.
- The recovered environment initially failed before MSBuild project evaluation because the inherited XDG runtime directory prevented the .NET `NuGet-Migrations` mutex. A task-local `XDG_RUNTIME_DIR` fixed initialization, verified independently. This attempt was not a C# compilation or TCP run. A separate nonexecutable runner invocation exited126 before starting the script; invoking the same runner with bash then proceeded.
- `baseline-recovery-first`: build0/0; TCP134. A46 had genuinely accepted MP8 and left a durable pending root. The fixture then incorrectly waited for193 from B35, although this profile negotiates FuhuTiming only and the existing35 compatibility producer sends188 then195. B kill/source540 was not reached in that attempt.
- The one-leaf fixture correction matches46 Chant193 or35 Cast195, exact display/accepted instance and nonzero serial. No extra timing capability or production behavior was introduced.
- `baseline-recovery-second`: build0/0, TCP0,93 checks. B's one real35 root dealt90 then54. The actual recovered source due was frame2055 against deadline2054, with configured delay540 and boundary0x5bf215; additional accepted opportunities still left the same dead creation blocked by A's durable pending root.
- `fixed-recovery-first`: first build0/0, TCP0,112 checks, zero runtime source/fixture revisions. B again dealt90 then54. A's cancellation permitted actual NPC initial82 → old83 → new82, with a distinct client/server creation and HP144. Logout preserved the accepted MP8; socket-finally after one committed35 impact preserved the full receipt and debits, cancelled the root, and produced no late second impact or repeated write.

Actual recursive MSBuild evaluation covered69 projects. The baseline closure contained1234 evaluated input entries including None (1122 excluding None-only items), and the fixed closure1235 (1123 excluding None-only), plus33 runtime resource entries. These are evaluated inputs, not an asserted Csc source count. The successful second baseline and fixed locks separately include the actual ancestor NuGet configuration, environment script and other existing probed build configurations; absent configuration probes were recorded too. All candidate/input/runtime/external hashes were read back unchanged after each successful run. The original maps_s.pak and native Lua library were restored with their exact known identities before TCP.

This finite chain proves the ordinary35/46 departure defect and correction. It does not test all29 simultaneous NPC deaths, all skills/profiles, a disk-failure injection, or a new blade-combat mode. The commit-failure fail-closed branch was inspected, not fault-injected. The source death deadline remains unchanged; replacement is the existing bounded NEW reconstruction. No fatal176 is replayed into a replacement creation.
