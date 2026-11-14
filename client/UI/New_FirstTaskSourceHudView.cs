using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

// NEW local source browser. Selection never reads or changes a player's quest state.
internal sealed partial class NewFirstTaskSourceHudView:Control
{
 private Button button=null!,next=null!,start=null!,details=null!;private VBoxContainer panel=null!;private Label help=null!;
 private NewFirstTaskSourceDisplay? shown;private long generation;private bool expanded,showObjective;
 private Action<NewFirstTaskSourceDisplay>? openMap;
 private Action<NewFirstTaskSourceDisplay,bool>? select;
 public override void _Ready()
 {
  SetAnchorsAndOffsetsPreset(LayoutPreset.BottomLeft);OffsetLeft=12;OffsetRight=372;OffsetTop=-104;OffsetBottom=-24;MouseFilter=MouseFilterEnum.Ignore;ZIndex=1050;
  button=new Button{Name="FirstTaskSourceMap",Position=Vector2.Zero,Size=new(360,40),FocusMode=FocusModeEnum.All};
  button.AddThemeFontSizeOverride("font_size",16);AddChild(button);
  var inspect=new Button{Text="查看来源与已知后续任务",Position=new(0,44),Size=new(360,36),FocusMode=FocusModeEnum.All};AddChild(inspect);
  inspect.Pressed+=()=>{if(shown is not null&&IsVisibleInTree()){expanded=!expanded;if(!expanded)showObjective=false;generation++;RefreshHelp();Rebind();panel.Visible=expanded;}};
  panel=new VBoxContainer{Position=new(0,-296),Size=new(480,290),MouseFilter=MouseFilterEnum.Stop};AddChild(panel);
  var scroll=new ScrollContainer{CustomMinimumSize=new(480,196),HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled,VerticalScrollMode=ScrollContainer.ScrollMode.Auto,FocusMode=FocusModeEnum.All};panel.AddChild(scroll);
  help=new Label{CustomMinimumSize=new(456,0),AutowrapMode=TextServer.AutowrapMode.WordSmart,MouseFilter=MouseFilterEnum.Ignore};scroll.AddChild(help);
  details=new Button{Text="查看目标与奖励",FocusMode=FocusModeEnum.All};panel.AddChild(details);
  var row=new HBoxContainer();panel.AddChild(row);
  next=new Button{Text="查看已知后续任务",FocusMode=FocusModeEnum.All};row.AddChild(next);
  start=new Button{Text="查看起点",FocusMode=FocusModeEnum.All};row.AddChild(start);
  var close=new Button{Text="关闭说明",FocusMode=FocusModeEnum.All};row.AddChild(close);
  close.Pressed+=()=>{expanded=false;showObjective=false;panel.Hide();generation++;RefreshHelp();Rebind();button.GrabFocus();};
  Hide();panel.Hide();
 }
 internal void Present(NewFirstTaskSourceDisplay? display,Action<NewFirstTaskSourceDisplay> callback,Action<NewFirstTaskSourceDisplay,bool>? selection)
 {
  if(ReferenceEquals(shown,display)&&ReferenceEquals(openMap,callback)&&ReferenceEquals(select,selection))return;
  bool sameOwner=shown is{} previous&&display is{} current&&previous.Owner.Same(current.Owner);
  shown=display;openMap=callback;select=selection;generation++;
  if(!sameOwner)expanded=false;
  showObjective=false;
  if(display is null){button.Disabled=true;expanded=false;panel.Hide();Hide();Rebind();return;}
  button.Text=display.Source.Caption;button.TooltipText="在来源地图上查看接取NPC；不自动移动或接取。";button.Disabled=false;
  RefreshHelp();
  next.Disabled=display.Source.QuestId is not(1201 or 1202 or 1204 or 1205 or 1207 or 1208)||selection is null;
  start.Disabled=display.Source.PreviousQuestId==0||selection is null;
  panel.Visible=expanded;Show();Rebind();
 }
 private void RefreshHelp()
 {
  if(shown is not{} display)return;
  help.Text=showObjective?display.Source.ObjectiveAndRewards:display.Source.Help+"\n这里只展示固定三任务链的来源关系，不检查你是否完成前置。";
  details.Text=showObjective?"查看前置与NPC位置":"查看目标与奖励";
 }
 private void Rebind()
 {
  foreach(var control in new[]{button,next,start,details})
   foreach(var link in control.GetSignalConnectionList(Button.SignalName.Pressed))control.Disconnect(Button.SignalName.Pressed,(Callable)link["callable"]);
  if(shown is not{} display)return;
  long own=generation;
  bool Current()=>own==generation&&ReferenceEquals(shown,display)&&IsVisibleInTree()&&!button.Disabled;
  details.Pressed+=()=>{if(Current()&&expanded){showObjective=!showObjective;generation++;RefreshHelp();Rebind();details.GrabFocus();}};
  button.Pressed+=()=>{if(Current())openMap?.Invoke(display);};
  next.Pressed+=()=>{if(Current()&&expanded&&!next.Disabled)select?.Invoke(display,true);};
  start.Pressed+=()=>{if(Current()&&expanded&&!start.Disabled)select?.Invoke(display,false);};
 }
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut&&panel is not null){expanded=false;showObjective=false;panel.Hide();generation++;RefreshHelp();Rebind();}}
 public override void _ExitTree(){generation++;shown=null;openMap=null;select=null;expanded=false;showObjective=false;}
}
