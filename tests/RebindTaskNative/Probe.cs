using Godot;using System.Net.Sockets;using System.Net.Security;using System.Security.Cryptography;using System.Text.Json;using System.Reflection.Metadata;using System.Reflection.PortableExecutable;
using Jianxia2.Shared;using Jianxia2.Shared.ConfiguredWorld;using Jianxia2.Client.Business;using Jianxia2.Client.UI;
public partial class Probe:Node
{
 int checks;NewRebindSourceTaskEntry entry=null!;
 void Check(bool b,string name){if(!b)throw new Exception(name);GD.Print($"PASS {++checks} {name}");}
 async Task Wait(Func<bool> ready){for(int i=0;i<900;i++){if(ready())return;await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}throw new TimeoutException("native_wait");}
 IEnumerable<Node> Desc(Node node){foreach(var c in node.GetChildren()){yield return c;foreach(var n in Desc(c))yield return n;}}
 Button Action()=>Desc(entry).OfType<Button>().Single(b=>b.Name=="NewSourceTaskAction");
 async Task Click(Button button)
 {
  await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Check(button.IsVisibleInTree()&&!button.Disabled,"original_action_visible_enabled");var p=button.GetGlobalRect().GetCenter();Check(GetViewport().GetVisibleRect().HasPoint(p),"original_action_in_viewport");
  Input.ParseInputEvent(new InputEventMouseMotion{Position=p,GlobalPosition=p});Input.ParseInputEvent(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=true});await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Input.ParseInputEvent(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,Pressed=false});await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
 }
 public override async void _Ready()
 {
  try
  {
   GetTree().Root.ContentScaleSize=new(1280,720);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;GetTree().Root.Size=new(1280,720);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   using(var file=System.IO.File.OpenRead(ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/NativeTask.dll")))using(var pe=new PEReader(file)){var m=pe.GetMetadataReader();Check(m.GetGuid(m.GetModuleDefinition().Mvid)==typeof(NewSourceTaskFormView).Assembly.ManifestModule.ModuleVersionId,"actual_current_TaskForm_compiled_mvid");}
   string path=System.Environment.GetEnvironmentVariable("NATIVE_TASK_PORT_FILE")!;await Wait(()=>System.IO.File.Exists(path));var endpoint=JsonSerializer.Deserialize<Endpoint>(System.IO.File.ReadAllText(path))!;
   using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(60));using var tcp=new TcpClient();await tcp.ConnectAsync("127.0.0.1",endpoint.Port,stop.Token);using var tls=new SslStream(tcp.GetStream(),false,(_,cert,_,_)=>cert is not null&&Convert.ToHexString(cert.GetCertHash(HashAlgorithmName.SHA256))==endpoint.Pin);await tls.AuthenticateAsClientAsync(new SslClientAuthenticationOptions{TargetHost="localhost"},stop.Token);
   var intent=new NewRebindTaskSessionIntent(1,NewRebindTaskSessionIntentProtocol.Mode,endpoint.Factory,NewRebindTaskSessionIntentProtocol.Capability,false);await FrameCodec.WriteAsync(tls,NewRebindTaskSessionIntentProtocol.Request,NewRebindTaskSessionIntentProtocol.Encode(intent),stop.Token);var intentReply=await FrameCodec.ReadAsync(tls,stop.Token);Check(intentReply?.Opcode==NewRebindTaskSessionIntentProtocol.Acknowledgement&&NewRebindTaskSessionIntentProtocol.Decode(intentReply.Payload)==intent,"real_TLS_explicit_task_contract");
   long id=0,revision=0;string? session=null,directory=null;
   async Task<NewCharacterLobbyResult> Round(NewCharacterLobbyOperation operation,string? slot=null)
   {
    var request=new NewCharacterLobbyRequest(1,NewOrdinaryCharacterLobbyProtocol.Mode,++id,operation,Credential:operation==NewCharacterLobbyOperation.Authenticate?new string('a',64):null,SessionId:operation==NewCharacterLobbyOperation.Authenticate?null:session,DirectoryId:operation==NewCharacterLobbyOperation.Authenticate?null:directory,DirectoryRevision:operation is NewCharacterLobbyOperation.ConfirmCreate or NewCharacterLobbyOperation.Select?revision:null,OperationId:operation==NewCharacterLobbyOperation.ConfirmCreate?Guid.NewGuid():null,Name:operation==NewCharacterLobbyOperation.ConfirmCreate?"任务控件":null,Career:operation==NewCharacterLobbyOperation.ConfirmCreate?3:null,SlotId:slot);
    await FrameCodec.WriteJsonAsync(tls,NewOrdinaryCharacterLobbyProtocol.Request,request,stop.Token);var frame=await FrameCodec.ReadAsync(tls,stop.Token);Check(frame?.Opcode==NewOrdinaryCharacterLobbyProtocol.Result,"actual_lobby_response");return NewOrdinaryCharacterLobbyProtocol.DecodeResult(frame!.Payload);
   }
   var auth=await Round(NewCharacterLobbyOperation.Authenticate);Check(auth.Accepted,"actual_directory_authenticated");session=auth.SessionId;directory=auth.Listing!.DirectoryId;revision=auth.Listing.Revision;Check((await Round(NewCharacterLobbyOperation.ConfirmCreate)).Accepted,"actual_fresh_character_created");var list=await Round(NewCharacterLobbyOperation.List);revision=list.Listing!.Revision;var selection=await Round(NewCharacterLobbyOperation.Select,list.Listing.Rows.Single().SlotId);Check(selection.Accepted,"actual_same_TLS_character_selected");
   await FrameCodec.WriteAsync(tls,NewRebindTaskMapJoinProtocol.Request,NewRebindTaskMapJoinProtocol.Encode(new NewRebindTaskMapJoin(1,NewRebindTaskMapJoinProtocol.Mode,endpoint.Map,selection.Selection!.SelectionId)),stop.Token);var joinFrame=await FrameCodec.ReadAsync(tls,stop.Token);var joined=NewRebindTaskMapJoinProtocol.DecodeReply(joinFrame!.Payload);Check(joinFrame.Opcode==NewRebindTaskMapJoinProtocol.Reply&&joined.Code==NewRebindTaskMapJoinCode.Accepted&&!joined.State!.EquipmentEnabled,"actual_saved_pose_map_join_no_equipment");
   await FrameCodec.WriteAsync(tls,NewRebindTaskChannelOpenProtocol.Request,NewRebindTaskChannelOpenProtocol.Encode(new(1,NewRebindTaskChannelOpenProtocol.Mode,endpoint.Task)),stop.Token);
   bool active=true;using var client=await NewRebindGuideSelectedClient.OpenAsync(tls,endpoint.Task,()=>active,stop.Token);var adapter=new NewRebindTaskFormAdapter(client);await adapter.ShowAsync(1267,stop.Token);Check(adapter.Current is{CanExecute:true,Action:NewSourceTaskFormAction.Inspect}&&adapter.Current.ConditionText.Contains("未开始"),"authoritative_not_started_only_allows_read");
   entry=new();AddChild(entry);entry.Bind(adapter);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Check(Desc(entry).Any(n=>n.Name=="NewSourceTaskForm"),"retained_original_TaskForm_mounted");Check(!Desc(entry).OfType<Button>().Any(b=>b.Visible&&!b.Disabled&&(b.Text=="接取"||b.Text=="提交")),"no_mutating_task_button_granted");
   var prior=adapter.Current;await Click(Action());await Wait(()=>adapter.Pending.IsCompleted&&!ReferenceEquals(prior,adapter.Current));Check(adapter.ReadError is null&&adapter.Current is{Waiting:false,CanExecute:true}&&adapter.HasDefinitiveOutcome(prior!),"native_click_completed_real_read_response");
   var old=adapter.Current;await adapter.ShowAsync(1269,stop.Token);Check(!adapter.IsCurrent(old!)&&adapter.Current!.QuestId==1269&&adapter.Current.ConditionText.Contains("未开始"),"selection_replaces_read_snapshot_without_grant");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   active=false;await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Check(!Desc(entry).OfType<NewSourceTaskFormView>().Single().IsOpen,"retired_transport_selection_closes_original_form");client.Dispose();GD.Print($"PASS TOTAL {checks} ACTUAL_GODOT_TASKFORM_TLS_READONLY");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 sealed record Endpoint(int Port,string Pin,string Factory,string Map,string Task);
}
