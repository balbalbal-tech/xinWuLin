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
  flavor=mode;catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath("config/configured-world/maps.NEW168-170.v1.json"),Path.GetFullPath("client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  source=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json")).Monsters[100013604];Check(source.MapId==3&&source.PrototypeId==1183&&source.ModelId==4058&&source.SpawnId==13604,"exact real map3 spawn13604/entity100013604/proto1183/model4058");
  using(var f=new Fixture(true))
  {
   f.Hit(true);Check(f.Hp is >0 and <100,"actual nonfatal positive damage arms ordinary chase");
   Check(f.Entry is not null&&!(bool)Field(f.Entry,"Proximity")!,"actual manually acquired chaser, not fabricated proximity entry");
   Check((bool)Field(f.Entry!,"ReturnEligible")! == (mode=="candidate"),"baseline revokes and candidate retains only qualified manual return eligibility");
   f.Displace();var hp=f.Hp;f.Outside();double before=f.Distance;long now=Environment.TickCount64+1000;f.Session.TickOrdinaryChase(now);
   if(mode=="baseline")
   {Check(!f.Returning&&Math.Abs(f.Distance-before)<1e-7,"old actual owner drops chase and remains displaced rather than returning");Check(f.Hp==hp,"baseline did not heal");}
   else
   {
    Check(f.Returning&&f.Distance<before&&f.Distance>0,"actual current owner starts bounded navigation return from durable current pose");
    for(int i=1;i<20&&f.Returning;i++){double d=f.Distance;f.Session.TickOrdinaryChase(now+i*200);Check(d-f.Distance<=.400001,"return step never catches up beyond original400mm");Check(f.Hp==hp,"all real return pose commits preserve damaged HP");}
    Check(!f.Returning&&f.Distance<.0001&&f.Hp==hp,"arrived source home without heal");
   }
  }
  if(mode=="baseline"){Console.WriteLine($"PASS {count} baseline actual old manual-hit return observations");return;}
  using(var f=new Fixture(true))
  {
   f.Hit(true);long previous=f.NextAt;f.Hit(true);Check(f.NextAt==previous,"active same-life positive hit retains existing NextAt");
   f.Displace();f.Outside();long returnTick=Environment.TickCount64+1000;f.Session.TickOrdinaryChase(returnTick);Check(f.Returning,"return active before re-hit");while(Environment.TickCount64<returnTick)Thread.Sleep(1);f.MoveToTarget();long before=Environment.TickCount64;f.Hit(true);long after=Environment.TickCount64;
   Check(!f.Returning&&f.Entry is not null,"positive re-hit interrupts return and reacquires actual living target");
   long delay=NewConfiguredOrdinaryRetaliationPolicy.Current.FirstDelayMilliseconds;Check(f.NextAt>=before+delay&&f.NextAt<=after+delay,"after return retirement new chase explicitly uses existing FirstDelay");
  }
  using(var f=new Fixture(false)){f.Hit(true);Check(f.Entry is not null&&!(bool)Field(f.Entry,"ReturnEligible")!,"policy-disabled manual hit cannot gain return");f.Displace();f.Outside();f.Session.TickOrdinaryChase(Environment.TickCount64+1000);Check(!f.Returning,"policy-disabled still does not return");}
  using(var f=new Fixture(true)){for(int i=0;i<4;i++)f.Hit(true,true);Check(f.Hp==0,"actual fourth positive attack is lethal, not nonfatal return acquisition");f.Session.TickOrdinaryChase(Environment.TickCount64+1000);Check(f.Entry is null&&!f.Returning,"dead target cannot return or heal");}
  using(var f=new Fixture(true)){f.Hit(false);Check(f.Hp==100&&f.Entry is null,"actual committed miss does not create manual chase/return eligibility");}
  using(var f=new Fixture(true)){f.Hit(true);f.Displace();f.Outside();f.Position=f.Position with{MapEpoch=f.Position.MapEpoch+1};var hash=f.Save.Aggregate.Read().AggregateSha256;Check(f.Session.TickOrdinaryChase(Environment.TickCount64+1000).Length==0&&!f.Returning&&f.Save.Aggregate.Read().AggregateSha256==hash,"changed epoch retires without stale movement commit");}
  using(var f=new Fixture(true)){f.Hit(true);f.Displace();f.Outside();f.Session.Dispose();var hash=f.Save.Aggregate.Read().AggregateSha256;Check(f.Session.TickOrdinaryChase(Environment.TickCount64+1000).Length==0&&f.Save.Aggregate.Read().AggregateSha256==hash,"disposed owner cannot move offline");}
  using(var f=new Fixture(true))
  {
   f.Hit(true);var other=f.Save.Aggregate.Read().Combat!.Targets.First(t=>t.Identity.PrototypeId!=1183&&NewConfiguredOrdinaryReactionSource.Eligible(t.Identity)&&catalog.Contains(3,t.Identity.X,t.Identity.Z));
   f.SelectedEntity=other.Identity.EntityId;f.Hit(true);f.SelectedEntity=source.EntityId;f.Displace();f.Outside();f.Session.TickOrdinaryChase(Environment.TickCount64+1000);Check(!f.Returning,"two actual manually hit retaliators do not gain single-owner return");
  }
  using(var f=new Fixture(true))
  {
   f.Hit(true);f.Displace();f.Outside();var r=f.Save.Aggregate.Read();while(r.PlayerLife!.Hp>0)r=f.Save.Aggregate.DamageOrdinaryPlayer(f.Save.OwnerLease!,r,r.PlayerLife.LifeSequence,r.PlayerLife.HealthRevision,25);
   string hash=r.AggregateSha256;Check(f.Session.TickOrdinaryChase(Environment.TickCount64+1000).Length==0&&!f.Returning&&f.Save.Aggregate.Read().AggregateSha256==hash,"actual durable player death retires return without further pose commit");
  }
  using(var f=new Fixture(true))
  {
   f.Hit(true);f.Displace();f.Outside();var fault=new Fault();typeof(FreshCombatQuestStore).GetField("faults",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(f.Save.Aggregate,fault);
   bool threw=false;try{f.Session.TickOrdinaryChase(Environment.TickCount64+1000);}catch(IOException){threw=true;}
   Check(threw&&fault.Fired&&f.Session.IsFaulted,"actual return pose post-publication failure locks owner, not fake cancellation");Check(f.Session.TickOrdinaryChase(Environment.TickCount64+2000).Length==0,"unknown return publication cannot emit subsequent movement");
  }
  Console.WriteLine($"PASS {count} candidate actual default ordinary manual-hit return checks; no FieldV4 or full Host/TCP");
 }
 // One retained cross-process budget for both flavors. Never reset by a fixture.
 sealed record SearchBudget(int Commits,long ElapsedMilliseconds,long StartedUtcMilliseconds);
 static void WriteSearchBudget(string path,SearchBudget budget)
 {File.WriteAllText(path+".next",System.Text.Json.JsonSerializer.Serialize(budget));File.Move(path+".next",path,true);}
 static bool SearchAttempt(Func<bool> matches,Action commit)
 {
  string path=Path.GetFullPath("tests/OrdinaryHitReturn/search-budget.json");
  var budget=System.Text.Json.JsonSerializer.Deserialize<SearchBudget>(File.ReadAllText(path))!;
  if(budget.StartedUtcMilliseconds!=0||budget.Commits>=128||budget.ElapsedMilliseconds>=45000)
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
  if(timer.ElapsedMilliseconds+budget.ElapsedMilliseconds>=45000)
   throw new InvalidOperationException("FIXTURE_NOT_COVERED: total search time exhausted; no retry");
  return matched;
 }
 sealed class Fixture:IDisposable
 {
  internal readonly NewOrdinaryCharacterDirectory DirectoryOwner;readonly INewCharacterRootSession game;readonly NewCharacterManagementLease management;readonly MemoryStream transport=new();internal readonly NewConfiguredManualLevelWorldSave Save;internal readonly NewConfiguredManualLevelCombatSession Session;internal NewConfiguredWorldPosition Position;readonly object gate=new();long sequence;double dx,dz;internal uint SelectedEntity=source.EntityId;
  internal Fixture(bool pilot)
  {
   string root=Path.GetFullPath($"tests/OrdinaryHitReturn/runtime/{(Environment.GetEnvironmentVariable("ORDINARY_HIT_RETURN_RUN")=="fixed03"?"fixed03/":"")}{flavor}/{++serial}");
   Directory.CreateDirectory(Path.GetDirectoryName(root)!); // Parent only; actual character root must remain absent.
   var factory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,Path.Combine(config,"quest1201-new-policy.v1.json"),Path.Combine(config,"all31-monster-registry.v1.json"),population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,pilot?NewConfiguredOrdinaryProximityPolicy.Pilot:null);
   string credential=Guid.NewGuid().ToString("N")+Guid.NewGuid().ToString("N");DirectoryOwner=NewOrdinaryCharacterDirectory.CreateFresh(root,factory,credential);management=DirectoryOwner.Authenticate(credential);
   var list=DirectoryOwner.List(management);var permit=DirectoryOwner.PrepareCreate(management,list.Revision,Guid.NewGuid(),"返位测"+serial,1);var created=DirectoryOwner.ConfirmCreate(management,permit);list=DirectoryOwner.List(management);var character=created.Character!;game=DirectoryOwner.OpenGameplay(management,DirectoryOwner.Select(management,list.Revision,character.SlotId));Save=game.WorldSave;
   var auth=new NewOrdinaryCharacterSelectionAuthorization(DirectoryOwner,management,game,transport,list,character);Check(Save.AuthorizeDirectorySelection(auth,transport,auth.Result.SelectionId,""),"actual fresh default14 directory selection authority");Check(Save.Aggregate.StorageSchemaVersion==14,"current actual Store schema14");
   Position=new(3,1000003,Save.Position.MapEpoch+1,Save.Position.Revision+1,source.X,source.Z);Session=new(gate,Save,catalog,population,()=>Position,Position);
   bool found=false;for(int i=0;i<32;i++){double angle=i*Math.PI/16,x=Math.Cos(angle),z=Math.Sin(angle);if(catalog.ContainsSegment(3,source.X,source.Z,source.X+x*13,source.Z+z*13)){dx=x;dz=z;found=true;break;}}
   Check(found,"actual source map navigation supports bounded test direction; no synthetic mesh");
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
  public void Dispose(){Session.Dispose();game.Dispose();DirectoryOwner.Dispose();transport.Dispose();}
 }
}
