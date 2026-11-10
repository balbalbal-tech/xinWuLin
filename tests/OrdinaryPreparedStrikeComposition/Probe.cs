using System.Reflection;
using System.Collections;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201.Persistence;
static class Probe
{
 static int count,serial;static string flavor="";static void Check(bool value,string text){if(!value)throw new Exception(text);Console.WriteLine($"PASS {++count} {text}");}
 static readonly string config=Path.GetFullPath("config/new-configured-world");static NewConfiguredWorldCatalog catalog=null!;static NewConfiguredPopulationCatalog population=null!;static NewDefaultGenericQuestStartup startup=null!;static MonsterRow source=null!;
 sealed class Fault:IQuestStoreFaultInjector{internal bool Fired;public void Hit(QuestStoreFaultPoint point){if(point==QuestStoreFaultPoint.AfterCommitPublish){Fired=true;throw new IOException("controlled return pose publication unknown");}}}
 static object? Field(object o,string name)=>o.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)!.GetValue(o);
 internal static void Run(string mode)
 {
  flavor="candidate";catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath("config/configured-world/maps.NEW168-170.v1.json"),Path.GetFullPath("client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));source=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json")).Monsters[100013604];
  using(var f=new Fixture(true)){f.Hit(true);ReturnHome(f);}
  using(var f=new Fixture(true))
  {
   f.PreparedHit();Check(f.Entry is not null&&(bool)Field(f.Entry,"ReturnEligible")!,"prepared positive settlement grants only same actual eligible source");
   f.Displace();f.Outside();long tick=Environment.TickCount64+1000;f.Session.TickOrdinaryChase(tick);Check(f.Returning,"prepared-hit chase starts actual return");while(Environment.TickCount64<tick)Thread.Sleep(1);
   // Deliberately stable-pose component scheduling, not the normal Host200ms AI loop.
   f.PreparedHit();Check(!f.Returning&&f.Entry is not null,"prepared re-hit interrupts return via shared AttackOwned");long delay=NewConfiguredOrdinaryRetaliationPolicy.Current.FirstDelayMilliseconds;Check(f.NextAt>=f.AdvanceBefore+delay&&f.NextAt<=f.AdvanceAfter+delay,"actual Advance double-sided time bound proves FirstDelay rearm, not retained cooldown");ReturnHome(f);
  }
  using(var f=new Fixture(true))
  {
   f.MoveToTarget();var r=f.Request();Check(f.Session.StartPreparedStrike(r).Accepted,"prepare admitted");Check(f.Session.Attack(r.Attack).Code=="Rejected:prepared_strike_busy","public ordinary gate shares pending lock");Check(f.Session.CancelPreparedStrike(f.Control(r)).State?.Phase=="Cancelled","confirmed cancel");Check(f.Session.Attack(r.Attack).Code=="Committed","cancel preserves ordinary attack sequence");
   var next=f.Request();Check(f.Session.StartPreparedStrike(next).Accepted,"second prepare admitted before cooldown");Thread.Sleep(310);Check(f.Session.AdvancePreparedStrike()?.Phase=="Rejected","prepared direct AttackOwned cannot bypass750ms core cooldown");
  }
  using(var f=new Fixture(true))
  {
   f.MoveToTarget();var r=f.Request();f.Session.StartPreparedStrike(r);string hash=f.Save.Aggregate.Read().AggregateSha256;f.Active=false;Thread.Sleep(310);Check(f.Session.AdvancePreparedStrike()?.Phase=="Cancelled"&&f.Save.Aggregate.Read().AggregateSha256==hash,"inactive owner cancels without settlement");
   f.Active=true;r=f.Request();Check(f.Session.StartPreparedStrike(r).Accepted,"same still-valid owner can prepare after cancellation");var root=f.Save.Aggregate.Read();while(root.PlayerLife!.Hp>0)root=f.Save.Aggregate.DamageOrdinaryPlayer(f.Save.OwnerLease!,root,root.PlayerLife.LifeSequence,root.PlayerLife.HealthRevision,25);Thread.Sleep(310);Check(f.Session.AdvancePreparedStrike()?.Phase=="Cancelled"&&f.Entry is null,"actual player death prevents prepared retaliation acquisition");
  }
  using(var f=new Fixture(true))
  {
   f.MoveToTarget();var r=f.Request();f.Session.StartPreparedStrike(r);var fault=new Fault();typeof(FreshCombatQuestStore).GetField("faults",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(f.Save.Aggregate,fault);Thread.Sleep(310);Check(f.Session.AdvancePreparedStrike()?.Phase=="OutcomeUnknown"&&fault.Fired&&f.Session.IsFaulted,"actual damage publish exception remains unknown in composition");Check(!f.Session.CancelPreparedStrike(f.Control(r)).Accepted,"unknown never becomes cancelled");bool blocked=false;try{f.Session.Attack(r.Attack);}catch(InvalidOperationException){blocked=true;}Check(blocked&&f.Session.TickOrdinaryChase(Environment.TickCount64).Length==0,"unknown cannot attack or emit later movement");
  }
  using(var f=new Fixture(true))
  {
   f.Hit(true);f.Displace();f.Outside();long tick=Environment.TickCount64+1000;f.Session.TickOrdinaryChase(tick);Check(f.Returning,"actual return owner active for AI-before-prepare case");while(Environment.TickCount64<tick)Thread.Sleep(1);
   f.MoveToTarget();var r=f.Request();Check(f.Session.StartPreparedStrike(r).Accepted,"prepare against current returning target admitted");int hp=f.Hp;long revision=f.Save.Aggregate.Read().OrdinaryPoses!.PoseRevision;
   Thread.Sleep(210);f.Session.TickOrdinaryChase(Environment.TickCount64);Check(f.Save.Aggregate.Read().OrdinaryPoses!.PoseRevision>revision,"actual ordinary AI tick publishes return pose before due prepared advance");Thread.Sleep(110);var state=f.Session.AdvancePreparedStrike();Check(state?.Phase=="Cancelled"&&state.Code.Contains("target_pose")&&f.Hp==hp,"real AI tick then due Advance retains strict global-pose cancellation; not full Host");
  }
  using(var f=new Fixture(false)){f.PreparedHit();Check(f.Entry is not null&&!(bool)Field(f.Entry,"ReturnEligible")!,"prepared positive hit without pilot policy cannot gain return");}
  using(var f=new Fixture(true))
  {
   f.PreparedHit();var other=f.Save.Aggregate.Read().Combat!.Targets.First(t=>t.Identity.PrototypeId!=1183&&NewConfiguredOrdinaryReactionSource.Eligible(t.Identity)&&catalog.Contains(3,t.Identity.X,t.Identity.Z));f.SelectedEntity=other.Identity.EntityId;f.PreparedHit();var others=(IDictionary)Field(f.Session,"retaliators")!;Check(others[other.Identity.EntityId] is{} entry&&!(bool)Field(entry,"ReturnEligible")!,"prepared other source stays ineligible");f.SelectedEntity=source.EntityId;f.Displace();f.Outside();f.Session.TickOrdinaryChase(Environment.TickCount64+1000);Check(!f.Returning,"two prepared-hit pursuers cannot gain single-owner return");
  }
  Console.WriteLine($"PASS {count} independent actual current14 composed ordinary/prepared return checks; no full Host/TCP");
 }
 static void ReturnHome(Fixture f)
 {
  int hp=f.Hp;f.Displace();f.Outside();long tick=Environment.TickCount64+1000;f.Session.TickOrdinaryChase(tick);Check(f.Returning,"ordinary positive hit under composed gate returns");for(int i=1;i<20&&f.Returning;i++)f.Session.TickOrdinaryChase(tick+i*200);Check(!f.Returning&&f.Distance<.0001&&f.Hp==hp,"composed ordinary return arrives without healing");
 }
 // One retained cross-process budget for both flavors. Never reset by a fixture.
 sealed record SearchBudget(int Commits,long ElapsedMilliseconds,long StartedUtcMilliseconds);
 static void WriteSearchBudget(string path,SearchBudget budget)
 {File.WriteAllText(path+".next",System.Text.Json.JsonSerializer.Serialize(budget));File.Move(path+".next",path,true);}
 static bool SearchAttempt(Func<bool> matches,Action commit)
 {
  string path=Path.GetFullPath("tests/OrdinaryPreparedStrikeComposition/search-budget.json");
  var budget=System.Text.Json.JsonSerializer.Deserialize<SearchBudget>(File.ReadAllText(path))!;
  if(budget.StartedUtcMilliseconds!=0||budget.Commits>=64||budget.ElapsedMilliseconds>=20000)
   throw new InvalidOperationException("FIXTURE_NOT_COVERED: retained total search budget exhausted or interrupted; no retry");
  long start=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
  WriteSearchBudget(path,budget with{StartedUtcMilliseconds=start});
  var timer=System.Diagnostics.Stopwatch.StartNew();
  bool matched=false;int reserved=budget.Commits;
  try
  {
   matched=matches();
   if(!matched){reserved++;WriteSearchBudget(path,budget with{Commits=reserved,StartedUtcMilliseconds=start});commit();}
  }
  finally
  {
   long elapsed=budget.ElapsedMilliseconds+timer.ElapsedMilliseconds;
   WriteSearchBudget(path,new SearchBudget(reserved,elapsed,0));
  }
  if(timer.ElapsedMilliseconds+budget.ElapsedMilliseconds>=20000)
   throw new InvalidOperationException("FIXTURE_NOT_COVERED: total search time exhausted; no retry");
  return matched;
 }
 sealed class Fixture:IDisposable
 {
  internal readonly NewOrdinaryCharacterDirectory DirectoryOwner;readonly INewCharacterRootSession game;readonly NewCharacterManagementLease management;readonly MemoryStream transport=new();internal readonly NewConfiguredManualLevelWorldSave Save;internal readonly NewConfiguredManualLevelCombatSession Session;internal NewConfiguredWorldPosition Position;readonly object gate=new();long sequence,preparation;internal long AdvanceBefore,AdvanceAfter;internal bool Active=true;double dx,dz;internal uint SelectedEntity=source.EntityId;
  internal Fixture(bool pilot)
  {
   string root=Path.GetFullPath($"tests/OrdinaryPreparedStrikeComposition/runtime/{flavor}/{++serial}");
   Directory.CreateDirectory(Path.GetDirectoryName(root)!); // Parent only; actual character root must remain absent.
   var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,pilot?NewConfiguredOrdinaryProximityPolicy.Pilot:null);
   string credential=Guid.NewGuid().ToString("N")+Guid.NewGuid().ToString("N");DirectoryOwner=NewOrdinaryCharacterDirectory.CreateFresh(root,factory,credential);management=DirectoryOwner.Authenticate(credential);
   var list=DirectoryOwner.List(management);var permit=DirectoryOwner.PrepareCreate(management,list.Revision,Guid.NewGuid(),"返位测"+serial,1);var created=DirectoryOwner.ConfirmCreate(management,permit);list=DirectoryOwner.List(management);var character=created.Character!;game=DirectoryOwner.OpenGameplay(management,DirectoryOwner.Select(management,list.Revision,character.SlotId));Save=game.WorldSave;
   var auth=new NewOrdinaryCharacterSelectionAuthorization(DirectoryOwner,management,game,transport,list,character);Check(Save.AuthorizeDirectorySelection(auth,transport,auth.Result.SelectionId,""),"actual fresh default14 directory selection authority");Check(Save.Aggregate.StorageSchemaVersion==14,"current actual Store schema14");
   Position=new(3,1000003,Save.Position.MapEpoch+1,Save.Position.Revision+1,source.X,source.Z);Session=new(gate,Save,catalog,population,()=>Position,Position);
   bool found=false;for(int i=0;i<32;i++){double angle=i*Math.PI/16,x=Math.Cos(angle),z=Math.Sin(angle);if(catalog.ContainsSegment(3,source.X,source.Z,source.X+x*13,source.Z+z*13)){dx=x;dz=z;found=true;break;}}
   Check(found,"actual source map navigation supports bounded test direction; no synthetic mesh");
   Check(Session.EnablePreparedStrike(gate,true,NewConfiguredPreparedStrikeProtocol.Mode,()=>new(transport,Active&&DirectoryOwner.IsCurrentGameplay(management,game,list.DirectoryId,list.Revision,character),true,false)),"explicit genuine directory current owner enables preparation");
  }
  internal TargetState Target=>Save.Aggregate.Read().Combat!.Targets.Single(t=>t.Identity.EntityId==SelectedEntity);
  internal int Hp=>Target.Hp;internal OrdinaryTargetPose Pose=>Save.Aggregate.ReadOrdinaryPose(Save.Aggregate.Read(),Target);internal double Distance=>Math.Sqrt(Math.Pow(Pose.X-source.X,2)+Math.Pow(Pose.Z-source.Z,2));
  internal object? Entry=>((IDictionary)Field(Session,"retaliators")!)[source.EntityId];internal long NextAt=>(long)Field(Entry!,"NextAt")!;internal bool Returning=>Field(Session,"ordinaryReturn") is not null;
  internal void MoveToTarget(){var q=Pose;Move(q.X,q.Z);}
  void Move(double x,double z){Position=Position with{Revision=Position.Revision+1,X=x,Z=z};Save.Commit(Position);}
  internal void Outside()=>Move(source.X+dx*13,source.Z+dz*13);
  internal void Displace()
  {
   for(int i=0;i<10;i++){var r=Save.Aggregate.Read();var q=Pose;var next=q with{X=q.X+dx*.4,Z=q.Z+dz*.4,Moving=true};Save.Aggregate.CommitOrdinaryPoses(Save.OwnerLease!,Session.TalkFamilyOwnedJournal,r,r.OrdinaryPoses!.PoseRevision,[next]);}
  }
  internal void Hit(bool positive,bool allowLethal=false)
  {
   MoveToTarget();bool found=false;
   while(true){if(SearchAttempt(()=>{var r=Save.Aggregate.Read();var predicted=NewOrdinarySourceDamagePolicy.Resolve(r.AggregateSha256,Target,null);return positive?predicted.Damage>0&&(allowLethal||predicted.Damage<Hp):predicted.Damage==0;},()=>Move(Position.X,Position.Z))){found=true;break;}}
   Check(found,"bounded actual-root source damage predicate found; no random override");Thread.Sleep(760);
   var t=Target;var r0=Save.Aggregate.Read();var reply=Session.Attack(new(1,++sequence,3,Position.MapEpoch,Position.Revision,t.Identity.EntityId,t.Generation,t.Revision){RuntimePoseRevision=r0.OrdinaryPoses!.PoseRevision});
   Check(reply.Code=="Committed"&&(positive?Hp<t.Hp:Hp==t.Hp&&reply.SourceDamageOutcome=="miss"),"actual authoritative "+(positive?"positive":"miss")+" attack, distinct from intent");
  }
  internal NewPreparedStrikeStart Request(){var t=Target;return new(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,++preparation,Session.PreparedStrikeScope!,new(1,++sequence,3,Position.MapEpoch,Position.Revision,t.Identity.EntityId,t.Generation,t.Revision){RuntimePoseRevision=Save.Aggregate.Read().OrdinaryPoses!.PoseRevision});}
  internal NewPreparedStrikeControl Control(NewPreparedStrikeStart r)=>new(1,NewConfiguredPreparedStrikeProtocol.Mode,r.PreparationSequence,Session.PreparedStrikeScope!);
  internal void PreparedHit()
  {
   MoveToTarget();while(!SearchAttempt(()=>{var r=Save.Aggregate.Read();var d=NewOrdinarySourceDamagePolicy.Resolve(r.AggregateSha256,Target,null);return d.Damage>0&&d.Damage<Hp;},()=>Move(Position.X,Position.Z))){}
   Thread.Sleep(760);var request=Request();int hp=Hp;Check(Session.StartPreparedStrike(request).Accepted,"real prepared positive candidate admission");Thread.Sleep(310);AdvanceBefore=Environment.TickCount64;var result=Session.AdvancePreparedStrike();AdvanceAfter=Environment.TickCount64;Check(result?.Phase=="Committed"&&Hp<hp,"real prepared authority positive damage");
  }
  public void Dispose(){Session.Dispose();game.Dispose();DirectoryOwner.Dispose();transport.Dispose();}
 }
}
