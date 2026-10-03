using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
namespace Jianxia2.Client.QA;
/// <summary>Actual GLES capacity/pixel gate. Refuses headless. No networking or fake game state.</summary>
public partial class SourceRendererCapacityProbe:Node3D
{
    private int _checks;
    private string _output="";
    private readonly List<object> _maps=new();
    private void Check(bool ok,string description){if(!ok)throw new Exception(description);_checks++;GD.Print("RENDER_CAPACITY_CHECK "+description);}
    private async Task Frames(int count=3){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);}
    private Image Save(string name)
    {
        var image=GetViewport().GetTexture().GetImage();Check(image.GetWidth()>0&&image.GetHeight()>0,"actual framebuffer "+name);Check(image.SavePng(System.IO.Path.Combine(_output,name+".png"))==Error.Ok,"saved framebuffer "+name);return image;
    }
    public override async void _Ready()
    {
        try
        {
            _output=OS.GetCmdlineUserArgs().FirstOrDefault(x=>x.StartsWith("--output="))?[9..]??ProjectSettings.GlobalizePath("user://capacity");System.IO.Directory.CreateDirectory(_output);
            Check(DisplayServer.GetName()!="headless","actual window display required");
            Check(RenderingServer.GetCurrentRenderingMethod()=="gl_compatibility","actual GLES compatibility renderer required");
            GD.Print($"RENDER_CAPACITY_DEVICE {RenderingServer.GetVideoAdapterName()} api={RenderingServer.GetVideoAdapterApiVersion()}");
            var camera=new Camera3D{Projection=Camera3D.ProjectionType.Orthogonal,Size=70,Position=new(0,0,90),Near=.1f,Far=200,Current=true};AddChild(camera);
            var scene=new Node3D();AddChild(scene);scene.AddChild(new SourceRenderOrder());
            using var pixels=Image.CreateEmpty(2,2,false,Image.Format.Rgba8);pixels.Fill(Colors.White);var texture=ImageTexture.CreateFromImage(pixels);
            var colors=new[]{Colors.Red,Colors.Green,Colors.Blue,Colors.Yellow};var materials=colors.Select(c=>SourceMaterials.Create(texture,rendererTint:c)).ToArray();
            foreach(var material in materials)Check(!material.Shader.Code.Contains("instance uniform"),"no global instance-buffer declaration");
            var quad=new QuadMesh{Size=new(.8f,.8f)};var points=new List<Vector3>();
            for(int i=0;i<4225;i++)
            {
                var p=new Vector3(i%65-32,i/65-32,0);points.Add(p);var mesh=new MeshInstance3D{Mesh=quad,MaterialOverride=materials[i%4],Position=p,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off};scene.AddChild(mesh);SourceRenderOrder.Track(mesh,8,0,3000,0);
            }
            await Frames();using(var image=Save("capacity-4225-visible"))
            {
                foreach(int i in new[]{0,64,2048,4095,4096,4224})
                {
                    var position=camera.UnprojectPosition(points[i]);var viewport=GetViewport().GetVisibleRect().Size;int x=Math.Clamp((int)(position.X/viewport.X*image.GetWidth()),0,image.GetWidth()-1),y=Math.Clamp((int)(position.Y/viewport.Y*image.GetHeight()),0,image.GetHeight()-1);var got=image.GetPixel(x,y);var expected=colors[i%4];
                    Check(Math.Abs(got.R-expected.R)<.08&&Math.Abs(got.G-expected.G)<.08&&Math.Abs(got.B-expected.B)<.08,"visible source tint at instance "+i);
                }
            }
            scene.QueueFree();await Frames();foreach(var material in materials)material.Dispose();quad.Dispose();texture.Dispose();
            camera.RotationDegrees=new(-90,0,0);camera.Near=.001f;camera.Far=20.001f;camera.Size=7;
            var map=new MapLoader();AddChild(map);
            foreach(var (name,expectedDraws) in new[]{("10001_wulingmeng",6062),("10025_quanzhou",6965),("10001_wulingmeng",6062)})
            {
                map.LoadMap("res://assets/maps/"+name+"/map.json");var spawn=map.RenderActorPosition(new(map.SourceSpawn.X,0,map.SourceSpawn.Y));camera.Position=spawn+new Vector3(0,14.001f,0);
                Check(map.BatchCount==expectedDraws&&map.BatchCount>4096,"full source map draw capacity "+name);var drawNodes=map.GetChildren().OfType<MeshInstance3D>().ToArray();Check(drawNodes.Length==expectedDraws,"no source draws discarded "+name);
                await Frames(5);Check(drawNodes.All(n=>n.Mesh.SurfaceGetMaterial(0) is ShaderMaterial sm&&!sm.Shader.Code.Contains("instance uniform")),"all source frame materials use ordinary uniforms "+name);
                using(var image=Save("map-"+_maps.Count+"-"+name))
                {
                    var unique=new HashSet<uint>();for(int y=0;y<image.GetHeight();y+=4)for(int x=0;x<image.GetWidth();x+=4)unique.Add(image.GetPixel(x,y).ToRgba32());Check(unique.Count>500,"nonempty rendered source art "+name);_maps.Add(new{name,draws=map.BatchCount,distinctSampleColors=unique.Count,width=image.GetWidth(),height=image.GetHeight()});
                }
                map.UnloadMap();await Frames();Check(map.GetChildCount()==0&&map.MapId==0,"map resource release between loads "+name);
            }
            var result=new{passed=true,checks=_checks,syntheticVisibleInstances=4225,renderer=RenderingServer.GetCurrentRenderingMethod(),adapter=RenderingServer.GetVideoAdapterName(),api=RenderingServer.GetVideoAdapterApiVersion(),maps=_maps,scope="capacity, tint pixels, complete map draws and sequential resource lifetime; not full gameplay or source screenshot equivalence"};System.IO.File.WriteAllText(System.IO.Path.Combine(_output,"result.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));
            GD.Print($"RENDER_CAPACITY PASS checks={_checks} visible_instances=4225 map_loads=3 headless=false");GetTree().Quit();
        }
        catch(Exception ex){GD.PushError("RENDER_CAPACITY FAIL "+ex);GetTree().Quit(1);}
    }
}
