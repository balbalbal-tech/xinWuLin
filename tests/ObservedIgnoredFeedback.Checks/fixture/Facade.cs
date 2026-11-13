// Controlled collaborators only. No Godot/native, sockets, Host, resource or real All31 settlement.
using Godot;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Networking;
namespace Godot
{
 public class InputEvent {}
 public enum Key { Key2,Key3 }
 public class InputEventKey:InputEvent
 {public bool Pressed,Echo,CtrlPressed,AltPressed,MetaPressed,ShiftPressed;public Key Keycode;}
 public sealed class Viewport
 {public int Handled;public object? GuiGetFocusOwner()=>null;public void SetInputAsHandled()=>Handled++;}
}
namespace Jianxia2.Client.Networking
{
 // Immediate observed write completion is a double, not proof of socket delivery.
 public sealed class GameConnection
 {
  public sealed record Lease(bool CanDrain,int Generation);
  public int ReceiveGeneration=1;public bool CanDrain=true;
  public readonly List<NewObservedPreparedStrikeRouteRequest> Sent=[];
  public enum BinaryWriteOutcome {SocketWriteCompleted,NotConnected,CancelledBeforeWrite,WriteFailed,Closing}
  public Lease CaptureReceiveLease()=>new(CanDrain,ReceiveGeneration);
  public System.Threading.Tasks.Task SendPacketObservedAsync(Packet packet,System.Threading.CancellationToken cancel,Action<BinaryWriteOutcome> observer)
  {
   if(packet.Opcode!=NewConfiguredObservedPreparedStrikeRouteProtocol.Request)throw new Exception("unexpected opcode");
   var request=NewConfiguredObservedPreparedStrikeRouteProtocol.Decode(packet.Payload);
   Sent.Add(request);observer(BinaryWriteOutcome.SocketWriteCompleted);
   return System.Threading.Tasks.Task.CompletedTask;
  }
 }
}
namespace Jianxia2.Client.Business
{
 public partial class NewConfiguredWorldMain
 {
  private sealed record Options(bool ObservedPreparedStrikeEnabled,bool PreparedStrikeEnabled);
  private sealed record Position(uint ClientMapId,long MapEpoch,long Revision);
  private sealed record Life(long LifeSequence);
  private sealed class OrdinaryLife {public Life? State=new(1);}
  private sealed class Hud {public bool NavigationMenuOpen=false;}
  private sealed class OtherPreparedGate {public bool Busy=>false;}
  private sealed class Header
  {private string text="unchanged";public int Writes;public string Text{get=>text;set{text=value;Writes++;}}}
  // Sequence reservation/import records are NOT the actual All31 state implementation.
  private sealed class ReservationBoundary
  {
   public string InstanceId=>new('a',32);private long next,pending;
   public int Releases,Imports;public long PendingSequence=>pending;public bool Ready=>pending==0;
   public NewConfiguredAll31Attack? TryAttack(object scope,uint entity,long revision,bool allowed)
   {if(!allowed||pending!=0)return null;pending=++next;return new(1,pending,3,7,revision,entity,1,1);}
   public bool CancelPreparedReservation(object scope,long sequence)
   {if(sequence!=pending||pending==0)return false;pending=0;Releases++;return true;}
   public void Import(NewConfiguredAll31AttackResult result)
   {if(result.RequestSequence!=pending||pending==0)throw new Exception("unexpected import");pending=0;Imports++;}
  }
  private readonly GameConnection connection=new();
  private int generation=1;
  private readonly Options options=new(true,false); // Explicit fixture admission; not launch parsing.
  private readonly OrdinaryLife ordinaryLife=new();
  private readonly Hud sourceHud=new();
  private readonly OtherPreparedGate preparedClient=new();
  private readonly Header status=new();
  private readonly Viewport viewport=new();
  private readonly ReservationBoundary all31Client=new();
  private readonly object all31Scope=new();
  private readonly Position position=new(3,7,10);
  private readonly TimeProvider combatClock=TimeProvider.System;
  private long combatPendingAt;
  private double FieldAiNow=1000; // Controlled milliseconds, not production clock conversion.
  private string ordinaryLifeCharacter="test-character";
  private long ordinaryLifeServerGeneration=2;
  private bool gracefulExitStarted=false,exiting=false;
  private bool OrdinaryLifeWorldCurrent=true,OrdinaryPlayerLifeAllowsAction=true,BasicAttackModalOpen=false;
  private Viewport GetViewport()=>viewport;
  private bool TryResolveBasicAttackTarget(out uint entity){entity=1001;return true;}
  private bool BasicAttackInputAllowed(uint entity)=>entity==1001&&all31Client.Ready;
  private bool RuntimeAttackPose(uint entity,out long? pose){pose=1;return true;}
  private int clickCancellations,callbacksStarted,callbacksEnded;
  private void CancelClickAttack()=>clickCancellations++;
  private void AcceptAll31Result(NewConfiguredAll31AttackResult result)=>all31Client.Import(result);
  private sealed class Callback(Action done):IDisposable {public void Dispose()=>done();}
  private IDisposable TrackGracefulBusinessCallback(){callbacksStarted++;return new Callback(()=>callbacksEnded++);}
  private void RequireGracefulBusinessOpen(){if(gracefulExitStarted)throw new InvalidOperationException("closed fixture");}
  private readonly List<string> failures=[];
  private void Fail(string text){failures.Add(text);status.Text=text;} // Records only, no disconnect or retirement.
  private NewObservedPreparedStrikeRouteRequest Last=>connection.Sent[^1];
  // Explicit already-admitted collaborator state; no real Join validation/transport binding is exercised.
  public NewConfiguredWorldMain(){observedPreparedTransport=connection;observedPreparedGeneration=generation;}
  private object? HelperField(string name)=>typeof(NewObservedPreparedStrikeClientState).GetField(name,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)?.GetValue(observedPreparedClient);
  public sealed record Snapshot(object? Owner,string Fields,bool Enabled,bool Opened,bool Unknown,bool Busy,string Code,
   int Sends,int Releases,int Imports,int Clicks,int CallbacksStarted,int CallbacksEnded,double WaitAt,bool Waiting,long Reservation,int Failures)
  {
   public bool Same(Snapshot x)=>ReferenceEquals(Owner,x.Owner)&&Fields==x.Fields&&Enabled==x.Enabled&&Opened==x.Opened&&
    Unknown==x.Unknown&&Busy==x.Busy&&Code==x.Code&&Sends==x.Sends&&Releases==x.Releases&&Imports==x.Imports&&
    Clicks==x.Clicks&&CallbacksStarted==x.CallbacksStarted&&CallbacksEnded==x.CallbacksEnded&&WaitAt==x.WaitAt&&
    Waiting==x.Waiting&&Reservation==x.Reservation&&Failures==x.Failures;
  }
  public Snapshot Capture()=>new(HelperField("owner"),string.Join("/",new[]{"requestSequence","preparationSequence","activePreparation","attackSequence","pendingRequest","pendingOperation","terminal"}.Select(x=>(HelperField(x)??throw new Exception("missing field "+x)).ToString())),
   Enabled,Opened,Unknown,Busy,Code,Sends,Releases,Imports,clickCancellations,callbacksStarted,callbacksEnded,WaitAt,Waiting,all31Client.PendingSequence,Failures);
  public string Message=>status.Text;public int HeaderWrites=>status.Writes;
  public bool Enabled=>observedPreparedClient.Enabled;public bool Opened=>observedPreparedClient.Opened;
  public bool Unknown=>observedPreparedClient.Unknown;public bool Busy=>observedPreparedClient.Busy;
  public string Code=>observedPreparedClient.Code;public double WaitAt=>observedPreparedWaitAt;
  public bool Waiting=>observedPreparedWaiting;public int Sends=>connection.Sent.Count;
  public int Releases=>all31Client.Releases;public int Imports=>all31Client.Imports;
  public int Failures=>failures.Count;
  public long PendingRequest=>(long)(HelperField("pendingRequest")??throw new Exception("pending field"));
  public long LastRequestId=>Last.RequestId;
  public bool OwnerCurrent=>ObservedPreparedOwner is{} current&&observedPreparedClient.Matches(current);
  public void Open()=>TickObservedPreparedStrike();
  public void Deliver(NewObservedPreparedStrikeRouteReply reply)=>AcceptObservedPreparedStrike(NewObservedPreparedStrikeClientState.Decode(WireJson.Encode(reply)));
  public NewObservedPreparedStrikeRouteReply OpenReply(bool accepted)=>new(Last.RequestId,accepted,accepted?"Opened":"Rejected:server_disabled",accepted?ObservedPreparedOwner!.Scope:null,null);
  public NewObservedPreparedStrikeRouteReply UnownedDenied()=>new(1,false,"Rejected:server_disabled",null,null);
  public void Press(Key key){if(!HandleObservedPreparedStrikeShortcut(new InputEventKey{Pressed=true,Keycode=key}))throw new Exception("unhandled shortcut");}
  public NewObservedPreparedStrikeRouteReply PreparingReply()
  {var q=Last;var s=q.Start??throw new Exception("not prepare");return new(q.RequestId,true,"Preparing",s.Scope,new(1,NewConfiguredObservedPreparedStrikeProtocol.Mode,NewConfiguredObservedPreparedStrikeProtocol.Slot,s.Scope,s.PreparationSequence,s.Attack.RequestSequence,"Preparing","Preparing",300,null));}
  public NewObservedPreparedStrikeRouteReply CancelEvent(NewObservedPreparedStrikeRouteReply preparing)
  {var s=preparing.State! with{Phase="Cancelled",Code="Cancelled:moving",RemainingMilliseconds=0};return new(0,true,s.Code,s.Scope,s);}
  public NewObservedPreparedStrikeRouteReply LateCancelReply(long id,NewObservedPreparedStrikeRouteReply terminal)=>new(id,true,"Terminal",terminal.Scope,terminal.State);
  public NewObservedPreparedStrikeRouteReply CommitEvent(NewObservedPreparedStrikeRouteReply preparing)
  {
   var old=preparing.State!;var result=new NewConfiguredAll31AttackResult(1,old.AttackSequence,old.Scope.MapId,old.Scope.MapEpoch,10,"Committed",old.Scope.CombatInstanceId,1,new('c',64));
   var s=old with{Phase="Committed",Code="Committed",RemainingMilliseconds=0,AttackResult=result};
   NewConfiguredObservedPreparedStrikeProtocol.Validate(s);return new(0,true,s.Code,s.Scope,s);
  }
  public void AtResponseAge(double age)=>FieldAiNow=observedPreparedWaitAt+age;
  public void SetAlive(bool alive)=>OrdinaryPlayerLifeAllowsAction=alive;
  public void AdvanceReceiveGeneration()=>connection.ReceiveGeneration++;
 }
 // Exact source-bound IsRecoverable method only. No Load/resource methods are linked or called.
 public static class NewConfiguredWorldClientInputs
 {
    public static bool IsRecoverable(Exception error)=>error is IOException or UnauthorizedAccessException or
        JsonException or InvalidDataException or ArgumentException or InvalidOperationException or
        FormatException or KeyNotFoundException or IndexOutOfRangeException;
 }
}
