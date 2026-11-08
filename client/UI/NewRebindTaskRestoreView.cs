using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.UI;
// NEW optional recovery confirmation, not an original game's dialogue or a
// default entry. This panel never owns another stream reader or infers rewards.
internal sealed partial class NewRebindTaskRestoreView:Control
{
 NewRebindTaskSessionLifetime? owner;
 NewRebindTaskSessionLifetime.RestoreIntent? intent;
 Button? confirm;Label? status;VBoxContainer? panel;bool pending;long generation;
 public override void _Ready(){Theme=Ui.MakeTheme();Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;}
 internal void Bind(NewRebindTaskSessionLifetime session,NewRebindTaskSessionLifetime.RestoreIntent expected)
 {
  if(pending)throw new InvalidOperationException("restore_view_pending");Dismiss();
  if(!session.IsCurrent(expected))throw new InvalidOperationException("restore_view_stale_intent");
  owner=session;intent=expected;Show();long own=++generation;
  var box=new VBoxContainer{Name="NewRebindRestorePanel",Size=new(600,240)};panel=box;AddChild(box);Ui.Anchor(box,LayoutPreset.Center,new(-300,-120),new(600,240));
  var label=new Label{Name="NewRebindRestoreStatus",Text="恢复此角色已保存的任务连接？\n仅重新绑定任务，不自动接取、提交或发放奖励。\n确认状态版本："+expected.Revision,AutowrapMode=TextServer.AutowrapMode.WordSmart};status=label;box.AddChild(label);
  var button=new Button{Name="NewRebindRestoreConfirm",Text="确认恢复任务连接",CustomMinimumSize=new(560,52),MouseFilter=MouseFilterEnum.Stop};confirm=button;box.AddChild(button);
  var cancel=new Button{Name="NewRebindRestoreCancel",Text="暂不恢复",CustomMinimumSize=new(560,52),MouseFilter=MouseFilterEnum.Stop};box.AddChild(cancel);
  button.Pressed+=async()=>{
   if(own!=generation||pending||owner is null||intent is null||!owner.IsCurrent(intent))return;
   pending=true;button.Disabled=true;label.Text="等待服务端确认，请勿重复操作。";var currentOwner=owner;var captured=intent;
   try{bool applied=await currentOwner.RestoreAsync(captured,CancellationToken.None);if(own!=generation)return;label.Text=applied?"任务连接已恢复。尚未提交任务或发放奖励。":currentOwner.LastRestoreOutcome==NewRebindGuideCode.Rejected?"服务端未批准恢复。请重新查看当前状态。":"恢复未确认，请重新查看当前状态。";intent=null;}
   catch{if(own==generation)label.Text="连接已关闭，结果未确认。不会自动重试。";intent=null;}
   finally{if(own==generation)pending=false;}
  };
  cancel.Pressed+=()=>{if(own==generation)Dismiss();};cancel.GrabFocus();FitPanel();
 }
 internal void Dismiss()
 {
  generation++;var prior=owner;var candidate=intent;owner=null;intent=null;
  if(pending)prior?.Dispose();else if(candidate is not null)prior?.DismissRestore(candidate);
  pending=false;confirm=null;status=null;panel=null;
  foreach(var child in GetChildren()){RemoveChild(child);child.QueueFree();}Hide();
 }
 void FitPanel()
 {
  if(panel is null)return;
  panel.PivotOffset=panel.Size/2;
  float scale=Mathf.Min(1,Mathf.Min(Size.X/(panel.Size.X+40),Size.Y/(panel.Size.Y+40)));
  panel.Scale=Vector2.One*Mathf.Max(0.001f,scale);
 }
 public override void _Process(double delta){FitPanel();if(!pending&&intent is{} expected&&owner is{} session&&!session.IsCurrent(expected)&&confirm is{} button){button.Disabled=true;if(status is not null)status.Text="状态已变化，请重新打开恢复确认。";}}
 public override void _UnhandledKeyInput(InputEvent input){if(Visible&&input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){Dismiss();GetViewport().SetInputAsHandled();}}
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut)Dismiss();}
 public override void _ExitTree()=>Dismiss();
}
