# Normal missile position: neighbor resolution boundary

New C# component follows e26eb3–e27053 after normal local-coordinate projection. It consumes explicit `(region, native offset) -> observed int32` neighbor readings. Missing observations stay unknown; negative observed neighbor values follow the original return0 branches. No neighbor is synthesized from scene geometry or region numbers.

X is resolved first: cellX<0 reads region+0x130 and adds16; cellX>15 reads+0x140 and subtracts16. A negative result stops before Y. Y is resolved against the **region after X**, not the missile's original region: cellY<0 reads+0x138 and adds32; cellY>31 reads+0x128 and subtracts32. Each axis adjusts only once. A negative final region returns0. Otherwise the source's five pending fields correspond to writes+90/+94/+98/+9c/+a0 and subsequent native return1.

The API returns **CommitFieldsBoundary**, not a completed write or live ownership token. It leaves the input immutable. The source caller's later region-list membership update is separate and still required; applying these fields alone cannot form a safe world move. The relative-selector branch remains unsupported.

## Executed integration slice

The test executable compiles the actual three component sources together:

1. MissileMoveSubstep computes displacement after explicit gate observations.
2. MissileCellProjection computes ordinary local cells/fractions.
3. MissileRegionResolution resolves supplied neighbors and exposes the five pending fields.

A diagonal synthetic example crosses original region1→X neighbor2→Y neighbor3 with both fractions12. Deliberately supplying region1's Y neighbor instead of region2's produces MissingObservation. Real game topology, actor lifetime, terrain, collisions and object writes are **not** used or claimed. The final source-helper low-byte1 conversion is checked separately, not manufactured as evidence an actual write occurred.

## Validation

Standalone .NET8 checked-context build:0 warnings/0 errors.173 checks pass, covering X/Y interior and both boundaries, excessive one-pass coordinates, missing and negative observations, diagonal lookup identity, immutable input and three-component composition.13 exact instruction-byte pins pass; retained assembly SHA256 recorded.

```sh
python3 tests/MissileRegionResolution/check_source.py
dotnet build tests/MissileRegionResolution/MissileRegionResolution.csproj -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet tests/MissileRegionResolution/bin/Release/net8.0/MissileRegionResolution.dll
```

Only new files are added; no frozen file or denied operation is touched. No Host/Client full build, Lua, native binary or gameplay test. Not connected to a runtime entry. Remaining real-loop prerequisite: provide authentic owned region observations and commit/list-update lifetimes rather than scene substitutes.
