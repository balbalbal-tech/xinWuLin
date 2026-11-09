using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
static class InterruptProbe
{
 static int checks;static void Check(bool v,string name){checks++;if(!v)throw new Exception(name);}
 internal sealed class Clock:TimeProvider{internal long Now;public override long TimestampFrequency=>1000;internal Func<long?>? ReadOverride;public override long GetTimestamp()=>ReadOverride?.Invoke()??Now;public override DateTimeOffset GetUtcNow()=>DateTimeOffset.UnixEpoch.AddMilliseconds(Now);}
 sealed class Geometry(NewConfiguredWorldCatalog catalog):IServerHitGeometry{public bool Admits(HitSegment s)=>catalog.ContainsSegment(s.MapId,s.OwnerX,s.OwnerZ,s.TargetX,s.TargetZ);}
 static byte[] HealthBytes(string timing,bool enabled=true){var n=JsonNode.Parse(File.ReadAllText("config/new-configured-world/player-health.new.v2.json"))!;n["enabled"]=enabled;n["damageTiming"]=timing;return JsonSerializer.SerializeToUtf8Bytes(n);}
 internal static void Run(string mode)
 {
  var registry=All31Registry.LoadFile(Path.GetFullPath("config/new-configured-world/all31-monster-registry.v1.json"));
  var n=JsonNode.Parse(File.ReadAllText("config/new-configured-world/field-prototype-policy.new.v4.json"))!;n["enabled"]=true;
  var bundle=NewMapScopedFieldPolicyBundle.Parse(JsonSerializer.SerializeToUtf8Bytes(n),registry);
  if(mode=="binding")
  {
   foreach(var timing in new[]{NewFieldPlayerHealthConfiguration.InstantTiming,NewFieldPlayerHealthConfiguration.WindupTiming,NewFieldPlayerHealthConfiguration.InterruptTiming})
   {
    var h=NewFieldPlayerHealthConfiguration.Parse(HealthBytes(timing));h.BindBundle(bundle);
    var proactive=JsonNode.Parse(File.ReadAllText("config/new-configured-world/field-proactive.new.v1.json"))!;proactive["enabled"]=true;
    var a=NewFieldProactiveConfiguration.Parse(JsonSerializer.SerializeToUtf8Bytes(proactive));bool accepted=false;
    try{a.BindBundle(bundle,h);accepted=true;}catch(InvalidDataException){}
    Check(accepted==(timing==NewFieldPlayerHealthConfiguration.WindupTiming),"server proactive allows only existing windup timing");
   }
   Console.WriteLine($"PASS {checks} actual proactive server Bind checks, no journal");return;
  }
  var cfg=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(File.ReadAllBytes("config/configured-world/maps.v1.json"),NewConfiguredWorldContract.Json)!;
  var catalog=NewConfiguredWorldCatalog.Compile(JsonSerializer.SerializeToUtf8Bytes(cfg with{Maps=cfg.Maps.Where(m=>m.ClientMapId is 9 or 39).ToArray()},NewConfiguredWorldContract.Json),resource=>File.ReadAllBytes("/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/client/assets/maps/"+resource.ResourceName+"/navigation.json.gz"));
  if(mode!="baseline"){RunRemaining(mode,registry,bundle,catalog);return;}
  foreach(var timing in new[]{NewFieldPlayerHealthConfiguration.InstantTiming,NewFieldPlayerHealthConfiguration.WindupTiming,NewFieldPlayerHealthConfiguration.InterruptTiming})
  {var h=NewFieldPlayerHealthConfiguration.Parse(HealthBytes(timing));Check(h.HitInterruptEnabled==(timing==NewFieldPlayerHealthConfiguration.InterruptTiming),"parse explicit interrupt only");Check(h.WindupImpactEnabled==(timing!=NewFieldPlayerHealthConfiguration.InstantTiming),"old timing unchanged");}
  try{NewFieldPlayerHealthConfiguration.Parse(HealthBytes("bad"));throw new Exception("bad accepted");}catch(InvalidDataException){checks++;}
  var v1=JsonNode.Parse(File.ReadAllText("config/new-configured-world/player-health.new.v1.json"))!;v1["damageTiming"]=NewFieldPlayerHealthConfiguration.InterruptTiming;
  try{NewFieldPlayerHealthConfiguration.Parse(JsonSerializer.SerializeToUtf8Bytes(v1));throw new Exception("map3 accepted");}catch(InvalidDataException){checks++;}
  using(var f=new Fixture("new",registry,bundle,catalog,NewFieldPlayerHealthConfiguration.InterruptTiming))
  {
   Check(f.Hit().Code=="Committed","real first Core damage");f.Time.Now=800;var first=f.Begin();
   Check(f.Hit().Damage==25,"real positive same-life damage");Check(f.Ai.PendingWindupIntents().Length==0,"positive hit cancels pre-due intent");
   Check(!f.Health.TryWindupImpact(first,out _)&&f.Health.Snapshot().Hp==100,"cancelled intent cannot damage");
   Check(f.Ai.TryIssueStrike(f.Id) is null,"interrupt never refunds strike cooldown");
   f.Time.Now=4000;var next=f.Begin();Check(next.ProtectedFromHit,"next installed windup protected");
   var rejected=f.Hit();Check(rejected.Code=="Committed"&&rejected.Damage==25,"protected cycle still takes player damage");
   Check(f.Ai.PendingWindupIntents().Length==1,"protected windup survives hit");
   Check(f.Hit().Code=="Rejected:cooldown"&&f.Ai.PendingWindupIntents().Length==1,"failed Core attempt preserves intent");
   f.Time.Now=next.Due;Check(f.Health.TryWindupImpact(next,out var contact)&&contact is not null&&f.Health.Snapshot().Hp==90,"protected cycle impacts actual health once");
   Check(!f.Health.TryWindupImpact(next,out _)&&f.Health.Snapshot().Hp==90,"duplicate impact no extra health loss");
   f.Time.Now=8000;var lethal=f.Begin();Check(!lethal.ProtectedFromHit,"protection consumed only one windup");
   Check(f.Hit().Target?.Hp==0&&f.Ai.PendingWindupIntents().Length==0,"real lethal hit retires windup rather than interruption");
  }
  using(var f=new Fixture("old",registry,bundle,catalog,NewFieldPlayerHealthConfiguration.WindupTiming))
  {f.Hit();f.Time.Now=800;var intent=f.Begin();f.Hit();Check(f.Ai.PendingWindupIntents().Length==1,"old windup does not interrupt");f.Time.Now=intent.Due;Check(f.Health.TryWindupImpact(intent,out _),"old windup retains impact");}
  using(var f=new Fixture("due",registry,bundle,catalog,NewFieldPlayerHealthConfiguration.InterruptTiming))
  {f.Hit();f.Time.Now=800;var intent=f.Begin();f.Time.Now=intent.Due;Check(f.Hit().Code=="Committed"&&f.Ai.PendingWindupIntents().Length==1,"equal Due hit cannot rewind impact");Check(f.Health.TryWindupImpact(intent,out _),"due boundary impacts");}
  Console.WriteLine($"PASS {checks} real config/Core/journal/controller/health checks");
 }
 static void RunRemaining(string mode,All31Registry registry,NewMapScopedFieldPolicyBundle bundle,NewConfiguredWorldCatalog catalog)
 {
  if(mode=="final")
  {
   foreach(var timing in new[]{NewFieldPlayerHealthConfiguration.InstantTiming,NewFieldPlayerHealthConfiguration.WindupTiming})
   {
    using var old=new Fixture(timing==NewFieldPlayerHealthConfiguration.InstantTiming?"final-instant":"final-old-windup",registry,bundle,catalog,timing);
    old.ArmPostCommitClockRollback();var result=old.Hit();Check(result.Code=="Committed"&&result.Damage==25&&!old.Ai.IsRetired,"old timing commits without new retirement");Check(old.PostCommitReads==0,"old timing does not read new postcommit clock");old.Time.ReadOverride=null;
   }
   using(var loss=new Fixture("final-loss",registry,bundle,catalog,NewFieldPlayerHealthConfiguration.InterruptTiming))
   {loss.Hit();loss.Time.Now=800;loss.Begin();loss.Hit();Check(loss.ProtectionPending(),"unused protection exists before target loss");loss.LoseAggro();}
  }
  foreach(var name in new[]{"clock","life","protection","respawn","transfer"})
  {
   if(mode=="final" ? name is not ("clock" or "life") : mode!="remaining"&&mode!="remaining-"+name)continue;
   using var f=new Fixture((mode=="final"?"final-":"remaining-")+name,registry,bundle,catalog,NewFieldPlayerHealthConfiguration.InterruptTiming);
   f.Hit();f.AssertNoProtection();f.Time.Now=800;var intent=f.Begin();
   if(name=="clock"){f.ArmPostCommitClockRollback();var outcome=f.Hit();f.AssertRetiredCommitted(outcome);f.Time.ReadOverride=null;}
   else if(name=="life"){f.ArmLifeException();f.AssertRetiredCommitted(f.Hit());}
   else
   {
    f.Hit();Check(f.ProtectionPending(),"cancellation grants one next protection");
    Check(f.Hit(true).Code=="Rejected:sequence"&&f.ProtectionPending(),"duplicate request does not consume or extend protection");
    Check(f.Ai.TryIssueStrike(f.Id) is null&&f.ProtectionPending(),"failed preparation does not consume protection");
    if(name=="protection")
    {
     f.Time.Now=4000;var next=f.Begin();Check(next.ProtectedFromHit&&!f.ProtectionPending(),"exact next intent consumes protection");
     f.Time.Now=next.Due+251;f.Ai.Tick();Check(f.Ai.PendingWindupIntents().Length==0,"late protected intent expires");
     f.Time.Now+=4000;var later=f.Begin();Check(!later.ProtectedFromHit,"expired protected intent never refunds protection");
     Check(!f.Health.TryWindupImpact(intent,out _),"cancelled old token remains invalid");
    }
    else if(name=="respawn"){f.Time.Now=4000;f.Hit();f.Time.Now=8000;f.Hit();f.Respawn();f.Time.Now+=800;f.Hit();f.Time.Now+=800;Check(!f.Begin().ProtectedFromHit,"new generation not granted old protection");}
    else f.Transfer();
   }
   Console.WriteLine($"PASS remaining case {name}, cumulative checks={checks}");
  }
  Console.WriteLine($"PASS {checks} remaining real lifecycle checks");
 }
 sealed class Fixture:IDisposable
 {
  internal readonly Clock Time=new();internal readonly object Gate=new();internal readonly NewMapScopedFieldAiController Ai;internal readonly NewMapScopedPlayerHealthAuthority Health;internal readonly uint Id;
  readonly FreshCombatQuestStore store;readonly MapJournal journal;readonly WorldCombatCore core;NewConfiguredWorldPosition position;long sequence;
  readonly All31Registry registry;readonly NewMapScopedFieldPolicyBundle bundle;readonly NewConfiguredWorldCatalog catalog;readonly AggregateLease lease;readonly string character;readonly NewFieldPlayerHealthConfiguration healthPolicy;
  internal Fixture(string name,All31Registry registry,NewMapScopedFieldPolicyBundle bundle,NewConfiguredWorldCatalog catalog,string timing)
  {
   this.registry=registry;this.bundle=bundle;this.catalog=catalog;
   var member=bundle.RequireMap(9);var selected=member.Actors.Values.First(a=>a.Rule.Attack is not null&&catalog.Contains(9,a.Identity.X,a.Identity.Z));Id=selected.Identity.EntityId;
   var policy=PinnedPolicy.Load(File.ReadAllBytes("config/new-configured-world/quest1201-new-policy.v1.json"));
   var initial=new QuestWorldPosition(9,1,1,selected.Identity.X,0,selected.Identity.Z);
   store=FreshCombatQuestStore.CreateRuntimeMapFields(Path.GetFullPath("tests/FieldWindupInterruptHostClosure/runtime/"+name),policy,initial,registry,bundle.Domain,Time);
   var root=store.Read();character=root.CharacterId;lease=store.BindAuthenticatedOwner(root.CharacterId);position=new(9,1000009,2,2,initial.X,initial.Z);
   var geometry=new Geometry(catalog);var poses=new NewMapScopedFieldRuntimePoseSource(Gate);
   journal=store.PrepareRuntimeFieldMapEntry(lease,root,()=>new(root.CharacterId,1,new(9,2,2,position.X,0,position.Z),true),geometry,poses);
   var scoped=CombatMapRegistry.ForRuntimePrototypeFieldMap(registry,bundle.Domain.RequireMap(9));
   core=WorldCombatCore.CreateRuntimePrototypeField(scoped,scoped.Monsters.Values.Select(r=>new RuntimeMonsterObservation(r,1,true)).ToArray(),2,root.CharacterId,journal,geometry,poses,Time);
   var owner=core.BindAuthenticatedOwner(root.CharacterId);core.UpdateOwner(owner,9,2,2,position.X,position.Z,true);
   lock(Gate){Ai=new(Gate,core,owner,catalog,lease,1,()=>new(lease,1,root.CharacterId,position,true,true,true,true),member,Time);poses.Attach(Ai);healthPolicy=NewFieldPlayerHealthConfiguration.Parse(HealthBytes(timing));healthPolicy.BindBundle(bundle);Health=new(Gate,Ai,member,healthPolicy);}
  }
  internal AttackOutcome Hit(bool repeat=false){lock(Gate){var target=core.Snapshot().Targets.Single(x=>x.Identity.EntityId==Id);var pose=Ai.Snapshot().Single(x=>x.EntityId==Id);return Ai.PlayerAttack(new(repeat?sequence:++sequence,9,2,position.Revision,Id,target.Generation,target.Revision),pose.PoseRevision);}}
  internal NewMapScopedFieldAiController.WindupIntent Begin(){lock(Gate){var permit=Ai.TryIssueStrike(Id)??throw new Exception("no strike permit");Check(Health.TryBeginWindup(permit,out var intent,out var cue)&&cue is not null,"actual health starts exact windup");return intent!;}}
  internal int PostCommitReads;
  internal void ArmPostCommitClockRollback(){long revision=core.Snapshot().Revision;Time.ReadOverride=()=>{if(core.Snapshot().Revision<=revision)return null;PostCommitReads++;return -1;};}
  internal void ArmLifeException()=>typeof(NewMapScopedFieldAiController).GetField("windupLife",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.SetValue(Ai,(Func<long>)(()=>throw new InvalidOperationException("injected authority life failure")));
  internal void AssertRetiredCommitted(AttackOutcome result){Check(result.Code=="Committed"&&result.Damage==25,"already persisted result retained");Check(core.Snapshot().Targets.Single(t=>t.Identity.EntityId==Id).Hp==50,"exactly two real damage commits");Check(Ai.IsRetired&&Ai.Snapshot().All(p=>p.Mode==NewFieldAiMode.Retired),"AI remains retired after failed postcommit observation");var slots=(System.Collections.IDictionary)typeof(NewMapScopedFieldAiController).GetField("slots",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(Ai)!;foreach(var slot in slots.Values)Check((long)slot!.GetType().GetField("LastHit",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(slot)! == -1,"retirement does not restore LastHit");}
  internal bool ProtectionPending(){var slots=(System.Collections.IDictionary)typeof(NewMapScopedFieldAiController).GetField("slots",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(Ai)!;var slot=slots[Id]!;return (bool)slot.GetType().GetField("ProtectNextWindup",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(slot)!;}
  internal void AssertNoProtection()=>Check(!ProtectionPending(),"no unconsumed protection");
  internal void LoseAggro(){Time.Now+=100000;Ai.Tick();Check(!ProtectionPending(),"expired target clears unused protection");}
  internal void Respawn(){Time.Now+=NewCombatPolicy.RespawnMilliseconds;Check(core.Tick(2).Code=="Committed","real persisted respawn");Ai.Tick();Check(core.Snapshot().Targets.Single(t=>t.Identity.EntityId==Id).Generation==2,"new monster generation");AssertNoProtection();}
  internal void Transfer()
  {
   lock(Gate)
   {
    var entry=catalog.Entry(9);position=position with{Revision=position.Revision+1,X=entry.X,Z=entry.Z};store.UpdateWorld(lease,store.Read(),new(9,position.MapEpoch,position.Revision,position.X,0,position.Z));
    var travel=new NewConfiguredWorldTravel(catalog,Array.Empty<NewConfiguredPortal>());
    var proposal=travel.Prepare(position,"NEW-guide:9:39",position.MapEpoch,position.Revision);
    var ticket=Health.BeginTransfer(bundle,bundle.RequireMap(39),proposal,1);Health.Dispose();Ai.Dispose();core.Dispose();journal.Dispose();
    Check(Ai.PendingWindupIntents().Length==0&&!ProtectionPending(),"old transfer retires windup and unused protection");
    var nextPosition=proposal.After;var geometry=new Geometry(catalog);var poses=new NewMapScopedFieldRuntimePoseSource(Gate);
    using var nextJournal=store.PrepareRuntimeFieldMapEntry(lease,store.Read(),()=>new(character,1,new(39,nextPosition.MapEpoch,nextPosition.Revision,nextPosition.X,0,nextPosition.Z),true),geometry,poses);
    var map=CombatMapRegistry.ForRuntimePrototypeFieldMap(registry,bundle.Domain.RequireMap(39));
    using var nextCore=WorldCombatCore.CreateRuntimePrototypeField(map,map.Monsters.Values.Select(r=>new RuntimeMonsterObservation(r,1,true)).ToArray(),nextPosition.MapEpoch,character,nextJournal,geometry,poses,Time);
    var owner=nextCore.BindAuthenticatedOwner(character);nextCore.UpdateOwner(owner,39,nextPosition.MapEpoch,nextPosition.Revision,nextPosition.X,nextPosition.Z,true);
    using var nextAi=new NewMapScopedFieldAiController(Gate,nextCore,owner,catalog,lease,1,()=>new(lease,1,character,nextPosition,true,true,true,true),bundle.RequireMap(39),Time);poses.Attach(nextAi);
    using var nextHealth=NewMapScopedPlayerHealthAuthority.AdoptTransfer(Gate,nextAi,bundle.RequireMap(39),healthPolicy,ticket,out var message);
    Check(message.State.Hp==100&&message.State.Scope.MapId==39&&message.State.LifeSequence==1,"actual transfer preserves health and life");
    Check((bool)typeof(NewMapScopedFieldAiController).GetField("interruptOnHit",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(nextAi)!,"new authority carries actual interrupt configuration");
    Check(nextAi.PendingWindupIntents().Length==0,"no old intent moved to new controller");
    var slots=(System.Collections.IDictionary)typeof(NewMapScopedFieldAiController).GetField("slots",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(nextAi)!;
    foreach(var value in slots.Values){Check(!(bool)value!.GetType().GetField("ProtectNextWindup",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(value)!,"no old protection in any target slot");}
   }
  }
  public void Dispose(){lock(Gate){Health.Dispose();Ai.Dispose();core.Dispose();journal.Dispose();store.Dispose();}}
 }
}
