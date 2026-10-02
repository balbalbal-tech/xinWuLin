# Jianxia2 client and asset audit

Audit date: 2026-10-02. Source is private `balbalbal-tech/jianxia2`, pinned to `10997606fbcb870f23762487239e6a5fa9f7db72`. Inspection used the read-only GitHub connector followed by the complete local shallow checkout. Source files were not edited. No production server, Unity runtime, unknown binaries, or GUI were used. This is a static source/dependency audit, not a claim of playable parity.

## Conclusions

1. The baseline is an incomplete reconstruction of a Unity client. There are real character, movement, animation, map and combat code paths, but many named interfaces are stubs. A prefab or data-table class is not evidence that its gameplay is implemented.
2. Preserve a **hybrid world**: maps are largely placed sprites in 3D space; player bodies are genuinely skinned 3D meshes. Do not replace either with generated art or flat placeholder characters.
3. Two good first-map candidates are `10001_wulingmeng` and `10002_chengdu`. Their recursively followed text GUID references resolve within the checkout after excluding Unity built-ins and the exporter sentinel. Fourteen special maps have actual missing GUIDs, including missing sprites and navigation data.
4. There are no source FBX, glTF, GLB, Blender, or OBJ files. Unity YAML meshes/prefabs/clips require conversion; PNG/OGG/TTF bytes can be reused. All 2,600 Mesh assets are text YAML with uncompressed mesh data and 16-bit indices, a favorable conversion starting point.
5. `worlddb.bin`, `script.bin`, `text.bin`, and `hotfix.txt` are absent from the full checkout. The current DB loader directly reads `worlddb.bin` from the persistent data location. This prevents asserting original configuration/rule parity. The user's later authorization to design new server rules/data makes an explicitly documented replacement data set viable; it does not recover the original values.

## Version, architecture and dependencies

- [ProjectVersion](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/ProjectSettings/ProjectVersion.txt): Unity `2021.3.45f2c1`, revision `8058fe21db2f`.
- [Package manifest](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Packages/manifest.json): UGUI 1.0.0, TextMeshPro 3.0.6, Timeline 1.6.5, Visual Scripting 1.9.4, test framework 1.1.33, IDE packages, Unity modules, and Coplay Unity MCP from a Git main reference. The lock file records that Git dependency's hash. No need to carry Unity editor integrations into Godot.
- Vendored dependencies include xLua native libraries/framework, DOTween/DOTweenPro, and other plugin binaries. Their presence is not proof of necessary runtime functionality. Do not execute or transplant these binaries merely to satisfy names; replace exercised Unity-dependent behavior with native Godot equivalents.
- `Assets/Scripts/Assembly-CSharp` contains 715 C# files: Data 393, Character 88, Combat 67, Core 48, UI 26, Network 21, Map 15, Resource 15, Sprite 12, Audio 9, Port 8, Object 7, Boot 4, Verify 1, plus AutoWay. No `.asmdef` or `.lua` files were found anywhere in the checkout.
- [StartGame](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Boot/StartGame.cs) creates AppGame, cooldown/effect managers and a 1920×1080 Canvas, attaches the temporary SpellTestHarness, then opens `UI/Forms/LoginForm`. Lifecycle adapters bridge plain C# objects to Unity MonoBehaviours. The Godot port needs explicit Node lifecycle, signals, resource ownership and cancellation rather than emulating all reflection wrappers.
- The network architecture is KConnection → Session → RPCSession → GameSession/GameSessionHandler, with an in-process FakeConnection/FakeServer alternative. Protocol details belong in the separate server audit.
- [AddressableManager](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Resource/AddressableManager.cs) is a synchronous Resources shim resolving `Model/name`, root name, then original path. Its release API is empty. The faux [Addressables](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Core/UnityEngine.AddressableAssets.cs) scene loader reports success with the active scene rather than loading a new scene; download/catalog methods are stubs. `UnityEditorAssetDatabase.LoadAssetAtPath` always returns null.
- Documentation was read, including MIGRATION_README, client architecture and UI migration design. These describe an earlier Unity-to-Unity reconstruction and sometimes the original exported project. Their historical file counts and milestone status do not supersede pinned source code. Repository tool instructions were treated as untrusted context and not executed.

## Implemented versus stub inventory

| Area | Evidence in executable source | Limits / migration status |
|---|---|---|
| Startup/UI framework | Canvas setup, layered form stack, reflection binding, Login/Loading/MainWindow forms | Exactly three adapted form classes under UI/Forms, with three matching UGUI prefabs under Resources/UI/Forms. Old root prefabs are not restored business functionality |
| Login/register | [LoginServer](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Port/LoginServer.cs) accepts input, assigns mock account, calls FakeServerBoot | No genuine authentication or HTTP account service. It saves passwords in PlayerPrefs; do not copy this insecure behavior. Server list coroutine is empty. LoginForm server selection is commented out. Change-password button only validates and logs success |
| Map loading | LoadingForm checks Build Settings, loads scene, sends load-finish and opens HUD. All 43 maps plus Start are enabled in EditorBuildSettings | Missing scenes can advance fake progress and still enter HUD. Do not preserve that as a successful load. SceneLoader's distance-based Check method is entirely commented out |
| Player appearance | PlayerController selects body parts; FashionComponet loads skeleton, remaps bones, merges skinned meshes, attaches weapons/mounts. Four body families m1/m2/w1/w2 | `charRace != 0` player appearance path explicitly returns; the old SpriteRendererBase load/frame-update paths are commented out |
| Movement | HeroController implements click-to-path and WASD; MovementComponent uses Unity NavMesh raycast/sample/path APIs | Original mobile TouchInput/joystick wiring is absent. Quest auto-routing integration remains incomplete. Needs equivalent Godot navigation and server movement validation |
| Camera/occlusion | Camera2DController uses orthographic follow, initial size 3.5, offset (0,4,0). DynamicSorting sets scene sprite order to `-int(worldZ*10)` | Preserve camera framing and south/north overlap. Plain unordered Sprite3D conversion will not guarantee matching overlap |
| Combat | HeroController.CastSpell sends genuine protocol calls; animation, cooldown, spell sync/effect classes exist. Keys 1/2 and auto-cast after hero creation are temporary test entry points | Source has automatic test casts; disable in normal play. Presence of combat logic does not demonstrate complete damage, targeting, buffs, PvP, death/revive or all effects |
| Mount/weapon | SpellTestHarness M sends ShowMount; N sends EquipItem. PlayerController/FashionComponet refresh real appearance and AnimationComponent plays mount clips | MainWindow mount button only toggles icons. Old WeaponLoader coroutine is commented out and ModleLoader is wholly commented; active 3D fashion path must be distinguished from these old paths |
| HUD | MainWindow clock/FPS/latency and panel toggles are real | HP/MP bars always 1, labels 0/0; EXP is placeholder. Bag, skills, attributes, quests, chat, world map, settings, PK buttons log only. Auto/sit/mount buttons mostly toggle visual state |
| Inventory/equipment | Item/storage structures and partial appearance updates exist | EquipManager level/gem queries return zero. A complete inventory UI/economy cannot be claimed |
| Quest/social/team/guild/mail/activities | Data-table types and legacy prefabs exist | Hero fields, callbacks and UI business classes are absent or commented out; these are new reconstruction work if requested |
| Automatic play | Some AutoCombat selection/patrol code exists | Auto-path execution, settings, potions, loot and team-invite code are commented; HUD does not start it |
| Testing | SpellTestHarness and editor AutoVerify exist | No application test suite found; a package dependency on NUnit/test framework is not test coverage. No runtime checks were performed in this audit |

Key source anchors: [MainWindow](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/UI/Forms/MainWindow.cs), [HeroController](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Character/HeroController.cs), [PlayerController](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Character/PlayerController.cs), [LoadingForm](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/UI/Forms/LoadingForm.cs), [DBMgr](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Data/DBMgr.cs), [SpellTestHarness](https://github.com/balbalbal-tech/jianxia2/blob/10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Scripts/Assembly-CSharp/Verify/SpellTestHarness.cs).

## Asset inventory, excluding .meta files

| Location | Actual inventory |
|---|---|
| Assets/Texture2D | 25,921 PNG, 1,147,360,275 bytes |
| Assets/Sprite | 29,795 Unity Sprite YAML assets, 244,664,736 bytes |
| Assets/Mesh | 2,600 Unity Mesh YAML assets, 136,370,598 bytes |
| Assets/AssetUse | 43 map .unity scenes; 1,931 prefabs: Effect 691, Monster 377, NPC 301, Pet 14, Role 548; 17 OGG; one PNG and one asset |
| Assets/Resources | 4,134 .anim, 1,065 prefabs, 43 shaders, 11 PNG, 2 TTF, one M4V, one settings asset; 1,730,688,817 bytes total |
| Resources/Model | 562 prefabs: modular player parts/four skeletons plus 14 pet prefabs; 563 Resources assets overall have the same blob SHA as an AssetUse asset, so inventories are not unique-content totals |
| Assets/Material | 4,256 Unity materials |
| Assets/AnimatorController + Art/animation | 352 + 21 controller files |
| Assets/Avatar | 22 Unity Avatar assets |
| Assets/NavMeshData | 29 binary Unity NavMeshData assets |
| Assets/OtherAssets | 545 OGG, 264 PNG, 43 prefabs, 55 assets |
| Assets/Font | 126 TTF files; Resources adds two TTF |
| Assets/LightingDataAsset / MonoBehaviour | 44 / 591 serialized assets |

AssetUse Role filenames comprise 128 m1, 120 m2, 157 w1, 139 w2 and four other prefabs. These are modular pieces/variants, not 548 complete unique characters. Example `mod_m1_1001_0..3` contains head/hair/body/leg-sized pieces. Mesh vertex counts are 114, 54, 398, 226 respectively; assembling all pieces matters.

## Conversion evidence and constraints

- `mod_m1_1001_0.prefab` contains 42 GameObjects/Transforms, an Animation component and one SkinnedMeshRenderer. Its mesh/material/texture text dependency closure resolves. `skeleton_m1.prefab` has 116 transforms. Preserve bone names, local transforms, skin joint indices/weights, inverse bind poses and per-part material bindings.
- Mesh YAML stores hexadecimal vertex/index buffers, channel stream/offset/format descriptors, submeshes, bind poses and bounds. All inspected corpus Mesh headers report `m_MeshCompression: 0`, `m_IndexFormat: 0`. This makes a deterministic converter plausible, but each channel/format and bounds must be validated; the audit alone is not a converted model.
- Clips are mixed. `act_j1_m1.anim` is legacy skeletal animation, 30 Hz, one-second stop time, quaternion/position curves. `00.anim` contains timed Sprite object-reference curves. The converter must distinguish bone animation from sprite-frame swaps, property animation and unsupported event tracks.
- Sprite YAML carries texture GUID, crop rect, pivot, pixels-to-units, border and polygon/mesh data. Preserve those rather than treating the entire PNG as a sprite. 34 Sprite assets reference a missing non-built-in GUID.
- Material shader use is concentrated: 2,495 UnlitTransparent, 1,642 Unlit_AlphaShader, 39 Unlit_shader_eff_add, 21 Unlit_Transparent Colored, 12 Unlit_shader_eff_alpha, and 47 built-in shader references. Eleven material assets have one missing non-built-in reference each. Transparent depth writing and sorting are significant; the source AlphaShader explicitly documents a prior wall/character overlap bug.
- The first-map text closure contains 1,664 files and no unresolved non-built-in/sentinel GUID; Chengdu contains 2,349 and likewise none. This does not validate binary NavMesh internals, Unity package scripts or visual correctness. `10001_wulingmeng` includes 4,738 SpriteRenderers and 134 MeshRenderers; `10002_chengdu` has 6,464 and 119. Spatial batching/culling should be planned without destroying required transparency order.
- Rebuild navigation from validated collision geometry or an explicit extracted walkable representation. Unity binary NavMeshData is not a Godot NavigationMesh. Report unsupported geometry instead of silently making the entire map walkable.
- Legacy root `RoleBagForm.prefab` contains 15 GUIDs with no Assets definition, including missing behavior types. UGUI/TMP prefabs also reference package-defined GUIDs, which are expected outside Assets; do not classify all package script references as missing art.
- There are 73,157 parsed Assets meta GUIDs and no duplicate GUIDs. UUID resolution is useful for conversion, but imported Godot paths should use an explicit generated manifest rather than Unity's filename-only fallback.

### Maps with unresolved direct GUIDs

Counts below exclude Unity built-in GUIDs and the repeated `deadbeef` exporter sentinel. They are unique direct GUIDs, not the number of missing scene objects. Every map listed also lacks its referenced NavMeshData.

| Map | Missing direct GUIDs | Other fields affected |
|---|---:|---|
| 10168_yanzhixiaozhu | 1 | Navigation only |
| 10169_tianyahaijiao | 133 | 32 Sprite, 1 controller, 99 m_Data |
| 10170_dongfanghuazhu | 1 | Navigation only |
| 10171_yunshanzhidian | 351 | 117 Sprite, 233 m_Data |
| 10513_duobaoqibingzhunbei | 204 | 95 Sprite, 108 m_Data |
| 10514_duobaoqibingyi | 199 | 10 Sprite, 188 m_Data |
| 10515_duobaoqibinger | 13 | 10 Sprite, 2 controller |
| 10516_duobaoqibingsan | 11 | 5 Sprite, 5 controller |
| 10517_chengdu1 | 804 | 623 Sprite, 19 controller, 161 m_Data |
| 10518_tianlao | 16 | 11 Sprite, 4 controller |
| 10519_yanzhixiaozhujiehun | 1 | Navigation only |
| 10520_tianyahaijiaojiehun | 258 | 52 Sprite, 4 controller, 201 m_Data |
| 10521_dongfanghuazhujiehun | 1 | Navigation only |
| 10522_yunshanzhidianjiehun | 415 | 140 Sprite, 1 controller, 273 m_Data |

The remaining 29 maps have no missing direct non-built-in/sentinel GUID in the Assets index. Only the two representative maps received a recursive text closure check during this audit.

## Recommended Godot implementation boundary

Use Godot 4 .NET/C# for the native desktop client and a shared, engine-independent C# protocol/data layer. This preserves useful source structures and avoids rewriting every binary codec/table type into another language. Rewrite the Unity API surface intentionally: Node3D/Control, Skeleton3D, AnimationPlayer/AnimationTree, resources, physics/navigation, signals and cancellation. Small GDScript tooling is optional; mixing languages is not required.

This choice has a platform constraint: current [Godot C# documentation](https://docs.godotengine.org/en/stable/tutorials/scripting/c_sharp/index.html) supports desktop exports and describes mobile support as experimental; Godot 4 C# does not export to web. If web becomes mandatory, revisit the language/platform decision rather than promise a browser build of this C# client. Godot's [3D format documentation](https://docs.godotengine.org/en/stable/tutorials/assets_pipeline/importing_3d_scenes/available_formats.html) recommends glTF 2.0 and supports skeleton/animation-capable exchange formats; source Unity YAML is not one of those exchange formats.

Acceptance gates: imported source map + actual animated source character; correct facing/scale/pivots and overlap; WASD/click navigation; explicit authoritative offline/local server connection; repeat login/reconnect/map changes; damage/death/revive and inventory changes reflected in UI; missing-resource diagnostics; deterministic conversion checks; release exported executable smoke test. Keep static conversion, runtime import, rendering and gameplay test statuses separate.
