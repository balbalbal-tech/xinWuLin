using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Shared;

int passed = 0;
if (args.Length != 2 || args[0] != "--repository-root") throw new ArgumentException("--repository-root required");
void Check(string name, Action test) { test(); Console.WriteLine("PASS " + name); passed++; }
void Require(bool value, string message = "assertion") { if (!value) throw new Exception(message); }
CompiledSourceIdentity.Verify(Path.GetFullPath(args[1]), (value, name) => Check(name, () => Require(value, name)));
var binding = new CombatTestViewBinding(1, 1, 10, 1, "movement", "map", 105, 10008);
var monsters = new[] { "小白兔", "小灰兔", "小黑兔", "无赖", "小野猪" }.Select((name, index) => new CombatTestMonsterSnapshot
{
    EntityId = 105001 + index, Generation = 1, Revision = 1, TemplateKey = name, Name = name,
    SourceKey = "sort" + index, ModelResource = CombatTestMonsterProjection.ModelForTemplate(name)!,
    Position = new Vec3 { X = index, Y = 0, Z = 0 }, Level = 1, Hp = 100, MaxHp = 100
}).ToArray();
var baseline = new CombatTestState
{
    CharacterId = 10, Generation = 1, ActorRevision = 1, PlayerRevision = 1, Revision = 1, Enabled = true,
    Map = 105, Hp = 100, MaxHp = 100, Mana = 100,
    Combat = new CombatTestCombatSnapshot
    {
        Epoch = new string('c', 32), RulesSha256 = new string('a', 64), SourceCatalogSha256 = new string('b', 64),
        GsMap = 105, ClientMap = 10008, Monsters = monsters, ServerTimeMs = 1000
    }
};
var command = new CombatTestActionRequest
{
    RequestId = new string('a', 32), OperationId = new string('b', 32), Action = "cast-skill", Generation = 1,
    ExpectedActorRevision = 1, ExpectedPlayerRevision = 1, ExpectedTestRevision = 1,
    MovementSession = "movement", CombatEpoch = baseline.Combat!.Epoch, SkillId = 35, SkillLevel = 1,
    TargetId = 105001, TargetGeneration = 1, ExpectedTargetRevision = 1
};
CombatTestVisualReceipts Fresh(bool seed = true)
{
    var receipts = new CombatTestVisualReceipts(); Require(receipts.Bind(binding));
    if (seed) Require(receipts.ObserveSnapshot(binding, baseline)); return receipts;
}
CombatTestReply Reply(bool miss = false, bool lethal = false, bool retaliate = false, bool playerDeath = false, int skill = 35)
{
    int hp = lethal ? 0 : miss ? 100 : 75, playerHp = playerDeath ? 0 : retaliate ? 90 : 100;
    var events = new List<CombatTestCombatEvent>();
    void Add(string kind, int damage, int before, int after, int playerBefore = 100, int playerAfter = 100) =>
        events.Add(new(events.Count + 1, command.OperationId, kind, skill, 1, 105001, 1,
            damage, before, after, playerBefore, playerAfter, 100, 90, 1000));
    Add("Cast", 0, 100, 100); Add(miss ? "Miss" : "Damage", miss ? 0 : 100 - hp, 100, hp);
    if (!miss) Add("Hurt", 0, hp, hp);
    if (lethal) Add("Death", 0, 0, 0);
    else if (retaliate || playerDeath) Add(playerDeath ? "PlayerDeath" : "Retaliation", 100 - playerHp, hp, hp, 100, playerHp);
    Add("Completed", 0, hp, hp, playerHp, playerHp);
    var targets = monsters.Select((m, i) => i == 0 ? m with { Revision = 2, Hp = hp, Lifecycle = lethal ? "dead" : "alive" } : m).ToArray();
    var state = baseline with { ActorRevision = 2, PlayerRevision = 2, Revision = 2, Hp = playerHp, Mana = 90,
        Combat = baseline.Combat! with { Monsters = targets, Events = events, LastEventId = events.Count } };
    return new() { RequestId = command.RequestId, RequestOpcode = CombatTestOp.Command, Accepted = true, Saved = true, State = state };
}
CombatTestReply Events(CombatTestReply reply, Func<CombatTestCombatEvent[], CombatTestCombatEvent[]> change)
{
    var state = reply.State ?? throw new Exception("fixture_state");
    var combat = state.Combat ?? throw new Exception("fixture_combat");
    var events = change(combat.Events.ToArray());
    return reply with { State = state with { Combat = combat with { Events = events } } };
}
void Refuse(string name, CombatTestReply reply, CombatTestActionRequest? request = null) => Check(name, () =>
{
    var receipts = Fresh(); Require(!receipts.TryConsume(binding, reply, request ?? command, out _), name);
});

foreach (int skill in new[] { 35, 36 })
foreach (var shape in new[] { ("hit", false, false, false, false), ("miss", true, false, false, false),
    ("death", false, true, false, false), ("retaliation", false, false, true, false),
    ("miss_retaliation", true, false, true, false), ("player_death", false, false, false, true) })
Check($"skill{skill}_{shape.Item1}_exact_live_batch", () =>
{
    var receipts = Fresh(); var reply = Reply(shape.Item2, shape.Item3, shape.Item4, shape.Item5, skill);
    Require(receipts.TryConsume(binding, reply, command with { SkillId = skill }, out var batch), receipts.Diagnostic);
    Require(batch.SkillId == skill && batch.TargetGeneration == 1 && batch.TargetDied == shape.Item3);
    Require(receipts.Watermark == reply.State!.Combat!.LastEventId);
});
Check("initial_snapshot_suppresses_all_events", () =>
{
    var receipts = Fresh(false); var reply = Reply();
    Require(!receipts.TryConsume(binding, reply, command, out _)); Require(receipts.Watermark == 4);
});
Check("duplicate_reply_never_replays", () =>
{
    var receipts = Fresh(); Require(receipts.TryConsume(binding, Reply(), command, out _));
    Require(!receipts.TryConsume(binding, Reply(), command, out _)); Require(receipts.Watermark == 4);
});
Check("recovery_read_consumes_unknown_result", () =>
{
    var receipts = Fresh(); Require(receipts.ObserveSnapshot(binding, Reply().State!));
    Require(!receipts.TryConsume(binding, Reply(), command, out _));
});
Check("read_reply_has_no_command_animation", () =>
{
    var receipts = Fresh(); Require(!receipts.TryConsume(binding, Reply() with { RequestOpcode = CombatTestOp.StateRequest }, null, out _));
    Require(receipts.Watermark == 4);
});
Refuse("replayed_command", Reply() with { WasReplay = true });
Refuse("unsaved_command", Reply() with { Saved = false });
Refuse("rejected_command", Reply() with { Accepted = false });
Refuse("request_id_mismatch", Reply() with { RequestId = new string('d', 32) });
Refuse("wrong_action", Reply(), command with { Action = "reset-monsters" });
Refuse("wrong_character_generation", Reply(), command with { Generation = 2 });
Refuse("wrong_movement_session", Reply(), command with { MovementSession = "old" });
Refuse("wrong_combat_epoch", Reply(), command with { CombatEpoch = new string('d', 32) });
Refuse("wrong_actor_revision", Reply(), command with { ExpectedActorRevision = 2 });
Refuse("wrong_player_revision", Reply(), command with { ExpectedPlayerRevision = 2 });
Refuse("regressed_actor_revision", Reply(), command with { ExpectedActorRevision = 0 });
Refuse("regressed_player_revision", Reply(), command with { ExpectedPlayerRevision = 0 });
Check("independent_movement_owner_watermarks_preserve_live_cast", () =>
{
    var receipts = Fresh(); var reply = Reply();
    reply = reply with { State = reply.State! with { ActorRevision = 4, PlayerRevision = 5 } };
    Require(receipts.TryConsume(binding, reply, command with { ExpectedActorRevision = 3, ExpectedPlayerRevision = 4 }, out _), receipts.Diagnostic);
});
Refuse("wrong_test_revision", Reply(), command with { ExpectedTestRevision = 2 });
Refuse("wrong_target_generation", Reply(), command with { TargetGeneration = 2 });
Refuse("wrong_target_revision", Reply(), command with { ExpectedTargetRevision = 2 });
Refuse("unsupported_skill", Reply(), command with { SkillId = 37 });
Refuse("unmatched_operation", Reply(), command with { OperationId = new string('d', 32) });
Refuse("missing_cast", Events(Reply(), e => e[1..]));
Refuse("missing_completed", Events(Reply(), e => e[..^1]));
Refuse("duplicate_hurt_id", Events(Reply(), e => { e[2] = e[2] with { EventId = 2 }; return e; }));
Refuse("reordered_hurt_damage", Events(Reply(), e => { (e[1], e[2]) = (e[2], e[1]); return e; }));
Refuse("wrong_event_target_generation", Events(Reply(), e => { e[2] = e[2] with { TargetGeneration = 2 }; return e; }));
Refuse("wrong_event_target_id", Events(Reply(), e => { e[2] = e[2] with { TargetId = 105002 }; return e; }));
Refuse("wrong_event_skill", Events(Reply(), e => { e[1] = e[1] with { SkillId = 36 }; return e; }));
Refuse("wrong_event_time", Events(Reply(), e => { e[1] = e[1] with { ServerTimeMs = 999 }; return e; }));
Refuse("wrong_damage_pair", Events(Reply(), e => { e[1] = e[1] with { Damage = 26 }; return e; }));
Refuse("zero_damage_must_not_hurt", Events(Reply(), e => { e[1] = e[1] with { Damage = 0 }; return e; }));
Refuse("hurt_requires_damage", Events(Reply(), e => { e[1] = e[1] with { Kind = "Miss", Damage = 0 }; return e; }));
Refuse("death_requires_lethal_damage", Events(Reply(), e => { e[2] = e[2] with { Kind = "Death" }; return e; }));
Refuse("lethal_requires_death_receipt", Events(Reply(lethal: true), e => { e[3] = e[3] with { Kind = "Hurt" }; return e; }));
Refuse("unknown_phase_is_not_a_visual", Events(Reply(), e => { e[2] = e[2] with { Kind = "Whatever" }; return e; }));
Refuse("inconsistent_mana_is_not_a_visual", Events(Reply(), e => { e[1] = e[1] with { ManaAfter = 91 }; return e; }));
Check("stale_view_does_not_consume_current_receipt", () =>
{
    var receipts = Fresh(); Require(!receipts.TryConsume(binding with { ViewEpoch = 2 }, Reply(), command, out _));
    Require(receipts.Watermark == 0); Require(receipts.TryConsume(binding, Reply(), command, out _));
});
Check("stale_authentication_does_not_consume", () =>
{
    var receipts = Fresh(); Require(!receipts.TryConsume(binding with { AuthenticationEpoch = 2 }, Reply(), command, out _));
    Require(receipts.Watermark == 0);
});
Check("retirement_rejects_old_response", () =>
{
    var receipts = Fresh(); receipts.Retire(); Require(!receipts.TryConsume(binding, Reply(), command, out _));
});
Check("malformed_live_sequence_is_consumed_without_retry", () =>
{
    var receipts = Fresh(); Require(!receipts.TryConsume(binding, Events(Reply(), e => { e[2] = e[2] with { Kind = "Fake" }; return e; }), command, out _));
    Require(receipts.Watermark == 4); Require(!receipts.TryConsume(binding, Reply(), command, out _));
});
Console.WriteLine($"Passed {passed} pure receipt checks. No Godot, source asset loading, pixels, audio, or Host execution is covered.");

Console.WriteLine("COMBAT_TEST_VISUAL_RECEIPTS_PASS " + passed);
