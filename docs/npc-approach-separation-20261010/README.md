# NPC approach stop distance

This focused client change requests a reachable point beside an NPC rather than the NPC center. It does not change shaders, depth, camera, geometry, actor feet anchors, Host code, or combat behavior.

## Behavior and original-source boundary

The original client keepDist flow is the reference intent. Selected original Quanzhou guard, merchant and task NPC prototypes use distance 1.0. The rebuilt Host already owns contact validation within its inclusive 1.0 radius and clear native-navigation segment. The NEW adaptation requests a 0.95 ring point, reserving 0.05 for float/Q16 rounding. It prefers the final incoming route direction and tries at most 16 deterministic alternatives. Invalid, unreachable, invisible and zero-direction candidates fail; there is no NPC-center fallback. This is not a claim that every original NPC used the same distance.

An already contactable, saved-idle character still opens the menu without walking. Existing overlap is not teleported apart: first walk away, then click the NPC again. The original NPC position remains the intent's stale-identity target; the requested walking endpoint is separate. Server route acceptance, saved arrival, fresh contact, one-shot State-to-Open, cancellation, reselection and late-reply ownership checks remain authoritative.

## Exact change

Three production files and five related QA files are listed in SOURCE_FILES.json. The only modified pre-existing production file is BusinessMain.NpcApproach.cs, with one callsite block changed. The six previously published d371 pending-recovery production files are unchanged. No uncommitted combat overlay is included.

## Verification

- Full client build passed. 418 handwritten documents match the PE/PDB-linked producer; all 8 released source files match exactly. That test producer also contained a separate occlusion-diagnostic QA file, which is excluded here.
- Controller tests passed 330 checks: planner 109, NPC approach 62 and path ownership 159. The earlier standalone planner 109 is the same scope, not an extra 109.
- Actual BusinessMain and the unchanged d371 Host passed 138 live loopback-TCP checks: 14 available NPC menus opened with saved authoritative contact, three unavailable capabilities were respected, for 17 advertised NPCs total. Walked endpoints were 0.94999754–0.9500047 units from NPC feet. Nearby reopens sent no movement. Legacy guard approach, path cancellation/reselection and late-arrival fencing were exercised. No quest acceptance/reward, purchase or travel transaction was automatically selected.
- These client/controller/Host checks are headless and do not establish rendered pixel correctness or Windows execution.

The separate GLES diagnostic remains a retained failed run. Its far-north overlap precondition was too restrictive for a view with zero actual projected overlap, and it aborted before same-feet/planned-contact capture. QA v4 is separate and unvalidated for this release. No all-green rendering claim is made, and neither the diagnostic shader changes nor its QA v4 files are included.

TEST_EVIDENCE.json contains bounded facts and receipt hashes only. Raw logs, temporary accounts/saves, credentials, process coordination, runtime binaries and internal review bodies are excluded.

## Applying and reproducing

Base commit: d371ea30ceda355f3df0e2b3b840bcfff9a7e791. Verify all four modified-file preimages and four new-source absences before applying this exact set. The ordinary client project already compiles these C# paths. Existing NpcApproachProbe and NpcPathOwnershipProbe scenes exercise the controller cases; the unchanged tests/PathNpcApproachHost fixture supports the real TCP case with original navigation/resources and a fresh disposable test world. Separately obtain the authorized .NET 8/Godot toolchain and original resources. Do not run historical DLLs as proof of new source.

If main or one of the preimages changes, rebase and inspect the new scope before publication; never overwrite unrelated work. This package is a source publication candidate, not a deployment or an independently complete game clone.
