# Periodic associated HP-to-mana conversion and resource mutation

Following the investigation of370/347: original Type3 self-application resolves the same caster, not an implicit68C8 child broadcast. The fixed revival table supplies no370 witness, and owner binding occurs after creation-time automatic skill installation. We do not reorder those operations or claim a same-child370 source. This batch instead advances the independently evidenced ongoing blue-monster skill-cost path.

`ConvertConsumeAndFinishReached69f059` handles the continuous branch with original fourth byte0 (mutation) and fifth byte exactly1 (periodic), given already-computed HP/mana locals and the previously captured association-presence gate. Every attribute read is from the original caster. Positive HP cost and nonnull association read mana; strict `mana > manaCost` gates B4 then B3 reads. Positive B3/B4 permit the1E5 read and original double-to-float32 conversion. CVTTSS2SI overflow maps to INT_MIN, not saturation.

Transfer uses wrapping DWORD HPcost*scaledB4, signed division by wrapping B3*10, then signed cap against wrapping capturedMana-manaCost. Mana cost and HP cost are updated with their own wrapping stages. After conversion, there is no second positive-HP gate: the existing actual69f1db consumer runs even for zero/negative adjusted costs, then reads current mana after the HP write. Insufficiency and exceptions preserve preceding writes.

A useful narrower arithmetic fact: because B3 passed the positive signed gate, wrap32(B3*10) cannot be zero (solutions modulo2^32 require B3=0 or0x80000000). The denominator is even, so it cannot be-1 either. Therefore divide-by-zero and INT_MIN/-1 overflow are not reachable in this specific connected branch; no invented NEW rejection is added.

For the specified fifth-byte1 domain, the rest of69f338..69ffeb leaves the four extra cost locals zero, takes no extra resource calls and skips both inventory loops. The updated prior result is therefore the actual normal return of this reached periodic suffix. This does NOT imply the entry lookup, selector/cost production or every18tick caller has executed. The first-use fifth-byte0 path remains separate and unsupported by this API.

## Evidence

Original complete69ea1c FDE `[0x69ea1c,0x69fffb)`5599bytes, SHA256 `d16663014c5ce9ca5d41705b2e1d4a7f3537f20d238a1b45866d98adba060650`; original ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Original doubles at13c01e8 and13c01f0 are-100.0 and1.0. Read-only existing body and constant pins were used; no frozen scripts/commits were imported, no original code was executed.

Tests use explicit mutable caster owners and already-computed cost fixtures. They are not observations of live NPC attributes. Actual native60abe0 semantics/side effects remain an explicit writer dependency. No Host binding, successful cast, hit, full damage application or source script execution is claimed.

## Validation

New conversion/consumption tests passed3,274checks in3.26seconds. Existing `BluePeriodicResources/Program.cs` was compiled unchanged in the narrow `ResourceRegression.csproj` dependency closure and passed14checks in3.01seconds. Both exit0, unchanged120-second/1024MiB/768MiB guard, no trigger; exact commands and memory measurements are saved alongside logs. Cases cover float conversion edge values, wrapping denominators, strict-mana gates, B4-before-B3 read order, caller mutation between HP and mana writes, and retained partial writes on failure. These are component checks, not whole-game validation.
