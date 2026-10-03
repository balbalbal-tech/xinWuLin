using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;
public partial class SourceGroundProbe:Node
{
    private int _checks;
    private void Check(bool ok,string text){if(!ok)throw new Exception(text);_checks++;GD.Print("SOURCE_GROUND_CHECK "+text);}
    public override async void _Ready()
    {
        try
        {
            var map=new MapLoader();AddChild(map);
            foreach(var (name,height) in new[]{("10001_wulingmeng",0f),("10134_wulingmeng",1f)})
            {
                map.LoadMap("res://assets/maps/"+name+"/map.json");var source=new Vec3(map.SourceSpawn.X,0,map.SourceSpawn.Y);
                Check(map.TrySampleActorGround(source,out float y)&&Math.Abs(y-height)<1e-5,name+" exact ground height");
                var actor=map.RenderActorPosition(source);Check(Math.Abs(actor.Y-(height+.29f))<1e-5,name+" compensated feet height");
                Check(actor.X==source.X&&actor.Z== -source.Z,name+" pure source X/Z reflection");
                Check(map.RenderActorPosition(new(99999,7,99999)).Y==7,name+" miss preserves network Y");
                Check(map.IsWalkable(map.SourceSpawn),name+" ground sampling does not replace native navigation");
                map.UnloadMap();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                Check(!map.TrySampleActorGround(source,out _)&&map.RenderActorPosition(source).Y==0,name+" unload clears sampling state");
            }
            GD.Print($"SOURCE_GROUND_GODOT PASS checks={_checks} maps=2 renderer=headless visual_pixels=not_verified");GetTree().Quit();
        }
        catch(Exception e){GD.PushError("SOURCE_GROUND_GODOT FAIL "+e);GetTree().Quit(1);}
    }
}
