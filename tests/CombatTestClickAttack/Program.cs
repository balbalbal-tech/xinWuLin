using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Client.Business;

internal static class Program
{
    private static int _checks;
    private static void Check(bool condition, string name)
    { if (!condition) throw new InvalidOperationException(name); _checks++; Console.WriteLine("PASS CLICK_ATTACK " + name); }
    private static CombatTestSkillView Skill(int id, int mask, int level = 1) =>
        new(id, "技能" + id, 1, 1, level, level, true, "", "", WeaponRequirementMask: mask);
    private static readonly CombatTestTargetRef Target = new(7, 2, "movement", "map", "combat", 105001, 1, 3, 4, 5);
    private static readonly Vec3 TargetPosition = new(5, 0, 5), Destination = new(4.65f, 0, 5);
    private static readonly CombatTestAttackChoice Choice = new(78, 1, "玉女剑法", "new_first_compatible_learned_skill");
    private static AdventureMovementState Movement => new()
    {
        CharacterId = 7, CharacterGeneration = 2, Session = "movement", GsMap = 105, ClientMap = 10008,
        LastSequence = 10, PositionRevision = 20, Position = Destination, Destination = Destination, Saved = true
    };
    private static CombatTestClickAttackIntent Armed(bool requestedMove = true)
    {
        var intent = new CombatTestClickAttackIntent();
        Check(intent.Click(Target) == CombatTestAttackClick.SelectOnly, "fresh_first_click_selects");
        Check(intent.Click(Target) == CombatTestAttackClick.AttackRequested, "same_second_click_requests");
        Check(intent.Begin(Target, TargetPosition, Destination, Choice, 2, 10, 20, requestedMove, 1000), "begin_valid");
        return intent;
    }
    private static CombatTestAttackPoll Poll(CombatTestClickAttackIntent intent, AdventureMovementState? movement = null,
        CombatTestTargetRef? target = null, Vec3? point = null, int weapon = 2, bool active = true, bool modal = false,
        bool mutation = false, bool canCast = true, long now = 1001) =>
        intent.Poll(target ?? Target, point ?? TargetPosition, movement ?? Movement, weapon, active, modal, mutation, canCast, now, out _);
    private static NavigationMesh Nav(string json)
    { using var doc = JsonDocument.Parse(json); return NavigationMesh.FromJson(doc.RootElement); }
    public static int Main(string[] args)
    {
        try
        {
            DefaultChoice(); Intents(); Planner();
            Check(args.Length == 1, "exact_original_navigation_argument_required"); OriginalNavigation(args[0]);
            Console.WriteLine($"CLICK_ATTACK PASS checks={_checks}"); return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine("CLICK_ATTACK FAIL " + ex.Message); return 1; }
    }
    private static void DefaultChoice()
    {
        var skills = new[] { Skill(90, 4), Skill(24, 8), Skill(78, 4), Skill(35, 1) };
        var bindings = new CombatTestSkillBinding?[] { new(24, 1), null };
        Check(CombatTestDefaultAttack.TryChoose(skills, bindings, 2, out var choice, out _) && choice?.SkillId == 78 && choice.Level == 1 && choice.Basis == "new_first_compatible_learned_skill", "wrong_weapon_binding_does_not_define_new_default");
        Check(bindings[0] == new CombatTestSkillBinding(24, 1), "default_does_not_rebind_explicit_hud");
        Check(!CombatTestDefaultAttack.WeaponAllowed(8, 2), "explicit_gs24_sword_still_rejected");
        Check(CombatTestDefaultAttack.TryChoose(skills, [new(90, 1), new(78, 1)], 2, out choice, out _) && choice?.SkillId == 90 && choice.Basis == "compatible_player_binding", "first_compatible_bound_slot_preferred");
        Check(CombatTestDefaultAttack.TryChoose(skills.Reverse().ToArray(), [], 2, out choice, out _) && choice?.SkillId == 78, "fallback_independent_of_page_order");
        Check(CombatTestDefaultAttack.TryChoose([Skill(78, 4, 9)], [new(78, 9)], 2, out choice, out _) && choice?.Level == 1, "unexecutable_bound_level_falls_back_to_executable_lv1");
        Check(!CombatTestDefaultAttack.TryChoose(null, [], 2, out _, out _), "incomplete_pages_not_eligible");
        Check(!CombatTestDefaultAttack.TryChoose([], [], 2, out _, out _), "empty_collection_no_default");
        Check(!CombatTestDefaultAttack.TryChoose([Skill(24, 8)], [], 2, out _, out _), "only_wrong_weapon_no_default");
        Check(!CombatTestDefaultAttack.TryChoose([Skill(78, 4), Skill(78, 4)], [], 2, out _, out _), "duplicate_skill_rejected");
        Check(!CombatTestDefaultAttack.TryChoose([Skill(78, 4)], new CombatTestSkillBinding?[10], 2, out _, out _), "oversized_bindings_rejected");
        foreach (var bad in new[] { Skill(78, 4) with { Passive = true }, Skill(78, 4) with { Supported = false }, Skill(78, 4) with { ExecutionKind = "unknown" }, Skill(78, 4) with { MaximumExecutableLevel = 0 }, Skill(78, 4) with { Level = 0 }, Skill(78, 4) with { Name = "" }, Skill(78, 0) })
            Check(!CombatTestDefaultAttack.TryChoose([bad], [], 2, out _, out _), "invalid_or_ineligible_skill_rejected");
        Check(CombatTestDefaultAttack.WeaponAllowed(1 << 15, -1), "unarmed_bit15");
        Check(CombatTestDefaultAttack.WeaponAllowed(-1, 2), "any_known_weapon");
        Check(!CombatTestDefaultAttack.WeaponAllowed(-1, 15) && !CombatTestDefaultAttack.WeaponAllowed(-1, -2), "invalid_weapon_not_any_weapon");
    }
    private static void Intents()
    {
        var intent = new CombatTestClickAttackIntent();
        Check(intent.Click(Target) == CombatTestAttackClick.SelectOnly && !intent.PendingAttack, "first_click_never_arms_cast");
        Check(!intent.Begin(Target with { EntityId = 105002 }, TargetPosition, Destination, Choice, 2, 10, 20, true, 1000), "cannot_begin_unselected_target");
        Check(!intent.Begin(Target, TargetPosition, new(4, 0, 5), Choice, 2, 10, 20, true, 1000), "cannot_begin_out_of_range_endpoint");
        Check(!intent.Begin(Target, TargetPosition, Destination, Choice, 15, 10, 20, true, 1000), "cannot_begin_invalid_weapon");
        Check(!intent.Begin(Target, TargetPosition, Destination, Choice, 2, -1, 20, true, 1000), "cannot_begin_negative_sequence");
        intent = Armed();
        Check(!intent.Begin(Target, TargetPosition, Destination, Choice, 2, 10, 20, true, 1000), "duplicate_begin_refused");
        Check(Poll(intent, Movement with { LastSequence = 9 }) == CombatTestAttackPoll.Waiting, "old_movement_reply_waits");
        Check(Poll(intent, Movement with { Moving = true }) == CombatTestAttackPoll.Waiting, "moving_waits");
        Check(Poll(intent, Movement with { Saved = false }) == CombatTestAttackPoll.Waiting, "unsaved_waits");
        Check(Poll(intent, Movement with { PositionRevision = 19 }) == CombatTestAttackPoll.Waiting, "stale_position_waits");
        Check(Poll(intent, canCast: false) == CombatTestAttackPoll.Waiting && intent.PendingAttack, "readonly_busy_or_freshness_waits_without_rearming");
        Check(intent.Poll(Target, TargetPosition, Movement, 2, true, false, false, true, 1002, out var dispatch) == CombatTestAttackPoll.Ready && dispatch == new CombatTestAttackDispatch(Target, Choice), "saved_current_stop_dispatches_once");
        Check(!intent.PendingAttack && Poll(intent) == CombatTestAttackPoll.None, "retired_before_send_unknown_outcome_never_retries");
        foreach (var m in new[] { Movement with { LastSequence = 11 }, Movement with { Code = "rejected" }, Movement with { CharacterId = 8 }, Movement with { CharacterGeneration = 3 }, Movement with { Session = "other" }, Movement with { GsMap = 104 }, Movement with { ClientMap = 10025 }, Movement with { Position = new(4, 0, 5) }, Movement with { Destination = new(4.7f, 0, 5) }, Movement with { Position = new(4.7f, 0, 5) }, Movement with { Position = new(float.NaN, 0, 5) }, Movement with { Destination = new(float.NaN, 0, 5) }, Movement with { Destination = new(4.65f, 1, 5) }, Movement with { Code = null! } })
        { intent = Armed(); Check(Poll(intent, m) == CombatTestAttackPoll.Retired && !intent.PendingAttack, "mismatched_or_rejected_movement_retires"); }
        foreach (var t in new[] { Target with { CharacterId = 8 }, Target with { CharacterGeneration = 3 }, Target with { EntityId = 105002 }, Target with { TargetGeneration = 2 }, Target with { TargetRevision = 4 }, Target with { AuthenticationEpoch = 5 }, Target with { ViewEpoch = 6 }, Target with { MovementSession = "other" }, Target with { MapEpoch = "new" }, Target with { CombatEpoch = "new" } })
        { intent = Armed(); Check(Poll(intent, target: t) == CombatTestAttackPoll.Retired, "every_target_identity_fence_retires"); }
        intent = Armed(); Check(intent.Poll(null, TargetPosition, Movement, 2, true, false, false, true, 1001, out _) == CombatTestAttackPoll.Retired, "lost_or_dead_target_retires");
        intent = Armed(); Check(intent.Poll(Target, TargetPosition, null, 2, true, false, false, true, 1001, out _) == CombatTestAttackPoll.Retired, "lost_movement_owner_retires");
        intent = Armed(); Check(Poll(intent, point: new(5.01f, 0, 5)) == CombatTestAttackPoll.Retired, "target_position_change_retires");
        intent = Armed(); Check(Poll(intent, weapon: 3) == CombatTestAttackPoll.Retired, "weapon_change_retires");
        intent = Armed(); Check(Poll(intent, active: false) == CombatTestAttackPoll.Retired, "map_scene_retired");
        intent = Armed(); Check(Poll(intent, modal: true) == CombatTestAttackPoll.Retired, "modal_retires");
        intent = Armed(); Check(Poll(intent, mutation: true) == CombatTestAttackPoll.Retired, "foreign_mutation_retires");
        intent = Armed(); Check(Poll(intent, now: 31000) == CombatTestAttackPoll.Retired, "deadline_exact_retires");
        intent = Armed(); Check(Poll(intent, now: 999) == CombatTestAttackPoll.Retired, "backward_clock_retires");
        intent = Armed(); intent.Cancel("ground_click"); Check(Poll(intent) == CombatTestAttackPoll.None && intent.Selected is null, "ground_click_cancels_old_intent");
        intent = Armed(); Check(intent.Click(Target with { EntityId = 105002 }) == CombatTestAttackClick.SelectOnly && !intent.PendingAttack, "new_target_only_selects_and_retires_old_intent");
        intent = Armed(false); Check(Poll(intent, Movement with { Position = new(4.6f, 0, 5), Destination = new(4.6f, 0, 5) }) == CombatTestAttackPoll.Ready, "near_target_no_approach_needed");
    }
    private static void Planner()
    {
        var nav = Nav("{\"vertices\":[0,0,10,0,10,10,0,10],\"indices\":[0,1,2,0,2,3]}");
        Vec3 start = new(1, 0, 5), target = new(5, 0, 5);
        Check(CombatTestAttackPlanner.TryChoose(nav, start, target, out var endpoint), "flat_nav_endpoint_found");
        Check(Math.Abs(Math.Sqrt(CombatTestAttackPlanner.DistanceSquared(endpoint, target)) - .35) < .0001, "preferred_point_keeps_point35_distance");
        Check(nav.Contains(endpoint.X, endpoint.Z) && nav.ContainsSegment(endpoint, target), "endpoint_and_target_los_walkable");
        Check(CombatTestAttackPlanner.TryChoose(nav, new(4.7f, 0, 5), target, out endpoint) && endpoint == new Vec3(4.7f, 0, 5), "near_target_no_movement_endpoint");
        Check(!CombatTestAttackPlanner.TryChoose(nav, start, new(11, 0, 5), out _), "unwalkable_target_no_snap");
        Check(!CombatTestAttackPlanner.TryChoose(nav, new(-1, 0, 5), target, out _), "unwalkable_actor_no_snap");
        Check(!CombatTestAttackPlanner.TryChoose(nav, start, new(float.NaN, 0, 5), out _), "nan_rejected");
        Check(!CombatTestAttackPlanner.TryChoose(nav, start, new(5, 1, 5), out _), "renderer_depth_rejected");
        var disconnected = Nav("{\"vertices\":[0,0,2,0,2,2,0,2,8,8,10,8,10,10,8,10],\"indices\":[0,1,2,0,2,3,4,5,6,4,6,7]}");
        Check(!CombatTestAttackPlanner.TryChoose(disconnected, new(1, 0, 1), new(9, 0, 9), out _), "disconnected_islands_no_straight_line_fallback");
        Check(CombatTestAttackPlanner.MaximumCandidates == 48 && CombatTestAttackPlanner.MaximumCastDistance < .5f, "bounded_candidates_and_host_floor_reserve");
        Check(!CombatTestAttackPlanner.KeepsTargetCenterClear(new(4,0,5),new(6,0,5),target), "path_with_safe_endpoints_must_not_cross_target_center");
        Check(!CombatTestAttackPlanner.KeepsTargetCenterClear(new(4,0,5.09f),new(6,0,5.09f),target), "path_inside_new_center_exclusion_rejected");
        Check(CombatTestAttackPlanner.KeepsTargetCenterClear(new(4,0,5.11f),new(6,0,5.11f),target), "path_outside_new_center_exclusion_allowed");
        Check(CombatTestAttackPlanner.KeepsTargetCenterClear(new(4.65f,0,5),new(4.65f,0,5),target), "zero_length_safe_segment_allowed");
        Check(!CombatTestAttackPlanner.KeepsTargetCenterClear(new(float.NaN,0,5),target,target), "nonfinite_center_distance_rejected");
    }
    private static void OriginalNavigation(string path)
    {
        byte[] bytes = File.ReadAllBytes(path);
        Check(bytes.Length == 48208 && Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() == "554b8fee65899f0d2719b07ccbf88c0ef31923591c63219510ca8590ba57bb47", "original_105_navigation_exact_bytes");
        var nav = NavigationMesh.Load(path);
        Check(nav.IsNative && nav.PolygonCount == 1225, "original_native_polygons_loaded");
        Vec3 arrival = new(43.047934f, 0, 50.666993f);
        Vec3[] targets = [new(42.62778f, 0, 48.60556f), new(44.8125f, 0, 51.82084f), new(46.375f, 0, 53.30834f), new(39.5f, 0, 53.09f), new(40.29583f, 0, 47.15417f)];
        foreach (var target in targets)
        {
            Check(CombatTestAttackPlanner.TryChoose(nav, arrival, target, out var endpoint), "original_five_monster_endpoint_found");
            Check(CombatTestAttackPlanner.InRange(endpoint, target) && nav.Contains(endpoint.X, endpoint.Z) && nav.ContainsSegment(endpoint, target), "original_endpoint_reach_and_los");
            var route = nav.FindPath(arrival, endpoint); Check(route is { Count: > 0 }, "original_approach_path_exists");
            var prior = arrival;
            foreach (var p in route!) { Check(nav.ContainsSegment(prior, p), "original_route_segment_walkable"); Check(CombatTestAttackPlanner.KeepsTargetCenterClear(prior, p, target), "original_route_never_crosses_new_target_center_disk"); prior = p; }
            Check(CombatTestAttackPlanner.DistanceSquared(prior, endpoint) < 1e-8, "original_route_reaches_exact_endpoint");
        }
    }
}
