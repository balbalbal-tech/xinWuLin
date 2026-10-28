# Original Angle + Probe + Validation — shared table/backing composition

9 scenarios /44 checks PASS;22 exact frozen source files reused. Two previous
manifests /47 files unchanged. Normal and poisoned-ancestor copied builds agree,
0 warnings/errors. No additional original function is recovered here.

Probe's Angle516D81 now executes recovered AngleTable; it no longer returns an
explicit angle integer fixture. Angle and direction-offset lookup share the SAME
GOT1E8A8B0 root,table pointer and BYTE backing. All prior actor/region/template/
skill views and the canonical member-owner binding retain that same storage.

The two remaining required native functions are now Distance506118 and
WorldFlag6D9C9E. Explicit fixtures provide length and flag bytes; missing either
throws. The table is a synthetic linear/symmetric fixture, NOT original Sin/Cos
content. No Math.Atan2 or ordinary double-distance implementation is substituted.

## Proven cases

- Actual Angle table scanning chooses index48 for fixture geometry; Probe reads
  the same table's index48 and original Cos-root index48, computes point(1081,1999),
  then original caller takes the nonzero path only under explicit length15/flag0.
- Equal rejected world flag stops the chain; missing Distance/WorldFlag fails.
- Rebinding the Sin table in the distance fixture is seen by BOTH Angle's scan and
  Probe's Y lookup. Mutating Cos entry48 before probe is likewise freshly read.
- Same-position Angle returns−1 without a distance call. Original direction helper
  returns−1 for that index; Probe still executes its original world/proximity
  checks. No invented automatic rejection for angle−1 is added. A fixture distance0
  similarly follows the original−1 path. These nonzero results are caller-control
  tests under supplied data, not successful movement/navigation in the game.
- Template14 still rejects before Angle/Distance. Required callbacks never have
  default-success implementations.

Real original distance/sqrt/floating behavior, world flags/grid, table contents,
manager population, actor lifetime and identity joins remain outside this package.
No production adapters, walking commands, skill launch or scheduler integration
are provided. Probe/caller1 is not movement success.

Reproduce tests/AngleNavigationCheck.csproj and verify_inputs.py. Original source
FDE evidence stays in exact frozen sources. Author validation is pending independent
root review. No original GS/Lua execution/emulation, production edit or Git write.
