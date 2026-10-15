# Finite source-point classification, not live membership

This NEW pure projection associates current supplied MetricPoint values with the
existing typed world's original WOR/grid. It does not read a live Actor itself,
write Root Location/Context, attach receiver membership, change business mirrors,
change client positions, move a PC, or enable AOI. ReceiverFields still throws.

## Original input units and actual evidence

Fixed GS ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf,
static disassembly E497BE..E49879: Lua argument2 is converted to signed integer
E49857 then shifted E4985B; argument3 similarly E49872/E49876. The shifts are
32-bit <<5. ScriptIntegerToNative implements only the already-integer subset,
including low32 overflow. It does not emulate arbitrary Lua floating conversions.
Reuse existing 6D9ADE/6DD720/6CDE00 through LocateNativePoint; no duplicate grid.

The original GS105 arrival script contains NewWorld(105,1594,3198), therefore
native(51008,102336): region(99,99), row-major index218 of rect85,87,101,101,
cells(10,30), offsets(0,0). Source file gs105-map-source-mini/arrival105.lua was
previously extracted; this batch does not execute it or claim a live arrival.

## Fixed finite NEW policies

- mobile25/source100: existing affine anchor metric(125.55599975585938,
  52.40060043334961), script(1607,2970), native(51424,95040). Existing Quanzhou
  navigation provenance identifies CreateNpc(100,1607,2970) as the GS source.
  The cross-version pairing and scale remain the existing NEW affine design.
- mobile8/source105: MobileWalkPortal.ForMap(25), target8/teleport115, metric
  (67.41000366210938,7.599999904632568), paired here with script(1594,3198).
  worlddb SHA256 53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7
  supplies this mobile teleport point. The GS trap and mobile portal have
  separately established source points, but their cross-version correspondence
  is a NEW selected pair, not original transformation recovery.

Fresh map8 spawn(43.047934,50.666993) is NOT the selected original arrival anchor.
Its existing business anchor remains(1000,1000). Neither that mirror nor the
misnamed old NPC seed(1447,2800) can be passed directly as native GS integers.
Even shifting map8's old business(1000,1000) gives(32000,32000), outside its WOR.

MetricProjection now names its existing scale constants without changing the
expression/order or values. They mean metric units per script unit: X .32,
Z -.16. Classification divides metric displacement by these constants, multiplies
by32 native units/script unit and adds the explicit native anchor. It never
multiplies metric displacement by .32. Floor-to-integer-native-unit quantization
is NEW and distinct from business Q16 rounding and integer script-floor mirrors.
No rectangle fit, rescale, clamp or guessed world index is used.

The finite factory supplies the above auditable policies. An explicit-policy
constructor is also available; its caller must supply its own NEW policy ID,
walkable anchor and source script point inside the actual owned WOR. Classification
requires the exact navigation reference, current valid walkable metric point,
live world and an in-WOR result; unsupported points return null. Owner mismatch
and retired owner reject. Samples are immutable historical values, not leases.

Tests use actual existing 25/8 navigation, exact original WOR bytes and recovered
WorldSlot allocation (105 first => slot0;100 next =>slot1), including original
arrival identity, current supplied spawn classification, foreign nav rejection,
invalid points, outside-WOR rejection, low32 shift, unchanged business mirror,
finite policy anchors, unbound receivers and retirement. No original ELF execution.

Validation: .NET8 Debug build0 warnings/errors;26 checks passed. This is not Host,
network AOI, original movement, terrain load or visual verification.
