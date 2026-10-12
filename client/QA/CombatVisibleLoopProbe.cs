using Godot;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Wenshu;
using Jianxia2.Client.World;
using Jianxia2.Shared;

namespace Jianxia2.Client.QA;

// Synthetic complete Saved responses; real production receipt/adapter/actors and
// original39 assets. Process advances naturally. It never connects to a Host or
// issues a command, calls Advance/Stop, or substitutes a missing animation/effect.
public partial class CombatVisibleLoopProbe : Node3D
{
    private static readonly CombatTestLearnedExecutionSkill[] Skills = [
        new(39,1,1,true,false,"test-proxy-single-impact",1,11073),
        new(78,1,1,true,false,"test-proxy-single-impact",4,0) ];
    private readonly List<string> _checks=[];
    private readonly List<object> _observations=[];
    private readonly List<AdventureView> _views=[];
    private int _nonce;
    private string _output="";
    private bool _outputOwned, _capturePixels;
    private readonly List<object> _frames=[];
    private async Task CaptureFrame(string name)
    {
        if (!_capturePixels) return;
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        using var image=GetViewport().GetTexture().GetImage();
        if(image is null || image.IsEmpty() || image.GetWidth()<100 || image.GetHeight()<100)
            throw new InvalidDataException("rendered_viewport_missing:"+name);
        string path=Path.Combine(_output,name+".png");
        if(File.Exists(path)||image.SavePng(path)!=Error.Ok)throw new InvalidDataException("rendered_frame_write:"+name);
        var bytes=File.ReadAllBytes(path);
        _frames.Add(new{name,width=image.GetWidth(),height=image.GetHeight(),bytes=bytes.Length,
            sha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()});
    }
    private static (Skeleton3D Skeleton,int Bone) WeightedArm(ActorView actor)
    {
        var candidates=Descendants(actor).OfType<Skeleton3D>().Select(s=>(Skeleton:s,Bone:s.FindBone("Bip001 L UpperArm"))).Where(x=>x.Bone>=0).ToArray();
        if(candidates.Length!=1)throw new InvalidDataException("actual_weighted_upperarm_bone_missing");return candidates[0];
    }
    private static float[] Q(Quaternion q)=>[q.X,q.Y,q.Z,q.W];
    private void Check(bool value,string name)
    { if(!value)throw new InvalidDataException(name);_checks.Add(name);GD.Print("PASS COMBAT_VISIBLE_LOOP "+name); }
    private async Task Frame() { await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame); }
    private async Task Wait(double seconds)
    { ulong start=Time.GetTicksMsec();while(Time.GetTicksMsec()-start<seconds*1000)await Frame(); }
    private static IEnumerable<Node> Descendants(Node n)
    { yield return n;foreach(Node c in n.GetChildren())foreach(var d in Descendants(c))yield return d; }
    private static CombatTestState Baseline(int weapon=0,int targetGeneration=1) => WenshuReceiptFixture.baseline with {
        MaxHp=100,MaxMana=100,Stamina=100,MaxStamina=100,EquippedWeaponType=weapon,
        SkillCatalogSha256=new string('a',64),LearnedSkillCount=2,
        LearnedSkillsSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("39:1\n78:1"))).ToLowerInvariant(),
        Combat=WenshuReceiptFixture.baseline.Combat! with {Monsters=WenshuReceiptFixture.monsters.Select(m=>m with {Generation=targetGeneration}).ToArray()} };
    private static CombatTestReply Read(CombatTestState state)=>new(){RequestId=new string('a',32),RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=state};
    private static AdventureMovementState Movement()
    { var p=AdventureMapProfiles.CombatTest;return new(){CharacterId=10,CharacterGeneration=1,Session="visible-fixture",GsMap=105,ClientMap=10008,
        PolicyId=p.Policy,PolicyVersion=p.Version,NavigationSha256=p.NavigationHash,Position=new(-.6f,0,0),Speed=4,Saved=true}; }
    private AdventureView NewView(CombatTestState state,AdventureMovementState movement,string map)
    {
        var view=new AdventureView();AddChild(view);_views.Add(view);view.QaBeginCombatVisual(movement,1,map);
        if(!view.QaCombatVisualReplyLearned(Read(state),null,movement,1,map,view.LoadEpoch,null,true))throw new InvalidDataException("baseline_apply");
        return view;
    }
    private (CombatTestActionRequest Request,CombatTestReply Reply) Cast(CombatTestState before,AdventureMovementState movement,int skill,
        bool miss=false,bool lethal=false,long targetId=105001)
    {
        var old=before.Combat!;var target=old.Monsters.Single(m=>m.EntityId==targetId);string nonce=(++_nonce).ToString("x32");
        var q=new CombatTestActionRequest{RequestId=nonce,OperationId=nonce,Action="cast-skill",Generation=before.Generation,
            ExpectedActorRevision=before.ActorRevision,ExpectedPlayerRevision=before.PlayerRevision,ExpectedTestRevision=before.Revision,
            MovementSession=movement.Session,CombatEpoch=old.Epoch,SkillId=skill,SkillLevel=1,TargetId=target.EntityId,
            TargetGeneration=target.Generation,ExpectedTargetRevision=target.Revision};
        int hp=lethal?0:miss?target.Hp:target.Hp-25,mana=before.Mana-1;
        var events=new List<CombatTestCombatEvent>();
        void Add(string kind,int damage,int from,int to)=>events.Add(new(old.LastEventId+events.Count+1,nonce,kind,skill,1,target.EntityId,
            target.Generation,damage,from,to,before.Hp,before.Hp,before.Mana,mana,old.ServerTimeMs+1000));
        Add("Cast",0,target.Hp,target.Hp);Add(miss?"Miss":"Damage",miss?0:target.Hp-hp,target.Hp,hp);
        if(!miss)Add("Hurt",0,hp,hp);if(lethal)Add("Death",0,0,0);Add("Completed",0,hp,hp);
        return(q,new(){RequestId=q.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=before with {
            ActorRevision=before.ActorRevision+1,PlayerRevision=before.PlayerRevision+1,Revision=before.Revision+1,Mana=mana,
            Combat=old with{LastEventId=events[^1].EventId,Events=events,ServerTimeMs=old.ServerTimeMs+1000,
                Monsters=old.Monsters.Select(m=>m.EntityId==target.EntityId?m with{Revision=m.Revision+1,Hp=hp,Lifecycle=hp==0?"dead":"alive"}:m).ToArray()}}});
    }
    private CombatTestVisualResult Deliver(AdventureView view,CombatTestState before,AdventureMovementState movement,string map,
        (CombatTestActionRequest Request,CombatTestReply Reply) op)
    {
        var learned=CombatTestLearnedExecutionContext.Capture(before,movement.Session,Skills,op.Request.SkillId);
        if(learned is null)throw new InvalidDataException("explicit_fixture_learned_context");
        if(!view.QaCombatVisualReplyLearned(op.Reply,op.Request,movement,1,map,view.LoadEpoch,learned,true))throw new InvalidDataException("saved_apply");
        return view.LastCombatTestVisualResult??throw new InvalidDataException(view.CombatTestVisualDiagnostic);
    }
    public override async void _Ready()
    {
        bool passed=false;string? error=null;var cleanupErrors=new List<string>();CombatTestRuntimeProducer.Evidence? producer=null;
        try
        {
            _output=OS.GetEnvironment("JIANXIA_COMBAT_VISIBLE_LOOP_OUTPUT");
            if(string.IsNullOrWhiteSpace(_output)||Directory.Exists(_output))throw new InvalidDataException("fresh_explicit_output_required");
            Directory.CreateDirectory(_output);_outputOwned=true;_capturePixels=OS.GetEnvironment("JIANXIA_COMBAT_VISIBLE_LOOP_CAPTURE_PIXELS")=="1";producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);
            AddChild(new SourceRenderOrder());var movement=Movement();const string map="visible-map";var state=Baseline();
            var view=NewView(state,movement,map);var first=Cast(state,movement,39);var result=Deliver(view,state,movement,map,first);state=first.Reply.State!;
            var adapter=view.QaVisualAdapter!;var target=view.QaVisualTarget(105001);var caster=view.Player!;
            Check(result is{CastPlayed:true,ImpactPlayed:true,TargetReactionPlayed:true,TargetDeathPlayed:false,DamageTextShown:true},"39_saved_dispatches_original_cast_impact_hurt_and_number");
            Check(adapter.ChantCount==1&&adapter.ImpactCount==1&&adapter.HurtCount==1&&adapter.DamageTextCount==1,"39_each_layer_started_once");
            var sampler=Descendants(caster).OfType<WenshuSourceAnimation>().Single(a=>!a.Finished);
            var impact=Descendants(target).OfType<WenshuMeshImpact>().Single(a=>!a.Finished);
            Check(sampler.BoundTrackCount==123&&sampler.Age==0,"39_actual_123_source_tracks_at_initial_pose");
            Check(ReferenceEquals(impact.GetParent(),target.ResolveSourceSocket("$hit/1")),"39_impact_uses_exact_original_hit1_socket");
            double? chantAge=null,impactAge=null;bool chantFinished=false,impactFinished=false;
            sampler.TreeExiting+=()=>{chantAge=sampler.Age;chantFinished=sampler.Finished;};
            impact.TreeExiting+=()=>{impactAge=impact.Age;impactFinished=impact.Finished;};
            int maxVisible=0;bool capturedImpact=false;ulong started=Time.GetTicksMsec();
            while(Time.GetTicksMsec()-started<1900)
            {
                if(GodotObject.IsInstanceValid(impact))maxVisible=Math.Max(maxVisible,impact.VisibleCount);
                if(maxVisible==4&&!capturedImpact){await CaptureFrame("39-original-cast-and-impact");capturedImpact=true;}
                await Frame();
            }
            Check(maxVisible==4,"39_four_original_layers_observed_during_natural_process");
            Check(chantFinished&&chantAge>=1&&impactFinished&&impactAge>=1.5,"39_original_one_and_one_point5_natural_tails");
            Check(adapter.ActiveVisualCount==0&&adapter.ActiveFeedbackTextCount==0,"natural_visual_and_number_nodes_retired");
            _observations.Add(new{skill=39,chantAge,impactAge,chantFinished,impactFinished,maxVisible,wallMs=Time.GetTicksMsec()-started});
            view.QaCombatVisualReplyLearned(Read(state),null,movement,1,map,view.LoadEpoch,null,true);
            view.QaCombatVisualReplyLearned(first.Reply with{WasReplay=true},first.Request,movement,1,map,view.LoadEpoch,null,true);
            Check(adapter.ChantCount==1&&adapter.ImpactCount==1&&adapter.DamageTextCount==1,"read_and_replay_do_not_restart_any_layer");
            var miss=Cast(state,movement,39,miss:true);result=Deliver(view,state,movement,map,miss);state=miss.Reply.State!;
            Check(result is{CastPlayed:true,ImpactPlayed:false,TargetReactionPlayed:false,TargetDeathPlayed:false,DamageTextShown:false,MissTextShown:true},"saved_miss_has_cast_and_miss_text_without_hit_layers");
            await Wait(1.2);
            var kill=Cast(state,movement,39,lethal:true);result=Deliver(view,state,movement,map,kill);state=kill.Reply.State!;
            Check(result is{CastPlayed:true,ImpactPlayed:true,TargetReactionPlayed:false,TargetDeathPlayed:true,DamageTextShown:true},"lethal_saved_selects_visible_death_without_overwritten_hurt");
            var animation=Descendants(target).OfType<AnimationPlayer>().Single();
            Check(target.Dead&&target.CurrentClip=="death"&&animation.IsPlaying()&&animation.CurrentAnimationPosition<.01,"canonical_snapshot_preserves_new_death_start");
            await Wait(.1);
            Check(animation.CurrentAnimationPosition>0,"original_death_transition_advances_naturally");
            await Wait(1.6);
            Check(adapter.ActiveVisualCount==0&&adapter.ActiveFeedbackTextCount==0,"lethal_target_keeps_natural_impact_then_cleans_up");
            view.QaClearCombatVisual();await Frame();
            Check(!GodotObject.IsInstanceValid(adapter),"view_retirement_frees_original_adapter");

            state=Baseline(2);var generic=NewView(state,movement,map);var hit78=Cast(state,movement,78,targetId:105004);
            result=Deliver(generic,state,movement,map,hit78);state=hit78.Reply.State!;adapter=generic.QaVisualAdapter!;
            Check(result is{CastPlayed:false,ImpactPlayed:false,TargetReactionPlayed:true,DamageTextShown:true,Coverage:"original_skill_unbound"},"learned_skill_without_original_fx_still_has_hurt_and_damage_text");
            Check(adapter.ChantCount==0&&adapter.ImpactCount==0&&adapter.HurtCount==1&&adapter.DamageTextCount==1,"missing_fx_cannot_borrow_animation_or_suppress_saved_feedback");
            var stale=adapter.Play(result.Receipt with{TargetGeneration=2},generic.Player!,1,generic.QaVisualTarget(105004),1);
            Check(!stale.TargetReactionPlayed&&!stale.DamageTextShown&&adapter.HurtCount==1,"wrong_target_generation_has_no_feedback");
            var duplicate=adapter.Play(result.Receipt,generic.Player!,1,generic.QaVisualTarget(105004),1);
            Check(!duplicate.TargetReactionPlayed&&!duplicate.DamageTextShown&&adapter.DamageTextCount==1,"duplicate_batch_has_no_feedback");
            var human=generic.QaVisualTarget(105004);var arm=WeightedArm(human);
            var pose0=arm.Skeleton.GetBonePoseRotation(arm.Bone);var humanAnimation=Descendants(human).OfType<AnimationPlayer>().Single();
            Check(human.ModelPath=="res://assets/characters/monster_10019.gltf"&&human.CurrentClip=="hurt"&&humanAnimation.IsPlaying(),"unbound_skill_uses_actual_humanoid_original_hurt_clip");
            await CaptureFrame("humanoid-hurt-start");await Wait(.17);
            var poseMiddle=arm.Skeleton.GetBonePoseRotation(arm.Bone);
            Check(humanAnimation.CurrentAnimationPosition>0&&poseMiddle!=pose0,"humanoid_weighted_bone_changes_with_natural_hurt_animation");
            Check(adapter.ActiveFeedbackTextCount>0,"actual_damage_text_alive_during_hurt_middle_frame");
            await CaptureFrame("humanoid-hurt-middle-and-number");
            _observations.Add(new{model=10019,clip="hurt",bone="Bip001 L UpperArm",first=Q(pose0),middle=Q(poseMiddle),position=humanAnimation.CurrentAnimationPosition});
            await Wait(1.0);Check(human.CurrentClip=="idle"&&adapter.ActiveFeedbackTextCount==0,"humanoid_hurt_and_number_finish_naturally");
            var genericMiss=Cast(state,movement,78,miss:true,targetId:105004);result=Deliver(generic,state,movement,map,genericMiss);state=genericMiss.Reply.State!;
            Check(result is{CastPlayed:false,ImpactPlayed:false,TargetReactionPlayed:false,MissTextShown:true},"unbound_skill_miss_remains_independent_of_fx");
            await CaptureFrame("humanoid-miss-without-hurt");
            Check(human.CurrentClip=="idle"&&adapter.ActiveFeedbackTextCount==1,"miss_text_visible_without_reaction_animation");
            await Wait(.6);
            var humanKill=Cast(state,movement,78,lethal:true,targetId:105004);result=Deliver(generic,state,movement,map,humanKill);state=humanKill.Reply.State!;
            var deathPose0=arm.Skeleton.GetBonePoseRotation(arm.Bone);
            Check(result is{CastPlayed:false,ImpactPlayed:false,TargetReactionPlayed:false,TargetDeathPlayed:true,DamageTextShown:true},"unbound_skill_still_plays_original_humanoid_death");
            await CaptureFrame("humanoid-death-start");await Wait(.2);
            var deathPoseMiddle=arm.Skeleton.GetBonePoseRotation(arm.Bone);
            Check(humanAnimation.CurrentAnimationPosition>0&&deathPose0!=deathPoseMiddle,"humanoid_weighted_bone_changes_during_natural_death");
            await CaptureFrame("humanoid-death-middle");
            _observations.Add(new{model=10019,clip="death",bone="Bip001 L UpperArm",first=Q(deathPose0),middle=Q(deathPoseMiddle),position=humanAnimation.CurrentAnimationPosition});
            await Wait(1.0);await CaptureFrame("humanoid-death-final");
            Check(human.Dead&&human.CurrentClip=="death"&&!humanAnimation.IsPlaying(),"humanoid_original_death_finishes_without_replaying");
            long oldEpoch=generic.LoadEpoch;generic.QaClearCombatVisual();await Frame();
            var reborn=Baseline(2,2);generic.QaBeginCombatVisual(movement,1,map);
            generic.QaCombatVisualReplyLearned(Read(reborn),null,movement,1,map,generic.LoadEpoch,null,true);
            generic.QaCombatVisualReplyLearned(hit78.Reply,hit78.Request,movement,1,map,oldEpoch,null,true);
            Check(generic.QaVisualAdapter is null,"old_view_reply_cannot_replay_into_reborn_generation");
            result=Deliver(generic,reborn,movement,map,Cast(reborn,movement,78,targetId:105004));
            Check(result is{TargetReactionPlayed:true,DamageTextShown:true}&&result.Receipt.TargetGeneration==2,"new_generation_accepts_only_its_new_saved_hit");

            generic.QaClearCombatVisual();await Frame();await Frame();

            // Native QA-only resource-layer interruption: remove this adapter's
            // original39 module, then submit a different complete Saved receipt.
            // No production fault injection switch or alternate gameplay exists.
            state=Baseline();var broken=NewView(state,movement,map);var initial=Cast(state,movement,39);
            Deliver(broken,state,movement,map,initial);state=initial.Reply.State!;adapter=broken.QaVisualAdapter!;
            var module=Descendants(adapter).OfType<WenshuUnityVisuals>().Single();module.QueueFree();await Frame();await Frame();
            var afterFailure=Cast(state,movement,39);result=Deliver(broken,state,movement,map,afterFailure);
            Check(result is{CastPlayed:false,ImpactPlayed:false,TargetReactionPlayed:true,DamageTextShown:true},"retired_original_fx_layer_does_not_block_next_saved_target_feedback");
            Check(adapter.HurtCount==2&&adapter.DamageTextCount==2,"fx_layer_failure_preserves_single_feedback_per_saved_operation");
            broken.QaClearCombatVisual();await Frame();await Frame();
            var wrongSourceView=NewView(Baseline(),movement,map);var wrongSourceHit=Cast(Baseline(),movement,39);
            var wrongSourceBook=Skills.Select(x=>x.SkillId==39?x with{SourceClientSkillId=11070}:x).ToArray();
            var wrongSource=CombatTestLearnedExecutionContext.Capture(Baseline(),movement.Session,wrongSourceBook,39);
            Check(wrongSource is not null,"explicit_learned_mapping_is_carried_without_guessing");
            wrongSourceView.QaCombatVisualReplyLearned(wrongSourceHit.Reply,wrongSourceHit.Request,movement,1,map,wrongSourceView.LoadEpoch,wrongSource,true);
            Check(wrongSourceView.LastCombatTestVisualResult is{CastPlayed:false,ImpactPlayed:false,TargetReactionPlayed:true,DamageTextShown:true,
                Coverage:"original_source_mapping_unbound"},"wrong_source_client_id_rejects_borrowed_fx_but_keeps_saved_feedback");
            wrongSourceView.QaClearCombatVisual();await Frame();await Frame();
            var sevenBase=Baseline(2);var humanSource=sevenBase.Combat!.Monsters.Single(m=>m.EntityId==105004);
            sevenBase=sevenBase with{Combat=sevenBase.Combat with{DeploymentId=CombatTestDeployment.HumanoidSeven,
                Monsters=sevenBase.Combat.Monsters.Concat(new[]{
                    humanSource with{EntityId=105006,SourceKey="sort3-extra1",Position=new(1.2f,0,0)},
                    humanSource with{EntityId=105007,SourceKey="sort3-extra2",Position=new(2.1f,0,0)}}).ToArray()}};
            int cacheBefore=SourceModelLoader.CachedModelCount;var seven=NewView(sevenBase,movement,map);
            var humans=new long[]{105004,105006,105007}.Select(id=>seven.QaVisualTarget(id)).ToArray();
            var animations=humans.Select(h=>Descendants(h).OfType<AnimationPlayer>().Single()).ToArray();
            var skeletons=humans.Select(h=>WeightedArm(h).Skeleton).ToArray();
            var labels=new long[]{105004,105006,105007}.Select(id=>seven.QaVisualLabelNode(id)).ToArray();
            Check(humans.Select(h=>h.GetInstanceId()).Distinct().Count()==3&&animations.Select(h=>h.GetInstanceId()).Distinct().Count()==3&&
                skeletons.Select(h=>h.GetInstanceId()).Distinct().Count()==3&&labels.Select(h=>h.GetInstanceId()).Distinct().Count()==3,
                "seven_deployment_three_humanoids_have_independent_actor_animation_skeleton_labels");
            Check(humans.All(h=>h.ModelPath=="res://assets/characters/monster_10019.gltf")&&SourceModelLoader.CachedModelCount==cacheBefore,
                "duplicate_humanoid_instances_reuse_existing_original_model_cache");
            var meshes=humans.Select(h=>Descendants(h).OfType<MeshInstance3D>().Where(m=>m.Mesh is ArrayMesh).Select(m=>m.Mesh!.GetInstanceId()).Order().ToArray()).ToArray();
            Check(meshes[0].Length>0&&meshes[0].SequenceEqual(meshes[1])&&meshes[0].SequenceEqual(meshes[2]),"three_humanoids_share_original_mesh_resources_not_animation_state");
            var sevenHit=Cast(sevenBase,movement,78,targetId:105004);result=Deliver(seven,sevenBase,movement,map,sevenHit);
            await Wait(.15);
            Check(result.TargetReactionPlayed&&humans[0].CurrentClip=="hurt"&&humans.Skip(1).All(h=>h.CurrentClip=="idle"&&!h.Dead),
                "one_humanoid_saved_hit_does_not_play_hurt_on_other_instances");
            Check(seven.QaVisualLabel(105004).Contains("75/100")&&seven.QaVisualLabel(105006).Contains("100/100")&&seven.QaVisualLabel(105007).Contains("100/100"),
                "one_target_saved_hp_and_labels_remain_instance_specific");
            await CaptureFrame("three-humanoids-one-hurt");await Wait(1.0);
            var sevenKill=Cast(sevenHit.Reply.State!,movement,78,lethal:true,targetId:105006);result=Deliver(seven,sevenHit.Reply.State!,movement,map,sevenKill);
            Check(result.TargetDeathPlayed&&!result.TargetReactionPlayed&&humans[1].Dead&&humans[1].CurrentClip=="death"&&
                !humans[0].Dead&&!humans[2].Dead&&humans[0].CurrentClip=="idle"&&humans[2].CurrentClip=="idle",
                "second_humanoid_death_does_not_kill_or_animate_other_instances");
            await CaptureFrame("three-humanoids-one-death");
            _observations.Add(new{deployment=CombatTestDeployment.HumanoidSeven,ids=new long[]{105004,105006,105007},
                actors=humans.Select(x=>x.GetInstanceId().ToString()).ToArray(),animations=animations.Select(x=>x.GetInstanceId().ToString()).ToArray(),
                skeletons=skeletons.Select(x=>x.GetInstanceId().ToString()).ToArray(),labels=labels.Select(x=>x.GetInstanceId().ToString()).ToArray(),
                sharedMeshResources=meshes[0].Select(x=>x.ToString()).ToArray()});
            seven.QaClearCombatVisual();await Frame();await Frame();
            var outsideState=Baseline(2);var outside=NewView(outsideState,movement,map);
            var camera=GetViewport().GetCamera3D()??throw new InvalidDataException("fixture_camera_missing");
            camera.Position+=new Vector3(1000,0,0);
            result=Deliver(outside,outsideState,movement,map,Cast(outsideState,movement,78,targetId:105004));
            Check(result.TargetReactionPlayed&&!result.DamageTextShown&&outside.QaVisualAdapter!.ActiveFeedbackTextCount==0,
                "offscreen_target_never_claims_visible_damage_text");
            passed=true;
        }
        catch(Exception e){error=e.ToString();}
        finally
        {
            try
            {
                foreach(var v in _views)if(GodotObject.IsInstanceValid(v)){v.QaClearCombatVisual();v.QueueFree();}
                await Frame();await Frame();await Frame();
                Check(_views.All(v=>!GodotObject.IsInstanceValid(v)),"all_owned_views_freed_before_exit");
            }
            catch(Exception e){passed=false;error??=e.ToString();cleanupErrors.Add(e.ToString());}
            var report=new{passed,error,cleanupErrors,checks=_checks.Count,assertions=_checks,observations=_observations,frames=_frames,producer,
                scope="synthetic_Saved_production_visible_layers_and_natural_Process",realHost=false,renderedPixelsCaptured=_capturePixels,renderedPixelProofRequiresReview=true,originalSkill39=true};
            string json=JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true});
            if(_outputOwned)File.WriteAllText(Path.Combine(_output,"result.json"),json);
            GD.Print(json);GetTree().Quit(passed?0:1);
        }
    }
}
