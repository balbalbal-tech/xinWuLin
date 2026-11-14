using Godot;
namespace Jianxia2.Client.UI;

// One NEW local selector. Buttons switch readonly records only, never task actions.
public partial class NewConfirmedTaskRecordsView:Control
{
 Func<bool>? current;NewConfirmedTaskRecords? records;Button entry=null!;VBoxContainer panel=null!;Label detail=null!;
 readonly Dictionary<uint,Button> choices=new();bool expanded;object? shownOwner;
 public void Configure(NewConfirmedTaskRecords model,Func<bool> observe){records=model;current=observe;}
 public override void _Ready()
 {
  MouseFilter=MouseFilterEnum.Ignore;SetAnchorsAndOffsetsPreset(LayoutPreset.BottomRight);Position=new(-420,-330);Size=new(404,220);ZIndex=1090;
  entry=new Button{Text="已确认任务记录（只读）",Position=new(0,184),Size=new(230,36),FocusMode=FocusModeEnum.All};AddChild(entry);
  entry.Pressed+=()=>{if(current?.Invoke()==true){expanded=!expanded;Refresh();}};
  panel=new VBoxContainer{Size=new(404,180),Theme=Ui.MakeTheme(),MouseFilter=MouseFilterEnum.Stop};AddChild(panel);
  var buttons=new HBoxContainer();panel.AddChild(buttons);
  foreach(uint id in new uint[]{1201,1202,1203})
  {uint quest=id;var button=new Button{Text=id.ToString(),FocusMode=FocusModeEnum.All};choices[id]=button;buttons.AddChild(button);button.Pressed+=()=>{if(current?.Invoke()==true){records?.Select(quest);Refresh();}};}
  var close=new Button{Text="关闭记录",FocusMode=FocusModeEnum.All};buttons.AddChild(close);close.Pressed+=()=>{expanded=false;Refresh();entry.GrabFocus();};
  var reading=new ScrollContainer{CustomMinimumSize=new(400,140),SizeFlagsVertical=SizeFlags.ExpandFill,HorizontalScrollMode=ScrollContainer.ScrollMode.Disabled,VerticalScrollMode=ScrollContainer.ScrollMode.Auto,FocusMode=FocusModeEnum.All};panel.AddChild(reading);
  detail=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart,CustomMinimumSize=new(380,0),SizeFlagsHorizontal=SizeFlags.ExpandFill,MouseFilter=MouseFilterEnum.Ignore};detail.AddThemeFontSizeOverride("font_size",14);reading.AddChild(detail);Refresh();
 }
 public void Retire(object? owner)
 {if(!Equals(shownOwner,owner)){shownOwner=owner;expanded=false;}}
 void Refresh()
 {
  if(entry is null)return;
  bool visible=current?.Invoke()==true&&GetViewport().GetVisibleRect().Size.X>=1000&&GetViewport().GetVisibleRect().Size.Y>=600;
  Visible=visible;if(!visible){expanded=false;panel.Hide();return;}
  foreach(var pair in choices)pair.Value.Disabled=records?.Rows.Any(x=>x.QuestId==pair.Key)!=true;
  detail.Text=records?.Current is{} value?NewConfirmedTaskRecords.Describe(value):"本次范围内尚无已确认任务记录。请通过原任务入口手动核验；此入口不会发送请求。";
  panel.Visible=expanded;
 }
 public override void _Process(double delta)=>Refresh();
 public override void _Notification(int what){if(what==NotificationApplicationFocusOut){expanded=false;if(panel is not null)panel.Hide();}}
 public override void _ExitTree(){current=null;records=null;shownOwner=null;expanded=false;}
}
