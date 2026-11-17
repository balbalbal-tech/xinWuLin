# Ordinary cast interruption feedback

An accepted ordinary-skill `Interrupted` event already carries a validated host `TerminalReason`. If the target moves outside the root stage's configured reach after cast acceptance but before the root hit, the host now reports `target_out_of_range`; the HUD explains that the target left skill range instead of saying the target changed. This renames the reason only: cast cancellation, damage, resource use, and timing are unchanged. Historical `target_changed` receipts remain accepted and retain their old notice.

The original client source has a foreground cast state and checks `SpellPrototype.siInfo.spellFlags.isCastMovable` in `HeroController.IsCanCastingMove()`. That confirms the original distinguishes movement during casting by skill data; it does not prove the reconstructed host reason or Chinese notice matches the original. This reason code names the current NEW host rule more accurately.

`tests/OrdinaryCastInterruptNotice` covers every recognized terminal label and the unknown-reason fallback. It exercises the pure notice mapping, not the live Godot HUD. Host tests separately cover cast scheduling and lifecycle validation.
