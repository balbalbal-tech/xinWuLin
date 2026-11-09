# Finite reached HP bucket writer

This implements an actual held HP attribute write for a bounded closed branch of60abe0. It is reached from the HP bucket of5c5d52, not directly from a Lua factor or modified record+44. Missing steps between those values and the final positive accumulated bucket are NOT invented or bypassed.

The explicit observation includes HP slot2, A8 (byte offset2A0),188/189 (620/624),117/118 (46C/470), and root1104. These are caller-supplied isolated observations; tests are synthetic, not live NPC state. Positive bucket amount is negated and added in source mode1. Negative+negative overflow saturates at int.MinValue. Zero and negative resulting HP remain as written: there is no fabricated clamp0 or death notification. Nonpositive bucket amounts are skipped, as the caller does, before any writer prerequisites are examined.

## Supported complete writer branch

NEW preflight requires (A8>>6)!=3,188=189=0,117<=0,118<=0,root1104=0, and resulting HP<=0. This bypasses no unknown effects by assuming defaults: every observation must be explicitly supplied. Any failing gate rejects BEFORE mutation, unlike the original writer's first-store-then-callback behavior. Thus unsupported means unimplemented, not native rejection. Surviving-hit b17e64, protection consumption60e794, state609b7e and root1104 routes are deliberately unsupported. No whole-NPC construction or identity/lifetime admission is provided.

Under that domain, the original follows the initial store, skips the state/protection branches, skips the surviving-hit callback because HP<=0, reads root1104=0 and returns. The complete1649byte60abe0 FDE has been freshly matched against the provenance-pinned derived ELF; original disassembly is docs/reverse/gs-ai/phase2/payload/evidence/60abe0.asm. The original GS executable is never run.

Tests check subtraction against a separate signed64 saturation oracle, underflow extremes, exact zero, negative HP retention, repeated writes, every unsupported gate without mutation and nonpositive caller skips. Original120s/1024MiB total/768MiB per-process guard retained. This is not an end-to-end damage, death, drop, network or Host result. Frozen construction/registration files remain untouched. The prior Lua5.4 compatibility and synthetic modifier-observation limits are unchanged.
