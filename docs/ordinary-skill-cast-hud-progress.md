# Active skill cast progress in the HUD

The ordinary skill bar now displays a live cast countdown and progress mask for the skill whose server state contains a pending cast. It derives the skill identity from that cast's accepted `Cast` event and the interval from `ServerTimeMs` to `PendingImpactAtMs`. When the local estimate reaches the impact time, the HUD holds at “等待命中” until the server clears the pending cast; the client never reports a hit or changes combat state.

The client source has an explicit foreground casting state: `SpellCasting.SyncFgSpellCasting` records the spell instance, prototype, level and stage, while `IsFgSpellCasting` reports whether a cast is active. This supports showing cast state as a player-facing concept. It does not prove that the reconstructed skill's duration or this exact progress display matches the original. The countdown interpolation and progress mask are a NEW presentation rule, based on the existing server-owned cast timestamps.

`tests/SkillCastHudProgress` checks timestamp projection, the skill identity, fractional progress, the wait-for-server-resolution state and fail-closed handling of missing or invalid cast evidence. It does not test Godot rendering or claim in-game acceptance.
