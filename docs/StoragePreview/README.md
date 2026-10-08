# Storage + selected character preview integration

This is a later, independent candidate based on frozen `candidate-ordinary-storage-20261008`. Neither the current storage release nor frozen preview candidate is modified.

## Merge scope

The exact preview patch e2bbe7cf4ba7dc7a9b5f7888b0927ec23badf6c748ade94e52cdfac200544a4d was verified against its per-file manifest and exact novice-hunting/released1063 baseline. All six original-file changes were applied as small hunks; the one CloseModal conflict was merged by inserting ClearRoleBagPreview while retaining OrdinaryStorageModalClosing and all other storage behavior. The seventh production file is the new preview adapter. An eighth integration-only production change partitions SourceRenderOrder ranking/writes by effective FindWorld3D, preventing preview sorting from touching a different rendering world. The global registry still performs invalid-node cleanup; it is not described as a fully separate registry. A deterministic two-world test uses conflicting depth/order keys to verify each sorter writes only its own meshes. No backend, protocol, stored inventory, storage entitlement or transfer mutation changes are part of this integration.

`STORAGE_PREVIEW_BASE_MANIFEST.json` records hashes of the clean storage copy, excluding build caches, git metadata, private runtime and Python cache. `STORAGE_PREVIEW_MERGED_MANIFEST.json` records the exact production merge and additional QA files. Inherited validation directories are historical and are not claimed as new test runs. Independent new tests reside only in `validation/storage-preview-integration`.

## Explicit NEW behavior and limits

Original male1011 and female10212 assets and RoleBagForm layout are reused. Camera framing/fit and +30-degree click rotation remain NEW adapters. Equipment-specific appearance is not implemented or fabricated. WarehouseForm must never contain a preview. Normal RoleBag owns one separate actor/animation instance and its own cached model; closing only releases its preview render entries, never the world actor's.

The storage rules remain NEW24-slot singleton storage with source279 entitlement and512-receipt safeguards. Original7003, original RoleBag controller/camera behavior, original GS/NPC16 and Lua4 remain unresolved or stopped. No original GS execution occurred.

## Independent acceptance layers

- Preview source prefab audit and exact baseline hashes.
- Client and production host builds.
- Presentation-only headless and rendered component tests, plus creator/selector regression. These are explicitly not gameplay/TCP evidence.
- Real production TCP normal male/female creation, world, ordinary bag, pointer rotation, close/reopen, logout/relogin. Aliasing checks prove separate nodes/animation instances, unchanged world actor/facing/authoritative character state, and preview-only render deregistration.
- Backend fresh ordinary261–282, crafting, manual level10, authoritative storage transfers, capacity/history safeguards and cold replay.
- Focused rendered storage/preview lifecycle uses newly backend-earned private QA fixtures. Setup advances a fake clock through the real scheduler with real TCP authentication, movement/combat/crafting/task commands. It does not grant rewards, import historical accounts or mutate saves. The cold normal production host loads the unchanged fresh committed save and the client signs in with that fixture's original QA credentials. Setup clock timestamps remain unchanged. GUI coverage is the focused storage slice, not a second full rendered quest replay.

The focused slice checks actual original warehouse NPC/cell pointer controls, exact deposit/withdraw identity and revision changes, two transfer receipts, conserved headgear/cash/experience/potential, no preview in warehouse, one correct preview in ordinary bag, close/stale reply/retired callback rejection, repeated navigation and zero orphan models/cache at logout. Private fixture/runtime data must be removed once the runs complete; no credential/checkpoint belongs in release files.

## Female progressed-avatar assertion diagnosis

The first focused female runs (`focused-female-r2` and `focused-female-isolated`) intentionally remain as failed evidence. They rejected strict filename equality: the already-adopted hunting scene used `player_unity_10212_training.gltf`, while the bag correctly used `player_unity_10212.gltf`. This was not a loading delay and was not fixed by changing gameplay or swapping the preview resource.

`female-variant-source-audit.json` proves 13 properties: identical mesh/material/image/texture/skin/scene, identical126-node transforms and bindings except the root label, ordinary292788-byte binary preserved as an exact prefix, unchanged original accessors/bufferViews/idle/run, and only appended attack animation. Existing `NoviceHuntingView.SyncNoviceHunting` deliberately chooses this fixed-hash combat variant for adopted female hunting; the source and assets are unchanged from frozen storage.

The corrected QA permits the training world variant only for authenticated appearance10212/female and a real same-character/generation/movement-session adopted+completed hunting state, then verifies its exact loaded source hashes. It separately requires the bag's original ordinary female asset and authenticated identity. Every warehouse/bag lifecycle observation also checks unchanged actual world actor instance, model path, transform, facing transform and all world mesh SortingOffset values. This is a precise identity/provenance assertion, not a filename-prefix exemption. Fresh unprogressed female preview tests still require the ordinary world asset.
