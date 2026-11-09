using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
using System.Text.Json;
public partial class Probe:Node
{
 private Label status=null!;
 public override async void _Ready()
 {
  try
  {
   var output=new List<object>();bool passed=true;
   foreach(int width in new[]{1280,640,360})
   {
    GetTree().Root.Size=new(width,720);var canvas=new CanvasLayer();AddChild(canvas);
    var header=new VBoxContainer{Theme=Ui.MakeTheme()};canvas.AddChild(header);header.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopWide);header.OffsetLeft=12;header.OffsetRight=-12;header.OffsetTop=12;header.AnchorLeft=.45f;header.OffsetLeft=12;
    CreateStatus(header);
    foreach(string outcome in new[]{"Protected","Interrupted","cleared"})
    {
     status.Text=outcome=="cleared"?"":NewFieldWindupFeedback.Text(new(1,1,1,1,outcome));
     for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
     bool complete=status.GetLineCount()==status.GetVisibleLineCount();bool inside=status.GetGlobalRect().End.X<=width&&status.GetGlobalRect().Position.X>=0;
     passed&=complete&&inside;output.Add(new{width,outcome,text=status.Text,lines=status.GetLineCount(),visible=status.GetVisibleLineCount(),complete,inside,size=new[]{status.Size.X,status.Size.Y}});
    }
    canvas.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
   }
   GD.Print(JsonSerializer.Serialize(new{kind="actual_header_label_and_theme_not_Main",passed,measurements=output}));GetTree().Quit(passed?0:2);
  }catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
 }
}
