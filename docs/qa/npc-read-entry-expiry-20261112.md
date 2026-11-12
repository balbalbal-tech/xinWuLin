# ReadNpc entry-expiry feedback: actual five-case and fullClient QA

## Change and current status
Candidate changes exactly one ReadNpc entry line from silent Expire/Close to the published TryExpire helper, same Close, then its notice. Production compilation is complete; publication awaits final review on published K base `498f811f9965a30f074a9be12f818b81c9c5051f`. The fresh overlay preserves all 1,864 other inputs, including the published resource cap. The complete candidate Client compiled with zero warnings/errors; only the five controlled fixture cases were executed. AcceptNpc remains unchanged. This is NEW reconstructed feedback, not asserted original-game wording.

Actual bounded CLI passed compiler0,CPU0,guard0 and independent read-only outer0. The compiler log is129bytes of banner only, with no diagnostic warnings/errors; run log is297bytes with exactly5CHECK plus1PASS. Raw fixture MVID5cbcb759-fd20-475f-abf6-365e5210c02d; exact five PDB documents and embedded sources were verified. The CPU5 result is separate from the complete Client compilation recorded below. Neither proves real Main/Godot/UI/keyboard/ACK, Auth/Directory/Store or bridge1267 execution.

## Five actual controlled cases
| Case | Observation | Boundary |
|---|---|---|
| Expired click before periodic | At30001ms, one Close and expiry notice; no continuation; later periodic helper produces no second notice | Explicit test ordering, not observed engine scheduling |
| Exact30 then next millisecond | At30000ms continuation increments once without deadline renewal; at30001ms one Close, no additional continuation | Continuation double is not a real operation/send |
| Pending click gate | Pending request at expired time keeps menu/request and unchanged status, with no Close or continuation | Uses actual State pending admission, not a server session |
| Readiness/health/position | Each preceding gate returns without consuming menu or changing status | Three controlled gate values, not gameplay death/connection tests |
| Repeated closed clicks | After one expiry, later status survives repeated click and Cancel; no extra notice/continuation | Close double calls actual State.Cancel, not full Main.CloseNpc |

The source catalog and contract JSON are real; clock, roster/position/token and Close/status/continuation are explicit test boundaries. Zero continuation on expiry proves only that the extracted branch cannot reach its downstream boundary, not an observed socket send count.

## Resource and cleanup evidence
Final pre-release time6.609716213999491s, receipt preparation6.605679439999221s; peak sampled RSS122425344bytes single/159854592bytes total including supervisor. Output4079616bytes; completed external evidence32768bytes. Receipt remains truthful release_ready with false released/closed fields; actual terminal supplies successful release/close and bound receipt hash. Independent checks observed both original identities absent includingZ, three global empty scans, and singleton27:2359394 reacquired/released/closed. The parent independently read that cleanup and closed the runtime window. No automatic rerun occurred.

## Remaining gates
- Independent CPU5 actual-scope review is complete (SHA256 `6fb25eafd0826d8e3f08b00c2e28fcb59475ee2621c1cb4317ef6e8e4e35c05d`). It accepts only the stated controlled fixture scope.
- FullClient candidate compilation completed on published K 498f plus the one-line ReadNpc candidate. Its independent actual review is accepted (SHA256 `3bb1a47dab50f2fc0152a961c19f6d9629682b759b025e4c317d829399f0382e`); final publication review and current-base verification remain required before parent-managed publication.
- Portable MSBuild recipe is prepared but not run.
- User game acceptance remains separate.
- Historical periodic CPU18 CS2023 warning and all v1/v2/v3 holds/preparation failures are preserved.

## Portal source compatibility
The successor source checker accepts exact new Main258768df… while preserving historical Portal fixture/bindings and the a22d NPC validator/record. Tick/cancel character offsets and Escape condition are unchanged; ReadNpc begins at54459 after them. Five negative source checks reject bad identities/offsets, including expected old NPC whole-Main rejection. This is source compatibility only, no Portal runtime rerun.

## Identity and path boundaries
The production method belongs to `Jianxia2.Client.Business.NewConfiguredWorldMain`, which has no ScriptPath. The separate registered `Jianxia2.Client.Main` retains `res://Main.cs`; these are not the same type. The actual raw artifact gate targets the former by MethodDef/RVA and concrete PDB source while preserving all 388 real script registrations. No runtime loading or Main execution follows from that metadata gate.

The five raw PDB document names and embedded-source names in `tests/NpcReadEntryExpiry/evidence/actual.json` are projected to the exact repository-relative fixture snapshots. Source hashes, MVID and all other proof values remain unchanged; original raw report hash and byte count are retained. This changes presentation only, not the actual run. The original QA draft and all failed/held preparations remain unchanged.

## Actual complete Client compilation
One offline restore and one Debug build, supervisor and independent read-only outer reader all exited 0. Build logs report 0 warnings and 0 errors. Four actual PE/PDB pairs bind the copied 1,865-input source graph: only New_ConfiguredWorldMain.cs changed, and published resource-cap source 3cc9dbde remains. Client MVID is `d6ba4a75-c7b0-4732-8199-13282d108a5f`, with 1,532 source documents, 2,480 generated documents and all 388 real registrations. Analyzers and Godot generators remained enabled. ReadNpc, _Process, helper, cap/validator and six Stop methods retain raw method/source bindings.

Actual final pre-release time was 126.128581 seconds; peak sampled owned-tree plus supervisor RSS was 3,113,172,992 bytes. The honest held receipt has false released/closed flags; the distinct actual terminal confirms release/close and the same receipt hash. Independent checks found all six historical process identities gone, including zombies, three empty scans, and singleton reacquisition/release/close. The parent read the complete actual call chain and cleanup before closing the window. No rerun occurred. Successful cleanup is not proof of every exceptional OS path.

The three fullclient evidence records preserve actual identities and original raw/log hashes, with documented relative source and log-root projections. Full Client compilation is not full Client execution or game acceptance. The independent actual review accepts this compile-only scope. It re-read the exact outer/raw result, four PE/PDB pairs, all 388 registrations, eight selected method bindings, six Stop methods and original actual/cleanup calls without repeating runtime or live cleanup.

## Public static evidence checks
The repository-relative validator passed source/evidence consistency; 24 controlled negative evidence mutations were rejected. These Python checks test the validation boundary, not additional NPC scenarios or real OS exception paths. `python3 -B tests/NpcReadEntryExpiry/selftest_evidence.py` reproduces those static mutations.
