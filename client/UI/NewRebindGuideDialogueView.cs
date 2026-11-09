using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

// Explicitly mounted original DialogueForm. No default GameUi registration.
internal sealed partial class NewRebindGuideDialogueView:Control
{
 NewRebindGuideDialogueController? controller;NewRebindDialogueDisplay? shown;Button? confirm;Label? caption;long generation;
 internal bool IsOpen=>shown is not null;
 public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;}
 internal void Bind(NewRebindGuideDialogueController owner){if(controller is{} previous&&!ReferenceEquals(previous,owner))previous.Dispose();Retire();controller=owner;Refresh();}
 bool KeepPresentationCurrent()
 {
  if(presentationCurrent is{} currentIntent)
  {
   bool valid;try{valid=currentIntent();}catch{valid=false;}
   if(!valid){Retire();return false;}
  }
  return controller is not null;
 }
 void Refresh()
 {
  if(!KeepPresentationCurrent())return;
  var next=controller?.Current;if(ReferenceEquals(next,shown))return;
  // Waiting retains the exact frame but disables the consumed control. The next
  // actionable page still replaces its button and captured generation.
  if(next is{Waiting:true}&&shown is{Waiting:false} previous&&ReferenceEquals(next.Owner,previous.Owner)&&next.QuestId==previous.QuestId&&next.Step==previous.Step&&next.PageIndex==previous.PageIndex&&next.Text==previous.Text&&confirm is{} pending&&GodotObject.IsInstanceValid(pending)){shown=next;pending.Disabled=true;if(caption is{} text&&GodotObject.IsInstanceValid(text))text.Text="等待服务端确认";return;}
  RetirePanel();shown=next;if(next is null)return;var own=generation;
  try{
   NewQuest1201ConditionAssets.Ensure();var panel=SourcePrefabView.Create(this,"LegacyDialogueForm",true);panel.Name="NewRebindSourceDialogue";panel.ShowRoot();panel.SetLegacyLayerOffset(1000);MouseFilter=MouseFilterEnum.Stop;
   var title=next.Step==NewRebindDialogueStep.Page?$"任务 {next.QuestId} · 原接取对白 {next.PageIndex+1}/{next.PageCount}":$"任务 {next.QuestId} · 确认接取";
   var body=panel.SetRichText("$connectLbl",title+"\n\n"+next.Text,"NpcName","PlayerName")??throw new InvalidDataException("rebind_dialogue_text");body.Name="NewRebindDialogueText";
   var button=panel.Component<Button>("$clicksBtn")??throw new InvalidDataException("rebind_dialogue_confirm");button.Name="NewRebindDialogueConfirm";confirm=button;button.MouseFilter=MouseFilterEnum.Stop;button.Disabled=next.Waiting;button.FocusMode=FocusModeEnum.All;
   var original=new Rect2(button.Position,button.Size);var parent=button.GetParent();
   var shield=new SourceDepthButton{Name="NewRebindDialoguePageShield",SourceView=panel,Position=original.Position,Size=original.Size,Flat=true,FocusMode=FocusModeEnum.None,MouseFilter=MouseFilterEnum.Stop,ZIndex=button.ZIndex,ZAsRelative=button.ZAsRelative};parent.AddChild(shield);parent.MoveChild(button,-1);panel.HitButtons.Add(shield);
   if(button.HasMeta("unity_widget_z"))shield.SetMeta("unity_widget_z",button.GetMeta("unity_widget_z"));
   foreach(string state in new[]{"normal","hover","pressed","disabled","focus","hover_pressed"}){using var style=new StyleBoxEmpty();shield.AddThemeStyleboxOverride(state,style);}
   button.Position=original.End-new Vector2(460,58);button.Size=new(440,50);
   var label=new Label{Name="NewRebindDialogueConfirmLabel",Text=next.Waiting?"等待服务端确认":next.Step==NewRebindDialogueStep.Page?"确认本页":"接取任务",MouseFilter=MouseFilterEnum.Ignore,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};label.AddThemeFontOverride("font",body.GetThemeFont("normal_font"));label.AddThemeFontSizeOverride("font_size",26);button.AddChild(label);caption=label;Ui.Fill(label);
   button.TooltipText=next.Step==NewRebindDialogueStep.Page?"仅确认当前原对白；最后一页后另行确认接取，不发奖励。":"发送接取请求，等待服务端确认；不发奖励。";
   button.Pressed+=async()=>{if(own!=generation||!KeepPresentationCurrent()||controller is null||!controller.IsCurrent(next))return;var boundController=controller;var boundLifetime=lifetime;bool SameBinding()=>own==generation&&ReferenceEquals(controller,boundController)&&ReferenceEquals(lifetime,boundLifetime);button.Disabled=true;try{await ConfirmBoundAsync(next);}catch{if(SameBinding())Retire();return;}if(SameBinding())Refresh();};
   var close=panel.Bind("$closeBtn",()=>{if(own==generation)Close();},"NewRebindDialogueClose")??throw new InvalidDataException("rebind_dialogue_close");close.FocusMode=FocusModeEnum.All;close.GrabFocus();
  }catch{var owner=controller;Retire();owner?.Dispose();throw;}
 }
 internal async void Close(){try{await DismissAsync(CancellationToken.None);}catch{/* Unknown transport retires; never retry. */}}
 void RetirePanel(){generation++;shown=null;confirm=null;caption=null;MouseFilter=MouseFilterEnum.Ignore;foreach(var child in GetChildren().OfType<SourcePrefabView>().ToArray()){child.Hide();RemoveChild(child);child.QueueFree();}}
 void Retire(){RetirePanel();controller=null;lifetime=null;presentationCurrent=null;}
 public override void _Process(double delta)=>Refresh();
 public override void _UnhandledKeyInput(InputEvent input){if(IsOpen&&input is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){Close();GetViewport().SetInputAsHandled();}}
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut&&IsOpen)Close();}
 public override void _ExitTree(){var owner=controller;var session=lifetime;Retire();if(session is not null)session.Dispose();else owner?.Dispose();}
}
