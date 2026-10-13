using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Shared;

int passed = 0;
if (args.Length != 2 || args[0] != "--repository-root") throw new ArgumentException("--repository-root required");
void Check(string name, Action test) { test(); Console.WriteLine("PASS " + name); passed++; }
void Require(bool value, string message = "assertion") { if (!value) throw new Exception(message); }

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
CombatTestReply Events(CombatTestReply reply, Func<CombatTestCombatEvent[], CombatTestCombatEvent[]> change)
{
    var state = reply.State ?? throw new Exception("fixture_state");
    var combat = state.Combat ?? throw new Exception("fixture_combat");
    var events = change(combat.Events.ToArray());
    return reply with { State = state with { Combat = combat with { Events = events } } };
}
var skill = new CombatTestLearnedExecutionSkill(2439,1,1,true,false,"test-proxy-circle-pulse",-1,11392);
var hash=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("2439:1"))).ToLowerInvariant();
baseline=baseline with {SkillCatalogSha256=new string('d',64),LearnedSkillsSha256=hash,LearnedSkillCount=1};
command=command with {SkillId=2439};
CombatTestLearnedExecutionContext Learned()=>CombatTestLearnedExecutionContext.Capture(baseline,"movement",new[]{skill},2439)!;
CombatTestReply Area(int count=3,bool retaliation=false,bool lethal=false,bool miss=false)
{
 var ev=new List<CombatTestCombatEvent>();
 void Add(string kind,long id,int damage,int hpBefore,int hpAfter,int pBefore=100,int pAfter=100)=>
 ev.Add(new(ev.Count+1,command.OperationId,kind,2439,1,id,1,damage,hpBefore,hpAfter,pBefore,pAfter,100,90,1000));
 Add("Cast",105001,0,100,100);
 var rows=monsters.ToArray();
 for(int i=0;i<count;i++){
 int hp=miss?100:lethal?0:75;
 rows[i]=rows[i] with {Revision=2,Hp=hp,Lifecycle=hp==0?"dead":"alive"};
 Add(miss?"AreaMiss":"AreaDamage",rows[i].EntityId,100-hp,100,hp);
 }
 int ph=retaliation?90:100;
 if(retaliation)Add("Retaliation",105001,10,rows[0].Hp,rows[0].Hp,100,90);
 Add("Completed",105001,0,rows[0].Hp,rows[0].Hp,ph,ph);
 return new(){RequestId=command.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,
 State=baseline with {ActorRevision=2,PlayerRevision=2,Revision=2,Hp=ph,Mana=90,
 Combat=baseline.Combat! with {Monsters=rows,Events=ev,LastEventId=ev.Count}}};
}
void No(string name, CombatTestReply reply, CombatTestActionRequest? request=null)=>Check(name,()=>{
 var r=Fresh();Require(!r.TryConsume(binding,reply,request??command,Learned(),out _),name);
});
foreach(int n in new[]{1,2,3}) foreach(bool lethal in new[]{false,true}) foreach(bool miss in new[]{false,true})
 Check($"area_{n}_lethal{lethal}_miss{miss}",()=>{var r=Fresh(); Require(r.TryConsume(binding,Area(n,false,lethal,miss),command,Learned(),out var b),r.Diagnostic);Require(b.AreaTargets.Count==n);});
Check("three_targets_retaliation_six_events",()=>{var r=Fresh();Require(r.TryConsume(binding,Area(3,true),command,Learned(),out var b),r.Diagnostic);Require(b.Events.Count==6);});
No("replay",Area() with {WasReplay=true});
No("missing_target_result",Events(Area(),es=>es.Where((e,i)=>i!=2).Select((e,i)=>e with {EventId=i+1}).ToArray()));
var missing=Events(Area(),es=>es.Where((e,i)=>i!=2).Select((e,i)=>e with {EventId=i+1}).ToArray());
No("missing_result_and_adjusted_last",missing with {State=missing.State! with {Combat=missing.State!.Combat! with {LastEventId=4}}});
No("duplicate_target",Events(Area(),es=>es.Select((e,i)=>i==2?e with {TargetId=105001}:e).ToArray()));
No("wrong_result_generation",Events(Area(),es=>es.Select((e,i)=>i==2?e with {TargetGeneration=2}:e).ToArray()));
No("wrong_player_result",Events(Area(),es=>es.Select((e,i)=>i==2?e with {PlayerHpAfter=99}:e).ToArray()));
No("wrong_main_completed",Events(Area(),es=>es.Select((e,i)=>i==es.Length-1?e with {TargetId=105002}:e).ToArray()));
No("wrong_before_hp",Events(Area(),es=>es.Select((e,i)=>i==2?e with {HpBefore=99,Damage=24}:e).ToArray()));
No("wrong_shared_mana",Events(Area(),es=>es.Select((e,i)=>i==2?e with {ManaBefore=99}:e).ToArray()));
No("reordered_additional",Events(Area(),es=>new[]{es[0],es[1],es[3] with {EventId=3},es[2] with {EventId=4},es[4]}));
No("legacy_hurt_in_area",Events(Area(),es=>es.Select((e,i)=>i==2?e with {Kind="Hurt"}:e).ToArray()));
No("wrong_command_epoch",Area(),command with {CombatEpoch=new string('f',32)});
Check("learned_context_required",()=>{var r=Fresh();Require(!r.TryConsume(binding,Area(),command,null,out _));});
Check("dedup",()=>{var r=Fresh();var reply=Area();Require(r.TryConsume(binding,reply,command,Learned(),out _));Require(!r.TryConsume(binding,reply,command,Learned(),out _));});
Check("history_is_consumed_without_replay",()=>{var r=Fresh();var reply=Area();Require(r.ObserveSnapshot(binding,reply.State!));Require(!r.TryConsume(binding,reply,command,Learned(),out _));});
Check("bad_visual_still_commits_snapshot",()=>{var r=Fresh();var reply=Events(Area(),es=>es.Select((e,i)=>i==2?e with {HpBefore=99}:e).ToArray());Require(!r.TryConsume(binding,reply,command,Learned(),out _));Require(r.LastSnapshotAccepted&&r.Watermark==5);});
No("four_targets_over_cap",Area(4));
var wrongRevision=Area();
No("wrong_additional_revision",wrongRevision with {State=wrongRevision.State! with {Combat=wrongRevision.State!.Combat! with {
 Monsters=wrongRevision.State!.Combat!.Monsters.Select((m,i)=>i==1?m with {Revision=3}:m).ToArray()}}});
var wrongLife=Area();
No("wrong_additional_generation",wrongLife with {State=wrongLife.State! with {Combat=wrongLife.State!.Combat! with {
 Monsters=wrongLife.State!.Combat!.Monsters.Select(m=>m with {Generation=2}).ToArray()}}});
Check("raw_circle_context_wrong_source_rejected",()=>Require(CombatTestLearnedExecutionContext.Capture(baseline,"movement",new[]{skill with {SourceClientSkillId=11391}},2439) is null));
Check("wrong_execution_kind_rejected",()=>Require(CombatTestLearnedExecutionContext.Capture(baseline,"movement",new[]{skill with {ExecutionKind="original-circle"}},2439) is null));
Check("closed_radius_six_accepted",()=>{
 var oldMonsters=monsters; var oldBaseline=baseline;
 try {monsters=monsters.Select((m,i)=>m with {Position=new Vec3(i*6,0,0)}).ToArray();
 baseline=baseline with {Combat=baseline.Combat! with {Monsters=monsters}};
 var r=Fresh();Require(r.TryConsume(binding,Area(2),command,Learned(),out _),r.Diagnostic);
 } finally {monsters=oldMonsters;baseline=oldBaseline;}
});
Check("outside_radius_rejected",()=>{
 var oldMonsters=monsters;var oldBaseline=baseline;
 try {monsters=monsters.Select((m,i)=>m with {Position=new Vec3(i*6.01f,0,0)}).ToArray();
 baseline=baseline with {Combat=baseline.Combat! with {Monsters=monsters}};
 var r=Fresh();Require(!r.TryConsume(binding,Area(2),command,Learned(),out _));
 } finally {monsters=oldMonsters;baseline=oldBaseline;}
});

var areaSkill=new CombatTestSkillSnapshot{SkillId=2439,Level=1,Executable=true,ExecutionKind="test-proxy-circle-pulse",UnavailableCode="",SourceClientSkillId=11392};
void CodecReject(Action action){try{action();}catch(InvalidDataException){return;}throw new Exception("codec_should_reject");}
Check("area_binary_cap6_exact_roundtrip",()=>{var bytes=CombatTestSkillSyncCodec.Encode([areaSkill]);Require(bytes[6]==6&&CombatTestSkillSyncCodec.Decode(bytes,1)[0].ExecutionKind=="test-proxy-circle-pulse");});
Check("area_binary_wrong_root_rejected",()=>CodecReject(()=>CombatTestSkillSyncCodec.Encode([areaSkill with{SkillId=2440}])));
Check("area_binary_wrong_source_rejected",()=>CodecReject(()=>CombatTestSkillSyncCodec.Encode([areaSkill with{SourceClientSkillId=11393}])));
Check("area_binary_unavailable_code_rejected",()=>CodecReject(()=>CombatTestSkillSyncCodec.Encode([areaSkill with{UnavailableCode="combat_test_executor_unimplemented"}])));
Check("area_binary_nonexecutable_rejected",()=>CodecReject(()=>CombatTestSkillSyncCodec.Encode([areaSkill with{Executable=false}])));
Check("area_binary_mutated_root_cap6_rejected",()=>{var bytes=CombatTestSkillSyncCodec.Encode([areaSkill]);System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(bytes,2440);CodecReject(()=>CombatTestSkillSyncCodec.Decode(bytes,1));});
Check("area_capability_change_same_learned_level_is_one_delta",()=>{var old=CombatTestSkillSyncCodec.Encode([areaSkill with{ExecutionKind="test-proxy-single-impact"}]);var next=CombatTestSkillSyncCodec.Encode([areaSkill]);var delta=CombatTestSkillSyncCodec.Diff(old,next);Require(delta.Length==16&&CombatTestSkillSyncCodec.Apply(old,delta).SequenceEqual(next)&&CombatTestSkillSyncCodec.Hash(old)!=CombatTestSkillSyncCodec.Hash(next));});

Console.WriteLine("TOTAL "+passed);
