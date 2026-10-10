using Jianxia2.Client.Business;
using Jianxia2.Shared;

int checks = 0;
void Check(bool pass, string name)
{ if (!pass) throw new InvalidOperationException(name); checks++; Console.WriteLine("PASS " + name); }
if (args.Length != 2 || args[0] != "--repository-root") throw new ArgumentException("--repository-root PATH required");
CompiledSourceIdentity.Verify(Path.GetFullPath(args[1]), Check);
var scope = new CombatTestViewBinding(1, 1, 7, 1, "movement-one", "map-one", 105, 10008);
string[] templates = ["小白兔", "小灰兔", "小黑兔", "无赖", "小野猪"];
CombatTestState Snapshot(long revision = 1, int generation = 1) => new()
{
    CharacterId = scope.CharacterId, Generation = scope.CharacterGeneration, Enabled = true, Map = 105,
    Revision = revision, ActorRevision = revision, PlayerRevision = revision,
    Combat = new()
    {
        Epoch = new string('a', 32), GsMap = 105, ClientMap = 10008,
        RulesSha256 = new string('b', 64), SourceCatalogSha256 = new string('c', 64),
        Monsters = templates.Select((name, index) => new CombatTestMonsterSnapshot
        {
            EntityId = 105001 + index, Generation = generation, Revision = 1, TemplateKey = name,
            SourceKey = "sort" + index, Name = name, ModelResource = CombatTestMonsterProjection.ModelForTemplate(name)!,
            Position = new(40 + index, 0, 50 + index), Level = 2, Hp = 20 + index, MaxHp = 20 + index
        }).ToArray()
    }
};
CombatTestCombatSnapshot Combat(CombatTestState state) => state.Combat ?? throw new InvalidOperationException("fixture_combat_missing");
CombatTestState ChangeMonster(CombatTestState state, Func<CombatTestMonsterSnapshot, CombatTestMonsterSnapshot> change) =>
    state with { Combat = Combat(state) with { Monsters = Combat(state).Monsters.Select((m, i) => i == 0 ? change(m) : m).ToArray() } };
var projection = new CombatTestMonsterProjection();
CombatTestMonsterFrame CurrentFrame() => projection.Frame ?? throw new InvalidOperationException("admitted_frame_missing");
Check(!projection.TryApply(scope, Snapshot()), "snapshot_cannot_establish_ownership");
Check(projection.Bind(scope), "explicit_admitted_view_binding");
var first = Snapshot();
Check(projection.TryApply(scope, first), "five_authoritative_monsters_admitted");
Check(CurrentFrame().Monsters.Count == 5, "exact_five_original_model_bindings");
for (int i = 0; i < 5; i++)
{
    var actual = CurrentFrame().Monsters[i]; var server = Combat(first).Monsters[i];
    Check(actual.EntityId == server.EntityId && actual.Generation == server.Generation && actual.Revision == server.Revision, "server_identity_" + i);
    Check(actual.Name == server.Name && actual.Position == server.Position && actual.Hp == server.Hp && actual.MaxHp == server.MaxHp && actual.Level == server.Level, "server_values_" + i);
    Check(actual.ModelPath == "res://assets/characters/" + server.ModelResource + ".gltf", "original_model_path_" + i);
    Check(actual.HeadingDegrees is null && actual.Moving is null, "missing_wire_heading_and_motion_not_fabricated_" + i);
}
Check(projection.TryApply(scope, first), "same_snapshot_is_idempotent");
var selected = projection.Target(105001)!;
Check(projection.Select(scope, selected) && projection.Selected == selected, "select_only_existing_live_target");
Check(Combat(first).Monsters[0].Hp == 20 && Combat(first).Monsters[0].Revision == 1, "selection_does_not_mutate_server_input");
Check(projection.Target(999999) is null, "unknown_id_not_created");
var before = projection.Frame;
foreach (var other in new[] { scope with { AuthenticationEpoch = 2 }, scope with { ViewEpoch = 2 },
    scope with { CharacterId = 8 }, scope with { CharacterGeneration = 2 }, scope with { MovementSession = "old-session" },
    scope with { MapEpoch = "old-map" }, scope with { GsMap = 100 }, scope with { ClientMap = 10025 } })
{
    Check(!projection.TryApply(other, Snapshot(100)), "late_context_rejected_" + checks);
    Check(ReferenceEquals(projection.Frame, before) && projection.Selected == selected, "late_context_preserves_current_scene_" + checks);
    Check(!projection.Select(other, null) && projection.Selected == selected, "old_context_cannot_clear_new_selection_" + checks);
}
foreach (var malformed in new CombatTestState[]
{
    first with { CharacterId = 8 }, first with { Generation = 2 }, first with { Map = 100 },
    first with { Enabled = false }, first with { PolicyId = "ordinary" }, first with { Combat = null },
    first with { Combat = Combat(first) with { GsMap = 100 } },
    first with { Combat = Combat(first) with { ClientMap = 10025 } },
    first with { Combat = Combat(first) with { PolicyId = "unknown-combat" } },
    first with { Combat = Combat(first) with { Epoch = "invalid" } },
    first with { Combat = Combat(first) with { RulesSha256 = "invalid" } },
    first with { Combat = Combat(first) with { SourceCatalogSha256 = "invalid" } },
    first with { Combat = Combat(first) with { Monsters = Combat(first).Monsters.Take(4).ToArray() } },
    first with { Combat = Combat(first) with { Monsters = [..Combat(first).Monsters, Combat(first).Monsters[0]] } },
    ChangeMonster(first, m => m with { EntityId = 105002 }),
    ChangeMonster(first, m => m with { SourceKey = "sort1" }),
    ChangeMonster(first, m => m with { ModelResource = "../placeholder" }),
    ChangeMonster(first, m => m with { ModelResource = "monster_10026" }),
    ChangeMonster(first, m => m with { TemplateKey = "unknown" }),
    ChangeMonster(first, m => m with { Position = new(float.NaN, 0, 0) }),
    ChangeMonster(first, m => m with { Position = new(0, 1, 0) }),
    ChangeMonster(first, m => m with { Hp = -1 }), ChangeMonster(first, m => m with { Hp = 21 }),
    ChangeMonster(first, m => m with { MaxHp = 0 }), ChangeMonster(first, m => m with { Generation = 0 }),
    ChangeMonster(first, m => m with { Revision = 0 }), ChangeMonster(first, m => m with { Hp = 0 }),
    ChangeMonster(first, m => m with { Lifecycle = "dead" }), ChangeMonster(first, m => m with { Name = "" })
})
{
    Check(!projection.TryApply(scope, malformed), "malformed_projection_rejected_" + checks);
    Check(ReferenceEquals(projection.Frame, before) && projection.Selected == selected, "atomic_rejection_preserves_frame_" + checks);
}
Check(projection.TryApply(scope, first with { PlayerRevision = 2 }), "independent_player_revision_can_advance_without_test_revision");
Check(projection.TryApply(scope, first with { PlayerRevision = 2, ActorRevision = 2 }), "independent_actor_revision_can_advance_without_test_revision");
Check(CurrentFrame().PlayerRevision == 2 && CurrentFrame().ActorRevision == 2 && CurrentFrame().StateRevision == 1, "independent_owner_revision_cursors_preserved");
Check(!projection.TryApply(scope, ChangeMonster(first with { PlayerRevision = 2, ActorRevision = 2 }, m => m with { Hp = 19, Revision = 2 })), "same_test_revision_rejects_changed_monster_content");
Check(CurrentFrame().Monsters[0].Hp == 20, "same_test_conflict_preserves_authoritative_projection");
var wounded = ChangeMonster(Snapshot(2), m => m with { Hp = 12, Revision = 2 });
Check(projection.TryApply(scope, wounded), "authoritative_damage_snapshot_projected");
Check(CurrentFrame().Monsters[0].Hp == 12 && projection.Selected!.TargetRevision == 2, "selection_reference_refreshes_without_sending_any_intent");
Check(!projection.Select(scope, selected), "old_target_revision_selection_rejected");
Check(!projection.TryApply(scope, first) && CurrentFrame().Monsters[0].Hp == 12, "old_reply_cannot_restore_hp");
var current = projection.Frame;
Check(!projection.TryApply(scope, ChangeMonster(Snapshot(3), m => m with { Hp = 11, Revision = 2 })), "same_target_revision_conflict_rejected");
Check(!projection.TryApply(scope, wounded with { Combat = Combat(wounded) with { LastEventId = 1 } }), "same_state_revision_conflict_rejected");
Check(!projection.TryApply(scope, Snapshot(3) with { Combat = Combat(Snapshot(3)) with { Epoch = new string('d', 32) } }), "epoch_cannot_replace_current_scene");
Check(ReferenceEquals(projection.Frame, current), "all_conflicts_are_atomic");
var dead = ChangeMonster(Snapshot(3), m => m with { Hp = 0, Revision = 3, Lifecycle = "dead" });
Check(projection.TryApply(scope, dead) && !CurrentFrame().Monsters[0].Alive, "server_death_is_projected");
Check(projection.Selected is null && projection.Target(105001) is null, "dead_target_is_not_selectable");
Check(projection.TryApply(scope, Snapshot(4, 2)), "higher_server_generation_allows_positive_revision_reset");
Check(projection.Selected is null && projection.Target(105001)!.TargetGeneration == 2, "reset_does_not_select_replacement_automatically");
Check(!projection.TryApply(scope, Snapshot(5, 1)), "old_generation_cannot_restore_target_even_with_higher_state_revision");
var mutable = Snapshot(5, 2); var input = Combat(mutable).Monsters.ToArray(); mutable = mutable with { Combat = Combat(mutable) with { Monsters = input } };
Check(projection.TryApply(scope, mutable), "array_input_admitted");
input[0] = input[0] with { Hp = 0, Lifecycle = "dead" };
Check(CurrentFrame().Monsters[0].Hp == 20, "defensive_projection_detaches_caller_list");
Check(CurrentFrame().Monsters is System.Collections.ObjectModel.ReadOnlyCollection<CombatTestMonsterPresentation>, "frame_collection_is_read_only");
projection.Retire();
Check(projection.Frame is null && projection.Selected is null, "retirement_drops_presentations_and_selection");
Check(!projection.TryApply(scope, Snapshot(999)) && projection.Frame is null, "late_reply_after_retirement_cannot_recreate_scene");
var replacement = scope with { ViewEpoch = 2, MapEpoch = "map-two", MovementSession = "movement-two" };
Check(projection.Bind(replacement), "replacement_scene_bound_explicitly");
var replacementState = Snapshot(6) with { Combat = Combat(Snapshot(6)) with { Epoch = new string('d', 32) } };
Check(projection.TryApply(replacement, replacementState), "new_scene_accepts_new_server_combat_epoch");
Check(!projection.TryApply(scope, Snapshot(999)), "old_scene_late_reply_cannot_modify_replacement");
Check(!projection.Select(replacement, selected), "old_scene_target_ref_cannot_select_replacement");
Check(!projection.Bind(scope with { AuthenticationEpoch = 0 }) && projection.Frame is null && projection.Selected is null, "invalid_local_bind_retires_old_scene");
Check(!projection.TryApply(replacement, replacementState), "late_reply_after_invalid_local_bind_cannot_restore_frame");
Check(projection.Bind(replacement) && projection.TryApply(replacement, replacementState), "local_reentry_can_bind_again");
Check(!projection.Bind(replacement with { GsMap = 100, ClientMap = 10025 }) && projection.Frame is null, "leaving_test_map_via_bind_retires_monsters");
Check(!projection.TryApply(replacement, replacementState), "field_reply_after_town_transition_cannot_restore_monsters");
Console.WriteLine("COMBAT_TEST_MONSTER_PROJECTION_PASS " + checks);
