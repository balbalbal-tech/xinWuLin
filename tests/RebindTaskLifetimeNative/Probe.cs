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
   bool active=true;
   using var lobby=await NewRebindTaskTlsLobbyClient.OpenAsync(tls,endpoint.Factory,new string('a',64),()=>active,stop.Token);
   var empty=lobby.Current;Check(empty.Rows.Count==0,"production_TLS_lobby_authenticates_actual_directory");
   bool duplicate=false;try{using var other=await NewRebindTaskTlsLobbyClient.OpenAsync(tls,endpoint.Factory,new string('a',64),()=>active,stop.Token);}catch(InvalidOperationException){duplicate=true;}Check(duplicate,"same_stream_lobby_reader_not_duplicated");
   var creating=lobby.CreateAsync(empty,"任务控件",3,stop.Token);var queuedStale=lobby.CreateAsync(empty,"不应创建",3,stop.Token);var created=await creating;Check(created.Rows.Count==1&&created.Revision>empty.Revision,"production_explicit_create_receipt_and_listing");
   bool stale=false;try{await queuedStale;}catch(NewRebindTaskTlsLobbyClient.StaleListingException){stale=true;}Check(stale&&ReferenceEquals(lobby.Current,created),"queued_stale_creation_intent_not_sent_or_retried");
   bool forged=false;try{using var rejected=await lobby.JoinAsync(created,created.Rows.Single() with{},endpoint.Map,endpoint.Task,stop.Token);}catch(NewRebindTaskTlsLobbyClient.StaleListingException){forged=true;}Check(forged,"selection_requires_actual_owned_row_reference");
   using var client=await lobby.JoinAsync(created,created.Rows.Single(),endpoint.Map,endpoint.Task,stop.Token);
   bool retired=false;try{_=lobby.Current;}catch(ObjectDisposedException){retired=true;}Check(retired,"lobby_reader_permanently_retired_after_handoff");
   lobby.Dispose();Check(client.Current.Code==NewRebindGuideCode.Ready,"lobby_dispose_preserves_transferred_client_stream");
   using var lifetime=new NewRebindTaskSessionLifetime(client);bool duplicateOwner=false;try{using var otherLifetime=new NewRebindTaskSessionLifetime(client);}catch(InvalidOperationException){duplicateOwner=true;}Check(duplicateOwner,"one_presentation_owner_does_not_retire_live_client");var adapter=lifetime.Tasks;await lifetime.ShowTasksAsync(1267,stop.Token);Check(adapter.Current is{CanExecute:true,Action:NewSourceTaskFormAction.Inspect}&&adapter.Current.ConditionText.Contains("未开始"),"authoritative_not_started_only_allows_read");
   entry=new();AddChild(entry);entry.Bind(adapter);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Check(Desc(entry).Any(n=>n.Name=="NewSourceTaskForm"),"retained_original_TaskForm_mounted");Check(!Desc(entry).OfType<Button>().Any(b=>b.Visible&&!b.Disabled&&(b.Text=="接取"||b.Text=="提交")),"no_mutating_task_button_granted");
   var prior=adapter.Current;await Click(Action());await Wait(()=>adapter.Pending.IsCompleted&&!ReferenceEquals(prior,adapter.Current));Check(adapter.ReadError is null&&adapter.Current is{Waiting:false,CanExecute:true}&&adapter.HasDefinitiveOutcome(prior!),"native_click_completed_real_read_response");
   var old=adapter.Current;
   Check(!await lifetime.BeginDialogueAsync(1267,1,stop.Token)&&lifetime.LastDialogueOutcome==NewRebindGuideCode.Rejected&&lifetime.Dialogue is null&&adapter.Current is null,"switch_to_dialogue_hides_read_form_and_real_level1_authority_rejects");
   var rejectedReply=client.Current;await lifetime.CloseDialogueAsync(stop.Token);Check(ReferenceEquals(client.Current,rejectedReply),"rejected_dialogue_has_no_live_contact_cancel_is_not_sent_and_client_survives");
   await lifetime.ShowTasksAsync(1269,stop.Token);Check(!adapter.IsCurrent(old!)&&adapter.Current!.QuestId==1269&&adapter.Current.ConditionText.Contains("未开始"),"selection_replaces_read_snapshot_without_grant");await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   active=false;await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);Check(!Desc(entry).OfType<NewSourceTaskFormView>().Single().IsOpen,"retired_transport_selection_closes_original_form");lifetime.Dispose();lifetime.Dispose();bool disposed=false;try{_=lifetime.Dialogue;}catch(ObjectDisposedException){disposed=true;}Check(disposed&&adapter.Current is null,"session_exit_is_idempotent_and_hides_read_surface");GD.Print($"PASS TOTAL {checks} ACTUAL_SESSION_LIFETIME_GODOT_TLS");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 sealed record Endpoint(int Port,string Pin,string Factory,string Map,string Task);
}
