using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.QA;

public partial class JiayeUnityVisualAcceptance
{
    private async Task VerifyCorrectedRabbit(JiayeSourceData data,ActorView rabbit,ActorView practice,Camera3D camera,
        string output,bool render,Action<bool,string> check,Func<Task> frame,List<object> geometry)
    {
        bool Rejects(Action action){try{action();return false;}catch(InvalidDataException){return true;}}
        var placement=JiayeImpactPlacement.ForRabbit();
        var socket=rabbit.ResolveSourceSocket(JiayeSourceData.HitSocket)!;
        var parent=(Node3D)socket.GetParent();
        check(placement.Offset==-data.Layers[1].Position&&data.Layers[1].Position==data.Layers[3].Position,"new36_offset_derived_only_from_own_first_third_emitters");
        check(Rejects(()=>placement.ValidateTarget(practice,practice.ResolveSourceSocket(JiayeSourceData.HitSocket)!)),"new36_rabbit_policy_rejects_practice");
        check(Rejects(()=>new JiayeImpactPlacement(JiayeImpactPlacement.RabbitId,Vector3.Zero).ValidateTarget(rabbit,socket)),"new36_wrong_offset_rejected");
        check(Rejects(()=>new JiayeImpactPlacement(JiayeImpactPlacement.RabbitId,new(float.NaN,0,0)).ValidateTarget(rabbit,socket)),"new36_nonfinite_offset_rejected");
        string config=File.ReadAllText(ProjectSettings.GlobalizePath("res://SkillVisual/Presentation/jiaye-rabbit-impact-placement-v1.json"));
        check(Rejects(()=>JiayeImpactPlacement.ParseRabbitConfiguration(config.Replace("$hit/1","$hit/0"))),"new36_config_wrong_socket_rejected");
        check(Rejects(()=>JiayeImpactPlacement.ParseRabbitConfiguration(config.Replace("-0.30000004","-0.37"))),"new36_config_other_skill_offset_rejected");
        foreach(string view in new[]{"top","oblique"})
        foreach(int heading in new[]{0,90,180,270})
        foreach(bool dead in new[]{false,true})
        {
            rabbit.SetSourceHeading(heading);rabbit.ReconcileActiveSkillLife(dead);
            if(!dead)rabbit.PlayActiveSkillReaction("hurt");
            if(view=="top"){camera.Position=new(0,12,-.1f);camera.RotationDegrees=new(-90,0,0);}
            else{camera.Position=new(5,12,4);camera.LookAt(new(0,0,-.1f));}
            var effect=new JiayeMeshImpact{AutomaticAdvance=false,Placement=placement};AddChild(effect);effect.Initialize(data,rabbit,true);
            string name=$"new-rabbit-{view}-yaw{heading}-{(dead?"death":"hurt")}";
            check(effect.GetParent()==socket&&effect.Position==placement.Offset&&effect.GlobalBasis.IsEqualApprox(Basis.Identity),name+"_exact_once_only_root_translation");
            foreach(double age in new[]{.1,.3})
            {
                effect.Advance(age-effect.Age);var samples=effect.Samples().Where(s=>s.Visible).ToArray();
                foreach(var sample in samples)
                {
                    var layer=data.Layers.Single(l=>l.Id==sample.Layer);
                    check(sample.Position.DistanceTo(socket.GlobalTransform*(placement.Offset+layer.Position))<.00001f,name+"_retained_relative_child_"+sample.Layer+"_"+age);
                    if(layer==data.Layers[1]||layer==data.Layers[3])check(sample.Position.DistanceTo(socket.GlobalPosition)<.00001f,name+"_actual_hit1_first_third_origin_"+sample.Particle+"_"+age);
                }
                await frame();string filename=name+"-"+age.ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+".png";
                if(render)
                {
                    await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
                    using var image=GetViewport().GetTexture().GetImage();check(image.SavePng(Path.Combine(output,filename))==Error.Ok,name+"_actual_frame_"+age);
                }
                geometry.Add(new{name,age,file=render?filename:null,rootPolicy=placement.Id,rootLocal=effect.Position.ToString(),socket=socket.GlobalPosition.ToString(),
                    screenSocket=camera.UnprojectPosition(socket.GlobalPosition).ToString(),samples=samples.Select(s=>new{s.Layer,s.Particle,world=s.Position.ToString(),
                        screen=camera.UnprojectPosition(s.Position).ToString(),delta=(camera.UnprojectPosition(s.Position)-camera.UnprojectPosition(socket.GlobalPosition)).ToString()}).ToArray()});
            }
            effect.Stop();await frame();
        }
        rabbit.SetSourceHeading(0);rabbit.ReconcileActiveSkillLife(false);
        JiayeMeshImpact NewEffect(){var effect=new JiayeMeshImpact{AutomaticAdvance=false,Placement=placement};AddChild(effect);effect.Initialize(data,rabbit);return effect;}
        var moving=NewEffect();moving.Advance(.05);rabbit.SetSourceHeading(137);rabbit.UpdateState(new(.2f,.1f,-.3f),false,false,true);moving.Advance(0);
        check(!moving.Finished&&moving.Samples().Where(s=>s.Visible).All(s=>s.Position.DistanceTo(socket.GlobalPosition)<.00001f),"new36_first_burst_follows_translation_and_heading_without_recentering");
        rabbit.PlayActiveSkillReaction("death");moving.Advance(.05);
        check(!moving.Finished&&moving.Samples().Where(s=>s.Visible&&s.Layer==data.Layers[1].Id).All(s=>s.Position.DistanceTo(socket.GlobalPosition)<.00001f),"new36_actual_hit1_survives_original_death_pose");
        moving.Stop();await frame();rabbit.ReconcileActiveSkillLife(false);rabbit.SetSourceHeading(0);rabbit.UpdateState(Vector3.Zero,false,false,true);
        async Task Mutation(string name,Action mutate,Action restore)
        {
            var effect=NewEffect();mutate();check(Rejects(()=>placement.ValidateTarget(rabbit,socket)),name+"_new_admission_rejected");
            effect.Advance(.01);check(effect.Finished&&effect.PlacementDiagnostic.StartsWith("retired:"),name+"_existing_effect_safely_retires");restore();await frame();
        }
        await Mutation("new36_actor_scale",()=>rabbit.Scale=Vector3.One*2,()=>rabbit.Scale=Vector3.One);
        await Mutation("new36_source_rig_scale",()=>rabbit.SetSourceScale(2),()=>rabbit.SetSourceScale(1));
        Vector3 local=socket.Position;
        await Mutation("new36_socket_position",()=>socket.Position+=Vector3.Right,()=>socket.Position=local);
        await Mutation("new36_parent_translation",()=>parent.Position=Vector3.Right,()=>parent.Position=Vector3.Zero);
        Basis parentBasis=parent.Basis;
        await Mutation("new36_parent_shear",()=>parent.Basis=new Basis(Vector3.Right,new Vector3(.25f,1,0),Vector3.Back),()=>parent.Basis=parentBasis);
        var projection=rabbit.GetNode<Node3D>("SourceProjectionPose");Basis projectionBasis=projection.Basis;
        await Mutation("new36_projection",()=>projection.RotationDegrees=new(-50,0,0),()=>projection.Basis=projectionBasis);
        var reparented=NewEffect();var oldParent=parent.GetParent();var container=new Node3D{Name="UnexpectedAncestor"};oldParent.AddChild(container);parent.Reparent(container,true);
        reparented.Advance(.01);check(reparented.Finished&&reparented.PlacementDiagnostic.Contains("ancestor"),"new36_same_world_pose_changed_ancestor_identity_retires");
        parent.Reparent(oldParent,true);container.QueueFree();await frame();
        var edited=NewEffect();edited.Position+=Vector3.Right;edited.Advance(.01);
        check(edited.Finished,"new36_external_root_recentering_rejected");await frame();
    }
}
