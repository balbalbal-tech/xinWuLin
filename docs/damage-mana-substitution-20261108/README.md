# Continuous mana substitution stage

The same DamageCountedScaling owner now continues from its positive post-RNG branch at5ca8d1 through5caa7b. The existing phase and effect identity must actually reach this branch; a caller cannot inject another amount or bypass the prior random calls.

B4 and B3 are read in order even when the gate fails. Only both positive cause1E5 and mana0F reads. The original sequence converts1E5 to double, divides by-100 and adds1, rounds to float, clamps negative float to0, multiplies float(B4), then CVTTSS2SI. The helper explicitly preserves the x86 integer-indefinite result for NaN/out-of-range. It does not replace this with integer percentages.

Then the wrapped64-bit product divides by the sign-extended wrapped32-bit 10*B3; the quotient is narrowed to signed low32 before its signed mana cap. Amount is reduced using wrap32(cap*B3)/10, before the real60abe0 dependency receives(0F,wrap32(-cap),1). No positive mana/damage clamp is invented. NEW invalid-division admission and one-shot poisoning preserve earlier writes without replay.

Original426 bytes and the16-byte double constants(-100,1) were freshly matched against static GS. GS was never executed. Tests use actual preceding counted/difference/equipment/RNG methods and an explicit synthetic attribute writer, including float-rounding/overflow and failure after amount+mana mutation.

The endpoint is before source-owner held effects at5caa7b, not the terminal scale or HP. The full attribute writer, live NPC/manager binding, preceding early damage path and later held-effect processing remain unclosed. No Host or frozen-code changes.

Validation: initial 3.26-second run reached check903 and exposed a test-only arithmetic expectation error (50*1000/(10*10) is500, not50). Corrected expected residual amount/mana to500 without changing production code or guard. Final904 checks passed in2.76seconds under unchanged120s/1024-MiB aggregate/768-MiB process guard. Both logs retained; neither run triggered the guard.
