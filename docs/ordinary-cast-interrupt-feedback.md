# Ordinary cast interruption feedback

An accepted ordinary-skill `Interrupted` event already carries a validated host `TerminalReason`. The HUD now translates the known reasons (movement, target change or departure, owner/map changes, explicit cancellation, and related terminal cases) into a short player-facing notice. Unknown text keeps a generic fallback. The client changes no interruption condition and does not infer a reason from local state.

The original client source has a foreground cast state and checks `SpellPrototype.siInfo.spellFlags.isCastMovable` in `HeroController.IsCanCastingMove()`. That confirms the original distinguishes movement during casting by skill data; it does not prove the reconstructed host reasons or these Chinese notice strings match the original. This change is presentation over the current host receipt contract.

`tests/OrdinaryCastInterruptNotice` covers every recognized terminal label and the unknown-reason fallback. It does not exercise the live Godot HUD or host interruption behavior.
