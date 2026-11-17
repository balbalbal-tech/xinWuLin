# Combat target life generation

The reconstructed `CastRequest` already carries `TargetGeneration`, and the source-derived 11017 path requires it. The ordinary reconstructed cast path now sends the visible monster generation and rejects a nonzero generation that no longer matches the live monster. Demo monster generations begin at 1 and advance when the same spawn respawns.

This is a stale-target safety fence for the current protocol and client. It is not evidence that the original game server used this field or had identical respawn semantics. A zero generation remains accepted on the ordinary path for older callers; the current client sends the snapshot generation, while the native 11017 path continues to require an exact generation match.

`tests/CastTargetGeneration` exercises the ordinary path over loopback TCP: initial hit, respawn, stale-life rejection without damage, and a hit against the current life. It does not validate Godot presentation or in-game play.
