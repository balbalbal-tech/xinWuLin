# GLES instance-uniform exhaustion and source-preserving repair

## Reproduced failure

The actual cloud-desktop native-client run `native-20261003-071032` used OpenGL 4.5 / Godot Compatibility on Mesa llvmpipe. `client.log:21` first reported that shader instance variables exceeded the hardware-supported maximum of 4096. The launcher rejected the run because of renderer errors despite its 179 gameplay/model/input assertions. Those assertions are not visual acceptance.

The captured `native-world-04-original-starter-world.png` and `native-world-npc-24849-npc_10045.png` were inspected. Both contain large missing ground/scenery regions, with the latter almost entirely clear-color behind actors and UI. This was a production renderer failure, not an intended source floor gap.

The first map contains 6,062 draw instances. `SourceMaterials` previously declared `instance uniform vec4 source_tint`, and `MapLoader` called `SetInstanceShaderParameter` on every draw, thereby consuming the renderer's global instance-variable buffer. `SourceRenderOrder` was not the allocator: it uses `SortingOffset`, not a shader instance uniform.

## Repair

- `source_tint` is now an ordinary ShaderMaterial uniform
- Materials are shared by the exact tuple `(source texture, source material, renderer Color)`; Color is not quantized or packed into an approximate string key
- Mesh/material variants carry the same tint key through every animated sprite frame
- The original material tint, vertex colors, use-vertex-color switch, UV transform, source texture, blend mode, alpha cut and ZWrite mode remain unchanged
- Actors retain the existing SourceMaterials.Create API; absent renderer tint defaults to white
- No per-instance shader parameter call remains in the map renderer, and no shader instance-variable declaration remains in the source material
- `SourceRenderOrder.Track` and its layer/order/queue/worldZ comparator, feet-root behavior and SortingOffset ranking remain unchanged. Rank is not encoded into vertex geometry or a uniform
- No source draws, vertices, tiles, textures or animations are discarded, and no project buffer limit is increased

All 29 source renderer payloads still contain 126,090 draws. 10001 retains 6,062 draws, 2,700 mesh/material variants and 1,394 distinct shared materials; 10025 retains 6,965 draws and 887 shared materials. Source 10037 has two distinct renderer tints, which remain distinct material keys. This is bounded sharing by actual content, not one material allocation per scene draw.

## Verification gates

Completed before actual renderer execution:

- Three Python source-rendering contract tests across all 29 maps, including complete geometry/count checks and the ordinary-uniform/tint-cache/animation-key contract
- Isolated production renderer build: zero warnings and errors
- Dedicated capacity probe build: zero warnings and errors
- `git diff --check`

`client/QA/run_source_renderer_capacity_probe.sh --prepare-only` builds without starting Godot. The normal mode must run from the real desktop terminal; it refuses a missing display and the probe refuses a headless or non-Compatibility renderer. Its tiny script import happens before source assets are linked, avoiding a global resource import.

The actual test creates 4,225 simultaneously visible quads using the production source material and sorting registration. It samples pixels from indices 0, 64, 2048, 4095, 4096 and 4224 to verify tint on both sides of the former capacity boundary. It then loads all original draws in 10001 → 10025 → 10001, capturing rendered framebuffers and releasing each map with frame yields before the next allocation. The launcher rejects any engine ERROR or missing completion marker even if assertions happened to pass.

Actual GLES run completed on 2026-10-03, output `renderer-capacity-20261003-071836`: **35 checks passed, exit code 0, zero engine ERROR lines**, using `gl_compatibility`, llvmpipe LLVM 19.1.7, OpenGL 4.5 / Mesa 25.0.7. All 4,225 visible quads rendered; sampled tints at and beyond indices 4095/4096 passed. Complete map draw counts remained 6,062 → 6,965 → 6,062 across the three sequential loads. The 1180×812 framebuffers contained 21,718 / 7,553 / 21,718 distinct sampled colors respectively.

The current production input hashes were checked against the actual run after completion: MapLoader, SourceMaterials, unchanged SourceRenderOrder and the capacity probe all matched. No code was changed after that run. The actual source-map and capacity screenshots were visually inspected: the color grid had no missing area, 10001 showed continuous ground with original railing/flag/tree/scenery, and 10025 showed continuous stone ground at its sampled camp view.

Tracked evidence is in [probe-results/renderer-capacity-20261003](probe-results/renderer-capacity-20261003/): the unmodified original `result.json`, full short renderer output as `renderer.txt`, exact production/evidence hashes, the 4,225-instance PNG and two original map PNGs. The third map's counts and lifetime checks are in the result/log; a duplicate screenshot is not needed for this small evidence set.

The probe checks capacity, tint pixels, complete draw counts and resource lifetime; it is not a full source-screenshot equivalence test, and it does not substitute for the separate real TCP game/UI/actor acceptance rerun. The earlier failed 179-assertion native run remains failed.
