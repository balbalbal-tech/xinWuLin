using System.Text.Json;
using System.Text.Json.Nodes;
using System.IO.Compression;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
static class Probe
{
 static int checks;static void Check(bool value,string label){checks++;if(!value)throw new Exception(label);}
 internal sealed class Clock:TimeProvider{internal long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;public override DateTimeOffset GetUtcNow()=>DateTimeOffset.UnixEpoch.AddMilliseconds(Now);}
 sealed class Geometry(NewConfiguredWorldCatalog catalog):IServerHitGeometry{public bool Admits(HitSegment s)=>catalog.ContainsSegment(s.MapId,s.OwnerX,s.OwnerZ,s.TargetX,s.TargetZ);}
 static string Variant {
 get {
#if CANDIDATE
 return "candidate";
#else
 return "baseline";
#endif
 }}
 internal static void Run()
 {
  using(var f=new Fixture("overshoot",5))
  {
   Check(f.Hit().Code=="Committed","actual Core initial aggro hit");f.Move(1.6,0);f.Tick(250);
   Console.WriteLine($"OBSERVED {Variant} near-contact distance={f.Distance:R}; contact=1.5; requested_step=1.25");
#if CANDIDATE
   Check(f.Distance<=1.5&&f.Distance>=1.499998,"large step stops inside contact edge, not player");
#else
   Check(f.Distance<1,"old actual controller overlaps deep within contact distance");
#endif
  }
#if CANDIDATE
  foreach(double speed in new[]{2d,5d})foreach(long tick in new[]{1L,40L,250L})
  {
   using var f=new Fixture($"s{speed}-t{tick}",speed);Check(f.Hit().Code=="Committed","real aggro for each clock/speed");f.Move(1.6,0);
   for(int i=0;i<1000&&f.Distance>1.5;i++)f.Tick(tick);
   Check(f.Distance<=1.5&&f.Distance>=1.499998,"finite multi-tick reaches actual contact predicate");
   var p=f.Pose;f.Tick(tick);Check(f.Pose.X==p.X&&f.Pose.Z==p.Z,"no extra motion once in contact");
   Check(f.Ai.TryIssueStrike(f.Id) is not null,"actual controller strike admitted at final distance");
  }
  foreach(double distance in new[]{1.5,1.499999999,1.500000001})
  {
   using var f=new Fixture("boundary"+distance.ToString("R",System.Globalization.CultureInfo.InvariantCulture),5);Check(f.Hit().Code=="Committed","boundary aggro");f.Move(distance,0);var before=f.Pose;f.Tick(250);
   if(distance<=1.5)Check(f.Pose.X==before.X&&f.Pose.Z==before.Z,"equal/inside radius remains stationary");
   else Check(f.Distance<=1.5&&f.Distance>=1.499998,"just outside closes with inward numerical allowance");
   Check(f.Ai.TryIssueStrike(f.Id) is not null,"exact boundary cases can strike");
  }
  using(var f=new Fixture("moving-player",5))
  {
   Check(f.Hit().Code=="Committed","moving player aggro");f.Move(3,0);f.Tick(100);Check(Math.Abs(f.Pose.X-f.HomeX-.5)<1e-8,"small chase retains speed budget");
   f.Move(1.6,1.2);for(int i=0;i<10&&f.Distance>1.5;i++)f.Tick(100);
   Check(f.Distance<=1.5&&f.Distance>=1.499998,"new owner position used, not cached old destination");
   double homeBefore=f.HomeDistance;f.Alive=false;f.Tick(100);Check(f.HomeDistance<homeBefore,"dead owner triggers normal return not contact cap");
   for(int i=0;i<50&&f.HomeDistance>1e-8;i++)f.Tick(100);
   Check(f.HomeDistance<1e-8&&f.Pose.Mode==NewFieldAiMode.Idle,"return reaches source home and idle");Check(f.Ai.TryIssueStrike(f.Id) is null,"dead owner cannot strike");
  }
  using(var f=new Fixture("obstructed",5,true))
  {
   Check(f.Hit().Code=="Committed","obstacle aggro");f.Move(1.2,0);Check(!f.Direct,"actual polygon navigation blocks direct contact");
   Check(f.Catalog.FindAuthoritativePath(9,f.HomeX,f.HomeZ,f.PlayerX,f.PlayerZ) is {Count:>1},"actual portal path goes around wall");
   f.Tick(100);Check(f.HomeDistance>.49&&f.HomeDistance<.51,"blocked line keeps full half-unit route budget even inside radius");Check(f.Ai.TryIssueStrike(f.Id) is null,"obstruction still rejects attack");
  }
  foreach(double radius in new[]{1e-12,1e-8,.000001,1.5})
  {
   double step=NewMapScopedFieldAiController.ContactLimitedStep(2,radius+1e-8,radius);double remaining=radius+1e-8-step;
   Check(step>=0&&step<=2&&remaining>=0&&remaining<=radius,"tiny positive radius finite nonnegative budget/contact");
  }
  foreach(double range in new[]{0d,-1d,double.NaN,double.PositiveInfinity,double.NegativeInfinity})
  {bool rejected=false;try{new NewFieldAiPolicy(Range:range).Validate();}catch(InvalidDataException){rejected=true;}Check(rejected,"unchanged policy rejects zero/negative/nonfinite range");}
  foreach(double invalid in new[]{double.NaN,double.PositiveInfinity,double.NegativeInfinity})
  {using var f=new Fixture("invalid-owner"+invalid,5);Check(f.Hit().Code=="Committed","invalid owner precondition aggro");var before=f.Pose;f.Move(invalid,0);f.Tick(100);Check(f.Ai.IsRetired&&f.Pose.X==before.X&&f.Pose.Z==before.Z,"nonfinite owner rejected before moving");}
  Check(NewMapScopedFieldAiController.ContactLimitedStep(0,2,1.5)==0,"zero elapsed movement stays zero");
#endif
  Console.WriteLine($"PASS {checks} {Variant} actual controller/Core/journal contact-stop checks; real navigation on explicit synthetic mesh; not TCP/default client/original GS");
 }
 sealed class Fixture:IDisposable
 {
  internal readonly Clock Time=new();readonly object gate=new();internal readonly NewMapScopedFieldAiController Ai;internal readonly NewConfiguredWorldCatalog Catalog;internal readonly uint Id;internal readonly double HomeX,HomeZ;internal bool Alive=true;
  readonly FreshCombatQuestStore store;readonly MapJournal journal;readonly WorldCombatCore core;NewConfiguredWorldPosition position;long sequence;
  internal double PlayerX=>position.X;internal double PlayerZ=>position.Z;
  internal NewFieldAiPose Pose=>Ai.Snapshot().Single(p=>p.EntityId==Id);
  internal double Distance=>Math.Sqrt(Math.Pow(Pose.X-position.X,2)+Math.Pow(Pose.Z-position.Z,2));
  internal double HomeDistance=>Math.Sqrt(Math.Pow(Pose.X-HomeX,2)+Math.Pow(Pose.Z-HomeZ,2));
  internal bool Direct=>Catalog.ContainsSegment(9,Pose.X,Pose.Z,position.X,position.Z);
  internal Fixture(string name,double speed,bool obstacle=false)
  {
   var registry=All31Registry.LoadFile(Path.GetFullPath("config/new-configured-world/all31-monster-registry.v1.json"));
   var n=JsonNode.Parse(File.ReadAllText("config/new-configured-world/field-prototype-policy.new.v4.json"))!;n["enabled"]=true;
   foreach(var map in n["maps"]!.AsArray())if(map!["mapId"]!.GetValue<int>()==9)foreach(var rule in map!["rules"]!.AsArray())if(rule!["attack"] is not null)rule!["movementSpeed"]=speed;
   var bundle=NewMapScopedFieldPolicyBundle.Parse(JsonSerializer.SerializeToUtf8Bytes(n),registry);var member=bundle.RequireMap(9);var selected=member.Actors.Values.First(a=>a.Rule.Attack is not null);Id=selected.Identity.EntityId;HomeX=selected.Identity.X;HomeZ=selected.Identity.Z;
   Catalog=TestCatalog(HomeX,HomeZ,obstacle);
   var policy=PinnedPolicy.Load(File.ReadAllBytes("config/new-configured-world/quest1201-new-policy.v1.json"));var initial=new QuestWorldPosition(9,1,1,HomeX,0,HomeZ);
   store=FreshCombatQuestStore.CreateRuntimeMapFields(Path.GetFullPath("tests/FieldChaseContactStop/runtime/"+Variant+"/"+name),policy,initial,registry,bundle.Domain,Time);
   var root=store.Read();var lease=store.BindAuthenticatedOwner(root.CharacterId);position=new(9,1000009,2,2,HomeX,HomeZ);var geometry=new Geometry(Catalog);var poses=new NewMapScopedFieldRuntimePoseSource(gate);
   journal=store.PrepareRuntimeFieldMapEntry(lease,root,()=>new(root.CharacterId,1,new(9,2,2,position.X,0,position.Z),true),geometry,poses);
   var scoped=CombatMapRegistry.ForRuntimePrototypeFieldMap(registry,bundle.Domain.RequireMap(9));core=WorldCombatCore.CreateRuntimePrototypeField(scoped,scoped.Monsters.Values.Select(r=>new RuntimeMonsterObservation(r,1,true)).ToArray(),2,root.CharacterId,journal,geometry,poses,Time);
   var owner=core.BindAuthenticatedOwner(root.CharacterId);core.UpdateOwner(owner,9,2,2,position.X,position.Z,true);
   lock(gate){Ai=new(gate,core,owner,Catalog,lease,1,()=>new(lease,1,root.CharacterId,position,true,true,true,Alive),member,Time);poses.Attach(Ai);}
  }
  internal AttackOutcome Hit(){lock(gate){var target=core.Snapshot().Targets.Single(x=>x.Identity.EntityId==Id);return Ai.PlayerAttack(new(++sequence,9,2,position.Revision,Id,target.Generation,target.Revision),Pose.PoseRevision);}}
  internal void Move(double x,double z)=>position=position with{Revision=position.Revision+1,X=HomeX+x,Z=HomeZ+z};
  internal void Tick(long milliseconds){Time.Now+=milliseconds;Ai.Tick();}
  public void Dispose(){lock(gate){Ai.Dispose();core.Dispose();journal.Dispose();store.Dispose();}}
 }
 static NewConfiguredWorldCatalog TestCatalog(double x,double z,bool obstacle)
 {
  var cfg=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(File.ReadAllBytes("config/configured-world/maps.v1.json"),NewConfiguredWorldContract.Json)!;var row=cfg.Maps.Single(m=>m.ClientMapId==9);
  var vertices=new List<double>();var polygons=new List<object>();
  void Rect(double l,double b,double r,double top){int start=vertices.Count/2;vertices.AddRange(new[]{x+l,z+b,x+r,z+b,x+r,z+top,x+l,z+top});polygons.Add(new{vertices=new[]{start,start+1,start+2,start+3}});}
  if(obstacle){Rect(-2,-2,.2,4);Rect(.8,-2,3,4);Rect(-2,3.8,3,6);}else Rect(-30,-30,30,30);
  double[][] portals=obstacle?new[]{new[]{0d,2,x-.5,z+3.9,x-.5,z+3.9},new[]{1d,2,x+1.5,z+3.9,x+1.5,z+3.9}}:Array.Empty<double[]>();
  var payload=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,navigation=new{kind="unity-native-navmesh-v16",source=new{scene=row.SceneIdentity,commit=cfg.UnityRevision},vertices,polygons,portals}});
  using var memory=new MemoryStream();using(var zip=new GZipStream(memory,CompressionLevel.Fastest,true))zip.Write(payload);var bytes=memory.ToArray();
  row=row with{NavigationSha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),EntryX=x,EntryZ=z};
  return NewConfiguredWorldCatalog.Compile(JsonSerializer.SerializeToUtf8Bytes(cfg with{Maps=new[]{row}},NewConfiguredWorldContract.Json),_=>bytes);
 }
}
