# Confirmed Fuhu chant after a lethal receive batch

The mobile facade may consume actual195, positive176 and171 before the next Godot presentation pass. Canonical target projection already owns death at that point. The Fuhu visual previously rejected `target.Dead` even for its already-confirmed195, suppressing the caster's original action and its paired impact audio.

The actual AdventureView receipt consumer now uses a narrow confirmed-chant entry. It requires the current ordinary scope and exact creation, caster identity, Fuhu11046, matching receipt sequence/visual scope, and nonzero cast serial/instance. Existing connection/view checks and monotonic receipt consumption remain in AdventureView. The existing visual fence, duplicate-event set, caster-death gate, original avatar/123-track owner lease and target lifetime cancellation remain active. The general unconfirmed dead-target path still rejects. HP,171, corpseHP1, damage timing, target selection eligibility and reconstruction are unchanged; death is never delayed to make an animation visible.

## Source boundary

At jian2Code commit `28a9d045635b830e32b03ef55364de13c1c4f6d8`, GameSessionHandler.HandleSpellSyncCast forwards the original cast stage; SpellExhibitionMgr.PlayAnim resolves `mCasterGuid` and calls its animation component without a target-life gate. HealthComponent.Die separately enters Dead. OnNetDamage owns hit audio/effects/text; it does not establish an unconditional humanoid hurt-animation transition. This repair does not add one or overwrite a corpse's death clip.

Sources: [cast195 handler](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSessionHandler.cs#L3884-L3903), [caster animation owner](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/SpellExhibitionMgr.cs#L260-L309), [independent death](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/HealthComponent.cs#L219-L231).

The preserved GS command8 death path writes corpseHP1 at5B85C8 and notifies at5AFB01. The fixed unpacked ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`; those call sites were re-read statically. The GS executable was not run. Existing NEW finite Fuhu timing, model loader, and full-key animation endpoint remain unchanged. Original Sprite19-null hit particles remain unresolved; no substitute effect is added.

## Focused check

`tests/MobileFuhuLethalBatch` is an explicitly synthetic, resource-free ordered receipt/death batch. It uses the real82/83 codec and current-creation registry plus the production confirmed-cast admission helper. It verifies that a later canonical death does not reject the retained cast, leaves corpseHP1/death unchanged, and rejects missing proof, wrong scope/epoch/current sequence, old creation and dead caster. Existing AdventureView monotonic consumption and Fuhu visual duplicate/fence/lease guards are retained, not replaced by this helper.

Validation: resource-free fixture **19 checks**, natural exit0; its production client build and full Godot production build both completed with **0 warnings,0 errors** and natural exit0. Actual model loading,123-track playback and graphical behavior were **not run in this check** and remain a local visual acceptance item. No synthetic model stands in for original art.
