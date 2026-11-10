using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
public partial class Probe:Node
{
 int checks;void Check(bool ok,string n){if(!ok)throw new Exception(n);checks++;GD.Print("PASS "+n);}
 static string H(char c)=>new(c,64);
 sealed class Clock:TimeProvider{public long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
 static NewTrainingEquipmentSnapshot Snapshot(NewTrainingEquipmentClientContext c)=>new(c.Owner,NewTrainingEquipmentProtocol.SchemaVersion,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.PolicySha256,1,H('a'),H('b'),NewTrainingEquipmentProtocol.RawKey,1009,1,true,false,H('c'),H('d'),NewTrainingEquipmentProtocol.DamagePolicySha256,25,25,25);
 static NewTrainingEquipmentReply Reply(NewTrainingEquipmentRequest q,string code,NewTrainingEquipmentSnapshot s,NewTrainingEquipmentPrompt? prompt=null)=>NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(new(1,NewTrainingEquipmentProtocol.Mode,q.RequestId,true,code,s,prompt)));
 static (NewTrainingEquipmentClientState,NewTrainingEquipmentClientContext,Clock) ReadyState()
 {
  var clock=new Clock();var state=new NewTrainingEquipmentClientState(clock);var c=new NewTrainingEquipmentClientContext(new(),1,1,new("return-fixture",1,25,1,1,1));state.Authenticate(c,NewTrainingEquipmentProtocol.PolicySha256);var q=state.Open(c)!;state.Receive(Reply(q,"state",Snapshot(c)),c);return(state,c,clock);
 }
 async Task Frames(){for(int i=0;i<4;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
 async Task Click(Control b){var center=(b.GetGlobalTransform()*new Rect2(Vector2.Zero,b.Size)).GetCenter();GetViewport().PushInput(new InputEventMouseMotion{Position=center,GlobalPosition=center});await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=center,GlobalPosition=center,ButtonIndex=MouseButton.Left,Pressed=true});await Frames();GetViewport().PushInput(new InputEventMouseButton{Position=center,GlobalPosition=center,ButtonIndex=MouseButton.Left,Pressed=false});await Frames();}
 public override async void _Ready()
 {
  try
  {
   var (state,c,clock)=ReadyState();Check(state.CanReturnToInventory(c),"settled_same_owner_allowed");
   foreach(var foreign in new[]{c with{Transport=new()},c with{LocalGeneration=2},c with{ReceiveGeneration=2},c with{Owner=c.Owner with{CharacterId="other"}},c with{Owner=c.Owner with{Connection=2}},c with{Owner=c.Owner with{Map=9}},c with{Owner=c.Owner with{Epoch=2}},c with{Owner=c.Owner with{WorldRevision=2}},c with{Owner=c.Owner with{LifeSequence=2}}})Check(!state.CanReturnToInventory(foreign),"foreign_context_rejected_"+checks);
   Check(!state.CanReturnToInventory(null),"null_owner_rejected");
   var read=state.Read(c)!;Check(!state.CanReturnToInventory(c),"pending_read_rejected");state.Receive(Reply(read,"state",Snapshot(c)),c);Check(state.CanReturnToInventory(c),"settled_read_allowed");
   var prepare=state.Prepare(c,NewTrainingEquipmentAction.Equip,false,0)!;Check(!state.CanReturnToInventory(c),"pending_prepare_rejected");state.Receive(Reply(prepare,"prepared",Snapshot(c),new(Guid.NewGuid(),NewTrainingEquipmentAction.Equip,10000,NewTrainingEquipmentProtocol.Notice)),c);Check(!state.CanReturnToInventory(c)&&state.CanConfirm(c),"prepared_ticket_blocks_return");
   var confirm=state.Confirm(c,state.ViewGeneration)!;Check(!state.CanReturnToInventory(c),"pending_confirm_rejected");state.TransportFailed(confirm.RequestId);Check(state.OutcomeUnknown&&!state.CanReturnToInventory(c),"transport_unknown_cannot_return_or_unlock");
   var after=Snapshot(c) with{StoreRevision=2,AggregateSha256=H('e'),Equipped=true,LastOperationReceiptSha256=H('f'),BaseDamage=43,SourceWeaponMinimum=43,SourceWeaponMaximum=61};state.Receive(Reply(confirm,"committed",after),c);Check(state.OutcomeUnknown&&!state.CanReturnToInventory(c),"late_commit_keeps_unknown_return_locked");state.Close(c);Check(state.OutcomeUnknown&&!state.CanReturnToInventory(c),"close_does_not_clear_unknown");
   (state,c,clock)=ReadyState();prepare=state.Prepare(c,NewTrainingEquipmentAction.Equip,false,0)!;clock.Now=30001;state.Tick(c);Check(state.OutcomeUnknown&&!state.CanReturnToInventory(c),"prepare_timeout_blocks_return");
   (state,c,clock)=ReadyState();read=state.Read(c)!;bool fault=false;try{state.Receive(Reply(read,"state",Snapshot(c) with{Owner=c.Owner with{CharacterId="other"}}),c);}catch(InvalidDataException){fault=true;}Check(fault&&state.Faulted&&!state.CanReturnToInventory(c),"malformed_matched_reply_fault_blocks_return");
   (state,c,clock)=ReadyState();var cancel=state.Close(c);Check(cancel?.Operation==NewTrainingEquipmentOperation.Cancel&&!state.IsOpen,"normal_close_still_sends_existing_cancel");Check(!state.CanReturnToInventory(c),"closed_view_rejected");
   // Native View callback + real State.Close/Inventory.Refresh; not execution of full Main.
   (state,c,clock)=ReadyState();var inventory=new NewConfiguredInventoryReadClientState(clock);int returns=0,cancels=0,reads=0,other=0;var view=new NewTrainingEquipmentView();AddChild(view);
   void Return(){if(!state.CanReturnToInventory(c))return;var q=state.Close(c);if(q?.Operation==NewTrainingEquipmentOperation.Cancel)cancels++;else other++;var owner=new NewInventoryClientOwner(c.Transport,c.LocalGeneration,c.ReceiveGeneration,new(c.Owner.CharacterId,c.Owner.Connection,c.Owner.Map,c.Owner.Epoch,c.Owner.WorldRevision));inventory.Activate(owner,NewConfiguredInventoryRead.Mode);if(inventory.Refresh(owner) is not null)reads++;returns++;view.Retire();}
   void Present(bool allow=true)=>view.Present(true,state.ViewGeneration,state.Status,state.Display(c),true,false,false,false,false,NewTrainingEquipmentAction.None,()=>other++,a=>other++,()=>other++,()=>other++,allow&&state.CanReturnToInventory(c),Return);
   GetTree().Root.Size=new(960,540);GetTree().Root.ContentScaleSize=Vector2I.Zero;Present();await Frames();var button=(Button)view.FindChild("NewTrainingEquipmentReturnInventory",true,false);var rect=button.GetGlobalTransform()*new Rect2(Vector2.Zero,button.Size);
   Check(button.IsVisibleInTree()&&!button.Disabled&&GetViewport().GetVisibleRect().Grow(.5f).Encloses(rect),"actual_return_button_narrow_geometry");await Click(button);
   Check(returns==1&&cancels==1&&reads==1&&other==0,"physical_return_existing_cancel_and_one_fresh_read_only");Check(!state.IsOpen&&!view.Visible&&inventory.Loading,"physical_return_retires_training_opens_pending_inventory_read");button.EmitSignal(Button.SignalName.Pressed);Check(returns==1&&reads==1,"retired_callback_no_duplicate_read");
   read=state.Open(c)!;state.Receive(Reply(read,"state",Snapshot(c)),c);Present(false);await Frames();button=(Button)view.FindChild("NewTrainingEquipmentReturnInventory",true,false);await Click(button);button.EmitSignal(Button.SignalName.Pressed);Check(returns==1&&button.Disabled,"disabled_return_blocks_physical_and_signal");
   Present();view.Hide();button.EmitSignal(Button.SignalName.Pressed);Check(returns==1,"hidden_return_callback_ignored");view.Show();var old=button;read=state.Open(c)!;state.Receive(Reply(read,"state",Snapshot(c)),c);Present();old.EmitSignal(Button.SignalName.Pressed);Check(returns==1,"old_generation_button_cannot_adopt_new_return_delegate");await Frames();button=(Button)view.FindChild("NewTrainingEquipmentReturnInventory",true,false);
   c=c with{Transport=new()};button.EmitSignal(Button.SignalName.Pressed);Check(returns==1&&reads==1,"callback_rechecks_current_owner");view.Retire();view.QueueFree();await Frames();GD.Print("TRAINING_RETURN_NATIVE PASS "+checks);GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
}
