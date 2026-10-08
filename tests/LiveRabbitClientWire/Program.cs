using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;

// Source-linked synthetic boundary checks. These do not claim server arithmetic,
// persistence, Godot rendering, native mouse input, or video acceptance.
var checks=new List<string>();
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks.Add(name);}
string session=new('a',32);
OwnedRabbitTargetRef Ref(int id)=>new(ActiveSkillEnvelope.RabbitPolicy,"owned-novice-rabbit",1,1,2,id,1,100,10025);
ActiveSkillTarget Rabbit(int id,int hp=50,long revision=1)=>new(id,1,revision,10025,hp,50,hp==0?"dead":"alive",new(64+(id-1)%5,0,75+(id-1)/5),0,0,0){RabbitTarget=Ref(id)};
var practice=new ActiveSkillTarget(3500000001,1,1,10001,120,120,"alive",new(1,0,2),0,0,0);
var initial=new ActiveSkillState{CharacterId=1,Generation=1,Revision=1,PlayerRevision=10,PositionRevision=10,MovementSession=session,Enabled=true,Saved=true,
    CompatibilityPolicy=OrdinaryCombatContract.Policy,Hp=100,MaxHp=100,Gas=10,MaxGas=10,SkillId=35,SkillLevel=1,NextCastSequence=1,
    Target=practice,RabbitTargets=Enumerable.Range(1,10).Select(id=>Rabbit(id)).ToArray()};
ActiveSkillState ChangeRabbit(ActiveSkillState s,ActiveSkillTarget target)=>s with{RabbitTargets=s.RabbitTargets.Select(t=>t.EntityId==target.EntityId?target:t).ToArray()};
bool Wire(ActiveSkillState s)=>ActiveSkillEnvelope.TryRead(new(ActiveSkillOp.State,WireJson.Encode(s)),out _,out _);
bool JsonWire(JsonObject s)=>ActiveSkillEnvelope.TryRead(new(ActiveSkillOp.State,Encoding.UTF8.GetBytes(s.ToJsonString())),out _,out _);
Check(Wire(initial),"typed server admission accepts ten canonical rabbits and preserves practice authority");
Check(Wire(initial with{RabbitTargets=[]}),"unsupported or not-yet279 scope leaves practice available");
Check(ActiveSkillEnvelope.RenderId(initial.RabbitTargets[0])==910001&&initial.RabbitTargets[0].EntityId==1,"render identity is explicitly distinct from canonical localID");
Check(ActiveSkillEnvelope.TargetFor(initial,null)==practice&&ActiveSkillEnvelope.TargetFor(initial,Ref(1))==initial.RabbitTargets[0],"typed reference chooses matching authority without substituting practice");
foreach(var bad in new[]{Ref(1) with{Kind="practice"},Ref(1) with{PolicyId="other"},Ref(1) with{CharacterId=2},Ref(1) with{CharacterGeneration=2},
    Ref(1) with{GsMap=101},Ref(1) with{ClientMap=10001},Ref(1) with{TargetGeneration=2},Ref(1) with{Admission279Revision=0},Ref(1) with{LocalId=11}})
    Check(!Wire(ChangeRabbit(initial,Rabbit(1) with{RabbitTarget=bad})),"reject foreign typed target "+JsonSerializer.Serialize(bad));
Check(!Wire(initial with{RabbitTargets=[Rabbit(1)]}),"partial target deck is rejected");
Check(!Wire(initial with{RabbitTargets=Enumerable.Repeat(Rabbit(1),10).ToArray()}),"duplicate local IDs rejected");
Check(!Wire(ChangeRabbit(initial,Rabbit(1) with{ModelResource=10088})),"presentation10088 cannot become rabbit authority");
Check(!Wire(initial with{RabbitTargets=initial.RabbitTargets.Select((t,index)=>index==0?t with{EntityId=910001}:t).ToArray()}),"render ID cannot be sent as authority");
Check(!Wire(initial with{Target=practice with{RabbitTarget=Ref(1)}}),"practice target cannot acquire rabbit scope");
var legacy=JsonNode.Parse(WireJson.Encode(initial with{RabbitTargets=[]}))!.AsObject();legacy.Remove("rabbitTargets");
Check(JsonWire(legacy),"original optional-free practice wire remains readable");
var json=JsonNode.Parse(WireJson.Encode(initial))!.AsObject();
foreach(string field in json["rabbitTargets"]![0]!["rabbitTarget"]!.AsObject().Select(x=>x.Key).ToArray())
{
    var bad=json.DeepClone().AsObject();bad["rabbitTargets"]![0]!["rabbitTarget"]!.AsObject().Remove(field);Check(!JsonWire(bad),"missing typed field "+field);
}
var unknown=json.DeepClone().AsObject();unknown["rabbitTargets"]![0]!["rabbitTarget"]!["allowAnyOwner"]=true;Check(!JsonWire(unknown),"unknown scope permission rejected");
var basic=ChangeRabbit(initial with{PlayerRevision=11,PositionRevision=11},Rabbit(1,40,2));
Check(ActiveSkillEnvelope.Follows(basic,initial,1,1),"v2 basic updates canonical rabbit at unchanged active revision");
Check(!ActiveSkillEnvelope.Follows(basic with{PlayerRevision=10,PositionRevision=10},initial,1,1),"same canonical revision cannot change rabbit HP");
Check(!ActiveSkillEnvelope.Follows(basic with{Gas=9},initial,1,1),"basic projection cannot mutate skill gas");
Check(!ActiveSkillEnvelope.Follows(basic with{Target=practice with{Hp=110}},initial,1,1),"basic projection cannot mutate practice HP");
var v1Basic=ChangeRabbit(initial with{PlayerRevision=11,PositionRevision=11},Rabbit(1,40,1));
Check(ActiveSkillEnvelope.Follows(v1Basic,initial,1,1),"unpromoted fixed10 prefix may retain fallback facet revision1");
Check(!ActiveSkillEnvelope.Follows(ChangeRabbit(v1Basic,Rabbit(1,39,1)),initial,1,1),"fallback revision cannot smuggle nonlegacy damage");
Check(!ActiveSkillEnvelope.Follows(ChangeRabbit(v1Basic,Rabbit(1,30,1)),initial,1,1),"fallback legacy hit count bounded by canonical revision delta");
Check(!ActiveSkillEnvelope.Follows(ChangeRabbit(v1Basic,Rabbit(1,40,1) with{FetterCount=1,StateFlags=2,FetterDeadlineMs=5000}),initial,1,1),"fallback legacy refresh cannot create a skill status");
Check(!ActiveSkillEnvelope.Follows(initial,basic,1,1),"old basic snapshot cannot restore rabbit HP");
Check(!ActiveSkillEnvelope.Follows(basic with{MovementSession=new('b',32)},initial,1,1),"old-session state is rejected");
Check(!ActiveSkillEnvelope.Follows(basic,initial,1,2),"stale character generation is rejected");
const string cast="35-1-1-1";
ActiveSkillEvent Event(long id,string kind,int damage,int before,int after,long revision,long playerRevision,int slot=1,int skill=35)=>
    new(id,cast,kind,35,skill,1,skill==35?11069:0,1,1,1,1,revision,kind switch{"Cast"=>"casting","Completed"=>"completed","Death"=>"dead",_=>after==0&&kind is "Damage" or "Hurt"?"hp-zero":"alive"},1000+id*100,
        damage,before,after,kind=="Cast"?10:9,9,0,0,0,OrdinaryCombatContract.Policy){RabbitTarget=Ref(1),PlayerRevision=playerRevision,StageSlot=slot,ImpactId=slot>0?$"{cast}:{slot}":"",TerminalReason=kind=="Completed"?"resolved":""};
var accepted=Event(1,"Cast",0,50,50,2,11,0);
var pending=initial with{Revision=2,PlayerRevision=11,PositionRevision=11,Gas=9,NextCastSequence=2,PendingCastId=cast,PendingImpactAtMs=1500,LastEventId=1,Events=[accepted]};
Check(Wire(pending),"rabbit admission seeds pending cast against canonical rabbit HP rather than practice HP");
Check(!Wire(pending with{Events=[accepted with{RabbitTarget=null,PlayerRevision=0}]}),"same numeric target without typed scope cannot seed rabbit cast");
var damage=Event(2,"Damage",49,50,1,3,12);var hurt=Event(3,"Hurt",49,50,1,3,12);
var applied=Event(4,"FetterApplied",0,1,1,3,12) with{FetterCount=1,StateFlags=2,FetterDeadlineMs=4400};
var rootTarget=Rabbit(1,1,2) with{FetterCount=1,StateFlags=2,FetterDeadlineMs=4400};
var root=ChangeRabbit(pending with{Revision=3,PlayerRevision=12,PositionRevision=12,LastEventId=4,Events=[accepted,damage,hurt,applied],PendingImpactAtMs=1900},rootTarget);
Check(Wire(root)&&ActiveSkillEnvelope.Follows(root,pending,1,1),"49-point committed root leaves real HP1 without inventing death");
var receipts=new ActiveSkillEventReceipts();int hp=50;
Check(receipts.TryAdmit(accepted,ref hp,true)&&receipts.TryAdmit(damage,ref hp)&&hp==1,"only admitted canonical damage subtracts once");
Check(receipts.TryAdmit(hurt,ref hp)&&hp==1&&!receipts.TryAdmit(hurt,ref hp),"Hurt observes same HP and duplicate receipt is ignored");
Check(!receipts.TryAdmit(Event(5,"Damage",1,1,0,4,13,3,177) with{RabbitTarget=Ref(2),TargetId=2},ref hp),"accepted cast never switches rabbit identity");
var seeded=new ActiveSkillEventReceipts();Check(seeded.SeedPending(root),"read-state seeding preserves pending receipts without historical playback");
var dispatch=Event(5,"StageDispatched",0,1,1,4,13,3,177) with{FetterCount=1,StateFlags=2,FetterDeadlineMs=4400};
var missed=Event(6,"Miss",0,1,1,4,13,3,177) with{FetterCount=1,StateFlags=2,FetterDeadlineMs=4400};
var completed=Event(7,"Completed",0,1,1,4,13,0) with{FetterCount=1,StateFlags=2,FetterDeadlineMs=4400};
var done=ChangeRabbit(root with{Revision=4,PlayerRevision=13,PositionRevision=13,LastEventId=7,PendingCastId="",PendingImpactAtMs=0,Events=[accepted,damage,hurt,applied,dispatch,missed,completed]},rootTarget with{Revision=3});
Check(Wire(done),"completed rabbit cast retains independently expiring status");
var expired=Event(8,"FetterExpired",0,1,1,5,13) with{ServerTimeMs=5000};
var expiry=ChangeRabbit(done with{Revision=5,ServerTimeMs=5000,LastEventId=8,Events=done.Events.Append(expired).ToArray()},Rabbit(1,1,4));
Check(Wire(expiry)&&ActiveSkillEnvelope.Follows(expiry,done,1,1),"completed unselected rabbit expiry advances active facet only with matching retained application");
Check(!ActiveSkillEnvelope.Follows(expiry with{Events=expiry.Events.Where(e=>e.Kind!="FetterApplied").ToArray()},done with{Events=done.Events.Where(e=>e.Kind!="FetterApplied").ToArray()},1,1),"status-only revision requires matching retained application");
Check(!ActiveSkillEnvelope.Follows(ChangeRabbit(expiry,Rabbit(1,0,4)),done,1,1),"status-only expiry cannot smuggle death or HP mutation");
var lethal=Event(6,"Damage",1,1,0,4,13,3,177);var lethalHurt=Event(7,"Hurt",1,1,0,4,13,3,177);var death=Event(8,"Death",0,0,0,4,13,3,177);
Check(seeded.TryAdmit(dispatch,ref hp)&&seeded.TryAdmit(lethal,ref hp)&&hp==0&&seeded.TryAdmit(lethalHurt,ref hp)&&seeded.TryAdmit(death,ref hp),"child lethal damage Hurt Death are paired once on the original rabbit");
Check(!seeded.TryAdmit(death,ref hp),"duplicate death cannot replay presentation receipt");
var legacyRequest=new ActiveSkillCastRequest{CastSequence=1,ExpectedRevision=1,CasterGeneration=1,TargetId=3500000001,TargetGeneration=1,TargetRevision=1,SkillId=35,SkillLevel=1};
Check(!Encoding.UTF8.GetString(WireJson.Encode(legacyRequest)).Contains("rabbitTarget"),"null typed request extension preserves legacy intent omission");
Check(!Encoding.UTF8.GetString(WireJson.Encode(accepted with{RabbitTarget=null,PlayerRevision=0})).Contains("playerRevision"),"legacy event revision extension remains omitted");
var hunting=new NoviceHuntingState{CharacterId=1,CharacterGeneration=1,Revision=12,PositionRevision=12,MovementSession=session,PolicyId=NoviceHuntingEnvelope.Policy,
    SourceCatalogSha256=NoviceHuntingEnvelope.Catalog,Adopted=true,QuestAccepted=true,AttackDamage=10,AttackCooldownMs=700,AttackRange=1.5,ServerUnixMs=10000,
    DamagePolicyId=NoviceHuntingEnvelope.DamagePolicy,Admission279Revision=2,CombatPromotionRevision=11,
    Targets=Enumerable.Range(1,10).Select(id=>new NoviceHuntingTarget(id,1,"小白兔",100,10025,NoviceHuntingEnvelope.Anchors[id-1],id==1?1:50,50,false,false)).ToArray()};
Check(NoviceHuntingEnvelope.StateValid(hunting),"v2 hunting snapshot accepts source-combat HP1");
Check(!NoviceHuntingEnvelope.StateValid(hunting with{DamagePolicyId="",CombatPromotionRevision=0}),"legacy policy still rejects non-ten-point HP");
Check(!NoviceHuntingEnvelope.StateValid(hunting with{DamagePolicyId="allow-all-damage"}),"unknown damage policy is rejected");
Check(!NoviceHuntingEnvelope.StateValid(hunting with{CombatPromotionRevision=2}),"promotion must follow original279 admission");
var huntingReply=new NoviceHuntingReply{RequestId="read-rabbits",RequestOpcode=NoviceHuntingOp.StateRequest,Enabled=true,Accepted=true,Saved=true,State=hunting};
Check(NoviceHuntingEnvelope.TryReply(new(NoviceHuntingOp.Reply,WireJson.Encode(huntingReply)),out _),"extended hunting wire retains strict envelope");
var sameHunting=hunting with{Revision=root.PlayerRevision,PositionRevision=root.PositionRevision};
Check(ActiveSkillEnvelope.AgreesWithHunting(root,sameHunting),"same-revision active and hunting HP projections agree");
Check(!ActiveSkillEnvelope.AgreesWithHunting(root,sameHunting with{Targets=sameHunting.Targets.Select((t,index)=>index==0?t with{Hp=0}:t).ToArray()}),"same-revision reverse projection mismatch is rejected");
Check(ActiveSkillEnvelope.AgreesWithHunting(root,sameHunting with{Revision=root.PlayerRevision+1,PositionRevision=root.PositionRevision+1,Targets=sameHunting.Targets.Select((t,index)=>index==0?t with{Hp=0}:t).ToArray()}),"newer hunting HP cannot preempt earlier live skill stage");
Check(ActiveSkillEnvelope.AgreesWithHunting(root,sameHunting with{Revision=root.PlayerRevision-1,PositionRevision=root.PositionRevision-1}),"older hunting projection may await its canonical update");
Check(!ActiveSkillEnvelope.AgreesWithHunting(root,sameHunting with{CharacterId=2}),"projection join fences owner");
Check(!ActiveSkillEnvelope.AgreesWithHunting(root,sameHunting with{CharacterGeneration=2}),"projection join fences generation");
Check(!ActiveSkillEnvelope.AgreesWithHunting(root,sameHunting with{MovementSession=new('b',32)}),"projection join fences session");
Check(!ActiveSkillEnvelope.AgreesWithHunting(root,sameHunting with{Admission279Revision=3}),"projection join fences original279 admission");
Check(ActiveSkillEnvelope.AgreesWithHunting(root with{RabbitTargets=[]},sameHunting),"unsupported rabbit scope preserves independent practice state");
var recoveryReceipt=new NoviceHuntingRecovery(2,NoviceHuntingRecovery.ContractPolicy,Ref(1),12);
var recoveryReply=new NoviceHuntingReply{RequestId="pending-basic",RequestOpcode=NoviceHuntingOp.Attack,Enabled=true,Accepted=true,Saved=false,Code=NoviceHuntingEnvelope.RecoveryCode,Recovery=recoveryReceipt};
bool RecoveryWire(NoviceHuntingReply reply)=>NoviceHuntingEnvelope.TryReply(new(NoviceHuntingOp.Reply,WireJson.Encode(reply)),out _);
Check(RecoveryWire(recoveryReply),"explicit postreplace uncertainty carries no HP/EXP/loot projection");
Check(RecoveryWire(recoveryReply with{WasReplay=true}),"matching replay remains recovery-only and cannot become a saved hit");
Check(!RecoveryWire(recoveryReply with{Accepted=false}),"uncertain commit cannot masquerade as rejected attack");
Check(!RecoveryWire(recoveryReply with{Saved=true}),"recovery marker cannot claim durable published state");
Check(!RecoveryWire(recoveryReply with{State=hunting}),"recovery marker cannot carry unverified HP or loot");
Check(!RecoveryWire(recoveryReply with{Enabled=false}),"disabled route cannot grant recovery receipt");
Check(!RecoveryWire(recoveryReply with{RequestOpcode=NoviceHuntingOp.Pickup}),"basic recovery never reinterprets pickup");
Check(!RecoveryWire(recoveryReply with{RequestOpcode=NoviceHuntingOp.StateRequest}),"read response cannot authorize uncertain mutation");
Check(!RecoveryWire(recoveryReply with{Code="rabbit_save_failed"}),"definite rejection and recovery-required codes remain distinct");
Check(!RecoveryWire(recoveryReply with{Recovery=null}),"uncertain code requires versioned explicit recovery contract");
foreach(var invalid in new[]{recoveryReceipt with{Version=1},recoveryReceipt with{PolicyId="any-save"},recoveryReceipt with{ExpectedPlayerRevision=0},
    recoveryReceipt with{ExpectedPlayerRevision=1},recoveryReceipt with{Target=Ref(1) with{Kind="practice"}},recoveryReceipt with{Target=null!}})
    Check(!RecoveryWire(recoveryReply with{Recovery=invalid}),"malformed recovery contract "+JsonSerializer.Serialize(invalid));
Check(!NoviceHuntingEnvelope.TryReply(new(NoviceHuntingOp.Changed,WireJson.Encode(recoveryReply)),out _),"unsolicited recovery cannot acquire pending-request ownership");
Check(RecoveryWire(new NoviceHuntingReply{RequestId="rejected-basic",RequestOpcode=NoviceHuntingOp.Attack,Enabled=true,Accepted=false,Saved=false,Code="rabbit_save_failed"}),"definitely pre-replace failure remains ordinary rejected result");
Check(!Encoding.UTF8.GetString(WireJson.Encode(huntingReply)).Contains("recovery"),"legacy successful hunting reply omits null recovery extension");
Check(NoviceHuntingEnvelope.RecoveryMatches(recoveryReceipt,1,1,12,1,1,2),"recovery correlation matches exact pending owner generation target and revision");
Check(!NoviceHuntingEnvelope.RecoveryMatches(recoveryReceipt,2,1,12,1,1,2),"old owner recovery cannot disconnect current owner");
Check(!NoviceHuntingEnvelope.RecoveryMatches(recoveryReceipt,1,2,12,1,1,2),"old generation recovery cannot retire replacement character");
Check(!NoviceHuntingEnvelope.RecoveryMatches(recoveryReceipt,1,1,13,1,1,2),"old revision recovery cannot retire newer pending attack");
Check(!NoviceHuntingEnvelope.RecoveryMatches(recoveryReceipt,1,1,12,2,1,2),"recovery cannot switch pending rabbit");
Check(!NoviceHuntingEnvelope.RecoveryMatches(recoveryReceipt,1,1,12,1,2,2),"recovery cannot switch pending target generation");
Check(!NoviceHuntingEnvelope.RecoveryMatches(recoveryReceipt,1,1,12,1,1,3),"recovery cannot substitute279 admission");
var recoveryJson=JsonNode.Parse(WireJson.Encode(recoveryReply))!.AsObject();
foreach(string field in recoveryJson["recovery"]!.AsObject().Select(x=>x.Key).ToArray())
{
    var bad=recoveryJson.DeepClone().AsObject();bad["recovery"]!.AsObject().Remove(field);
    Check(!NoviceHuntingEnvelope.TryReply(new(NoviceHuntingOp.Reply,Encoding.UTF8.GetBytes(bad.ToJsonString())),out _),"missing recovery field "+field);
}
var extraRecovery=recoveryJson.DeepClone().AsObject();extraRecovery["recovery"]!["damage"]=10;
Check(!NoviceHuntingEnvelope.TryReply(new(NoviceHuntingOp.Reply,Encoding.UTF8.GetBytes(extraRecovery.ToJsonString())),out _),"recovery cannot add client damage authority");
string report=JsonSerializer.Serialize(new{passed=true,count=checks.Count,checks,scope="Source-linked synthetic client boundary only; no host, rendering or input acceptance."},new JsonSerializerOptions{WriteIndented=true});
if(args.Length>0)File.WriteAllText(args[0],report);
Console.WriteLine("LIVE_RABBIT_CLIENT_WIRE_PASS "+checks.Count);
