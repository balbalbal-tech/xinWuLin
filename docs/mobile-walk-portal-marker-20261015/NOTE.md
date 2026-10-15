# NEW source-name walk-portal text marker

The existing StaticTransferLayer renders a plain text label for the explicit crossmap profile only. It consumes the paired shared MobileWalkPortal.ForMap descriptor, so source names and coordinates are not duplicated in client code.283/1165 uses original sobjRemark “泉州-泉州府西”;234/1117 uses “泉州府西-泉州”. The added instruction “走近此处传送” describes the paired NEW walk-radius rule. These are not recovered world FX, NPC entities, original minimap labels or Script16 execution.

Only currently loaded geometry with its full facade/connection/scope/Hero/instance/view binding can mount the layer. Matching binding returns without rebuilding per frame.43 retains the old visible map/label;44 or local retirement clears the old layer and creates a new one only after the new geometry is ready. DropHeld now clears static labels in both mobile and legacy views. Old profiles do not receive the new marker and retain their prior unavailable text. No click/menu action, packet or camera behavior is added.

Original template modelId0/modelSfx null gives no verified world effect resource. MapTeleportPoint exists as an original map-UI prefab name, but its asset is not in the checked local closure. The existing NEW label renderer and existing font are deliberately reused instead of inventing a prefab.

Dependencies: the published crossmap descriptor containing MobileWalkPortal. Following the user's explicit resume request, the original four source deltas were rebased onto official main a3b1a4f9. BusinessMain's current walk-demo CLI additions are retained; three other preimages are unchanged. The writer independently read back all four official preimages. The canceled earlier package remains historical and was not silently republished. No server/shared file is copied by this increment.

Validation: the original package had one successful Godot Debug build. A new combination build with the independent two-NPC increment is recorded below; this marker payload contains only the original four marker deltas and this note. No engine/visual/click test is claimed.

Rebased validation completed: normal Godot Debug combination build succeeded with zero warnings/errors. Driver2018 natural exit0 at2026-10-15T09:35:36Z; logs are two-npc-client-next/logs/godot-build.log and stage/driver markers. COMBINATION_INPUTS.json identifies all8 source inputs, with the two payloads separated.
