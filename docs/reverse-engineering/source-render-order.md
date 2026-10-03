# Source renderer order and geometry recovery

Source pin: `10997606fbcb870f23762487239e6a5fa9f7db72`.

## Re-read source evidence

- `Boot/AppGame.cs:382` adds `DynamicSorting` at runtime.
- `Map/DynamicSorting.cs:27–35` sets every non-actor SpriteRenderer's order to
  `-(int)(transform.position.z * 10f)`. Actors are explicitly skipped.
- `Character/LocatableController.cs:199–205` assigns every actor renderer the
  `modle` layer and fixed order 0. This is the identified source defect: the user
  approved changing all actor body/weapon/mount renderers to the same dynamic
  formula, driven by the shared actor feet/root position.
- `ProjectSettings/GraphicsSettings.asset` uses custom transparency axis
  `(0,0,1)`. `TagManager.asset` puts `modle` at sorting layer index 8.
- `Character/HeroController.cs:123–154` records the mouse press, distinguishes
  dragging only when held-motion distance is strictly greater than 16 screen/window pixels, and triggers `MouseClick` on release when no prior drag was observed. Exactly 16 is still a click. The release branch does not recheck distance. See the correction in [source-click-pixel-metric.md](source-click-pixel-metric.md).

The converter emulates the formula using float32 multiplication and truncation
near zero, not floor or decimal arithmetic. This matters at boundaries such as
-31.7, where intermediate double arithmetic produces a different integer.

## Source material treatment

`Unlit/AlphaShader` is queue Transparent, SrcAlpha/OneMinusSrcAlpha, Cull Off,
ZWrite On, with `clip(alpha - _AlphaCut)` (default .5). `Unlit/Transparent` and
`Unlit/Transparent Colored` use the same alpha blend with ZWrite Off. Source
material custom queues include 3010 as well as 3000 and must be retained.
Do not infer blend mode from a file named `shader_eff_add`: its operative shader
in this pin is actually straight alpha, not additive.

The renderer sidecar (`rendering.json.gz`, deterministic lossless gzip) reads shader text and material values, including custom
queue overrides. Unity built-in shader fileID 10750 is Sprites/Default.
Unsupported/missing shaders fail rather than silently becoming opaque.
Material UV tiling/offset is retained with the V-axis conversion. Vertex color is
used only when the source shader consumes COLOR; Unlit/Transparent ignores sprite
vertex tint, whereas Sprites/Default and Transparent Colored consume it.

## Recovery design

`tools/convert_source_rendering.py` exports original local mesh XYZ, source world
matrices, UVs, indices, colors, material values and separate renderer keys. It
reuses existing converted texture files and does not copy or import textures.
Tilemap geometry is recomputed from the actual source cells/grid/matrices;
sprites remain individually orderable. Animation frames share exact meshes.

`MapLoader` reflects Z for the coordinate change. It does not flatten source Y,
clamp world Z, or encode layer/order into geometry. `SourceRenderOrder` applies
layer, effective order, queue, custom world Z, and stable tie order through
Godot's transparent `SortingOffset`, avoiding the 256-value material-priority
limit. Actor sorting uses one interpolated feet-root Z across all body, weapon,
and mount meshes. Name labels/selection rings keep their existing UI treatment.

`SourceMaterials` preserves blend, alpha discard and depth-write choices without
adding an alpha depth prepass. Sorting changes neither geometry, culling bounds,
collision surfaces, authoritative movement nor camera framing.

`UnloadMap` frees child instances before their mesh/material/texture resources.
Main's integration must yield a process frame between unloading and loading a
new map so the renderer has time to release queued GPU resources. It must also
remove the previous artificial actor +.29 height and defer click movement until
release. Those Main.cs hooks are owned by the parent task.

## Camera equivalence

`HeroController.cs:355–360` attaches `Camera2DController` to the real main camera.
Its Awake/constructor use half-height 3.5, follow offset Y=4, near=-10 and far=10.
The resulting orthographic visible Y slab is feetY-6 through feetY+14. Godot's
positive-near representation is camera feetY+14.001, near .001, far 20.001,
size 7; wheel limits 2–8.4 correspond to source half-height limits 1–4.2. This
preserves the source projection without moving geometry to sorting heights.

## Source sort points and absent sprites

95,735 drawable sprites use pivot sort points; 873 use bounds-center sorting.
The dynamic integer order remains based on the original transform Z in both
cases. Only the final custom-axis tie-break uses the source bounds center, and
animated centers are refreshed from the current frame's unflattened mesh bounds.
All actor parts deliberately share feet-root order and feet-root axis distance.

Four original source scenes contain 218 enabled SpriteRenderers with null sprite
references and no enabled Animator on those objects. Their IDs are audited in
`source-null-sprite-audit.json`; no replacement images were invented. The count
of drawable sprites is therefore distinguished from enabled renderer components.

## Fresh verification and current limits

- All 29 renderer sidecars generated from the source: 96,608 drawable sprites,
  1,492,916 visible Tilemap cells, 126,090 separately sortable draw instances
- All 29 geometry/index/UV/texture/count/float32-order/sort-point/source-transform
  contract checks pass (2 Python tests); manifest records compressed and decoded
  SHA256 plus exact byte lengths for every map
- Full client C# build: zero warnings, zero errors
- Historical pre-pixel-metric Godot 4.6.3 headless probe: 20 assertions passed, including actual
  Viewport.PushInput press/release/15px/16px/drag-back events (the old exact-16 expectation was incorrect and is superseded by the correction below), subthreshold release
  across a live GUI edge, GUI-origin press rejection, source center-vs-pivot order,
  all body/weapon feet-root order, original source Y, native client collision,
  unload/frame-yield/reload of all 681 textures and 6,062 draws in 10001
- The first UI-edge test used a 20px motion that was also blocked as a drag.
  Tightening it to 10px exposed Godot's press-owner capture behavior. Production
  input now checks the live visible GUI tree's transformed/clipped hit regions
  using the actual event coordinate; the stronger event test passes
- Headless assertions verify resources and ordering/input contracts. They do NOT
  verify pixels. Actual rendered map/actor occlusion and integrated TCP client
  map-switch checks are a separate parent-owned cloud-desktop/CUA gate

Reproduce with `python tests/SourceRendering/test_source_rendering.py` and, after
sourcing the shared development environment, `client/QA/run_source_rendering_probe.sh`.
The probe imports only its tiny script project before linking source assets;
it never performs a whole-map/whole-character resource import.

### Input correction, 2026-10-03

The earlier recovery described the threshold as release strictly within 16 pixels and tested exact 16 as a drag. Re-reading `HeroController.cs:123–153` disproved that description: source held-motion uses `> 16*16`, and the release branch only checks the already-recorded drag flag. The new adapter follows those actual source branches. It additionally converts Godot viewport displacement using `GetScreenTransform()` so source window-pixel units survive viewport scaling. The original 20-check artifact remains historical; it is not evidence that the corrected 21-check Godot probe has run. Current corrected coverage and numerical/adapter limits are in [source-click-pixel-metric.md](source-click-pixel-metric.md).
