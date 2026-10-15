# Remote52/53 payloads, inactive precursor

Fixed jian2Code GameSessionHandler3396–3424 and registration4415–4416 route52/53 to PlayerController.RemotePlayer, not the Hero MoveProver or47 PathMove. Both read and discard the U32 following fullGUID; this codec preserves it as IgnoredU32 without inventing epoch semantics.

52 is GUID8,U32, NetworkTransform(positionSource Vec3,position Vec3,rotation Vec3,speed F32,speedY F32,state I32,subState I32,inner enterState bool,swimming bool,N I32,Vec3[N]), then a separate outer enterState bool. Body71+12N. NetworkTransform.cs FromNetPacket reads every field; emptyN is valid.53 is GUID8,U32,NetworkPosition(positionSource Vec3,position Vec3,angleY F32),outer enterState bool:41B. The handler passes position/angleY to NetEndMove, but sourceposition remains part of the wire.

NEW strict codec policy: exact opcode and full tail; all vector/scalar floats finite; signedN0..4096 checked before allocation plus existing protocol byte/element budgets. Original negativeN skips the loop; this codec rejects it. Unknown state/substate signed values and negative finite speed/speedY/angles remain raw; no invented enums or angle normalization. No horizontal-only restriction is imposed on this3D payload. Existing boolean validation is reused.

No facade admission, sender or prediction behavior is enabled. RemotePlayerComponent52 uses adaptive local prediction timing, CharacterController.Move, ground raycast and spell/flying state;53 SetPosition(true) also performs ground/water logic (PlayerController2625–2669). Neither handler explicitly clears47 PathMove. Safe coexistence/update ordering and physical adaptation remain unimplemented; substituting plain XZ movement or clearing active paths would not be the original behavior. Existing SnapshotMotion/Hero prediction is not this component.

The preceding transport review reused mobile-transport-framing-readonly-study: currentFrameCodec c2459a82 andGameConnection37d287d3 are byte-identical to its reviewed inputs. Existing512-frame cap and tests remain unchanged; no repeated pressure suite or arbitrary capacity increase was warranted.

Validation: isolated shared-protocol Debug0 warnings/errors and12 parsing checks passed;98691 naturally exited0 at2026-10-15T17:21:38Z. Exact offsets/lengths, independent flags, negative raw scalars, empty path, malformed counts/tails and nonfinite rejection covered. No network sender/receiver activation, physics or Windows/visual run claimed.
