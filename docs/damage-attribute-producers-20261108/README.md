# Actual producers of attributes94 and9B

The ELF's exported symbols identify71ee7c(size107) as KSpecialAttribute::AddDamageAgainstGhost(int,KNpc*,int), and71373c(size228) as ChangeDefendSeries. These names and complete byte ranges are retained with their original hash provenance. They are not inferred by equating effect-name table indices to attribute-array indices.

## Attribute94 producer, implemented

AddDamageAgainstGhost passes the incoming value to60abe0(NPC+1C0,94,value,1) for mode0. Any nonzero mode first negates the value with int32 wrapping and then uses the same additive writer. Thus INT_MIN removal remains INT_MIN; it is not a widened positive2147483648 and need not undo a prior addition. The selected60abe0 branch saturates same-sign overflow; attribute94 does not enter its special callbacks. Complete60abe0 was independently pinned in the preceding damage-absorption batch.

DamageAgainstGhost holds this attribute and implements the reached producer. Tests execute the actual producer calculation, then read the same owned Attribute94 into the existing absorption stage, checking the target9B==6/effect10 gate and the effect11 bypass. Add/remove and saturation persist on the same owner. These are real component calls but initial NPC attributes and effect arguments are synthetic. No upstream effect activation or live Host registration has been claimed.

## Attribute9B producer, identified but NOT partially installed

ChangeDefendSeries first reads an NPC key through4d48ce, calls5f816a through the global1E8CFB0 pointer, and sign-extends template byte4C. It converts input7 to0. Nonzero mode restores that template default unconditionally. Mode0 writes the requested value only when current9B equals the template default and the new value differs. In both cases, including no change, it then calls609b7e on the attribute owner. This is not a general setter or unconditional override.

The real template lookup and609b7e refresh remain required dependencies. No guessed default6, partial write-only version, or empty callback substitute was introduced. Existing finite absorption still receives an explicit target9B observation. This report establishes the actual handler and its dependency, not its activation from695 or an already live NPC.

## Verification scope

335 original handler bytes and exact ELF symbols were recovered without executing GS. Tests include signed extrema, every nonzero-mode category, saturation, non-invertible INT_MIN negation, add/remove state, and producer-to-consumer composition. No frozen runtime file, full Client/Host build, final damage eligibility or online combat claim is included.

Validation: 2839 checks passed, original120s/1024MiB/768MiB guard, 3.01s, no guard trigger.
