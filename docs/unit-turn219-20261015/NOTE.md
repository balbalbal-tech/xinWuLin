# Unit 219/220/221 finite consumers

Fixed jian2Code GameSessionHandler.cs1495–1538,4529–4531 routes all three to GetLocatable<Unit>. Original routing includes Player, Creature and Hero. Payload219 is GUID+position Vec3+direction Vec3+target direction Vec3 (44 bytes);220/221 omit target (32 bytes). PathMoveComponent.cs517–537 sets turning for219, preserves it for220, clears it for221, and preserves moving/path/cursor in every case. Each replaces SmoothMove mode with StopMove correction; source SmoothMoveComponent.cs56–79 captures max(current slot9,distance/.3). UnitController.cs78–104 advances path only when alive, but smooth correction also while dead. PathMove.cs429–470 reads current slot10 degrees/second; Unit.cs744 onward treats moving or turning as Run.

This addition admits those packets only in the existing explicit NPC-walk and two-player scopes. Hero exclusion is a NEW support boundary, not original routing. Full decode and finite horizontal ±100000 validation precede effects; unknown valid GUID is a noop. No GS producer or gradual-turn event mapping is added.

Creature1116 retains proven isFastTurn=false and current slot10 interpolation. Remote Player retains the previously approved NEW instant-turn policy; its original CharPrototype/isFastTurn binding remains unknown. The remote initial82 finite domain still excludes Unit moving/turning and restores only PlayerTail navigation. This addition does not claim full Player82 turn restoration.

219/220/221 preserve active path and cursor while replacing smooth-sync correction. A following216/48 replaces smooth-stop with path correction.219/221 affect turning independently. Existing creation identity,83/44/EOF retirement and loader ownership remain unchanged. Existing NEW82/64 replacement behavior remains: refreshed82 supersedes transient movement/attribute/correction overlays. Original repeated82 rewrites all raw property slots in the same non-Hero object (AppGame975–992,ObjectProperty155–166); clearing outstanding smooth correction is a managed policy, not a newly claimed original side effect.

The original Smooth component also preserves its stop-animation hint; this finite renderer retains its existing path-based animation policy and does not add that Unity animation side effect.

Executed: driver84650 exited naturally0 at2026-10-15T10:38:20Z; Debug compilation0warnings/0errors and18field/state console checks passed. No live Host producer, window input, rendered engine, combat, or complete Unity side-effect claim.
