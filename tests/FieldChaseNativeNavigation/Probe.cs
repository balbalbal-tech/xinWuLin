using System.Text.Json;
using System.Text.Json.Nodes;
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
 internal static void Run()
 {
  int executed=0,skipped=0;
  var document=JsonNode.Parse(File.ReadAllText("config/new-configured-world/field-prototype-policy.new.v4.json"))!;
  foreach(uint map in new uint[]{9,39})
  {
   int mapCases=0;var row=document["maps"]!.AsArray().Single(m=>m!["mapId"]!.GetValue<uint>()==map)!;
   foreach(var prototype in row["rules"]!.AsArray().Where(r=>r!["attack"] is not null).Select(r=>r!["prototypeId"]!.GetValue<uint>()))
   {
    Fixture f;try{f=new(map,prototype);}catch(InvalidDataException e)when(e.Message=="no_admitted_native_contact_source")
    {skipped++;Console.WriteLine(JsonSerializer.Serialize(new{status="NOT_COVERED_NO_SOURCE_NAVIGATION_PAIR",map,prototype}));continue;}
    using(f)
    {
     Check(f.Catalog.NativeNavigationCount==2,"both pinned current native meshes mounted");Check(f.Catalog.OriginalGsPairingRecovered==false,"no invented original GS identity");
     Check(f.Hit().Code=="Committed","actual Core creates retaliation aggro");var before=f.Pose;int hp=f.Hp;f.MoveToSelectedPoint();
     Check(f.Catalog.ContainsSegment(map,before.X,before.Z,f.PlayerX,f.PlayerZ),"actual source position to controlled player is directly navigable");
     f.Tick(250);var after=f.Pose;
     Check(f.Distance<=f.Range&&f.Distance>=f.Range-.000002,"current native float path reaches contact without overlap");
     Check(f.Catalog.ContainsSegment(map,before.X,before.Z,after.X,after.Z),"actual moved segment stays on native mesh");
     Check(after.Mode==NewFieldAiMode.Chasing&&!f.Ai.IsRetired,"real owner stays chasing/current");
     Check(f.Hp==hp,"movement changes no monster HP");Check(f.SourceUnchanged,"immutable source spawn never overwritten by runtime pose");
     f.Tick(100);Check(f.Pose.X==after.X&&f.Pose.Z==after.Z&&f.Pose.PoseRevision==after.PoseRevision,"contact remains stable next actual tick");
     Check(f.Ai.TryIssueStrike(f.Id) is not null,"existing actual strike predicate succeeds on native geometry");
     Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_NATIVE_SOURCE_CONTACT",map,prototype,entity=f.Id,sourceX=f.HomeX,sourceZ=f.HomeZ,controlledPlayerX=f.PlayerX,controlledPlayerZ=f.PlayerZ,contactRange=f.Range,distance=f.Distance,poseX=after.X,poseZ=after.Z,navigation="pinned existing native asset; controlled owner position is fixture input"}));
     executed++;mapCases++;
    }
   }
   Check(mapCases>0,"at least one real source/native contact case per map");
  }
  Console.WriteLine($"PASS {checks} native navigation contact checks across {executed} source prototypes; {skipped} uncovered; actual controller/Core/journal and existing map9/map39 assets; not TCP/full Host/Godot/original GS");
 }
 sealed class Fixture:IDisposable
 {
  internal readonly Clock Time=new();readonly object gate=new();internal readonly NewMapScopedFieldAiController Ai;internal readonly NewConfiguredWorldCatalog Catalog;internal readonly uint Id;internal readonly double HomeX,HomeZ,Range;
  readonly uint map;readonly double selectedX,selectedZ;readonly FreshCombatQuestStore store;readonly MapJournal journal;readonly WorldCombatCore core;NewConfiguredWorldPosition position;long sequence;
  internal double PlayerX=>position.X;internal double PlayerZ=>position.Z;internal int Hp=>core.Snapshot().Targets.Single(t=>t.Identity.EntityId==Id).Hp;
  internal NewFieldAiPose Pose=>Ai.Snapshot().Single(p=>p.EntityId==Id);
  internal double Distance=>Math.Sqrt(Math.Pow(Pose.X-position.X,2)+Math.Pow(Pose.Z-position.Z,2));
  internal bool SourceUnchanged=>core.Snapshot().Targets.Single(t=>t.Identity.EntityId==Id).Identity is var s&&s.X==HomeX&&s.Z==HomeZ;
  internal Fixture(uint mapId,uint prototype)
  {
   map=mapId;var registry=All31Registry.LoadFile(Path.GetFullPath("config/new-configured-world/all31-monster-registry.v1.json"));
   var n=JsonNode.Parse(File.ReadAllText("config/new-configured-world/field-prototype-policy.new.v4.json"))!;n["enabled"]=true;
   var bundle=NewMapScopedFieldPolicyBundle.Parse(JsonSerializer.SerializeToUtf8Bytes(n),registry);var member=bundle.RequireMap(map);
   var cfg=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(File.ReadAllBytes("config/configured-world/maps.v1.json"),NewConfiguredWorldContract.Json)!;
   Catalog=NewConfiguredWorldCatalog.Compile(JsonSerializer.SerializeToUtf8Bytes(cfg with{Maps=cfg.Maps.Where(m=>m.ClientMapId is 9 or 39).ToArray()},NewConfiguredWorldContract.Json),resource=>File.ReadAllBytes("client/assets/maps/"+resource.ResourceName+"/navigation.json.gz"));
   NewMapScopedFieldPolicySelection? chosen=null;double destX=0,destZ=0;
   foreach(var candidate in member.Actors.Values.Where(a=>a.Identity.PrototypeId==prototype&&a.Rule.Attack is not null).OrderBy(a=>a.Identity.EntityId))
   {
    if(!Catalog.Contains(map,candidate.Identity.X,candidate.Identity.Z))continue;
    for(int step=0;step<32;step++)
    {
     double angle=(step+prototype%32)*Math.PI/16,distance=candidate.Rule.Attack!.ContactRange+.1;
     double x=candidate.Identity.X+Math.Cos(angle)*distance,z=candidate.Identity.Z+Math.Sin(angle)*distance;
     if(Catalog.ContainsSegment(map,candidate.Identity.X,candidate.Identity.Z,x,z)&&Catalog.FindAuthoritativePath(map,candidate.Identity.X,candidate.Identity.Z,x,z) is {Count:>0})
     {chosen=candidate;destX=x;destZ=z;break;}
    }
    if(chosen is not null)break;
   }
   if(chosen is null)throw new InvalidDataException("no_admitted_native_contact_source");
   Id=chosen.Identity.EntityId;HomeX=chosen.Identity.X;HomeZ=chosen.Identity.Z;Range=chosen.Rule.Attack!.ContactRange;selectedX=destX;selectedZ=destZ;
   var policy=PinnedPolicy.Load(File.ReadAllBytes("config/new-configured-world/quest1201-new-policy.v1.json"));var initial=new QuestWorldPosition(checked((int)map),1,1,HomeX,0,HomeZ);
   store=FreshCombatQuestStore.CreateRuntimeMapFields(Path.GetFullPath($"tests/FieldChaseNativeNavigation/runtime/map{map}-p{prototype}"),policy,initial,registry,bundle.Domain,Time);
   var root=store.Read();var lease=store.BindAuthenticatedOwner(root.CharacterId);position=new(map,checked((int)(1000000+map)),2,2,HomeX,HomeZ);var geometry=new Geometry(Catalog);var poses=new NewMapScopedFieldRuntimePoseSource(gate);
   journal=store.PrepareRuntimeFieldMapEntry(lease,root,()=>new(root.CharacterId,1,new(checked((int)map),2,2,position.X,0,position.Z),true),geometry,poses);
   var scoped=CombatMapRegistry.ForRuntimePrototypeFieldMap(registry,bundle.Domain.RequireMap(map));core=WorldCombatCore.CreateRuntimePrototypeField(scoped,scoped.Monsters.Values.Select(r=>new RuntimeMonsterObservation(r,1,true)).ToArray(),2,root.CharacterId,journal,geometry,poses,Time);
   var owner=core.BindAuthenticatedOwner(root.CharacterId);core.UpdateOwner(owner,map,2,2,position.X,position.Z,true);
   lock(gate){Ai=new(gate,core,owner,Catalog,lease,1,()=>new(lease,1,root.CharacterId,position,true,true,true,true),member,Time);poses.Attach(Ai);}
  }
  internal AttackOutcome Hit(){lock(gate){var target=core.Snapshot().Targets.Single(x=>x.Identity.EntityId==Id);return Ai.PlayerAttack(new(++sequence,map,2,position.Revision,Id,target.Generation,target.Revision),Pose.PoseRevision);}}
  internal void MoveToSelectedPoint()=>position=position with{Revision=position.Revision+1,X=selectedX,Z=selectedZ};
  internal void Tick(long milliseconds){Time.Now+=milliseconds;Ai.Tick();}
  public void Dispose(){lock(gate){Ai.Dispose();core.Dispose();journal.Dispose();store.Dispose();}}
 }
}
