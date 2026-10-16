# Explicit mobile NPC selection (NEW Godot adapter)

Enable the existing default-off `--mobile-npc-dialogue-v1` equipment-crossmap profile (Windows launcher client key `MobileNpcDialogue`). The host separately needs its bounded NPC dialogue test profile. Left-press and release on the rendered Li Fengshou (full GUID 24860/type 10) requests mobile 241 through the existing facade. It does not create a menu UI or wire option 240 to a new UI. Request success/rejection is logged. Server range/state checks remain authoritative; approach/stop yourself using the existing movement controls.

## Source and deliberately limited adaptation

Mobile source is `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`. `PlayerController.MouseClick` (2088 onwards) casts a camera ray, identifies the controller on the collider, then routes CreatureLayer through an approach action or OnClick (2180 onwards). `CreatureController.OnClickFunction` (239 onwards) delegates interactive NPCs to `NpcMainWindow.RunFunc`; that window sends 241 with the actual creature GUID, then builds choices from the RPC/menu cache. Existing `SourceClickGesture` supplies release-click/16-screen-pixel drag suppression. Source file blob pins accompany the delivery.

This adapter selects visible registered source-mesh local AABBs with each mesh's current world transform. These are bounds, not precise triangles, current skinned surface silhouettes, original Unity colliders or enlarged screen rectangles. Rings/labels are excluded. Closest currently rendered ordinary actors and remote players participate. The own hero is excluded as in the source ray mask. On release, a physics-frame query also rejects any existing solid scene body before the hit. The current map has navigation collision only; full source wall collision has not been restored. This is limited rendered-object selection, not a claim of complete source wall occlusion or original automatic approach.

## Ownership and input safety

The flag is false by default. A press only consumes ground input when the nearest selected current actor is 24860. Empty ground keeps its original immediate movement request. Both endpoints reject GUI overlap; GUI-consumed release also cancels intent. Dragging, releasing on another actor, Escape, leaving, reconnect, scope retirement or same-GUID controller recreation cannot dispatch the old selection. Press/release/physics dispatch all compare the owner, scope, controller reference and CreationIdentity. The facade remains sole owner of request sequence/fence and no RPC is sent without an explicit selected-object click.

## Focused verification

Use the existing Godot 4.6.3 .NET project: temporarily copy `tests/MobileNpcPicking/MobileNpcPickingCheck.cs` and `.tscn` into the client project root, build Debug, and launch the scene with `--headless --fixed-fps 60 --scene res://MobileNpcPickingCheck.tscn`. Require `MOBILE_NPC_PICKING_PASS checks=23` and exit 0. The fixture waits for scene initialization and a completed physics tick before assertions. It loads synthetic meshes/solid bodies only, no map, original resource import or Lua. Tests cover transformed/planar mesh bounds, missing/hidden/decoration bounds, drag/release/cancel/GUI, current/recreated/retired scope identity, default-off nonconsumption and actual physics obstruction. This is not visual or full input-to-Host end-to-end QA; the existing facade TCP/RPC suite covers its downstream sender/receiver independently. Remove the two temporary files after the focused check.

Validated with Godot 4.6.3 .NET Debug: 0 warnings / 0 errors; headless exit 0 with 23 checks. The fixture-only orphan-node warning was resolved with explicit `Free()` of the unparented default-off test node; the final run has no ObjectDB warning.
