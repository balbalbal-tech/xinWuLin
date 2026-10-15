# Unit heading writeback and frame order

This batch fixes two presentation-direction writeback gates in the existing ordinary registry. No codec, producer, path speed, position integration, filtering, camera or process priority is changed.

## Confirmed original call chains

Fixed jian2Code source cache `mobile82-flags-full-search/cache`:

- `AppGame.cs:440–452`: Update invokes MainThreadTaskInbox.Update, then GameSession.Update, then Hero.Update and the remaining settings/event/input work. `Session.cs:32–75` drains queued packets synchronously and calls HandlePacket in dequeue order. `Hero.cs:208–214` does not directly call its controller's path update.
- `ObjectBehaviour.cs:88–93` invokes the attached controller Update delegate. `PlayerController.cs:1529–1541` calls base.Update first. `UnitController.cs:72–110` calls its own base, conditionally advances PathMove while moving OR turning and allowed/alive, then independently advances SmoothStop, updates animation state, and finally copies network position and direction to PositionReal/DirectionReal when moveDirty.
- `Unit.cs:830–849`: optional SmoothSync time adjustment, PathMove.UpdateTurn, then UpdateMove, then moveDirty=true. `Unit.cs:852–856`: SmoothStop update, then moveDirty=true, including its completion frame. `SmoothMoveComponent.cs:82–101` ends stop mode only after applying the target position.
- `GameSessionHandler.cs:3381–3394` (51) writes immediate controller rotation; `615–626` (63) writes FaceRealTransform. Neither overwrites the ordinary path's network direction. Therefore the next actual Unit movement/turn/Smooth update can overwrite that presentation direction. It must not be overwritten by an idle retained PathMove object.
- `RemotePlayerComponent.cs:150–290` has its own MonoBehaviour Update and explicit controller movement/ground/set-position/direction sequence. `CameraController.cs:526–612` has a separate Update containing camera-follow/shake/final-transform calls. Their ordering relative to AppGame/ObjectBehaviour is not established by these method bodies. No Unity cross-MonoBehaviour order, packet-visible frame guarantee, or camera LateUpdate is inferred.

## Current Godot order

The installed GodotSharp 4.6.3 API documentation for Node._Process and ProcessPriority specifies lower priorities first and tree preorder for ties. BusinessMain is the priority0 parent; it drains Pump, advances Hero path, reconciles packet-derived views and applies Hero motion. The attached OrdinaryObjectActorAdapter is priority0, advances registry paths/Smooth once and reconciles; its Actor children at priority0 then select/update animation. AdventureView explicitly uses priority100 and updates the camera from the same Actor position after ApplyMobileMotion. This source wiring gives no evidence of a stale-position camera bug. Reconcile itself does not advance movement, so the earlier packet-time reconciliation is not a second integration step.

## Fixes

1. AdvancePath now skips every idle path, rather than only idle remote-player paths. `OrdinaryPathState.Running` is exactly `Moving || turning`, matching the original activity gate. A final arrival or turn update still runs because the gate is tested before that update; the retained ended path remains available but no longer owns facing. This prevents63 being erased on the following idle NPC frame.
2. An actual SmoothStop update copies its unchanged network direction to the presentation heading, including the final correction frame. This matches moveDirty writeback after the independent stop update. Later51/63 remains visible after stop mode has ended. No correction delta, duration or captured speed changes.

The Godot queue/order policy remains explicit current-host behavior. These fixes establish what the next qualifying update writes; they do not claim Unity necessarily dispatched the packet before that callback in the same frame.

## Validation

One isolated Debug console builds the actual registry and receiver with the existing protocol project. Eleven focused checks cover the final NPC arrival heading, idle63 persistence, unchanged network direction/creation/cursor, pure turning tails and completion, remote51/63 during and after SmoothStop, and independent NPC SmoothStop. No Godot rendering, engine physics, Windows execution or visual acceptance is claimed.

Run from a repository checkout with `dotnet run --project tests/OrdinaryHeadingFrame/OrdinaryHeadingFrame.csproj`. SourceRoot defaults to the repository root relative to that project.
