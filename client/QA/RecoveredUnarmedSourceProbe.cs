using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Bawang;
using Jianxia2.Client.SkillVisual.Wubu;
using Jianxia2.Client.SkillVisual.Wenshu;
using Jianxia2.Client.SkillVisual.Zhanmo;
using Jianxia2.Client.World;

namespace Jianxia2.Client.QA;

// New native source-only verification. No ordinary admission or receipt is faked.
public partial class RecoveredUnarmedSourceProbe : Node3D
{
    private int _checks;
    private void Check(bool value,string name) {if(!value)throw new InvalidDataException(name);_checks++;GD.Print("PASS RECOVERED_UNARMED "+name);}
    private void Reject(Action action,string name)
    {bool denied=false;try{action();}catch(InvalidDataException){denied=true;}Check(denied,name);}
    private static bool FullPose(ZhanmoSourceAnimation animation,ZhanmoSourceData source,double time)=>source.Tracks.All(t=>
    {
        var p=animation.ReadBoundPose(t.Path);if(p is null)return false;
        var v=t.Kind=="Rotation"?Vector3.Zero:t.Vector(time);
        return t.Kind switch {"Position"=>p.Position.DistanceTo(new(v.X,v.Y,-v.Z))<1e-5f,"Scale"=>p.Scale.DistanceTo(v)<1e-5f,"Rotation"=>Math.Abs(p.Rotation.Dot(t.Rotation(time)))>.99999f,_=>false};
    });
    public override async void _Ready()
    {
        try
        {
            var keys=Enumerable.Range(0,179).Select(i=>new UnitySourceCurve.Key(i/30d,i,0,0)).ToArray();
            Reject(()=>new UnitySourceCurve(keys,maximumKeyTime:6),"legacy_default128_still_rejects179");
            Check(new UnitySourceCurve(keys,maximumKeyTime:6,maximumKeys:179).Sample(178/30d)==178,"explicit179_no_truncation");
            Reject(()=>new UnitySourceCurve(keys,maximumKeyTime:6,maximumKeys:178),"exact_budget178_rejects179");
            Reject(()=>new UnitySourceCurve(keys,maximumKeyTime:6,maximumKeys:257),"budget257_rejected");
            Reject(()=>new UnitySourceCurve(keys,maximumKeyTime:6,maximumKeys:0),"budget0_rejected");
            var actor=new ActorView();AddChild(actor);actor.Initialize(42,"",TrainingAssets.Model,Colors.White,true);actor.SetProcess(false);
            actor.ConfigureDirectSourceLocomotion();actor.UpdateState(Vector3.Zero,false,false,true);actor._Process(.01);
            Check(actor.SourceMeshCount==4,"actual_original1011_source_meshes");
            actor.SetCombatTestEquipmentAppearance(CombatTestEquipmentAppearance.FlyingFishHand);actor._Process(.01);
            Check(actor.EquippedAppearanceIdentity==CombatTestEquipmentAppearance.FlyingFishHand.Identity&&actor.EquippedAppearanceAttachmentCount==0,"actual1005_no_substitute_mesh");
            foreach(int root in new[]{44,107})
            {
                var bytes=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),$"SkillVisual/RecoveredUnarmed/Source/{root}-curves.json",default,2_000_000);
                var data=ZhanmoSourceData.ParseRecoveredUnarmed(bytes,root);int count=root==44?123:126;
                Check(data.Tracks.Count==count&&data.Tracks.Sum(t=>t.Original.GetProperty("Keys").GetArrayLength())==(root==44?7859:1035),$"root{root}_all_tracks_keys");
                Check(data.SourceKeyExtent==(root==44?6.7333336:.90000004)&&data.OriginalClipSettings.GetProperty("m_StopTime").GetDouble()==1,$"root{root}_exact_tail_separate_serialized_stop");
                Reject(()=>ZhanmoSourceData.ParseRecoveredUnarmed(bytes,root==44?107:44),$"root{root}_foreign_identity_rejected");
                var bad=bytes.ToArray();bad[^2]=(byte)' ';Reject(()=>ZhanmoSourceData.ParseRecoveredUnarmed(bad,root),$"root{root}_byte_mutation_rejected");
                ZhanmoSourceAnimation Start()
                {
                    if(!actor.TryReserveZhanmoAnimationOwner(out long lease))throw new InvalidDataException("source_lease");
                    var animation=new ZhanmoSourceAnimation{AutomaticAdvance=false};actor.AddChild(animation);
                    if(!animation.Initialize(actor,data,lease))throw new InvalidDataException("source_bind");return animation;
                }
                var action=Start();Check(action.BoundTrackCount==count&&actor.CurrentClip==data.ClipName,$"root{root}_all_original_paths_bound");
                actor._Process(.01);Check(!action.Finished&&actor.CurrentClip==data.ClipName,$"root{root}_idle_cannot_steal_action");
                foreach(double time in new[]{0,.1,.5,data.SourceKeyExtent/2,data.SourceKeyExtent})
                {action.Sample(time);Check(FullPose(action,data,time),$"root{root}_full_pose_{time:R}");}
                action.Advance(data.PlaybackDurationSeconds-.0001);Check(!action.Finished,$"root{root}_full_duration_not_cropped");
                action.Advance(.0002);Check(action.Finished&&action.Completed&&actor.CurrentClip=="idle",$"root{root}_completion_releases_source_owner");
                var cancel=Start();cancel.Advance(.1);cancel.Stop();Check(cancel.Finished&&!cancel.Completed&&actor.CurrentClip=="idle",$"root{root}_explicit_cancel");
                var later=Start();cancel.Stop();Check(!later.Finished&&actor.CurrentClip==data.ClipName,$"root{root}_old_cancel_cannot_stop_new_owner");later.Stop();
            }
            var hitBytes=AssetFile.Read(ProjectSettings.GlobalizePath("res://"),"SkillVisual/Wubu/Source/wubu-hit-source.json",default,2_000_000);
            var originalHit=WubuHitSourceData.Parse(hitBytes);var sphere=originalHit.Layers[3];
            Check(sphere.Id=="198268884817056729"&&sphere.Clock.ShapeType==0&&sphere.RenderMode==1,"original_fourth_Sphere_identity");
            var clock=new BawangSphereHitTimeline();Check(!clock.Begin(1,new[]{originalHit.Layers[0].Clock},123),"Shape19_fallback_never_admitted");
            Check(!clock.Begin(1,originalHit.Layers.Select(l=>l.Clock),123),"four_layer_fallback_never_admitted");
            Check(clock.Begin(1,new[]{sphere.Clock},123)&&clock.AllocatedParticleCount==11,"only_original_Sphere_birth_plan");
            Check(clock.Samples.Count(s=>s.Visible)==10,"source_burst10_at_zero");clock.Advance(1,.11);
            Check(clock.Samples.Count(s=>s.Visible)==11,"NEW_strict_end_rate_one_at_point1");
            Check(clock.Samples.All(s=>s.ShapePosition.Length()<=.220001f&&Math.Abs(s.Velocity.Length()-2)<1e-5f),"source_radius_speed_NEW_explicit_hash_samples");
            clock.Advance(1,.2);Check(clock.Samples.All(s=>!s.Visible),"all_Sphere_particles_end_after_point3");
            var target=new ActorView();AddChild(target);target.Initialize(9002,"",WenshuImpactTargets.HumanoidModel,Colors.White,true);target.SetProcess(false);
            target.ConfigureDirectSourceLocomotion();target.UpdateState(Vector3.Zero,false,false,true);target._Process(.01);
            var camera=new Camera3D{Position=new Vector3(0,2,4),Current=true};AddChild(camera);camera.LookAt(new Vector3(0,1,0),Vector3.Up);
            var effect=new BawangSphereHitEffect();AddChild(effect);effect.Initialize(hitBytes,target,111,123);
            Check(effect.AllocatedParticleCount==11&&effect.MaterialsForInspection.Count==1&&effect.DisplaysForInspection.All(p=>p.Layer==3),"actual_native_one_material_only_Sphere_layer");
            Check(effect.VisibleCount==10,"native_source_burst_visible");Check(!effect.Advance(112,.1),"wrong_owner_cannot_advance_hit");
            Check(effect.Advance(111,.11)&&effect.VisibleCount==11,"native_source_Sphere_timeline");
            Check(effect.Diagnostic.Contains("three_Shape19_nullSprite_layers_disabled",StringComparison.Ordinal),"unrecovered_layers_explicit_diagnostic");
            Check(effect.Retire(111)&&effect.Finished&&effect.VisibleCount==0,"explicit_cancel_releases_only_owned_hit");
            using(var originalAudio=AudioStreamOggVorbis.LoadFromBuffer(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),"SkillVisual/Bawang/Source/bwqC.ogg",default,100_000)))
                Check(originalAudio is not null&&originalAudio.GetLength()>0,"original_bwqC_audio_decodes_no_substitute");
            actor.QueueFree();target.QueueFree();camera.QueueFree();await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            GD.Print("RECOVERED_UNARMED_SOURCE_FINALPASS "+_checks);GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr("RECOVERED_UNARMED_SOURCE_FAIL "+e);GetTree().Quit(1);}
    }
}
