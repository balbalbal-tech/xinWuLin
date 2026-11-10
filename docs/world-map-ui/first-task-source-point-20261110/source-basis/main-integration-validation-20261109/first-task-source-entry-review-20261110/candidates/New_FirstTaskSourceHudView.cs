using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

// Explicit NEW read-only discovery control, not an original task-status widget.
internal sealed partial class NewFirstTaskSourceHudView:Control
{
 private Button button=null!;private NewFirstTaskSourceDisplay? shown;private long generation;
 private Action<NewFirstTaskSourceDisplay>? openMap;
 public override void _Ready()
 {
  SetAnchorsAndOffsetsPreset(LayoutPreset.BottomLeft);OffsetLeft=12;OffsetRight=372;OffsetTop=-104;OffsetBottom=-24;MouseFilter=MouseFilterEnum.Ignore;ZIndex=1050;
  button=new Button{Name="FirstTaskSourceMap",Position=Vector2.Zero,Size=Size,Text="主线起点（来源）",FocusMode=FocusModeEnum.All,MouseFilter=MouseFilterEnum.Stop};
  button.AddThemeFontSizeOverride("font_size",16);AddChild(button);Hide();
 }
 internal void Present(NewFirstTaskSourceDisplay? display,Action<NewFirstTaskSourceDisplay> callback)
 {
  if(ReferenceEquals(shown,display)&&ReferenceEquals(openMap,callback))return;
  shown=display;openMap=callback;generation++;
  if(display is null){button.Disabled=true;Hide();return;}
  button.Text=display.Source.Caption;button.TooltipText=display.Source.Help;button.Disabled=false;Show();
  foreach(var connection in button.GetSignalConnectionList(Button.SignalName.Pressed))button.Disconnect(Button.SignalName.Pressed,(Callable)connection["callable"]);
  long own=generation;button.Pressed+=()=>{if(own!=generation||!ReferenceEquals(shown,display)||!IsVisibleInTree()||button.Disabled)return;openMap?.Invoke(display);};
 }
 public override void _ExitTree(){generation++;shown=null;openMap=null;}
}
