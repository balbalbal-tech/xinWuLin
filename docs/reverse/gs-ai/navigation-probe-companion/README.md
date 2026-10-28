# Original bounded navigation probe control — not movement success

New complete FDEs: **5EA968..5EAAC0 =344 bytes** (corrects earlier oral348 estimate)
and5EA5F0..5EA652 =98 bytes:442 bytes total,6 direct call sites. Four frozen
Position/Direction source files are reused exactly. Static verifier checks full
ELF/PT_LOAD/FDE/bytes/instructions, exact call order,100-round literal,31-step and
threshold literals,byte zero extension and signed squared-distance comparison.
Two unknown native function FDEs are pinned, not implemented.

23 C# scenarios /69 checks PASS; normal/copied poisoned-ancestor builds agree,
0 warnings/errors. Positive probe results use **explicit boundary fixtures**, not
assumed original navigation success. No original binary execution/emulation.

## Exact control

- Read the member's owner pointer, form unused owner+70 locally; then READ OWNER
  AGAIN for original PositionCore. Do not assume member=actor or owner=caller.
- Capture start position, call REQUIRED Angle516D81(start,target).
- At most100 iterations. Increase distance by31 each iteration; read original
  X and Y direction tables freshly; wrap32 multiply then arithmetic >>10.
- Capture world-root/base before fresh member-owner+world-index read; compute
  signed world index*0xC70. REQUIRED WorldFlag6D9C9E returns one byte.
- Compare that byte to the original signed rejectedFlag. Equal rejects0 BEFORE
  the proximity test. Other nonzero bytes are not automatically blocked.
-5EA5F0 computes wrap32 coordinate differences, wrap32 squares/sum and threshold
  square, then SIGNED >=. Zero result breaks while remaining>0, yielding1.
  Otherwise decrement remaining. Exhausting all100 yields0; reaching proximity
  on iteration100 still yields1. This is a bounded predicate, no walk execution.

## Required boundaries

`IProbeNative.Angle516D81` (346-byte original FDE) and `WorldFlag6D9C9E`
(394-byte original FDE) remain mandatory; no fallback implementation exists.
Raw memory read methods, canonical member-owner→PositionActor binding, original
Position world storage and direction tables also remain required. Test owner
views are canonical and share one BYTE backing; there is no caller-owner shortcut.
The tests use negative target-actor region for Position's original zero-output
branch. Full positive-region Position composition is in the earlier frozen
position-direction package, not newly claimed by these tests.

Angle source depends on506118 and original Sin table; WorldFlag source depends
on6DD720/6CF71C and original world/region/grid data. They are NOT substituted with
Math.Atan2, the NEW road JSON, or a success-returning stub. Explicit tests bind
angle0 and selected flag bytes only to exercise this recovered caller control.
Omitting either required callback throws. No runtime source identity bridge exists.

## Cases

Tests cover block-before-distance, exact31 boundary,100 exhaustion and100th-round
hit, second-round block,byte255 vs flag1/−1,owner and world-root mutation, fresh
second-round direction entries, wrap32 products/squared sums, missing callbacks,
canonical owner view identity and signed world index. Full traces are recorded.
Probe1 means only this original predicate's result under supplied boundary data;
it is NOT proof of real navigation, movement, a cast or production AI integration.

Reproduce tests/ProbeCheck.csproj and verify_source.py --elf
cloudlane-task-native-inventory/derived.data. Author validation pending independent
root review. No original GS/Lua execution, production/Store edit or Git write.
