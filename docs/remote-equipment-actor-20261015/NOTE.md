# Remote Player visible equipment renderer

This renderer consumes the remote Player projection's complete visible-equipment list on the existing entry and Actor. Original mobile Player.GetEquipment uses attach enum minus one: weapon11 is slot10 and armor3 is slot2. ItemProp.TypeId identifies an item_prototype; it is not a model ID. Count1 instances with status0 are supported without synthesizing forge fields.

The finite item-to-resource mapping reuses the existing Hero bindings: 1001/3009/wea_knife_5, 1010/4229/wea_spear_10, 2249/4496/wea_sword_16, 2171/4629/wea_knife_16, 2177/4490/wea_rod_3; male1011 armor7595/1197/mod_m1_1030_2. The latter keeps the existing original36-bind skin remapping and exact base mesh. The three original-GS weapon names retain the existing NEW display-equivalence bridge limitation. No packet-provided file path is loaded.

The same Actor setters remove the previous weapon before loading a replacement and restore the base upper body on unequip. Unknown items remain in the received network state; their unsupported parts use the base appearance and record a diagnostic. Loading uses actual fixed resources, with the existing loader failure behavior rather than a substitute model. Neither entry/Actor creation identity nor movement, heading, correction and scope ownership are replaced. Pending loads re-project current state before publication as before.

Current equipment-preview server movement has slot22 Walk bit clear and uses the existing source idle/run rules. Equipped Walk2 clips are outside this finite exported set. If a future valid moving snapshot has Walk set and a mapped weapon, presentation explicitly removes that weapon and selects the already-verified unarmed Walk2 clip, retaining the received equipment and flag. Diagnostic unsupported_equipped_walk_using_base_weapon is exposed and logged on change. Idle still displays its mapped weapon. Clothing remains intact. This is a documented NEW presentation fallback, not restored equipped Walk animation.

The consumer's equipment capability remains opt-in; this change does not enable its facade/profile. Empty ordinary appearance remains base. This source depends on the separately published/staged417 consumer's VisibleEquipment projection field.

Validation: driver62829 naturally exited0; the Godot C# Debug compile succeeded with0warnings and0errors (00:01:41.36). No engine rendering, visual inspection, or live two-player equip session is claimed; visual acceptance remains a local client check.
