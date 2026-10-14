# Ordinary Godot adapter: bounded design for review

Status: static design only; no SDK slot and implementation preparation authorized; SDK/runtime not yet allocated. Preceding ordinary-object-receiver-candidate stays frozen.

## Reachable scope

Add an explicit QA scene `client/QA/OrdinaryObjectsAcceptance.tscn` with `OrdinaryObjectsAcceptance.cs`. The scene boots real AdventureView geometry through its existing map snapshot API, then attaches the reusable production ordinary adapter after GeometryReady. Fixtures use actual MobileWorldCodec EncodeCreateObject/EncodeRemoveObject (or source-golden full payloads), never constructed final registry entries. It feeds full application Packet(82/83,payload) to the already-existing New_DecodedOrdinaryRegistry and reconciles actual ActorView nodes. This is a controlled multi-entity renderer acceptance entry, not a TCP/Host AOI profile. Capacity is explicitly 8 ordinary objects. Existing bootstrap two-object cap and its network routing remain unchanged. No new server range/timing/known-set rule.

## Files proposed

- NEW client/Networking/OrdinaryObjects/New_OrdinaryRenderProjection.cs: bounded pure projection validation for current fixed resource contracts and mutable display values; no registry replacement.
- NEW client/Business/OrdinaryObjectActorAdapter.cs: actual Godot Node3D child, uses existing registry Entry/CreationIdentity, ActorView, MobileBootstrapAssets.VerifyActor/VerifyLoaded, SourceModelLoader and existing map coordinate conversion. Owns only its ordinary actors/pending loads.
- NEW client/Business/AdventureView.OrdinaryObjects.cs: attach/reconcile/detach adapter against current MobileBootstrapViewBinding and GeometryReady, plus narrow QA observations.
- CHANGE client/Business/AdventureView.MobileBootstrap.cs: call detach in existing DropMobileBootstrapActors teardown, before parent clears actors/geometry. No modifications to networking Pump or normal fixture acceptance.
- NEW client/QA/OrdinaryObjectsAcceptance.cs and .tscn: explicit runnable Godot acceptance scene with deterministic frames and async gates.
- NEW tests/OrdinaryRenderProjection project: pure projection/admission tests, negative controls; actual Godot lifecycle assertions live in QA scene, not mocked as engine evidence.

## Admission and existing assets

Reuse only three currently admitted asset paths: male1011, npc_10045 and its spear. Remote Player must be ordinary PlayerCreateBody (not Hero), CreateConfigId1011, ModelId0, with unsupported equipment/interaction/path/attachment/active-effect state rejected. Creature must retain the validated CharPrototype1116/Model4075 resource contract; SpawnId24849 accepted as the source template, arbitrary full GUIDs are explicitly NEW preview copies and not additional recovered spawns. Both require current instance, finite position/direction, bounded name, supported static state and valid stats. Position/name/dead fields supported only where actual renderer update methods exist; unsupported fields are rejected or expressly retained as non-rendered metadata, never fabricated assets. Heading initially retains explicitly NEW fixed display convention from current bootstrap, not recovered wire rotation.

The new projector must not weaken existing ProjectNpc checks. Resource kind/model/equipment contract is immutable per CreationIdentity. Any refresh changing that contract is rejected before registry Receive82, preserving prior actor and data. Unknown assets never fall back to male/NPC.

## Lifecycle

Registry remains the authority for entity lifetime; adapter keeps no alternative entity registry. For each published actor or pending load retain the exact Entry, ScopeIdentity, CreationIdentity and a pending-operation object. Same-entry82 only replaces data and updates existing actor plus its retained Label3D; never Initialize/asset-load/add actor again. Reconciliation enumerates an explicit tracked GUID set owned by the controlled receiver adapter, resolving every GUID through the existing registry (registry currently exposes no Entries collection).

At every await boundary and before failure/finally action verify adapter active, map binding, registry Active, entry Alive, exact current FindController reference and pending reference. Before publishing re-read the current Entry.Snapshot, re-project and verify immutable resource contract, then apply latest position/name/dead fields. Thus refresh during loading cannot publish an obsolete snapshot. Scope/entry identity is never substituted with Snapshot reference.

83 performs registry removal then adapter reconciliation immediately: remove pending from dictionary before Cancel; detach/release actor and invalidate token. Same-GUID82 creates a new Entry/token/pending. Old completion/error/finally may only affect its own operation and must not erase/fail the replacement. Adapter detach/exit cancels all pending, removes actors, and marks itself inactive before parent geometry release. Historical snapshots cannot publish after registry Retire. Godot owner thread only; no concurrent Dictionary access.

## Tests and acceptance commands

Pure tests: Player and Creature accepted exact resource contracts; unknown type/asset/instance/unsupported equipment rejected before mutation; full64-bit identity; resource-changing refresh rejection with old data intact; mutable supported fields validate.

Actual scene, invoked with `godot --path client res://QA/OrdinaryObjectsAcceptance.tscn -- --ordinary-qa-output <fresh-absolute-dir>` after authorized build: three ordinary actors (two same-template Creature copies and one remote Player) prove capacity beyond the old two-object fixture; VerifyLoaded proves actual assets. Duplicate82 retains Actor instance ID and CreationIdentity and updates name/position; refresh while asset publication held publishes newest values;83 removes actor and cancels pending;83→sameGUID82 while old load held produces only new actor; stale task failure/finally cannot remove current operation; malformed/unsupported refresh leaves prior state; scope retirement and view clear release everything, counts reach zero. Test gates must cover real async publication and report whether headless or graphical. Headless node/lifecycle assertions are the requested engine acceptance; no screenshots/video or extra UI are required. No engine success claim from a .NET build alone.

Build plan: isolated baseline copying pinned source and existing cached Godot SDK, no edits to frozen candidates. Dual pure configs, production negatives, actual parent client Debug build, then engine acceptance only when root provides SDK/runtime slot and verified resource baseline. If assets/runtime unavailable, report exact blocker rather than substitute mocks.
