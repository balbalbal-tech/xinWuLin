# Named life-operation feedback: requested amount is not final HP delta

Same static ELF input; no original GS/Lua execution or production modification.
Read `RECOVERED_ATTRIBUTE_FEEDBACK.pseudo.cpp`, `RecoveredAttributeLeaves.cs`,
and `evidence/phase4-native-map.json` for addresses and exact-name evidence.

## Direct-life operation gives a second verified ordering

Original `.dynsym` contains the exact function (not a guessed label):

`KSpecialAttribute::DamageLifeDirectly(int, KNpc*, int)`
at `7297b4`, size468, SHA256
`0aad8d9d504384d13ca5e8839a556e1a0e21f30a4772abac7a5c0136404c7261`.

Its complete local control flow is now readable pseudo-code. When its last
argument is0, it stores the original amount to actor+1248, caps a local copy
to current attribute2, and only continues for positive local amounts. At
`729845` it calls `60abe0(actor+1c0, 2, -amount, 1)`. Then it constructs a
10-byte packet0x35 containing target UID and the capped local amount, not a
fresh measurement of final HP change.

If actor+184c is a nonnegative, non-self source index and the lookup's UID
matches actor+1878, it calls `5e0a46` at `72995f` with that amount/modifier0,
then `58ba7e` at `729979` to notify AI. **Record-before-notify, after the
attribute-write request**, unlike Phase3's missile candidate notification
which occurs before the receiver. Neither order can be generalized to every
skill/effect route.

## The actual write and its limits

`4d483a` is a direct `DWORD[attrs + signed index*4]` reader. `60abe0`'s prefix
really writes this array; it is not just a display/update command. Its add mode
saturates same-sign overflow to signed INT_MAX/INT_MIN; set mode assigns.
For the direct-life operation, attrs is actor+1c0, so attribute2 is actor+1c8.

The attribute2 post-write branch is not a plain subtraction wrapper:

- opaque attribute/callback conditions may run first;
- if attr117>0 and attr2<=0, it writes attr2=1 and decrements attr117;
- subsequently, if attr118>0 and attr2<=0, it writes attr2=attr118;
- other callbacks follow, including a conditional native call route using
  literal `OnHurt` (`139ca04`) and format `ddd` (`139ca00`).

These observations establish why the amount recorded/shown need not equal
the final life difference. They do not assign invented names to attr117/118,
and the callback effects/death outcome are not fully recovered. The pseudo
keeps each unknown native boundary explicit.

## Two more original names and a bounded arithmetic branch

Original dynamic symbols, exact addresses/sizes checked:

| Name | Address | Bytes | Attribute managed |
|---|---:|---:|---:|
| `DamageLifePercentWhenDoSkill` | `71f6b2` |185|`7e`|
| `DamageLifePointWhenDoSkill` | `7279d6` |185|`15a`|

In the bounded `5c3062..5c3139` region, the raw request is:

```text
attr2 > 10000 ? wrap((attr2 / 1000) * attr7e)
              : wrap(attr2 * attr7e) / 1000
then wrap(result + attr15a)
```

The division order differs across the boundary. This is not presented as the
NPC701 ordinary attack damage formula. Positivity gates, original-request
storage, life cap, attribute write, packet and conditional source ledger record
follow in the native routine. Its earlier skill runtime call remains opaque.

## Cleaner distance and the next effect boundary

`4ca0a4`, called by ledger cleanup, is now recovered on its valid-pointer path:
native coordinate differences -> wrapped integer squares -> float32 conversion
-> double sqrt -> truncating signed integer. Different-world valid actors
return-1. Same-region calculation uses fractional **difference before shift**;
cross-region uses separately obtained world positions. Thus the threshold800
uses original coordinate-distance units, not authenticated Unity meters.
Null lookups do not receive a made-up safe return: the native branch falls
through to dereference; valid pointers are an explicit precondition.

`5d6f4c` reads three per-level effect-count arrays, with no range check in that
leaf. Receiver `5b5dfc` uses positive category0 count to call `5c5d52` at
`5b6083`. That latter function is32422 bytes and remains an unknown ordinary
effect/damage boundary in this cut. No complete disassembly dump was produced
for it. Runtime-loaded effect arrays for701 and missile-template199 are not
available as authenticated state, so neither this call nor a same-name Lua
file supplies an actual701 damage/Unity11971 mapping.

## Verification / delivery boundaries

- Cumulative **185 bounded functions /149466 native code bytes** checked.
- **17 new direct instruction edges** and3 exact dynamic function names checked.
- Cumulative **438206 pure assertions**, including saturation and ordered
  divide/multiply vectors. These run only self-written code; not the original
  GS, original Lua, Host, engine, or a live-AI comparison.
- Phase1 frozen snapshot remains unchanged. Phase2/3 review metadata records
  their historical cuts; Phase4 carries this additional evidence.
- No authenticated GS build/data join to Unity2006–2009 or11971. No full
  original AI/combat restoration claim and no current production binding.
