using Godot;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.SkillVisual.Wenshu;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;

namespace Jianxia2.Client.QA;

// Isolated native storage regression for the two original source meshes.
// Then a standalone forced impact exercises the same four-layer witness predicate.
// Synthetic presentation only: no combat receipt or Host is involved.
public partial class WenshuNormalStorageProbe : Node
{
    private readonly List<string> _checks=[];
    private void Check(bool value,string label)
    {if(!value)throw new InvalidOperationException(label);_checks.Add(label);GD.Print("PASS WENSHU_NORMAL_R2 "+label);}
    private static ushort[] Packed(Vector3 source)
    {
        var oct=source.OctahedronEncode();
        return [(ushort)Math.Clamp(oct.X*65535f,0f,65535f),(ushort)Math.Clamp(oct.Y*65535f,0f,65535f)];
    }
    private static uint[] Bits(Vector3 value)=>[BitConverter.SingleToUInt32Bits(value.X),BitConverter.SingleToUInt32Bits(value.Y),BitConverter.SingleToUInt32Bits(value.Z)];
    public override async void _Ready()
    {
        CombatTestRuntimeProducer.Evidence? producer=null;
        bool passed=false;string? error=null;string output="",godotVersion="";
        var cleanupErrors=new List<string>();var owned=new List<ArrayMesh>();var meshEvidence=new List<object>();
        var roots=new List<Node>();Dictionary<string,object?>? fourLayerEvidence=null;
        try
        {
            producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);
            output=OS.GetEnvironment("JIANXIA_WENSHU_NORMAL_R2_OUTPUT");
            if(string.IsNullOrWhiteSpace(output))throw new InvalidDataException("explicit_output_required");
            Directory.CreateDirectory(output);
            var version=Engine.GetVersionInfo();godotVersion=version["string"].AsString();
            Check(version["major"].AsInt32()==4&&version["minor"].AsInt32()==6&&version["patch"].AsInt32()==3&&version["status"].AsString()=="stable","runtime_godot_4_6_3");
            var data=WenshuSourceData.Load();
            Check(data.Meshes.Select(m=>(m.Vertices.Length,m.Indices.Length)).SequenceEqual(new[]{(24,36),(66,66)}),"exact_original_two_meshes_24_36_and66_66");
            var factory=typeof(WenshuMeshImpact).GetMethod("CreateMesh",BindingFlags.Static|BindingFlags.NonPublic);
            Check(factory is not null&&factory.ReturnType==typeof(ArrayMesh),"actual_production_mesh_factory_declared");
            foreach(var source in data.Meshes)
            {
                var mesh=factory!.Invoke(null,[source]) as ArrayMesh??throw new InvalidDataException("production_factory_arraymesh_required");
                owned.Add(mesh);
                string name=source.Name;
                Check(mesh.GetSurfaceCount()==1&&mesh.SurfaceGetArrayLen(0)==source.Vertices.Length&&mesh.SurfaceGetArrayIndexLen(0)==source.Indices.Length&&
                    (mesh.SurfaceGetFormat(0)&Mesh.ArrayFormat.FlagCompressAttributes)==0,name+"_original_native_shape_and_uncompressed_flags");
                Check(WenshuLiveWitness.SourceArraysMatch(mesh,source,out bool normalsExact)&&normalsExact,name+"_same_witness_exact_runtime_arrays");
                using var arrays=mesh.SurfaceGetArrays(0);
                var normals=arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();
                Check(normals.Length==source.Normals.Length&&normals.Zip(source.Normals).All(x=>x.First!=x.Second)&&
                    !WenshuLiveWitness.NormalsMatch(source.Normals,source.Normals),name+"_every_original_float_normal_rejected_by_old_gate");
                bool alteredRejected=true;
                for(int n=0;n<normals.Length;n++)
                {
                    var q=Packed(source.Normals[n]);q[0]^=1;
                    var altered=(Vector3[])normals.Clone();
                    altered[n]=Vector3.OctahedronDecode(new Vector2((float)(q[0]/65535.0),(float)(q[1]/65535.0)));
                    alteredRejected&=altered[n]!=normals[n]&&!WenshuLiveWitness.NormalsMatch(altered,source.Normals);
                }
                Check(alteredRejected,name+"_each_single_uint16_bit_mutation_rejected");
                var vertices=(Vector3[])source.Vertices.Clone();vertices[0]+=Vector3.Right;
                Check(!WenshuLiveWitness.SourceArraysMatch(mesh,source with{Vertices=vertices},out bool keepNormalsV)&&keepNormalsV,name+"_changed_source_vertex_rejected");
                var uv=(Vector2[])source.Uvs.Clone();uv[0]+=Vector2.One;
                Check(!WenshuLiveWitness.SourceArraysMatch(mesh,source with{Uvs=uv},out bool keepNormalsU)&&keepNormalsU,name+"_changed_source_uv_rejected");
                var indices=(int[])source.Indices.Clone();indices[0]=(indices[0]+1)%source.Vertices.Length;
                Check(!WenshuLiveWitness.SourceArraysMatch(mesh,source with{Indices=indices},out bool keepNormalsI)&&keepNormalsI,name+"_changed_source_index_rejected");
                Check(!WenshuLiveWitness.NormalsMatch(normals[..^1],source.Normals),name+"_missing_runtime_normal_rejected");
                Check(WenshuLiveWitness.SourceArraysMatch(mesh,source,out bool stillExact)&&stillExact,name+"_negative_checks_did_not_mutate_native_mesh");
                meshEvidence.Add(new{name=source.Name,guid=source.Guid,vertices=mesh.SurfaceGetArrayLen(0),indices=mesh.SurfaceGetArrayIndexLen(0),
                    normalStorage="godot_4_6_3_octahedral_uint16_pair",sourceNormalBits=source.Normals.Select(Bits).ToArray(),
                    expectedStoredUint16=source.Normals.Select(Packed).ToArray(),actualReadbackNormalBits=normals.Select(Bits).ToArray()});
            }
            for(int i=1;i<data.Layers.Count;i++)
            {
                var source=data.Meshes.Single(x=>x.Guid==data.Layers[i].MeshGuid);int index=data.Meshes.ToList().IndexOf(source);
                Check(WenshuLiveWitness.SourceArraysMatch(owned[index],source,out bool normal)&&normal,"original_layer"+i+"_uses_verified_native_mesh");
            }
            var order=new SourceRenderOrder();AddChild(order);roots.Add(order);
            ActorView Actor(uint id,string path,Vector3 position)
            {
                var actor=new ActorView();AddChild(actor);roots.Add(actor);
                actor.Initialize(id,"",path,Colors.White,true);actor.UpdateState(position,false,false,true);
                actor.ProcessMode=ProcessModeEnum.Disabled;return actor;
            }
            var caster=Actor(100,TrainingAssets.Model,new(-.6f,0,0));var rabbit=Actor(910001,NoviceHuntingAssets.Model,Vector3.Zero);
            var module=new WenshuUnityVisuals{AutomaticAdvance=false};AddChild(module);roots.Add(module);
            Check(module.Begin(1,caster,rabbit)&&module.AnimationForInspection is{BoundTrackCount:123}&&
                caster.ModelPath==TrainingAssets.Model&&rabbit.ModelPath==NoviceHuntingAssets.Model,"forced_hit_original1011_10025_and123_tracks");
            Check(module.ShowImpact(1)&&module.Advance(1,.06)&&module.ImpactForInspection is{AllocatedParticleCount:4,VisibleCount:4},"forced_hit_four_real_allocated_visible_layers");
            var impact=module.ImpactForInspection!;
            Check(ReferenceEquals(impact.GetParent(),rabbit.ResolveSourceSocket(WenshuSourceData.HitSocket)),"forced_hit_exact_original_hit1_socket");
            fourLayerEvidence=WenshuLiveWitness.ImpactAssets(impact,data);
            Check(fourLayerEvidence["layers"] is object[] actualLayers&&actualLayers.Length==4,"same_witness_actual_four_layer_asset_gate");
            var rows=(object[])fourLayerEvidence["layers"]!;
            Check(rows.Cast<Dictionary<string,object?>>().All(x=>Equals(x["sourceArraysExact"],true)&&Equals(x["sourceNormalsRuntimeExact"],true)&&
                Equals(x["normalStorage"],"godot_4_6_3_octahedral_uint16_pair")&&Equals(x["materialShaderUvTintExact"],true)),"four_layer_exact_normal_material_policy_evidence");
            passed=true;
        }
        catch(Exception e){error=e.ToString();}
        finally
        {
            try
            {
                foreach(var root in roots)if(GodotObject.IsInstanceValid(root)&&!root.IsQueuedForDeletion())root.QueueFree();
                foreach(var mesh in owned)if(GodotObject.IsInstanceValid(mesh))mesh.Dispose();
                for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                Check(owned.All(m=>!GodotObject.IsInstanceValid(m)),"all_probe_owned_native_meshes_disposed");
                Check(roots.All(n=>!GodotObject.IsInstanceValid(n)),"forced_hit_all_owned_native_roots_retired");
            }
            catch(Exception e){passed=false;cleanupErrors.Add(e.ToString());error??="cleanup:"+e;}
            string Json()=>JsonSerializer.Serialize(new{passed,error,cleanupErrors,checks=_checks.Count,assertions=_checks,producer,godotVersion,meshEvidence,fourLayerEvidence,
                scope="two-original-meshes-and-standalone-forced-four-layer-impact-through-live-witness-storage-predicate",realHost=false,syntheticReceipt=false,standaloneForcedImpact=true,actorsSpawned=true,pixelsReviewed=false,
                profileExpectedSha256=WenshuSourceData.ProfileSha256},new JsonSerializerOptions{WriteIndented=true});
            string json=Json();
            try{if(output.Length>0)File.WriteAllText(Path.Combine(output,"result.json"),json);}
            catch(Exception e){passed=false;error??="result_write:"+e;json=Json();}
            GD.Print(json);if(!passed)GD.Print("FAIL WENSHU_NORMAL_R2 "+error);GetTree().Quit(passed?0:1);
        }
    }
}
