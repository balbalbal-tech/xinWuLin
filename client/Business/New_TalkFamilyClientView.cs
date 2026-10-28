using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// NEW source-driven family view. It uses one state machine and one set of buttons
// for all configured QuestIds. No Main route or mode is enabled by this class.
internal sealed partial class NewTalkFamilyClientView:Control
{
 private PanelContainer panel=null!;private Label title=null!,body=null!;private Button execute=null!,ack=null!,refresh=null!;
 private NewTalkFamilyClientState? state;private Func<NewTalkFamilyRequest,Task>? send;private Func<uint,NewConfiguredEntityState?>? actor;private Action<string>? status;
 internal bool IsOpen=>state?.IsOpen==true;
 public override void _Ready()
 {
  Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;Theme=Ui.MakeTheme();
  panel=new PanelContainer{Name="NewSourceTalkFamilyPanel",Visible=false,MouseFilter=MouseFilterEnum.Stop};AddChild(panel);
  var margin=new MarginContainer();panel.AddChild(margin);foreach(string side in new[]{"left","right","top","bottom"})margin.AddThemeConstantOverride("margin_"+side,12);
  var column=new VBoxContainer();margin.AddChild(column);title=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart};column.AddChild(title);
  var scroll=new ScrollContainer{SizeFlagsVertical=SizeFlags.ExpandFill,HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled};column.AddChild(scroll);
  body=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart,SizeFlagsHorizontal=SizeFlags.ExpandFill};scroll.AddChild(body);
  var row=new HFlowContainer();column.AddChild(row);execute=new Button();ack=new Button{Text="已读完本页 · 确认"};refresh=new Button{Text="重新核验当前NPC"};var close=new Button{Text="关闭（不完成对白）"};
  foreach(var b in new[]{execute,ack,refresh,close})row.AddChild(b);
  execute.Pressed+=()=>Issue(state?.Execute());ack.Pressed+=()=>Issue(state?.Acknowledge());refresh.Pressed+=Refresh;close.Pressed+=()=>Invalidate();
 }
 internal void Configure(Func<NewTalkFamilyRequest,Task> sender,Func<NewTalkFamilyClientContext?> current,Func<uint,NewConfiguredEntityState?> getActor,Action<string> message)
 {if(state is not null)throw new InvalidOperationException("talk_family_view_configured_twice");send=sender;actor=getActor;status=message;state=new(current,getActor);}
 internal void Bind(NewTalkFamilyBindingInput? binding){state?.Bind(binding);Render();}
 internal void Activate(uint questId,NewConfiguredEntityState target){Issue(state?.Inspect(questId,target));}
 internal void Receive(NewTalkFamilyReply reply){if(state?.Receive(reply)==true)Render();}
 internal void Invalidate(bool notifyServer=true)
 {var request=notifyServer?state?.Close():null;if(!notifyServer)state?.Retire();Render();if(request is not null)_=Send(request);}
 private void Refresh()
 {if(state is not{Pending:null,Definition:{} definition,Last:{} last}||actor?.Invoke(last.Scope.EntityId) is not{} target)return;Issue(state.Inspect(definition.QuestId,target));}
 private void Issue(NewTalkFamilyRequest? request){Render();if(request is not null)_=Send(request);}
 private async Task Send(NewTalkFamilyRequest request)
 {
  try{if(send is null)throw new InvalidOperationException("talk_family_sender_missing");await send(request);}
  catch(Exception e)when(e is IOException or InvalidOperationException or OperationCanceledException or System.Net.Sockets.SocketException)
  {state?.SendFailed(request.RequestId);if(IsInstanceValid(this)&&IsInsideTree())Render();}
 }
 private void Render()
 {
  if(panel is null||state is null)return;var view=state.Presentation();panel.Visible=state.IsOpen;
  if(!state.IsOpen){if(state.Notice.Length!=0)status?.Invoke(state.Notice);return;}
  if(title.Text!=view.Title)title.Text=view.Title;if(body.Text!=view.Body)body.Text=view.Body;
  execute.Visible=state.Page is null;execute.Text=view.ActionLabel;execute.Disabled=!view.CanExecute;
  ack.Visible=state.Page is not null;ack.Disabled=!view.CanAcknowledge;refresh.Disabled=view.Waiting||state.OutcomeUnknownLocked;
 }
 public override void _Process(double delta)
 {
  if(state?.IsOpen!=true)return;state.Tick();if(!state.IsOpen){Render();return;}
  var viewport=GetViewportRect().Size;float width=Math.Max(1,Math.Min(640,viewport.X-24)),height=Math.Max(1,Math.Min(440,viewport.Y-24));
  panel.Position=new Vector2(Math.Max(0,(viewport.X-width)/2),Math.Max(0,(viewport.Y-height)/2));panel.Size=new Vector2(width,height);
 }
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut)Invalidate();}
 public override void _UnhandledKeyInput(InputEvent e){if(IsOpen&&e is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){Invalidate();GetViewport().SetInputAsHandled();}}
 public override void _ExitTree()=>Invalidate(false);
}
