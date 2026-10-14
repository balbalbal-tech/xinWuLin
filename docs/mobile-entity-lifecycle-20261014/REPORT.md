# Entity creation/removal lifecycle (2026-10-14)

## Concrete defect and minimal repair

The supported static bootstrap client admits a remove83 followed by create82 with the same full GUID. Its Pump may consume both frames before the renderer sees a snapshot. Before this repair, AdventureView.ReconcileMobileActors only compared GUID membership; EnsureMobileActor returned immediately for an existing actor or in-flight load with that GUID. A static Hero reconstructed with a new name could therefore retain the old rendered actor, and a byte-identical replacement could retain an old loading task. The old pending test also used record value equality, which cannot distinguish two identical creations.

Each accepted82 already creates a new immutable Hero/NPC projection object. The repair uses that existing local reference identity: MobileBootstrapSnapshot.ContainsCreation requires the current projection instance, matching full GUID and Entered state. AdventureView tracks the projection belonging to each rendered actor, releases/cancels mismatched rendered/pending creations, and gates asynchronous publication by the same identity. Late non-cancellation asset-loading errors are gated by the same current pending/creation identity before they can fail presentation. A superseded or deleted load cannot tear down its replacement; a current creation failure still fails closed. The original Hero-to-map binding check is preserved. No wire field, packet number, source generation, server synchronization mechanism, or new public gameplay behavior is invented. Unrelated NPC changes preserve the Hero projection reference, so they do not restart Hero assets. The f5106b00 ConfigureDirectSourceLocomotion call is preserved.

This does not make duplicate82 refresh supported. The current limited facade still fails closed on82 for an existing GUID, rejects dynamic remote Player membership, validates the entered instance, and rejects in-scope Hero recreation in the one-path/repeated-path profiles. The repair affects only already-admitted creation/removal transitions.

## Verified results

- Original f5106b00 view methods: expected red on same-GUID replacement/new-load assertion.
- Real TCP/facade lifecycle: Debug 55 and Release 55 PASS.
- Production view-method boundary regression: Debug 36 and Release 36 PASS.
- Complete Godot client: Debug and ExportRelease builds pass with zero warnings/errors.
- Initial fixture-only runtime-profile and console-thread scheduling mistakes were corrected; their failed logs are retained, and no production guards were weakened.
- TEST_EVIDENCE.json, COMPILE_INPUTS.json, DLL_PINS.json and raw logs identify the exact final validation.

## Original mobile source comparison

Pinned jian2Code source: 28a9d045635b830e32b03ef55364de13c1c4f6d8. Inspected GameSessionHandler.HandleCreateObject/HandleRemoveObject and AppGame.SpawnGameObject/DeleteGameObject/RemoveGameObject.

- Original82 reads a full ObjGUID, then SpawnGameObject looks up that full GUID. Existing Hero: LoadFormPacket then ConfigComponent. Existing non-Hero: ReadFromCreatePacket on the current locatable. New entities are created by type, added to directories, configured and PostInit'ed.
- Original83 reads the GUID, looks up the controller, removes it from directories and destroys its GameObject if present. Unknown GUID is a no-op.
- Reconstruction intentionally differs: duplicate82 fails closed rather than promising complete refresh of mutable original subsystems. Unknown83 remains a no-op; actual83 retires only the matched full GUID. Static83->82 recreates; movement-enabled Hero83->82 remains explicitly unsupported.
- No GS runtime was executed, and no GS packet schema was used.

## Regression boundaries

MobileEntityLifecycle drives the real production GameConnection receive queue and MobileBootstrapClient.Pump through a local TCP synthetic peer. It includes duplicate82 Hero/NPC rejection, exact fail-closed cleanup, unknown83 full64 identity, repeated83 idempotence, NPC recreate, static Hero recreate with changed/equal data, one-path/repeated-path Hero retirement/recreation rejection, before-enter82, foreign-instance82 and unsupported remote Player82. Multiple frames are queued before one Pump to reproduce the actual snapshot-coalescing condition. It is not a production server/Lua/GS integration test.

MobileEntityViewLifecycle executes three verbatim production view methods and the actual asset-loader exception body with engine-boundary doubles: ReconcileMobileActors, EnsureMobileActor, MobileActorCurrent and LoadMobileActor.catch(Exception). generate_view_methods.py extracts these methods from the selected original/patched file and records its hash and generated-source hash. The baseline run uses the original f5106b00 animation-overlay view, while the repair run uses this patch. It checks active and pending Hero/NPC replacements, identical record values with different creation identity, cancellation, one new load, stale publication rejection, unchanged snapshot stability, and late non-cancellation failures before/after pending replacement or removal. Current-creation failure remains fail-closed. This source-slice test does not execute Godot or load assets. The complete patched Godot client is separately compiled in Debug and ExportRelease, without claiming a rendered live acceptance session.

## Reproduction

From a source tree containing this overlay:

    python3 tests/MobileEntityViewLifecycle/generate_view_methods.py client/Business/AdventureView.MobileBootstrap.cs tests/MobileEntityViewLifecycle/GeneratedViewMethods.cs
    dotnet run --project tests/MobileEntityLifecycle/MobileEntityLifecycle.csproj -c Debug
    dotnet run --project tests/MobileEntityViewLifecycle/MobileEntityViewLifecycle.csproj -c Debug

Repeat both tests with Release. Whole-client compilation needs the existing official Godot.NET.Sdk 4.6.3 setup. Validation evidence records exact commands, artifacts and limits; no display result is inferred from compilation.
