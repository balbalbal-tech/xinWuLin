# Effect receiver, source-value sampling, and separate RNG

This addendum closes the **local** `5b5dfc` dispatcher and `5c372a` source-value
function, not their opaque callees or the ordinary damage formula. Exact code
is in `RECOVERED_EFFECT_DISPATCH.pseudo.cpp`, scalar translations in
`RecoveredEffectDispatchLeaves.cs`. The original ELF and Lua were never run.

## Concrete constraints after the earlier AI notification

- `5b5dfc` resolves the source and skill, then writes target+1240 from
  source+0c **before** its remaining rejection. Attribute15f>0 and skill ID
  other than366, with Style1 in `{9,11,13,16,18}`, decrements15f, possibly
  invokes clearing helper60e794 for157, and returns0 before effect dispatch.
  The original table label is `Style1` (skill+20, selector6); no invented enum
  or shield name is assigned. The associated, unproven-as-loaded701 row has
  Style1=0, so that row alone would not satisfy this particular gate.
- Style1 set `{0,1,2,3,4,5,6,7,9,11,16,18}` stamps both actors+18dc with the
  global frame. Negative and values above18 do not enter the bitmask case.
- Category0 positive count calls5c5d52. Categories1/2 also require target
  kind not4 or14. Their return values and shared output byte are not used to
  decide the dispatcher's final return1. It calls6c2ae6 and then checks both
  actors' attribute2 for event4/5 callbacks; those callback bodies are opaque.
- Therefore a prior AI retarget, receiver entry, or receiver return1 is not
  proof of actual positive life loss. These are distinct decision/effect stages.

## Values passed into ordinary effects

The original `DamageType` column is skill+28 (selector8). `5c372a` reads source
attribute pairs `(1f,1e)` for type0 or `(21,20)` for type1, and `(1,0)` literals
for type2. It first checks the **wrapped sum** >0. Mode0 samples
`rand() % wrap(upper-lower) + lower`, or just lower if equal. Endpoints are not
sorted; the usual positive range excludes upper. AttributeB6 / a DB percentage
check can replace the result with upper; a D8 check can replace it with the
wrapped midpoint. Modes1/2/3 use lower/upper/midpoint. Unknown modes leave the
first output unchanged after the positive-sum gate.

The second output is conditionally taken through native object lookups and
packed fields+7c/+80. High16 is sign-extended; low16 is unsigned. Mode3 still
consumes the conditional rand sample before replacing it with the midpoint.
Object meanings and actual runtime values remain unknown. These source values
are inputs to the ordinary effect routine, not the final HP delta.

## Not one global RNG API

The sample calls verified libc `rand` PLT44bee8. By contrast, percentage helper
`4d4a00` calls61-byte `f628c6`, whose independent DWORD state is at1e9cda0:

```
bound == 0: return0, do not advance state
state = wrap32(state * 0xf25 + 0x7385)
return unsigned(state) % unsigned(bound)
```

The wrapper uses bound100 and a signed `< threshold` comparison, with no explicit
threshold clamp. The pure C# leaf receives a hypothetical caller state; neither
the original generator nor its actual initial seed was observed or executed.
Treating this helper as libc rand would silently alter the original sequence.

## Evidence and boundary

`verify_phase6.py` checks six bounded FDE pins (five newly retained) and20 decoded direct edges,
the RIP-relative state address, signed/unsigned instructions, and the original
Style1/DamageType string-to-field links. `6c2ae6` is bounded/pinned but its
table-driven special-effect body remains partial, not a skill-ID remapper.
The pure test count is recorded separately in `evidence/phase6-pure-tests.json`;
these assertions run our translation only and do not establish native behavior
in a live session or the loaded701/199 data.

At this phase cut, the associated native-resource manifest alone did not fix a
GS revision. The continuing Phase7 subsequently establishes same-commit resource
co-presence and retrieves the exact NPC script/missile table. That newer evidence
still does not prove live deployment or a Unity identity conversion.
No production integration, full original binary dump, or original table copy
is part of this artifact. Phase1's frozen snapshot remains unchanged.
