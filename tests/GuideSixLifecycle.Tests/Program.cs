using System.Collections.Immutable;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using G=XinWuLin.GuideSixQuest;
using S=XinWuLin.GuideSixManualLevel.Persistence;
using C=XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
internal static partial class Program
{
 static int checks;static readonly List<string> names=new();
 static void Check(string n,bool b){if(!b)throw new Exception(n);checks++;names.Add(n);}
 static void Reject(string n,Action f){try{f();}catch(InvalidOperationException){checks++;names.Add(n);return;}throw new Exception("accepted:"+n);}
 static void Main(string[] args)
 {
  string config=Path.Combine(args[0],"config/new-configured-world");byte[] bytes=File.ReadAllBytes(args[2]);using var input=JsonDocument.Parse(bytes);var deployment=G.Deployment.Load(bytes,G.Policy.HashText(Encoding.UTF8.GetString(bytes)),input.RootElement.GetProperty("registrySha256").GetString()!);var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));
  using var gz=new GZipStream(File.OpenRead(Path.Combine(config,"npc-readonly-source.v1.json.gz")),CompressionMode.Decompress);using var npcs=JsonDocument.Parse(gz);var poses=npcs.RootElement.GetProperty("npcs").EnumerateArray().ToDictionary(x=>x.GetProperty("entityId").GetInt64(),x=>{var p=x.GetProperty("sourcePosition");return (p.GetProperty("x").GetDouble(),p.GetProperty("y").GetDouble(),p.GetProperty("z").GetDouble());});var results=new List<object>();
  foreach(int career in new[]{2,3})
  {
   int start=checks;uint talk=career==2?1204u:1207u,kill=talk+1,guide=talk+2;var q=deployment.Get(guide);var creation=S.GenericTalkFamilyFreshPolicy.ParseTrustedConfiguration(JsonSerializer.SerializeToUtf8Bytes(new{version=3,family=S.GenericTalkFamilyFreshPolicy.GuideFamily,enabled=true,createdCareer=career,deploymentIdentity=deployment.Sha256}),deployment);string dir=Path.Combine(args[1],"career"+career);var clock=new Clock();string finalHash;long finalRevision,visitRevision=0,beforeVisitRevision=0;G.GuideRootObservation? earlierSamePose=null;
   using(var store=S.FreshCombatQuestStore.CreateGenericTalkFamily(dir,policy,new(1,1,0,0,0,0),registry,deployment,creation,clock))
   {
    var s=store.Read();var owner=store.BindAuthenticatedOwner(s.CharacterId);var world=new World(s.CharacterId,career,poses){Position=new(1,2,1,0,0,0)};var geometry=new Geometry();var map=C.CombatMapRegistry.ForMap(registry,1);using var journal=store.PrepareMapEntry(owner,s,()=>new(world.Character,1,world.Position,true),geometry);using var combat=C.WorldCombatCore.CreateFresh(map,map.Monsters.Values.Select(x=>new C.RuntimeMonsterObservation(x,1,true)).ToArray(),2,s.CharacterId,journal,geometry,clock);var fighter=combat.BindAuthenticatedOwner(s.CharacterId);store.AttachGeneric(owner,store.Read(),world,clock);
    Check("actual root genesis",store.Read().GenericRoot!.Transaction.Kind=="Genesis");
    void Move(double x,double y,double z){world.Position=world.Position with{Revision=world.Position.Revision+1,X=x,Y=y,Z=z};store.UpdateWorld(owner,store.Read(),world.Position);Check("combat follows durable pose",combat.UpdateOwner(fighter,1,2,world.Position.Revision,x,z,true));}
    void Npc(G.NpcIdentity n){var p=poses[n.EntityId];Move(p.Item1,p.Item2,p.Item3);}
    void Act(uint id,G.ActionKind action,G.NpcIdentity n){Npc(n);var cap=store.PrepareGeneric(owner,store.Read(),id,action,n);var result=store.ConfirmGeneric(owner,store.Read(),cap);Check(id+":"+action+" real root ACK",result.Status=="Applied");}
    Reject("no guide before real kill receipt",()=>store.PrepareGeneric(owner,store.Read(),guide,G.ActionKind.Accept,q.Publishers[0]));
    Act(talk,G.ActionKind.Accept,deployment.Get(talk).Publishers[0]);Act(talk,G.ActionKind.Talk,deployment.Get(talk).TalkTargets[0]);Act(talk,G.ActionKind.Submit,deployment.Get(talk).Verifiers[0]);Check("actual Talk70",store.Read().TotalExperience==70);
    var level=store.PrepareLevelUpgrade(owner,store.Read(),new(world.Position,1,true));store.ConfirmLevelUpgrade(owner,store.Read(),level,new(world.Position,1,true));world.Level=store.Read().DerivedLevel;Check("manual10 same root",world.Level==2&&store.Read().SpentExperience==10&&store.Read().AvailableExperience==60);
    Act(kill,G.ActionKind.Accept,deployment.Get(kill).Publishers[0]);long request=0;int deaths=0;
    foreach(uint spawn in new uint[]{13349,13354,15361})
    {
     var target=map.Monsters.Values.Single(x=>x.SpawnId==spawn);Check("actual source target",deployment.Get(kill).KillTargets.Any(x=>x.EntityId==target.EntityId));Move(target.X,target.Y,target.Z);
     for(int hit=0;hit<4;hit++){clock.Advance(750);var t=combat.Snapshot().Targets.Single(x=>x.Identity.EntityId==target.EntityId);var outcome=combat.Attack(fighter,new(++request,1,2,world.Position.Revision,target.EntityId,t.Generation,t.Revision));Check("actual committed Damage25",outcome.Code=="Committed"&&outcome.Damage==25);if(outcome.Death is not null)deaths++;store.ReconcileGenericCommittedDeaths(owner,store.Read());}
    }
    Check("three durable source deaths",deaths==3&&store.Read().GenericRoot!.Transaction.After.Quests.Single(x=>x.QuestId==kill).Progress==3);Act(kill,G.ActionKind.Submit,deployment.Get(kill).Verifiers[0]);Check("real TalkKill270",store.Read().TotalExperience==270&&store.Read().AvailableExperience==260);
    Act(guide,G.ActionKind.Accept,q.Publishers[0]);Reject("source NPC not guide location",()=>store.PrepareGuideVisit(owner,store.Read(),guide));
    Move(q.Guide!.X,q.Guide.Y,q.Guide.Z);var ttl=store.PrepareGuideVisit(owner,store.Read(),guide);clock.Advance(10000);Reject("Guide TTL exact expiry",()=>store.ConfirmGuideVisit(owner,store.Read(),ttl));Check("expired no progress",store.Read().GenericRoot!.Transaction.After.Quests.Single(x=>x.QuestId==guide).Progress==0);
    world.OnRead=()=>store.Dispose();Reject("actual Store callback Dispose rejected",()=>store.PrepareGuideVisit(owner,store.Read(),guide));world.OnRead=null;
    var earlier=store.Read();earlierSamePose=new(world.Read(),earlier.StoreRevision,earlier.AggregateSha256,earlier.Position.X,earlier.Position.Y,earlier.Position.Z);clock.Advance(31000);var respawn=combat.Tick(2);Check("same-pose different actual root via ordinary respawn",respawn.Code=="Committed"&&respawn.Count==3&&store.Read().Position==earlier.Position&&store.Read().StoreRevision==earlier.StoreRevision+1);
    var before=store.Read();beforeVisitRevision=before.StoreRevision;var visit=store.PrepareGuideVisit(owner,before,guide);var ack=store.ConfirmGuideVisit(owner,before,visit);var after=store.Read();visitRevision=after.StoreRevision;Check("GuideVisit actual ACK",ack.Status=="Applied"&&after.StoreRevision==before.StoreRevision+1);Check("GuideVisit zero XP",after.TotalExperience==before.TotalExperience&&after.AvailableExperience==before.AvailableExperience);Check("direct previous root proof",after.GenericRoot!.Transaction.After.GuideVisits.Single().Observation.AggregateSha256==before.AggregateSha256&&after.GenericRoot.Transaction.After.GuideVisits.Single().Observation.StoreRevision==before.StoreRevision);Reject("Guide capability replay",()=>store.ConfirmGuideVisit(owner,store.Read(),visit));
    Act(guide,G.ActionKind.Submit,q.Verifiers[0]);Check("unique650 same root",store.Read().TotalExperience==920&&store.Read().SpentExperience==10&&store.Read().AvailableExperience==910);Reject("second650 refused",()=>store.PrepareGeneric(owner,store.Read(),guide,G.ActionKind.Submit,q.Verifiers[0]));Check("exact three rewards",store.Read().GenericRoot!.Transaction.After.Rewards.Select(x=>x.Experience).SequenceEqual(new long[]{70,200,650}));finalHash=store.Read().AggregateSha256;finalRevision=store.Read().StoreRevision;
   }
   using(var reopened=S.FreshCombatQuestStore.OpenGenericTalkFamily(dir,policy,registry,deployment,creation,clock:clock)){Check("cold reopen exact full root",reopened.Read().AggregateSha256==finalHash&&reopened.Read().StoreRevision==finalRevision);Check("cold reopened920/10/910",reopened.Read().TotalExperience==920&&reopened.Read().SpentExperience==10&&reopened.Read().AvailableExperience==910);reopened.VerifyHistoryBytes();Check("history accepted direct previous proof",!reopened.IsFaulted);}
   var original=Directory.GetFiles(dir).ToDictionary(x=>Path.GetFileName(x),x=>Hash(File.ReadAllBytes(x)));
   foreach(string attack in new[]{"earlier-valid-same-pose-root","geometry-with-valid-selfhash","source-with-valid-selfhash"})
   {
    string copy=Path.Combine(args[1],"tamper-"+career+"-"+attack);CopyPrefix(dir,copy,visitRevision);RewriteVisit(copy,visitRevision,deployment,earlierSamePose!,attack);
    string expected=attack=="earlier-valid-same-pose-root"?"guide_direct_previous_root_pose":attack=="geometry-with-valid-selfhash"?"guide_root_recovery_visit_root_geometry":"guide_root_recovery_visit_source_instance";
    RejectHistory(attack,expected,()=>{using var invalid=S.FreshCombatQuestStore.OpenGenericTalkFamily(copy,policy,registry,deployment,creation);});
   }
   foreach(var point in new[]{QuestStoreFaultPoint.BeforeCommitPublish,QuestStoreFaultPoint.AfterCommitPublish})FaultVisit(dir,Path.Combine(args[1],"fault-"+career+"-"+point),beforeVisitRevision,point,policy,registry,deployment,creation,career,guide,poses);
   Check("original frozen root files unchanged",Directory.GetFiles(dir).ToDictionary(x=>Path.GetFileName(x),x=>Hash(File.ReadAllBytes(x))).OrderBy(x=>x.Key).SequenceEqual(original.OrderBy(x=>x.Key)));
   if(checks-start!=73)throw new Exception("expected73actual:"+(checks-start));
   results.Add(new{career,checks=checks-start,creation.Identity,finalHash,finalRevision,visitRevision,beforeVisitRevision});
  }
  Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_NEW_ACTUAL_STORE_GUIDE_LIFECYCLE_CONTROLLED_CONTACT_NOT_HOST_OR_NATIVE",checks,results,names}));
 }
 sealed class Clock:TimeProvider,G.IMonotonicClock{long now;public long Milliseconds=>now;public void Advance(long n)=>now=checked(now+n);public override long TimestampFrequency=>1000;public override long GetTimestamp()=>now;public override DateTimeOffset GetUtcNow()=>DateTimeOffset.UnixEpoch.AddMilliseconds(now);}
 sealed class Geometry:C.IServerHitGeometry{public bool Admits(C.HitSegment s)=>s.MapId==1&&double.IsFinite(s.OwnerX)&&double.IsFinite(s.OwnerZ)&&Math.Pow(s.OwnerX-s.TargetX,2)+Math.Pow(s.OwnerZ-s.TargetZ,2)<=2.25;}
 sealed class World(string character,int career,Dictionary<long,(double,double,double)> poses):G.ITrustedWorld
 {public string Character=>character;public long Connection=1;public int Level=1;public QuestWorldPosition Position=new(1,2,1,0,0,0);public Action? OnRead;public G.WorldContext Read(){OnRead?.Invoke();return new(character,Connection,(uint)Position.MapId,Position.MapEpoch,Position.Revision,Level,career,0,0,0,true);}public bool IsContact(G.NpcIdentity n)=>n.MapId==1&&poses.TryGetValue(n.EntityId,out var p)&&Math.Pow(Position.X-p.Item1,2)+Math.Pow(Position.Y-p.Item2,2)+Math.Pow(Position.Z-p.Item3,2)<=2.25;}
}
