using Godot;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual.Blade;
using NVector = System.Numerics.Vector3;

namespace Jianxia2.Client.QA;

// Synthetic endpoint fixture. No model, equipment, map, cast or Host is fabricated.
public partial class SourceBladeTrailProbe : Node3D
{
    private readonly List<string> _checks=[];
    private void Check(bool value,string label)
    { if(!value) throw new InvalidOperationException(label); _checks.Add(label); GD.Print("PASS BLADE_NATIVE "+label); }
    public override async void _Ready()
    {
        bool passed=false; string? error=null; CombatTestRuntimeProducer.Evidence? producer=null;
        SourceBladeTrailMesh? trail=null; Node3D? parent=null;
        var cleanupErrors=new List<string>();
        try
        {
            producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);
            parent=new Node3D { Position=new(31,17,-8),Scale=new(2,3,4) }; AddChild(parent);
            trail=new SourceBladeTrailMesh(); parent.AddChild(trail);
            Check(trail.Begin(1,new NVector(0,0,1),new NVector(0,2,1)),"native_original_strip_begins");
            var mesh=trail.MeshForInspection!;
            Check(mesh.GetSurfaceCount()==1 && mesh.SurfaceGetArrayLen(0)==90 && mesh.SurfaceGetArrayIndexLen(0)==348,"native_exact_90_348");
            Check(trail.DisplayForInspection!.TopLevel && trail.DisplayForInspection.GlobalTransform==Transform3D.Identity,"world_vertices_ignore_transformed_parent");
            using(var arrays=mesh.SurfaceGetArrays(0))
            {
                Vector3[] vertices=arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                int[] indices=arrays[(int)Mesh.ArrayType.Index].AsInt32Array();
                Check(vertices.Length==90 && vertices[0].IsEqualApprox(new Vector3(0,2,-1)) &&
                    vertices[1].IsEqualApprox(new Vector3(0,1,-1)) && vertices[2].IsEqualApprox(new Vector3(0,0,-1)),"native_unity_world_z_reflection");
                Check(indices.AsSpan().SequenceEqual(trail.Geometry.Indices),"native_original_index_order");
            }
            var material=trail.MaterialForInspection!;
            var texture=(Texture2D)material.GetShaderParameter("original_texture").AsGodotObject();
            Check(texture.GetWidth()==64 && texture.GetHeight()==64,"native_exact_original_png_dimensions");
            using(var image=texture.GetImage()) Check(image.HasMipmaps(),"native_importer_mipmaps_created");
            Check(material.Shader.Code==SourceBladeTrailMesh.ShaderCode && material.Shader.Code.Contains("blend_mix,depth_draw_never") &&
                material.Shader.Code.Contains("cull_disabled"),"native_source_alpha_blend_no_depth_write_double_sided_policy");
            for(int i=1;i<=20;i++) Check(trail.Advance(1,.02f,new NVector(i*.1f,0,1),new NVector(i*.1f,2,1)),"native_curve_step_"+i);
            Check(trail.Geometry.SnapshotCount==15 && trail.Geometry.RecordedSamples==20,"native_bounded_history");
            Check(trail.Begin(2,new NVector(5,0,1),new NVector(5,2,1)),"native_new_owner_resets_old_geometry");
            Check(!trail.Retire(1) && !trail.Advance(1,1,new NVector(),new NVector()) && !trail.StopSmoothly(1,.1f),"native_stale_callbacks_noop");
            Check(trail.Active && trail.Geometry.Owner==2 && trail.Age==0 && trail.Geometry.SnapshotCount==2,"native_new_owner_undisturbed");
            Check(trail.Advance(2,.75f,new NVector(5,0,1),new NVector(5,2,1)) && trail.Active,"native_before_original_root_lifetime");
            Check(trail.Advance(2,.75f,new NVector(5,0,1),new NVector(5,2,1)) && !trail.Active && mesh.GetSurfaceCount()==0,"native_original_1_5_caller_clock_retirement");
            Check(!trail.Begin(2,NVector.Zero,NVector.UnitY),"native_retired_owner_not_replayed");
            Check(trail.Begin(3,NVector.Zero,NVector.UnitY,.9),"native_verified_descriptor_can_shorten_lifetime");
            Check(!trail.Begin(4,NVector.Zero,NVector.UnitY,1.6) && trail.Geometry.Owner==3,"native_descriptor_cannot_extend_root_lifetime");
            Check(trail.StopSmoothly(3,.5f) && trail.Advance(3,.5f,NVector.Zero,NVector.UnitY) && trail.Active && trail.Geometry.Fade==0,"native_zero_fade_source_boundary");
            Check(trail.Advance(3,.001f,NVector.Zero,NVector.UnitY) && !trail.Active,"native_negative_fade_retires");
            Check(trail.Begin(4,NVector.Zero,NVector.UnitY),"native_active_before_queue_free");
            trail.QueueFree();
            Check(!trail.Begin(5,NVector.Zero,NVector.UnitY) && !trail.Advance(4,0,NVector.Zero,NVector.UnitY),"native_queued_root_fails_closed");
            for(int i=0;i<3;i++) await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            Check(!GodotObject.IsInstanceValid(trail) && !trail.Begin(5,NVector.Zero,NVector.UnitY) &&
                !trail.Advance(4,0,NVector.Zero,NVector.UnitY) && !trail.Retire(4) && !trail.StopSmoothly(4,.1f),"native_freed_root_callbacks_safe");
            Check(!GodotObject.IsInstanceValid(mesh),"native_owned_mesh_disposed_on_exit");
            parent.QueueFree();
            for(int i=0;i<3;i++) await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            passed=true;
        }
        catch(Exception ex) { error=ex.ToString(); }
        finally
        {
            // Retire both owned roots on every path, including pre-Begin failures.
            // Keep the original failure; cleanup diagnostics must never replace it.
            try
            {
                if(trail is not null && GodotObject.IsInstanceValid(trail) && !trail.IsQueuedForDeletion()) trail.QueueFree();
                if(parent is not null && GodotObject.IsInstanceValid(parent) && !parent.IsQueuedForDeletion()) parent.QueueFree();
                for(int i=0;i<3;i++) await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
                Check(trail is null || !GodotObject.IsInstanceValid(trail),"fixture_trail_native_retired_before_result");
                Check(parent is null || !GodotObject.IsInstanceValid(parent),"fixture_parent_native_retired_before_result");
            }
            catch(Exception cleanup)
            { passed=false; cleanupErrors.Add(cleanup.ToString()); error ??= "fixture_cleanup: "+cleanup; }
            string json=JsonSerializer.Serialize(new {passed,error,cleanupErrors,checks=_checks.Count,assertions=_checks,producer,
                scope="synthetic-endpoints-original-geometry-material-policy-native-lifecycle",realHost=false,actorOrEquipmentVerified=false,
                originalAnimationVerified=false,screenRenderedPixels=false,unityMipParity=false,clock="caller-supplied-delta"},new JsonSerializerOptions{WriteIndented=true});
            string output=System.Environment.GetEnvironmentVariable("JIANXIA_BLADE_TRAIL_QA_OUTPUT") ?? "";
            if(output.Length>0) { Directory.CreateDirectory(output); File.WriteAllText(Path.Combine(output,"result.json"),json); }
            GD.Print(json);
            if(!passed) GD.Print("FAIL BLADE_NATIVE "+error);
            GetTree().Quit(passed?0:1);
        }
    }
}
