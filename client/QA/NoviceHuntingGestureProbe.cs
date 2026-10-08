using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.QA
{
public partial class NoviceHuntingGestureProbe:Node
{
    public override void _Ready(){try{var main=new BusinessMain{WantedEnvelopeProbeOnly=true};AddChild(main);main.RunNoviceHuntingGestureProbe();GetTree().Quit();}catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}}
}
}
namespace Jianxia2.Client.Business
{
public partial class BusinessMain
{
    internal void RunNoviceHuntingGestureProbe()
    {
        int assertions=0;void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);assertions++;}
        var metric=GetViewport().GetScreenTransform();var start=new Vector2(300,300);
        InputEventMouseButton Button(bool down)=>new(){ButtonIndex=MouseButton.Left,Pressed=down,Position=start,GlobalPosition=start};
        foreach(float distance in new[]{0f,16f,17f})
        {
            var down=Button(true);_Input(down);_rabbitTrainingClick.Begin(down,metric);
            var logicalDelta=metric.AffineInverse().X*distance;
            Check(Math.Abs(Jianxia2.Client.World.SourceClickGesture.ScreenDistanceSquared(start,start+logicalDelta,metric)-distance*distance)<.01,"probe_exact_physical_displacement");
            _Input(new InputEventMouseMotion{Position=start+logicalDelta,GlobalPosition=start+logicalDelta});
            var up=Button(false);_Input(up);Check(_rabbitTrainingClick.TryRelease(up)==(distance<=16),"actual_Input_observer_click_drag_boundary_"+distance);
            Check(!_rabbitTrainingClick.TryRelease(up),"release_can_only_be_consumed_once");
        }
        var press=Button(true);_Input(press);_rabbitTrainingClick.Begin(press,metric);InvalidateNoviceHunting();var release=Button(false);_Input(release);Check(!_rabbitTrainingClick.TryRelease(release),"movement_invalidation_retires_pressed_gesture");
        File.WriteAllText(OS.GetEnvironment("NOVICE_GESTURE_PROBE_OUTPUT"),System.Text.Json.JsonSerializer.Serialize(new{passed=true,assertions,scope="Real BusinessMain._Input observer and source click gesture; no normal-player initialization or reward"}));GD.Print("PASS "+assertions+" production rabbit observer gesture boundaries");
    }
}
}
