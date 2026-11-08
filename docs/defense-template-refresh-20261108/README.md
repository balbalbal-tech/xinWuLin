# Defense template lookup and reached non-player refresh

## Template lookup evidence

4d48ce returns NPC+1380, not the NPC kind or instance ID. ChangeDefendSeries passes this key to5f816a on the global template manager. That function compares its search iterator with end using the explicit pointer-not-equal helper5d7e7c. Found returns the dereferenced pair+4; missing returns manager+60. Thus a missing template is not a null/default-zero shortcut: the manager's real fallback record still supplies signed byte4C. Tree ownership, the fallback record producer and real manager population are not implemented here.

## Actual refresh branch implemented

609b7e first calls5ffb94 through attributes+A90, before inspecting owner kind15C. This component starts only after that call, at the reached kind branch. It accepts explicit NPC observation plus a copied complete relevant attribute range. For kind!=5 it performs all four original derived-field writes and returns at the early epilogue:

- offset6C uses signed NPC word1820 + attribute74, multiplied by wrapped(100+1EC), low32 product divided toward zero by100, then max0.
- offset68 similarly uses NPC int181C + attribute70 and percent1E8, then max0.
- offset278 uses the signed HIGH byte of NPC packed word1822 + attribute1DC, subtracting attribute2C0 only when signed(attribute2A0>>6)==3, then percent1E4.
- offset274 uses the UNSIGNED LOW byte of the same word + attribute1D8, the same gated subtraction, then percent1E0.

The last two results are NOT clamped nonnegative. Every int32 add/multiply preserves wrapping semantics. The same held array is mutated and other fields, including9B, remain unchanged. Kind5 is rejected before mutation because its equipment branch is not recovered. This rejection is NEW safety, not original behavior.

## Why a generic no-op refresh is wrong

Kind!=5 exits at609e39 and leaves the previously written9B intact. Kind5 instead queries equipment dependencies76997c/4f3e80/4f261e and follows additional calculations. Its normal tail60a6c7 writes attribute26C (9B) from local4C, initialized0. These branches cannot be merged. The full refresh source is included for inspection; the kind5 branch is not claimed implemented.

The finite test feeds preserved9B into the existing absorption component. This demonstrates real component composition, not live NPC/Host integration or a complete ChangeDefendSeries call. The earlier5ffb94 call, actual template/fallback ownership and kind5 behavior remain explicit blockers; no empty callback or fabricated template6 is supplied. Original GS was not executed, frozen registration was not edited, and synthetic NPC/attribute inputs are clearly marked.

## Validation

Four complete FDEs totaling3077 bytes were extracted from the hash-verified original ELF. Tests exhaust all65536 packed-word values, signed high-byte versus unsigned low-byte behavior, overflow/percent edges, exact state3 gate, preservation of all unrelated fields and kind5 preflight rejection. The divide oracle uses the original multiply-high/shift sequence separately from the implementation division.

Result: 223160 checks passed; original120s/1024MiB/768MiB guard unchanged, 3.26s, no guard trigger. No full Host/Client build.
