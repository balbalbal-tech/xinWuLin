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
// NEW general target-feedback admission. These are synthetic envelope tests,
// not native animation, image or real gameplay evidence.
CombatTestLearnedExecutionSkill Known(int id=78)=>new(id,1,1,true,false,"test-proxy-single-impact",4,11000+id);
CombatTestState Learned(CombatTestState state,IReadOnlyList<CombatTestLearnedExecutionSkill> skills,int weapon=2)
{
    string text=string.Join("\n",skills.OrderBy(s=>s.SkillId).Select(s=>s.SkillId.ToString(System.Globalization.CultureInfo.InvariantCulture)+":"+s.Level.ToString(System.Globalization.CultureInfo.InvariantCulture)));
    return state with{LearnedSkillCount=skills.Count,SkillCatalogSha256=new string('e',64),
        LearnedSkillsSha256=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(text))).ToLowerInvariant(),EquippedWeaponType=weapon};
}
CombatTestLearnedExecutionContext? Context(CombatTestLearnedExecutionSkill skill)=>
    CombatTestLearnedExecutionContext.Capture(Learned(baseline,[skill]),"movement",[skill],skill.SkillId);
CombatTestVisualReceipts GeneralFresh(CombatTestState? seed=null)
{
    var r=new CombatTestVisualReceipts();Require(r.Bind(binding));Require(r.ObserveSnapshot(binding,seed??Learned(baseline,[Known()])));return r;
}
CombatTestReply GeneralReply(int id=78,bool miss=false,bool lethal=false)
{
    var reply=Reply(miss:miss,lethal:lethal,skill:id);
    return reply with{State=Learned(reply.State!,[Known(id)])};
}
foreach(int id in new[]{24,78,46,136,2148,131,39})
foreach(var outcome in new[]{"hit","miss","death"})
Check($"learned_skill_{id}_{outcome}_target_feedback_independent_of_fx_catalog",()=>
{
    var skill=Known(id);var r=GeneralFresh(Learned(baseline,[skill]));var ctx=Context(skill);Require(ctx is not null);
    Require(r.TryConsume(binding,GeneralReply(id,outcome=="miss",outcome=="death"),command with{SkillId=id},ctx,out var batch),r.Diagnostic);
    Require(batch.SkillId==id&&batch.TargetDied==(outcome=="death"));
});
foreach(int index in Enumerable.Range(0,5))
Check($"current_original_target_{index}_receives_general_feedback_batch",()=>
{
    var reply=GeneralReply();long target=105001+index;
    var combat=reply.State!.Combat!;
    var changed=monsters.Select((m,i)=>i==index?m with{Hp=75,Revision=2}:m).ToArray();
    reply=reply with{State=reply.State with{Combat=combat with{Monsters=changed,Events=combat.Events.Select(e=>e with{TargetId=target}).ToArray()}}};
    var r=GeneralFresh();Require(r.TryConsume(binding,reply,command with{SkillId=78,TargetId=target},Context(Known()),out var batch),r.Diagnostic);
    Require(batch.TargetId==target&&batch.TargetModelPath.EndsWith(changed[index].ModelResource+".gltf",StringComparison.Ordinal));
});
foreach(var id in new[]{35,36,39,78})Check($"production_missing_context_{id}_rejected",()=>
{
    var r=GeneralFresh();Require(!r.TryConsume(binding,GeneralReply(id),command with{SkillId=id},null,out _));
    Require(r.Watermark==4);
});
foreach(var (name,skill) in new[]{
    ("passive",Known() with{Passive=true}), ("unsupported",Known() with{Supported=false}),
    ("unknown_execution",Known() with{ExecutionKind="other"}), ("wrong_weapon",Known() with{WeaponRequirementMask=8}),
    ("zero_mask",Known() with{WeaponRequirementMask=0}), ("no_level",Known() with{Level=0}),
    ("too_many_levels",Known() with{Level=256}), ("max_exceeds_learned",Known() with{MaximumExecutableLevel=2}),
    ("max_zero",Known() with{MaximumExecutableLevel=0})})
Check("context_rejects_"+name,()=>Require(Context(skill) is null));
Check("context_rejects_partial_skill_pages",()=>Require(CombatTestLearnedExecutionContext.Capture(
    Learned(baseline,[Known(),Known(79)]),"movement",[Known()],78) is null));
Check("context_rejects_duplicate_skill_ids",()=>Require(CombatTestLearnedExecutionContext.Capture(
    Learned(baseline,[Known(),Known()]),"movement",[Known(),Known()],78) is null));
Check("context_rejects_learned_hash_mismatch",()=>Require(CombatTestLearnedExecutionContext.Capture(
    Learned(baseline,[Known()]) with{LearnedSkillsSha256=new string('f',64)},"movement",[Known()],78) is null));
Check("context_rejects_unknown_requested_skill",()=>Require(CombatTestLearnedExecutionContext.Capture(
    Learned(baseline,[Known()]),"movement",[Known()],79) is null));
Check("context_rejects_disabled_state",()=>Require(CombatTestLearnedExecutionContext.Capture(
    Learned(baseline,[Known()]) with{Enabled=false},"movement",[Known()],78) is null));
Check("context_rejects_foreign_policy",()=>Require(CombatTestLearnedExecutionContext.Capture(
    Learned(baseline,[Known()]) with{PolicyId="other"},"movement",[Known()],78) is null));
Check("context_rejects_empty_session",()=>Require(CombatTestLearnedExecutionContext.Capture(
    Learned(baseline,[Known()]),"",[Known()],78) is null));
Check("context_owns_immutable_skill_after_collection_change",()=>
{
    var skills=new[]{Known()};var ctx=CombatTestLearnedExecutionContext.Capture(Learned(baseline,skills),"movement",skills,78);
    skills[0]=Known() with{Supported=false};Require(ctx?.Skill.Supported==true);
});
foreach(var (name,change) in new (string,Func<CombatTestState,CombatTestState>)[]{
    ("catalog",s=>s with{SkillCatalogSha256=new string('f',64)}),
    ("learned_hash",s=>s with{LearnedSkillsSha256=new string('f',64)}),
    ("weapon",s=>s with{EquippedWeaponType=3}),
    ("learned_count",s=>s with{LearnedSkillCount=2})})
Check("production_context_rejects_changed_"+name,()=>
{
    var r=GeneralFresh();var reply=GeneralReply();reply=reply with{State=change(reply.State!)};
    Require(!r.TryConsume(binding,reply,command with{SkillId=78},Context(Known()),out _));Require(r.Watermark==4);
});
Check("production_context_rejects_different_owned_skill",()=>Require(!GeneralFresh().TryConsume(binding,
    GeneralReply(79),command with{SkillId=79},Context(Known()),out _)));
Check("production_context_rejects_excess_level",()=>Require(!GeneralFresh().TryConsume(binding,
    GeneralReply(),command with{SkillId=78,SkillLevel=2},Context(Known()),out _)));
Check("production_context_missing_then_present_never_replays",()=>
{
    var r=GeneralFresh();var reply=GeneralReply();var cmd=command with{SkillId=78};
    Require(!r.TryConsume(binding,reply,cmd,null,out _));Require(!r.TryConsume(binding,reply,cmd,Context(Known()),out _));
});
Check("production_generic_saved_reply_repeated_never_replays",()=>
{
    var r=GeneralFresh();var reply=GeneralReply();var cmd=command with{SkillId=78};var ctx=Context(Known());
    Require(r.TryConsume(binding,reply,cmd,ctx,out _));Require(!r.TryConsume(binding,reply,cmd,ctx,out _));
});
Check("production_context_rejects_wrong_owner",()=>
{
    var ctx=CombatTestLearnedExecutionContext.Capture(Learned(baseline,[Known()]) with{CharacterId=20},"movement",[Known()],78);
    Require(!GeneralFresh().TryConsume(binding,GeneralReply(),command with{SkillId=78},ctx,out _));
});
Check("production_context_rejects_wrong_before_revision",()=>
{
    var ctx=CombatTestLearnedExecutionContext.Capture(Learned(baseline,[Known()]) with{Revision=0},"movement",[Known()],78);
    Require(!GeneralFresh().TryConsume(binding,GeneralReply(),command with{SkillId=78},ctx,out _));
});

// Source identity is an explicit carried value; missing/wrong art identity
// remains eligible for target feedback, but may not borrow a caster FX binding.
foreach(var (gs,client) in new[]{(35,11069),(36,11070),(39,11073)})
Check($"legacy_fixture_explicit_source_identity_{gs}",()=>
{
    var r=Fresh();Require(r.TryConsume(binding,Reply(skill:gs),command with{SkillId=gs},out var batch));
    Require(batch.SourceClientSkillId==client&&batch.ExecutionKind=="test-proxy-single-impact");
});
foreach(int client in new[]{0,11073,11070})
Check($"production_source_identity_{client}_carried_without_guessing",()=>
{
    var skill=Known(39) with{SourceClientSkillId=client};var r=GeneralFresh(Learned(baseline,[skill]));
    var ctx=Context(skill);Require(ctx is not null);
    Require(r.TryConsume(binding,GeneralReply(39),command with{SkillId=39},ctx,out var batch));
    Require(batch.SourceClientSkillId==client&&batch.ExecutionKind==skill.ExecutionKind);
});
Check("production_weituo38_learned_source_identity11072",()=>
{
    var skill=Known(38) with{SourceClientSkillId=11072,WeaponRequirementMask=1};
    var before=Learned(baseline,[skill]) with{EquippedWeaponType=0};var r=GeneralFresh(before);
    var ctx=CombatTestLearnedExecutionContext.Capture(before,"movement",[skill],38);Require(ctx is not null);
    var reply=GeneralReply(38);reply=reply with{State=reply.State! with{EquippedWeaponType=0}};
    Require(r.TryConsume(binding,reply,command with{SkillId=38},ctx,out var batch));
    Require(batch.SkillId==38&&batch.SourceClientSkillId==11072&&batch.ExecutionKind=="test-proxy-single-impact");
});
Check("production_ranmu27_learned_source_identity11037",()=>
{
    var skill=Known(27) with{SourceClientSkillId=11037,WeaponRequirementMask=8};
    var before=Learned(baseline,[skill]) with{EquippedWeaponType=3};var r=GeneralFresh(before);
    var ctx=CombatTestLearnedExecutionContext.Capture(before,"movement",[skill],27);Require(ctx is not null);
    var reply=GeneralReply(27);reply=reply with{State=reply.State! with{EquippedWeaponType=3}};
    Require(r.TryConsume(binding,reply,command with{SkillId=27},ctx,out var batch));
    Require(batch.SkillId==27&&batch.SourceClientSkillId==11037&&batch.ExecutionKind=="test-proxy-single-impact");
});
Check("production_tumo2359_learned_source_identity1038",()=>
{
    var skill=Known(2359) with{SourceClientSkillId=1038,WeaponRequirementMask=8};
    var before=Learned(baseline,[skill]) with{EquippedWeaponType=3};var r=GeneralFresh(before);
    var ctx=CombatTestLearnedExecutionContext.Capture(before,"movement",[skill],2359);Require(ctx is not null);
    var reply=GeneralReply(2359);reply=reply with{State=reply.State! with{EquippedWeaponType=3}};
    Require(r.TryConsume(binding,reply,command with{SkillId=2359},ctx,out var batch));
    Require(batch.SkillId==2359&&batch.SourceClientSkillId==1038&&batch.ExecutionKind=="test-proxy-single-impact");
});
Console.WriteLine($"Passed {passed} pure receipt checks. No Godot, source asset loading, pixels, audio, or Host execution is covered.");

Console.WriteLine("COMBAT_TEST_VISUAL_RECEIPTS_PASS " + passed);
