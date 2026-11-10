using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

// Retained original DialogueForm only; the normal controller validates every
// source page/nonce/scope before this presentation receives it.
internal sealed partial class NewGuide1206DialogueView:Control
{
 private const string ConfirmTooltip="逐页确认原来源对白；只有第七页获服务端确认后才接取，不会直接发奖。";
 private NewGuide1206DialogueDisplay? display;
 private NewGuide1206ClientCoordinator? owner;
 private Button? confirm,close;private RichTextLabel? body;private ulong mounted;private long generation;
 internal bool IsOpen=>display is not null;
 public override void _Ready(){Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;}
 internal void Show(NewGuide1206DialogueDisplay? value,NewGuide1206ClientCoordinator controller)
 {
  // Owner-query failure must retire the old panel before the original exception escapes.
  try{if(TryRetainWaitingPage(value,controller)||TryRetainNextPage(value,controller))return;}
  catch{Retire();throw;}
  Retire();if(value is null)return;
  // Admission is queried before the resource catch; an invalid owner is not art failure.
  if(!controller.IsDialogueCurrent(value))return;
  if(value.QuestId==0||value.Revision<=0||value.Owner is null||value.Page.QuestId!=value.QuestId||string.IsNullOrWhiteSpace(value.Title))throw new InvalidDataException("guide1206_dialogue_display_shape");
  display=value;owner=controller;long own=++generation;
  try
  {
   NewQuest1201ConditionAssets.Ensure();var panel=SourcePrefabView.Create(this,"LegacyDialogueForm",true);panel.Name="NewGuide1206Dialogue";panel.ShowRoot();panel.SetLegacyLayerOffset(1000);MouseFilter=MouseFilterEnum.Stop;
   body=panel.SetRichText("$connectLbl",$"{value.Title} · 来源接取对白 {value.Page.Index+1}/{value.Page.Count}\n\n{value.Page.Text}",value.NpcDisplayName,value.PlayerDisplayName)??throw Missing("text");body.Name="NewGuide1206DialogueText";
   if((close=panel.Bind("$closeBtn",()=>{if(own==generation)Close();},"NewGuide1206DialogueClose")) is null)throw Missing("close");
   confirm=panel.Component<Button>("$clicksBtn")??throw Missing("confirm");confirm.Name="NewGuide1206DialogueAcknowledge";confirm.MouseFilter=MouseFilterEnum.Stop;confirm.TooltipText=ConfirmTooltip;
   var original=new Rect2(confirm.Position,confirm.Size);
   // Preserve the authored page hit area without treating text clicks as an ACK or Close.
   var pageOwner=confirm.GetParent();
   var pageHitLayer=new Control{Name="NewGuide1206DialoguePageHitLayer",MouseFilter=MouseFilterEnum.Ignore};
   pageOwner.AddChild(pageHitLayer);
   var pageShield=new SourceDepthButton();pageHitLayer.AddChild(pageShield);
   pageShield.Name="NewGuide1206DialoguePageShield";pageShield.SourceView=panel;
   pageShield.Position=original.Position;pageShield.Size=original.Size;pageShield.Flat=true;
   pageShield.FocusMode=FocusModeEnum.None;pageShield.MouseFilter=MouseFilterEnum.Stop;
   pageShield.ZIndex=confirm.ZIndex;pageShield.ZAsRelative=confirm.ZAsRelative;
   pageOwner.MoveChild(confirm,-1); // Preserve original direct Button lookup and foreground priority.
   panel.HitButtons.Add(pageShield);
   if(confirm.HasMeta("unity_widget_z"))pageShield.SetMeta("unity_widget_z",confirm.GetMeta("unity_widget_z"));
   foreach(string state in new[]{"normal","hover","pressed","disabled","focus","hover_pressed"})
   {using var style=new StyleBoxEmpty();pageShield.AddThemeStyleboxOverride(state,style);}
   confirm.Position=original.End-new Vector2(460,58);confirm.Size=new(440,50);
   var label=new Label{Name="NewGuide1206DialogueConfirmLabel",Text="确认本页（七页后接取）",MouseFilter=MouseFilterEnum.Ignore,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};label.AddThemeFontOverride("font",body.GetThemeFont("normal_font"));label.AddThemeFontSizeOverride("font_size",26);confirm.AddChild(label);Ui.Fill(label);
   BindConfirm(own);
   mounted=Engine.GetProcessFrames();confirm.Disabled=true;UpdateKeyboardControls();close!.GrabFocus();
  }
  catch(Exception error){Retire();if(NewSourceTaskFormResourceException.IsLocalResource(error))throw new NewSourceTaskFormResourceException("DialogueForm",error);throw;}
 }
 // Acknowledging changes only the presentation to Waiting while retaining the exact page.
 // Keep that mounted page instead of decoding the same authored textures again.
 // New pages, owners, revisions out of order or invisible controls use the original retirement path.
 private bool TryRetainWaitingPage(NewGuide1206DialogueDisplay? value,NewGuide1206ClientCoordinator controller)
 {
  if(value is not{Waiting:true}||display is not{Waiting:false} previous||
     !ReferenceEquals(owner,controller)||!ReferenceEquals(previous.Owner,value.Owner)||
     !ReferenceEquals(previous.Page,value.Page)||previous.QuestId!=value.QuestId||
     previous.Title!=value.Title||previous.PlayerDisplayName!=value.PlayerDisplayName||previous.NpcDisplayName!=value.NpcDisplayName||value.Revision<=previous.Revision||
     confirm is not{} button||body is not{} text||!GodotObject.IsInstanceValid(button)||
     !GodotObject.IsInstanceValid(text)||button.IsQueuedForDeletion()||text.IsQueuedForDeletion()||
     !IsVisibleInTree()||!button.IsVisibleInTree()||!text.IsVisibleInTree()||
     !controller.IsDialogueCurrent(value))return false;
  display=value;button.Disabled=true;UpdateKeyboardControls();return true;
 }
 // A newly admitted consecutive page may share only the non-interactive frame/text.
 // Replace both actionable controls: a held old press must never release into the new page.
 private bool TryRetainNextPage(NewGuide1206DialogueDisplay? value,NewGuide1206ClientCoordinator controller)
 {
  if(value is not{Waiting:false}||display is not{Waiting:true} previous||
     !ReferenceEquals(owner,controller)||!ReferenceEquals(previous.Owner,value.Owner)||
     previous.QuestId!=value.QuestId||previous.Title!=value.Title||value.Revision<=previous.Revision||
     previous.Page.DeliveryId!=value.Page.DeliveryId||previous.Page.Count!=value.Page.Count||
     value.Page.Index!=previous.Page.Index+1||value.Page.QuestId!=value.QuestId||
     value.Page.CompletionNonce==previous.Page.CompletionNonce||
     confirm is not SourceDepthButton oldConfirm||body is not{} text||
     GetChildren().OfType<SourcePrefabView>().SingleOrDefault() is not{} panel||
     panel.Component<Button>("$closeBtn") is not SourceDepthButton oldClose||
     !GodotObject.IsInstanceValid(oldConfirm)||!GodotObject.IsInstanceValid(oldClose)||
     !GodotObject.IsInstanceValid(text)||oldConfirm.IsQueuedForDeletion()||oldClose.IsQueuedForDeletion()||
     text.IsQueuedForDeletion()||!IsVisibleInTree()||!oldConfirm.IsVisibleInTree()||
     !oldClose.IsVisibleInTree()||!text.IsVisibleInTree()||
     !ReferenceEquals(oldConfirm.SourceView,panel)||!ReferenceEquals(oldClose.SourceView,panel)||
     !panel.HitButtons.Contains(oldConfirm)||!panel.HitButtons.Contains(oldClose)||
     !controller.IsDialogueCurrent(value))return false;
  long own=++generation;display=value;
  try
  {
   confirm=ReplacePageButton(panel,oldConfirm);
   close=ReplacePageButton(panel,oldClose);close.Pressed+=()=>{if(own==generation)Close();};
   if(!ReferenceEquals(panel.SetRichText("$connectLbl",$"{value.Title} · 来源接取对白 {value.Page.Index+1}/{value.Page.Count}\n\n{value.Page.Text}",value.NpcDisplayName,value.PlayerDisplayName),text))throw Missing("retained_text");
   BindConfirm(own);mounted=Engine.GetProcessFrames();confirm.Disabled=true;UpdateKeyboardControls();close!.GrabFocus();return true;
  }
  catch(Exception error){Retire();if(NewSourceTaskFormResourceException.IsLocalResource(error))throw new NewSourceTaskFormResourceException("DialogueForm",error);throw;}
 }
 private static SourceDepthButton ReplacePageButton(SourcePrefabView panel,SourceDepthButton previous)
 {
  var parent=previous.GetParent();int index=previous.GetIndex();
  var next=new SourceDepthButton{Name=previous.Name,SourceView=panel,Position=previous.Position,Size=previous.Size,
   Scale=previous.Scale,Rotation=previous.Rotation,PivotOffset=previous.PivotOffset,
   Flat=previous.Flat,FocusMode=previous.FocusMode,MouseFilter=previous.MouseFilter,
   MouseDefaultCursorShape=previous.MouseDefaultCursorShape,ZIndex=previous.ZIndex,ZAsRelative=previous.ZAsRelative,
   TooltipText=previous.TooltipText,Disabled=previous.Disabled};
  try
  {
   foreach(string state in new[]{"normal","hover","pressed","disabled","focus","hover_pressed"})next.AddThemeStyleboxOverride(state,previous.GetThemeStylebox(state));
   foreach(var key in previous.GetMetaList())next.SetMeta(key,previous.GetMeta(key));
   previous.Hide();previous.Disabled=true;previous.MouseFilter=MouseFilterEnum.Ignore;
   panel.HitButtons.Remove(previous);previous.SourceView=null;parent.RemoveChild(previous);
   parent.AddChild(next);parent.MoveChild(next,index);panel.HitButtons.Add(next);
   // The confirmation caption has no input or callbacks and keeps its existing font resource.
   foreach(var child in previous.GetChildren().ToArray())child.Reparent(next,false);
   previous.QueueFree();return next;
  }
  catch{if(GodotObject.IsInstanceValid(previous)&&!previous.IsQueuedForDeletion())previous.QueueFree();if(GodotObject.IsInstanceValid(next)&&!next.IsInsideTree())next.QueueFree();throw;}
 }
 // Bind each fresh actionable page control. Waiting keeps its current binding;
 // replacement/retirement removes the old viewport subscription with that button.
 private void BindConfirmTooltip(Button button,long own)
 {
  var viewport=GetViewport();float lastWidth=float.NaN;Rid lastFont=default;int lastSize=0;
  bool Mounted()=>own==generation&&ReferenceEquals(confirm,button)&&GodotObject.IsInstanceValid(button)&&button.IsInsideTree();
  void Update()
  {
   if(!Mounted())return;
   float width=Math.Max(1,viewport.GetVisibleRect().Size.X-32);
   var font=button.GetThemeFont("font","TooltipLabel");int size=button.GetThemeFontSize("font_size","TooltipLabel");
   if(lastWidth==width&&lastFont.Equals(font.GetRid())&&lastSize==size)return;
   lastWidth=width;lastFont=font.GetRid();lastSize=size;button.TooltipText=WrapConfirmTooltip(ConfirmTooltip,font,size,width);
  }
  void Resize()
  {
   if(!Mounted())return;
   // Retire an open popup and any held press on every geometry change.
   bool wasVisible=button.Visible,hadFocus=button.HasFocus();button.Hide();Update();if(wasVisible&&Mounted()){button.Show();if(hadFocus&&!button.Disabled)button.GrabFocus();}
  }
  button.MouseEntered+=Update;viewport.SizeChanged+=Resize;bool subscribed=true;
  button.TreeExiting+=()=>{if(!subscribed)return;subscribed=false;if(GodotObject.IsInstanceValid(viewport))viewport.SizeChanged-=Resize;};
  Update();
 }
 private static string WrapConfirmTooltip(string text,Font font,int fontSize,float width)
 {
  if(font.GetMultilineStringSize(text,HorizontalAlignment.Left,-1,fontSize).X<=width)return text;
  var output=new System.Text.StringBuilder();string line="";var elements=System.Globalization.StringInfo.GetTextElementEnumerator(text);
  while(elements.MoveNext())
  {
   string element=elements.GetTextElement();
   if(element.Contains('\n')||element.Contains('\r')){output.Append(line).Append(element);line="";continue;}
   string next=line+element;
   if(line.Length>0&&font.GetStringSize(next,HorizontalAlignment.Left,-1,fontSize).X>width){output.Append(line).Append('\n');line=element;}
   else line=next;
  }
  return output.Append(line).ToString();
 }
 private void BindConfirm(long own)
 {
  BindConfirmTooltip(confirm!,own);
  confirm!.Pressed+=()=>
  {
   if(own!=generation||display is not{} shown||owner is not{} coordinator||shown.Waiting||confirm?.Disabled!=false||!IsVisibleInTree()||!confirm.IsVisibleInTree()||Engine.GetProcessFrames()<=mounted||!coordinator.IsDialogueCurrent(shown))return;
   confirm.Disabled=true;UpdateKeyboardControls();coordinator.Acknowledge(shown);
  };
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
 private static InvalidDataException Missing(string key)=>new("guide1206_dialogue_original_control:"+key);
}
