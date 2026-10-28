using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Inactive view: no Main registration, no death-credit sender, no dialogue acknowledgment control.
internal sealed partial class NewKillTaskClientView:Control
{
 private PanelContainer panel=null!;private Label title=null!,body=null!;private Button execute=null!,refresh=null!;
 private NewKillTaskClientState? state;private Func<NewKillTaskRequest,Task>? send;private Action<string>? status;private Func<uint,string>? beforePreview;
 internal bool IsOpen=>state?.IsOpen==true;
 public override void _Ready()
 {
  Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;Theme=Ui.MakeTheme();ZIndex=1300;
  panel=new PanelContainer{Name="NewSourceKillTaskPanel",Visible=false,MouseFilter=MouseFilterEnum.Stop};AddChild(panel);
  var margin=new MarginContainer();panel.AddChild(margin);foreach(string side in new[]{"left","right","top","bottom"})margin.AddThemeConstantOverride("margin_"+side,12);
  var column=new VBoxContainer();margin.AddChild(column);title=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart};column.AddChild(title);
  var scroll=new ScrollContainer{SizeFlagsVertical=SizeFlags.ExpandFill,HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};column.AddChild(scroll);
  body=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart,SizeFlagsHorizontal=SizeFlags.ExpandFill};scroll.AddChild(body);
  var row=new HFlowContainer();column.AddChild(row);execute=new Button();refresh=new Button{Text="重新读取服务端进度"};var close=new Button{Text="关闭（不取消任务）"};
  foreach(var b in new[]{execute,refresh,close})row.AddChild(b);
  execute.Pressed+=()=>Guard(()=>Issue(state?.Execute()));refresh.Pressed+=()=>Guard(()=>Issue(state?.Refresh()));close.Pressed+=()=>Invalidate();
 }
 internal void Configure(Func<NewKillTaskRequest,Task> sender,Func<NewKillTaskClientContext?> current,Func<uint,NewConfiguredEntityState?> getActor,Action<string> message,Func<uint,string>? preview=null)
 {if(state is not null)throw new InvalidOperationException("kill_task_view_configured_twice");send=sender;status=message;beforePreview=preview;state=new(current,getActor);}
 internal void Bind(NewKillTaskClientBinding? binding)=>Guard(()=>state?.Bind(binding));
 internal void Activate(uint questId,NewConfiguredEntityState target)=>Guard(()=>Issue(state?.Inspect(questId,target)));
 internal void Receive(NewKillTaskReply reply)=>Guard(()=>state?.Receive(reply));
 internal void Invalidate(bool notifyServer=true)
 =>Guard(()=>{var request=notifyServer?state?.Close():null;if(!notifyServer)state?.Retire();if(request is not null)_=Send(request);});
 private void Issue(NewKillTaskRequest? request){if(request is not null)_=Send(request);}
 private void Guard(Action action)=>NewKillTaskClientDispatch.Run(action,()=>state?.Retire("客户端校验失败，任务窗口已关闭。"),Render,e=>status?.Invoke("任务窗口校验失败；请重新读取服务端："+e.GetType().Name));
 private async Task Send(NewKillTaskRequest request)
 {
  try{if(send is null)throw new InvalidOperationException("kill_task_sender_missing");await send(request);}
  catch(Exception e)when(e is IOException or InvalidOperationException or OperationCanceledException or System.Net.Sockets.SocketException)
  {state?.SendFailed(request.RequestId);if(IsInstanceValid(this)&&IsInsideTree())Render();}
 }
 private void Render()
 {
  if(panel is null||state is null)return;var v=state.Presentation();panel.Visible=state.IsOpen;
  if(!state.IsOpen){if(state.Notice.Length!=0)status?.Invoke(state.Notice);return;}
  title.Text=v.Title;var preview=state.Definition is{} definition?beforePreview?.Invoke(definition.QuestId):null;body.Text=v.Body+(string.IsNullOrEmpty(preview)?"":"\n\n"+preview);execute.Text=v.ActionLabel;execute.Disabled=!v.CanExecute;refresh.Disabled=v.Waiting||state.OutcomeUnknownLocked;
 }
 public override void _Process(double delta)
 {
  if(state is null)return;if(!state.IsOpen){if(panel is not null&&panel.Visible)Render();return;}Guard(state.Tick);if(!state.IsOpen)return;
  var v=GetViewportRect().Size;float w=Math.Max(1,Math.Min(640,v.X-24)),h=Math.Max(1,Math.Min(440,v.Y-24));panel.Position=new(Math.Max(0,(v.X-w)/2),Math.Max(0,(v.Y-h)/2));panel.Size=new(w,h);
 }
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut)Invalidate();}
 public override void _UnhandledKeyInput(InputEvent e){if(IsOpen&&e is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){Invalidate();GetViewport().SetInputAsHandled();}}
 public override void _ExitTree()=>Invalidate(false);
}
