using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

// Retained original DialogueForm only; the normal controller validates every
// source page/nonce/scope before this presentation receives it.
internal sealed partial class NewDefaultGenericDialogueView:Control
{
 private NewDefaultGenericDialogueDisplay? display;
 private NewDefaultGenericClientCoordinator? owner;
 private Button? confirm,close;private RichTextLabel? body;private ulong mounted;private long generation;
 internal bool IsOpen=>display is not null;
 public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;}
 internal void Show(NewDefaultGenericDialogueDisplay? value,NewDefaultGenericClientCoordinator controller)
 {
  Retire();if(value is null)return;
  // Admission is queried before the resource catch; an invalid owner is not art failure.
  if(!controller.IsDialogueCurrent(value))return;
  if(value.QuestId==0||value.Revision<=0||value.Owner is null||value.Page.QuestId!=value.QuestId||string.IsNullOrWhiteSpace(value.Title))throw new InvalidDataException("normal_dialogue_display_shape");
  display=value;owner=controller;long own=++generation;
  try
  {
   NewQuest1201ConditionAssets.Ensure();var panel=SourcePrefabView.Create(this,"LegacyDialogueForm",true);panel.Name="NewDefaultGenericDialogue";panel.ShowRoot();panel.SetLegacyLayerOffset(1000);MouseFilter=MouseFilterEnum.Stop;
   body=panel.SetRichText("$connectLbl",$"{value.Title} · 来源对白 {value.Page.Index+1}/{value.Page.Count}\n\n{value.Page.Text}","NpcName",value.PlayerDisplayName)??throw Missing("text");body.Name="NewDefaultGenericDialogueText";
   if((close=panel.Bind("$closeBtn",()=>{if(own==generation)Close();},"NewDefaultGenericDialogueClose")) is null)throw Missing("close");
   confirm=panel.Component<Button>("$clicksBtn")??throw Missing("confirm");confirm.Name="NewDefaultGenericDialogueAcknowledge";confirm.MouseFilter=MouseFilterEnum.Stop;
   var original=new Rect2(confirm.Position,confirm.Size);
   // Preserve the authored page hit area without treating text clicks as an ACK or Close.
   var pageOwner=confirm.GetParent();
   var pageHitLayer=new Control{Name="NewDefaultGenericDialoguePageHitLayer",MouseFilter=MouseFilterEnum.Ignore};
   pageOwner.AddChild(pageHitLayer);
   var pageShield=new SourceDepthButton();pageHitLayer.AddChild(pageShield);
   pageShield.Name="NewDefaultGenericDialoguePageShield";pageShield.SourceView=panel;
   pageShield.Position=original.Position;pageShield.Size=original.Size;pageShield.Flat=true;
   pageShield.FocusMode=FocusModeEnum.None;pageShield.MouseFilter=MouseFilterEnum.Stop;
   pageShield.ZIndex=confirm.ZIndex;pageShield.ZAsRelative=confirm.ZAsRelative;
   pageOwner.MoveChild(confirm,-1); // Preserve original direct Button lookup and foreground priority.
   panel.HitButtons.Add(pageShield);
   if(confirm.HasMeta("unity_widget_z"))pageShield.SetMeta("unity_widget_z",confirm.GetMeta("unity_widget_z"));
   foreach(string state in new[]{"normal","hover","pressed","disabled","focus","hover_pressed"})
   {using var style=new StyleBoxEmpty();pageShield.AddThemeStyleboxOverride(state,style);}
   confirm.Position=original.End-new Vector2(460,58);confirm.Size=new(440,50);
   var label=new Label{Name="NewDefaultGenericDialogueConfirmLabel",Text=value.Waiting?"等待服务器确认本页":"确认本页（不直接发奖）",MouseFilter=MouseFilterEnum.Ignore,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};label.AddThemeFontOverride("font",body.GetThemeFont("normal_font"));label.AddThemeFontSizeOverride("font_size",26);confirm.AddChild(label);Ui.Fill(label);
   confirm.Pressed+=()=>
   {
    if(own!=generation||display is not{} shown||owner is not{} coordinator||shown.Waiting||confirm?.Disabled!=false||!IsVisibleInTree()||!confirm.IsVisibleInTree()||Engine.GetProcessFrames()<=mounted||!coordinator.IsDialogueCurrent(shown))return;
    confirm.Disabled=true;UpdateKeyboardControls();coordinator.Acknowledge(shown);
   };
   mounted=Engine.GetProcessFrames();confirm.Disabled=true;UpdateKeyboardControls();close.GrabFocus();
  }
  catch(Exception error){Retire();if(NewSourceTaskFormResourceException.IsLocalResource(error))throw new NewSourceTaskFormResourceException("DialogueForm",error);throw;}
 }
 internal void Retire()
 {generation++;display=null;owner=null;confirm=null;close=null;body=null;MouseFilter=MouseFilterEnum.Ignore;foreach(var child in GetChildren().OfType<SourcePrefabView>().ToArray()){child.Hide();RemoveChild(child);child.QueueFree();}}
 private void Close(){var controller=owner;Retire();controller?.Close();}
 public override void _Process(double delta)
 {
  if(display is not{} page||owner is not{} controller)return;
  if(!controller.IsDialogueCurrent(page)){Retire();return;}
  if(confirm is not null)confirm.Disabled=page.Waiting||Engine.GetProcessFrames()<=mounted||body?.IsVisibleInTree()!=true;
  UpdateKeyboardControls();
 }
 private void UpdateKeyboardControls()
 {
  var focused=GetViewport().GuiGetFocusOwner();bool hadFocus=focused is not null&&IsAncestorOf(focused);
  var buttons=new[]{confirm,close}.OfType<Button>().Where(b=>GodotObject.IsInstanceValid(b)&&!b.Disabled&&b.IsVisibleInTree()).ToArray();
  for(int i=0;i<buttons.Length;i++)
  {
   var button=buttons[i];button.FocusMode=FocusModeEnum.All;button.RemoveThemeStyleboxOverride("focus");
   button.FocusNext=button.GetPathTo(buttons[(i+1)%buttons.Length]);button.FocusPrevious=button.GetPathTo(buttons[(i+buttons.Length-1)%buttons.Length]);
  }
  if(hadFocus&&!buttons.Any(b=>b==focused))close?.GrabFocus();
 }
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut&&IsOpen)Close();}
 public override void _UnhandledKeyInput(InputEvent e){if(IsOpen&&e is InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape}){Close();GetViewport().SetInputAsHandled();}}
 public override void _ExitTree()=>Retire();
 private static InvalidDataException Missing(string key)=>new("normal_dialogue_original_control:"+key);
}
