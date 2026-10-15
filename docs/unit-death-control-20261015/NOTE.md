# 171 control stop and 83 lifecycle

Fixed jian2Code commit 28a9d045635b830e32b03ef55364de13c1c4f6d8:
- GameSessionHandler 971–975: 83 reads full GUID and calls DeleteGameObject. AppGame 905–950 removes typed/global indexes, queues REMOVE_OBJECT, clears chosen effects, unloads bundles and destroys controller. LocatableController 273–283 removes overhead icon and stops coroutines. PlayerController 1455 onward processes remove/dead events for selected-target cleanup.
- 43 (582–592) clears Hero movement/buffs and leaves world; 44 (595–611) runs scene reset including DeleteAllGameObject even for the same instance. Neither proves a mandatory server 43→44 sequence.
- 171 (1090–1116) changes dead state and calls PathMove.StopMove4Control. PathMoveComponent 333–343 clears moving and turning only when moving; pure turning remains. 172 (1163–1179) clears dead and revives without recreating the object or restarting a route.

Existing managed 83 already removes registry/key entries, marks old creation dead, cancels pending asset loads on reconciliation and removes rendered actor children. Async publication/finally checks entry identity, creation and current pending identity. Repeated 82 before removal refreshes in place; 82 after83 creates a fresh identity. Current ordinary adapter has no gameplay target-selection cache to clear. No new83 source change or repeated test matrix was necessary. Same-GUID delayed wire packets still have no creation identifier.

One actual interaction defect was found: 171 only set deadOverlay, so a subsequent172 resumed an old moving path. This increment applies the original conditional control stop at the171 effect boundary. It preserves path cursor/storage and Smooth correction, clears moving+turning only for an active moving path, and preserves a pure turn. Initial dead82 and HP0 do not invoke this event. Source movement-finished callbacks and Unity effects are not implemented here. Current life packet facade is limited to admitted canonical Creatures; remote Player life routing is not expanded.

Dependency: remote82-turn batch after219 (official main1e23a400530c0d148ca4349bb99bf21dfa8a4e0a). One registry source plus targeted console checks; no new server producer, combat or UI.

Validation: single Debug build, zero warnings/errors; 13 targeted checks passed. Recovery session58649 naturally exited0 with build/test/driver exit markers at2026-10-15T10:49:53Z. Earlier36166 handle disappeared with incomplete build log; it is retained and is not counted as a pass. No Godot/visual rerun.
