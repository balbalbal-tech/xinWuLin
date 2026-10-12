using Godot;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Synthetic canonical observations exercise real original actors and lifecycle.
// No server timer, network, navigation, combat formula, or screenshot is proved.
public partial class CombatRespawnProbe:Node3D
{
    private static readonly CombatTestLearnedExecutionSkill[] Skills=[new(78,1,1,true,false,"test-proxy-single-impact",4,0)];
    private readonly List<string> _checks=[];
    private readonly List<object> _observations=[];
    private AdventureView? _view;
    private int _nonce;
    private string _output="";
    private bool _outputOwned;
    private async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
    private void Check(bool value,string label){if(!value)throw new InvalidDataException(label);_checks.Add(label);GD.Print("PASS COMBAT_RESPAWN "+label);}
    private static T Find<T>(Node node) where T:Node=>node is T t?t:node.GetChildren().Select(FindOrNull<T>).FirstOrDefault(x=>x is not null)??throw new InvalidDataException("native_node_missing_"+typeof(T).Name);
    private static T? FindOrNull<T>(Node node)where T:Node{if(node is T t)return t;foreach(Node child in node.GetChildren())if(FindOrNull<T>(child)is{} found)return found;return null;}
    private static float[] Pose(ActorView actor)
    {var skeleton=Find<Skeleton3D>(actor);int bone=skeleton.FindBone("Bip001 L UpperArm");if(bone<0)throw new InvalidDataException("weighted_original_bone_missing");var q=skeleton.GetBonePoseRotation(bone);return[q.X,q.Y,q.Z,q.W];}
    private CombatTestState Initial()
    {
        var monsters=Enumerable.Range(1,40).Select(i=>
        {
            long id=105000+i; if(!CombatTestDeployment.TryBinding(CombatTestDeployment.HumanoidField,id,out var template,out var source,out var model))throw new InvalidDataException("field_source_binding");
            return new CombatTestMonsterSnapshot{EntityId=id,Generation=1,Revision=1,TemplateKey=template,SourceKey=source,Name=template,
                ModelResource=model,Level=9,Hp=144,MaxHp=144,Position=new(40+(i%8)*1.6f,0,48+(i/8)*1.6f)};
        }).ToArray();
        return new(){CharacterId=1,Generation=1,ActorRevision=1,PlayerRevision=1,Revision=1,Enabled=true,Map=105,Hp=3000,MaxHp=3000,
            Mana=70,MaxMana=70,Stamina=100,MaxStamina=100,EquippedWeaponType=2,LearnedSkillCount=1,
            SkillCatalogSha256=new string('a',64),LearnedSkillsSha256=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("78:1"))).ToLowerInvariant(),
            Combat=new(){DeploymentId=CombatTestDeployment.HumanoidField,Epoch=new string('b',32),RulesSha256=new string('c',64),SourceCatalogSha256=new string('d',64),
                GsMap=105,ClientMap=10008,ServerTimeMs=1000,Monsters=monsters}};
    }
    private CombatTestReply Read(CombatTestState state)=>new(){RequestId=(++_nonce).ToString("x32"),RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=state};
    private (CombatTestActionRequest,CombatTestReply) Kill(CombatTestState before,AdventureMovementState movement)
    {
        var combat=before.Combat!;var target=combat.Monsters.Single(m=>m.EntityId==105004);string op=(++_nonce).ToString("x32");
        var request=new CombatTestActionRequest{RequestId=op,OperationId=op,Action="cast-skill",Generation=1,MovementSession=movement.Session,
            ExpectedActorRevision=before.ActorRevision,ExpectedPlayerRevision=before.PlayerRevision,ExpectedTestRevision=before.Revision,
            CombatEpoch=combat.Epoch,SkillId=78,SkillLevel=1,TargetId=105004,TargetGeneration=target.Generation,ExpectedTargetRevision=target.Revision};
        var events=new List<CombatTestCombatEvent>();
        void Add(string kind,int damage,int hpBefore,int hpAfter)=>events.Add(new(combat.LastEventId+events.Count+1,op,kind,78,1,105004,target.Generation,
            damage,hpBefore,hpAfter,before.Hp,before.Hp,before.Mana,before.Mana-1,combat.ServerTimeMs+1));
        Add("Cast",0,target.Hp,target.Hp);Add("Damage",target.Hp,target.Hp,0);Add("Hurt",0,0,0);Add("Death",0,0,0);Add("Completed",0,0,0);
        var after=before with{Revision=before.Revision+1,ActorRevision=before.ActorRevision+1,PlayerRevision=before.PlayerRevision+1,
            Mana=before.Mana-1,Stamina=before.Stamina-1,Combat=combat with{LastEventId=events[^1].EventId,ServerTimeMs=combat.ServerTimeMs+1,
                Events=combat.Events.Concat(events).TakeLast(CombatTestDeployment.FieldEventTail).ToArray(),
                Monsters=combat.Monsters.Select(m=>m.EntityId==105004?m with{Revision=m.Revision+1,Hp=0,Lifecycle="dead"}:m).ToArray()}};
        return(request,new(){RequestId=op,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=after});
    }
    private CombatTestState Respawn(CombatTestState before)
    {
        var combat=before.Combat!;var target=combat.Monsters.Single(m=>m.EntityId==105004);string op=(++_nonce).ToString("x32");
        var e=new CombatTestCombatEvent(combat.LastEventId+1,op,"Respawn",0,0,105004,target.Generation+1,0,0,target.MaxHp,
            before.Hp,before.Hp,before.Mana,before.Mana,combat.ServerTimeMs+CombatTestDeployment.FieldRespawnDelayMs);
        return before with{Revision=before.Revision+1,Combat=combat with{LastEventId=e.EventId,ServerTimeMs=e.ServerTimeMs,
            Events=combat.Events.Append(e).TakeLast(CombatTestDeployment.FieldEventTail).ToArray(),
            Monsters=combat.Monsters.Select(m=>m.EntityId==105004?m with{Generation=m.Generation+1,Revision=m.Revision+1,Hp=m.MaxHp,Lifecycle="alive"}:m).ToArray()}};
    }
    public override async void _Ready()
    {
        bool passed=false;string? error=null;CombatTestRuntimeProducer.Evidence? producer=null;
        try
        {
            _output=OS.GetEnvironment("JIANXIA_COMBAT_RESPAWN_OUTPUT");
            if(string.IsNullOrWhiteSpace(_output)||Directory.Exists(_output)||File.Exists(_output))throw new InvalidDataException("fresh_output_required");
            Directory.CreateDirectory(_output);_outputOwned=true;producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);AddChild(new SourceRenderOrder());
            var profile=AdventureMapProfiles.Find(105,10008)??throw new InvalidDataException("original_map_profile_missing");
            var movement=new AdventureMovementState{CharacterId=1,CharacterGeneration=1,Session="respawn-native-session",Saved=true,GsMap=105,ClientMap=10008,
                PolicyId=profile.Policy,PolicyVersion=profile.Version,NavigationSha256=profile.NavigationHash,Position=new(40,0,50),Destination=new(40,0,50)};
            // The same historical coordinate-stage API used by the visible-loop
            // probe; no map geometry or traversal claim is made here.
            var view=_view=new AdventureView();AddChild(view);view.QaBeginCombatVisual(movement,1,"respawn-native-map");
            var state=Initial();
            Check(view.QaCombatVisualReplyLearned(Read(state),null,movement,1,"respawn-native-map",view.LoadEpoch,null,true),"field40_snapshot_native_publication");
            var camera=GetViewport().GetCamera3D()??throw new InvalidDataException("camera_missing");camera.GlobalPosition=view.QaVisualTarget(105004).GlobalPosition+new Vector3(0,14,0);
            ulong rootId=view.QaRespawnRootId;var first=view.QaCombatActorReferences();
            Check(first.Length==40&&first.Select(a=>a.GetInstanceId()).Distinct().Count()==40,"forty_distinct_actor_instances");
            Check(first.Select(a=>Find<AnimationPlayer>(a).GetInstanceId()).Distinct().Count()==40,"forty_distinct_animation_players");
            var humans=first.Where(a=>a.ModelPath=="res://assets/characters/monster_10019.gltf").ToArray();
            Check(humans.Length==36&&humans.Select(a=>Find<Skeleton3D>(a).GetInstanceId()).Distinct().Count()==36,"thirtysix_distinct_original_humanoid_skeletons");
            Check(first.Select(a=>view.QaVisualLabelNode(a.EntityId).GetInstanceId()).Distinct().Count()==40,"forty_distinct_name_hp_labels");
            var stable=first.Where(a=>a.EntityId!=105004).ToDictionary(a=>a.EntityId,a=>(Actor:a,Animator:Find<AnimationPlayer>(a),Label:view.QaVisualLabelNode(a.EntityId),Text:view.QaVisualLabelNode(a.EntityId).Text));
            ulong started=Time.GetTicksMsec();
            for(int cycle=0;cycle<70;cycle++)
            {
                var old=view.QaVisualTarget(105004);ulong oldId=old.GetInstanceId();var poseBefore=cycle==0?Pose(old):[];
                Check(view.QaRespawnSelect(105004)&&view.SelectedCombatTestTarget is not null,"cycle"+cycle+"_select_old_life");
                var context=CombatTestLearnedExecutionContext.Capture(state,movement.Session,Skills,78)??throw new InvalidDataException("learned_context");
                var cast=Kill(state,movement);Check(view.QaCombatVisualReplyLearned(cast.Item2,cast.Item1,movement,1,"respawn-native-map",view.LoadEpoch,context,true),"cycle"+cycle+"_saved_death_applied");
                var adapter=view.QaVisualAdapter??throw new InvalidDataException("adapter_missing");
                Check(view.LastCombatTestVisualResult is{TargetDeathPlayed:true,TargetReactionPlayed:false,DamageTextShown:true}&&adapter.ActiveFeedbackTextCount>0&&old.Dead&&view.SelectedCombatTestTarget is null,"cycle"+cycle+"_death_and_selection_clear");
                if(cycle==0)
                {
                    ulong start=Time.GetTicksMsec();while(Time.GetTicksMsec()-start<180)await Frame();
                    var poseAfter=Pose(old);Check(poseBefore.Zip(poseAfter,(a,b)=>Math.Abs(a-b)).Max()>.0001f,"original_death_weighted_bone_moves_naturally");
                    _observations.Add(new{kind="original_death_pose",before=poseBefore,after=poseAfter});
                }
                state=Respawn(cast.Item2.State!);
                // Presentation must depend on the complete generation snapshot,
                // even when the optional retained event is no longer available.
                // Empty tail here is an explicit synthetic omission fixture.
                if(cycle==35)state=state with{Combat=state.Combat! with{Events=[]}};
                Check(view.QaCombatVisualReplyLearned(Read(state),null,movement,1,"respawn-native-map",view.LoadEpoch,null,true),"cycle"+cycle+"_saved_respawn_applied");
                var fresh=view.QaVisualTarget(105004);
                Check(fresh.GetInstanceId()!=oldId&&fresh.SourceMeshCount>0&&!fresh.Dead&&fresh.CurrentClip=="idle"&&view.SelectedCombatTestTarget is null,"cycle"+cycle+"_fresh_idle_actor_requires_new_selection");
                Check(view.QaRespawnRootId==rootId&&ReferenceEquals(adapter,view.QaVisualAdapter)&&stable.All(p=>ReferenceEquals(view.QaVisualTarget(p.Key),p.Value.Actor)&&
                    ReferenceEquals(Find<AnimationPlayer>(p.Value.Actor),p.Value.Animator)&&ReferenceEquals(view.QaVisualLabelNode(p.Key),p.Value.Label)&&
                    !p.Value.Actor.Dead&&p.Value.Actor.CurrentClip=="idle"&&p.Value.Label.Text==p.Value.Text),"cycle"+cycle+"_other39_root_adapter_retained");
                Check(adapter.ActiveFeedbackTextCount==0&&adapter.DeathCount==cycle+1,"cycle"+cycle+"_old_generation_feedback_retired");
                bool late=view.QaCombatVisualReplyLearned(cast.Item2 with{WasReplay=true},cast.Item1,movement,1,"respawn-native-map",view.LoadEpoch,context,true);
                Check(!late&&!fresh.Dead&&ReferenceEquals(view.QaVisualTarget(105004),fresh)&&adapter.DeathCount==cycle+1,"cycle"+cycle+"_late_death_replay_does_not_kill_new_life");
                await Frame();await Frame();Check(!GodotObject.IsInstanceValid(old)&&view.QaRespawnActorCount==40&&view.CombatTestActorsReady,"cycle"+cycle+"_old_actor_freed_live_count_bounded");
            }
            _observations.Add(new{kind="repeat_respawn_budget",cycles=70,elapsedWallMs=Time.GetTicksMsec()-started,liveActors=view.QaRespawnActorCount,
                stableOtherActors=stable.Count,deathTransitions=view.QaVisualAdapter!.DeathCount,activeText=view.QaVisualAdapter.ActiveFeedbackTextCount});
            passed=true;
        }
        catch(Exception e){error=e.ToString();}
        finally
        {
            try{if(_view is not null&&GodotObject.IsInstanceValid(_view)){_view.QaClearCombatVisual();_view.QueueFree();}await Frame();await Frame();Check(_view is null||!GodotObject.IsInstanceValid(_view),"whole_respawn_view_released");}
            catch(Exception e){passed=false;error??=e.ToString();}
            var result=new{schema="combat-respawn-native-v1",passed,error,checks=_checks.Count,assertions=_checks,observations=_observations,producer,
                syntheticSnapshots=true,actualServerTimer=false,network=false,renderedPixelsCaptured=false};
            var json=JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true});if(_outputOwned)File.WriteAllText(Path.Combine(_output,"result.json"),json);GD.Print(json);GetTree().Quit(passed?0:1);
        }
    }
}
