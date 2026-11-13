// Explicit managed boundary doubles. No real Godot, transport/socket, registry loading or catalog initializer.
using System.Collections.Concurrent;
using System.Text.Json;
using Godot;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Networking;
namespace Godot
{
 public class Node { public virtual void _Process(double delta){} public Viewport GetViewport()=>new(); }
 public class Viewport { public object? GuiGetFocusOwner()=>null;public void SetInputAsHandled(){} }
 public class InputEvent {}
 public enum Key {Key2,Key3}
 public class InputEventKey:InputEvent {public bool Pressed,Echo,CtrlPressed,AltPressed,MetaPressed,ShiftPressed;public Key Keycode;}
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
  public readonly List<NewPreparedStrikeRouteRequest> Sends=new();
  public System.Threading.Tasks.Task SendAsync<T>(ushort opcode,T value)
  {if(opcode!=NewConfiguredPreparedStrikeRouteProtocol.Request||value is not NewPreparedStrikeRouteRequest request)throw new Exception("unexpected send");NewConfiguredPreparedStrikeRouteProtocol.Validate(request);Sends.Add(request);return System.Threading.Tasks.Task.CompletedTask;}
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
 public static class NewConfiguredWorldClientInputs {public static bool IsRecoverable(Exception e)=>e is InvalidDataException or InvalidOperationException;}
 public static class NewConfiguredNpcReadExpiryNotice {public static bool TryExpire(object x,out string notice){notice="";return false;}}
 public sealed class TestClock:TimeProvider {public long Now=1000;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
 public partial class NewConfiguredWorldMain:Node
 {
  private bool gracefulExitStarted=false,exiting=false,ready=true,travelSent=false;
  private object? configuration=new(),pendingPortal=null,all31Scope=new();
  private readonly GameConnection connection=new();private int generation=1;
  private readonly TestClock combatClock=new();private long combatPendingAt=1000;private double noStateSeconds=0;
  private sealed record Options(bool PreparedStrikeEnabled=true,bool All31CombatEnabled=true,bool CombatEnabled=false);
  private Options? options=new();
  private sealed class Position {public double X=0,Z=0;public uint ClientMapId=3;public long MapEpoch=7,Revision=10;}
  private Position? position=new();
  private sealed class Hero {public Vector3 Position{get;set;}public void FacePoint(Vector3 p){}public void UpdateState(Vector3 p,bool moving,bool dead,bool source=false){}}
  private Hero? hero=new(),camera=new();
  private sealed class Map {public bool UsesExperimentalPointRoad=>false;public (Vector3 Point,bool Moving) AdvanceConfiguredRoadPresentation(double d)=>(new(0,0,0),false);public Vector3 RenderConfiguredActorPosition(double x,double z)=>new((float)x,0,(float)z);}
  private Map? map=new();
  private sealed class WorldMap {public void RefreshPortalIntentNotice(){}}
  private readonly WorldMap worldMap=new();
  private sealed class Presentation {public void RefreshPortalFeedback(object? p,bool sent){}}
  private readonly Presentation presentation=new();
  // This isolated Prepared watchdog fixture does NOT integrate the ordinary All31 reservation or its separate watchdog.
  private sealed class All31Boundary
  {
   public string InstanceId=>new('a',32);public bool Ready=>true;public bool WaitingForHealth=>false;public bool AttackPending=>false;
   public int Releases;public bool CancelPreparedReservation(object scope,long sequence){if(sequence!=1)return false;Releases++;return true;}
   public NewConfiguredAll31Attack? TryAttack(object scope,uint entity,long revision,bool allowed)=>null; // unused native shortcut dependency
  }
  private readonly All31Boundary all31Client=new();
  private sealed class FixedCombat {public bool WaitingForHealth=>false;public bool AttackPending=>false;}
  private readonly FixedCombat combatClient=new();
  private sealed class Status {public string Text{get;set;}="";}
  private readonly Status status=new();private readonly object npcClient=new();
  private sealed record Life(long LifeSequence);
  private sealed class OrdinaryLife {public Life? State=>new(1);}
  private readonly OrdinaryLife ordinaryLife=new();
  private string ordinaryLifeCharacter="test-character";private long ordinaryLifeServerGeneration=2;
  private bool OrdinaryLifeWorldCurrent=>true;private bool OrdinaryPlayerLifeAllowsAction=>true;
  private bool PlayerHealthEnabled=>false;private bool OrdinaryPlayerLifeEnabled=>true;private bool PlayerHealthAllowsAction=>true;private bool PlayerHealthHeroDead=>false;
  private sealed class Hud {public bool NavigationMenuOpen=>false;}
  private readonly Hud sourceHud=new();private bool BasicAttackModalOpen=>false;
  private bool TryResolveBasicAttackTarget(out uint entity){entity=0;return false;}
  private bool BasicAttackInputAllowed(uint entity)=>false;
  private bool RuntimeAttackPose(uint entity,out long? pose){pose=null;return false;}
  private void CancelClickAttack(){}private void AcceptAll31Result(NewConfiguredAll31AttackResult result)=>throw new Exception("no committed/rejected result in timeout fixture");
  private sealed record NewKillTaskInboundLease(object Transport,int LocalGeneration,int ReceiveGeneration);
  public readonly List<string> Trace=new();
  public readonly List<string> Failures=new();
  private void Fail(string why){Failures.Add(why);Trace.Add("fail");} // Record only: no real disconnect/retire/cleanup.
  private void ReceiveDefault1267OrOther(NewKillTaskInboundLease captured,Packet packet)
  {
   if(!ReferenceEquals(captured.Transport,connection)||captured.LocalGeneration!=generation||captured.ReceiveGeneration!=connection.Generation)throw new Exception("fixture owner");
   if(packet.Opcode!=NewConfiguredPreparedStrikeRouteProtocol.Reply)throw new Exception("fixture opcode");
   Trace.Add("receive");AcceptPreparedStrike(NewPreparedStrikeClientState.Decode(packet.Payload));
  }
  private void RefreshHeaderTooltip(){}private void RefreshExplorerStop(double d){}private void TickGracefulExit(){}
  private void RefreshDefault1267(){}private void TickObservedPreparedStrike(){}private void RefreshLobby(){}private void AdmitDefaultGuide1206Owner(){}
  private void RefreshTrainingEquipment(){}private void RefreshInventory(){}private void TickPlayerHealth(){}private void TickOrdinaryWarning(){}
  private void TickRecordedTaskNavigation(){}private void TickNpcApproach(){}private void TickFieldAi(){}private void TickOrdinaryPose(){}
  private void TickOrdinarySegmentReplay(double d){}private void TickOrdinaryMotion(){}private void TickGuideDestination(){}private void TickClickAttack(){}
  private void RefreshBasicAttackBar(){}private void RefreshSourceHud(){}private void RefreshMapFacing(){}private void RefreshExplorerMinimap(){}private void CloseNpc(){}private void TickPortalTravel(){}
  public bool Busy=>preparedClient.Busy;public bool Unknown=>preparedClient.Unknown;public string Code=>preparedClient.Code;
  public int SendCount=>connection.Sends.Count;public int Releases=>all31Client.Releases;public long SentAt=>(long)preparedWaitAt;
  public int Queued=>connection.Incoming.Count;
  private NewPreparedStrikeRouteRequest? preparingRequest;
  public void Elapse(long ms){combatClock.Now=1000+ms;}
  public void ChangeOwner(){generation++;}
  public void Pump()=>_Process(0);
  public void ClearTrace(){Trace.Clear();Failures.Clear();}
  private void Queue(NewPreparedStrikeRouteReply value)=>connection.Incoming.Enqueue(new Packet(NewConfiguredPreparedStrikeRouteProtocol.Reply,WireJson.Encode(value)));
  public void QueueOpened()
  {var owner=PreparedOwner!;Queue(new(connection.Sends[0].RequestId,true,"Opened",owner.Scope,null));}
  public void QueuePreparing()
  {var q=preparingRequest!;Queue(new(q.RequestId,true,"Preparing",q.Start!.Scope,new(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,q.Start.Scope,q.Start.PreparationSequence,1,"Preparing","Preparing",300,null)));}
  public void QueueCancelled()
  {var q=preparingRequest!;Queue(new(connection.Sends[^1].RequestId,true,"Cancelled",q.Start!.Scope,new(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,q.Start.Scope,q.Start.PreparationSequence,1,"Cancelled","Cancelled:explicit",0,null)));}
  public static NewConfiguredWorldMain Create(string wait)
  {
   var ui=new NewConfiguredWorldMain();
   if(wait=="disabled"){ui.options=new(false);return ui;}
   var owner=ui.PreparedOwner!;ui.SendPrepared(ui.preparedClient.Open(owner,true),owner);
   if(wait!="open")
   {
    ui.QueueOpened();ui.Pump();
    var attack=new NewConfiguredAll31Attack(1,1,3,7,10,1001,1,1){RuntimePoseRevision=1};
    ui.preparingRequest=ui.preparedClient.Prepare(owner,attack);ui.SendPrepared(ui.preparingRequest,owner);
    if(wait=="cancel"){ui.QueuePreparing();ui.Pump();ui.SendPrepared(ui.preparedClient.Cancel(owner)!,owner);}
   }
   ui.ClearTrace();
   return ui;
  }
 }
}

