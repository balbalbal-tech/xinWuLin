# Tianlao 518: typed render-component export

Branch `cloud/map518-render-components-20261108` stacks on source recovery
`961efe3a2ce226d1c234b59884eceeb98fcdfd95`. **SOURCE_RENDER_COMPONENTS_NOT_INSTALLED_NOT_OPEN**.
No runtime changes, main merge, duplicate source-bundle upload or new PNG asset dump.

## What is actually exported

`render.source.json` is a deterministic component/data export from the two exact
original jx2Res bundles already committed by the parent branch. Source hashes are
verified before every parse; Unity2019.4.40f1 serializedv21 and exact scene container
identity are enforced. The new exporter retains and checks:

- 1751 local transforms, explicit parent references and composed Unity world matrices.
- 1731 SpriteRenderer records, all active in this serialized initial state: exact
  GameObject/source IDs, sprite and material dependencies, world transform, color,
  flip flags, sorting layer ID/value, sorting order and sprite sort point.
- 73 unique source sprites: tight-mesh vertices, triangle indices, original texture
  references, rectangle/pivot/pixels-to-units, raw UV data and original uvTransform.
- 73 texture references, all fully decoded to RGBA and hashed: 4,279,808 pixels,
  original texture format47. Pixel bytes are not redundantly committed as PNGs.
- Two materials with original saved properties and resolved shader identities:
  Standard and Sprites/Default. Shader translation is **not** implemented here.
- 55 active Animator references, explicitly **not** evaluated or played.
- Two disabled MeshRenderer records, one under an inactive object. The exporter
  rejects any active enabled MeshRenderer rather than silently dropping it.

All SpriteRenderer→Sprite→Texture and SpriteRenderer→Material→Shader references
used by this component export resolve from these exact inputs. This is not a claim
that every engine/system dependency in the original scene has been ported.

## Important UV and coordinate finding

All73 raw sprite UV streams are zero in the original Android data. Using those
zeros would render a broken constant-color sample. The exporter preserves those
raw streams as sourceUv and derives working UVs from the original uvTransform:

u = (localX * uvTransform.x + uvTransform.y) / textureWidth
v = (localY * uvTransform.z + uvTransform.w) / textureHeight

It validates every derived coordinate against texture bounds. Only the observed
unpacked settingsRaw64/downscale1/one-triangle-submesh schema is accepted; atlas,
secondary or alpha-texture semantics and unsupported draw/mask modes fail closed.
These UVs are bottom-left Unity coordinates. Decoded RGBA image rows are top-down;
a future engine adapter must handle that convention explicitly. No implicit
Godot axis, texture flip, layer-depth mapping or shader conversion is applied.
Matrices use column-vector parent*local composition and source quaternion/scale.

## Validation

18 tests passed (nine original native-navigation tests plus nine render-component
tests), covering actual counts, all dependency/index/UV bounds, pixel receipts,
hierarchy/layers, synthetic transform composition, malformed geometry rejection,
no runtime/animation claims and deterministic equality with the committed output.
Two decoded wall texture samples were visually inspected, not an engine scene.

Initial equality test caught tuple-vs-JSON-array representation in saved material
properties. The exporter now normalizes that field to JSON values without changing
source semantics; the initial failure log is retained and final tests pass.

Existing resource guard unchanged:120s,2048MiB group,1536MiB process. Export1.51s,
129136KiB peak group; final tests2.26s,148864KiB. No full-client compile or Godot run.
`git diff --check` passed; disk has >2GiB reserve. No screenshot/render/pixel scene
acceptance, navigation installation, spawn inference or map opening is claimed.

Commands after installing parent branch's pinned requirements in an isolated Python
environment, wrapped by the existing guard:

```
python3 tools/map518-source-recovery/export_render.py --output docs/map518-render-components-20261108/render.source.json
python3 -m unittest discover -s tools/map518-source-recovery -p 'test_*.py' -v
```

## Next boundaries and integration

Source-only data now supports a future explicit component adapter, but source
Animator default state/clip playback, material/shader behavior, layer sorting,
resource closure, visual comparison and runtime installation are still pending.
Map518 remains unavailable in all runtime profiles. Apply parent source recovery
then this branch; no other map UI/image branches are prerequisites. Existing raw
bundle files and native navigation output are unchanged, and no other runtime files
or shared asset ledgers are edited.
