# Tianlao 518: static engine-import resources

Branch `cloud/map518-gltf-resources-20261108` stacks on render components
`94b34c04cb79c1ef2c22fb25affe9f8a8eddf7e5`, after original recovery961efe3a2.
**STATIC_ENGINE_IMPORT_RESOURCE_NOT_INSTALLED_NOT_OPEN**. No main merge.

## Deliverable

`tests/Map518EngineResources/resources/tianlao518.gltf` is a glTF2.0 static scene
resource suitable for the standard Godot glTF importer (actual Godot import not run).
It contains1731 source instances sharing73 tight-mesh resources, an embedded21908-byte
mesh buffer, and73 original texture references. Pixel-identical textures are keyed
by decoded RGBA SHA256, yielding71 unique PNGs totaling1,054,578bytes. glTF size is
856393bytes. No source bundles were copied or re-uploaded by this increment.

The complete output and every PNG have receipts in resources/manifest.json.
Texture pixels exactly match the decoded source receipts from the previous step.
The original bundle bytes remain the same and are verified before every export.

## Explicit coordinate and appearance policy

- Local vertices: Unity(x,y,z) → engine(x,y,-z), matching the project's existing
  MapLoader convention. Source triangle indices retained; materials double-sided.
- World matrix: D*M*D with D=diag(1,1,-1,1), serialized glTF column-major. Both local
  vertex reflection and world transform reflection are required, not just -Z origin.
- UVs: previous source-derived bottom-left UVs → (u,1-v) for top-down PNG pixels.
- All observed source renderers have white tint, no flip and Sprites/Default.
  Unlit, double-sided alpha blend is an explicit static review material adaptation,
  not a verified Unity shader port. Unsupported tint/flip/material fails closed.
- Source textures all use bilinear/clamp-U/V; these fields are verified and emitted.
  PNG output stores the decoded base image, not the original GPU/mipmap container.
- Source sorting layers/orders and exact renderer IDs remain in node extras.
  Original Unity transparent sorting is NOT implemented by glTF extras.
- This is the serialized initial state.55 source animators are not replayed.24
  additional source sprite meshes are retained for later animation work, unused in
  the initial nodes.49 distinct meshes are referenced by the1731 static instances.
- No camera, collision, navigation, spawn, travel or gameplay resources installed.

## Verification

Official Khronos `gltf-validator`2.0.0-dev.3.10: **0 errors,0 warnings**,24 information
messages for the retained unused source meshes. External PNG data are supplied to
validation through a path-restricted local loader; no network resource URI is used.
Full report: validator.json. This checks format, not actual engine rendering.

Seven regression tests passed:
-1731 instances/73 meshes/73 texture refs and explicitly unopened state;
- exact source indices, reflected vertex coordinates and UV conversion;
- every exported instance vertex transformed against its original world matrix,
  including sorting metadata checks;
- every PNG SHA/size/decoded RGBA hash equals source receipts;
- sampler/material/path constraints;
- deterministic byte-for-byte re-export including PNG manifests;
- matrix composition/reflection regression.

An initial test expected73 unique PNG paths and correctly exposed two pixel-identical
source duplicates. The fixture now checks71 unique files while retaining all73 source
identities; no geometry or source image was replaced. Initial log retained.

Existing guard unchanged:120s,2048MiB group,1536MiB process. Export3.26s/140780KiB;
final regression4.01s/154728KiB group peak. The0.25s validator was faster than the
RSS sampling interval, so its recorded124KiB is not a reliable peak-memory estimate.
No full build, Godot process, engine import or visual acceptance was performed.
`git diff --check` passed; >2GiB disk reserve remains. Map518 is still unavailable
in runtime configuration; this resource export does not open it.

## Reproduce

Install the pinned Python requirements in an isolated environment. Install the
pinned validator from tests/Map518EngineResources/package.json using a writable
workspace npm cache. Run these commands under the existing guard:

```
python3 tools/map518-source-recovery/export_gltf.py --output tests/Map518EngineResources/resources
python3 tests/Map518EngineResources/test_resources.py
node tests/Map518EngineResources/validate.cjs docs/map518-gltf-resources-20261108/validator.json
```

NODE_PATH may point to an isolated validator installation. The initial npm attempt
could not create its default absent /home/agent cache; workspace-local cache was
used without modifying permissions or global configuration.

## Next and integration

Apply source recovery→render components→this branch. No dependency on map UI/image
branches; existing raw bundles and source components unchanged. Runtime integration
requires original engine lock, actual import/render review, original animation and
transparent-order behavior, source scene/navigation correspondence and verified
entry policy. This commit deliberately supplies a bounded review resource outside
client production assets, not a fake completed playable scene.
