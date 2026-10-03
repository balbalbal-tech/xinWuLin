using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.QA;

/// <summary>Real source geometry/resource and real pointer-routing probe.
/// Headless renderer assertions are logical contracts, never pixel/visual claims.</summary>
public partial class SourceRenderingProbe : Node
{
    private readonly SourceClickGesture _gesture=new();private int _clicks,_checks;
    public override void _Input(InputEvent e)=>_gesture.Observe(e,GetViewport().GetScreenTransform());
    public override void _UnhandledInput(InputEvent e)
    {if(e is InputEventMouseButton mouse){if(SourceClickGesture.IsPointerOverGui(GetViewport(),mouse.Position)){_gesture.Cancel();return;}if(mouse.Pressed)_gesture.Begin(mouse,GetViewport().GetScreenTransform());else if(_gesture.TryRelease(mouse))_clicks++;}}
    public override async void _Ready()
    {
        try
        {
            var canvas=new CanvasLayer();AddChild(canvas);var blocker=new ColorRect{Position=new(0,0),Size=new(150,150),Color=Colors.Gray,MouseFilter=Control.MouseFilterEnum.Stop};canvas.AddChild(blocker);await Frames();
            await Button(new(300,200),true);Check(_clicks==0,"press emits no path intent");await Button(new(300,200),false);Check(_clicks==1,"release emits one path intent");
            await Button(new(300,200),true);await Motion(new(315,200));await Button(new(315,200),false);Check(_clicks==2,"15px release is a click");
            await Button(new(300,200),true);await Motion(new(316,200));await Button(new(316,200),false);Check(_clicks==3,"source exact 16px boundary is still a click");
            await Button(new(300,200),true);await Motion(new(317,200));await Button(new(317,200),false);Check(_clicks==3,"source 17px motion is drag");
            await Button(new(300,200),true);await Motion(new(340,200));await Motion(new(300,200));await Button(new(300,200),false);Check(_clicks==3,"drag out and back is not a click");
            await Button(new(140,155),true);await Motion(new(140,145));await Button(new(140,145),false);Check(_clicks==3,"subthreshold release over actual GUI is consumed");
            await Button(new(140,140),true);await Motion(new(155,140));await Button(new(155,140),false);Check(_clicks==3,"press over actual GUI cannot begin world gesture");
            await Button(new(300,200),false);Check(_clicks==3,"orphan release after GUI emits nothing");
            blocker.QueueFree();await Frames();
            var map=new MapLoader();AddChild(map);map.LoadMap("res://assets/maps/10001_wulingmeng/map.json");await Frames();
            Check(map.MapId==10001&&map.SourceSpriteCount==4738,"source scene and sprite count");Check(map.VisibleTileCellCount==70778&&map.LoadedTilemapBatchCount==1324,"all source tile cells loaded");Check(map.BatchCount==6062,"individually sortable source draws");Check(map.IsWalkable(new(0,12)),"native shared client navigation");Check(!map.IsWalkable(new(float.NaN,0)),"client rejects nonfinite navigation");
            var scenery=map.GetChildren().OfType<MeshInstance3D>().Single(n=>n.Name.ToString().StartsWith("Source_10607_"));Check(Math.Abs(scenery.Position.Y-1)<.00001,"source world Y retained rather than flattened");
            var feet=new Node3D{Position=new(0,0,-41)};AddChild(feet);var body=new MeshInstance3D{Mesh=new BoxMesh()};var weapon=new MeshInstance3D{Mesh=new BoxMesh(),Position=new(0,0,-100)};feet.AddChild(body);feet.AddChild(weapon);
            SourceRenderOrder.Track(body,8,0,3000,0,feet);SourceRenderOrder.Track(weapon,8,0,3000,0,feet);await Frames();
            Check(body.SortingOffset>scenery.SortingOffset&&weapon.SortingOffset>scenery.SortingOffset,"south actor body and distant weapon use feet-root front order");feet.Position=new(0,0,-42);await Frames();
            Check(body.SortingOffset<scenery.SortingOffset&&weapon.SortingOffset<scenery.SortingOffset,"north actor body and weapon both behind scenery");Check(weapon.Position.Z== -100,"sorting does not move weapon geometry");
            var arrays=new Godot.Collections.Array();arrays.Resize((int)Mesh.ArrayType.Max);arrays[(int)Mesh.ArrayType.Vertex]=new Vector3[]{new(-1,0,0),new(1,0,0),new(0,0,-2)};
            var offsetMesh=new ArrayMesh();offsetMesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays);
            var centerSort=new MeshInstance3D{Mesh=offsetMesh};var pivotSort=new MeshInstance3D{Mesh=offsetMesh};AddChild(centerSort);AddChild(pivotSort);
            SourceRenderOrder.Track(centerSort,8,0,3000,0,null,true);SourceRenderOrder.Track(pivotSort,8,0,3000,0);await Frames();
            Check(centerSort.SortingOffset<pivotSort.SortingOffset,"source center sort point uses unflattened mesh bounds while pivot mode uses transform");
            centerSort.QueueFree();pivotSort.QueueFree();
            feet.QueueFree();map.UnloadMap();await Frames();Check(map.GetChildCount()==0&&map.MapId==0,"map unload clears native nodes before next allocation");
            map.LoadMap("res://assets/maps/10001_wulingmeng/map.json");await Frames();Check(map.BatchCount==6062&&map.IsWalkable(new(0,12)),"repeat load after frame release keeps geometry and collision");map.UnloadMap();await Frames();
            GD.Print($"SOURCE_RENDERING_PROBE PASS checks={_checks} source_map=10001 pointer_events=real renderer=headless visual_pixels=not_verified TCP=false");GetTree().Quit();
        }
        catch(Exception e){GD.PushError("SOURCE_RENDERING_PROBE FAIL "+e);GetTree().Quit(1);}
    }
    private void Check(bool value,string message){if(!value)throw new Exception(message);_checks++;GD.Print("SOURCE_RENDERING_CHECK "+message);}
    private async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task Button(Vector2 p,bool pressed){GetViewport().PushInput(new InputEventMouseButton{Position=p,GlobalPosition=p,ButtonIndex=MouseButton.Left,ButtonMask=pressed?MouseButtonMask.Left:0,Pressed=pressed},true);await Frames();}
    private async Task Motion(Vector2 p){GetViewport().PushInput(new InputEventMouseMotion{Position=p,GlobalPosition=p,ButtonMask=MouseButtonMask.Left},true);await Frames();}
}
