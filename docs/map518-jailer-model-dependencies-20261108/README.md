# Original map 518 jailer visual dependency chain

The prior verified worlddb join identifies map 518 spawn 46875 → prototype 4379 → body model 4138 and right-hand weapon model 3063. This increment joins those model IDs to the complete original `auto_resource_model` table (1679 rows, no duplicate keys or unread bytes), using the pinned original ResourceModel reader, then verifies and decodes the corresponding original Unity bundles.

- 4138 → `npc_10092`, scale 1.0. Bundle container: `Assets/AssetUse/NPC/npc_10092.prefab`. It contains one skinned renderer, one 531-vertex mesh, one material/texture, 41 GameObjects/transforms, and legacy Animation with `stand` and `relax` clips. These are separate from the previously restored 55 scenery Animators.
- 3063 → `wea_npc_10081_stick`, scale 1.0. Container: `Assets/AssetUse/Weapon/wea_npc_10081_stick.prefab`. It contains one 32-vertex mesh, one renderer/material/texture and two GameObjects/transforms.
- Both model rows have zero funcParam/modelColour and no defaultSfx, deviation, frames or combination overrides. These are retained data, not invented defaults.
- Internal shared mesh names are `npc_10081` and `wea_npc_10081_spear`. Do not rename or substitute resources using those names: the authoritative model-row/resource-container join identifies npc_10092 and the stick bundle.
- Both bundles declare external serialized file `CAB-83eed6c78c558b4a21d5ea69a710b8fa`. The report preserves this dependency; it does not claim that all shader references, material semantics or runtime loading have been resolved.

## Sources

ResourceModel schema: jianxia2 revision `10997606fbcb870f23762487239e6a5fa9f7db72`, blob `81ee5372f734c91b4829211c9b202eba88f9c822`. Existing DBMgr/GameTime schemas and the earlier spawn/prototype report are hash-verified before reuse.

Original full worlddb: 3,607,550 bytes, SHA256 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`.

jx2Res revision `80d85636b0cd82bd5f334a2a6a360f507f4abdb7`:
- `install_time_pack/assets/assetpack/npc_assets_npc_10092.bundle`, pointer blob `65e633130b4bc4f6e5b6592d7b94ce86dc2248a2`, payload 89,759 bytes / SHA256 `3e3150d00924c6a0e1fe1a65057e65aea7cf3403699a23b415404e101abe7c23`.
- `install_time_pack/assets/assetpack/weapon_assets_wea_npc_10081_stick.bundle`, pointer blob `fc5ad18ca20fe155bf0e7ac35bcf917045fb17c2`, payload 20,315 bytes / SHA256 `8e4550a38ef776521ebd6b3fff87186311efb918c25d7d4f0d2ef906ce52734d`.

Both payloads were obtained by official Git LFS fetch and verified against pointer OIDs. They remain in the source LFS object store; this commit does not duplicate binary payloads or install game assets.

## Reproduction and scope

Use Python with UnityPy 1.25.4 and run `tools/map518-jailer-model-source/recover.py --worlddb <original-file> --lfs-root <source-repo>/.git/lfs/objects --output <report.json>`. Input hashes, complete table decoding, source container names and model semantics fail closed. Five checks include wrong model IDs, resource names, scaling and combination data. The existing row reader is interpreted declaratively; no source C# or gameplay Lua is executed.

Validation completed in 1.25 seconds under the unchanged guard, 99,288 KiB sampled peak, no protection trigger. This is source-data/bundle decoding, not skinning conversion, animation playback, Godot import, pixel acceptance or a live NPC. Original pose/weapon attachment/animation material conversion remains to be validated before mounting. Mobile prison eligibility remains unknown; no menu, teleport permission, map availability or gameplay code changes, and map 518 remains disabled.
