# Original loaded region terrain feeding finite missile admission

Read-only source audit found an existing recovered producer for static cells:
`Recovered_MapInputs.ParseRegion` → `Recovered_RegionGrid.DescribePresent` → loaded
`Recovered_RegionGridSnapshot`. Section0 of an actual original region supplies the
512 DWORD field at+170, X-major (32*x+y). This adapter reuses that producer and its
raw read API. It deliberately does NOT call QueryStaticBarrier/6cf854: the missile
6cf71c overlay-read gates differ after triangular shape clearing.

`MissileLoadedRegionTerrain` connects an immutable recovered grid plus two explicitly
observed nullable overlay planes to the existing held missile probe/movement path.
Overlay indexing is Y-major (16*y+x). Inputs are copied; unmatched region or invalid
cell yields unknown rather than zero. PAK contains no authority for runtime+1570 or
+1170 occupancy, so the actual-data test leaves every overlay entry unknown.
A remaining nonzero shaped raw value can still produce a proven terrain result;
zero/cleared values remain unresolved until the required layer is observed.

The fixture reads maps_s.pak SHA256
97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585,
then the previously pinned Quanzhou region X90/Y85, SHA256
12e266b9610bce61e101c3cbee1c61832a1a4d93218afb6a7203318dc3a96c02.
It checks exact2048-byte section replacement through the existing loader and all512
raw cells against serialized bytes. It then feeds an actually blocked cell through
MoveHeldWithCellProbe and verifies native substep return2 with the body unchanged.
The fixture's world slot7 is an explicitly synthetic binding, NOT the original array
index derived from X90/Y85. True world layout/activation is not fabricated.

Separate synthetic checks establish overlay indexing and copy isolation; those
values are not mixed into the actual terrain test. The prior grid passed to Apply
is irrelevant to the tested raw field only because Replace is explicitly asserted.
No PAK-member absence is converted into an original open-failure observation.

No original candidate-list producer is yet connected: NPC pool/identity observations,
list visitation and callback eligibility remain a separate gap. This commit advances
the actual static terrain source rather than guessing candidate or overlay data.
It does not publish a region, run a real collision effect, prove passability for
unknown overlays or register a Host entry. Frozen runtime files are unchanged.

Run tests/MissileLoadedRegionTerrain with the fixed maps_s.pak path. Exact validation
counts and timing are recorded in result.json and build.txt after the protected run.

Protected run passed:1031 checks,12.55 seconds,357700KiB peak group RSS. At u=v=0,
15 actual cells give known blocked terrain values;497 remain unknown because their
required dynamic overlays are unknown. These are not497 passable cells. Build/run
exit0 with no warning/error output, no guard trigger or retry. This test covers one
pinned original region, not every map or runtime occupancy state.
