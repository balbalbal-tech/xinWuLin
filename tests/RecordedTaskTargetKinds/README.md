# Recorded task target descriptions

Extends the existing confirmed-record destination explanation. NPC destinations retain their original priority. Accepted Guide rows can describe the same admitted `NewReviewedGuideClientSelection` target used by navigation; the wording explicitly calls it a NEW bound task location, not an original story location or a confirmed route. Accepted Kill rows name only the exact source template ID. They do not select a live monster, invent a position, or claim current reachability/submission eligibility. No navigation/request/permission changes.

Owner, current snapshot, pending-read and deployment guards remain intact. Ambiguous/missing Guide selection or more than one matching Kill definition produces no explanation. Completed rows do not acquire a Kill target. The production before-blob is `ec7ec4e2c671743731d8b01f40b55262dd68b083` at fixed `95eb047afbc2054115b63dd9262afee1d65d2a87`.

## Necessary verification

On 2026-11-14 UTC, direct Roslyn `/noconfig` with .NET SDK 8.0.428/reference pack 8.0.34 compiled the complete changed business partial, the real `client/Business/New_ReviewedGuideClientSelection.cs`, real `shared/New_ReviewedGuideTaskPolicy.cs`, and the three test files in this directory. Compilation and the controlled program exited 0; compiler stdout/stderr and runtime stderr were empty. Eight groups covered admitted Guide fields, missing/duplicate Guide definitions, Kill template without a fake point, duplicate Kill definitions, completed rows, deployment mismatch, and preservation of the NPC-first branch. Inputs were unchanged and both process groups closed.

`Facades.cs` explicitly substitutes record/binding/state/NPC services. `GateSlices.cs` contains exact historical navigation predicates from `New_ConfiguredWorldMain.TaskNavigationGuide.cs` and `New_ConfiguredWorldMain.TaskNavigationKill.cs`; regenerate those snapshots if the methods change. The real selector and policy are linked from their production paths, not duplicated here. Compile those five support files with the production partial as a small console program; do not include the full production binding types together with the facades.

Production SHA-256: `6dbaf280d4e35088eb089811c2a49658f2f311760a793920928c753b5cf67f2b`. This is a narrow method check, not a full Client/API build, Godot/native rendering, real network, source deployment loading, Auth/Create/Store, or gameplay acceptance. Displayed fixed data does not prove the route can currently be completed.
