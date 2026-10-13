# Original2360 Hit renderer candidate

This candidate adds the original sfx_ks_hit's four live renderer layers on an already confirmed defender. It never reads server HP, chooses a victim, changes skill timing, or creates a replacement actor. The main adapter owns cast/target generations and the 500ms action/impact boundary.

## Public integration

- `WubuHitSourceData.Load()` loads `SkillVisual/Wubu/Source/wubu-hit-source.json` by filename. `Parse(byte[])` is pure and can be host-tested with `UnitySourceCurve` and `WubuHitTimeline`.
- Add `WubuHitEffect` to an existing live tree, then `Initialize(data, target, owner, seed)`. Advance only via `Advance(owner, delta)`. Stop via `Retire(owner)`.
- `Finished`, `Age`, `AllocatedParticleCount`, `VisibleCount`, `Diagnostic` and internal samples/displays/material/socket inspection support actual native assertions.
- Exact Wenshu target validation is reused for monster10019 and original rabbit10025, raw `$hit/1`, without anchor compensation. Initialization resets that socket and effect world rotation. Subsequent local simulation follows its actual transform. Same-instance death does not cancel the 1.5s effect. Detach, ancestor replacement, socket replacement, target identity/parent replacement, or stale owner retire/reject the effect.

## Original data retained

Four live layers, all delay0, nonloop, duration0.2, rate10, source local simulation0 and local scaling1:

1. Gsphere: original170-vertex/864-index GeoSphere mesh; capacity10, lifetime.4, speed0, mesh/local alignment, startSize(.0045,.0045,.004), startX rotation-.5235988, size curve, UV animation, sorting2.
2. flash01: billboard/view, capacity1, lifetime.2, speed0, scale4.23, startSize(65.8,46.6,1), size curve multiplier.006, sorting1.
3. flash02: billboard/view, capacity1, lifetime.5, speed0, scale5.9212, startSize(71.4,38.84,1), size curve multiplier.009, sorting1.
4. sparks: stretched billboard/view, capacity20, lifetime.2, speed2, source Sphere radius.22/thickness1, burst10 at0, startSize random [.012,.03156], lengthScale-14, velocity/cameraVelocity scale0, sorting1.

Source shaders and all four material/texture pairs are preserved in the profile. Shader GUID90273... is Unlit/Transparent: straight alpha, Cull Off, ZWrite Off, texture times material `_Color` only. It does not consume particle COLOR. Therefore stored start colors and ColorModules do not tint/fade pixels, despite being enabled in the prefab. `add` filenames and stale saved blend/lighting/dissolve properties do not change the actual shader.

Material ST is identity except spark `(-1,-1,0,0)`. All material tints are white, including the shader default when absent. Original full raw particle/renderer/transforms remain in profile; original signed/out-of-range mesh UVs are not clamped. Trail modules are disabled, so slot1 never becomes an extra draw.

Gsphere UV uses Grid4x3, Lifetime, SingleRow, custom row0, cycles1, startFrame0. The original three-key Hermite curve and .9999 multiplier are retained. Saved fps6 is inactive. Disabled size separate-axis curves are retained only as provenance.

## Explicit NEW compatibility choices

- Three enabled Sprite-shaped emitters have null Sprite references. Their authorized fallback is the emitter origin. No Sprite is invented, and their irrelevant serialized radius1 is never used as a sphere/disk.
- Rate events begin at `1/rate`, strictly exclude duration's right endpoint, expire before capacity admission, and retain living particles when full. This yields14 bounded particle slots: first three layers one request each at.1, sparks ten at0 plus one at.1. Source capacities10/1/1/20 are preserved and validated, but no unused 32-slot pool is required. Maximum particle delta60, root lifetime1.5; final living flash ends.6.
- Source random seeds are auto-seeded. A caller-provided explicit seed and hash-defined uniform sphere-volume sampler provide deterministic source-bounded spark positions, directions and size. This is not Unity native PRNG parity.
- Camera View alignment uses camera-plane XY for flash quads. Spark local velocity is projected onto that plane to obtain its long axis; camera-up is the finite degenerate fallback. Absolute lengthScale controls the magnitude; its negative sign explicitly flips V. No speed-based extension is added because source velocityScale0. This is a defined signed-stretch compatibility behavior, not native Unity raster equivalence.
- Billboard maxParticleSize.5 is implemented as a uniform aspect-preserving scale such that each complete quad edge is at most half the viewport's shorter pixel dimension. Mesh particles are not screen-clamped. Missing/current-camera-behind billboards are hidden safely.
- UV single-row indexing uses `floor(frameCurve*tilesX)` bounded to the row's four columns. NEW raster convention: source row0 is the top image row. Sheet transform precedes source material ST and the established Unity-to-Godot V conversion. Spark signed stretch flips its long-axis UV before material ST.
- Bilinear generated-mip texture sampling and general Z-X-Y particle rotation reuse existing compatibility machinery; pixel-identical Unity importer/render output is not claimed.

## Ownership and scope

Every live sample is evaluated from absolute source age. `moveWithTransform0` is Local, so emitter/socket movement and rotation affect current particles; no world-frozen birth positions are used. Quads are renderer primitives required for the source Billboard/Stretch modes, not replacement Sprite emission geometry.

This mapping is confirmed by [Unity2021.3 InitialModuleUI](https://raw.githubusercontent.com/Unity-Technologies/UnityCsReference/2021.3/Modules/ParticleSystemEditor/ParticleSystemModules/InitialModuleUI.cs): the `moveWithTransform` serialized property is the Simulation Space popup, whose entries are Local, World, Custom in that order. This also resolves the initially ambiguous field name; it is not a boolean meaning "false means world".

Source mesh conversion flips Z and triangle winding, retaining original UVs. Runtime checks filename, structure, known module modes, finite values, finite resource bounds and real PNG decoding. Hashes and source sizes are offline QA provenance only, never runtime admission gates.

Source construction is reproducible with candidate `tools/build_hit_profile.py`; it reads the original audit inputs and only writes this candidate Source directory. Native/host tests and screenshot evidence are owned by the integrated QA task. No SDK, dev checkout, Git or Library changes are made by this renderer work.
