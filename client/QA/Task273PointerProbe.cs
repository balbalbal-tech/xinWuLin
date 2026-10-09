using Godot;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

public partial class Task273PointerProbe:Node
{
    private readonly List<string> _checks=[];
    private readonly List<object> _wire=[];
    private BusinessMain _main=null!;
    private string _output="";
    private Label _instruction=null!;
    private void Check(bool good,string name){if(!good)throw new InvalidDataException(name);_checks.Add(name);GD.Print("TASK273_POINTER_PASS "+name);}
    private async Task Pause(double seconds){var end=DateTime.UtcNow.AddSeconds(seconds);while(DateTime.UtcNow<end)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private void Write(string phase,bool passed=false,Exception? error=null)
    {
        File.WriteAllText(Path.Combine(_output,"progress.json"),JsonSerializer.Serialize(new{phase,passed,checks=_checks,wire=_wire,error=error?.ToString(),
            display=DisplayServer.GetName(),fixture="Synthetic controller contexts; retained original UI, actual CUA pointer and real TCP intent packets. No live host/account or earned273 claim."},new JsonSerializerOptions{WriteIndented=true}));
    }
    private async Task Capture(string name)
    {
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        using var image=GetViewport().GetTexture().GetImage();if(image.SavePng(Path.Combine(_output,name+".png"))!=Error.Ok)throw new IOException("capture_failed");
    }
    public override async void _Ready()
    {
        try
        {
            _output=OS.GetEnvironment("TASK273_POINTER_OUTPUT");if(_output.Length==0)throw new InvalidOperationException("output_required");Directory.CreateDirectory(_output);
            GetTree().Root.Size=new(1280,800);GetTree().Root.ContentScaleSize=new(1440,900);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
            _main=new BusinessMain();AddChild(_main);_main.SetProcess(false);await _main.StartTask273PointerProbe();
            var overlay=new CanvasLayer{Layer=100};AddChild(overlay);_instruction=new Label{Position=new(12,8),Text="任务273指针验证（合成上下文，不是实战）",MouseFilter=Control.MouseFilterEnum.Ignore};overlay.AddChild(_instruction);
            foreach(string phase in new[]{"incomplete","complete","zero","refreshed"})
            {
                _main.ConfigureTask273PointerProbe(phase);
                var retired=_main.Task273ProbeStory!;_main.ConfigureTask273PointerProbe(phase);
                _main.ReinvokeRetiredTask273Callback(retired);await Pause(.1);
                Check(_main.Task273ProbeWireEmpty,phase+" older epoch/state rebind cannot navigate");
                _instruction.Text="验证阶段："+phase+" · 请双击原任务详情中的状态/目标文字";
                await Pause(.3);Check(_main.Task273ProbeWireEmpty,phase+" initialization has no implicit command");
                Check(_main.Task273ProbeHitboxValid(),phase+" multiline hitbox follows label without covering description");
                if(phase=="refreshed"){await Pause(1);Check(_main.Task273ProbeWireEmpty,"state refresh cannot queue navigation or attack");}
                var original=_main.Task273ProbeStory!;Write(phase);await Capture(phase+"-before");
                var packet=await _main.ReadTask273ProbePacket();Check(packet is not null,phase+" real TCP packet received");
                _wire.Add(new{phase,opcode=packet!.Opcode,payload=JsonSerializer.Deserialize<JsonElement>(packet.Payload)});
                if(phase=="zero")
                {
                    Check(packet.Opcode==StarterStoryOp.StateRequest,"zero targets request read only");
                    Check(_main.Task273ProbeNotice.Contains("尚未同步"),"zero targets clear safe message");
                    Check(_main.Task273ProbePendingVisible,"zero target message stays inside original task panel");
                }
                else
                {
                    Check(packet.Opcode==AdventureMovementOp.Move,phase+" sends only normal move");var move=packet.Json<AdventureMoveRequest>();
                    var expected=phase=="complete"?new Vec3(66.9769f,0,79.5917f):phase=="refreshed"?new Vec3(65,0,76):new Vec3(64,0,78);
                    Check(Math.Abs(move.TargetX-expected.X)<.00001&&Math.Abs(move.TargetZ-expected.Z)<.00001,phase+" exact authoritative destination");
                }
                _main.ReinvokeRetiredTask273Callback(original);_main.ReinvokeRetiredTask273Callback(original);
                await Pause(1);Check(_main.Task273ProbeWireEmpty,phase+" double click and retired callbacks send no duplicate or attack");await Capture(phase+"-after");
                Write(phase+"-passed");await Pause(.5);
            }
            Check(_wire.Count==4,"exactly three explicit moves and one readonly refresh");
            _main.StopTask273PointerProbe();Write("complete-all",true);GD.Print("TASK273_POINTER_COMPLETE checks="+_checks.Count);await Pause(1);GetTree().Quit();
        }
        catch(Exception e){GD.PrintErr(e);if(_output.Length>0)Write("failed",false,e);_main?.StopTask273PointerProbe();GetTree().Quit(1);}
    }
}
