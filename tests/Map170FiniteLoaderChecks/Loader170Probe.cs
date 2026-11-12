using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
public partial class Loader170Probe : Node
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
            var row=c.Maps.Single(x=>x.ClientMapId==170);string dir=row.ResourceDirectory;
            byte[] candidate=Godot.FileAccess.GetFileAsBytes(dir+"/NEW-navigation170.json");
            string identity=NewConfiguredJsonInput.NavigationIdentity(candidate,false);
            using var map=JsonDocument.Parse(Godot.FileAccess.GetFileAsBytes(dir+"/map.json"));
            using var rendering=Jianxia2.Shared.NewMapBundleIdentityContract.ParseSidecar(Godot.FileAccess.GetFileAsBytes(dir+"/rendering.json.gz"));
            using var nav=JsonDocument.Parse(candidate);
            loader=new MapLoader();AddChild(loader);
            loader.LoadConfiguredWorldRoadMap(row,c.Profile,c.UnityRevision,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,identity);
            Check(loader.MapId==10170&&loader.UsesExperimentalPointRoad,"actual_loader_returned_170");
            var textures=Field<Dictionary<string,Texture2D>>(loader,"_textures");
            Check(textures.Count==112&&textures.Values.All(x=>x is ImageTexture&&GodotObject.IsInstanceValid(x)),"112_actual_image_textures");
            foreach(var t in map.RootElement.GetProperty("textures").EnumerateObject())
            {var v=t.Value;CheckDimension(textures[t.Name],v);}
            Check(true,"112_texture_dimensions");
            var meshes=Field<List<ArrayMesh>>(loader,"_meshes");var materials=Field<List<Material>>(loader,"_materials");
            Check(meshes.Count==130&&materials.Count==112&&materials.All(x=>x is ShaderMaterial),"actual_mesh_material_caches_130_112");
            var draws=rendering.RootElement.GetProperty("draws");var sourceMeshes=rendering.RootElement.GetProperty("meshes");
            var instances=loader.GetChildren().OfType<MeshInstance3D>().ToArray();
            Check(instances.Length==9332&&loader.BatchCount==9332&&loader.LoadedTilemapBatchCount==0,"9332_real_draw_instances");
            int index=0;
            foreach(var d in draws.EnumerateArray())
            {
                var instance=instances[index];if(instance.Name!="Source_"+d.GetProperty("id").GetInt64()+"_"+index)throw new InvalidDataException("draw_name");
                var md=sourceMeshes.GetProperty(d.GetProperty("mesh").GetString()!);var mesh=(ArrayMesh)instance.Mesh;
                if(!meshes.Contains(mesh)||mesh.GetSurfaceCount()!=1||!materials.Contains(mesh.SurfaceGetMaterial(0)))throw new InvalidDataException("mesh_cache_membership");
                var shader=(ShaderMaterial)mesh.SurfaceGetMaterial(0);var tint=d.GetProperty("color");
                if(shader.Shader is null||shader.GetShaderParameter("source_texture").AsGodotObject()!=textures[md.GetProperty("texture").GetString()!]||shader.GetShaderParameter("source_tint").AsColor()!=new Color(tint[0].GetSingle(),tint[1].GetSingle(),tint[2].GetSingle(),tint[3].GetSingle()))throw new InvalidDataException("material_texture_tint_binding");
                var arrays=mesh.SurfaceGetArrays(0);var actual=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();var uv=arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array();var indices=arrays[(int)Mesh.ArrayType.Index].AsInt32Array();
                var v=Floats(md.GetProperty("vertices"));var u=Floats(md.GetProperty("uv"));
                if(actual.Length!=v.Length/3||uv.Length!=u.Length/2||!indices.SequenceEqual(Ints(md.GetProperty("indices"))))throw new InvalidDataException("surface_lengths_indices");
                for(int j=0;j<actual.Length;j++)if(actual[j]!=new Vector3(v[j*3],v[j*3+1],-v[j*3+2]))throw new InvalidDataException("surface_vertex");
                for(int j=0;j<uv.Length;j++)if(uv[j]!=new Vector2(u[j*2],u[j*2+1]))throw new InvalidDataException("surface_uv");
                var m=d.GetProperty("matrix");var f=d.GetProperty("flip");float fx=f[0].GetInt32()==0?1:-1,fy=f[1].GetInt32()==0?1:-1;
                var basis=new Basis(new Vector3(m[0].GetSingle()*fx,m[4].GetSingle()*fx,-m[8].GetSingle()*fx),new Vector3(m[1].GetSingle()*fy,m[5].GetSingle()*fy,-m[9].GetSingle()*fy),new Vector3(-m[2].GetSingle(),-m[6].GetSingle(),m[10].GetSingle()));
                if(instance.Transform!=new Transform3D(basis,new Vector3(m[3].GetSingle(),m[7].GetSingle(),-m[11].GetSingle())))throw new InvalidDataException("draw_transform");
                index++;
            }
            Check(index==9332,"all_draw_surface_arrays_and_transforms");
            var body=loader.GetChildren().OfType<StaticBody3D>().Single();var shape=(ConcavePolygonShape3D)body.GetChildren().OfType<CollisionShape3D>().Single().Shape;
            Check(body.Name=="NEW_source_road_OriginalRoadPointPickingSurface"&&body.CollisionLayer==1&&body.CollisionMask==0&&shape.BackfaceCollision,"real_point_picking_collision_policy");
            var geometry=nav.RootElement.GetProperty("geometry");var vv=geometry.GetProperty("verticesUnityXYZ");var ii=geometry.GetProperty("triangleIndices");var faces=shape.GetFaces();
            if(faces.Length!=957||ii.GetArrayLength()!=957)throw new InvalidDataException("319_triangles");
            for(int j=0;j<957;j++){int k=ii[j].GetInt32();if(faces[j]!=new Vector3((float)vv[k*3].GetDouble(),(float)vv[k*3+1].GetDouble(),-(float)vv[k*3+2].GetDouble()))throw new InvalidDataException("collision_face");}
            Check(true,"319_exact_reflected_collision_triangles");
            var children=loader.GetChildren().Select(x=>x.GetInstanceId()).ToArray();
            void Reject(Action action,string exact){try{action();}catch(InvalidDataException e)when(e.Message==exact){if(!children.SequenceEqual(loader.GetChildren().Select(x=>x.GetInstanceId())))throw new InvalidDataException("precommit_mutated_owner");return;}throw new InvalidDataException("expected_gate_missing");}
            Reject(()=>loader.LoadConfiguredWorldRoadMap(row,c.Profile,c.UnityRevision,NewConfiguredWorldNavigationUse.NativeOnly,identity),"configured_world_navigation_NEW170_pending_root_render_and_server_client_engine_acceptance");Check(true,"native_only_preserves_loaded_owner");
            Reject(()=>loader.LoadConfiguredWorldRoadMap(row,c.Profile,c.UnityRevision,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,new string('0',64)),"configured_world_navigation_identity_changed");Check(true,"wrong_identity_preserves_loaded_owner");
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Check(loader.GetChildren().OfType<SourceRenderOrder>().Count()==1&&instances.Select(x=>x.SortingOffset).Order().SequenceEqual(Enumerable.Range(0,9332).Select(x=>(float)(x*2048))),"real_sorter_offsets_after_frames");
            var retainedTextures=textures.Values.ToArray();var retainedMeshes=meshes.ToArray();var retainedMaterials=materials.ToArray();
            loader.UnloadMap();
            Check(loader.GetChildCount()==0&&loader.MapId==0&&!loader.UsesExperimentalPointRoad&&textures.Count==0&&meshes.Count==0&&materials.Count==0,"real_unload_clears_owner_and_caches");
            Check(retainedTextures.All(x=>!GodotObject.IsInstanceValid(x))&&retainedMeshes.All(x=>!GodotObject.IsInstanceValid(x))&&retainedMaterials.All(x=>!GodotObject.IsInstanceValid(x)),"disposed_native_resource_wrappers");
            loader.Free();loader=null;
            string reportPath=OS.GetEnvironment("MAP170_LOADER_REPORT");
            if(!System.IO.Path.IsPathRooted(reportPath)||System.IO.Path.GetFullPath(reportPath)!=reportPath)throw new InvalidDataException("explicit_report_path");
            using var output=Godot.FileAccess.Open(reportPath,Godot.FileAccess.ModeFlags.Write);
            if(output is null)throw new IOException("report_open");
            output.StoreString(JsonSerializer.Serialize(new{scope="FINITE_REAL_MAP170_LOADER_ONLY",checks,draws=9332,textures=112,meshes=130,materials=112,triangles=319,catalog=false,map168=false,serverNegotiation=false,playerEntry=false,gpuRendering=false}));
            if(output.GetError()!=Error.Ok)throw new IOException("report_write");
            GD.Print("PASS FINITE REAL MAP170 LOADER");GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError(e.ToString());GetTree().Quit(1);}
        finally{if(loader is not null&&GodotObject.IsInstanceValid(loader)){loader.UnloadMap();loader.Free();}}
    }
    private static void CheckDimension(Texture2D texture,JsonElement source)
    {if(texture.GetWidth()!=source.GetProperty("width").GetInt32()||texture.GetHeight()!=source.GetProperty("height").GetInt32())throw new InvalidDataException("texture_dimensions");}
}
