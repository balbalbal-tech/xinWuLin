using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
static class CoreFeedbackProbe
{
 static int checks;static void Check(bool v,string name){checks++;if(!v)throw new Exception(name);}
 internal sealed class Clock:TimeProvider{internal long Now;public override long TimestampFrequency=>1000;internal Func<long?>? ReadOverride;public override long GetTimestamp()=>ReadOverride?.Invoke()??Now;public override DateTimeOffset GetUtcNow()=>DateTimeOffset.UnixEpoch.AddMilliseconds(Now);}
 sealed class Geometry(NewConfiguredWorldCatalog catalog):IServerHitGeometry{public bool Admits(HitSegment s)=>catalog.ContainsSegment(s.MapId,s.OwnerX,s.OwnerZ,s.TargetX,s.TargetZ);}
 static byte[] HealthBytes(string timing,bool enabled=true){var n=JsonNode.Parse(File.ReadAllText("config/new-configured-world/player-health.new.v2.json"))!;n["enabled"]=enabled;n["damageTiming"]=timing;return JsonSerializer.SerializeToUtf8Bytes(n);}
 internal static void Run()
 {
  var registry=All31Registry.LoadFile(Path.GetFullPath("config/new-configured-world/all31-monster-registry.v1.json"));
  var n=JsonNode.Parse(File.ReadAllText("config/new-configured-world/field-prototype-policy.new.v4.json"))!;n["enabled"]=true;
  var bundle=NewMapScopedFieldPolicyBundle.Parse(JsonSerializer.SerializeToUtf8Bytes(n),registry);
  var cfg=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(File.ReadAllBytes("config/configured-world/maps.v1.json"),NewConfiguredWorldContract.Json)!;
  var catalog=NewConfiguredWorldCatalog.Compile(JsonSerializer.SerializeToUtf8Bytes(cfg with{Maps=cfg.Maps.Where(m=>m.ClientMapId is 9 or 39).ToArray()},NewConfiguredWorldContract.Json),resource=>File.ReadAllBytes("/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/client/assets/maps/"+resource.ResourceName+"/navigation.json.gz"));
  using(var f=new Fixture("feedback-core-1",registry,bundle,catalog,NewFieldPlayerHealthConfiguration.InterruptTiming))
  {
   Check(f.Hit().Code=="Committed"&&f.LastFeedback is null,"positive hit without windup has no feedback");
   f.Time.Now=800;var first=f.Begin();Check(first.IntentId>0,"new mode opaque intent allocated");
   Check(f.Hit().Damage==25&&f.LastFeedback==new NewFieldWindupHitFeedback(f.Id,first.Start.Generation,first.PlayerLife,first.IntentId,"Interrupted"),"real committed hit returns cancelled exact intent");
   Check(f.Ai.PendingWindupIntents().Length==0,"interrupted real pending removed");
   f.Time.Now=4000;var next=f.Begin();Check(next.ProtectedFromHit&&next.IntentId>first.IntentId,"protected next has distinct identity");
   Check(f.Hit().Damage==25&&f.LastFeedback==new NewFieldWindupHitFeedback(f.Id,next.Start.Generation,next.PlayerLife,next.IntentId,"Protected"),"protected real commit preserves exact intent feedback");
   Check(f.Hit().Code=="Rejected:cooldown"&&f.LastFeedback is null,"failed Core does not reuse feedback");
   f.Time.Now=next.Due;Check(f.Health.TryWindupImpact(next,out _)&&f.Health.Snapshot().Hp==90,"feedback does not cancel protected actual impact");
  }
  using(var f=new Fixture("feedback-protected-life-fault-1",registry,bundle,catalog,NewFieldPlayerHealthConfiguration.InterruptTiming))
  {
   f.Hit();f.Time.Now=800;f.Begin();f.Hit();f.Time.Now=4000;f.Begin();f.ArmLifeException();var result=f.Hit();
   Check(result.Code=="Committed"&&result.Damage==25&&f.LastFeedback is null&&f.Ai.IsRetired,"protected life read fault keeps persisted result but retires feedback");
   Check(f.Ai.Snapshot().All(p=>p.Mode==NewFieldAiMode.Retired),"protected observer fault does not restore chasing");
  }
  Console.WriteLine($"PASS {checks} real Core/controller/health feedback checks; not Host TCP session");
 }
 internal sealed class Fixture:IDisposable
 {
  internal readonly Clock Time=new();internal readonly object Gate=new();internal readonly NewMapScopedFieldAiController Ai;internal readonly NewMapScopedPlayerHealthAuthority Health;internal readonly uint Id;
  readonly FreshCombatQuestStore store;readonly MapJournal journal;readonly WorldCombatCore core;NewConfiguredWorldPosition position;long sequence;
  readonly All31Registry registry;readonly NewMapScopedFieldPolicyBundle bundle;readonly NewConfiguredWorldCatalog catalog;readonly AggregateLease lease;readonly string character;readonly NewFieldPlayerHealthConfiguration healthPolicy;
  internal Fixture(string name,All31Registry registry,NewMapScopedFieldPolicyBundle bundle,NewConfiguredWorldCatalog catalog,string timing,string? runtimeRoot=null)
  {
   this.registry=registry;this.bundle=bundle;this.catalog=catalog;
   var member=bundle.RequireMap(9);var selected=member.Actors.Values.First(a=>a.Rule.Attack is not null&&catalog.Contains(9,a.Identity.X,a.Identity.Z));Id=selected.Identity.EntityId;
   var policy=PinnedPolicy.Load(File.ReadAllBytes("config/new-configured-world/quest1201-new-policy.v1.json"));
   var initial=new QuestWorldPosition(9,1,1,selected.Identity.X,0,selected.Identity.Z);
   store=FreshCombatQuestStore.CreateRuntimeMapFields(Path.GetFullPath(Path.Combine(runtimeRoot??"tests/WindupFeedbackReceipt/runtime",name)),policy,initial,registry,bundle.Domain,Time);
   var root=store.Read();character=root.CharacterId;lease=store.BindAuthenticatedOwner(root.CharacterId);position=new(9,1000009,2,2,initial.X,initial.Z);
   var geometry=new Geometry(catalog);var poses=new NewMapScopedFieldRuntimePoseSource(Gate);
   journal=store.PrepareRuntimeFieldMapEntry(lease,root,()=>new(root.CharacterId,1,new(9,2,2,position.X,0,position.Z),true),geometry,poses);
   var scoped=CombatMapRegistry.ForRuntimePrototypeFieldMap(registry,bundle.Domain.RequireMap(9));
   core=WorldCombatCore.CreateRuntimePrototypeField(scoped,scoped.Monsters.Values.Select(r=>new RuntimeMonsterObservation(r,1,true)).ToArray(),2,root.CharacterId,journal,geometry,poses,Time);
   var owner=core.BindAuthenticatedOwner(root.CharacterId);core.UpdateOwner(owner,9,2,2,position.X,position.Z,true);
   lock(Gate){Ai=new(Gate,core,owner,catalog,lease,1,()=>new(lease,1,root.CharacterId,position,true,true,true,true),member,Time);poses.Attach(Ai);healthPolicy=NewFieldPlayerHealthConfiguration.Parse(HealthBytes(timing));healthPolicy.BindBundle(bundle);Health=new(Gate,Ai,member,healthPolicy);}
  }
  internal NewFieldWindupHitFeedback? LastFeedback;
  internal AttackOutcome Hit(bool repeat=false){lock(Gate){var target=core.Snapshot().Targets.Single(x=>x.Identity.EntityId==Id);var pose=Ai.Snapshot().Single(x=>x.EntityId==Id);return Ai.PlayerAttack(new(repeat?sequence:++sequence,9,2,position.Revision,Id,target.Generation,target.Revision),pose.PoseRevision,out LastFeedback);}}
  internal NewMapScopedFieldAiController.WindupIntent Begin(){lock(Gate){var permit=Ai.TryIssueStrike(Id)??throw new Exception("no strike permit");Check(Health.TryBeginWindup(permit,out var intent,out var cue)&&cue is not null,"actual health starts exact windup");return intent!;}}
  internal int PostCommitReads;
  internal void ArmPostCommitClockRollback(){long revision=core.Snapshot().Revision;Time.ReadOverride=()=>{if(core.Snapshot().Revision<=revision)return null;PostCommitReads++;return -1;};}
  internal void ArmLifeException()=>typeof(NewMapScopedFieldAiController).GetField("windupLife",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.SetValue(Ai,(Func<long>)(()=>throw new InvalidOperationException("injected authority life failure")));
  internal void AssertRetiredCommitted(AttackOutcome result){Check(result.Code=="Committed"&&result.Damage==25,"already persisted result retained");Check(core.Snapshot().Targets.Single(t=>t.Identity.EntityId==Id).Hp==50,"exactly two real damage commits");Check(Ai.IsRetired&&Ai.Snapshot().All(p=>p.Mode==NewFieldAiMode.Retired),"AI remains retired after failed postcommit observation");var slots=(System.Collections.IDictionary)typeof(NewMapScopedFieldAiController).GetField("slots",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(Ai)!;foreach(var slot in slots.Values)Check((long)slot!.GetType().GetField("LastHit",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(slot)! == -1,"retirement does not restore LastHit");}
  internal bool ProtectionPending(){var slots=(System.Collections.IDictionary)typeof(NewMapScopedFieldAiController).GetField("slots",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(Ai)!;var slot=slots[Id]!;return (bool)slot.GetType().GetField("ProtectNextWindup",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(slot)!;}
  internal void AssertNoProtection()=>Check(!ProtectionPending(),"no unconsumed protection");
  internal void LoseAggro(){Time.Now+=100000;Ai.Tick();Check(!ProtectionPending(),"expired target clears unused protection");}
  internal void Respawn(){Time.Now+=NewCombatPolicy.RespawnMilliseconds;Check(core.Tick(2).Code=="Committed","real persisted respawn");Ai.Tick();Check(core.Snapshot().Targets.Single(t=>t.Identity.EntityId==Id).Generation==2,"new monster generation");AssertNoProtection();}
  internal void Transfer(bool projectionChecks=false)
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
    if(projectionChecks){Check(!Ai.TryObserveWindupPresentation(out _),"retired source projection is failure");Check(nextAi.TryObserveWindupPresentation(out var observed)&&observed.Length==0,"new authority successful empty projection");typeof(NewMapScopedFieldAiController).GetField("windupLife",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.SetValue(nextAi,(Func<long>)(()=>throw new InvalidOperationException("injected projection life failure")));Check(!nextAi.TryObserveWindupPresentation(out _)&&nextAi.IsRetired,"life callback failure retires and never sends empty cancellation");}

    var slots=(System.Collections.IDictionary)typeof(NewMapScopedFieldAiController).GetField("slots",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(nextAi)!;
    foreach(var value in slots.Values){Check(!(bool)value!.GetType().GetField("ProtectNextWindup",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(value)!,"no old protection in any target slot");}
   }
  }
  public void Dispose(){lock(Gate){Health.Dispose();Ai.Dispose();core.Dispose();journal.Dispose();store.Dispose();}}
 }
}
