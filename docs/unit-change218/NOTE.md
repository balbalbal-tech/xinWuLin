# Bounded Unit218 receiver

Fixed jian2Code GameSessionHandler1483–1492 and registration4528:218 reads GUID, resolves Unit, reads signedI32 MoveChangeType, then PathMoveComponent540–552 reads F32 keep distance for0 or Vec3 face position for1. No count. Kind0 body16B; kind1 body24B. It changes only that field: no path restart, cursor reset, position snap, turning reset or Smooth reset. Unknown Unit returns after GUID; original unknown kind does nothing.

This adds the existing NPC-walk and remote-Player receiver only. Hero remains outside this finite ordinary path. The whole packet is decoded before mutation; unknown ordinary GUID is then a noop, never a new controller. Idle entries have an empty path-state object on first218, representing the source's always-present PathMove component without starting motion. Current scope and complete GUID are required. Same-GUID late messages have no wire creation epoch and still depend on server FIFO/recipient retirement. Leaving follows existing bounded old-message discard policy;43 preserves old scope and44 retires it.

NEW safety/support limits match existing215 path admission: keep distance finite and0..100000; face X/Z finite within±100000; faceY finite and either0 or>=2147483648f. The original movement branch tests faceY<2147483648f, so the finite high-Y sentinel (including float.MaxValue) is retained. Nonzero horizontal-plane violations, unknown kinds, and trailing bytes reject the full packet. These are not claims that the original reader rejected them. Original face positions outside this finite horizontal world remain unsupported.

No server218 producer, new timer, or gameplay trigger is introduced. No animation or Godot adapter changes. The separate discovered Run clip-rate difference remains outside this batch.

Validation: driver88273 naturally exited0, 2026-10-15T16:59:42Z. Debug0 warnings/errors and12 targeted checks passed: both layouts/sentinel, keep+face without restart, malformed atomic rejection, unknown kind/nonfinite limits, Hero rejection,83/recreation and retirement. No server or rendered visual test is claimed.
