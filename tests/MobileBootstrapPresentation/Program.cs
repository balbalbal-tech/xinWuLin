using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;

// Source-shaped pure data tests. No engine, renderer, Host, GS or asset-run claim.
var passed = new List<string>();
void Check(bool condition, string label)
{
    if (!condition) throw new InvalidOperationException(label);
    passed.Add(label);
}
void Reject(Action action, string label)
{
    bool rejected = false;
    try { action(); } catch (InvalidDataException) { rejected = true; }
    Check(rejected, label);
}
var heroGuid = ObjGuid.Create(77, 11);
var instance = InstGuid.Create(1, 25, 1);
var position = new Vector3f(20, 0, 30);
var load = new PlayerLoadMap(heroGuid, instance, new(20, 0, 30, 0));
var enter = new PlayerEnterMap(heroGuid, instance, position, new(0, 0, 1));
var identity = Guid.NewGuid();
var map = MobileBootstrapPresentation.ProjectMap(identity, 3, 9, load, 77);
Check(map.FacadeId == identity && map.ConnectionGeneration == 3 && map.ScopeEpoch == 9 && map.HeroGuid == heroGuid && map.InstanceGuid == instance,
    "map_copies_full_owner_binding");
Check(map.ResourceMapId == 10025 && map.SourceGsMapId == 100 && map.InstanceGuid.MapId == 25,
    "wire_gs_and_resource_map_ids_are_distinct");
Check(map.LoadPosition == position, "map_position_not_double_transformed");
foreach (var bad in new[] {
    load with { HeroGuid = ObjGuid.Create(77, 10) },
    load with { HeroGuid = ObjGuid.Create(77, 11, 1) },
    load with { HeroGuid = ObjGuid.Create(78, 11) },
    load with { InstanceGuid = InstGuid.Create(1, 10025, 1) },
    load with { InstanceGuid = InstGuid.Create(1, 25, 2) },
    load with { InstanceGuid = InstGuid.Create(2, 25, 1) } })
    Reject(() => MobileBootstrapPresentation.ProjectMap(identity, 3, 9, bad, 77), "reject_map_identity_" + passed.Count);
Reject(() => MobileBootstrapPresentation.ProjectMap(identity, 3, 9, load with { HeroGuid = ObjGuid.Create(0, 11) }, 0), "reject_zero_selected_character");
foreach (var p in new[] { new Vector4f(float.NaN, 0, 0, 0), new Vector4f(0, float.PositiveInfinity, 0, 0),
    new Vector4f(0, 0, float.NegativeInfinity, 0), new Vector4f(0, 0, 0, float.NaN) })
    Reject(() => MobileBootstrapPresentation.ProjectMap(identity, 3, 9, load with { LoadPosition = p }, 77), "reject_nonfinite_load_component_" + passed.Count);
MobileBootstrapPresentation.ValidateEnter(map, enter);
Check(true, "enter_matches_full_map_binding");
foreach (var bad in new[] { enter with { HeroGuid = ObjGuid.Create(77, 11, 1) }, enter with { InstanceGuid = InstGuid.Create(2, 25, 1) },
    enter with { Position = new(21, 0, 30) }, enter with { Direction = new(0, float.NaN, 0) } })
    Reject(() => MobileBootstrapPresentation.ValidateEnter(map, bad), "reject_enter_scope_or_position_" + passed.Count);

HeroCreateBody Hero()
{
    var body = new HeroCreateBody {
        Locatable = new() { InstanceGuidConsumedDiscarded = instance, Position = position, Direction = new(0, 0, 1), ModelId = 0 },
        Unit = new() { CharPrototypeId = 900 }, Player = new() { Name = "静态新客", CreateConfigId = 1011 },
        Hero = new() { Inventory = new() { BagCapacity = 40 } }
    };
    body.Values32[4] = 7; body.Values64[3] = 73; body.Values64[4] = 100; body.Values64[22] = 1234;
    return body;
}
MobileHeroPresentation Project(HeroCreateBody body) => MobileBootstrapPresentation.ProjectHero(enter, new(heroGuid, body));
void RejectHero(Action<HeroCreateBody> mutate, string label)
{
    var body = Hero(); mutate(body); Reject(() => Project(body), label);
}
var mutable = Hero(); var hero = Project(mutable);
Check(hero.AppearanceId == 1011 && hero.WireModelId == 0 && hero.Gender == "male" && hero.ModelPath == "res://assets/characters/player_unity_1011.gltf",
    "appearance1011_model0_maps_directly_to_godot_asset");
Check(hero.CharPrototypeId == 900 && hero.Position == position && hero.HeadingDegrees == 0, "prototype900_is_metadata_and_position_not_transformed");
Check(hero.Name == "静态新客" && hero.Level == 7 && hero.Hp == 73 && hero.MaxHp == 100 && hero.Experience == 1234 && Math.Abs(hero.HpRatio - .73) < 1e-12,
    "source_slots4_3_4_22_projected_without_invented_denominator");
mutable.Player.Name = "changed"; mutable.Values32[4] = 99; mutable.Values64[3] = 0; mutable.Locatable.Position = new(1, 1, 1);
mutable.Player.VisibleEquipment.Add(new());
Check(hero.Name == "静态新客" && hero.Level == 7 && hero.Hp == 73 && hero.Position == position, "hero_projection_detached_from_mutable_packet_graph");
var arbitraryPrototype = Hero(); arbitraryPrototype.Unit.CharPrototypeId = 1234567;
Check(Project(arbitraryPrototype).ModelPath == hero.ModelPath, "nonzero_prototype_not_dereferenced_as_resource_or_unity_row");
var max = Hero(); max.Values64[3] = max.Values64[4] = long.MaxValue; max.Values64[22] = long.MaxValue;
Check(Project(max).HpRatio == 1 && double.IsFinite(Project(max).HpRatio), "int64_hp_ratio_is_finite_and_overflow_safe");
var dead = Hero(); dead.Values64[3] = 0; dead.Unit.IsDead = true;
Check(Project(dead).IsDead && Project(dead).HpRatio == 0, "dead_and_zero_hp_use_wire_values");
Reject(() => MobileBootstrapPresentation.ProjectHero(enter, new(ObjGuid.Create(77, 11, 1), Hero())), "foreign_server_hero_guid_rejected");
Reject(() => MobileBootstrapPresentation.ProjectHero(enter, new(heroGuid, new PlayerCreateBody())), "nonhero_player_body_rejected");
RejectHero(x => x.Player.CreateConfigId = 1012, "unknown_create_config_rejected");
RejectHero(x => x.Locatable.ModelId = 1011, "nonzero_wire_hero_model_rejected");
RejectHero(x => x.Unit.CharPrototypeId = 0, "zero_prototype_rejected_without_lookup");
RejectHero(x => x.Locatable.InstanceGuidConsumedDiscarded = InstGuid.Create(2, 25, 1), "hero_wrong_instance_rejected");
RejectHero(x => x.Locatable.Position = new(float.NaN, 0, 30), "hero_nonfinite_position_rejected");
RejectHero(x => x.Locatable.Direction = new(0, 0, float.PositiveInfinity), "hero_nonfinite_direction_rejected");
RejectHero(x => x.Locatable.Position = new(21, 0, 30), "hero_position_must_match_enter");
RejectHero(x => x.Player.VisibleEquipment.Add(new()), "visible_equipment_rejected");
RejectHero(x => x.Hero.Inventory.Bag.Add(new()), "owned_bag_item_rejected");
RejectHero(x => x.Hero.Inventory.Equipment.Add(new()), "owned_equipment_rejected");
RejectHero(x => x.Hero.Inventory.Bank.Add(new()), "owned_bank_item_rejected");
RejectHero(x => x.Hero.UnlockedFunctions.Add(1), "unsupported_functions_rejected");
RejectHero(x => x.Hero.Quests.WatchedStatuses.Add(new()), "unsupported_quest_state_rejected");
RejectHero(x => x.Player.HasPlayerNavPath = true, "player_path_flag_rejected");
RejectHero(x => x.Player.PlayerNavPath.Points.Add(position), "player_path_points_rejected_even_without_flag");
RejectHero(x => x.Unit.Move.IsMoving = true, "moving_hero_rejected");
RejectHero(x => x.Unit.Move.IsTurning = true, "turning_hero_rejected");
RejectHero(x => x.Unit.Move.Points.Add(position), "move_path_rejected_even_when_stopped");
RejectHero(x => x.Player.Interactive.IsInteracting = true, "interactive_state_rejected");
RejectHero(x => x.Unit.IsInCombat = true, "combat_state_rejected");
RejectHero(x => x.Unit.Buffs.Add(new()), "unit_buff_state_rejected");
RejectHero(x => x.Unit.CooldownGroups.Groups[0].Cooldowns.Add(new()), "unit_cooldown_state_rejected");
RejectHero(x => x.Locatable.AttachGuid = heroGuid, "attached_entity_state_rejected");
RejectHero(x => x.Values32 = new int[37], "wrong_32bit_slot_count_rejected");
RejectHero(x => x.Values64 = new long[79], "wrong_64bit_slot_count_rejected");
RejectHero(x => x.Values32[4] = 0, "invalid_level_rejected");
RejectHero(x => x.Values64[4] = 0, "zero_max_hp_rejected");
RejectHero(x => x.Values64[4] = -1, "negative_max_hp_rejected");
RejectHero(x => x.Values64[3] = -1, "negative_hp_rejected");
RejectHero(x => x.Values64[3] = 101, "hp_above_max_rejected");
RejectHero(x => x.Values64[22] = -1, "negative_experience_rejected");
RejectHero(x => x.Player.Name = new string('x', 33), "overlong_render_name_rejected");
RejectHero(x => x.Player.Name = "bad\nname", "control_character_in_render_name_rejected");
var supported = new HashSet<string>(new[] { "Guid", "InstanceGuid", "Position", "CharPrototypeId", "Name", "Level", "Hp", "MaxHp", "Experience", "IsDead", "AppearanceId", "WireModelId", "Gender", "ModelPath", "HeadingDegrees", "HpRatio" });
Check(typeof(MobileHeroPresentation).GetProperties(BindingFlags.Public | BindingFlags.Instance).All(p => supported.Contains(p.Name)), "hero_view_dto_has_no_fabricated_gameplay_stats");

CreatureCreateBody Npc()
{
    var body = new CreatureCreateBody {
        Locatable = new() { InstanceGuidConsumedDiscarded = instance, Position = MobileBootstrapPresentation.NpcSourcePosition, Direction = new(0, 0, 1), ModelId = 4075 },
        Unit = new() { CharPrototypeId = 1116 }, Creature = new() { SpawnId = 24849, NameOverride = "野叟" }
    }; body.Values32[4] = 80; return body;
}
var npcGuid = ObjGuid.Create(24849, 10);
MobileNpcPresentation ProjectNpc(CreatureCreateBody body) => MobileBootstrapPresentation.ProjectNpc(enter, new(npcGuid, body));
void RejectNpc(Action<CreatureCreateBody> mutate, string label)
{
    var body = Npc(); mutate(body); Reject(() => ProjectNpc(body), label);
}
var npcMutable = Npc(); var npc = ProjectNpc(npcMutable);
Check(npc.Guid == npcGuid && npc.SpawnId == 24849 && npc.CharPrototypeId == 1116 && npc.ModelId == 4075 && npc.Name == "野叟" && npc.Level == 80,
    "npc_exact_source_tuple_projected");
Check(npc.ModelPath == "res://assets/characters/npc_10045.gltf" && npc.RightPropModelId == 3035 && npc.RightPropModelPath == "res://assets/characters/wea_npc_10040_spear.gltf" && npc.HeadingDegrees == 270,
    "npc_finite_model_spear_and_fixed_heading_mapping");
npcMutable.Creature.NameOverride = "changed"; npcMutable.Values32[4] = 1;
Check(npc.Name == "野叟" && npc.Level == 80, "npc_projection_detached_from_packet_graph");
Reject(() => MobileBootstrapPresentation.ProjectNpc(enter, new(ObjGuid.Create(24849, 10, 1), Npc())), "npc_foreign_server_guid_rejected");
Reject(() => MobileBootstrapPresentation.ProjectNpc(enter, new(ObjGuid.Create(24849, 11), Npc())), "npc_uid_collision_other_type_rejected");
RejectNpc(x => x.Creature.SpawnId++, "npc_wrong_spawn_rejected");
RejectNpc(x => x.Unit.CharPrototypeId++, "npc_wrong_prototype_rejected");
RejectNpc(x => x.Locatable.ModelId++, "npc_wrong_model_rejected");
RejectNpc(x => x.Locatable.Position = new(74, 0, 79), "npc_wrong_source_position_rejected");
RejectNpc(x => x.Locatable.InstanceGuidConsumedDiscarded = InstGuid.Create(2, 25, 1), "npc_wrong_instance_rejected");
RejectNpc(x => x.Creature.NameOverride = "res://other.gltf", "npc_arbitrary_resource_or_name_rejected");
RejectNpc(x => x.Values64[3] = 255, "npc_sampling_byte_not_admitted_as_absolute_hp");
RejectNpc(x => x.Unit.Move.IsMoving = true, "moving_npc_rejected");
Check(!typeof(MobileNpcPresentation).GetProperties().Any(p => p.Name is "Hp" or "MaxHp" or "HpRatio"), "npc_dto_has_no_invented_absolute_hp");
var collidingHeroGuid = ObjGuid.Create(24849, 11);
var keyed = new Dictionary<ObjGuid, object> { [collidingHeroGuid] = hero, [npcGuid] = npc, [ObjGuid.Create(24849, 10, 1)] = new object() };
Check(keyed.Count == 3, "full_guid_identity_distinguishes_type_and_server");
Check(MobileBootstrapSnapshot.Empty.Npcs is not Dictionary<ObjGuid, MobileNpcPresentation>, "empty_snapshot_dictionary_not_mutable_authority");
Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", kind = "PURE_PRESENTATION_ONLY", tests = passed.Count, passed, productionHostRun = false, godotRun = false, visualAcceptance = false }));
