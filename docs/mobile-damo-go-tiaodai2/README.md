# Damo Go recovered materials: four exact source layers

## Dependency and scope

This is an independent **next-batch overlay on the still-unpublished menu25 round6 pending30**. It depends on that batch's actual195 TargetPosition preservation, Damo receipt hook, first-layer source profile/mesh, and lifecycle. It is not directly applicable to or usable on official main before those dependencies are integrated. The pending30 checkout is unchanged by this lane.

Damo Go now restores **4 of 6** original visible layers: existing tiaodai (two mesh particles), tiaodai2 (one), hexin1 (one delayed) and hexin2 (one delayed). qiquan and qiquan2 remain absent because their exported mesh GUIDs are invalid. This remains bounded to the existing admitted menu25 level1/source31/display11038 root, not all original dynamic Lua cast selections. It does not restore complete Damo VFX, Zhanmo's unsuffixed address, or Ranmu208. It does not change damage, packet validity/layout, server timing, authority, Ready, animation, audio, or Hurt176.

Small DamoGoEffect initialization/apply/integrity/release hooks add the three recovered layers. All helpers use the same existing actual195-captured world root and observation clock. tiaodai2 reuses the exact first-layer mesh/transform; hexin layers each use their own exact mesh, fixed transform and original size curves. Both owner and observer paths therefore inherit the already-tested receipt path; no new packet interpretation or actor fallback is introduced.

## Exact source parameters

The original prefab is `Assets/AssetUse/Effect/sfx_sl_skr1006_sf.prefab` at `balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`, Git blob `9b7dbd15ff9c42e458efc530469c7b9c6e7aa24d`.

The second layer is GameObject1303401524635136, Transform4409245609236273, ParticleSystem198415670349205086, Renderer199838204105785228.

- Burst time0, count1, maxNumParticles1, no emission rate, start delay, start speed, gravity, random rotation or looping.
- Lifetime0.28f, size(0.5,0.5,0.46), position(0,0.1,0), quaternion(0.002026337,-0.2641565,-0.94777954,0.17869328).
- World simulation; local velocity(0,0,3.5), local angular velocityZ-6.283185f, local mesh alignment. These exact values match the first-layer profile, checked by the exporter and runtime profile validator before reuse.
- Shape, Size-over-life and Trail modules are disabled. Dormant serialized settings do not affect the new particle. Second renderer slot is the disabled trail material, not a duplicate mesh draw.
- Mesh GUIDcb61a7a22ce7dc34fa71dc487b0c5762 is the exact existing `Assets/Mesh/对象002_0.asset`, blob `f8cf110f0a26f7cb9bc8ce33517b6b929c629e70`,72 vertices/180 indices. No new mesh or UVs are generated.
- Authored sortingOrder2 is overridden for all child renderers by original SpellEffect.OnSfxLoadFinish to modle/order0. Keep the existing compositor layer8/order0, not an invented layer offset.

The exact Unlit/Transparent shader ignores particle startColor and ColorModule. Texture alpha is used without adding an opacity curve, color tint or fade. The existing source-compatible shader defaults `_Color` to white, uses SrcAlpha/OneMinusSrcAlpha, Cull Off and ZWrite Off.

## Newly recovered exact resources

All resource paths are in the above jianxia2 commit:

- `Assets/Material/fx_smoke_40_1_0.mat.meta`, Git blob `2f3eb677af06bbea8dc0536c7ac8823b2ce59866`, GUID `17b69659ae1d704408a37d16a7966c5c`.
- `Assets/Material/fx_smoke_40_1_0.mat`, Git blob `f9324b3c44b853fb939adce16b615cb28f1f85bc`.
- `Assets/Texture2D/fx_smoke_40_1.png.meta`, Git blob `8bc8716915a96679d6c71e7b56e4771b0240e14c`, GUID `cc90c4c3eb0eae8468d4389d50795f97`.
- `Assets/Texture2D/fx_smoke_40_1.png`, Git blob `b08e6de65cf9b2a3111d1426462cc2b59f6bfd29`, 26,219 bytes,256x256 RGBA. Shipped PNG SHA256 `6a1a10d3a98fad55655b90d42f731a4a3b53e836c628cdd4c0a96fa34f34fb49`, byte-identical to source.
- `Assets/Shader/UnlitTransparent.shader`, Git blob `9e010fc06967e2a399f2496d11df9a272ccca200`, and meta `cbe0ff5482f95748f1f0c9abeb968cc3e28dd627`, GUID `90273b91ae034497a243136ba05af062`.

Material has MainTex scale(1,1), offset(0,0), no floats/colors. Texture importer has sRGB, mipmaps and alpha-transparency enabled; filter1, wrap0. As before, Godot generated mipmaps/filtering, equal-key transparent ordering and deterministic observation stepping are compatibility behavior, not claimed Unity pixel parity.

## Original hexin1 and hexin2

The same exact prefab contains hexin1 GameObject1517579241313440 and hexin2 GameObject1599440528691556. Both emit one particle after their own source startDelay, with no looping, rate emission, velocity, rotation, shape, gravity or active random behavior. Their only active geometric animation is a separate-axis SizeModule with two unweighted cubic Hermite keys per axis. Source endpoint values and in/out slopes are retained, not reduced to a guessed scale/fade.

- hexin1: delay0.4f, lifetime0.3f, position(0,0.069,-0.053), initial size(1,1,3).
- hexin2: delay0.35f, lifetime0.65f, position(0,0.065,-0.061), initial size(0.8,0.8,1.5).
- Both emitter quaternions are(-0.258819,0,0,0.9659259) before coordinate reflection, fixed through life. The world root remains actual195's position with identity rotation.
- Mesh1 `Assets/Mesh/FBX_Cylinder_601_1.asset`, GUID505ce12f655195b4daaee035feb52bfa, blob `e8aaa3b164bae659fa3b686d4e9da5b970b8b145`:114 vertices/540 indices, stride52 with Color32 at40 and UV at44. Color32 is retained in provenance but not consumed by the original shader.
- Mesh2 `Assets/Mesh/FBX_Cylinder_06.asset`, GUIDb8c8e576162b9c74c995dafc9bc11e23, blob `4a92efc0390531449d3aeaf2a925bc3a936a5144`:231 vertices/1200 indices, stride48 with UV at40.
- Material `Assets/Material/光束01_1_4.mat`, GUIDe7b4a3b25ab55e340ac6cce51dabe5d2, blob `b7dd38d535f33482cf1b0abd017e4012914ea39b`; meta blob `77fd3e7d0d1108002141242aa92d667c3d90b77c`.
- Its actual texture is **光束01_1_6.png**, not a same-name assumption. `Assets/Texture2D/光束01_1_6.png`, GUIDb07238a573ff4544eb6721dec3ad8836, blob `8da4ab2b30b3277715279786563804fb67d1d7f9`; meta `de0ab73a88bd28d6fe42bb7205ec72b4f0cf27c0`.128x128 RGBA; shipped PNG SHA256 `715b7ce27f1bdb1fb0eac7d249fe09809831e90c8498e75409e4b85e114b67eb`.
- Material MainTex scale(2,1), offset(0,0): U repeats twice in the same exact Unlit/Transparent shader. Particle startColor/alpha and ColorModule gradients are not multiplied into this shader.

Visibility is half-open at each exact source-float delay/lifetime boundary. NEW observation-clock implementation converts those floats to double for accumulation, then samples the original curves at normalized particle age. This is not claimed to reproduce Unity's frame scheduling or pixel output bit-for-bit. Normal197 does not suppress these already-confirmed future delayed emissions. Root retirement still occurs at1.5f.

## Lifecycle and failure behavior

One shared EffectInstance root remains alive for1.5f. The three immediate tiaodai particles become invisible at exact0.28f; the two hexin particles use their own original delay/lifetime windows. Normal197 preserves the existing confirmed tail, while matching-owner cancellation, caster removal and scope retirement release all three materials/textures, the shared shader, three meshes and all particle references. Newer casts do not revoke an older confirmed tail. Missing/zero/sentinel handling is unchanged.

Both added profiles have bounded reads and strict identity/motion/mesh/curve checks. Missing/invalid added assets fail the entire effect closed in the existing initialization catch and release already-created layers; no generic smoke, texture alias, opacity approximation or replacement art is substituted. Asset hashes are enforced by offline extraction/tests; runtime loading uses the same bounded original asset path convention as the existing first layer.

## Reproduction and tests

`tools/export_damo_go_tiaodai2.py ORIGINAL_DIRECTORY RECOVERED_MATERIAL_DIRECTORY EXISTING_TIAODAI_PROFILE OUTPUT --check` verifies eight exact source blob identities, the unchanged first-layer profile SHA, all enabled module assumptions, same mesh/motion, and exact derived profile bytes. Original source files are evidence inputs; do not fabricate replacements.

Derived profile SHA256: `81bc2b279554d5a21c62b909ca5856ef741afe4678bed42850dd495dffb21dd6`.

- Pure MobileDamoGoSource: **PASS62**. Retains the existing23 position/reflection/owner/clock checks, adds21 exact tiaodai2 profile/PNG/mutation checks and18 hexin mesh/curve/delay/lifetime/texture checks.
- Both pinned-source exporters pass `--check`; the generated profiles and two shipped PNGs retain their recorded SHA256 identities.
- Serialized complete client build: **PASS, 0 warnings, 0 errors**, 1:35.28 for the final QA correction. An earlier unchanged production build also passed in1:40.09. Initial default multi-node restore/project-walk attempts did not reach compilation and are retained as infrastructure failures, not counted as successful builds.
- Headless DamoGoReceiptProbe: **PASS39**. Covers three immediate particles, two independently delayed original meshes, three materials, exact texture UV scale, independent Hermite samples, owner/observer receipts, frozen world position, normal197 tail, cancellation, retirement, removed-particle integrity and joint cleanup. This is native object/lifecycle evidence, not a pixel-rendering or live-network claim.
- Four deliberately damaged added-source fixtures each pass **4 checks**. They assert the exact injected file, the AssetFile-wrapped JSON parsing or PNG-header validation failure category, rejection without fallback, cleared particle/material references and inability to resume. All four original files are restored byte-for-byte after each fixture. The PNG case tests header validation, not a decoder failure. The first run exposed a QA-only missing `InvalidDataException` catch; its failure log is preserved. The final catch is narrow and checks the inner error, rather than treating any thrown exception as success.
- The final main native run has an intermittent exit-time ObjectDB warning. A verbose reproduction identifies only OggPacketSequence/AudioStream*OggVorbis instances, not Damo mesh, shader, texture or node objects. The earlier main run and all four source-failure fixtures have no such warning. Existing audio shutdown/managed-GC timing is outside this patch; this batch does not claim a warning-free main probe. The separate audio ownership audit has supporting test-only-GC evidence, not a guarantee of automatic-GC timing.
- No display setup, Unity pixel parity, complete six-layer effect, live network, Host, Store, damage, Git, upload or GS binary execution is claimed.

This addendum supersedes the earlier tiaodai document's unresolved-material statements for tiaodai2, hexin1 and hexin2. qiquan/qiquan2 still reference invalid deadbeef meshes. Never use recovered textures or neighboring meshes to stand in for those two layers.
