using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
public partial class Loader25Probe : Node
{
    private readonly List<string> checks = new();
    private void Check(bool value,string name){if(!value)throw new InvalidDataException(name);checks.Add(name);GD.Print("CHECK "+name);}
    private static T Field<T>(MapLoader loader,string name)=>(T)(typeof(MapLoader).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(loader)!);
    private static float[] Floats(JsonElement e){byte[] b=Convert.FromBase64String(e.GetString()!);float[] a=new float[b.Length/4];Buffer.BlockCopy(b,0,a,0,b.Length);return a;}
    private static int[] Ints(JsonElement e){byte[] b=Convert.FromBase64String(e.GetString()!);int[] a=new int[b.Length/4];Buffer.BlockCopy(b,0,a,0,b.Length);return a;}
    public override async void _Ready()
    {
        MapLoader? loader=null;
        try
        {
            byte[] config=Godot.FileAccess.GetFileAsBytes("res://configuration.json");
            var c=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(config,NewConfiguredWorldContract.Json)!;
            var row=c.Maps.Single(x=>x.ClientMapId==25);string dir=row.ResourceDirectory;
            byte[] candidate=Godot.FileAccess.GetFileAsBytes(dir+"/navigation.json.gz");
            string identity=NewConfiguredJsonInput.NavigationIdentity(candidate,true);
            using var map=JsonDocument.Parse(Godot.FileAccess.GetFileAsBytes(dir+"/map.json"));
            using var rendering=Jianxia2.Shared.NewMapBundleIdentityContract.ParseSidecar(Godot.FileAccess.GetFileAsBytes(dir+"/rendering.json.gz"));
            using var nav=Jianxia2.Shared.NewMapBundleIdentityContract.ParseSidecar(candidate);
            loader=new MapLoader();AddChild(loader);
            loader.LoadConfiguredWorldMap(dir+"/map.json",identity);loader.SetProcess(false);
            Check(loader.MapId==10025&&!loader.UsesExperimentalPointRoad,"actual_native_loader_returned_25");
            var textures=Field<Dictionary<string,Texture2D>>(loader,"_textures");
            Check(textures.Count==887&&textures.Values.All(x=>x is ImageTexture&&GodotObject.IsInstanceValid(x)),"887_actual_image_textures");
            foreach(var t in map.RootElement.GetProperty("textures").EnumerateObject())
            {var v=t.Value;CheckDimension(textures[t.Name],v);}
            Check(true,"887_texture_dimensions");
            var meshes=Field<List<ArrayMesh>>(loader,"_meshes");var materials=Field<List<Material>>(loader,"_materials");
            Check(meshes.Count==2322&&materials.Count==887&&materials.All(x=>x is ShaderMaterial),"actual_mesh_material_caches_2322_887");
            var draws=rendering.RootElement.GetProperty("draws");var sourceMeshes=rendering.RootElement.GetProperty("meshes");
            var instances=loader.GetChildren().OfType<MeshInstance3D>().ToArray();
            Check(instances.Length==6965&&loader.BatchCount==6965&&loader.LoadedTilemapBatchCount==1490,"6965_real_draw_instances");
            var validatedMeshes=new HashSet<ArrayMesh>();
            void Surface(ArrayMesh mesh,JsonElement md,JsonElement tint)
            {
                if(!meshes.Contains(mesh)||mesh.GetSurfaceCount()!=1||!materials.Contains(mesh.SurfaceGetMaterial(0)))throw new InvalidDataException("mesh_cache_membership");
                var shader=(ShaderMaterial)mesh.SurfaceGetMaterial(0);
                if(shader.Shader is null||shader.GetShaderParameter("source_texture").AsGodotObject()!=textures[md.GetProperty("texture").GetString()!]||shader.GetShaderParameter("source_tint").AsColor()!=new Color(tint[0].GetSingle(),tint[1].GetSingle(),tint[2].GetSingle(),tint[3].GetSingle()))throw new InvalidDataException("material_texture_tint_binding");
                if(!validatedMeshes.Add(mesh))return;
                var arrays=mesh.SurfaceGetArrays(0);var actual=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();var uv=arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array();var indices=arrays[(int)Mesh.ArrayType.Index].AsInt32Array();
                var v=Floats(md.GetProperty("vertices"));var u=Floats(md.GetProperty("uv"));
                if(actual.Length!=v.Length/3||uv.Length!=u.Length/2||!indices.SequenceEqual(Ints(md.GetProperty("indices"))))throw new InvalidDataException("surface_lengths_indices");
                for(int j=0;j<actual.Length;j++)if(actual[j]!=new Vector3(v[j*3],v[j*3+1],-v[j*3+2]))throw new InvalidDataException("surface_vertex");
                for(int j=0;j<uv.Length;j++)if(uv[j]!=new Vector2(u[j*2],u[j*2+1]))throw new InvalidDataException("surface_uv");
                if(md.TryGetProperty("colors",out var encoded)){var colors=arrays[(int)Mesh.ArrayType.Color].AsColorArray();var c=Floats(encoded);if(colors.Length!=c.Length/4)throw new InvalidDataException("surface_color_count");for(int j=0;j<colors.Length;j++)if(colors[j]!=new Color(c[j*4],c[j*4+1],c[j*4+2],c[j*4+3]))throw new InvalidDataException("surface_color");}
            }
            var sequences=((System.Collections.IEnumerable)typeof(MapLoader).GetField("_sourceAnimations",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(loader)!).Cast<object>().ToArray();
            object Value(object sequence,string field)=>sequence.GetType().GetField(field)!.GetValue(sequence)!;
            int index=0,animationIndex=0;
            foreach(var d in draws.EnumerateArray())
            {
                var instance=instances[index];if(instance.Name!="Source_"+d.GetProperty("id").GetInt64()+"_"+index)throw new InvalidDataException("draw_name");
                var md=sourceMeshes.GetProperty(d.GetProperty("mesh").GetString()!);var mesh=(ArrayMesh)instance.Mesh;
                var tint=d.GetProperty("color");Surface(mesh,md,tint);
                if(d.TryGetProperty("animation",out var animation))
                {
                    var seq=sequences[animationIndex++];var clip=rendering.RootElement.GetProperty("animations").GetProperty(animation.GetString()!);var frames=clip.GetProperty("frames").EnumerateArray().ToArray();var actualFrames=(ArrayMesh[])Value(seq,"Frames");
                    if(((MeshInstance3D)Value(seq,"Instance"))!=instance||actualFrames.Length!=frames.Length||!((float[])Value(seq,"Times")).SequenceEqual(frames.Select(x=>x.GetProperty("time").GetSingle()))||(float)Value(seq,"Duration")!=clip.GetProperty("duration").GetSingle()||(float)Value(seq,"Speed")!=clip.GetProperty("speed").GetSingle()||(bool)Value(seq,"Loop")!=clip.GetProperty("loop").GetBoolean())throw new InvalidDataException("animation_provenance");
                    for(int j=0;j<frames.Length;j++)Surface(actualFrames[j],sourceMeshes.GetProperty(frames[j].GetProperty("sprite").GetString()!),tint);
                }
                var m=d.GetProperty("matrix");var f=d.GetProperty("flip");float fx=f[0].GetInt32()==0?1:-1,fy=f[1].GetInt32()==0?1:-1;
                var basis=new Basis(new Vector3(m[0].GetSingle()*fx,m[4].GetSingle()*fx,-m[8].GetSingle()*fx),new Vector3(m[1].GetSingle()*fy,m[5].GetSingle()*fy,-m[9].GetSingle()*fy),new Vector3(-m[2].GetSingle(),-m[6].GetSingle(),m[10].GetSingle()));
                if(instance.Transform!=new Transform3D(basis,new Vector3(m[3].GetSingle(),m[7].GetSingle(),-m[11].GetSingle())))throw new InvalidDataException("draw_transform");
                index++;
            }
            Check(index==6965,"all_draw_surface_arrays_and_transforms");
            var body=loader.GetChildren().OfType<StaticBody3D>().Single();var shape=(ConcavePolygonShape3D)body.GetChildren().OfType<CollisionShape3D>().Single().Shape;
            Check(body.Name=="SourceNativeNavigationCollider"&&body.CollisionLayer==1&&body.CollisionMask==0&&shape.BackfaceCollision,"native_point_picking_collision_policy");
            var native=nav.RootElement.GetProperty("navigation");var vv=native.GetProperty("vertices");var ii=native.GetProperty("indices");var faces=shape.GetFaces();
            if(faces.Length!=9201||ii.GetArrayLength()!=9201)throw new InvalidDataException("3067_triangles");
            for(int j=0;j<9201;j++){int k=ii[j].GetInt32();if(faces[j]!=new Vector3(vv[k*2].GetSingle(),0,-vv[k*2+1].GetSingle()))throw new InvalidDataException("collision_face");}
            Check(true,"3067_exact_native_navigation_collision_triangles");
            Check(validatedMeshes.Count==2322&&animationIndex==160&&sequences.Length==160,"all_2322_mesh_arrays_and_160_animation_bindings");
            loader._Process(.125);
            foreach(var seq in sequences){var frames=(ArrayMesh[])Value(seq,"Frames");var times=(float[])Value(seq,"Times");double t=.125*(float)Value(seq,"Speed");float duration=(float)Value(seq,"Duration");if(duration>0)t=(bool)Value(seq,"Loop")?t%duration:Math.Min(t,duration);int frame=0;for(int j=1;j<times.Length&&times[j]<=t;j++)frame=j;if(((MeshInstance3D)Value(seq,"Instance")).Mesh!=frames[frame]||(int)Value(seq,"Current")!=frame)throw new InvalidDataException("animation_step");}
            Check(true,"production_animation_step_0125");
            var children=loader.GetChildren().Select(x=>x.GetInstanceId()).ToArray();
            void Reject(Action action,string exact){try{action();}catch(InvalidDataException e)when(e.Message==exact){if(!children.SequenceEqual(loader.GetChildren().Select(x=>x.GetInstanceId())))throw new InvalidDataException("precommit_mutated_owner");return;}throw new InvalidDataException("expected_gate_missing");}
            Reject(()=>loader.LoadConfiguredWorldMap(dir+"/map.json",new string('0',64)),"configured_world_navigation_identity_changed");Check(true,"wrong_identity_preserves_loaded_owner");
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Check(loader.GetChildren().OfType<SourceRenderOrder>().Count()==1&&instances.Select(x=>x.SortingOffset).Order().SequenceEqual(Enumerable.Range(0,6965).Select(x=>(float)(x*2048))),"real_sorter_unique_rank_coverage_after_frames");
            var retainedTextures=textures.Values.ToArray();var retainedMeshes=meshes.ToArray();var retainedMaterials=materials.ToArray();
            loader.UnloadMap();
            Check(loader.GetChildCount()==0&&loader.MapId==0&&!loader.UsesExperimentalPointRoad&&textures.Count==0&&meshes.Count==0&&materials.Count==0,"real_unload_clears_owner_and_caches");
            Check(retainedTextures.All(x=>!GodotObject.IsInstanceValid(x))&&retainedMeshes.All(x=>!GodotObject.IsInstanceValid(x))&&retainedMaterials.All(x=>!GodotObject.IsInstanceValid(x)),"disposed_native_resource_wrappers");
            Check(!GodotObject.IsInstanceValid(body),"native_collision_body_released");shape.Dispose();Check(!GodotObject.IsInstanceValid(shape),"observer_collision_shape_wrapper_disposed");
            loader.Free();loader=null;
            string reportPath=OS.GetEnvironment("MAP25_LOADER_REPORT");
            if(!System.IO.Path.IsPathRooted(reportPath)||System.IO.Path.GetFullPath(reportPath)!=reportPath)throw new InvalidDataException("explicit_report_path");
            using var output=Godot.FileAccess.Open(reportPath,Godot.FileAccess.ModeFlags.Write);
            if(output is null)throw new IOException("report_open");
            output.StoreString(JsonSerializer.Serialize(new{scope="FINITE_REAL_MAP25_NATIVE_LOADER_ONLY",checks,draws=6965,textures=887,meshes=2322,materials=887,triangles=3067,tilemapDraws=1490,animationInstances=160,catalog=false,serverNegotiation=false,playerEntry=false,gpuRendering=false}));
            if(output.GetError()!=Error.Ok)throw new IOException("report_write");
            GD.Print("PASS FINITE REAL MAP25 LOADER");GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
        finally{if(loader is not null&&GodotObject.IsInstanceValid(loader)){try{loader.UnloadMap();}finally{loader.Free();}}}
    }
    private static void CheckDimension(Texture2D texture,JsonElement source)
    {if(texture.GetWidth()!=source.GetProperty("width").GetInt32()||texture.GetHeight()!=source.GetProperty("height").GetInt32())throw new InvalidDataException("texture_dimensions");}
}
