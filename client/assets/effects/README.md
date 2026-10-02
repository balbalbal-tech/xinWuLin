# Original-art combat feedback

`World/CombatFx.cs` provides five short-lived client-only compositions: `strike`, `power`, `heal`, `levelup`, and `loot`. All 14 runtime PNGs are byte-for-byte copies of textures referenced by seven original Unity particle prefabs at source commit `10997606fbcb870f23762487239e6a5fa9f7db72`. The total original PNG payload is 1,139,441 bytes. `manifest.json` records exact prefab, particle object, material, shader and texture paths, source links, SHA-256 hashes, texture transforms and sprite-sheet settings.

This is a selected adaptation for the new server rules. It is not a conversion of all 691 source effects or an exact recreation of Unity particle simulation.

## Integration

```csharp
var fx = new Jianxia2.Client.World.CombatFx();
world.AddChild(fx);
fx.Play("strike", actorWorldPosition);
// Also: power, heal, levelup, loot
fx.Clear(); // On world change or disconnect
```

Pass an already converted Godot world position `(sourceX, RenderHeightForActor, -sourceZ)`. The effect root is top-level and adds only `+0.035` on Y toward the top-down camera. Its art faces the camera. Screen-plane shifts use X and negative Z and do not apply the character's -60° pitch. Depth testing remains enabled; transparent quads never write depth. This preserves the map's existing actor/occluder rendering scheme. The caller should pass the same actual visual height used by ActorView, including any caller-owned actor baseline adjustment.

All five effects are finite and cleanup automatically, with a longest lifetime of 1.35 seconds. `Clear()` releases active visuals. A 48-effect / 192-layer budget evicts oldest active bursts. Ordinary effects use 2–6 small quads and no GPU particle simulation. Repeated PNG loads are cached. Raw source PNG bytes load without editor import; imported Texture2D is a fallback for exported packages that remap the source PNG paths. The caller should trigger these on authoritative gameplay events rather than every state snapshot.

## Selected source art

| Kind | Source prefabs | Adaptation |
|---|---|---|
| strike | `sfx_wd_skr1001_hit` | Original Wudang flash and blue arc, fast expansion/fade |
| power | `sfx_j_hit`, `sfx_ty_sx` | Original paired slash, impact ring, reverse 4×3 smoke sheet |
| heal | `sfx_em_skr1007_buff`, `sfx_em_skr1005_buff` | Original blue aura and 3×3 rising star sheet |
| levelup | `sfx_ty_sj` | Original level-up gold rays, ring, streaks and 3×3 star sheet |
| loot | `sfx_ty_dl` | Original gold glow and flash assigned to the new loot-spawn event |

All selected materials reference the supplied `Unlit/Transparent.shader`, whose actual shader code uses `Blend SrcAlpha OneMinusSrcAlpha` and `ZWrite Off`. Godot uses alpha mixing, double-sided unlit billboard quads, and disabled depth writes. Material filenames containing `add` are not taken as blend-mode evidence. The shader in this source reconstruction ignores particle vertex colors, so runtime textures retain their native colors. Texture atlases retain the recorded grid and frame direction. Filtering uses a half-texel inset at each atlas cell edge.

The effect timing, dimensions, offset, drift and finite lifetime are authored for the migrated game. Original emitters, random distributions, mesh deformation, trails, animation events and complete prefab transform graphs are not translated. No replacement geometry is presented as original artwork; the quads carry the original transparent art.

## NPC role recommendations

`validation/npc-role-preview.png` renders the actual converted original meshes and textures offline:

- Quest elder: `res://assets/characters/npc_10006.gltf`, elderly monk in gray-white robes
- Merchant: `res://assets/characters/npc_10030.gltf`, gold embroidered robe and pale cap
- Blacksmith: `res://assets/characters/npc_10050.gltf`, headband, short sleeves, dark waist apron, brown trousers and leg wraps

These are visual role assignments for the new server. Original profession data was unavailable. All three are distinct original source models with existing `idle` animations. `validation/npc-roles.json` records original prefab SHA-256 and source links.

## Verification and reproduction

Run the texture extraction from the target directory:

```sh
python tools/convert_effects.py --source ../source/jianxia2 --output client/assets/effects
```

The extractor verifies that each selected texture is actually bound by the named source particle's renderer, checks the actual shader blend/depth behavior, copies PNG bytes, hashes them, and generates a contact sheet. It never executes source Unity/plugin code.

The isolated headless validation uses `validation/Harness.cs.template` and `validation/FxValidation.csproj.template`. It compiles only CombatFx plus the harness, with Godot.NET SDK 4.6.3 and .NET 8. The asset directory may be symlinked at `res://assets/effects` in a temporary project; no root project editor import is necessary. It checks all five compositions and 14 textures, actual runtime material modes, finite lifetime cleanup, a 250-burst stress sequence, active budgets, invalid input handling and explicit Clear. It records real runtime layer state at 0.12, 0.35 and 0.75 seconds for offline compositing.

`validation/render_preview.py` uses those state snapshots and original PNGs to create `combat-fx-preview.png`. Both contact sheets and the NPC preview are offline asset inspection artifacts, not rendered game screenshots. Integration-level occlusion, scale and appearance in the parent-owned game GUI remain a separate verification step.
