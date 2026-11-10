using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201.Persistence;
static class Probe
{
 static int checks,serial;
 static void Check(bool value,string label){if(!value)throw new Exception(label);Console.WriteLine($"PASS {++checks} {label}");}
 static void Invalid(Action action,string label){try{action();}catch(InvalidDataException){Check(true,label);return;}throw new Exception("expected invalid: "+label);}
 internal sealed class Clock:TimeProvider{internal long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
 sealed class Fault(QuestStoreFaultPoint point,Action? callback=null):IQuestStoreFaultInjector{public bool HitExpected;public void Hit(QuestStoreFaultPoint p){if(p!=point)return;HitExpected=true;callback?.Invoke();throw new IOException("controlled_real_store_fault_"+p);}}
 static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
 static NewConfiguredWorldCatalog catalog=null!;static NewConfiguredPopulationCatalog population=null!;static NewConfiguredNpcSourceCatalog npcs=null!;static MonsterRow target=null!;
 internal static void Run()
 {
  Check(typeof(NewConfiguredManualLevelCombatSession).Assembly==typeof(Probe).Assembly,"complete current session compiled in probe, not retained session");
  catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath("config/configured-world/maps.NEW168-170.v1.json"),Path.GetFullPath("client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  population=NewConfiguredPopulationCatalog.Load(Path.GetFullPath("config/new-configured-world/population.packed.v1.json"),true);
  npcs=NewConfiguredNpcSourceCatalog.Load(Path.GetFullPath("config/new-configured-world/npc-readonly-source.v1.json.gz"));
  var registry=All31Registry.LoadFile(Path.GetFullPath("config/new-configured-world/all31-monster-registry.v1.json"));
  target=registry.Monsters.Values.Where(m=>m.MapId==9&&catalog.Contains(9,m.X,m.Z)).OrderBy(m=>m.EntityId).First();
  Check(catalog.PlayableMaps.Count==31&&catalog.RequirePlayable(9).ExperimentalNavigation is null,"exact ordinary31 catalog, test contact on actual native map9 source monster");
  using(var f=new Fixture(false))
  {
   Check(!f.Session.EnablePreparedStrike(new object(),true,NewConfiguredPreparedStrikeProtocol.Mode,f.Observe,f.Time),"wrong Host gate fails closed");
   Check(!f.Session.EnablePreparedStrike(f.Gate,false,NewConfiguredPreparedStrikeProtocol.Mode,f.Observe,f.Time),"server disabled fails closed");
   Check(!f.Session.EnablePreparedStrike(f.Gate,true,"old-skill",f.Observe,f.Time),"unnegotiated mode fails closed");
   f.Enable();var r=f.StartRequest();NewConfiguredPreparedStrikeProtocol.Validate(r);
   Invalid(()=>NewConfiguredPreparedStrikeProtocol.Validate(r with{Version=2}),"version rejected");
   Invalid(()=>NewConfiguredPreparedStrikeProtocol.Validate(r with{Slot="2140"}),"foreign original slot rejected");
   Invalid(()=>NewConfiguredPreparedStrikeProtocol.Validate(r with{PreparationSequence=0}),"zero prepare sequence rejected");
   Invalid(()=>NewConfiguredPreparedStrikeProtocol.Validate(r with{Attack=r.Attack with{RuntimePoseRevision=0}}),"zero pose rejected");
   Invalid(()=>NewConfiguredPreparedStrikeProtocol.Validate(r with{Scope=r.Scope with{PlayerLifeSequence=0}}),"zero life rejected");
   Check(JsonSerializer.Deserialize<NewPreparedStrikeStart>(JsonSerializer.Serialize(r))==r,"contract exact roundtrip");
   try{JsonSerializer.Deserialize<NewPreparedStrikeStart>("{}");throw new Exception("missing fields accepted");}catch(JsonException){Check(true,"missing incoming fields fail JSON required");}
   long revision=f.Save.Aggregate.Read().StoreRevision;
   Check(f.Session.StartPreparedStrike(r).Accepted,"prepare admitted");
   Check(f.Save.Aggregate.Read().StoreRevision==revision&&f.Hp==100,"preparation mutates no store or HP");
   Check(f.Session.StartPreparedStrike(r).Code=="Replay","same prepare replay does not restart timer");
   Check(!f.Session.StartPreparedStrike(r with{Attack=r.Attack with{RequestSequence=2}}).Accepted,"same prepare different attack rejected");
   Check(f.Session.Attack(r.Attack).Code=="Rejected:prepared_strike_busy","public ordinary blocked during preparation");
   f.Time.Now=299;Check(f.Session.AdvancePreparedStrike() is{Phase:"Preparing",RemainingMilliseconds:1},"299ms not settled");
   f.Time.Now=300;var done=f.Session.AdvancePreparedStrike()!;NewConfiguredPreparedStrikeProtocol.Validate(done);
   Check(done is{Phase:"Committed",AttackResult.Code:"Committed"}&&f.Hp==75,"exact300ms one real authoritative25 damage");
   long after=f.Save.Aggregate.Read().StoreRevision;Check(f.Session.AdvancePreparedStrike()==done&&f.Save.Aggregate.Read().StoreRevision==after,"repeat advance no second commit");
   Check(f.Session.CancelPreparedStrike(f.Control()).State==done,"late cancel cannot undo committed result");
   var second=f.StartRequest(2,2);Check(f.Session.StartPreparedStrike(second).Accepted,"independent next preparation admitted");f.Time.Now=600;
   Check(f.Session.AdvancePreparedStrike() is{Phase:"Rejected"}&&f.Hp==75,"existing core750ms cooldown not bypassed by fake preparation clock");
  }
  using(var f=new Fixture())
  {
   var r=f.StartRequest();f.Session.StartPreparedStrike(r);f.Time.Now=400;
   Check(f.Session.CancelPreparedStrike(f.Control()).State?.Phase=="Cancelled","cancel wins after due but before settlement");
   Check(f.Session.AdvancePreparedStrike()?.Phase=="Cancelled"&&f.Hp==100,"cancelled due never settles");
   Check(f.Session.Attack(r.Attack).Code=="Committed","cancel and blocked prepare do not consume ordinary attack sequence1");
  }
  foreach(string cause in new[]{"moving","connection","roster","position","death","life","pose"})using(var f=new Fixture())
  {
   f.Session.StartPreparedStrike(f.StartRequest());
   if(cause=="moving")f.Moving=true;if(cause=="connection")f.Connection=new object();if(cause=="roster")f.Roster=false;
   if(cause=="position")f.Position=f.Position with{Revision=f.Position.Revision+1};
   if(cause is "death" or "life")
   {
    var root=f.Save.Aggregate.Read();root=f.Save.Aggregate.DamageOrdinaryPlayer(f.Save.OwnerLease!,root,root.PlayerLife!.LifeSequence,root.PlayerLife.HealthRevision,100);
    if(cause=="life")
    {
     f.Position=f.Position with{MapEpoch=f.Position.MapEpoch+1,Revision=f.Position.Revision+1};
     using var replacement=new NewConfiguredManualLevelCombatSession(f.Gate,f.Save,catalog,population,()=>f.Position,f.Position);
     root=f.Save.Aggregate.Read();f.Save.Aggregate.ReviveOrdinaryPlayer(f.Save.OwnerLease!,root,root.PlayerLife!.LifeSequence,root.PlayerLife.HealthRevision,root.PlayerLife.DeathNonce!,root.Position);
     Check(f.Save.Aggregate.Read().PlayerLife!.LifeSequence==2,"actual dead entry and revive change life sequence");
    }
   }
   if(cause=="pose")
   {
    var root=f.Save.Aggregate.Read();var t=f.Core.Snapshot().Targets.Single(t=>t.Identity.EntityId==target.EntityId);var pose=f.Save.Aggregate.ReadOrdinaryPose(root,t);
    f.Save.Aggregate.CommitOrdinaryPoses(f.Save.OwnerLease!,f.Session.TalkFamilyOwnedJournal,root,root.OrdinaryPoses!.PoseRevision,new[]{pose with{Heading=pose.Heading+1}});
   }
   f.Time.Now=300;var result=f.Session.AdvancePreparedStrike();Check(result?.Phase=="Cancelled"&&f.Hp==100,"due current-owner revalidation: "+cause);
  }
  using(var f=new Fixture())
  {
   f.Session.StartPreparedStrike(f.StartRequest());var root=f.Save.Aggregate.Read();f.Save.Aggregate.DamageOrdinaryPlayer(f.Save.OwnerLease!,root,root.PlayerLife!.LifeSequence,root.PlayerLife.HealthRevision,1);
   f.Time.Now=300;Check(f.Session.AdvancePreparedStrike()?.Phase=="Committed"&&f.Hp==75&&f.Save.Aggregate.Read().PlayerLife!.Hp==99,"unrelated actual store revision retained; attack rereads authoritative current root");
  }
  using(var f=new Fixture(training:true))
  {
   f.Session.StartPreparedStrike(f.StartRequest());var root=f.Save.Aggregate.Read();
   root=f.Save.Aggregate.ClaimTrainingWeapon(f.Save.OwnerLease!,root,Guid.NewGuid().ToString("N"));
   root=f.Save.Aggregate.EquipTrainingWeapon(f.Save.OwnerLease!,root,Guid.NewGuid().ToString("N"));
   string equippedRoot=root.AggregateSha256;var weapon=root.Equipment!.Instance;
   f.Time.Now=300;Check(f.Session.AdvancePreparedStrike()?.Phase=="Committed","actual training equipment changed during preparation still uses owned settlement");
   var binding=f.Save.Aggregate.Read().Maps[9].DamageBinding!;
   Check(binding.BeforeAggregateSha256==equippedRoot&&binding.Source!.Weapon==weapon,"settlement captures current equipped source instance/root, not preparation damage");
  }
  using(var f=new Fixture())
  {
   var request=f.StartRequest();f.Session.StartPreparedStrike(request);var root=f.Save.Aggregate.Read();
   var fault=new Fault(QuestStoreFaultPoint.AfterCommitPublish);typeof(FreshCombatQuestStore).GetField("faults",Private)!.SetValue(f.Save.Aggregate,fault);
   try{f.Save.Aggregate.DamageOrdinaryPlayer(f.Save.OwnerLease!,root,root.PlayerLife!.LifeSequence,root.PlayerLife.HealthRevision,1);}catch(IOException){}
   Check(fault.HitExpected&&f.Save.IsFaulted,"independent store transaction actually faults after publication during preparation");
   Check(!f.Session.CancelPreparedStrike(f.Control()).Accepted&&f.Session.ReadPreparedStrike(f.Control()).State?.Phase=="OutcomeUnknown","external published fault cannot become cancelled or retried");
  }
  foreach(var point in new[]{QuestStoreFaultPoint.BeforeCommitPublish,QuestStoreFaultPoint.AfterCommitPublish})using(var f=new Fixture())
  {
   var request=f.StartRequest();f.Session.StartPreparedStrike(request);Check(NewConfiguredQuest1201Save.Stored(f.Position)==f.Save.Aggregate.Read().Position,"entry position already durable; Attack save.Commit no-op");int files=Directory.GetFiles(Path.Combine(f.Directory,"aggregate"),"commit-*.json").Length;
   var fault=new Fault(point,()=>{Check(f.Session.Attack(request.Attack).Code=="Rejected:prepared_strike_busy","reentrant ordinary remains gated during actual "+point);Check(!f.Session.CancelPreparedStrike(f.Control()).Accepted,"reentrant cancel cannot interrupt settlement");});
   typeof(FreshCombatQuestStore).GetField("faults",Private)!.SetValue(f.Save.Aggregate,fault);
   f.Time.Now=300;var result=f.Session.AdvancePreparedStrike();
   Check(fault.HitExpected&&result?.Phase=="OutcomeUnknown"&&f.Session.IsFaulted,"real persistence exception locks unknown: "+point);
   Check(!f.Session.CancelPreparedStrike(f.Control()).Accepted&&!f.Session.StartPreparedStrike(request with{PreparationSequence=2,Attack=request.Attack with{RequestSequence=2}}).Accepted,"unknown cannot cancel/retry: "+point);
   Check(f.Session.ReadPreparedStrike(f.Control()).State?.Phase=="OutcomeUnknown","read retains unknown terminal");
   int after=Directory.GetFiles(Path.Combine(f.Directory,"aggregate"),"commit-*.json").Length;
   Check(after==files+(point==QuestStoreFaultPoint.AfterCommitPublish?1:0),"actual committed file publication boundary: "+point);
   if(point==QuestStoreFaultPoint.AfterCommitPublish)
   {
    string directory=Path.Combine(f.Directory,"aggregate"),last=System.IO.Directory.GetFiles(directory,"commit-*.json").Order().Last();
    using var commit=JsonDocument.Parse(File.ReadAllBytes(last));using var aggregate=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(directory,commit.RootElement.GetProperty("aggregateFile").GetString()!)));
    string mapHash=aggregate.RootElement.GetProperty("mapHashes").GetProperty("9").GetString()!;using var map=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(directory,"map-"+mapHash+".json")));
    Check(map.RootElement.GetProperty("kind").GetString()=="Damage"&&map.RootElement.GetProperty("damage").GetInt32()==25,"unknown after publish is actual durable damage mutation, not position save");
    var hp=map.RootElement.GetProperty("after").GetProperty("targets").EnumerateArray().Single(x=>x.GetProperty("identity").GetProperty("entityId").GetUInt32()==target.EntityId).GetProperty("hp").GetInt32();
    Check(hp==75,"published target75 despite unknown outcome; no automatic retry");
   }
  }
  Console.WriteLine($"PASS {checks} actual prepared strike owner checks; no Host/UI/TCP/default enablement claim");
 }
 sealed class Fixture:IDisposable
 {
  internal readonly object Gate=new();internal object Connection=new();internal bool Moving,Roster=true;internal readonly Clock Time=new();internal readonly NewConfiguredManualLevelWorldSave Save;internal readonly NewConfiguredManualLevelCombatSession Session;internal readonly WorldCombatCore Core;internal NewConfiguredWorldPosition Position;internal string Directory;
  internal int Hp=>Core.Snapshot().Targets.Single(t=>t.Identity.EntityId==target.EntityId).Hp;
  internal NewPreparedStrikeHostFrame Observe()=>new(Connection,true,Roster,Moving);
  internal Fixture(bool enable=true,bool training=false)
  {
   Directory=Path.GetFullPath("tests/ConfiguredPreparedStrikeOwner/runtime/case"+(++serial));
   if(training)
   {
    string config=Path.GetFullPath("config/new-configured-world");var startup=NewDefaultGenericQuestStartup.Load(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
    Save=new(Directory,catalog,9,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,npcs.IdentitySha256,startup,OrdinaryGenericFreshCreationPolicy.CreateNamed("技能测试",1),trainingDamage:true);
   }
   else Save=new(Directory,catalog,9,Path.GetFullPath("config/new-configured-world/quest1201-new-policy.v1.json"),Path.GetFullPath("config/new-configured-world/all31-monster-registry.v1.json"),population.IdentitySha256,npcs.IdentitySha256);
   // Outer authentication is a fixture seam, not a wire/authentication claim; no access-token reads.
   typeof(NewConfiguredManualLevelWorldSave).GetMethod("BindAuthorizedOwner",Private)!.Invoke(Save,null);
   Position=Save.Position with{MapEpoch=Save.Position.MapEpoch+1,Revision=Save.Position.Revision+1,X=target.X,Z=target.Z};
   Session=new(Gate,Save,catalog,population,()=>Position,Position);Core=(WorldCombatCore)typeof(NewConfiguredManualLevelCombatSession).GetField("core",Private)!.GetValue(Session)!;
   if(enable)Enable();
  }
  internal void Enable()=>Check(Session.EnablePreparedStrike(Gate,true,NewConfiguredPreparedStrikeProtocol.Mode,Observe,Time),"explicit exact owner negotiation");
  internal NewPreparedStrikeStart StartRequest(long prepare=1,long attack=1)
  {
   var t=Core.Snapshot().Targets.Single(t=>t.Identity.EntityId==target.EntityId);
   return new(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,prepare,Session.PreparedStrikeScope!,new(1,attack,Position.ClientMapId,Position.MapEpoch,Position.Revision,target.EntityId,t.Generation,t.Revision){RuntimePoseRevision=Save.Aggregate.Read().OrdinaryPoses?.PoseRevision});
  }
  internal NewPreparedStrikeControl Control(long prepare=1)=>new(1,NewConfiguredPreparedStrikeProtocol.Mode,prepare,Session.PreparedStrikeScope!);
  public void Dispose(){Session.Dispose();Save.Dispose();}
 }
}
