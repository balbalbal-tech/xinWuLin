using System.Collections.Immutable;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
using Jianxia2.Client.Networking;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Networking
{
 internal sealed record FakeReceive(int Generation,bool CanDrain);
 // API-compatible TCS double. No socket, writer lock or actual GameConnection is run.
 internal partial class GameConnection
 {
  internal bool Connected=true;internal int Reader=1;internal readonly List<ControlledWrite> Writes=[];
  internal Exception? ImmediateError;
  internal FakeReceive CaptureReceiveLease()=>new(Reader,Connected);
  internal bool IsReceiveGeneration(int value)=>Reader==value;
  internal Task SendPacketObservedAsync(Packet packet,CancellationToken token,Action<BinaryWriteOutcome> observer)
  {
   if(ImmediateError is{} e)throw e;
   if(packet.Opcode!=NewTrainingEquipmentProtocol.Request||token!=CancellationToken.None)throw new InvalidDataException("fixture_transport_contract");
   var request=NewTrainingEquipmentProtocol.DecodeRequest(packet.Payload);
   if(request.Default1267 is not null)throw new InvalidDataException("fixture_default14_only");
   var write=new ControlledWrite(request,observer);Writes.Add(write);return write.Completion.Task;
  }
 }
 internal sealed class ControlledWrite(NewTrainingEquipmentRequest request,Action<GameConnection.BinaryWriteOutcome> observer)
 {
  internal readonly NewTrainingEquipmentRequest Request=request;
  internal readonly TaskCompletionSource<bool> Completion=new(TaskCreationOptions.RunContinuationsAsynchronously);
  internal bool Done=>Completion.Task.IsCompleted;private bool notified;
  internal void Notify(GameConnection.BinaryWriteOutcome outcome){if(notified)throw new InvalidDataException("fixture_double_observer");notified=true;observer(outcome);}
  internal void Complete(GameConnection.BinaryWriteOutcome outcome){Notify(outcome);Completion.SetResult(true);}
  internal void CompleteWithoutObserver()=>Completion.SetResult(true);
  internal void Fail(Exception error)=>Completion.SetException(error);
  internal void Cancel()=>Completion.SetCanceled();
 }
}
namespace Godot
{
 // Explicit engine doubles: no native handles, scene tree, focus, renderer or input event loop.
 public class GodotObject{public bool Queued;public static bool IsInstanceValid(GodotObject? o)=>o is not null&&!o.Queued;}
 public class Control:GodotObject
 {
  public string Name="";public bool Visible=true;private Control? parent;public readonly List<Control> Children=[];
  public const int NotificationApplicationFocusOut=1005;
  public bool IsQueuedForDeletion()=>Queued;
  public bool IsVisibleInTree()=>Visible&&(parent?.IsVisibleInTree()??true);
  public Control? GetParent()=>parent;
  public void AddChild(Control child){child.parent=this;Children.Add(child);}
  public void RemoveChild(Control child){child.parent=null;Children.Remove(child);}
  public void QueueFree()=>Queued=true;
  public Exception? HideError;public int Hides;
  public void Hide(){Hides++;Visible=false;if(HideError is{} error)throw error;}
  public virtual void _Notification(int what){}public virtual void _ExitTree(){}
 }
 public class Label:Control{public string Text="";}
 public class VBoxContainer:Control{}
 public class Button:Control
 {
  public string Text="";public bool Disabled;public event Action? Pressed;
  internal void Click()=>Pressed?.Invoke();internal Action CapturePressed()=>Pressed??(()=>{});
 }
}
namespace Jianxia2.Client.UI
{
 public partial class NewTrainingEquipmentView
 {
  private Godot.Label body=new();private Godot.VBoxContainer box=new();
  private Godot.Button read=null!,claim=null!,equip=null!,unequip=null!,confirm=null!,close=null!,returnInventory=null!;
  private long generation,buttonGeneration=long.MinValue;
  private Action? readAction,confirmAction,closeAction,returnInventoryAction;private Action<NewTrainingEquipmentAction>? prepareAction;
  public NewTrainingEquipmentView(){AddChild(box);box.AddChild(body);}
  private void FitPanel(){} // Layout and native button geometry are outside this component proof.
  internal Godot.Button FindButton(string name)=>box.Children.OfType<Godot.Button>().Single(x=>x.Name==name);
  internal Action? HeldRead=>readAction;internal string Body=>body.Text;internal long CurrentGeneration=>generation;
  internal bool DelegatesCleared=>readAction is null&&prepareAction is null&&confirmAction is null&&closeAction is null&&returnInventoryAction is null;
 }
}
namespace Jianxia2.Client.Business
{
 internal partial class NewConfiguredWorldMain
 {
  internal readonly FakeClock Clock=new();private readonly NewTrainingEquipmentClientState trainingEquipment;
  private GameConnection connection=new();private int generation=1;private bool alive=true;
  private NewTrainingEquipmentOwner owner=new("equipment-async-owner",11,25,21,31,41);
  // Owner admission and reply context are setup doubles. Full Main/Lobby/life gates are not reimplemented.
  private NewTrainingEquipmentClientContext ReplyContext=>new(connection,generation,connection.Reader,owner);
  private NewTrainingEquipmentClientContext? TrainingEquipmentContext=>alive?ReplyContext:null;
  private bool trainingEquipmentNegotiated=true,trainingEquipmentAuthenticated=true,trainingEquipmentUnknownNotified;
  private long? trainingEquipmentNpcGeneration;private readonly List<RosterDouble> roster=[];
  private sealed record EntityDouble(uint EntityId);private sealed record RosterDouble(bool Alive,long Generation,EntityDouble Entity);
  private NewTrainingEquipmentView? trainingEquipmentView=new();private readonly StatusDouble status=new();
  private sealed class StatusDouble{internal string Text="";}
  private bool gracefulExitStarted;private readonly object gracefulCallbackGate=new();private int gracefulCallbackCount;
  private TaskCompletionSource<bool> gracefulCallbacksEmpty=CompletedGracefulCallbacks();
  public string? GracefulExitApplicationFault{get;private set;}
  private bool TrainingClaimContact()=>false;
  private void RefreshTrainingEquipmentAppearance(NewTrainingEquipmentClientContext? c){} // Cosmetic engine application excluded.
  private bool CanReturnTrainingEquipmentToInventory(NewTrainingEquipmentClientContext? c)=>false;
  private void ReturnTrainingEquipmentToInventory()=>throw new InvalidDataException("fixture_inventory_return_excluded");
  internal NewConfiguredWorldMain(){trainingEquipment=new(Clock);trainingEquipment.Authenticate(ReplyContext,NewTrainingEquipmentProtocol.PolicySha256);}
  internal NewTrainingEquipmentClientState State=>trainingEquipment;internal NewTrainingEquipmentView View=>trainingEquipmentView!;
  internal GameConnection Transport=>connection;internal string Status=>status.Text;internal void SetStatus(string value)=>status.Text=value;
  internal int Callbacks{get{lock(gracefulCallbackGate)return gracefulCallbackCount;}}
  internal Task Barrier{get{lock(gracefulCallbackGate)return gracefulCallbacksEmpty.Task;}}
  internal Task Fence(){lock(gracefulCallbackGate){gracefulExitStarted=true;return gracefulCallbacksEmpty.Task;}}
  internal IDisposable AcquireScope()=>TrackGracefulBusinessCallback();
  internal void Send(NewTrainingEquipmentRequest q)=>SendTrainingEquipment(q);
  internal NewTrainingEquipmentRequest Open(){var q=trainingEquipment.Open(ReplyContext)??throw new InvalidDataException("fixture_open_denied");RefreshTrainingEquipment();SendTrainingEquipment(q);return q;}
  internal void Refresh()=>RefreshTrainingEquipment();internal void Close(bool notify=true)=>CloseTrainingEquipment(notify);
  internal void Click(string name)=>View.FindButton("NewTrainingEquipment"+name).Click();
  internal void Change(int boundary)
  {
   switch(boundary){case 0:connection=new();break;case 1:generation++;break;case 2:connection.Reader++;break;case 3:connection.Connected=false;break;case 4:alive=false;break;case 5:owner=owner with{LifeSequence=owner.LifeSequence+1};break;default:throw new InvalidDataException("fixture_boundary");}
  }
  internal void Reauthenticate(){trainingEquipment.Invalidate();trainingEquipment.Authenticate(ReplyContext,NewTrainingEquipmentProtocol.PolicySha256);trainingEquipmentUnknownNotified=false;}
  internal static ImmutableArray<NewInventoryReadRow> Rows()=>[new(NewTrainingEquipmentProtocol.RawKey,1)];
  internal NewTrainingEquipmentSnapshot Snapshot(NewTrainingEquipmentRequest q,bool equipped=false,long revision=7,char root='c',char receipt='b')=>new(q.Owner,14,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.PolicySha256,revision,Checks.H(root),NewConfiguredInventoryRead.InventorySha256(Rows()),NewTrainingEquipmentProtocol.RawKey,NewTrainingEquipmentProtocol.DisplayItemType,1,true,equipped,Checks.H('f'),Checks.H(receipt),NewTrainingEquipmentProtocol.DamagePolicySha256,equipped?43:25,equipped?43:25,equipped?61:25);
  internal NewTrainingEquipmentReply Reply(NewTrainingEquipmentRequest q,string code="state",NewTrainingEquipmentSnapshot? snapshot=null,NewTrainingEquipmentPrompt? prompt=null)=>new(1,q.Mode,q.RequestId,true,code,snapshot??Snapshot(q),prompt);
  internal NewTrainingEquipmentReply Prepared(NewTrainingEquipmentRequest q)=>Reply(q,"prepared",State.Last,new(Guid.Parse("12345678-1234-5678-9abc-def012345678"),q.Action,10000,NewTrainingEquipmentProtocol.Notice));
  internal NewTrainingEquipmentReply Committed(NewTrainingEquipmentRequest q)=>Reply(q,"committed",Snapshot(q,true,8,'d','e'));
  internal bool Deliver(NewTrainingEquipmentReply reply)
  {
   var decoded=NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(reply));
   bool shown=trainingEquipment.Receive(decoded,ReplyContext);RefreshTrainingEquipment();return shown;
  }
 }
}
