using Godot;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Weituo;

namespace Jianxia2.Client.QA;

// Independent original38 ready + hit preview. No ActorView/receipt/Host or manual time
// advancement in the separate natural-lifetime fixture. Native observations are reported
// only after execution; source contracts/goldens are not runtime evidence.
public partial class WeituoHitSourceProbe:Node3D
{
    private const string NormalStorage="godot_4_6_3_octahedral_uint16_pair";
    private static readonly (string Name,int Bytes,string Hash)[] SourceAssets=[
        ("player_unity_1011.gltf",736301,"e0dec5a0695dc062b7aa2fabd16154519b7e15440a197f1a5195589d8568f2aa"),
        ("player_unity_1011.bin",1460480,"3d57ea19a3288ce744286461160d80d743d0f563b20b6056abcbfe0ddbda2fa9"),
        ("textures/af1faf2ca7b9174e.png",8323,"af1faf2ca7b9174e12fd3896a54183c7ed37289f5f623836c561d8c053088dce"),
        ("textures/4f4ab5e83064641f.png",10499,"4f4ab5e83064641f9331fbc3f3cdd4cb09c289c167ad70cf478f9432cd0d211d"),
        ("textures/4b84bbe1fba37b93.png",34050,"4b84bbe1fba37b93ca8c5fe6ad1d3e21e3068fc6f93cbce751403efed45ed93e"),
        ("textures/3ed8a31e4e6956c4.png",23511,"3ed8a31e4e6956c44690e59a690a60ca938e06ddf952d86504f75daec44f5e95"),
        ("monster_10025.gltf",195959,"36a4fb4549ffee5ca39a829c7b0b1de9e350b861a91230113dbe9ee714eb9f13"),
        ("monster_10025.bin",297392,"d11412d293de69666a503e9b932bc18f448ca0512252c25573b7c3901c5efd04"),
        ("textures/9e62509d28bf11aa.png",16624,"9e62509d28bf11aa3139b82a0aee405b12a26f3cdcea9a4ffb6cd8bca5ac821b"),
    ];
    private readonly List<object> _resourceEvidence=[];
    private readonly List<string> _checks=[];
    private readonly List<object> _normals=[];
    private readonly List<object> _frames=[];
    private void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);_checks.Add(label);GD.Print("PASS WEITUO_HIT_NATIVE "+label);}
    private static Vector3 V(System.Numerics.Vector3 v)=>new(v.X,v.Y,v.Z);
    private static Quaternion Q(System.Numerics.Quaternion q)=>new(q.X,q.Y,q.Z,q.W);
    private static ushort[] PackedNormal(Vector3 source)
    {
        var oct=source.OctahedronEncode();return [(ushort)Math.Clamp(oct.X*65535f,0f,65535f),(ushort)Math.Clamp(oct.Y*65535f,0f,65535f)];
    }
    private static Vector3 DecodeNormal(ushort[] pair)=>Vector3.OctahedronDecode(new((float)(pair[0]/65535.0),(float)(pair[1]/65535.0)));
    private static Vector3 StoredNormal(Vector3 source)=>DecodeNormal(PackedNormal(source));
    private static int[] Bits(Vector3 vector)=>[BitConverter.SingleToInt32Bits(vector.X),BitConverter.SingleToInt32Bits(vector.Y),BitConverter.SingleToInt32Bits(vector.Z)];
    private static bool RuntimeNormalsExact(Vector3[] actual,Vector3[] source)=>actual.Length==source.Length&&actual.Select(Bits).Zip(source.Select(v=>Bits(StoredNormal(v))),(a,b)=>a.SequenceEqual(b)).All(x=>x);
    private void MeshEvidence(ArrayMesh mesh,string name,Vector3[] vertices,Vector3[] normals,Vector2[] uvs,int[] indices)
    {
        Check(mesh.GetSurfaceCount()==1&&mesh.SurfaceGetArrayLen(0)==vertices.Length&&mesh.SurfaceGetArrayIndexLen(0)==indices.Length,name+"_native_original_counts");
        Check((mesh.SurfaceGetFormat(0)&Mesh.ArrayFormat.FlagCompressAttributes)==0,name+"_uncompressed_vertex_uv_storage");
        using var arrays=mesh.SurfaceGetArrays(0);
        var actual=arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();
        Check(arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array().SequenceEqual(vertices),name+"_source_vertices_exact");
        Check(arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array().SequenceEqual(uvs),name+"_source_uv_exact");
        Check(arrays[(int)Mesh.ArrayType.Index].AsInt32Array().SequenceEqual(indices),name+"_source_indices_exact");
        Check(RuntimeNormalsExact(actual,normals),name+"_official_octahedral_runtime_bits_exact");
        Check(!actual.SequenceEqual(normals)&&!RuntimeNormalsExact(normals,normals),name+"_unquantized_source_normal_rejected");
        bool mutationsRejected=true;
        for(int i=0;i<actual.Length;i++)
        {
            var pair=PackedNormal(normals[i]);var mutated=actual.ToArray();var changedPair=pair.ToArray();changedPair[0]^=1;mutated[i]=DecodeNormal(changedPair);
            if(Bits(mutated[i]).SequenceEqual(Bits(actual[i]))) {changedPair=pair.ToArray();changedPair[1]^=1;mutated[i]=DecodeNormal(changedPair);}
            mutationsRejected&=!Bits(mutated[i]).SequenceEqual(Bits(actual[i]))&&!RuntimeNormalsExact(mutated,normals);
            _normals.Add(new{mesh=name,index=i,sourceNormal=new[]{normals[i].X,normals[i].Y,normals[i].Z},packedOctUint16=pair,sourceBits=Bits(normals[i]),actualBits=Bits(actual[i]),expectedBits=Bits(StoredNormal(normals[i])),mutatedBits=Bits(mutated[i])});
        }
        Check(mutationsRejected,name+"_each_normal_one_packed_bit_mutation_rejected");
    }
    public override async void _Ready()
    {
        CombatTestRuntimeProducer.Evidence? producer=null;string? error=null;bool passed=false;var cleanupErrors=new List<string>();var roots=new List<Node3D>();Dictionary<string,object?>? natural=null;string godotVersion="";
        async Task Frames(int n=3){for(int i=0;i<n;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
        WeituoHitPreview Hit(bool automatic=false){var p=new WeituoHitPreview{AutomaticAdvance=automatic};AddChild(p);roots.Add(p);return p;}
        WeituoSourcePreview Ready(bool automatic=false){var p=new WeituoSourcePreview{AutomaticAdvance=automatic};AddChild(p);roots.Add(p);return p;}
        try
        {
            producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);
            Check(producer is not null,"actual_producer_captured_before_preview");
            var version=Engine.GetVersionInfo();godotVersion=version["string"].AsString();
            Check(version["major"].AsInt32()==4&&version["minor"].AsInt32()==6&&version["patch"].AsInt32()==3&&version["status"].AsString()=="stable","official_godot463_normal_storage_version");
            string project=ProjectSettings.GlobalizePath("res://");
            byte[] profile=AssetFile.Read(project,WeituoHitSourceData.Root+"weituo-hit-source.json",default,1_500_000);
            var data=WeituoHitSourceData.Parse(profile);
            Check(data.Layers.Count==8&&data.Layers.Count(l=>l.Clock.Capacity==1)==7&&data.Layers[0].Clock.Capacity==0,"eight_source_systems_seven_visible_cap1");
            Check(data.Layers.Skip(1).Select(l=>l.StartSize).SequenceEqual(new[]{new System.Numerics.Vector3(.55f),new System.Numerics.Vector3(.55f),new System.Numerics.Vector3(.55f),new System.Numerics.Vector3(.52f),new System.Numerics.Vector3(1.63f,1.63f,2.6f),new System.Numerics.Vector3(.52f),new System.Numerics.Vector3(1.63f,1.63f,2.6f)}),"source_size3d_gate_ignores_disabled_serialized_yz");
            Check(WeituoHitSourceData.HitSocket=="$hit/0"&&WeituoHitSourceData.EffectName=="sfx_sl_skr3008_hit","original38_hit_literal_socket0_identity");
            var corrupt=profile.ToArray();corrupt[corrupt.Length/2]^=1;bool rejected=false;try{WeituoHitSourceData.Parse(corrupt);}catch(InvalidDataException){rejected=true;}
            Check(rejected,"source_profile_one_byte_tamper_rejected");
            var readyData=WeituoSourceData.Parse(AssetFile.Read(project,WeituoSourceData.Root+"weituo-ready-source.json",default,1_500_000));
            foreach(var asset in SourceAssets)
            {
                var bytes=AssetFile.Read(project,"assets/characters/"+asset.Name,default,1_500_000);
                var actualHash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
                Check(bytes.Length==asset.Bytes&&actualHash==asset.Hash,"native_source_asset_"+asset.Name);
                _resourceEvidence.Add(new{path="assets/characters/"+asset.Name,bytes=bytes.Length,sha256=actualHash});
            }
            var ready=Ready();Check(ready.Begin(1)&&ready.BoundTrackCount==123,"ready_original1011_all123_tracks_bound");
            Check(TrainingAssets.IsExactLoadedAvatar(ready.ModelForInspection!),"ready_original1011_loader_identity");
            Check(ready.ParticleForInspection!.Mesh is ArrayMesh,"ready_actual_arraymesh_type");
            MeshEvidence((ArrayMesh)ready.ParticleForInspection!.Mesh!,"ready48",readyData.Vertices.Select(V).ToArray(),readyData.Normals.Select(V).ToArray(),readyData.Uvs.Select(x=>new Vector2(x.X,x.Y)).ToArray(),readyData.Indices.ToArray());
            Check(ready.Retire(1)&&!ready.Active,"ready_manual_asset_fixture_retired");await Frames();
            var hit=Hit();Check(hit.Begin(1,20261011),"hit_begin_explicit_preview_seed");
            Check(SourceModelLoader.HasExactLoadedSource(hit.ModelForInspection!,NoviceHuntingAssets.Model,NoviceHuntingAssets.Files),"hit_owned_real10025_loader_identity");
            var socket=hit.SocketForInspection!;
            Check(socket.Name=="0"&&socket.GetParent()?.Name=="$hit"&&socket.Position==new Vector3(0,.0076f,-.0255f)&&socket.GlobalBasis.IsEqualApprox(Basis.Identity),"hit_original_socket0_transform_not_socket1");
            Check(hit.EffectForInspection!.GetParent()==socket&&hit.EffectForInspection.Position==Vector3.Zero&&hit.EffectForInspection.GlobalBasis.IsEqualApprox(Basis.Identity),"hit_effect_at_source_socket_with_reset_world_rotation");
            var displays=hit.DisplaysForInspection.OrderBy(x=>x.Layer).ToArray();
            Check(hit.ActiveNodeCount==2&&hit.AllocatedParticleCount==7&&hit.VisibleCount==3&&displays.Select(d=>d.Layer).SequenceEqual(Enumerable.Range(1,7)),"hit_seven_instances_only_three_immediate_bursts");
            foreach(var source in data.Meshes)
            {
                var layer=data.Layers.Select((l,i)=>(l,i)).First(x=>x.l.MeshGuid==source.Guid).i;
                var mesh=displays.Single(d=>d.Layer==layer).Node.Mesh;
                Check(mesh is ArrayMesh,"hit_"+source.Name+"_actual_arraymesh_type");
                MeshEvidence((ArrayMesh)mesh!,"hit_"+source.Name,source.Vertices.Select(V).ToArray(),source.Normals.Select(V).ToArray(),source.Uvs.Select(x=>new Vector2(x.X,x.Y)).ToArray(),source.Indices);
            }
            Check(_normals.Count==154,"all154_original_normals_observed_on_four_native_meshes");
            foreach(var d in displays)
            {
                var l=data.Layers[d.Layer];var material=data.Materials.Single(m=>m.Guid==l.MaterialGuid);var texSource=data.Textures.Single(t=>t.Guid==material.TextureGuid);
                var texture=(Texture2D)d.Material.GetShaderParameter("original_texture").AsGodotObject();
                byte[] png=AssetFile.Read(project,WeituoHitSourceData.Root+texSource.Name,default,1_500_000);
                Check(Convert.ToHexString(SHA256.HashData(png)).ToLowerInvariant()==texSource.Sha256&&png.Length==texSource.Bytes&&texture.GetWidth()==texSource.Width&&texture.GetHeight()==texSource.Height,"layer_"+d.Layer+"_original_texture_guid_bytes_dimensions");
                using(var image=texture.GetImage())Check(image.HasMipmaps(),"layer_"+d.Layer+"_explicit_new_mipmap_chain");
                Check(d.Material.GetShaderParameter("original_texture_st").AsVector4()==new Vector4(material.UvScale.X,material.UvScale.Y,material.UvOffset.X,material.UvOffset.Y)&&d.Material.GetShaderParameter("original_tint").AsColor()==new Color(material.Tint.X,material.Tint.Y,material.Tint.Z,material.Tint.W),"layer_"+d.Layer+"_source_uv_transform_and_tint");
                Check(d.Node.MaterialOverride==d.Material&&d.Node.Mesh!.GetSurfaceCount()==1&&d.Material.Shader.Code==WeituoHitPreview.ShaderCode&&!d.Material.Shader.Code.Contains("COLOR"),"layer_"+d.Layer+"_one_particle_material_no_disabled_trail_pass");
            }
            // Independent fixed source-time oracle. These are source-derived expected
            // scheduled ordinals, not copied from the production timeline's output.
            double[] times=[0,.05,.075,.1,.15,.25,.3,19.0/60,.35,.45,.6,.65,1.499];
            int[][] ordinals=[[-1,0,0,0,-1,-1,-1,-1],[-1,0,0,0,0,0,0,0],[-1,0,0,0,0,0,0,0],[-1,-1,-1,-1,0,0,0,0],[-1,-1,-1,-1,3,3,0,0],[-1,-1,-1,-1,6,6,0,0],[-1,-1,-1,-1,6,6,0,-1],[-1,-1,-1,-1,6,6,0,8],[-1,-1,-1,-1,-1,-1,9,8],[-1,-1,-1,-1,-1,-1,9,8],[-1,-1,-1,-1,-1,-1,9,-1],[-1,-1,-1,-1,-1,-1,-1,-1],[-1,-1,-1,-1,-1,-1,-1,-1]];
            for(int i=0;i<times.Length;i++)
            {
                Check(hit.Advance(1,times[i]-hit.Age),"source_sample_"+i+"_advance");
                var samples=hit.Samples.ToArray();
                Check(samples.Select(s=>s.Visible?s.BirthOrdinal:-1).SequenceEqual(ordinals[i])&&hit.VisibleCount==ordinals[i].Count(x=>x>=0)&&displays.All(d=>d.Node.Visible==samples[d.Layer].Visible),"source_sample_"+i+"_visible_and_scheduled_birth_oracle");
                bool transforms=true;
                foreach(var d in displays.Where(d=>samples[d.Layer].Visible))
                {
                    var l=data.Layers[d.Layer];var s=samples[d.Layer];var emitter=(Node3D)d.Node.GetParent();
                    float size=(float)l.Size!.Sample(s.ParticleAge/l.Clock.Lifetime);
                    var rot=Q(WeituoHitSourceData.ReflectQ(WeituoHitSourceData.EulerZxy(s.RotationRadians)));
                    var shape=new Basis(Q(l.ShapeRotation))*(V(WeituoHitSourceData.Reflect(s.ShapePosition))*V(l.ShapeScale))+V(l.ShapePosition);
                    var expected=new Transform3D(emitter.GlobalBasis.Orthonormalized()*new Basis(rot)*Basis.Identity.Scaled(V(l.Scale*l.StartSize)*size),emitter.ToGlobal(shape));
                    transforms&=d.Node.GlobalTransform.IsEqualApprox(expected)&&d.Node.GlobalTransform.IsFinite();
                }
                Check(transforms,"source_sample_"+i+"_source_size_and_new_rotation_shape_transform");
                _frames.Add(new{phase="manual_source_sample",index=i,age=hit.Age,visible=hit.VisibleCount,samples=samples.Select(s=>new{s.Layer,s.Visible,s.BirthOrdinal,s.BirthTime,s.ParticleAge,shape=new[]{s.ShapePosition.X,s.ShapePosition.Y,s.ShapePosition.Z},rotation=new[]{s.RotationRadians.X,s.RotationRadians.Y,s.RotationRadians.Z}}).ToArray()});
            }
            var initialModel=hit.ModelForInspection!;var initialParticles=displays.Select(d=>d.Node).ToArray();
            Check(hit.Advance(1,1.5-hit.Age)&&hit.Age==1.5&&hit.Finished&&!hit.Active&&hit.ActiveNodeCount==0,"hit_manual_root1point5_clears_all_owned_nodes");await Frames();
            Check(!GodotObject.IsInstanceValid(initialModel)&&initialParticles.All(n=>!GodotObject.IsInstanceValid(n)),"hit_manual_root_retired_native_nodes_freed");
            Check(!hit.Begin(1,1)&&hit.Begin(2,1),"hit_highwater_survives_natural_end");var old=hit.ModelForInspection!;var oldParts=hit.DisplaysForInspection.Select(d=>d.Node).ToArray();
            Check(hit.Begin(3,2)&&old.IsQueuedForDeletion()&&oldParts.All(n=>n.Mesh is null&&!n.Visible),"hit_new_owner_retires_old_geometry_before_begin");
            var current=hit.ModelForInspection;
            Check(!hit.Advance(2,.1)&&!hit.Retire(2)&&ReferenceEquals(current,hit.ModelForInspection)&&hit.Active,"hit_stale_owner_cannot_advance_or_retire_new_owner");
            Check(!hit.Advance(3,double.NaN)&&!hit.Advance(3,-1)&&!hit.Advance(3,60.1)&&hit.Age==0&&hit.Active,"hit_invalid_delta_preserves_current_preview");
            Check(hit.Retire(3)&&!hit.Active&&hit.ActiveNodeCount==0,"hit_exact_owner_manual_retire");
            Check(hit.Begin(4,3),"hit_queued_model_fixture_begin");hit.ModelForInspection!.QueueFree();
            Check(!hit.Advance(4,0)&&!hit.Active&&hit.ActiveNodeCount==0,"hit_queued_model_fail_closed");
            Check(!hit.Begin(4,4)&&hit.Begin(5,4),"hit_failed_context_does_not_reset_highwater");hit.SocketForInspection!.QueueFree();
            Check(!hit.Advance(5,0)&&!hit.Active,"hit_queued_socket_fail_closed");
            Check(hit.Begin(6,5),"hit_effect_reparent_fixture_begin");var movedEffect=hit.EffectForInspection!;movedEffect.Reparent(this);
            Check(!hit.Advance(6,0)&&!hit.Active&&movedEffect.IsQueuedForDeletion(),"hit_foreign_effect_parent_retires_owned_context");
            var detached=Hit();Check(detached.Begin(1,6),"hit_detached_fixture_begin");RemoveChild(detached);
            Check(!detached.Begin(2,7)&&!detached.Advance(1,.1)&&!detached.Retire(1)&&detached.ActiveNodeCount==0,"hit_detached_preview_terminal_guard");detached.QueueFree();
            var freed=Hit();Check(freed.Begin(1,8),"hit_freed_fixture_begin");freed.QueueFree();await Frames();
            Check(!freed.Begin(2,9)&&!freed.Advance(1,.1)&&!freed.Retire(1)&&freed.ActiveNodeCount==0,"hit_freed_native_late_calls_read_only_managed_guards");

            // Real _Process clock fixture. Never call Advance/Retire/Stop on these two roots.
            await Frames(); // Do not charge earlier synchronous asset/negative fixtures to the new process clock.
            var naturalReady=Ready(true);var naturalHit=Hit(true);ulong createdFrame=Engine.GetProcessFrames(),createdWall=Time.GetTicksUsec();
            Check(naturalReady.Begin(101)&&naturalHit.Begin(101,20261011),"natural_ready_and_hit_begin_without_manual_advance");
            var naturalReadyModel=naturalReady.ModelForInspection!;var naturalHitModel=naturalHit.ModelForInspection!;
            var naturalReadyParticle=naturalReady.ParticleForInspection!;var naturalHitParticles=naturalHit.DisplaysForInspection.Select(d=>d.Node).ToArray();
            Check(naturalReady.BoundTrackCount==123&&naturalReady.ActiveNodeCount==2&&naturalHit.ActiveNodeCount==2,"natural_exact123_and_two_independent_owned_models");
            var naturalSamples=new List<object>();double? chantFinishedAge=null;ulong? chantFinishedFrame=null;int maxVisible=naturalHit.VisibleCount;var births=new HashSet<string>();
            natural=new Dictionary<string,object?>{{"createdFrame",createdFrame},{"createdWall",createdWall},{"initializedFrame",Engine.GetProcessFrames()},{"initializedWall",Time.GetTicksUsec()},
                {"readyModelInstanceId",naturalReadyModel.GetInstanceId()},{"hitModelInstanceId",naturalHitModel.GetInstanceId()},{"hitSocketInstanceId",naturalHit.SocketForInspection!.GetInstanceId()},
                {"samples",naturalSamples},{"manualAdvance",false},{"hardRealtimeBound",false},{"observationComplete",false}};
            while(naturalReady.Active||naturalHit.Active)
            {
                if(Time.GetTicksUsec()-createdWall>8_000_000)throw new InvalidOperationException("natural_process_lifetime_watchdog8s");
                await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                if(chantFinishedAge is null&&naturalReady.AnimationFinished){chantFinishedAge=naturalReady.Age;chantFinishedFrame=Engine.GetProcessFrames();}
                maxVisible=Math.Max(maxVisible,naturalHit.VisibleCount);
                foreach(var s in naturalHit.Samples.Where(s=>s.Visible))births.Add(s.Layer+":"+s.BirthOrdinal);
                if(naturalSamples.Count>=4096)throw new InvalidOperationException("natural_observation_frame_bound4096");
                naturalSamples.Add(new{frame=Engine.GetProcessFrames(),wallTicks=Time.GetTicksUsec(),readyAge=naturalReady.Age,hitAge=naturalHit.Age,chantFinished=naturalReady.AnimationFinished,readyActive=naturalReady.Active,hitActive=naturalHit.Active,readyVisible=naturalReady.ParticleVisible,hitVisible=naturalHit.VisibleCount,hitBirths=naturalHit.Samples.Where(s=>s.Visible).Select(s=>new{s.Layer,s.BirthOrdinal,s.ParticleAge}).ToArray()});
            }
            natural["chantFinishedAge"]=chantFinishedAge;natural["chantFinishedFrame"]=chantFinishedFrame;natural["maxVisible"]=maxVisible;natural["births"]=births.Order().ToArray();
            natural["observedEndFrame"]=Engine.GetProcessFrames();natural["observedEndWall"]=Time.GetTicksUsec();
            Check(chantFinishedAge is >=1 and <1.5&&chantFinishedFrame>createdFrame,"natural_process_observed_stop1_before_root1point5");
            Check(naturalReady.Age==1.5&&naturalHit.Age==1.5&&naturalReady.AnimationFinished&&naturalHit.Finished,"natural_process_reached_both_original_root_endpoints");
            Check(naturalReady.ActiveNodeCount==0&&naturalHit.ActiveNodeCount==0&&naturalHit.AllocatedParticleCount==0,"natural_process_cleared_both_owned_contexts");
            Check(maxVisible>=4&&births.Any(x=>int.Parse(x.Split(':')[1])>0),"natural_process_observed_delayed_particles_and_rate_rebirth");
            await Frames();
            Check(!GodotObject.IsInstanceValid(naturalReadyModel)&&!GodotObject.IsInstanceValid(naturalHitModel)&&!GodotObject.IsInstanceValid(naturalReadyParticle)&&naturalHitParticles.All(n=>!GodotObject.IsInstanceValid(n)),"natural_process_all_model_and_particle_nodes_freed");
            natural["observationComplete"]=true;natural["releasedFrame"]=Engine.GetProcessFrames();natural["releasedWall"]=Time.GetTicksUsec();
            passed=true;
        }
        catch(Exception e){error=e.ToString();}
        finally
        {
            var previewDiagnostics=roots.Select(root=>root is WeituoHitPreview h?h.Diagnostic:root is WeituoSourcePreview r?r.Diagnostic:"unknown_preview").ToArray();
            foreach(var root in roots)if(GodotObject.IsInstanceValid(root)&&!root.IsQueuedForDeletion())root.QueueFree();
            try{await Frames();if(roots.Any(GodotObject.IsInstanceValid))cleanupErrors.Add("owned_preview_root_not_freed");SourceModelLoader.Clear();}catch(Exception e){cleanupErrors.Add(e.ToString());}
            if(cleanupErrors.Count>0)passed=false;
            var result=new{passed,checks=_checks.Count,assertions=_checks,error,cleanupErrors,producer,godotVersion,normalStorage=NormalStorage,sourceReadyProfile=WeituoSourceData.ProfileSha256,sourceHitProfile=WeituoHitSourceData.ProfileSha256,sourceAssets=_resourceEvidence,normalRows=_normals,sourceFrames=_frames,natural,previewDiagnostics,scope="standalone38_original_action_ready_hit_NEW_shape_rotation_clock",actualHost=false,receiptAdapter=false,goResolved=false,actualPixels=false};
            string json=JsonSerializer.Serialize(result);string? path=System.Environment.GetEnvironmentVariable("JIANXIA_WEITUO_HIT_RESULT");if(!string.IsNullOrWhiteSpace(path))File.WriteAllText(path,json);
            GD.Print("WEITUO_HIT_NATIVE_RESULT "+json);if(!passed)GD.PushError(error??string.Join(";",cleanupErrors));GetTree().Quit(passed?0:1);
        }
    }
}
