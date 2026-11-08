# Reached post-scale life absorption

This fills the contiguous interval5cb8f1..5cbaf5 between the existing terminal scale and life-bucket components, for reached effect10/11 only. It uses a finite held target observation, not a live Host NPC.

- Effect11 skips the target9B test entirely. Effect10 adds the source attribute94, signed32→signed64 with wrapping addition, only when target attribute9B equals6. There is NO new clamp after this addition, so the amount may become nonpositive.
- Only amount>1 enters absorption. Target byte1250 exactly0 selects attribute172; exactly1 selects173; other byte values skip both. Do not normalize this field as bool.
- Positive reserve<=amount-1 is set to zero using60abe0 mode0, then the saved reserve is subtracted from the signed64 amount. Otherwise the writer uses mode1 and delta1-low32(amount), then amount becomes1. Nonpositive reserve skips mutation. Equality belongs to the zero-assignment branch.

The held owner changes the selected reserve in place, so successive hits consume the same resource. The corresponding60abe0 paths were checked through the full function:172/173 do not match C1/C2,2,15F,2A,30,1D2,1D0, and therefore have no special post-store callbacks. The admitted positive reserve and bounded negative delta cannot overflow the additive path. This does not implement60abe0 for arbitrary attributes.

## Composition and boundaries

A test performs actual held terminal scaling120→120, adds the explicit source94 value10, consumes held reserve173=30, then stages remaining100 into the existing life bucket and calls its restricted HP writer, changing the held HP100→0. The processed120, source94, target9B/1250/reserves and HP are all synthetic observations. This is a working finite composition, NOT original695 factor-to-HP recovery. The original source/config/attribute producers are still being investigated separately. Lua5.4 limitations from the previous source test remain unchanged.

The bucket writer call still requires explicit arrival at its later writer boundary after intervening record-loop work; the component test cannot prove that earlier execution reached it. Actual NPC identity, current Host state, death/drop/action effects and frozen registrations remain untouched. Synchronous finite observations mean no concurrent change between the two original1250 reads is modeled. Invalid effect IDs are a NEW safety rejection, not an original generic function restriction.

## Verification

2165 original bytes (the516-byte caller interval plus complete1649-byte60abe0) freshly matched the hash-pinned ELF; original GS was not executed. Tests cover all branch domains, signed64 addition overflow, nonpositive amounts/reserves, exact1250 values, effect11 bypass, equality, successive depletion and finite composition. Full Host/Client builds are not claimed.

Validation: 31438 checks passed; original120s/1024MiB total/768MiB process guard, 3.26s, no guard trigger.
