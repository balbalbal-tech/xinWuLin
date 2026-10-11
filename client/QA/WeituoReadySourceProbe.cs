using Godot;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Weituo;

namespace Jianxia2.Client.QA;

// Independent native source preview. No ActorView, AdventureView, Host or Saved receipt.
public partial class WeituoReadySourceProbe:Node3D
{
    private readonly List<string> _checks=[];
    private void Check(bool yes,string name){if(!yes)throw new InvalidOperationException(name);_checks.Add(name);GD.Print("PASS WEITUO_NATIVE "+name);}
    public override async void _Ready()
    {
        CombatTestRuntimeProducer.Evidence? producer=null;string? error=null;bool passed=false;var cleanupErrors=new List<string>();var roots=new List<WeituoSourcePreview>();
        async Task Frames(int count=3){for(int i=0;i<count;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
        WeituoSourcePreview Preview(){var v=new WeituoSourcePreview{AutomaticAdvance=false};AddChild(v);roots.Add(v);return v;}
        Vector3 V(System.Numerics.Vector3 p)=>new(p.X,p.Y,p.Z);
        Quaternion Q(System.Numerics.Quaternion q)=>new(q.X,q.Y,q.Z,q.W);
        try
        {
            producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);
            var data=WeituoSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),WeituoSourceData.Root+"weituo-ready-source.json",default,1_500_000));
            var p=Preview();Check(p.Begin(1),"source_ready_begin_owner1");
            Check(p.BoundTrackCount==123&&TrainingAssets.IsExactLoadedAvatar(p.ModelForInspection!),"real1011_exact_source_all123tracks");
            Check(p.ActiveNodeCount==2&&p.ParticleVisible&&!p.AnimationFinished,"independent_owned_model_and_ready");
            var particle=p.ParticleForInspection!;var sourceMesh=particle.Mesh;
            Check(sourceMesh is ArrayMesh mesh&&mesh.GetSurfaceCount()==1&&mesh.SurfaceGetArrayLen(0)==48&&mesh.SurfaceGetArrayIndexLen(0)==117,"native_original48vertices117indices");
            using(var arr=sourceMesh!.SurfaceGetArrays(0))
            {
                Check(arr[(int)Mesh.ArrayType.Vertex].AsVector3Array().SequenceEqual(data.Vertices.Select(V)),"native_original_vertices_reflected");
                Check(arr[(int)Mesh.ArrayType.Index].AsInt32Array().SequenceEqual(data.Indices),"native_original_triangles_reversed");
                Check(arr[(int)Mesh.ArrayType.TexUV].AsVector2Array().SequenceEqual(data.Uvs.Select(v=>new Vector2(v.X,v.Y))),"native_original_uv_retained");
            }
            var material=p.MaterialForInspection!;var texture=(Texture2D)material.GetShaderParameter("original_texture").AsGodotObject();
            Check(texture.GetWidth()==64&&texture.GetHeight()==128,"native_original_texture64x128");
            using(var im=texture.GetImage())Check(im.HasMipmaps(),"new_godot_mip_chain_present");
            Check(material.Shader.Code==WeituoSourcePreview.ShaderCode&&material.Shader.Code.Contains("blend_mix,depth_draw_never")&&!material.Shader.Code.Contains("COLOR"),"source_alpha_blend_no_vertex_color_or_uv_animation");
            Check(particle.GlobalPosition.DistanceTo(p.ModelForInspection!.GlobalPosition+new Vector3(0,.1f,0))<.0001,"original_emitter_position");
            foreach(double time in new[]{0,.15,.6,.75})
            {
                Check(p.Advance(1,time-p.Age),"advance_source_time_"+time.ToString(System.Globalization.CultureInfo.InvariantCulture));
                foreach(var g in data.Tracks.GroupBy(t=>t.Path))
                {
                    var pose=p.ReadPose(g.Key)??throw new InvalidOperationException("missing_pose_"+g.Key);double sampleTime=Math.Min(time,.6);
                    var pos=V(WeituoSourceData.Reflect(g.Single(t=>t.Kind=="Position").Vector(sampleTime)));var scale=V(g.Single(t=>t.Kind=="Scale").Vector(sampleTime));var rot=Q(g.Single(t=>t.Kind=="Rotation").Rotation(sampleTime));
                    Check(pose.Position.DistanceTo(pos)<.0001&&pose.Scale.DistanceTo(scale)<.0001&&Math.Abs(pose.Rotation.Dot(rot))>.9999,"bound_pose_"+time.ToString(System.Globalization.CultureInfo.InvariantCulture)+"_"+g.Key);
                }
                if(time==.15)
                {
                    float size=(float)data.SizeCurve.Sample(.5);var basis=new Basis(Q(data.EmitterRotation))*new Basis(Vector3.Back,-1.25663715f)*Basis.Identity.Scaled(new Vector3(13,13,12)*size);
                    Check(particle.GlobalBasis.IsEqualApprox(basis),"original_negative_radians_per_second_rotation_at_half_life");
                    p.Position=new(2,0,3);p.Rotation=new(0,.8f,0);Check(p.Advance(1,0),"ready_follow_position_after_preview_moves");
                    Check(p.EffectForInspection!.GlobalBasis.IsEqualApprox(Basis.Identity)&&p.EffectForInspection.GlobalPosition.DistanceTo(p.ModelForInspection!.GlobalPosition)<.0001,"original_follow_self_no_world_rotation");
                }
                if(time==.6)Check(!p.ParticleVisible&&!p.AnimationFinished,"particle_dead_but_chant_not_finished_at_key_end");
                if(time==.75)Check(!p.AnimationFinished,"serialized_stop_keeps_tail_after_key_end");
            }
            Check(p.Advance(1,.25)&&p.AnimationFinished&&p.ActiveNodeCount==2,"source_stop1_releases_animation_only");
            Check(p.Advance(1,.5)&&!p.Active&&p.ActiveNodeCount==0,"source_root1point5_retires_owned_geometry");await Frames();
            Check(!GodotObject.IsInstanceValid(particle),"natural_retired_particle_freed");
            Check(!p.Begin(1)&&p.Begin(2),"highwater_survives_natural_end");var oldModel=p.ModelForInspection!;var oldParticle=p.ParticleForInspection!;
            Check(p.Begin(3)&&oldModel.IsQueuedForDeletion()&&oldParticle.Mesh is null,"new_begin_explicitly_retires_old_model_and_geometry");
            var current=p.ModelForInspection;
            Check(!p.Advance(2,.1)&&!p.Retire(2)&&ReferenceEquals(current,p.ModelForInspection)&&p.Active,"old_advance_retire_cannot_affect_new_owner");
            Check(p.Advance(3,.1)&&p.Retire(3)&&!p.Active&&p.ActiveNodeCount==0,"mid_animation_exact_owner_retire");
            Check(!p.Begin(3)&&p.Begin(4),"new_owner_after_explicit_retire");p.ModelForInspection!.QueueFree();
            Check(!p.Advance(4,0)&&!p.Active&&p.ActiveNodeCount==0,"queued_model_fail_closed");
            var other=Preview();Check(other.Begin(1),"different_preview_owns_independent_model_context");RemoveChild(other);
            Check(!other.Begin(2)&&!other.Advance(1,0)&&!other.Retire(1)&&other.ReadPose(data.Tracks[0].Path) is null,"detached_preview_permanently_closed");other.QueueFree();
            var free=Preview();Check(free.Begin(1),"free_preview_setup");free.QueueFree();await Frames();
            Check(!free.Begin(2)&&!free.Advance(1,.1)&&!free.Retire(1)&&free.ReadPose(data.Tracks[0].Path) is null,"freed_native_late_calls_do_not_read_native");
            passed=true;
        }
        catch(Exception e){error=e.ToString();}
        finally
        {
            foreach(var n in roots)if(GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion())n.QueueFree();
            try{await Frames();if(roots.Any(GodotObject.IsInstanceValid))cleanupErrors.Add("preview_root_not_freed");SourceModelLoader.Clear();}
            catch(Exception e){cleanupErrors.Add(e.ToString());}
            if(cleanupErrors.Count>0)passed=false;
            var result=new{passed,checks=_checks.Count,assertions=_checks,error,cleanupErrors,producer,scope="standalone_exact1011_action_and_ready_only",actualHost=false,receiptAdapter=false,actualPixels=false};
            string json=JsonSerializer.Serialize(result);string? path=System.Environment.GetEnvironmentVariable("JIANXIA_WEITUO_SOURCE_RESULT");if(!string.IsNullOrWhiteSpace(path))File.WriteAllText(path,json);
            GD.Print("WEITUO_NATIVE_RESULT "+json);if(!passed)GD.PushError(error??string.Join(";",cleanupErrors));GetTree().Quit(passed?0:1);
        }
    }
}
