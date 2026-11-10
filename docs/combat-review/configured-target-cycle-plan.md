# Proposed Configured select-only target cycle

Status: static design only. No default key or production selection behavior has been changed.

## Existing behavior and reuse

The actual two-BAT path creates NewConfiguredWorldMain. Clicking an admitted monster starts RequestClickAttack and its automatic approach/repeat loop. Q dispatches an immediate nearby attack. The persistent basicAttackSelection is currently captured only from an issued attack. Existing MobileBootstrap target cycling is a separate owner and cannot be wired directly into this entry.

MobilePracticeTargetCycle.Next already implements a NEW local EntityId-ascending cycle with wraparound. Reuse that existing helper unchanged rather than presenting a duplicate algorithm as recovered work. Its creation/life reference values can be constructed only from current admitted source/health objects for one synchronous selection pass. Previous selection must first resolve against Configured owner/life rules, then refer to that pass's matching candidate. No health DTO reference is retained as a cross-snapshot authority.

## Revised binding decision

A follow-up key audit found no T binding in the current Configured Main/UI source or project/scenes. Tab is not required by the user and participates in Godot GUI focus traversal, including establishing initial focus. The earlier proposal to intercept Tab in _Input is withdrawn. Prefer a clearly marked NEW T binding in _UnhandledInput after GUI handling, still subject to actual Godot event-dispatch verification before enabling. Existing Tab behavior must remain unchanged.

## Proposed ownership and input boundaries

- A new selection-only capture method accepts the current All31 owner, instance and validated complete-health row. It validates LifeId, generation, positive HP and source candidate membership; it does not manufacture an attack request or sequence. Stored identity remains connection/map/runtime-map/epoch/instance/entity/life, as in the existing selection.
- Proposed T input is handled only in _UnhandledInput after GUI dispatch, with no Control keyboard focus, modal or navigation menu, and current world/character action admission. Any focused Control retains its normal behavior. Tab and all modified combinations remain untouched.
- One non-Echo key-down may select once. A proposed held-key latch rejects duplicate non-Echo down events until key-up and resets on deactivation/world retirement. No event is queued while blocked. Echo cannot repeat selection or become a future action after a modal closes.
- Candidate authority is the current complete published HP snapshot intersected with admitted map candidates. Scene objects may restrict visibility/pickability, never supply life or HP. Missing/stale/foreign owner or dead life excludes the candidate.
- Optional visual admission should reuse ActorView.MobileTargetCycleMeshPoints and the existing TryPickAll31Monster rule. This is the existing clickable-source-mesh/label policy, not proof of physics/world-wall occlusion. It requires a distinct Godot validation boundary; no new visual result is currently claimed.
- Selection retires only local automatic click-attack and NPC-approach intent. It does not stop an accepted server path, cancel damage, discard pending All31 receipts, or issue movement/attack. Existing 1 dispatch and Escape cancellation remain final authority boundaries.
- Current map/life/owner retirement must clear selection and held-key state; old replies cannot restore the new choice. All31 receipts continue their existing state reconciliation independently.

## Proposed verification, not yet run

A small source-linked selection target can use the actual NewConfiguredBasicAttackSelection and existing cycle helper with actual wire DTOs, checking scope/life mismatch, new generation, death, empty/one/many candidates, deterministic ordering/wrap, owner replacement and no fabricated attack capture. A separate actual-partial route fixture can check Tab/UI focus/modifier/Echo/latch handling with explicit Godot and UI adapters. Those do not prove OS key dispatch, viewport visibility, real Main scene or server settlement.

Production integration would touch BasicAttackSelection, a new Configured target-cycle partial, actual input dispatch and a presentation visibility adapter. The already verified focus-retirement SourceMotion partial must not be silently changed under its previous32-check source pin. Coordinate a distinct candidate and preserve the old evidence before wiring another handler. No test window or implementation approval is inferred from this plan alone.


## First independent visibility evidence

ConfiguredTargetCycleVisibility first run passed14 checks in actual Godot4.6.3. It compiled the isolated candidate plus four whole existing partials, exercised real Camera3D/frustum/projection, source MeshPoints and the current TryPickAll31Monster. It tested visible/hidden/dead view, supplied-life mismatch, missing candidate, retired fixture context, behind-camera/outside-frustum, readonly target exclusion and readonly source-mesh blocking, restoration after moving the blocker, singular transform, hidden presentation and queued deletion. The actual engine exited0 and printed PASS; --quit-after was not accepted as success alone.

The registry/row/owner-current facts were explicit fixture context. Admission and health-mutator methods outside the tested geometry path throw. This does not validate authenticated ownership, actual HP publication, real Main, keyboard dispatch or a delivered target-cycle feature. All10 pinned source/scene inputs remained unchanged. Actual4.01s, group333944KiB/process181296KiB,7,614,464B under32MiB. The lock was released and independently reacquired/released. Evidence is retained in tests/ConfiguredTargetCycleVisibility, including engine-first.log.txt and first.log.txt.


## First read-only selection evidence

ConfiguredReadOnlyTargetSelection first run passed41 component checks. The isolated candidate adds only TryCaptureSelection; preparation verified the rest of the full selection source unchanged against current production. Actual shared combat/feedback DTOs and the existing NEW cycle helper were compiled; the exact production Scope record declaration was extracted, not the complete All31 owner. The method never manufactures an attack request. The compatibility case explicitly exercises the old CaptureIssued API separately.

Malformed scope/instance/life/HP/row identity was rejected; valid selections resolved; failed capture did not invent a replacement; owner/map/runtime/epoch, disconnect, death and respawn changes retired selection; existing cycle order/wrap/empty behavior and old capture remained intact. This does not prove source registry membership/authenticated owner admission, keyboard dispatch or server behavior. All8 input hashes remained unchanged. Actual3.26s, group302436KiB/process158244KiB,450560B under2MiB, exit0/no bounded failure. No default input or production selection change has yet been enabled.


## First real-engine candidate key evidence

ConfiguredTargetCycleKeyDispatch first run passed15 actual Godot event-dispatch checks. Events entered through Viewport.PushInput and the complete unchanged production SourceMotion _Input. The fixture's real _UnhandledInput callback invoked the candidate T matcher. Initial no-GUI-focus was observed without a forced focus release. Button focus retained its input; Tab moved normal GUI focus to LineEdit; T edited its text rather than selecting. Modal/unready fixture gates, modifiers and Echo rejected selection. A new non-Echo press is a new explicit request; release does not request selection. No held-key queue is proposed now, avoiding new pre-GUI release hooks.

This establishes engine dispatch through the tested partial/GUI, not the complete production _UnhandledInput or authenticated selection owner. All7 input pins remained unchanged. Actual4.01s, group317584KiB/process165480KiB,7,614,464B under32MiB, exit0/no bounded failure, explicit engine PASS. The lock was released and independently reacquired/released. Default keys and production selection remain unchanged.

## Integration issue identified before enabling

Existing _Input cancels clickAttack before T reaches Unhandled. During approach before the first issued attack, the existing basic selection has not captured that clicked life. Therefore a handler cannot read clickAttack afterward and claim it retained the current visible target. A proposed companion integration is to use the new read-only capture after RequestClickAttack's existing owner/source/life admission and before Begin. This records the already selected life without issuing a separate request, and allows it to remain selected after local approach cancellation. It must be explicitly tested and documented rather than silently changing cycle starting-point behavior.


## Combined integration candidate, 2026-11-10

`tests/ConfiguredTargetCycleIntegration` compiled30 actual production sources plus6 complete candidates and2 explicit fixtures, without historical Client/Host DLLs. It uses real map93 source registry, actual ordered/hashed health publication, real Godot input/camera/picker, full existing click and basic-attack partials around the new read-only capture and T handler. Fixed01 passed40 assertions; this is separate from A41, geometry14 and key-dispatch15, not a summed full-client result.

The first attempt compiled but the fixture scene Node/native Node3D mismatch prevented script instantiation; exact scene, Probe, PE/PDB and53pins are retained. Fixed01 changed only scene native type and per-attempt output log path. Engine/guard exit0,4.27s, group391188KiB/process245684KiB, cumulative9,732,096B/32MiB. Both attempts remain. Post-run53pins matched, runtime lock was independently reacquired/released. Cleanup leak messages remain in the engine log; an unattached fixture status Label is a suspected cause, not verified as the only cause. This is not clean-engine/fullMain acceptance.

NEW semantics: T retires only its existing local click-attack/attack-approach intent. It does not cancel unrelated NPC/task navigation or retract accepted moves. Clicking an admitted life now captures selection before first approach/attack; subsequent local intent cancellation may retain that selection. Old pending attack receives normal real ClientState result/full-health reconciliation without restoring the previous selected target. No attack DTO is manufactured merely to select. Existing1/Escape APIs and gates remain.

Production is NOT changed/enabled. Full Main insertion is only a pinned isolated patch and static narrow-diff verification; actual outer transport/authenticated readiness/render actor registration are fixtures. Final integration/publication must respect the separately blocked Focus32 dependency; this work does not publish or bypass it.

### Same-target cleanup follow-up

Fixed02 preserved40 identical assertions and all candidate/production source bytes. Only fixture Main acquired its existing status Label as a child. After coordinator authorization, one original-budget rerun passed40 with engine/guard exit0 and no warning/error/leak output. This supports the unowned fixture Label explanation; first and fixed01 raw logs and exact PE/PDB/source snapshots remain. Fixed02:4.26s, group389928KiB/process245200KiB, cumulative10,432,512B/32MiB;53pins verified before/after, lock independently reacquired/released. No production/default-key application or fullMain/OS/network-owner validation is implied.

The user subsequently approved the separately blocked Focus32 publication; its actual publication status belongs to the coordinator. This does not authorize this worker to publish or combine the target-cycle candidate into that retry.
