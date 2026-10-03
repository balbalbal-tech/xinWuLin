# Preserve original actor texture wrapping

## Actual defect, not a logic-test pass

The real rendered native client run `native-20261003-073950` completed 204 logical checks with zero engine ERROR lines. Its three NPC screenshots were nevertheless visually wrong: body textures had collapsed into edge-color silhouettes while the player remained detailed. The screenshots for NPC 24849/model10045, 24834/model10069 and 24883/model10084 were inspected. That run is not complete NPC visual acceptance.

SourceMaterials imposed `repeat_disable` on every texture. The affected original NPC UVs exceed [0,1] (and model10069 also has negative U), so clamping read the texture's boundary instead of its repeated interior. The player UVs did not expose that particular defect. No PNG repaint, UV normalization or mesh replacement is needed or performed.

## Exact original source

Source pin: `10997606fbcb870f23762487239e6a5fa9f7db72`.

- Model npc10045 uses `Assets/Material/npc_10040.mat`, `_MainTex` GUID `0e1d351610c7ec644ab56cac2cbca6d8`, resolving to `Assets/Texture2D/npc_10040.png`
- Model npc10069 uses `Assets/Material/npc_10069.mat`, texture GUID `3f2cdc7d41a5cee4fa400cac16b7a92f`, resolving to `npc_10069.png`
- Model npc10084 uses `Assets/Material/npc_10084_0.mat`, texture GUID `ace35ebbaaa2ad94182ae005c761f67b`, resolving to `npc_10084_0.png`
- Model npc10040 uses `npc_10040_0.mat`/`npc_10040_0.png`; its PNG bytes equal npc10040's other texture variant

Each original texture `.png.meta:39–41` has `wrapU: 0`, `wrapV: 0`, `wrapW: 0`, Unity Repeat ([official Unity TextureWrapMode enum](https://github.com/Unity-Technologies/UnityCsReference/blob/master/Runtime/Export/Graphics/GraphicsEnums.cs)). A read-only census of all **1,576 distinct character texture files referenced by the model manifest** found the same triple for every file, with no missing meta and no U/V mismatch. This evidence supports a bool repeat flag for the current assets; it is not a general assertion that every future texture uses repeat. The tested source shader is `Assets/Shader/Unlit_AlphaShader.shader`, GUID `2b1303af94f41064ea580a9919128ae8`: material UV transform followed by `tex2D`, without a clamp/frac rewrite.

The converted glTF files **explicitly** contain `wrapS:10497, wrapT:10497`. The initial suspicion that they merely depended on the glTF default was corrected by reading the actual files. 10497 is REPEAT; the format also defines this as the default when omitted: [Khronos glTF 2.0 sampler specification](https://registry.khronos.org/glTF/specs/2.0/glTF-2.0.html#_sampler_wraps). The original PNG and converted PNG SHA-256 values match. Exact source paths, meta hashes, PNG hashes, UV bounds and sampler records are in [source-sampler-metadata.json](probe-results/source-sampler-metadata.json).

## Narrow runtime repair

`SourceMaterials.Create(..., bool textureRepeat=false)` now includes wrapping in its shader cache key and uses `repeat_enable` only when requested. The parent-owned ActorView adapter passes `textureRepeat: source.TextureRepeat` from the actual imported StandardMaterial3D. Godot documents that flag as enabling texture repetition beyond its boundaries: [BaseMaterial3D.texture_repeat](https://docs.godotengine.org/en/4.6/classes/class_basematerial3d.html#class-basematerial3d-property-texture-repeat).

The default and map JSON overload remain clamp. Source tint, alpha cut, straight-alpha blending, ZWrite, filtering and ordinary (not instance) uniforms are unchanged. Negative/out-of-range UVs remain byte-for-byte original. No character asset or original source file is modified. Mixed U/V wrapping or mirror modes would need explicit richer metadata if introduced in future assets; none exists in the current character census.

## Verification

- Three Python contract tests pass: actual source PNG/meta and explicit glTF sampler identity, out-of-range original UVs, complete 1,576-texture census, and production shader cache/wrap/default/alpha/tint contract
- Isolated production renderer and dedicated sampler probe builds pass with zero warnings/errors
- `client/QA/run_source_sampler_probe.sh --prepare-only` builds without starting Godot; normal mode requires the actual desktop display and gl_compatibility renderer
- The real-renderer probe compares 12 framebuffer samples: repeat versus clamp with UVs below zero and above one. It also loads the three actual original NPC glTFs through SourceModelLoader, checks each imported `TextureRepeat` flag and verifies it reaches the replacement shader

The actual cloud-desktop run `source-sampler-20261003-075024` completed **36 checks, 12 framebuffer pixel cases and all 3 original model importer inspections**, exit code 0 and zero engine ERROR lines. It used `gl_compatibility` on llvmpipe LLVM 19.1.7, OpenGL 4.5 / Mesa 25.0.7. Each original imported material reported TextureRepeat=true, and each replacement selected the repeat shader.

The actual source shader/helper/probe hashes were rechecked against the working tree after completion and match. The 12-color framebuffer was visually inspected: upper repeat and lower clamp rows differ exactly in the out-of-range cases and match for equivalent samples. No production code was changed after that execution.

Tracked original output is in [source-sampler-20261003](probe-results/source-sampler-20261003/): `result.json`, complete short renderer output as `renderer.txt`, original `repeat-top-clamp-bottom.png`, and production/evidence SHA-256 list. ActorView's one-line consumption of `source.TextureRepeat` is owned by the integration stage.

A successful sampler probe is not a substitute for full actor screenshots in the actual TCP client; the 204-check run with incorrect NPC pixels remains visually unaccepted until that integration rerun.
