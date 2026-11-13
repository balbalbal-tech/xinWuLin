// Explicit managed boundary doubles. No real Godot, transport/socket, registry loading or catalog initializer.
using System.Collections.Concurrent;
using System.Text.Json;
using Godot;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Networking;
namespace Godot
{
 public class Node { public virtual void _Process(double delta){} }
 public readonly record struct Vector3(float X,float Y,float Z)
 { public static Vector3 operator +(Vector3 a,Vector3 b)=>new(a.X+b.X,a.Y+b.Y,a.Z+b.Z); }
}
namespace Jianxia2.Client.Networking
{
 public enum ReceiveQueueStatus { Empty,Packet,Closed,OwnerChanged }
 public readonly record struct ConnectionReceiveLease(int Generation,bool CanDrain);
 public sealed class GameConnection
 {
  public readonly ConcurrentQueue<string> Notices=new();
  public readonly Queue<Packet> Incoming=new();
  public bool Connected{get;set;}=true;
  public int Generation{get;set;}=1;
  public ConnectionReceiveLease CaptureReceiveLease()=>new(Generation,Connected);
  public bool IsReceiveGeneration(int generation)=>generation==Generation;
  public ReceiveQueueStatus TakeIncoming(out Packet? packet,int generation)
  {
   packet=null;
   if(generation!=Generation)return ReceiveQueueStatus.OwnerChanged;
   if(!Connected)return ReceiveQueueStatus.Closed;
   if(Incoming.Count==0)return ReceiveQueueStatus.Empty;
   packet=Incoming.Dequeue();return ReceiveQueueStatus.Packet;
  }
 }
}
namespace Jianxia2.Client.Business
{
 // Deliberately synthetic dictionary fixture, NOT NewAll31ClientMapRegistry's production source classifier.
 public sealed class NewAll31ClientMapRegistry
 {
  public uint MapId=>36;public uint RuntimeMapId=>1000036;
  public string SubsetSha256=>new('d',64);
  public sealed record Row(bool Respawn);
  public IReadOnlyDictionary<uint,Row> Candidates{get;}=Enumerable.Range(1001,33).ToDictionary(i=>(uint)i,_=>new Row(false));
 }
 public static class NewConfiguredWorldClientInputs
 {public static bool IsRecoverable(Exception e)=>e is InvalidDataException or InvalidOperationException;}
 public static class NewConfiguredNpcReadExpiryNotice
 {public static bool TryExpire(object state,out string notice){notice="";return false;}}
 public sealed class TestClock:TimeProvider
 {public long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
 public partial class NewConfiguredWorldMain:Node
 {
  private bool gracefulExitStarted=false,exiting=false,ready=true,travelSent=false,windupFeedbackNegotiated=false;
  private object? configuration=new(),pendingPortal=null;
  private readonly GameConnection connection=new();
  private int generation=1;
  private readonly NewAll31CombatClientState all31Client=new();
  private NewAll31ClientScope? all31Scope;
  private readonly TestClock combatClock=new();
  private long combatPendingAt=0;private double noStateSeconds=0;
  private sealed record Options(bool All31CombatEnabled=true,bool CombatEnabled=false);
  private Options? options=new();
  private sealed class Position {public double X=0,Z=0;}
  private Position? position=new();
  private sealed class Hero {public Vector3 Position{get;set;}public void FacePoint(Vector3 p){}public void UpdateState(Vector3 p,bool moving,bool dead,bool source=false){}}
  private Hero? hero=new(),camera=new();
  private sealed class Map {public bool UsesExperimentalPointRoad=>false;public (Vector3 Point,bool Moving) AdvanceConfiguredRoadPresentation(double delta)=>(new(0,0,0),false);public Vector3 RenderConfiguredActorPosition(double x,double z)=>new((float)x,0,(float)z);}
  private Map? map=new();
  private sealed class WorldMap {public void RefreshPortalIntentNotice(){}}
  private readonly WorldMap worldMap=new();
  private sealed class Presentation
  {public int Publications;public void RefreshPortalFeedback(object? pending,bool sent){}public void ApplyAll31CombatSnapshot(long epoch,NewConfiguredAll31HealthRow[] rows)=>Publications++;}
  private Presentation? presentation=new();
  private sealed class Manual {public void Cancel(bool x){}public void RequestRefresh(){}}
  private readonly Manual manualLevel=new();
  private sealed class FixedCombat {public bool WaitingForHealth=>false;public bool AttackPending=>false;}
  private readonly FixedCombat combatClient=new();
  private sealed class Status {public string Text{get;set;}="";}
  private readonly Status status=new();
  private sealed record PlayerState(long LifeSequence);
  private sealed class PlayerHealth {public PlayerState? State=>new(1);}
  private readonly PlayerHealth playerHealth=new();
  private readonly object npcClient=new();
  private bool PlayerHealthEnabled=>false;
  private bool OrdinaryPlayerLifeEnabled=>false;
  private bool PlayerHealthAllowsAction=>true;
  private bool PlayerHealthHeroDead=>false;
  private sealed record NewKillTaskInboundLease(object Transport,int LocalGeneration,int ReceiveGeneration);
  public readonly List<string> Trace=new();
  public string? Failure{get;private set;}
  public bool Ready=>all31Client.Ready;public bool Pending=>all31Client.AttackPending;
  public int Hp=>all31Client.Published[1001].Hp;
  public int Publications=>presentation!.Publications;
  public long PendingAt=>combatPendingAt;
  public int Queued=>connection.Incoming.Count;
  private void Fail(string why){Failure=why;Trace.Add("watchdog-fail");} // Records only. NOT real disconnect/reset/cleanup.
  private void ReceiveDefault1267OrOther(NewKillTaskInboundLease captured,Packet packet)
  {
   // Test-only routing boundary. Real Default1267/Lobby/Journal/etc wrappers are NOT executed.
   if(!ReferenceEquals(captured.Transport,connection)||captured.LocalGeneration!=generation||captured.ReceiveGeneration!=connection.Generation)throw new Exception("fixture owner");
   if(packet.Opcode==NewConfiguredAll31CombatProtocol.Result){Trace.Add("result");AcceptAll31Result(Decode<NewConfiguredAll31AttackResult>(packet));}
   else if(packet.Opcode==NewConfiguredAll31CombatProtocol.HealthPage){Trace.Add("health");AcceptAll31Health(Decode<NewConfiguredAll31HealthPage>(packet));}
   else throw new Exception("fixture opcode");
  }
  private void TickClickAttack()=>Trace.Add(Ready?"tick-ready":"tick-waiting");
  // Unrelated presentation/business methods are inert boundary doubles, listed individually in BOUNDARIES.json.
  private void RefreshHeaderTooltip(){} private void RefreshExplorerStop(double d){} private void TickGracefulExit(){}
  private void RefreshDefault1267(){} private void TickPreparedStrike(){} private void TickObservedPreparedStrike(){}
  private void RefreshLobby(){} private void AdmitDefaultGuide1206Owner(){} private void RefreshTrainingEquipment(){}
  private void RefreshInventory(){} private void TickPlayerHealth(){} private void TickOrdinaryWarning(){}
  private void TickRecordedTaskNavigation(){} private void TickNpcApproach(){} private void TickFieldAi(){}
  private void TickOrdinaryPose(){} private void TickOrdinarySegmentReplay(double d){} private void TickOrdinaryMotion(){}
  private void TickGuideDestination(){} private void RefreshBasicAttackBar(){} private void RefreshSourceHud(){}
  private void RefreshMapFacing(){} private void RefreshExplorerMinimap(){} private void CloseNpc(){} private void TickPortalTravel(){}
  private void ObserveAll31NumberHealth(NewConfiguredAll31HealthPage p){} private void ObservePlayerHealthWorld(){}
  private void ObserveFieldAiHealth(){} private void ObserveOrdinaryPoseHealth(){}
  private void ObserveAll31MotionHealth(NewConfiguredAll31HealthSnapshot s){}
  private void ObserveAll31NumberResult(NewConfiguredAll31AttackResult r){}
  private void ObserveClickAttackResult(NewConfiguredAll31AttackResult r){}
  private void ObserveAll31MotionResult(NewConfiguredAll31AttackResult r){}
  public void AdvanceTo(long processingMilliseconds){combatClock.Now=processingMilliseconds;}
  public void QueueResult(NewConfiguredAll31AttackResult value)=>connection.Incoming.Enqueue(new Packet(NewConfiguredAll31CombatProtocol.Result,JsonSerializer.SerializeToUtf8Bytes(value,NewConfiguredWorldContract.Json)));
  public void QueueHealth(NewConfiguredAll31HealthPage value)=>connection.Incoming.Enqueue(new Packet(NewConfiguredAll31CombatProtocol.HealthPage,JsonSerializer.SerializeToUtf8Bytes(value,NewConfiguredWorldContract.Json)));
  public static (NewConfiguredWorldMain Ui,NewConfiguredAll31Attack Request,NewConfiguredAll31HealthPage[] Complete) Create()
  {
   var ui=new NewConfiguredWorldMain();var registry=new NewAll31ClientMapRegistry();string instance=new('a',32);
   ui.all31Scope=new(1,36,1000036,7,10,instance);
   NewConfiguredAll31HealthSnapshot Snapshot(long revision,int hp)=>new(1,36,1000036,7,10,instance,revision,NewConfiguredAll31CombatProtocol.RegistrySha256,registry.SubsetSha256,new string(revision==0?'b':'c',64),registry.Candidates.Keys.Order().Select(id=>new NewConfiguredAll31HealthRow(id,1,$"{instance}:{id}:1",id==1001?revision+1:1,id==1001?hp:100,100)).ToArray());
   static NewConfiguredAll31HealthPage[] Pages(NewConfiguredAll31HealthSnapshot s)=>Enumerable.Range(0,2).Select(i=>new NewConfiguredAll31HealthPage(s.Version,s.MapId,s.RuntimeMapId,s.MapEpoch,s.WorldRevision,s.CombatInstanceId,s.CombatRevision,s.RegistrySha256,s.MapSubsetSha256,s.Checkpoint,NewConfiguredAll31CombatProtocol.Hash(s),i,2,33,s.Rows.Skip(i*32).Take(32).ToArray())).ToArray();
   var initial=Snapshot(0,100);
   ui.all31Client.Bind(ui.all31Scope,registry,initial.Rows.Select(r=>new NewAll31InitialLife(r.EntityId,r.Generation,true)));
   foreach(var p in Pages(initial))ui.all31Client.AcceptHealth(ui.all31Scope,p);
   if(!ui.Ready||ui.Hp!=100)throw new Exception("fixture initial state");
   var request=ui.all31Client.TryAttack(ui.all31Scope,1001,10,true)??throw new Exception("fixture real TryAttack");
   if(!ui.Pending||ui.Ready)throw new Exception("fixture pending");
   return(ui,request,Pages(Snapshot(1,75)));
  }
 }
}

