# Original absorption reserve production and removal on the held target

Recovered729644 PhysicalDamageAbsorb and7296fc MagicDamageAbsorb now update the SAME target attributes172/173 used by the existing reached absorption consumer. They accept positive values only. Mode0 adds through60abe0; every nonzero mode subtracts through60abe0, re-reads the attribute and assigns0 only when negative. The addition path has no handler-level negative clamp. The underlying writer's same-sign overflow saturation precedes that removal clamp.

The finite chain adds physical and magic reserves, absorbs actual processed-amount observations, removes an effect after some reserve was consumed, and continues subsequent hits with the changed state. Removing an effect is not restoration of an old snapshot or subtraction from the original granted amount outside current state. Separate reserves do not overwrite each other.

The complete target-range/attribute-ID preflight is NEW safety. Original handlers do not protect a nullNPC; this component requires an existing held owner. Original source pins are shared with the evidence lane's absorption producer audit; original60abe0 is already pinned in damage-absorption-20261108. Exact two handler bodies are pinned locally. No executable GS was run.

Effect activation values, initial NPC attributes and processed damage observations remain synthetic in the regression. This connects real recovered producer/consumer/removal semantics in one finite owner, not current Host effects, real template instance registration or complete695 damage. Frozen NPC registration and runtime entry files are unchanged.

Validation:1897 checks passed in3.26 seconds under unchanged120s/1024MiB/768MiB guard. The independent wide-integer saturation oracle includes both signs, modes, value<=0 and signed extrema. Exact handler FDE ends verified by original unwind records. Evidence producer commit:96e22d758db51cdcb1dab603929b6fe73e3a6b68.
