// Controlled facade only: no native Godot, socket, Main dispatcher, Host or registry initialization.
using Godot;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Godot
{
 public class InputEvent {}
 public enum Key { Key2,Key3 }
 public class InputEventKey:InputEvent
 { public bool Pressed,Echo,CtrlPressed,AltPressed,MetaPressed,ShiftPressed;public Key Keycode; }
 public sealed class Viewport
 { public int Handled;public object? GuiGetFocusOwner()=>null;public void SetInputAsHandled()=>Handled++; }
}
namespace Jianxia2.Client.Business
{
 public partial class NewConfiguredWorldMain
 {
  private sealed record Options(bool PreparedStrikeEnabled);
  private sealed record Position(uint ClientMapId,long MapEpoch,long Revision);
  private sealed record Life(long LifeSequence);
  private sealed class OrdinaryLife {public Life? State=new(1);}
  private sealed class Hud {public bool NavigationMenuOpen=false;}
  private sealed class Header
  {private string text="unchanged";public int Writes;public string Text{get=>text;set{text=value;Writes++;}}}
  private sealed record Lease(bool CanDrain,int Generation);
  private sealed class Transport
  {
   public int ReceiveGeneration=1;
   public readonly List<NewPreparedStrikeRouteRequest> Sent=[];
   public Lease CaptureReceiveLease()=>new(true,ReceiveGeneration);
   public System.Threading.Tasks.Task SendAsync(ushort opcode,NewPreparedStrikeRouteRequest request)
   {
    if(opcode!=NewConfiguredPreparedStrikeRouteProtocol.Request)throw new Exception("unexpected opcode");
    NewConfiguredPreparedStrikeRouteProtocol.Validate(request);Sent.Add(request);
    return System.Threading.Tasks.Task.CompletedTask;
   }
  }
  // Reservation collaborator records exact sequence ownership. This is NOT the real All31 client.
  private sealed class ReservationBoundary
  {
   public string InstanceId=>new('a',32);
   private long next,pending;
   public int Releases;
   public long PendingSequence=>pending;
   public bool Ready=>pending==0;
   public NewConfiguredAll31Attack? TryAttack(object scope,uint entity,long revision,bool allowed)
   {if(!allowed||pending!=0)return null;pending=++next;return new(1,pending,3,7,revision,entity,1,1);}
   public bool CancelPreparedReservation(object scope,long sequence)
   {if(sequence!=pending||pending==0)return false;pending=0;Releases++;return true;}
  }
  private readonly Transport connection=new();
  private int generation=1;
  private readonly Options options=new(true);
  private readonly OrdinaryLife ordinaryLife=new();
  private readonly Hud sourceHud=new();
  private readonly Header status=new();
  private readonly Viewport viewport=new();
  private readonly ReservationBoundary all31Client=new();
  private readonly object all31Scope=new();
  private readonly Position position=new(3,7,10);
  private readonly TimeProvider combatClock=TimeProvider.System;
  private long combatPendingAt;
  private double FieldAiNow=1000; // Controlled observation value, not a test of production clock conversion.
  private string ordinaryLifeCharacter="test-character";
  private long ordinaryLifeServerGeneration=2;
  private bool OrdinaryLifeWorldCurrent=true,OrdinaryPlayerLifeAllowsAction=true,BasicAttackModalOpen=false;
  private Viewport GetViewport()=>viewport;
  private bool TryResolveBasicAttackTarget(out uint entity){entity=1001;return true;}
  private bool BasicAttackInputAllowed(uint entity)=>entity==1001&&all31Client.Ready;
  private bool RuntimeAttackPose(uint entity,out long? pose){pose=1;return true;}
  private int clickCancellations,resultImports;
  private void CancelClickAttack()=>clickCancellations++;
  private void AcceptAll31Result(NewConfiguredAll31AttackResult result)
  {resultImports++;throw new Exception("Committed/Rejected All31 import is outside this cancellation-feedback fixture");}
  private readonly List<string> failures=[];
  private void Fail(string text){failures.Add(text);status.Text=text;} // Record only, not actual disconnect/retirement.
  private NewPreparedStrikeRouteRequest Last=>connection.Sent[^1];

  // Read-only reflection observes exact real-helper identity/sequence fields; no setter or replacement state machine.
  private object? HelperField(string name)=>typeof(NewPreparedStrikeClientState).GetField(name,System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)?.GetValue(preparedClient);
  public bool OwnerCurrent=>PreparedOwner is{} owner&&preparedClient.Matches(owner);
  public long PendingRequest=>(long)(HelperField("pendingRequest")??throw new Exception("missing pendingRequest"));
  public long AttackSequence=>(long)(HelperField("attackSequence")??throw new Exception("missing attackSequence"));
  public long PreparationSequence=>(long)(HelperField("preparationSequence")??throw new Exception("missing preparationSequence"));
  public sealed record Snapshot(object? Owner,string Sequences,bool Enabled,bool Opened,bool Unknown,bool Busy,string Code,
    int Sends,int Releases,int Imports,int ClickCancellations,double WaitAt,long ReservationSequence)
  {
   public bool Same(Snapshot next)=>ReferenceEquals(Owner,next.Owner)&&Sequences==next.Sequences&&Enabled==next.Enabled&&
    Opened==next.Opened&&Unknown==next.Unknown&&Busy==next.Busy&&Code==next.Code&&Sends==next.Sends&&
    Releases==next.Releases&&Imports==next.Imports&&ClickCancellations==next.ClickCancellations&&
    WaitAt==next.WaitAt&&ReservationSequence==next.ReservationSequence;
  }
  public Snapshot Capture()=>new(HelperField("owner"),
    string.Join("/",new[]{"requestSequence","preparationSequence","activePreparation","attackSequence","pendingRequest","pendingOperation","terminal"}
      .Select(name=>(HelperField(name)??throw new Exception("missing helper field "+name)).ToString())),
    Enabled,Opened,Unknown,Busy,Code,Sends,Releases,Imports,ClickCancellations,WaitAt,all31Client.PendingSequence);
  public string Message=>status.Text;
  public string Code=>preparedClient.Code;
  public bool Busy=>preparedClient.Busy;
  public bool Opened=>preparedClient.Opened;
  public bool Enabled=>preparedClient.Enabled;
  public bool Unknown=>preparedClient.Unknown;
  public int HeaderWrites=>status.Writes;
  public int Sends=>connection.Sent.Count;
  public int Releases=>all31Client.Releases;
  public int Imports=>resultImports;
  public int Failures=>failures.Count;
  public int ClickCancellations=>clickCancellations;
  public double WaitAt=>preparedWaitAt;
  public long LastRequestId=>Last.RequestId;
  public void Open()=>TickPreparedStrike(); // Actual Open -> SendPrepared path.
  public void Deliver(NewPreparedStrikeRouteReply reply)
   =>AcceptPreparedStrike(NewPreparedStrikeClientState.Decode(WireJson.Encode(reply)));
  public NewPreparedStrikeRouteReply OpenReply(bool accepted)
   =>new(Last.RequestId,accepted,accepted?"Opened":"Rejected:server_disabled",accepted?PreparedOwner!.Scope:null,null);
  public NewPreparedStrikeRouteReply UnownedDenied()
   =>new(1,false,"Rejected:server_disabled",null,null);
  public void Press(Key key)
  {if(!HandlePreparedStrikeShortcut(new InputEventKey{Pressed=true,Keycode=key}))throw new Exception("shortcut unexpectedly not handled");}
  public NewPreparedStrikeRouteReply PreparingReply()
  {var q=Last;var s=q.Start??throw new Exception("not prepare");return new(q.RequestId,true,"Preparing",s.Scope,
    new(1,NewConfiguredPreparedStrikeProtocol.Mode,NewConfiguredPreparedStrikeProtocol.Slot,s.Scope,s.PreparationSequence,s.Attack.RequestSequence,"Preparing","Preparing",300,null));}
  public NewPreparedStrikeRouteReply CancelEvent(NewPreparedStrikeRouteReply preparing)
  {var s=preparing.State! with{Phase="Cancelled",Code="Cancelled:moving",RemainingMilliseconds=0};return new(0,true,s.Code,s.Scope,s);}
  public NewPreparedStrikeRouteReply LateCancelReply(long cancelRequestId,NewPreparedStrikeRouteReply terminal)
   =>new(cancelRequestId,true,"Terminal",terminal.Scope,terminal.State);
  public void Retire()=>RetirePreparedStrike();
 }
}
