# Portal presentation/picking regression review — 2026-10-26

## Result

**Revised source: 42/42 checks pass. Frozen baseline: 37 pass / 5 expected failures.**
Changed presentation code, the extracted controller ClearWorld method, and the
extracted header constructor also compile against real **GodotSharp 4.6.3 managed
API metadata**. This is a source-double/API review, not a native engine/GPU test.

The publication packet was rerun using explicit input parameters, normal repository
input locations, and a historical snapshot reconstructed from baseline plus patches.
Each run reproduced the same results. Repository-default testing used a local test
layout referencing the reviewed source/dependencies; it was not a full client build.
The layout and binaries are not included in the packet.

## Fixed behavior

1. **Click visible portal/guide labels and guide bodies.** The old picker only used
   a 160×70 rectangle around the ground pivot. Label anchors can lie outside that
   rectangle. The revised carrier additionally checks visible labels (NEW 200×64
   rectangles) and the guide's existing source-mesh-AABB picker. A shared carrier
   is checked once even when it offers several destination options. Mesh hits have
   priority; otherwise the nearest matching screen anchor wins.
2. **Remove the old world immediately on clear.** QueueFree alone defers removal.
   ClearWorld now clears presentation, hides/detaches the old world, queues free,
   and resets references. The baseline fails both immediate removal and repeated
   clear/no-attached-old-node assertions (one root cause, two tests).
3. **Preserve the established header theme.** The header uses Ui.MakeTheme(), matching
   the existing theme path. The API check proves property/signature compatibility,
   not Chinese glyph rendering.

Identity, model binding, fallback selection, death/generation state and server/travel
validation are unchanged. The original model-zero portal is not given a fake human
body. The supplementary guide and animated pulse remain explicitly NEW. Original
playScript16/373-to-effect-resource binding remains unresolved.

## Evidence

| Stage | Result |
|---|---|
| Frozen baseline scene-double run | 37 pass / 5 expected fail |
| Revised production-source scene-double run | 42 pass / 0 fail |
| Population projection | 149 map groups; 29,882 nonportal entities; 295 portal carriers; 29,615 fallback choices |
| GodotSharp managed metadata compile | Passed with 4.6.3; native engine not loaded |
| Two merge routes | Exact reviewed revised-source hashes; checked in memory |
| Earlier system-patch smoke | Both routes exactly matched overlay in scratch; sanitized log retained |
| Real engine/UI/GPU/full client build | **Not run in this review** |

All 30,177 configured rows were passed through actual Mount source compiled against
doubles. This is not evidence that 149 maps loaded or rendered. Coverage includes
repeated clicks; nonfinite/offscreen input; invalid/detached cameras; hidden
carriers/labels/guide bodies; dead guide bodies; behind-camera and stale-epoch
rejection; immediate retirement; duplicate/conflicting identities; fallback/error
cleanup; generation replacement; overlapping ground anchors; and repeated clear.

`evidence/` retains result/compile logs, logical-source hashes and summaries from the
publication runner. No original asset dump, absolute workstation/workspace path,
DLL, obj/bin tree, or temporary fixture is included. `evidence/original-patch-smoke.json`
is the earlier lane-local system-patch result, separate from the portable runner's
in-memory merge check. `evidence/patched-snapshot-summary.json` records the historical
snapshot rerun.

The scene doubles use an intentionally simplified projection, dummy font reference,
and controllable mesh-hit return. They verify branches/calls/graph ownership, not
actual triangle geometry, asset closure, glyph pixels, label text width, occlusion,
native lifetime timing or visual quality. The API compile retains app-boundary
doubles. **Do not describe these results as Godot/GPU smoke or complete client QA.**

## Reproduce

Instructions and CLI inputs are in
`tools/configured-world-portal-presentation-review/README.md`.

The runner uses an existing local .NET 8 SDK/runtime/reference pack and, unless
explicitly skipped, an existing GodotSharp.dll. It neither restores packages nor
starts services. Linux execution is verified; **Windows is unverified and this is
not a Windows one-click launcher**.

## Merge without overwriting the existing header fix

The three reviewed production paths and frozen normalized-LF hashes are in
`tools/configured-world-portal-presentation-review/reference.json`.

- `patches/presentation-picking.patch` changes the two presentation files.
- Main already has `Theme=Ui.MakeTheme()`: use **only `patches/main-clear-only.patch`**.
  This changes only ClearWorld, preserving the header fix.
- Main matches the frozen pristine baseline: use `patches/main-full.patch` instead.
- Never apply both Main patches. Preserve unrelated concurrent changes. If the
  target differs, review/transplant just ClearWorld rather than replacing Main.

Patches are under `tools/configured-world-portal-presentation-review/patches/` and
use repository-relative `a/`/`b/` paths. First dry-run the chosen patch against the
intended integration staging tree. The runner validates historical patch routes
in memory; it does not apply them to the repository. Integration/publication remains
the parent task's responsibility.
