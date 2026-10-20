# Damo actual195 Go: original tiaodai only (1 of 6)

## Scope and behavior

This is a deliberately partial restoration for the admitted menu25 Damo / display11038 / source31 root. It adds the source `tiaodai` mesh layer, not the complete Damo Go effect. The other five visible source layers remain absent. It does not add damage, a missile, a hit, a server stage, a local CastPoint, or an animation replay. Existing Ready, animation, audio and actual176 behavior are unchanged.

Both owner and public-observer receipts now preserve nullable `TargetPosition` from validated actual193/194/195 and 197 packets. The wire layout is unchanged. Hurt176 and observer authorization seeds remain positionless. Both existing views forward the value, and only a sequence-admitted Damo actual195 consumes it. There is no current-actor, target-snapshot, ground-height or socket fallback.

Source positioning is not character-following despite the descriptor's `true`: casterType0 plus a missing target name selects SpellEffect's world-position branch, which explicitly passes `isFollow:false`. The root uses the captured actual195 position reflected from Unity `(x,y,z)` to Godot `(x,y,-z)` and identity world rotation. Missing nullable data fails closed. An explicitly transmitted zero stays present in the receipt, but this particular source branch suppresses approximately zero vectors and X >= 2.1474836E+09f. These are source visual semantics, not new packet-validity restrictions.

The original burst emits two identical mesh particles at time0, has no random/shape/rate/start-speed, local velocity `(0,0,3.5)`, angular velocity Z `-6.283185f`, 3D size `(0.5,0.5,0.46)`, world simulation, local mesh alignment and particle lifetime `0.28f`. The root's EffectInstance lifetime is `1.5f`. Source floats remain floats, rather than decimal-double replacements. Normal197 preserves the already-confirmed tail; exact-owner cancellation, caster retirement and scope retirement remove it. A newer cast cannot cancel an older owned tail accidentally. At most eight tails are admitted, a NEW defensive budget.

The recovered shader is Unlit/Transparent with SrcAlpha/OneMinusSrcAlpha, Cull Off and ZWrite Off. It consumes only mesh UV and uniform `_Color` (default white), not the ParticleSystem startColor or ColorModule. Its second renderer material slot is the disabled trail material, not another particle draw. The Godot adapter reuses the existing Weituo mesh/shader conversion, including UV reflection and generated mipmaps. Godot filtering, mip generation, deterministic observation-clock stepping and the existing transparent-sort compositor are NEW compatibility behavior, not Unity pixel parity. OnSfxLoadFinish's `modle`/order0 override maps to the existing compositor layer8/order0, rather than the prefab's authored layer0/order1.

## Reproducible source identity

- Tables: balbalbal-tech/xinWuLin commit `bab31f21e19f84fff887ca24a2725df02c8ebb85`, `server/data/unity_skills.json`, Git blob `0dd5cde58559f31d53077998bb5fbb8b4c1670a0`, 4,165,000 bytes, SHA256 `a155c0c712e12da40d23957fc6f25ee34e043792e04702dcb2302c3a9f905d9e`. Row native.spellID11038 has exactly one exported cast row11038, casterType0 and `sfxGo="sfx_sl_skr1006_sf|true"`. This restoration is for the current fixed level1/subskill0 root, not a claim that every original dynamic Lua path was executed or recovered.
- Original code: balbalbal-tech/jian2Code commit `28a9d045635b830e32b03ef55364de13c1c4f6d8`. ParserCache.cs blob `c60c8d0940d1292bcb67be0a78e2e088f58f5120` supplies the null targetName/default noRotation. SpellExhibitionMgr.PlaySfx chooses the casterType0 path and forwards mTgtEffPos. SpellEffect.SetEffect selects the world branch and explicitly disables follow; OnSfxLoadFinish supplies world identity and sorting override. EffectInstance.cs blob `661c5ab5437b1c9e7a0ebbf80582bdc1c22304ff` confirms its OnEnable lifetime. No binary was read or run.
- Art: balbalbal-tech/jianxia2 commit `10997606fbcb870f23762487239e6a5fa9f7db72`.
  - sfx_sl_skr1006_sf.prefab blob `9b7dbd15ff9c42e458efc530469c7b9c6e7aa24d`, 371,832 bytes; tiaodai GameObject1396980283526611, transform4530717057261337, renderer199414728567519957.
  - Assets/Mesh/对象002_0.asset blob `f8cf110f0a26f7cb9bc8ce33517b6b929c629e70`, GUID `cb61a7a22ce7dc34fa71dc487b0c5762`, 72 vertices/180 indices.
  - Assets/Material/达摩武经A_0.mat blob `2857e6ec177fe337011a9ea9b330d0954919365b`, GUID `6fbc3b605179c6843ae96c4c89dd8589`.
  - Assets/Shader/UnlitTransparent.shader blob `9e010fc06967e2a399f2496d11df9a272ccca200`, GUID `90273b91ae034497a243136ba05af062`.
  - Assets/Texture2D/达摩武经A_0.png blob `13e554e3ae2f4bf810a0e3323a46ac5504fc4854`, GUID `932fd79cecee4d04883b7dd3a76a50f1`, 7,121 bytes, SHA256 `742ce4851cb230858a610a57f5089d963653a6ff190a0af24e5f65b2dfa4885f`. The shipped PNG is byte-identical.
- Derived profile SHA256 `7510a23fa743d9c8bb96a5cd928fd74071d9ab1de795a485ca020e65501870b0`. `tools/export_damo_go_tiaodai.py ORIGINAL_DIRECTORY UNITY_SKILLS_JSON OUTPUT --check` verifies all pinned original blobs, supported module assumptions and exact derived bytes. It neither resamples the mesh nor fabricates art.

## Remaining gaps, explicitly not substituted

- tiaodai2: the real cb61 mesh is recovered; material GUID `17b69659ae1d704408a37d16a7966c5c` is unresolved.
- hexin1: real mesh GUID `505ce12f655195b4daaee035feb52bfa` is recovered as FBX_Cylinder_601_1.asset (blob `e8aaa3b164bae659fa3b686d4e9da5b970b8b145`); material `e7b4a3b25ab55e340ac6cce51dabe5d2` is unresolved.
- hexin2: real mesh GUID `b8c8e576162b9c74c995dafc9bc11e23` is recovered as FBX_Cylinder_06.asset (blob `4a92efc0390531449d3aeaf2a925bc3a936a5144`); the same e7b4 material is unresolved.
- qiquan and qiquan2: each original prefab references invalid mesh GUID `0000000deadbeef15deadf00d0000000`. The closed A_0 material is not permission to substitute a mesh.
- The parent Particle System has maxNumParticles0 and is not an omitted seventh visible layer.
- Fengmo11040 and Wuchang11041 remain outside this patch. Their source resource gaps are not filled with aliases or replacement art.

## Tests and limitations

- MobileDamoGoSource: 23 passing focused source/clock checks, including exact float lifetime endpoints, reflection, original triangle winding, missing/zero/sentinel behavior and matching-owner retirement.
- MobileDamoFollowupClient: 655 passing current Root client checks, including owner195 position preservation, positionless176 and exact observer195 position preservation. Synthetic incoming wire fixtures; no new Host or Store claim.
- DamoGoReceiptProbe is supplied for the parent-controlled serialized Godot client build/run. It covers source mesh/material instances, world placement, no193/194 spawn, duplicate195, actor movement independence, owner/observer path, normal197 tail, cancellation isolation and caster retirement. Its execution result must be recorded separately; supplying the scene is not a pass claim.
- No full build, Git operation, upload, server gameplay modification or blocked binary execution was performed by this lane.
