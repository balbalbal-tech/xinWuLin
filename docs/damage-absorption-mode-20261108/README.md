# Actual in-receiver producer of absorption byte1250

1250 is not necessarily a fixed NPC type or a value freshly cleared each hit. Two reached paths in5c5d52 write the target's actual byte before the already recovered absorption consumer.

- At5c93c5 the producer subtracts local244 from local24C and local240 from local248, each with int32 wrap, compares the resulting signed32 values, and stores1 only when the first is strictly smaller. Equality stores0. These are intermediate locals, not assumed raw attributes.
- At5c9c09 local314 exactly0 writes0; exactly1 writes1. Other values call4d4a00 with argument50, then only a nonzero return writes1. A zero return PRESERVES the old byte, including previously observed values2..255. There is no automatic clear. The original local314 is produced earlier at5c5f20 by skill virtual slot10, selector8; no implementation/default for that virtual call is invented here.

The existing finite DamageAbsorption owner now has a mutable held Target1250 field. The two reached producer methods update that exact field consumed by ApplyReachedPostScale; constructor observations are no longer the only way to select its reserve. Tests execute producers followed by actual reserve172/173 depletion on the same owner, including a failed draw preserving the previously selected reserve across calls.

The probability adapter receives50 only on the original other-value branch. It is not System.Random, and test returns are synthetic. No draw is fabricated for0/1. The two source paths are alternatives reached under still-unrecovered earlier gates, not a sequence to execute unconditionally per hit. The API does not assert those gates or bridge all intervening arithmetic to absorption. Snapshot observations remain synchronous; real NPC lifecycle/Host integration is absent.

175 original bytes, including local314 producer, independently matched the SHA256-pinned derived ELF. Original GS was not executed. Attribute9B/94 and reserve172/173 upstream effect/attribute production remain unproven; name-table indices alone must not be equated to attribute array indices. No frozen runtime files were edited.

Validation: 1309 new checks and 31438 existing absorption/composition checks passed. Original120s/1024MiB/768MiB guard unchanged, 3.01s each, no guard trigger.
