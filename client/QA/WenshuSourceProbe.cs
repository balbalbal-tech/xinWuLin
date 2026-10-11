using Godot;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Wenshu;

namespace Jianxia2.Client.QA;

// Real source models; standalone synthetic presentation tokens, never a CombatTest receipt.
public partial class WenshuSourceProbe:Node3D
{
    private readonly List<string> _checks=[];
    private void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);_checks.Add(name);GD.Print("PASS WENSHU_NATIVE "+name);}
    public override async void _Ready()
    {
        CombatTestRuntimeProducer.Evidence? producer=null;bool passed=false;string? error=null;
        var cleanupErrors=new List<string>();var roots=new List<Node>();var samples=new List<object>();
        async Task Frames(int n=3){for(int i=0;i<n;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
        ActorView Actor(uint id,string model,Vector3 position,Node? parent=null)
        {var a=new ActorView();(parent??this).AddChild(a);roots.Add(a);a.Initialize(id,"",model,Colors.White,true);a.UpdateState(position,false,false,true);a.ProcessMode=ProcessModeEnum.Disabled;return a;}
        WenshuUnityVisuals Visuals(Node? parent=null){var v=new WenshuUnityVisuals{AutomaticAdvance=false};(parent??this).AddChild(v);roots.Add(v);return v;}
        try
        {
            producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);
            TrainingAssets.Verify(ProjectSettings.GlobalizePath("res://"),default);NoviceHuntingAssets.Verify(ProjectSettings.GlobalizePath("res://"),default);
            var sorter=new SourceRenderOrder();AddChild(sorter);roots.Add(sorter);
            var data=WenshuSourceData.Load();
            Check(data.Tracks.Count==123&&data.Tracks.Select(t=>t.Path).Distinct().Count()==41,"exact_original123_tracks_41_paths");
            Check(WenshuSourceData.KeyExtent==.43333337&&WenshuSourceData.SerializedClipStopTime==1,"source_key_extent_distinct_from_serialized_stop");
            Check(data.Layers.Count==5&&data.Layers[0].Capacity==0&&data.Layers.Skip(1).All(l=>l.Capacity==1),"zero_root_plus_four_capacity_one_layers");
            Check(data.Meshes.Select(m=>(m.Vertices.Length,m.Indices.Length)).SequenceEqual(new[]{(24,36),(66,66)}),"exact_two_source_meshes");
            var caster=Actor(100,TrainingAssets.Model,new(-.6f,0,0));var rabbit=Actor(910001,NoviceHuntingAssets.Model,Vector3.Zero);var visual=Visuals();
            Check(visual.Begin(1,caster,rabbit),"standalone_owner1_original_chant");var animation=visual.AnimationForInspection!;
            Check(animation.BoundTrackCount==123&&caster.CurrentClip==WenshuSourceData.ClipName,"real1011_all_tracks_bound");
            caster.UpdateState(caster.Position,false,false,true);caster._Process(.01);
            Check(caster.CurrentClip==WenshuSourceData.ClipName,"existing_actor_update_preserves_new_exact_animation_hold");
            foreach(double time in new[]{0,.2,.4})
            {
                animation.Advance(time-animation.Age);
                foreach(var g in data.Tracks.GroupBy(t=>t.Path))
                {
                    var pose=animation.ReadBoundPose(g.Key)!;var pos=g.Single(t=>t.Kind=="Position");var rot=g.Single(t=>t.Kind=="Rotation");var scale=g.Single(t=>t.Kind=="Scale");
                    Check(pose is not null&&pose.Position.DistanceTo(WenshuSourceData.Reflect(pos.Vector(time)))<.0001f&&Math.Abs(pose.Rotation.Dot(rot.Rotation(time)))>.99999f&&pose.Scale.DistanceTo(scale.Vector(time))<.0001f,"native_original_pose_"+time.ToString("R",System.Globalization.CultureInfo.InvariantCulture)+"_"+g.Key);
                }
                samples.Add(new{kind="animation",time,tracks=animation.BoundTrackCount});
            }
            bool TailPoseMatches()=>data.Tracks.GroupBy(t=>t.Path).All(g=>
            {
                var pose=animation.ReadBoundPose(g.Key);return pose is not null&&
                    pose.Position.DistanceTo(WenshuSourceData.Reflect(g.Single(t=>t.Kind=="Position").Vector(WenshuSourceData.KeyExtent)))<.0001f&&
                    Math.Abs(pose.Rotation.Dot(g.Single(t=>t.Kind=="Rotation").Rotation(WenshuSourceData.KeyExtent)))>.99999f&&
                    pose.Scale.DistanceTo(g.Single(t=>t.Kind=="Scale").Vector(WenshuSourceData.KeyExtent))<.0001f;
            });
            animation.Advance(.04);Check(!animation.Finished&&caster.CurrentClip==WenshuSourceData.ClipName&&TailPoseMatches(),"after_last_key_all123_channels_hold_final_pose");
            animation.Advance(.31);Check(!animation.Finished&&TailPoseMatches(),"point75_keeps_original_final_pose_without_early_idle");
            animation.Advance(.249999);Check(!animation.Finished&&caster.CurrentClip==WenshuSourceData.ClipName,"before_serialized_stop_time_still_owned");
            animation.Advance(.000002);Check(animation.Finished&&caster.CurrentClip=="idle","new_serialized_stop_one_second_endpoint_returns_idle");await Frames();
            Check(visual.ShowImpact(1)&&visual.ImpactCount==1,"explicit_once_only_standalone_impact");var impact=visual.ImpactForInspection!;
            Check(!visual.ShowImpact(1)&&visual.ImpactCount==1,"duplicate_impact_not_replayed");
            Check(impact.GetParent()==rabbit.ResolveSourceSocket("$hit/1")&&impact.Position==Vector3.Zero&&impact.GlobalBasis.IsEqualApprox(Basis.Identity),"raw_original_hit1_no_borrowed_offset");
            Check(impact.AllocatedParticleCount==4&&impact.VisibleCount==0,"four_allocated_mesh_particles_before_delay");
            var displays=impact.DisplaysForInspection.ToArray();var materials=impact.MaterialsForInspection.ToArray();
            Check(displays.Length==4&&materials.Length==4&&displays.All(m=>m.TopLevel),"one_main_material_pass_per_layer_no_trail_duplicate");
            for(int i=0;i<4;i++)
            {
                var layer=data.Layers[i+1];var sourceMesh=data.Meshes.Single(m=>m.Guid==layer.MeshGuid);var originalMaterial=data.Materials.Single(m=>m.Guid==layer.MaterialGuid);
                Check(displays[i].Mesh is ArrayMesh nativeMesh&&nativeMesh.GetSurfaceCount()==1&&nativeMesh.SurfaceGetArrayLen(0)==sourceMesh.Vertices.Length&&nativeMesh.SurfaceGetArrayIndexLen(0)==sourceMesh.Indices.Length,"native_source_mesh_counts_"+i);
                using(var arr=displays[i].Mesh.SurfaceGetArrays(0))
                {Check(arr[(int)Mesh.ArrayType.TexUV].AsVector2Array().SequenceEqual(sourceMesh.Uvs),"original_negative_v_uv_retained_"+i);}
                var st=materials[i].GetShaderParameter("original_texture_st").AsVector4();
                Check(st==new Vector4(originalMaterial.UvScale.X,originalMaterial.UvScale.Y,0,0),"source_material_transform_tex_"+i);
                Check(materials[i].GetShaderParameter("original_tint").AsColor()==Colors.White,"original_or_shader_default_white_tint_"+i);
                var texture=(Texture2D)materials[i].GetShaderParameter("original_texture").AsGodotObject();
                Check(texture.GetWidth()==(i%2==0?512:32)&&texture.GetHeight()==(i%2==0?512:32),"actual_source_texture_size_"+i);
                using(var im=texture.GetImage())Check(im.HasMipmaps(),"new_mip_chain_present_"+i);
                Check(materials[i].Shader.Code==WenshuMeshImpact.ShaderCode&&materials[i].Shader.Code.Contains("blend_mix,depth_draw_never")&&materials[i].Shader.Code.Contains("UV*original_texture_st.xy"),"actual_shader_blend_and_material_uv_policy_"+i);
            }
            foreach(var row in new (double Time,int Count)[]{(.049999,0),(.05,4),(.15,4),(.35,2),(.6,1),(.65,0),(.7,0)})
            {
                Check(impact.Advance(1,row.Time-impact.Age)&&impact.VisibleCount==row.Count,"declared_schedule_visible_"+row.Time.ToString("R",System.Globalization.CultureInfo.InvariantCulture));
                Check(impact.Samples.All(s=>!s.Visible||s.ParticleAge>=0&&s.ShapePosition.Length()<=.0600001f),"source_lifetime_and_declared_shape_bounds_"+row.Time.ToString("R",System.Globalization.CultureInfo.InvariantCulture));
                samples.Add(new{kind="impact",time=row.Time,visible=impact.VisibleCount,policy=WenshuParticleTimeline.Policy,births=impact.Samples.Select(s=>new{s.Layer,s.Visible,s.BirthOrdinal,s.BirthTime,s.ParticleAge}).ToArray()});
            }
            Check(!impact.Finished&&impact.Advance(1,.8)&&impact.Finished,"original_one_point5_root_retirement");await Frames();
            Check(!GodotObject.IsInstanceValid(impact)&&!impact.Advance(1,0)&&!impact.Retire(1),"freed_impact_callbacks_fail_closed");
            Check(materials.All(m=>!GodotObject.IsInstanceValid(m)),"owned_materials_released");
            Check(visual.Begin(2,caster,rabbit),"owner2_begins");var old=visual.AnimationForInspection!;
            Check(visual.Begin(3,caster,rabbit),"new_owner3_retires_owner2");var current=visual.AnimationForInspection!;
            old.Stop();old.Advance(.1);
            Check(!visual.Retire(2)&&!visual.Advance(2,.1)&&!visual.ShowImpact(2)&&caster.CurrentClip==WenshuSourceData.ClipName&&!current.Finished,"old_callbacks_cannot_restore_idle_over_new_cast");
            caster.ReconcileActiveSkillLife(true);visual.Advance(3,.01);
            Check(current.Finished&&caster.Dead&&caster.CurrentClip=="death","caster_canonical_death_retires_sampler_without_idle");
            Check(!visual.ShowImpact(3),"dead_caster_cannot_start_late_impact");caster.ReconcileActiveSkillLife(false);
            Check(visual.Begin(4,caster,rabbit)&&visual.ShowImpact(4),"owner4_for_target_death");var deathImpact=visual.ImpactForInspection!;
            rabbit.PlayActiveSkillReaction("death");visual.Advance(4,.06);
            Check(rabbit.Dead&&!deathImpact.Finished&&deathImpact.VisibleCount==4,"target_death_keeps_original_current_root_effect");
            var slot=rabbit.ResolveSourceSocket("$hit/1")!;var position=slot.Position;slot.Position+=Vector3.Right;visual.Advance(4,.01);
            Check(deathImpact.Finished&&deathImpact.Diagnostic.StartsWith("retired:"),"mutated_target_anchor_retires_effect");slot.Position=position;rabbit.ReconcileActiveSkillLife(false);
            Check(visual.Begin(5,caster,rabbit)&&visual.ShowImpact(5),"owner5_for_target_generation_exit");var retiredAnimation=visual.AnimationForInspection!;var retiredImpact=visual.ImpactForInspection!;
            rabbit.QueueFree();visual.Advance(5,0);
            Check(!visual.Active&&retiredAnimation.Finished&&retiredImpact.Finished,"queued_target_generation_cancels_both_presentations");await Frames();
            Check(!GodotObject.IsInstanceValid(rabbit)&&!visual.ShowImpact(5),"freed_target_cannot_replay");
            var nextTarget=Actor(910001,NoviceHuntingAssets.Model,Vector3.Zero);
            Check(!visual.Begin(5,caster,nextTarget)&&visual.Begin(6,caster,nextTarget),"same_entity_new_instance_requires_new_owner");
            visual.QueueFree();await Frames();
            Check(!GodotObject.IsInstanceValid(visual)&&!visual.Begin(7,caster,nextTarget)&&!visual.Advance(6,0)&&!visual.Retire(6),"freed_controller_methods_fail_closed");
            Check(caster.CurrentClip=="idle","controller_teardown_releases_only_own_animation");
            var other=Visuals();Check(other.Begin(7,caster,nextTarget),"wenshu_before_existing35");var before35=other.AnimationForInspection!;
            var luohan=new LuohanSourceAnimation{AutomaticAdvance=false};caster.AddChild(luohan);
            Check(luohan.Initialize(caster,LuohanSourceData.Load()),"existing35_original_sampler_begins_after39");
            before35.Advance(.1);before35.Stop();
            Check(caster.CurrentClip==LuohanSourceData.ClipName&&!luohan.Finished,"old39_retirement_cannot_restore_idle_over35");
            Check(other.Begin(8,caster,nextTarget)&&luohan.Finished,"new39_retires_existing35_exact_sampler");
            var before36=other.AnimationForInspection!;var jiaye=new JiayeSourceAnimation{AutomaticAdvance=false};caster.AddChild(jiaye);
            Check(jiaye.Initialize(caster,JiayeSourceData.Load()),"existing36_original_sampler_begins_after39");before36.Advance(.1);before36.Stop();
            Check(caster.CurrentClip==JiayeSourceData.ClipName&&!jiaye.Finished,"old39_retirement_cannot_restore_idle_over36");
            Check(other.Begin(9,caster,nextTarget)&&jiaye.Finished,"new39_retires_existing36_exact_sampler");
            Check(other.Retire(9)&&caster.CurrentClip=="idle","final_standalone_owner_retires_to_idle");
            // Synthetic view roots exercise actual Node exit; no live map/receipt integration is claimed.
            var oldView=new Node3D{Name="SyntheticRetiredView"};AddChild(oldView);roots.Add(oldView);
            var oldActor=Actor(200,TrainingAssets.Model,Vector3.Zero,oldView);var oldTarget=Actor(910002,NoviceHuntingAssets.Model,Vector3.Zero,oldView);var oldController=Visuals(oldView);
            Check(oldController.Begin(1,oldActor,oldTarget)&&oldController.ShowImpact(1),"old_view_has_real_actor_and_effect");
            var orphanedSampler=oldController.AnimationForInspection!;var orphanedImpact=oldController.ImpactForInspection!;
            oldView.QueueFree();await Frames();
            Check(!GodotObject.IsInstanceValid(oldView)&&!GodotObject.IsInstanceValid(oldActor)&&!GodotObject.IsInstanceValid(oldTarget)&&!GodotObject.IsInstanceValid(oldController),"old_view_tree_retires_all_native_owner_instances");
            Check(orphanedSampler.Finished&&orphanedImpact.Finished,"old_view_exit_retires_sampler_and_effect");
            var newView=new Node3D{Name="SyntheticNewView"};AddChild(newView);roots.Add(newView);
            var newActor=Actor(200,TrainingAssets.Model,Vector3.Zero,newView);var newTarget=Actor(910002,NoviceHuntingAssets.Model,Vector3.Zero,newView);var newController=Visuals(newView);
            Check(newController.Begin(1,newActor,newTarget),"new_view_same_entity_ids_have_new_native_generation");
            orphanedSampler.Stop();orphanedSampler.Advance(.2);orphanedImpact.Retire(1);orphanedImpact.Advance(1,.2);
            Check(newActor.CurrentClip==WenshuSourceData.ClipName&&!newController.AnimationForInspection!.Finished,"retired_view_callbacks_cannot_restore_idle_over_new_view_cast");
            var newClip=newController.AnimationForInspection!;newActor.ReconcileActiveSkillLife(true);newController.Advance(1,.01);orphanedSampler.Stop();
            Check(newClip.Finished&&newActor.Dead&&newActor.CurrentClip=="death","retired_view_old_stop_cannot_override_new_generation_death");
            newView.QueueFree();await Frames();
            Check(!GodotObject.IsInstanceValid(newView)&&!GodotObject.IsInstanceValid(newActor)&&!GodotObject.IsInstanceValid(newTarget),"new_view_final_tree_cleanup");
            IEnumerable<Node> Descendants(Node n){yield return n;foreach(Node child in n.GetChildren())foreach(var d in Descendants(child))yield return d;}
            var damagedActor=Actor(300,TrainingAssets.Model,Vector3.Zero);var damagedTarget=Actor(910003,NoviceHuntingAssets.Model,Vector3.Zero);var damagedController=Visuals();
            Check(damagedController.Begin(1,damagedActor,damagedTarget),"child_rig_retirement_setup");var damagedSampler=damagedController.AnimationForInspection!;
            var nativePlayer=Descendants(damagedActor).OfType<AnimationPlayer>().Single();nativePlayer.QueueFree();await Frames();
            Check(!GodotObject.IsInstanceValid(nativePlayer)&&GodotObject.IsInstanceValid(damagedActor),"native_animation_player_freed_before_actor");
            damagedSampler.Advance(.1);damagedSampler.Stop();
            Check(damagedSampler.Finished,"sampler_retires_without_reading_freed_native_animation_player");
            Check(!damagedController.Begin(2,damagedActor,damagedTarget),"new_owner_cannot_bind_retired_native_rig");passed=true;
        }
        catch(Exception e){error=e.ToString();}
        finally
        {
            try
            {
                foreach(var n in roots)if(GodotObject.IsInstanceValid(n)&&!n.IsQueuedForDeletion())n.QueueFree();
                await Frames();Check(roots.All(n=>!GodotObject.IsInstanceValid(n)),"fixture_owned_roots_retired_before_result");
            }
            catch(Exception e){passed=false;cleanupErrors.Add(e.ToString());error??="fixture_cleanup:"+e;}
            var json=JsonSerializer.Serialize(new{passed,error,cleanupErrors,checks=_checks.Count,assertions=_checks,producer,samples,
                scope="standalone-real1011-and10025-original-source39-assets-with-declared-compatibility",realHost=false,receiptAdmission=false,screenRenderedPixels=false,unityNativeParity=false,audioVerified=false},new JsonSerializerOptions{WriteIndented=true});
            string output=System.Environment.GetEnvironmentVariable("JIANXIA_WENSHU_SOURCE_QA_OUTPUT")??"";
            if(output.Length>0){Directory.CreateDirectory(output);File.WriteAllText(Path.Combine(output,"result.json"),json);}
            GD.Print(json);if(!passed)GD.Print("FAIL WENSHU_NATIVE "+error);GetTree().Quit(passed?0:1);
        }
    }
}
