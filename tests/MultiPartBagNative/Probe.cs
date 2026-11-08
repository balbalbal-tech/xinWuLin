using Godot;
using Jianxia2.Client.Networking;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
public partial class Probe:Node
{
 int checks;NewMultiPartSourceBagView view=null!;GameConnection? network;NewMultiPartConnectionDispatch? dispatch;
 readonly TaskCompletionSource<Bootstrap> bootstrapReady=new(TaskCreationOptions.RunContinuationsAsynchronously);
 public override void _Process(double delta)
 {
  if(network is null)return;
  try
  {
   ConnectionReceiveDispatcher.Drain(network,()=>true,packet=>
   {
    if(packet.Opcode==63127&&!bootstrapReady.Task.IsCompleted){bootstrapReady.SetResult(packet.Json<Bootstrap>());return;}
    if(dispatch?.TryDispatch(packet)!=true)throw new InvalidDataException("probe_unexpected_packet");
   },()=>{dispatch?.Dispose();bootstrapReady.TrySetException(new IOException("probe_connection_closed"));});
  }
  catch(Exception e){dispatch?.Dispose();bootstrapReady.TrySetException(e);GD.PrintErr(e);GetTree().Quit(1);}
 }
 void Check(bool value,string name){if(!value)throw new Exception(name);checks++;GD.Print("PASS "+name);}
 async Task Wait(Func<bool> ready,string name){for(int i=0;i<600;i++){if(ready())return;await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}throw new Exception("timeout_"+name);}
 IEnumerable<Node> Desc(Node n){foreach(var c in n.GetChildren()){yield return c;foreach(var x in Desc(c))yield return x;}}
 Button Button(string text)=>Desc(view).OfType<Button>().Single(x=>x.Text==text&&x.GetParent().Name=="MultiPartConfirmedActions");
 async Task Click(string text)
 {
  await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);var button=Button(text);Check(button.IsVisibleInTree()&&!button.Disabled,"native_enabled_"+text);var point=button.GetGlobalRect().GetCenter();
  Check(GetViewport().GetVisibleRect().HasPoint(point),"native_button_in_viewport_"+text);
  Input.ParseInputEvent(new InputEventMouseMotion{Position=point,GlobalPosition=point});
  Input.ParseInputEvent(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=true});
  await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
  Input.ParseInputEvent(new InputEventMouseButton{Position=point,GlobalPosition=point,ButtonIndex=MouseButton.Left,Pressed=false});
  await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
 }
 public override async void _Ready()
 {
  try
  {
   GetTree().Root.ContentScaleSize=new Vector2I(1280,720);
   GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
   GetTree().Root.Size=new Vector2I(1280,720);
   await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   Check(GetViewport().GetVisibleRect().Size==new Vector2(1280,720),"native_logical_viewport_1280_720");
   // Bind the running byte-loaded assembly to this freshly built PE, not Assembly.Location.
   using(var f=System.IO.File.OpenRead(ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/NativeBag.dll")))using(var pe=new PEReader(f)){var m=pe.GetMetadataReader();Check(m.GetGuid(m.GetModuleDefinition().Mvid)==typeof(NewMultiPartSourceBagView).Assembly.ManifestModule.ModuleVersionId,"actual_compiled_ui_mvid");}
   string portFile=System.Environment.GetEnvironmentVariable("NATIVE_BAG_PORT_FILE")??throw new Exception("port_path");await Wait(()=>System.IO.File.Exists(portFile),"server_ready");int port=int.Parse(System.IO.File.ReadAllText(portFile));
   using var connection=new GameConnection();network=connection;using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(70));Check(await connection.ConnectAsync("127.0.0.1",port),"actual_single_reader_connection");
   var bootstrap=await bootstrapReady.Task.WaitAsync(stop.Token);
   using var transport=new NewMultiPartConnectionDispatch(connection,()=>IsInsideTree());dispatch=transport;
   using var client=await NewMultiPartSelectedClient.JoinDispatchedAsync(transport,bootstrap.Selection,bootstrap.Identity,stop.Token);
   var entry=new NewMultiPartBagEntry{Name="OptionalEntry",Size=new(1280,720)};AddChild(entry);entry.Bind(client);
   view=entry.GetNode<NewMultiPartSourceBagView>("OptionalMultiPartBag");
   Check(!view.Visible,"entry_does_not_auto_open");
   bool duplicateRejected=false;try{entry.Bind(client);}catch(InvalidOperationException){duplicateRejected=true;}Check(duplicateRejected,"entry_rebind_rejected");
   Input.ParseInputEvent(new InputEventKey{Keycode=Key.B,Pressed=true,Echo=true});await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Check(!view.Visible,"entry_key_echo_ignored");
   Input.ParseInputEvent(new InputEventKey{Keycode=Key.B,Pressed=true,CtrlPressed=true});await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Check(!view.Visible,"entry_key_modifier_ignored");
   var edit=new LineEdit{Position=new(20,80),Size=new(180,40)};AddChild(edit);edit.GrabFocus();
   Input.ParseInputEvent(new InputEventKey{Keycode=Key.B,Pressed=true});await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Check(!view.Visible,"entry_typing_does_not_open");edit.ReleaseFocus();edit.QueueFree();
   var launch=entry.GetNode<Button>("OptionalMultiPartBagButton");
   await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   var launchPoint=launch.GetGlobalRect().GetCenter();Check(launch.IsVisibleInTree()&&!launch.Disabled&&GetViewport().GetVisibleRect().HasPoint(launchPoint),"native_entry_button_ready visible="+launch.IsVisibleInTree()+" disabled="+launch.Disabled+" rect="+launch.GetGlobalRect()+" viewport="+GetViewport().GetVisibleRect()+" clientClosed="+client.IsClosed+" parent="+entry.GetGlobalRect());
   GD.Print("ENTRY_RECT "+launch.GetGlobalRect()+" parent="+entry.GetGlobalRect());
   Input.ParseInputEvent(new InputEventMouseMotion{Position=launchPoint,GlobalPosition=launchPoint});
   await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);GD.Print("ENTRY_HOVER "+GetViewport().GuiGetHoveredControl()?.GetPath());
   Input.ParseInputEvent(new InputEventMouseButton{Position=launchPoint,GlobalPosition=launchPoint,ButtonIndex=MouseButton.Left,Pressed=true});
   await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   Input.ParseInputEvent(new InputEventMouseButton{Position=launchPoint,GlobalPosition=launchPoint,ButtonIndex=MouseButton.Left,Pressed=false});
   await Wait(()=>view.Visible,"native_entry_click_opens");Check(view.Visible,"entry_mouse_opens_bag");
   Input.ParseInputEvent(new InputEventKey{Keycode=Key.B,Pressed=true});await Wait(()=>!view.Visible,"entry_B_closes");Check(!view.Visible,"entry_keyboard_closes_bag");
   Input.ParseInputEvent(new InputEventKey{Keycode=Key.B,Pressed=false});Input.ParseInputEvent(new InputEventKey{Keycode=Key.B,Pressed=true});await Wait(()=>view.Visible,"entry_B_opens");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   Check(Desc(view).OfType<SourcePrefabView>().Single().SourceNodeCount>0,"actual_original_bag_loaded");Check(Button("核验卸下").Disabled&&Button("确认本次").Disabled,"inactive_action_buttons_disabled");
   Check(Desc(view).OfType<Label>().Any(x=>x.Name=="MultiPartOwnedDescription"&&x.Text.Contains(client.State!.Equipment!.InstanceId)),"native_label_exact_owned_identity");
   await Click("核验穿戴");await Wait(()=>client.CanConfirm&&!Button("确认本次").Disabled,"equip_prepare");Check(client.State!.Equipment!.Location=="bag:0","native_prepare_no_optimistic_equip");
   await Click("确认本次");await Wait(()=>client.State?.Equipment?.Location=="worn:2"&&!Button("核验卸下").Disabled,"equip_commit");
   await Click("核验卸下");await Wait(()=>client.CanConfirm&&!Button("确认本次").Disabled,"unequip_prepare_cancel");await Click("关闭");await Wait(()=>!view.Visible&&!client.CanConfirm,"close_cancels_ticket");Check(client.State!.Equipment!.Location=="worn:2","native_close_does_not_unequip");
   Input.ParseInputEvent(new InputEventKey{Keycode=Key.B,Pressed=true});
   await Wait(()=>view.Visible,"entry_B_reopens");Check(view.Visible,"entry_keyboard_reopens_bag");await Wait(()=>!Button("核验卸下").Disabled,"cancel_reply_finished_before_next_action");Check(!client.CanConfirm,"cancel_completed_without_pending_ticket");await Click("核验卸下");await Wait(()=>client.CanConfirm&&!Button("确认本次").Disabled,"unequip_prepare");await Click("确认本次");await Wait(()=>client.State?.Equipment?.Location=="bag:0"&&!Button("核验穿戴").Disabled,"unequip_commit");
   await view.CloseAsync();Check(!view.Visible,"native_closed");client.Dispose();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   Check(transport.IsClosed,"client_disposal_retires_dispatch");Check(launch.Disabled,"entry_invalid_session_disabled");Input.ParseInputEvent(new InputEventKey{Keycode=Key.B,Pressed=true});await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Check(!view.Visible,"entry_invalid_session_cannot_reopen");
   entry.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   network=null;
   GD.Print("NATIVE_BAG PASS "+checks+"; native mouse events, no screenshot claim");GetTree().Quit(0);
  }
  catch(Exception e){GD.PrintErr("NATIVE_BAG FAIL "+e);GetTree().Quit(1);}
 }
 sealed record Bootstrap(NewCharacterLobbySelectionResult Selection,string Identity);
}
