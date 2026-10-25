# Map134: optional, pinned material source facts (v1)

This standalone catalog/query describes one recovered **source snapshot**. It is not a new renderer, shader converter, dependency-closure checker, or runtime admission path. No shared map query/checker or existing map134 bundle is changed.

## Exact scope and provenance

- Unity source revision: `10997606fbcb870f23762487239e6a5fa9f7db72`.
- Repository baseline inspected: `df516b81cd1f1c8151c741ae243ba2fc9a7b2468`.
- 43 separately pinned supplemental files: 17 material YAML files, their 17 meta files, eight shader meta files and the one actual shader text. These remain separate from the map converter's 2,336 declared witnesses; this catalog does not enlarge or close that declaration.
- Actual shader: GUID `90273b91ae034497a243136ba05af062`, `Assets/Shader/UnlitTransparent.shader`, 824 bytes; Git blob `9e010fc06967e2a399f2496d11df9a272ccca200`; SHA256 `43f82b23fac9cdc07c65494bd5019d80fbd5960f9f13c427a3d7e0264546a034`.
- Scene: `Assets/AssetUse/Scene/10134_wulingmeng.unity`, 31,089,995 bytes; Git blob `6a21ab8858c5c811596e45102f57de51a98786f5`; SHA256 `8952cffd2fa3981bc2030d1d411c7d5fcc2ce6e0dc45ca5d0729490af9858053`.
- Exported rendering snapshot: 1,993,822 compressed bytes; SHA256 `df99c57d0ec0d82a6458a7ea16ad6fbb8c6786c079d19b8613190fbbc56d8b72`.
- Input catalog SHA256: `d9b9fe14b5a2d55b6b2a21419f855c7cd0b137a9faad9e8b99a07f441475f20a`.
- Fact catalog SHA256: `951dcd979138b0dfbd8118c9f5a2a0390174b33758d41f797bfb74e04f62f9cd`.

Both configuration files are immutable v1 snapshots. Source changes require a reviewed new version and new pins, not accepting caller-selected replacement hashes.

The current baseline's untruncated tools tree `c95dfd2efeb775712d95ab6ba3ada0f2da9493ad` had 1,153 entries and no material-contract query. The inspected map query blob `93a2ca3a65b0413c6c1b74d2ebe237d949d65767` exposes map evidence, not per-material facts. Existing converter blobs `694ed9c4374e7ff0a53b295535f26d8e72d5f2e3` (`convert_maps.py`) and `0693cac935b7f53fc476d2e3b60b3badb5aced61` (`convert_source_rendering.py`) already produce material export settings. They are retained unchanged; this reader does not duplicate or execute them.

## What the fields mean

All 17 material configurations match except their names and the optional empty `m_BuildTextureStacks` field. The fact rows retain the source-saved structure rather than silently discarding unused-looking fields.

- **Saved values:** both `_MainTex` and `_AlphaTex` contain `{fileID:0}`, scale `(1,1)`, offset `(0,0)`. `_Color`, `_Flip`, `_RendererColor` are white; `PixelSnap` and `_EnableExternalAlpha` are zero. Queue is explicitly saved as 3000. `ETC1_EXTERNAL_ALPHA` is a saved keyword.
- **Shader default literals:** `_MainTex` declares `"white"`; `_Color` declares `(1,1,1,1)`. A saved null pointer, this default literal, and an actual runtime texture binding are three different facts.
- **Explicit shader state:** transparent Queue/RenderType tags, IgnoreProjector True, SrcAlpha/OneMinusSrcAlpha blending, Cull Off, Lighting Off, ZWrite Off; one unnamed pass.
- **Unspecified state:** ZTest, BlendOp, ColorMask, stencil, offset, LightMode, shader target and fallback are not declared. No engine defaults are substituted.
- **Literal program:** POSITION and TEXCOORD0 input only; vertex calls `UnityObjectToClipPos` and `TRANSFORM_TEX`; fragment returns `tex2D(_MainTex,i.uv)*_Color`. No explicit COLOR input, alpha clip, or keyword variant pragma appears.
- **No explicit text consumer:** `_AlphaTex`, `PixelSnap`, `_EnableExternalAlpha`, `_Flip`, `_RendererColor`, and the saved keyword lack a corresponding explicit consumer/variant declaration in this source text. This does not establish that no engine or runtime mechanism can affect them.

The pinned 17 materials are used by exactly 20 source SpriteRenderer draw IDs. Those serialized renderer colors are all white and flips are all zero. **These 20 authored white/unflipped draws do not prove generic renderer behavior.** No PropertyBlock-named field occurs in their serialized blocks; runtime property blocks, engine bindings, scripts, and later mutations remain unproven.

Three exported sprite texture identities are retained separately:

- `8ee1bba4b86565c4b993343b43eb062e` — 18 flag draws.
- `57c6ce70f909a2045bcfe940c3006527` — one tree draw.
- `f273251e293fa234fbbde6e6349be19d` — one weapon-rack draw.

These are exact references in the pinned exported mesh records, not proven runtime `_MainTex` assignments. Existing exported UV transforms use converter coordinates (`offsetY = 1-scaleY-sourceOffsetY`); they are not relabeled as literal saved offsets.

`UnityCG.cginc` is not among the supplemental bytes. No replacement is fetched or expanded. Shader-name matching, recovered text, and source identity do not prove equivalence to the original compiled shader. Geometry, pixels, color-space behavior, precision, GPU execution, engine defaults, and generic renderer semantics remain outside scope. All closure, equivalence, render-ready and runtime-activation booleans remain false.

## Query contract

Python 3.9+ and standard library suffice to query. The API is `MaterialSourceFacts(config_root).query(key)`, where `key` is the exact Unity revision, a colon, and a lowercase 32-hex material GUID. Results are detached copies.

```sh
python tools/source-material-contract/query_configuration.py --config-root config --summary
python tools/source-material-contract/query_configuration.py --config-root config \
  --key 10997606fbcb870f23762487239e6a5fa9f7db72:0b12f9a1aac6dde4cafd6f5166fc07e4
```

Statuses are `VerifiedPinnedSourceFacts`, `UnknownMaterialInPinnedScope`, or `MaterialCatalogUnavailable`. Only absence of the whole `source-material-contract` configuration directory is optional. Partial installs, dangling bundle symlinks, missing files, changed bytes, malformed input keys or unsupported source shapes fail closed. Unknown materials receive no guessed defaults or fallback material.

## Re-derive and test offline

Derivation additionally uses the existing PyYAML dependency, through `SafeLoader` with duplicate-key, alias, explicit-tag and directive rejection. It never imports original game, Unity, converter or Lua code.

Provide caller-owned local variables:

- `UNITY_ROOT`: materialize all 43 source paths recorded in `map134-inputs.v1.json.gz` and the pinned scene below this directory. No source-path symlink may escape the root. Existing cache aliases must be copied as exact bytes into a caller-owned fixture root; the reader does not follow escaping aliases.
- `RENDERING`: the exact pinned `rendering.json.gz` file, obtained through the project's existing source recovery process.

```sh
python tools/source-material-contract/derive_catalog.py --config-root config \
  --source-root "$UNITY_ROOT" --rendering "$RENDERING" --output map134-rederived.v1.json.gz
sha256sum map134-rederived.v1.json.gz
MATERIAL_CONTRACT_SOURCE_ROOT="$UNITY_ROOT" MATERIAL_CONTRACT_RENDERING="$RENDERING" \
  python -m unittest discover -s tools/source-material-contract -p test_material_contract.py -v
```

The output is created exclusively: an existing output is not overwritten. Expected rederived SHA256 is the fact-catalog pin above. Derivation verifies byte count, SHA256 and Git blob identity for all 43 supplemental files, the source scene and the rendering snapshot, then checks GUID links, exact material/shader shapes, draw membership and exported texture references. No source file is written.

Budgets: source scene 64 MiB; rendering compressed 2 MiB / decoded 32 MiB; supplemental files 8 KiB; material/shader parsers 4 KiB; configuration compressed 128 KiB / decoded 512 KiB. JSON duplicate keys and non-finite numbers, including exponent overflow, are rejected.

The full local validation runs 37 tests with zero skips, including byte-identical rederivation. Without either fixture variable, eight source tests skip; that is not a full pass. Supplying only one variable or an invalid explicit fixture path fails, rather than skipping. Tests include missing/partial catalog, tampered inputs/output, wrong keys, detached results, duplicate keys, syntax changes, budgets, path escape and the saved/default/runtime distinction. No game, Host, importer, shader, renderer or GPU tests are claimed.

New artifact paths and exact raw-byte pins are recorded in the accompanying publication manifest. Apply parent-managed `-text` protection atomically to RAW-pinned paths; this overlay does not edit shared Git attributes or publish itself.
