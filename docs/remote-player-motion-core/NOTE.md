# Recovered optional RemotePlayer motion core

This batch adds a standalone state core for the original 52/53 RemotePlayer path. It does not install it in the current facade/Actor, replace 47/48/49, create a sender, or assert that Godot collision/ground/water behavior is available.

## Fixed source and order

`jian2Code` recovered `RemotePlayerComponent.cs` SHA256 `1d14cc0119f0ddf60f7c4125033166d7af3e4b132f68bfbd7ccec2ae9d8e94b9`:
- 40–46 Awake changes constructor prediction3 to8 and captures realtime seconds; 75–92 StopMove/GetYSpeed.
- 108–133 NetEndMove stops remote smoothing, preserves combo/mount animation conditions, calls checked SetPosition then immediate yaw. It does not clear PathMove.
- 198–226 Update captures old position; out-of-move stops with the original AutoPlayer stall/meditation exception; immovable/unknown spell returns.
- 228–246 first smooth update computes distance/(0.1+prediction+RealDeltaTime); exact speed==10 changes duration to distance/5. No invented clamp.
- 248–290 decrements duration, normalizes target difference, forms speed*direction*delta plus flying Y speed*delta; grounded transform is raised0.1 BEFORE controller move; downward walkable ray length0.3; checked SetPosition; compares actual resulting squared distance; timeout only when animation-state changes allowed; horizontal immediate direction last.
- 293–317 prediction interval outside [.2,1] only updates lastPacket; inside adjusts ±.02 and clamps [.2,8.5], WITHOUT updating lastPacket.
- 320–387 PredictMove uses the old prediction to compute its target, then runs prediction adaptation. Correction >3 is direct transform assignment. Only outer handler enterState is used. Inner network path/state/substate/swimming are not applied here.
- The private UpdateFlying gravity function (94–106) has no call from Update; this port does not invent that call. Flying state/effect lifecycle is outside this core and supplied by the actual environment.

`GameSessionHandler.cs`3396–3424 routes52 to PredictMove and53 to NetEndMove. Shared original codecs/RemoteNetworkTransform are reused, without a second wire layout.

## Mandatory engine boundary

IRemotePlayerMotionEnvironment has no default implementation. Construction rejects null. It supplies actual controller transform, realtime seconds, AppGame.RealDeltaTime seconds, actual Player/spell/flight conditions, engine yaw-to-forward conversion, animation/direction sinks, collision and ground/water operations. Original AppGame.cs498–510 selects AppTime.deltaTime unless timer scaling is active, then Time.deltaTime; callers must preserve that source, not pass a fixed tick or milliseconds.

MovementComponent.cs275–300 temporarily enables CharacterController, moves, reads displacement, and restores its transform/disabled state. PlayerController.cs2625–2669 performs a separate ground ray from pos+2.5Y against Default|Refract, then water-height minus1.4 adjustment and actual position update. These are mandatory provider responsibilities, never approximated with a flat plane or a zero-height success. ForwardFromYaw delegates original Quaternion.AngleAxis behavior to the engine adapter. Vector magnitude/normalize uses scalar float arithmetic and Unity Vector3 normalization/equality thresholds; this does not claim cross-runtime bit-identical native Unity math.

The core is caller-serialized like the original component. Provider failures propagate with their original partial state, rather than being converted into successful movement. The input DTO should come from the bounded shared decoder; this is not a new authentication or identity layer.

## Verification scope

The console uses an explicitly scripted provider to check state arithmetic, time branches, correction, stop/casting gates and operation ordering. Its supplied collision/raycast positions deliberately differ to verify dataflow. These are test fixtures, not production physics providers or gameplay handlers. No Unity/Godot physical or visual run is claimed.

Validation: isolated .NET8 Debug completed with 0 warnings/errors; 20 console checks passed (driver89499). Production source is the same byte sequence compiled by that driver. Logs retained in the candidate's logs/build.log and logs/run.log; no new runtime profile is enabled.
