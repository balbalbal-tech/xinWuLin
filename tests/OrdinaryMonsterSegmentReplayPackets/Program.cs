using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Point=Jianxia2.Client.World.NewOrdinaryMonsterSegmentReplay.Point;
var json=new JsonSerializerOptions(JsonSerializerDefaults.Web);var input=JsonDocument.Parse(File.ReadAllText(args[0]));
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(args[1],"config/configured-world/maps.NEW168-170.v1.json"),args[2],NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
uint target=input.RootElement.GetProperty("Target").GetUInt32();int checks=0;void Check(bool v,string why){if(!v)throw new Exception(why);checks++;}
NewOrdinaryMonsterPoseClientState? admitted=null;NewOrdinaryMonsterSegmentReplay? replay=null;NewOrdinaryMonsterPoseOwner? owner=null;
object transport=new();var hp=new List<NewConfiguredAll31HealthRow>();int healthPages=0,nextHealth=0;long hpWorld=0,hpCombat=0,hpEpoch=0;string hpCheckpoint="";
long world=0;bool alive=true;double frameTime=0;int frames=0,full=0,delta=0,death=0,entry=0,blockedFrames=0;double maxFrameMove=0,maxAuthorityDisplayDistance=0;int displayRunFrames=0,stationaryRunFrames=0;Point? previous=null;var evidence=new List<object>();var stopMetrics=new List<StopMetric>();StopMetric? pendingStop=null;NewOrdinaryMonsterPoseRow? lastTarget=null;
void RenderUntil(double time)
{
 while(frameTime+1000d/60<=time)
 {
  frameTime+=1000d/60;replay?.Advance(1d/60,frameTime);frames++;
  if(replay is not null&&replay.TryView(target,out var view))
  {
   if(previous is{} prev)
   {
    double dx=view.Position.X-prev.X,dz=view.Position.Z-prev.Z,d=Math.Sqrt(dx*dx+dz*dz);maxFrameMove=Math.Max(maxFrameMove,d);
    if(view.Moving){displayRunFrames++;if(d<=1e-9)stationaryRunFrames++;}
    Check(d<=2d/60+1e-8,"render speed on continuous segment");
    bool safe=catalog.ContainsSegment(owner!.MapId,prev.X,prev.Z,view.Position.X,view.Position.Z);if(!safe)blockedFrames++;
    Check(safe,"every rendered frame actual native segment valid");
   }
   var authoritative=admitted?.Published.FirstOrDefault(r=>r.EntityId==target);
   if(authoritative is not null){double dx=authoritative.X-view.Position.X,dz=authoritative.Z-view.Position.Z;maxAuthorityDisplayDistance=Math.Max(maxAuthorityDisplayDistance,Math.Sqrt(dx*dx+dz*dz));}
   if(pendingStop is{} stop&&!stop.Cancelled&&Math.Abs(view.Position.X-stop.X)<1e-8&&Math.Abs(view.Position.Z-stop.Z)<1e-8)
   {stop.ArrivalMilliseconds??=frameTime;if(!view.Moving){stop.IdleMilliseconds??=frameTime;pendingStop=null;}}
   previous=view.Position;
  }
  else previous=null;
 }
}
foreach(var packet in input.RootElement.GetProperty("Packets").EnumerateArray())
{
 double now=packet.GetProperty("RelativeMilliseconds").GetDouble();RenderUntil(now);var p=packet.GetProperty("Payload");int op=packet.GetProperty("Opcode").GetInt32();
 if(op==63003){world=Math.Max(world,p.GetProperty("position").GetProperty("revision").GetInt64());continue;}
 if(op==63056)
 {
  var life=p.GetProperty("state");alive=life.GetProperty("hp").GetInt32()>0;
  if(!alive){replay?.Invalidate();previous=null;death++;if(pendingStop is{} stop){stop.Cancelled=true;pendingStop=null;}}continue;
 }
 if(op==63029)
 {
  int page=p.GetProperty("page").GetInt32();if(page==0){hp.Clear();nextHealth=0;healthPages=p.GetProperty("pages").GetInt32();hpWorld=p.GetProperty("worldRevision").GetInt64();hpCombat=p.GetProperty("combatRevision").GetInt64();hpEpoch=p.GetProperty("mapEpoch").GetInt64();hpCheckpoint=p.GetProperty("checkpoint").GetString()!;}
  Check(page==nextHealth++,"complete ordered health pages");hp.AddRange(p.GetProperty("rows").Deserialize<NewConfiguredAll31HealthRow[]>(json)!);
  if(nextHealth==healthPages&&owner is not null&&owner.MapEpoch==hpEpoch)
  {
   Check(admitted!.ObserveHealth(owner,hpWorld,hpCombat,hpCheckpoint,hp),"actual reducer full health admission");
   if(admitted.WaitingForFull){replay!.Retire();previous=null;if(pendingStop is{} stop){stop.Cancelled=true;pendingStop=null;}} // Only changed authoritative health retires display.

  }
  continue;
 }
 if(op!=63057||!alive)continue; // Same alive/current-world prerequisite as the normal pose owner.
 var pagePose=p.Deserialize<NewOrdinaryMonsterPosePage>(json)!;world=Math.Max(world,pagePose.WorldRevision);
 var next=new NewOrdinaryMonsterPoseOwner(transport,1,1,pagePose.CharacterId,pagePose.ConnectionGeneration,pagePose.MapId,pagePose.RuntimeMapId,pagePose.MapEpoch,pagePose.InstanceId);
 if(!NewOrdinaryMonsterPoseClientState.SameOwner(owner,next))
 {
  replay?.Invalidate();owner=next;entry++;admitted=new();admitted.Bind(owner,hp.Select(r=>r.EntityId));
  Check(nextHealth==healthPages&&hpEpoch==owner.MapEpoch,"entry uses complete matching health");Check(admitted.ObserveHealth(owner,hpWorld,hpCombat,hpCheckpoint,hp),"entry health");replay=new(owner);previous=null;lastTarget=null;
 }
 var batch=admitted!.Accept(owner!,world,pagePose,now);
 if(batch is null){if(admitted.WaitingForFull){replay!.Retire();previous=null;if(pendingStop is{} stop){stop.Cancelled=true;pendingStop=null;}}continue;}
 if(!alive)continue;
 bool accepted;
 if(pagePose.Full){accepted=replay!.Full(owner!,pagePose.WorldRevision,pagePose.CombatRevision,pagePose.Checkpoint,pagePose.PoseRevision,batch,now);previous=null;full++;}
 else{accepted=replay!.Delta(owner!,pagePose.WorldRevision,pagePose.CombatRevision,pagePose.Checkpoint,pagePose.BasePoseRevision,pagePose.PoseRevision,batch,now,(a,b)=>catalog.ContainsSegment(owner!.MapId,a.X,a.Z,b.X,b.Z));delta++;}
 Check(accepted,"actual admitted batch accepted by display replay at ordinal "+packet.GetProperty("Ordinal"));
 var targetRow=batch.FirstOrDefault(r=>r.EntityId==target);
 if(targetRow is not null)
 {
  if(!pagePose.Full&&!targetRow.Moving&&lastTarget is{} old&&(old.Moving||old.X!=targetRow.X||old.Z!=targetRow.Z))
  {if(pendingStop is not null)pendingStop.Cancelled=true;pendingStop=new(){Ordinal=packet.GetProperty("Ordinal").GetInt32(),ReceivedMilliseconds=now,X=targetRow.X,Z=targetRow.Z,PoseRevision=pagePose.PoseRevision};stopMetrics.Add(pendingStop);}
  lastTarget=targetRow;
 }
 evidence.Add(new{ordinal=packet.GetProperty("Ordinal").GetInt32(),now,full=pagePose.Full,epoch=pagePose.MapEpoch,world=pagePose.WorldRevision,pose=pagePose.PoseRevision,rows=batch.Count});
}
RenderUntil(frameTime+1000);
Check(full>0&&delta>0&&death>0&&entry>=2,"real trace covers full/delta/death/reentry");Check(admitted is not null&&!admitted.WaitingForFull,"final pose full complete");
var result=JsonSerializer.Serialize(new{passed=true,checks,frames,full,delta,death,entry,blockedFrames,maxFrameMove,maxAuthorityDisplayDistance,displayRunFrames,stationaryRunFrames,stopMetrics,evidence,scope="real TCP packet replay through original admission plus display component; not actual Main rendering"},new JsonSerializerOptions{WriteIndented=true});File.WriteAllText(args[3],result);Console.WriteLine(result);

sealed class StopMetric
{
 public int Ordinal{get;init;}public long PoseRevision{get;init;}public double ReceivedMilliseconds{get;init;}public double X{get;init;}public double Z{get;init;}public double? ArrivalMilliseconds{get;set;}public double? IdleMilliseconds{get;set;}public bool Cancelled{get;set;}
 public double? ArrivalDelayMilliseconds=>ArrivalMilliseconds-ReceivedMilliseconds;public double? IdleDelayMilliseconds=>IdleMilliseconds-ReceivedMilliseconds;
}
