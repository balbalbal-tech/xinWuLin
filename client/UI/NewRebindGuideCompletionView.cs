using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.UI;
// NEW optional arrival/contact checks and separate payout confirmation. No default entry.
internal sealed partial class NewRebindGuideCompletionView:Control
{
 NewRebindGuideCompletionController? owner;
 NewRebindGuideCompletionController.Intent? intent;
 Button? confirm;Label? status;VBoxContainer? panel;bool pending;long generation;
 internal bool IsPending=>pending;
 public override void _Ready(){Theme=Ui.MakeTheme();Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;}
 internal void Bind(NewRebindGuideCompletionController controller,NewRebindGuideCompletionController.Intent expected)
 {
  if(!ReferenceEquals(controller.Confirmation,expected))throw new InvalidOperationException("completion_view_requires_current_confirmation");
  Present(controller,expected,true);
 }
 internal void BindAction(NewRebindGuideCompletionController controller,NewRebindGuideCompletionController.Intent expected)
 {
  if(!controller.IsCurrent(expected)||expected.Operation is not(NewRebindGuideOperation.Visit1267 or NewRebindGuideOperation.Visit1268 or NewRebindGuideOperation.Visit1269 or NewRebindGuideOperation.BeginSubmit1267 or NewRebindGuideOperation.BeginSubmit1268 or NewRebindGuideOperation.BeginSubmit1269))throw new InvalidOperationException("completion_view_requires_current_action");
  Present(controller,expected,false);
 }
 void Present(NewRebindGuideCompletionController controller,NewRebindGuideCompletionController.Intent expected,bool payout)
 {
  if(pending)throw new InvalidOperationException("completion_view_pending");
  bool visit=expected.Operation is NewRebindGuideOperation.Visit1267 or NewRebindGuideOperation.Visit1268 or NewRebindGuideOperation.Visit1269;
  Clear();owner=controller;intent=expected;Show();long own=++generation;
  var box=new VBoxContainer{Name="NewRebindCompletionPanel",Size=new(600,240)};panel=box;AddChild(box);Ui.Anchor(box,LayoutPreset.Center,new(-300,-120),new(600,240));
  var label=new Label{Name="NewRebindCompletionStatus",Text=payout?$"服务端已核验任务 {expected.Quest} 的提交条件。\n是否确认提交？奖励以服务端回执为准。":visit?$"核验任务 {expected.Quest} 是否已到达原目标位置？\n不自动移动，不提交或发放奖励。":$"核验原NPC是否允许提交任务 {expected.Quest}？\n核验成功后仍需另外确认提交，不自动发奖。",AutowrapMode=TextServer.AutowrapMode.WordSmart};status=label;box.AddChild(label);
  var button=new Button{Name="NewRebindCompletionConfirm",Text=payout?"确认提交任务":visit?"核验已到达":"核验原NPC提交条件",CustomMinimumSize=new(560,52),MouseFilter=MouseFilterEnum.Stop};confirm=button;box.AddChild(button);
  var cancel=new Button{Name="NewRebindCompletionCancel",Text=payout?"暂不提交":"暂不核验",CustomMinimumSize=new(560,52),MouseFilter=MouseFilterEnum.Stop};box.AddChild(cancel);
  button.Pressed+=async()=>{
   if(own!=generation||pending||owner is null||intent is null||!owner.IsCurrent(intent))return;
   pending=true;button.Disabled=true;label.Text="等待服务端确认，请勿重复操作。";var captured=intent;var currentOwner=owner;
   try{
    bool applied=payout?await currentOwner.ConfirmAsync(captured,CancellationToken.None):await currentOwner.ExecuteAsync(captured,CancellationToken.None);
    if(own!=generation)return;var reply=currentOwner.LastReply;
    if(!payout&&applied&&reply?.Code==NewRebindGuideCode.SubmitReady&&currentOwner.Confirmation is{} next){pending=false;Bind(currentOwner,next);return;}
    label.Text=applied&&reply?.Code==NewRebindGuideCode.Submitted?$"提交已确认。\n回执：{reply.ReceiptId}":applied&&reply?.Code==NewRebindGuideCode.Visited?"到达记录已确认。尚未提交任务或发放奖励。":"操作未确认，请重新核验任务状态。不会自动重试。";intent=null;
   }
   catch{if(own==generation){label.Text="结果未确认，请重新核验任务状态。不会自动重试。";intent=null;}}
   finally{if(own==generation)pending=false;}
  };
  cancel.Pressed+=()=>{if(own==generation)Dismiss();};cancel.GrabFocus();FitPanel();
 }
 void Clear(){generation++;owner=null;intent=null;pending=false;confirm=null;status=null;panel=null;foreach(var child in GetChildren()){RemoveChild(child);child.QueueFree();}Hide();}
 internal void Dismiss(){var prior=owner;Clear();prior?.Dismiss();}
 void FitPanel()
 {
  if(panel is null)return;
  // Keep the confirmation reachable even in a small embedded/headless viewport.
  panel.PivotOffset=panel.Size/2;
  float scale=Mathf.Min(1,Mathf.Min(Size.X/(panel.Size.X+40),Size.Y/(panel.Size.Y+40)));
  panel.Scale=Vector2.One*Mathf.Max(0.001f,scale);
 }
 public override void _Process(double delta){FitPanel();if(!pending&&intent is{} expected&&owner is{} controller&&!controller.IsCurrent(expected)&&confirm is{} button){button.Disabled=true;if(status is not null)status.Text="状态已变化，请重新核验提交条件。";}}
 public override void _UnhandledKeyInput(InputEvent input){if(Visible&&input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){Dismiss();GetViewport().SetInputAsHandled();}}
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut)Dismiss();}
 public override void _ExitTree()=>Dismiss();
}
