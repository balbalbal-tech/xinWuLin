using Godot;
namespace Jianxia2.Client.UI;

// NEW readonly HUD record, separate from the original generic quest tracker.
// No button, input handler, navigation callback, Execute or Inspect entry.
public partial class NewQuest1202ConfirmedProgressView:Control
{
 Label label=null!;NewQuest1202ProgressRecord? shown;
 public override void _Ready()
 {
  MouseFilter=MouseFilterEnum.Ignore;SetAnchorsAndOffsetsPreset(LayoutPreset.BottomRight);
  Position=new Vector2(-410,-260);Size=new Vector2(394,132);ZIndex=1090;
  label=new Label{MouseFilter=MouseFilterEnum.Ignore,AutowrapMode=TextServer.AutowrapMode.WordSmart,Theme=Ui.MakeTheme()};
  AddChild(label);label.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);label.AddThemeFontSizeOverride("font_size",14);Hide();
 }
 public void Present(NewQuest1202ProgressRecord? record)
 {
  if(label is null)return;
  if(record is null||record.Phase==NewQuest1202ViewPhase.NotAccepted||GetViewport().GetVisibleRect().Size.X<1000||GetViewport().GetVisibleRect().Size.Y<600){shown=null;Hide();return;}
  if(record!=shown){shown=record;label.Text=NewQuest1202ConfirmedProgress.Describe(record);}
  Show();
 }
}
