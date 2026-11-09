using Godot;using System.Net.Sockets;using System.Net.Security;using System.Security.Cryptography;using System.Text.Json;using System.Reflection.Metadata;using System.Reflection.PortableExecutable;
using Jianxia2.Shared;using Jianxia2.Shared.ConfiguredWorld;using Jianxia2.Client.Business;using Jianxia2.Client.UI;
public partial class Probe:Node
{
 int checks;Control entry=null!;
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
   using var lifetime=new NewRebindTaskSessionLifetime(client);var selector=new NewRebindTaskSelectorView();AddChild(selector);selector.Bind(lifetime);entry=selector;
   foreach(uint quest in new uint[]{1267,1268,1269,1267})
   {
    var button=Desc(selector).OfType<Button>().Single(b=>b.Name=="NewRebindTaskSelect"+quest);await Click(button);
    await Wait(()=>lifetime.Tasks.Current?.QuestId==quest&&lifetime.Tasks.Pending.IsCompleted&&!button.Disabled);
    Check(lifetime.Tasks.ReadError is null&&lifetime.Tasks.IsCurrent(lifetime.Tasks.Current!),"real TLS selector current "+quest);
    var action=Desc(selector).OfType<Button>().Single(b=>b.Name=="NewSourceTaskAction");Check(!button.GetGlobalRect().Intersects(action.GetGlobalRect()),"selector does not overlap original action");
   }
   selector.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);lifetime.Dispose();
   await Controlled();GD.Print($"PASS TOTAL {checks} ACTUAL_GODOT_SELECTOR_FOUR_TLS_READS_PLUS_CONTROLLED_COORDINATION");GetTree().Quit();
  }
  catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
 async Task Controlled()
 {
  var exchange=new Exchange();using var life=new NewRebindTaskSessionLifetime(exchange);Check(await life.BeginDialogueAsync(1267,1,default),"controlled live dialogue admitted");
  var select=new NewRebindTaskSelectorView();AddChild(select);select.Bind(life);var button=Desc(select).OfType<Button>().First(b=>b.Name=="NewRebindTaskSelect1268");
  exchange.DelayCancel=true;button.EmitSignal(Button.SignalName.Pressed);Check(button.Disabled&&exchange.Events.SequenceEqual(new[]{"Begin","Cancel"}),"controlled cancellation precedes inspect and disables choices");
  button.EmitSignal(Button.SignalName.Pressed);Check(exchange.Events.Count==2,"repeated click cannot queue another switch");exchange.FinishCancel();await Wait(()=>life.Tasks.Current?.QuestId==1268&&!button.Disabled);Check(exchange.Events.SequenceEqual(new[]{"Begin","Cancel","Inspect"}),"controlled inspect only after cancellation receipt");
  select.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
  var queued=new Exchange{DelayRead=true};using var queuedLife=new NewRebindTaskSessionLifetime(queued);var first=queuedLife.ShowTasksAsync(1267,default);var newDialogue=queuedLife.BeginDialogueAsync(1267,1,default);
  var departing=new NewRebindTaskSelectorView();AddChild(departing);departing.Bind(queuedLife);var oldButton=Desc(departing).OfType<Button>().First(b=>b.Name=="NewRebindTaskSelect1269");oldButton.EmitSignal(Button.SignalName.Pressed);RemoveChild(departing);oldButton.EmitSignal(Button.SignalName.Pressed);departing.QueueFree();
  queued.FinishRead();await first;await newDialogue;await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
  Check(queued.Events.SequenceEqual(new[]{"Inspect","Begin"})&&queuedLife.Dialogue is not null,"queued departed selector neither reads nor closes newer dialogue");
  queued.DelayRead=false;var reopened=new NewRebindTaskSelectorView();AddChild(reopened);reopened.Bind(queuedLife);Desc(reopened).OfType<Button>().First(b=>b.Name=="NewRebindTaskSelect1269").EmitSignal(Button.SignalName.Pressed);await Wait(()=>queuedLife.Tasks.Current?.QuestId==1269);Check(queued.Events.SequenceEqual(new[]{"Inspect","Begin","Cancel","Inspect"}),"new selector can legitimately close dialogue and reopen selected task");reopened.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
 }
 sealed class Exchange:INewRebindGuideExchange
 {
  internal List<string> Events=[];internal bool DelayCancel,DelayRead;TaskCompletionSource<NewRebindGuideReply>? cancel;TaskCompletionSource<NewRebindGuideSelectedClient.TaskSnapshot>? read;NewRebindGuideSelectedClient.TaskSnapshot? snapshot;long sequence;
  public NewRebindGuideObservation Current{get;private set;}=new(0,1,new string('a',64));
  NewRebindGuideReply Reply(NewRebindGuideCode code){Current=new(++sequence,1,new string('a',64));return new(1,"fixture","fixture","fixture",sequence,code,1,Current.RootSha256,code==NewRebindGuideCode.Pages?[new(1,1,"fixture",new string('b',64))]:[]);}
  public Task<NewRebindGuideReply> BeginBoundAsync(uint q,long e,long expected,CancellationToken c){Events.Add("Begin");return Task.FromResult(Reply(NewRebindGuideCode.Pages));}
  public Task<NewRebindGuideReply> CancelBoundAsync(long e,CancellationToken c){Events.Add("Cancel");if(DelayCancel){cancel=new();return cancel.Task;}return Task.FromResult(Reply(NewRebindGuideCode.Cancelled));}
  internal void FinishCancel(){var p=cancel!;cancel=null;p.SetResult(Reply(NewRebindGuideCode.Cancelled));}
  NewRebindGuideSelectedClient.TaskSnapshot Snapshot(){Reply(NewRebindGuideCode.TaskState);return snapshot=new(this,1,Current.RootSha256,Array.AsReadOnly(new uint[]{1267,1268,1269}.Select(q=>new NewRebindGuideTaskState(q,new string('b',64),"Fixture",NewRebindGuidePhase.Active,0,"fixture","")).ToArray()));}
  public Task<NewRebindGuideSelectedClient.TaskSnapshot> ReadTasksAsync(CancellationToken c){Events.Add("Inspect");if(DelayRead){read=new();return read.Task;}return Task.FromResult(Snapshot());}
  internal void FinishRead(){var p=read!;read=null;p.SetResult(Snapshot());}
  public bool IsCurrent(NewRebindGuideSelectedClient.TaskSnapshot s)=>ReferenceEquals(snapshot,s);
  public Task<NewRebindGuideReply> AcknowledgeBoundAsync(int p,long e,CancellationToken c)=>throw new Exception("no ACK allowed");
  public Task<NewRebindGuideReply> AcceptBoundAsync(uint q,long e,CancellationToken c)=>throw new Exception("no Accept allowed");
  public Task<NewRebindGuideReply> RestoreBoundAsync(long e,CancellationToken c)=>throw new Exception("no Restore allowed");
  public void Dispose(){}
 }
 sealed record Endpoint(int Port,string Pin,string Factory,string Map,string Task);
}
