using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Zhanmo;
namespace Jianxia2.Client.QA;

// Actual actor/skeleton/meshes, but no inventory grant or ordinary cast claim.
public partial class RootWeaponPreparationProbe:Node3D
{
    private int _checks;
    private void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);_checks++;GD.Print("PASS WEAPON_PREPARATION "+label);}
    private static IEnumerable<Node> Nodes(Node root){yield return root;foreach(Node child in root.GetChildren())foreach(var n in Nodes(child))yield return n;}
    public override async void _Ready()
    {
        try
        {
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);
            actor.SetProcess(false);actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            int basis=actor.SourceMeshCount;Check(basis==4,"existing1011_actor_not_replacement");
            foreach(var (gs,weapon,vertices,indices) in new[]{(116,CombatTestEquipmentAppearance.WaterFireStick,58,138),(722,CombatTestEquipmentAppearance.IronSpear,63,147)})
            {
                actor.SetCombatTestEquipmentAppearance(weapon);actor._Process(.01);
                var attached=Nodes(actor).OfType<Node3D>().Single(n=>n.Name=="ServerEquippedWeapon");
                Check(actor.SourceMeshCount==basis+1 && actor.EquippedAppearanceAttachmentCount==1 && actor.EquippedAppearanceIdentity==weapon.Identity && actor.EquippedAppearanceResource==weapon.Resource,gs+"_exact_source_weapon_identity");
                Check(attached.GetParent()==actor.ResolveSourceSocket("$youshou") && attached.Transform==Transform3D.Identity,gs+"_original_right_hand_identity_root");
                var mesh=Nodes(attached).OfType<MeshInstance3D>().Single();var arrays=mesh.Mesh.SurfaceGetArrays(0);
                Check(arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array().Length==vertices && arrays[(int)Mesh.ArrayType.Index].AsInt32Array().Length==indices,gs+"_original_complete_mesh");arrays.Dispose();
                Check(mesh.GetSurfaceOverrideMaterial(0) is ShaderMaterial material && material.Shader.Code.Contains("depth_draw_always") && material.Shader.Code.Contains("blend_mix") && material.GetShaderParameter("alpha_cut").AsDouble()==.5 && !material.GetShaderParameter("use_vertex_color").AsBool(),gs+"_original_alpha_cut_blend_depth_write_no_false_tint");
                ulong instance=attached.GetInstanceId();actor.SetCombatTestEquipmentAppearance(weapon);Check(Nodes(actor).Single(n=>n.Name=="ServerEquippedWeapon").GetInstanceId()==instance,gs+"_duplicate_projection_no_reload");
                var anim=Nodes(actor).OfType<AnimationPlayer>().Single();
                var skeleton=Nodes(actor).OfType<Skeleton3D>().First();int foot=skeleton.FindBone("Bip001 L Foot");
                foreach(var (moving,walking,tail,count) in new[]{(false,false,gs==116?2.8000002:1.2666668,gs==116?129:123),(true,false,.6333334,123),(true,true,.9333334,gs==116?129:123)})
                {
                    actor.SetSourcePlayerWalkMode(walking);actor.UpdateState(Vector3.Zero,moving,false,true);actor._Process(.01);
                    var selected=SourceEquippedLocomotion.Select(1,SourceEquippedLocomotion.ThirdClass(weapon.UnityItem),moving,walking);
                    Check(anim.CurrentAnimation=="source_equipped/"+selected.SourceClip && !actor.SourceLocomotionDiagnostic.Contains("fallback"),gs+"_actual_locomotion_"+selected.Index);
                    var loop=anim.GetAnimation(anim.CurrentAnimation);
                    Check(loop.GetTrackCount()==count && Math.Abs(loop.Length-tail)<.000001 && loop.LoopMode==Animation.LoopModeEnum.Linear,gs+"_full_original_locomotion_tracks_tail_"+selected.Index);
                    anim.Play(anim.CurrentAnimation,0);anim.Advance(0);anim.Seek(.08,true);var first=skeleton.GetBonePose(foot);anim.Seek(.3,true);var next=skeleton.GetBonePose(foot);
                    if(moving)Check(!first.IsEqualApprox(next),gs+"_source_foot_motion_"+selected.Index);
                    var position=actor.Position;anim.Advance(loop.Length*3+.2);
                    Check(anim.IsPlaying() && anim.CurrentAnimationPosition<loop.Length && actor.Position==position,gs+"_loop_does_not_move_actor_"+selected.Index);
                }
                actor.SetSourcePlayerWalkMode(false);actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
                var data=ZhanmoSourceData.LoadPreparedWeapon(gs);
                Check(data.Tracks.Count==123 && data.OriginalClipSettings.GetProperty("m_StopTime").GetDouble()==1,gs+"_all_source_curves_and_distinct_serialized_stop");
                Check(actor.TryReserveZhanmoAnimationOwner(out long owner),gs+"_existing_animation_lease");
                var sample=new ZhanmoSourceAnimation{AutomaticAdvance=false};actor.AddChild(sample);
                Check(sample.Initialize(actor,data,owner) && sample.BoundTrackCount==123 && actor.CurrentClip==data.ClipName,gs+"_original_action_all_paths_bound");
                actor._Process(.01);Check(!sample.Finished && actor.CurrentClip==data.ClipName,gs+"_idle_does_not_replace_lease");
                sample.Sample(data.SourceKeyExtent);
                Check(data.Tracks.All(t=>{
                    var p=sample.ReadBoundPose(t.Path);if(p is null)return false;var v=t.Kind=="Rotation"?Vector3.Zero:t.Vector(data.SourceKeyExtent);
                    return t.Kind switch{"Position"=>p.Position.DistanceTo(new(v.X,v.Y,-v.Z))<1e-5f,"Scale"=>p.Scale.DistanceTo(v)<1e-5f,"Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(data.SourceKeyExtent)))>.99999f,_=>false};}),gs+"_all123_exact_full_tail_poses");
                sample.Advance(data.SourceKeyExtent);Check(sample.Finished && sample.Completed && actor.CurrentClip=="idle",gs+"_natural_action_end_restores_idle_without_gameplay");
                sample.QueueFree();
            }
            actor.SetCombatTestEquipmentAppearance(null);Check(actor.SourceMeshCount==basis && actor.EquippedAppearanceAttachmentCount==0,"real_unequip_removes_both_new_models");
            actor.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            SourceModelLoader.Clear();Check(SourceModelLoader.CachedModelCount==0,"source_model_cache_cleanup");
            GD.Print("FINALPASS WEAPON_PREPARATION "+_checks);GetTree().Quit(0);
        }
        catch(Exception e){GD.PushError("FAIL WEAPON_PREPARATION "+e);GetTree().Quit(1);}
    }
}
