using Godot;
using System.Text.Json;
using Jianxia2.Client.World;
namespace Jianxia2.Client.QA;
/// <summary>Real GLES sampler pixels, plus original glTF importer wrap-state inspection.</summary>
public partial class SourceSamplerProbe:Node3D
{
    private int _checks;
    private void Check(bool ok,string message){if(!ok)throw new Exception(message);_checks++;GD.Print("SOURCE_SAMPLER_CHECK "+message);}
    private static IEnumerable<MeshInstance3D> Meshes(Node node){if(node is MeshInstance3D mesh)yield return mesh;foreach(Node child in node.GetChildren())foreach(var m in Meshes(child))yield return m;}
    private async Task Frames(){for(int i=0;i<4;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);}
    public override async void _Ready()
    {
        try
        {
            string output=OS.GetCmdlineUserArgs().FirstOrDefault(s=>s.StartsWith("--output="))?[9..]??ProjectSettings.GlobalizePath("user://sampler");System.IO.Directory.CreateDirectory(output);
            Check(DisplayServer.GetName()!="headless","actual display required");Check(RenderingServer.GetCurrentRenderingMethod()=="gl_compatibility","actual GLES compatibility required");
            var camera=new Camera3D{Projection=Camera3D.ProjectionType.Orthogonal,Size=6,Position=new(0,0,10),Current=true};AddChild(camera);
            var red=new Color(1,0,0);var green=new Color(0,1,0);var blue=new Color(0,0,1);var yellow=new Color(1,1,0);
            using var pixels=Image.CreateEmpty(8,8,false,Image.Format.Rgba8);for(int y=0;y<8;y++)for(int x=0;x<8;x++)pixels.SetPixel(x,y,y<4?(x<4?red:green):(x<4?blue:yellow));
            var texture=ImageTexture.CreateFromImage(pixels);var repeat=SourceMaterials.Create(texture,textureRepeat:true);var clamp=SourceMaterials.Create(texture);var repeatAgain=SourceMaterials.Create(texture,textureRepeat:true);
            Check(repeat.Shader!=clamp.Shader,"wrap mode distinguishes shader cache keys");Check(repeat.Shader==repeatAgain.Shader,"same wrap mode shares shader");Check(repeat.Shader.Code.Contains("repeat_enable"),"repeat sampler preserved");Check(clamp.Shader.Code.Contains("repeat_disable"),"map/default clamp preserved");Check(!repeat.Shader.Code.Contains("instance uniform"),"repeat shader retains capacity repair");
            var cases=new[]{(new Vector2(.25f,.25f),red,red),(new Vector2(1.25f,1.25f),red,yellow),(new Vector2(-.75f,1.25f),red,blue),(new Vector2(1.75f,-.25f),yellow,green),(new Vector2(-.25f,-.75f),green,red),(new Vector2(.75f,1.75f),yellow,yellow)};
            var samples=new List<(Vector3 Position,Color Expected,string Name)>();
            for(int row=0;row<2;row++)for(int i=0;i<cases.Length;i++)
            {
                var arrays=new Godot.Collections.Array();arrays.Resize((int)Mesh.ArrayType.Max);arrays[(int)Mesh.ArrayType.Vertex]=new Vector3[]{new(-.45f,-.45f,0),new(.45f,-.45f,0),new(.45f,.45f,0),new(-.45f,.45f,0)};arrays[(int)Mesh.ArrayType.TexUV]=Enumerable.Repeat(cases[i].Item1,4).ToArray();arrays[(int)Mesh.ArrayType.Index]=new int[]{0,1,2,0,2,3};var geometry=new ArrayMesh();geometry.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles,arrays);geometry.SurfaceSetMaterial(0,row==0?repeat:clamp);
                var p=new Vector3((i-2.5f)*1.2f,row==0?.8f:-.8f,0);AddChild(new MeshInstance3D{Mesh=geometry,Position=p,CastShadow=GeometryInstance3D.ShadowCastingSetting.Off});samples.Add((p,row==0?cases[i].Item2:cases[i].Item3,$"{(row==0?"repeat":"clamp")} uv={cases[i].Item1}"));
            }
            await Frames();using var framebuffer=GetViewport().GetTexture().GetImage();Check(framebuffer.GetWidth()>0,"real framebuffer received");Check(framebuffer.SavePng(System.IO.Path.Combine(output,"repeat-top-clamp-bottom.png"))==Error.Ok,"saved sampler framebuffer");
            foreach(var sample in samples)
            {
                var p=camera.UnprojectPosition(sample.Position);var size=GetViewport().GetVisibleRect().Size;var got=framebuffer.GetPixel((int)(p.X/size.X*framebuffer.GetWidth()),(int)(p.Y/size.Y*framebuffer.GetHeight()));Check(Math.Abs(got.R-sample.Expected.R)<.04&&Math.Abs(got.G-sample.Expected.G)<.04&&Math.Abs(got.B-sample.Expected.B)<.04,"pixel "+sample.Name);
            }
            var models=new List<object>();
            foreach(string name in new[]{"npc_10045","npc_10069","npc_10084"})
            {
                var model=SourceModelLoader.Instantiate("res://assets/characters/"+name+".gltf");Check(model is not null,"exact source model loads "+name);int surfaces=0;
                foreach(var mesh in Meshes(model!))for(int i=0;i<(mesh.Mesh?.GetSurfaceCount()??0);i++)
                {
                    var source=mesh.GetActiveMaterial(i) as StandardMaterial3D;Check(source is not null&&source.AlbedoTexture is not null,"original imported material/texture "+name);Check(source!.TextureRepeat,"actual importer repeat flag "+name);var replacement=SourceMaterials.Create(source.AlbedoTexture!,"alpha",true,source.AlphaScissorThreshold,source.AlbedoColor,false,textureRepeat:source.TextureRepeat);Check(replacement.Shader.Code.Contains("repeat_enable"),"imported repeat reaches source shader "+name);replacement.Dispose();surfaces++;
                }
                Check(surfaces>0,"model surfaces inspected "+name);models.Add(new{name,surfaces,textureRepeat=true});model!.Free();
            }
            SourceModelLoader.Clear();var result=new{passed=true,checks=_checks,renderer=RenderingServer.GetCurrentRenderingMethod(),adapter=RenderingServer.GetVideoAdapterName(),api=RenderingServer.GetVideoAdapterApiVersion(),pixelCases=samples.Count,models,scope="actual wrap sampler pixels and original glTF importer flags; full NPC actor screenshot acceptance is separate"};System.IO.File.WriteAllText(System.IO.Path.Combine(output,"result.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));GD.Print($"SOURCE_SAMPLER PASS checks={_checks} pixel_cases={samples.Count} original_models=3 headless=false");GetTree().Quit();
        }
        catch(Exception e){GD.PushError("SOURCE_SAMPLER FAIL "+e);GetTree().Quit(1);}
    }
}
