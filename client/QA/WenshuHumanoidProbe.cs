using Godot;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Wenshu;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Actual service-produced 26 pages, original converter/book/Capture/five-argument
// receipts. Cast replies and generation transitions are synthetic. Direct native
// actors exercise production presentation only; no TCP, pixels or audible proof.
public partial class WenshuHumanoidProbe : Node3D
{
    private const long Human=105004;
    private const string Female="res://assets/characters/player_unity_10212.gltf";
    private readonly List<string> _checks=[];
    private readonly List<object> _attempts=[],_groups=[],_observations=[];
    private readonly List<string> _failures=[];
    private readonly List<Stage> _stages=[];
    private readonly List<AdventureView> _views=[];
    private CombatTestState _source=null!;
    private CombatTestLearnedExecutionSkill[] _skills=[];
    private AdventureMovementState _movement=null!;
    private string _output="",_inputSha="",_mode="",_group="";
    private bool _ownsOutput;
    private int _nonce,_checkpoint;
    private sealed class Stage
    {
        internal Node3D Root=null!;
        internal ActorView Caster=null!;
        internal Dictionary<long,ActorView> Targets=[];
        internal CombatTestVisualAdapter Adapter=null!;
        internal CombatTestVisualReceipts Receipts=new();
        internal CombatTestViewBinding Binding=null!;
        internal CombatTestState State=null!;
        internal bool Closed;
    }
    private static IEnumerable<Node> Nodes(Node root)
    {yield return root;foreach(Node child in root.GetChildren())foreach(var n in Nodes(child))yield return n;}
    private static bool Live(Node? n)=>n is not null&&GodotObject.IsInstanceValid(n)&&n.IsInsideTree()&&!n.IsQueuedForDeletion();
    private static string Hash(byte[] raw)=>Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant();
    private static byte[] ReadBounded(string path,int limit)
    {using var file=File.OpenRead(path);if(file.Length>limit)throw new InvalidDataException("input_bound");using var m=new MemoryStream();var buffer=new byte[65536];int n;while((n=file.Read(buffer,0,Math.Min(buffer.Length,limit+1-(int)m.Length)))>0){m.Write(buffer,0,n);if(m.Length>limit)throw new InvalidDataException("input_grew");}return m.ToArray();}
    private static float[] V(Vector3 v)=>[v.X,v.Y,v.Z];
    private static float[] Q(Quaternion v)=>[v.X,v.Y,v.Z,v.W];
    private static (Skeleton3D Skeleton,int Bone) Arm(ActorView actor)
    {var found=Nodes(actor).OfType<Skeleton3D>().Select(s=>(Skeleton:s,Bone:s.FindBone("Bip001 L UpperArm"))).Where(x=>x.Bone>=0).ToArray();return found.Length==1?found[0]:throw new InvalidDataException("weighted_arm_missing");}
    private static WenshuUnityVisuals Module(Stage s)=>Nodes(s.Adapter).OfType<WenshuUnityVisuals>().Single();
    private static AudioStreamPlayer? Sound(WenshuUnityVisuals m)=>Nodes(m).OfType<AudioStreamPlayer>().SingleOrDefault(n=>!n.IsQueuedForDeletion());
    private static Action? OwnerExit(WenshuUnityVisuals m)=>(Action?)typeof(WenshuUnityVisuals).GetField("_ownerExit",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(m);
    private async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
    private async Task Wait(double seconds){ulong start=Time.GetTicksMsec();while(Time.GetTicksMsec()-start<seconds*1000)await Frame();}
    private void Check(bool value,string label)
    {_attempts.Add(new{group=_group,label,passed=value});if(!value){_failures.Add(_group+":"+label);Checkpoint("assertion_failed");throw new InvalidDataException(label);}_checks.Add(label);GD.Print("PASS WENSHU_HUMANOID "+label);}
    private void Checkpoint(string phase)
    {
        if(!_ownsOutput)return;
        using var file=new FileStream(Path.Combine(_output,$"checkpoint-{++_checkpoint:D3}.json"),FileMode.CreateNew,System.IO.FileAccess.Write,FileShare.Read);
        JsonSerializer.Serialize(file,new{phase,mode=_mode,group=_group,inputSha256=_inputSha,assertions=_checks,attempts=_attempts,groups=_groups,observations=_observations,failures=_failures});file.Flush(true);
    }
    private async Task Close(Stage s)
    {if(s.Closed)return;s.Closed=true;s.Adapter.Invalidate();s.Receipts.Retire();s.Root.QueueFree();await Frame();await Frame();if(GodotObject.IsInstanceValid(s.Root))throw new InvalidDataException("stage_not_released");}
    private async Task CloseView(AdventureView view)
    {if(!GodotObject.IsInstanceValid(view))return;view.QaClearCombatVisual();view.QueueFree();await Frame();await Frame();if(GodotObject.IsInstanceValid(view))throw new InvalidDataException("view_not_released");}
    private async Task Group(string name,Func<Task> action)
    {
        _group=name;int first=_stages.Count,firstView=_views.Count,failures=_failures.Count;string? error=null;
        try{await action();}catch(Exception e){error=e.ToString();_failures.Add(name+":"+e);}
        bool clean=true;
        try{foreach(var stage in _stages.Skip(first))await Close(stage);foreach(var view in _views.Skip(firstView))await CloseView(view);}catch(Exception e){clean=false;error??=e.ToString();_failures.Add(name+":cleanup:"+e);}
        _groups.Add(new{name,passed=failures==_failures.Count,cleanupComplete=clean,error});Checkpoint("group_finished");
        // Never let a dirty group contaminate a later claimed independent case.
        if(!clean)throw new InvalidDataException("cleanup_blocks_following_group");
    }
    private void LoadActualBook()
    {
        byte[] raw=ReadBounded(OS.GetEnvironment("JIANXIA_WENSHU_HUMANOID_INPUT"),8*1024*1024);_inputSha=Hash(raw);
        if(_inputSha!=OS.GetEnvironment("JIANXIA_WENSHU_HUMANOID_INPUT_SHA256"))throw new InvalidDataException("exact_parent_input_sha_required");
        using var doc=JsonDocument.Parse(raw);var root=doc.RootElement;
        if(root.GetProperty("schema").GetString()!="combat-skill-source-pages-v1"||!root.GetProperty("passed").GetBoolean())throw new InvalidDataException("host_artifact_not_passed");
        string session=root.GetProperty("movementSession").GetString()!;var pages=new CombatTestSkillPageBuffer();CombatTestState? first=null;int count=0;
        foreach(var row in root.GetProperty("pages").EnumerateArray())
        {
            byte[] payload=Convert.FromBase64String(row.GetProperty("payloadBase64").GetString()!);
            if(row.GetProperty("opcode").GetInt32()!=CombatTestOp.Reply||payload.Length>FrameCodec.MaxPayload||Hash(payload)!=row.GetProperty("sha256").GetString()||
                !CombatTestEnvelope.TryReply(new Packet(CombatTestOp.Reply,payload),out var reply)||!reply.Accepted||!reply.Saved||reply.WasReplay||reply.State is not {} state)
                throw new InvalidDataException("actual_host_page");
            first??=state;count++;
            if(!pages.Observe(new(state.CharacterId,state.Generation,session,state.SkillCatalogSha256,state.LearnedSkillsSha256,state.SkillPage,state.SkillPageCount,state.LearnedSkillCount,state.Skills.Select(BusinessMain.QaSourceIdentitySkillView).ToArray())))throw new InvalidDataException("whole_page_buffer");
        }
        if(first is null||count!=26||pages.ReceivedPages!=26||pages.Complete is not {} complete||complete.Count!=1245)throw new InvalidDataException("complete_actual_host_book");
        var book=new CombatTestSkillBook();if(!book.Observe(new(first.CharacterId,first.Generation,first.Revision,session,true,0,complete)))throw new InvalidDataException("original_book");
        _skills=book.Snapshot!.Skills.Select(s=>new CombatTestLearnedExecutionSkill(s.SkillId,s.Level,s.MaximumExecutableLevel,s.Supported,s.Passive,s.ExecutionKind,s.WeaponRequirementMask,s.SourceClientSkillId)).ToArray();
        byte[] movement=Convert.FromBase64String(root.GetProperty("movementPayloadBase64").GetString()!);
        if(movement.Length>FrameCodec.MaxPayload||Hash(movement)!=root.GetProperty("movementSha256").GetString())throw new InvalidDataException("movement_sha");
        _movement=WireJson.Decode<AdventureMovementState>(movement);_source=first;
        if(first.Map!=105||first.Combat is null||_movement.GsMap!=105||!_movement.Saved||_movement.CharacterId!=first.CharacterId||_movement.CharacterGeneration!=first.Generation||_movement.Session!=session)throw new InvalidDataException("real_field_identity");
        Check(_skills.Single(s=>s.SkillId==39).SourceClientSkillId==11073&&_skills.Single(s=>s.SkillId==35).SourceClientSkillId==11069&&_skills.Single(s=>s.SkillId==36).SourceClientSkillId==11070,"actual_26_pages_1245_book_source_triplet");
        Check(CombatTestLearnedExecutionContext.Capture(first,session,_skills,39) is not null&&CombatTestLearnedExecutionContext.Capture(first,session,_skills.Take(48).ToArray(),39) is null,"original_complete_context_only");
    }
    private Stage NewStage(string caster=TrainingAssets.Model,long[]? ids=null,CombatTestState? state=null,SourceModelLoader? targetLoader=null)
    {
        state??=_source;ids??=[Human];var s=new Stage{Root=new Node3D(),State=state};AddChild(s.Root);_stages.Add(s);
        s.Binding=new(1,_stages.Count,state.CharacterId,state.Generation,_movement.Session,"wenshu-human-"+_stages.Count,105,10008);
        s.Caster=new ActorView();s.Root.AddChild(s.Caster);s.Caster.Initialize(state.CharacterId,"",caster,Colors.White,true);s.Caster.UpdateState(new(-.6f,0,0),false,false,true);
        int index=0;foreach(long id in ids)
        {var row=state.Combat!.Monsters.Single(m=>m.EntityId==id);var a=new ActorView();s.Root.AddChild(a);a.Initialize(checked((uint)id),"","res://assets/characters/"+row.ModelResource+".gltf",Colors.White,true,targetLoader);a.UpdateState(new(index++*1.1f,0,0),false,false,true);s.Targets.Add(id,a);}
        s.Root.AddChild(new Camera3D{Current=true,Projection=Camera3D.ProjectionType.Orthogonal,Size=5,Near=.001f,Far=30,Position=new(0,14,0),RotationDegrees=new(-90,0,0)});
        s.Adapter=new CombatTestVisualAdapter();s.Root.AddChild(s.Adapter);
        if(!s.Receipts.Bind(s.Binding)||!s.Receipts.ObserveSnapshot(s.Binding,state)||!s.Adapter.Activate(s.Binding,state.Combat!.Epoch))throw new InvalidDataException("strict_baseline");
        return s;
    }
    private (CombatTestActionRequest Request,CombatTestReply Reply) Cast(CombatTestState before,long targetId,bool miss=false,bool lethal=false)
    {
        var old=before.Combat!;var target=old.Monsters.Single(m=>m.EntityId==targetId);string nonce=(++_nonce).ToString("x32");int hp=lethal?0:miss?target.Hp:target.Hp-25,mana=before.Mana-1;
        var q=new CombatTestActionRequest{RequestId=nonce,OperationId=nonce,Action="cast-skill",Generation=before.Generation,ExpectedActorRevision=before.ActorRevision,ExpectedPlayerRevision=before.PlayerRevision,ExpectedTestRevision=before.Revision,MovementSession=_movement.Session,CombatEpoch=old.Epoch,SkillId=39,SkillLevel=1,TargetId=targetId,TargetGeneration=target.Generation,ExpectedTargetRevision=target.Revision};
        var events=new List<CombatTestCombatEvent>();void Add(string kind,int damage,int from,int to)=>events.Add(new(old.LastEventId+events.Count+1,nonce,kind,39,1,targetId,target.Generation,damage,from,to,before.Hp,before.Hp,before.Mana,mana,old.ServerTimeMs+1000));
        Add("Cast",0,target.Hp,target.Hp);Add(miss?"Miss":"Damage",miss?0:target.Hp-hp,target.Hp,hp);if(!miss)Add("Hurt",0,hp,hp);if(lethal)Add("Death",0,0,0);Add("Completed",0,hp,hp);
        return(q,new(){RequestId=nonce,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=before with{ActorRevision=before.ActorRevision+1,PlayerRevision=before.PlayerRevision+1,Revision=before.Revision+1,Mana=mana,Combat=old with{LastEventId=events[^1].EventId,Events=events,ServerTimeMs=old.ServerTimeMs+1000,Monsters=old.Monsters.Select(m=>m.EntityId==targetId?m with{Revision=m.Revision+1,Hp=hp,Lifecycle=hp==0?"dead":"alive"}:m).ToArray()}}});
    }
    private CombatTestVisualResult Deliver(Stage s,(CombatTestActionRequest Request,CombatTestReply Reply) op,ActorView? overrideTarget=null)
    {
        var context=CombatTestLearnedExecutionContext.Capture(s.State,_movement.Session,_skills,39)??throw new InvalidDataException("actual_page_context");
        if(!s.Receipts.TryConsume(s.Binding,op.Reply,op.Request,context,out var batch))throw new InvalidDataException("strict_receipt:"+s.Receipts.Diagnostic);
        var target=overrideTarget??s.Targets[op.Request.TargetId];var result=s.Adapter.Play(batch,s.Caster,s.State.Generation,target,op.Request.TargetGeneration);
        s.State=op.Reply.State!;var row=s.State.Combat!.Monsters.Single(m=>m.EntityId==op.Request.TargetId);target.UpdateState(target.Position,false,row.Hp==0,true);
        Observe("receipt",s,result);return result;
    }
    private void Observe(string phase,Stage s,CombatTestVisualResult? r=null)
    {
        var m=Nodes(s.Adapter).OfType<WenshuUnityVisuals>().SingleOrDefault();var sound=m is null?null:Sound(m);var impact=m?.ImpactForInspection;
        _observations.Add(new{group=_group,phase,stage=s.Binding.MapEpoch,sourceClientSkillId=r?.Receipt.SourceClientSkillId,
            targetId=r?.Receipt.TargetId,targetGeneration=r?.Receipt.TargetGeneration,firstEvent=r?.Receipt.FirstEventId,lastEvent=r?.Receipt.LastEventId,
            cast=r?.CastPlayed,impact=r?.ImpactPlayed,hurt=r?.TargetReactionPlayed,death=r?.TargetDeathPlayed,damageText=r?.DamageTextShown,missText=r?.MissTextShown,diagnostic=r?.Diagnostic,
            s.Adapter.ChantCount,s.Adapter.ImpactCount,s.Adapter.HitSoundCount,s.Adapter.HurtCount,s.Adapter.DeathCount,s.Adapter.DamageTextCount,s.Adapter.MissTextCount,s.Adapter.ActiveVisualCount,
            activeSound=m?.ActiveSoundCount??0,soundPlaying=sound?.Playing??false,streamLength=sound?.Stream?.GetLength(),soundPath=WenshuUnityVisuals.HitSoundPath,
            owner=m?.LogicalOwner,ownerExitBound=m is not null&&OwnerExit(m) is not null,impactAge=impact?.Age,
            actors=s.Targets.Select(p=>new{id=p.Key,instance=p.Value.GetInstanceId().ToString(),model=p.Value.ModelPath,clip=p.Value.CurrentClip,dead=p.Value.Dead,position=V(p.Value.Position)}).ToArray()});Checkpoint(phase);
    }
    private async Task Nonlethal()
    {
        var s=NewStage();var target=s.Targets[Human];var socket=target.ResolveSourceSocket("$hit/1")!;
        Check(socket.Position.DistanceTo(new(0,.642f,0))<.00001f,"human_own_hit1_0642_before_cast");
        var op=Cast(s.State,Human);var r=Deliver(s,op);var m=Module(s);var sound=Sound(m)!;var impact=m.ImpactForInspection!;var sampler=m.AnimationForInspection!;
        Check(r is{CastPlayed:true,ImpactPlayed:true,TargetReactionPlayed:true,TargetDeathPlayed:false,DamageTextShown:true},"nonlethal_strict_saved_layers_started");
        Check(sampler.BoundTrackCount==123&&ReferenceEquals(impact.GetParent(),socket)&&impact.Position==Vector3.Zero&&impact.GlobalBasis.IsEqualApprox(Basis.Identity),"own_123_tracks_and_human_original_socket_root");
        Check(sound.Stream is AudioStreamOggVorbis&&sound.Stream.GetLength()>0&&sound.Playing&&m.ActiveSoundCount==1&&s.Adapter.HitSoundCount==1,"own_wscyt_stream_started_once");
        var a=Arm(target);var casterArm=Arm(s.Caster);var pose0=a.Skeleton.GetBonePoseRotation(a.Bone);var castPose0=casterArm.Skeleton.GetBonePoseRotation(casterArm.Bone);
        double? chantAge=null,impactAge=null;bool chantDone=false,impactDone=false,soundFinished=false;
        sampler.TreeExiting+=()=>{chantAge=sampler.Age;chantDone=sampler.Finished;};impact.TreeExiting+=()=>{impactAge=impact.Age;impactDone=impact.Finished;};sound.Finished+=()=>soundFinished=true;
        int maxLayers=impact.VisibleCount;ulong begin=Time.GetTicksMsec();
        while(Time.GetTicksMsec()-begin<170){if(Live(impact))maxLayers=Math.Max(maxLayers,impact.VisibleCount);await Frame();}
        var poseMid=a.Skeleton.GetBonePoseRotation(a.Bone);var castPoseMid=casterArm.Skeleton.GetBonePoseRotation(casterArm.Bone);
        Check(pose0!=poseMid&&castPose0!=castPoseMid&&s.Adapter.ActiveFeedbackTextCount>0,"natural_caster_and_weighted_hurt_pose_change_with_text");
        while(Time.GetTicksMsec()-begin<1900){if(Live(impact))maxLayers=Math.Max(maxLayers,impact.VisibleCount);await Frame();}
        _observations.Add(new{group=_group,phase="natural_tail",chantAge,impactAge,chantDone,impactDone,soundFinished,maxLayers,wallMs=Time.GetTicksMsec()-begin,
            hurtStart=Q(pose0),hurtMiddle=Q(poseMid),castStart=Q(castPose0),castMiddle=Q(castPoseMid),activeVisual=s.Adapter.ActiveVisualCount,activeSound=m.ActiveSoundCount,activeText=s.Adapter.ActiveFeedbackTextCount});Checkpoint("natural_tail");
        Check(maxLayers==4&&chantDone&&chantAge>=1&&impactDone&&impactAge>=1.5,"all_four_layers_and_exact_natural_tails_observed");
        Check(soundFinished&&m.ActiveSoundCount==0&&s.Adapter.ActiveVisualCount==0&&s.Adapter.ActiveFeedbackTextCount==0&&target.CurrentClip=="idle","natural_audio_visual_text_retire");
    }
    private async Task Lethal()
    {
        var s=NewStage();var r=Deliver(s,Cast(s.State,Human,lethal:true));var target=s.Targets[Human];var m=Module(s);var impact=m.ImpactForInspection!;
        Check(r is{CastPlayed:true,ImpactPlayed:true,TargetReactionPlayed:false,TargetDeathPlayed:true,DamageTextShown:true}&&target.Dead&&target.CurrentClip=="death","lethal_real_death_without_overwritten_hurt");
        Check(s.Adapter.HitSoundCount==1&&m.ActiveSoundCount==1,"lethal_own_sound_once");
        var a=Arm(target);var first=a.Skeleton.GetBonePoseRotation(a.Bone);double? endAge=null;impact.TreeExiting+=()=>endAge=impact.Age;
        await Wait(.17);var middle=a.Skeleton.GetBonePoseRotation(a.Bone);Observe("after_death",s,r);
        Check(first!=middle&&Live(impact)&&!impact.Finished&&impact.Age>0&&impact.Age<1.5,"death_pose_moves_impact_survives_death");
        await Wait(1.6);_observations.Add(new{group=_group,phase="lethal_tail",endAge,first=Q(first),middle=Q(middle),activeVisual=s.Adapter.ActiveVisualCount,activeSound=m.ActiveSoundCount});Checkpoint("lethal_tail");
        Check(endAge>=1.5&&s.Adapter.ActiveVisualCount==0&&m.ActiveSoundCount==0&&s.Adapter.DeathCount==1,"lethal_impact_finishes_naturally_once");
    }
    private async Task Miss()
    {
        var s=NewStage();var r=Deliver(s,Cast(s.State,Human,miss:true));var m=Module(s);
        Check(r is{CastPlayed:true,ImpactPlayed:false,TargetReactionPlayed:false,TargetDeathPlayed:false,DamageTextShown:false,MissTextShown:true},"miss_cast_and_miss_text_only");
        Check(m.ImpactCount==0&&m.HitSoundCount==0&&Sound(m) is null&&s.Targets[Human].CurrentClip=="idle","miss_has_no_hit_nodes_or_borrowed_sound");
        await Wait(1.2);Observe("miss_tail",s,r);Check(s.Adapter.ActiveVisualCount==0&&s.Adapter.ActiveFeedbackTextCount==0,"miss_natural_retirement");
    }
    private CombatTestState Forty()
    {
        var original=_source.Combat!;var human=original.Monsters.Single(m=>m.EntityId==Human);
        var rows=Enumerable.Range(1,40).Select(i=>{
            long id=105000+i;if(!CombatTestDeployment.TryBinding(CombatTestDeployment.HumanoidField,id,out var template,out var key,out var model))throw new InvalidDataException("field_binding");
            return(original.Monsters.SingleOrDefault(m=>m.EntityId==id)??human) with{EntityId=id,TemplateKey=template,SourceKey=key,Name=template,ModelResource=model,Position=new(40+(i%8)*1.6f,0,48+(i/8)*1.6f)};}).ToArray();
        return _source with{Combat=original with{DeploymentId=CombatTestDeployment.HumanoidField,Monsters=rows}};
    }
    private async Task Multiple()
    {
        var state=Forty();var ids=state.Combat!.Monsters.Select(m=>m.EntityId).ToArray();var s=NewStage(ids:ids,state:state);
        // Empty coordinate stage intentionally re-centers the selected target.
        Vector3 center=s.Targets[Human].Position;foreach(var actor in s.Targets.Values)actor.UpdateState(actor.Position-center,false,false,true);
        var humans=new long[]{Human,105006,105007}.Select(id=>s.Targets[id]).ToArray();var animations=humans.Select(a=>Nodes(a).OfType<AnimationPlayer>().Single()).ToArray();var bones=humans.Select(Arm).ToArray();
        Check(s.Targets.Count==40&&s.Targets.Values.Select(a=>a.GetInstanceId()).Distinct().Count()==40&&s.Targets.Values.Count(a=>a.ModelPath==WenshuImpactTargets.HumanoidModel)==36,"field40_and_36_humanoid_actual_instances");
        Check(animations.Select(a=>a.GetInstanceId()).Distinct().Count()==3&&bones.Select(a=>a.Skeleton.GetInstanceId()).Distinct().Count()==3,"three_humanoids_independent_animation_and_skeleton");
        // Idle motion is permitted. Freeze only the two controls at their sampled
        // idle poses so a changed pose can only come from wrong-target mutation.
        for(int i=1;i<3;i++){animations[i].Pause();humans[i].SetProcess(false);}
        var before=bones.Select(a=>a.Skeleton.GetBonePoseRotation(a.Bone)).ToArray();var oldHp=s.State.Combat!.Monsters.ToDictionary(m=>m.EntityId,m=>m.Hp);
        var r=Deliver(s,Cast(s.State,Human));await Wait(.17);var after=bones.Select(a=>a.Skeleton.GetBonePoseRotation(a.Bone)).ToArray();var impact=Module(s).ImpactForInspection!;
        Observe("isolated_instances",s,r);_observations.Add(new{group=_group,phase="three_pose",ids=new long[]{Human,105006,105007},actors=humans.Select(a=>a.GetInstanceId().ToString()).ToArray(),animations=animations.Select(a=>a.GetInstanceId().ToString()).ToArray(),before=before.Select(Q).ToArray(),after=after.Select(Q).ToArray()});Checkpoint("three_pose");
        Check(r.ImpactPlayed&&r.TargetReactionPlayed&&before[0]!=after[0]&&before[1]==after[1]&&before[2]==after[2],"selected_humanoid_only_pose_changes");
        Check(ReferenceEquals(impact.GetParent(),humans[0].ResolveSourceSocket("$hit/1"))&&humans.Skip(1).All(a=>!Nodes(a).OfType<WenshuMeshImpact>().Any()&&a.CurrentClip=="idle"&&!a.Dead),"impact_parent_and_other_instances_untouched");
        Check(s.State.Combat!.Monsters.All(m=>m.Hp==oldHp[m.EntityId]-(m.EntityId==Human?25:0))&&s.Adapter.HurtCount==1&&s.Adapter.DamageTextCount==1,"single_target_hp_and_feedback_among_forty");
        await Wait(1.6);Check(s.Adapter.ActiveVisualCount==0&&Module(s).ActiveSoundCount==0,"forty_scene_selected_effect_natural_tail");await Close(s);
        await FieldRespawn();
    }
    private async Task FieldRespawn()
    {
        var state=Forty();const string map="wenshu-original-view-field40";
        var view=new AdventureView();AddChild(view);_views.Add(view);view.QaBeginCombatVisual(_movement,1,map);
        CombatTestReply Read(CombatTestState value)=>new(){RequestId=(++_nonce).ToString("x32"),RequestOpcode=CombatTestOp.StateRequest,Accepted=true,Saved=true,State=value};
        Check(view.QaCombatVisualReplyLearned(Read(state),null,_movement,1,map,view.LoadEpoch,null,true),"original_adventure_field40_snapshot_applies");
        var camera=GetViewport().GetCamera3D()??throw new InvalidDataException("actual_view_camera");camera.GlobalPosition=view.QaVisualTarget(Human).GlobalPosition+new Vector3(0,14,0);
        var actors=state.Combat!.Monsters.ToDictionary(m=>m.EntityId,m=>view.QaVisualTarget(m.EntityId));var old=actors[Human];ulong oldId=old.GetInstanceId();
        var kill=Cast(state,Human,lethal:true);var context=CombatTestLearnedExecutionContext.Capture(state,_movement.Session,_skills,39)!;
        Check(view.QaCombatVisualReplyLearned(kill.Reply,kill.Request,_movement,1,map,view.LoadEpoch,context,true)&&view.LastCombatTestVisualResult is{CastPlayed:true,ImpactPlayed:true,TargetDeathPlayed:true,DamageTextShown:true},"original_adventure_39_death_keeps_impact_and_sound");
        var adapter=view.QaVisualAdapter!;var module=Nodes(adapter).OfType<WenshuUnityVisuals>().Single();var sound=Sound(module)!;var impact=module.ImpactForInspection!;
        Check(sound.Playing&&impact.Age<1.5&&module.ActiveSoundCount==1,"original_adventure_pre_respawn_own_sound_live");
        var after=kill.Reply.State!;var combat=after.Combat!;var dead=combat.Monsters.Single(m=>m.EntityId==Human);long time=combat.ServerTimeMs+CombatTestDeployment.FieldRespawnDelayMs;
        var born=new CombatTestCombatEvent(combat.LastEventId+1,(++_nonce).ToString("x32"),"Respawn",0,0,Human,dead.Generation+1,0,0,dead.MaxHp,after.Hp,after.Hp,after.Mana,after.Mana,time);
        state=after with{Revision=after.Revision+1,Combat=combat with{LastEventId=born.EventId,ServerTimeMs=time,Events=combat.Events.Append(born).TakeLast(CombatTestDeployment.FieldEventTail).ToArray(),Monsters=combat.Monsters.Select(m=>m.EntityId==Human?m with{Generation=m.Generation+1,Revision=m.Revision+1,Hp=m.MaxHp,Lifecycle="alive"}:m).ToArray()}};
        Check(view.QaCombatVisualReplyLearned(Read(state),null,_movement,1,map,view.LoadEpoch,null,true),"original_adventure_respawn_snapshot_applies");
        var fresh=view.QaVisualTarget(Human);
        _observations.Add(new{group=_group,phase="view_respawn",oldId=oldId.ToString(),newId=fresh.GetInstanceId().ToString(),activeSound=module.ActiveSoundCount,soundPlaying=sound.Playing,impactFinished=impact.Finished,sameAdapter=ReferenceEquals(adapter,view.QaVisualAdapter),unchangedOtherActors=actors.Where(p=>p.Key!=Human).Count(p=>ReferenceEquals(p.Value,view.QaVisualTarget(p.Key))),generation=state.Combat!.Monsters.Single(m=>m.EntityId==Human).Generation});Checkpoint("view_respawn");
        Check(oldId!=fresh.GetInstanceId()&&!fresh.Dead&&fresh.CurrentClip=="idle"&&ReferenceEquals(adapter,view.QaVisualAdapter)&&actors.Where(p=>p.Key!=Human).All(p=>ReferenceEquals(p.Value,view.QaVisualTarget(p.Key))),"original_adventure_replaces_only_new_life_actor");
        Check(!sound.Playing&&module.ActiveSoundCount==0&&impact.Finished&&OwnerExit(module) is null,"original_adventure_generation_retirement_stops_sound_immediately");
        await Frame();await Frame();Check(!GodotObject.IsInstanceValid(old)&&!GodotObject.IsInstanceValid(sound)&&!GodotObject.IsInstanceValid(impact),"original_adventure_old_life_nodes_freed");
        var next=Cast(state,Human);context=CombatTestLearnedExecutionContext.Capture(state,_movement.Session,_skills,39)!;
        Check(view.QaCombatVisualReplyLearned(next.Reply,next.Request,_movement,1,map,view.LoadEpoch,context,true)&&view.LastCombatTestVisualResult is{CastPlayed:true,ImpactPlayed:true,TargetReactionPlayed:true,DamageTextShown:true}&&module.HitSoundCount==2&&module.ActiveSoundCount==1,"original_adventure_new_generation_39_starts_once");
        await CloseView(view);
    }
    private async Task Retirement()
    {
        var s=NewStage();var original=Cast(s.State,Human);var r=Deliver(s,original);var m=Module(s);var context=CombatTestLearnedExecutionContext.Capture(_source,_movement.Session,_skills,39)!;
        Check(!s.Receipts.TryConsume(s.Binding,original.Reply with{WasReplay=true},original.Request,context,out _)&&s.Adapter.HitSoundCount==1,"replay_receipt_does_not_reenter_adapter");
        var duplicate=s.Adapter.Play(r.Receipt,s.Caster,s.State.Generation,s.Targets[Human],1);
        var wrongGeneration=s.Adapter.Play(r.Receipt with{TargetGeneration=2},s.Caster,s.State.Generation,s.Targets[Human],1);
        var wrongEpoch=s.Adapter.Play(r.Receipt with{CombatEpoch=new string('e',32)},s.Caster,s.State.Generation,s.Targets[Human],1);
        Check(!duplicate.ImpactPlayed&&!wrongGeneration.ImpactPlayed&&!wrongEpoch.ImpactPlayed&&s.Adapter.HitSoundCount==1&&s.Adapter.DamageTextCount==1,"duplicate_wrong_generation_and_epoch_have_no_layers");
        var oldSound=Sound(m)!;var oldImpact=m.ImpactForInspection!;s.Adapter.RetireTarget(Human,1);Observe("explicit_retirement",s,r);
        Check(!oldSound.Playing&&m.ActiveSoundCount==0&&oldImpact.Finished&&OwnerExit(m) is null,"retire_target_stops_sound_impact_and_unbinds");
        await Close(s);
        var newState=_source with{Combat=_source.Combat! with{Monsters=_source.Combat!.Monsters.Select(t=>t with{Generation=2,Revision=t.Revision+1}).ToArray()}};
        var fresh=NewStage(state:newState);var newResult=Deliver(fresh,Cast(fresh.State,Human));
        Check(newResult.Receipt.TargetGeneration==2&&newResult.ImpactPlayed&&Module(fresh).HitSoundCount==1&&!ReferenceEquals(s.Targets[Human],fresh.Targets[Human]),"new_generation_has_new_actor_and_new_sound");await Close(fresh);
        async Task ExitActor(bool caster)
        {
            var x=NewStage();Deliver(x,Cast(x.State,Human));var module=Module(x);var callback=OwnerExit(module)!;
            // Capture the real first Begin closure, then supersede it with a
            // second actual receipt while both Actor instances are still live.
            var later=Deliver(x,Cast(x.State,Human));var sound=Sound(module)!;var impact=module.ImpactForInspection!;var owner=module.LogicalOwner;callback();
            Observe("stale_callback_after_new_owner",x,later);
            Check(later.ImpactPlayed&&module.LogicalOwner==owner&&module.Active&&sound.Playing&&!impact.Finished&&module.HitSoundCount==2,
                caster?"old_caster_callback_cannot_stop_new_owner":"old_target_callback_cannot_stop_new_owner");
            var actor=caster?x.Caster:x.Targets[Human];var parent=actor.GetParent();
            parent.RemoveChild(actor);parent.AddChild(actor); // no awaited Process between these two calls
            Observe(caster?"caster_same_frame_exit":"target_same_frame_exit",x);
            Check(!sound.Playing&&module.ActiveSoundCount==0&&module.ActiveNodeCount==0&&impact.Finished&&OwnerExit(module) is null,
                caster?"same_frame_caster_exit_readd_stops_exact_owner":"same_frame_target_exit_readd_stops_exact_owner");
            await Frame();await Frame();
            Check(!GodotObject.IsInstanceValid(sound)&&!GodotObject.IsInstanceValid(impact),caster?"caster_exit_no_next_frame_residue":"target_exit_no_next_frame_residue");
            // ActorView destroys source mesh registrations on real exit. Never
            // pretend that re-adding that retired Actor makes it a new valid life.
            x.Adapter.Invalidate();Check(OwnerExit(module) is null&&module.ActiveSoundCount==0,
                caster?"caster_group_cleanup_unbinds_and_stops":"target_group_cleanup_unbinds_and_stops");await Close(x);
        }
        await ExitActor(false);await ExitActor(true);
        var exiting=NewStage();Deliver(exiting,Cast(exiting.State,Human));var exitingModule=Module(exiting);var exitingSound=Sound(exitingModule)!;var exitingImpact=exitingModule.ImpactForInspection!;
        exitingModule.GetParent().RemoveChild(exitingModule); // real wrapper _ExitTree, before next Process
        Check(OwnerExit(exitingModule) is null&&!exitingSound.Playing&&exitingModule.ActiveSoundCount==0&&exitingImpact.Finished,"wrapper_exit_unbinds_owner_and_stops_all_layers");
        await Frame();await Frame();Check(!GodotObject.IsInstanceValid(exitingModule)&&!GodotObject.IsInstanceValid(exitingSound)&&!GodotObject.IsInstanceValid(exitingImpact),"wrapper_exit_has_no_residual_nodes");await Close(exiting);
    }
    private async Task Anchors()
    {
        var wrong=NewStage(ids:[105005]);var unsupported=Deliver(wrong,Cast(wrong.State,105005));
        Check(unsupported.CastPlayed&&!unsupported.ImpactPlayed&&unsupported.TargetReactionPlayed&&unsupported.DamageTextShown&&wrong.Adapter.HitSoundCount==0,"other_model_no_borrowed_human_impact_keeps_feedback");await Close(wrong);
        async Task Changed(string name,Action<ActorView,Node3D> mutate)
        {
            var s=NewStage();var target=s.Targets[Human];var socket=target.ResolveSourceSocket("$hit/1")!;mutate(target,socket);
            var r=Deliver(s,Cast(s.State,Human));var m=Module(s);Observe(name,s,r);
            Check(r.CastPlayed&&!r.ImpactPlayed&&r.TargetReactionPlayed&&r.DamageTextShown&&m.HitSoundCount==0&&m.ImpactCount==0&&m.Diagnostic.StartsWith("source_impact_failed:",StringComparison.Ordinal),name+"_rejects_fx_keeps_feedback");
            Check(!m.ShowImpact(m.LogicalOwner)&&m.HitSoundCount==0,name+"_one_attempt_no_retry");await Close(s);
        }
        await Changed("rabbit_offset",(_,socket)=>socket.Position=new(0,.0394f,0));
        await Changed("missing_socket",(_,socket)=>socket.Free());
        await Changed("reparented_socket",(actor,socket)=>socket.Reparent(actor,false));
        await Changed("scaled_target",(actor,_)=>actor.SetSourceScale(2));
        await Changed("changed_projection",(actor,_)=>actor.GetNode<Node3D>("SourceProjectionPose").RotationDegrees=Vector3.Zero);
        string root=ProjectSettings.GlobalizePath("res://assets/characters/");string output=Path.Combine(_output,"wrong-loaded-path");Directory.CreateDirectory(Path.Combine(output,"textures"));
        var gltf=JsonNode.Parse(ReadBounded(Path.Combine(root,"monster_10019.gltf"),8*1024*1024))!.AsObject();
        var images=gltf["images"]!.AsArray();if(images.Count!=1)throw new InvalidDataException("humanoid_source_image_count");
        string original=images[0]!["uri"]!.GetValue<string>();images[0]!["uri"]="textures/0000000000000000.png";
        File.WriteAllText(Path.Combine(output,"monster_10019.gltf"),gltf.ToJsonString());File.WriteAllBytes(Path.Combine(output,"monster_10019.bin"),ReadBounded(Path.Combine(root,"monster_10019.bin"),32*1024*1024));
        File.WriteAllBytes(Path.Combine(output,"textures/0000000000000000.png"),ReadBounded(Path.Combine(root,original),16*1024*1024));
        File.WriteAllText(Path.Combine(output,"manifest.json"),"{\"models\":[{\"scene\":\"res://assets/characters/monster_10019.gltf\"}]}");
        using var loader=new SourceModelLoader(1,8*1024*1024,output);var pathStage=NewStage(targetLoader:loader);var pathResult=Deliver(pathStage,Cast(pathStage.State,Human));
        Check(pathResult.CastPlayed&&!pathResult.ImpactPlayed&&pathResult.TargetReactionPlayed&&pathResult.DamageTextShown&&pathResult.Diagnostic.Contains("wenshu_original_socket_asset_closure",StringComparison.Ordinal),"loaded_wrong_dependency_path_rejected_without_digest_gate");
        Check(Module(pathStage).HitSoundCount==0&&Module(pathStage).ImpactCount==0,"wrong_dependency_no_sound_or_partial_effect");await Close(pathStage);
    }
    private async Task SoundNegative()
    {
        string path=ProjectSettings.GlobalizePath("res://"+WenshuUnityVisuals.HitSoundPath);
        bool missing=_mode=="sound-missing";
        Check(missing?!File.Exists(path):ReadBounded(path,32768).SequenceEqual("not-an-ogg\n"u8.ToArray()),"sound_variant_exact_missing_or_invalid_input");
        var s=NewStage();var op=Cast(s.State,Human);var r=Deliver(s,op);var m=Module(s);
        Check(r.CastPlayed&&!r.ImpactPlayed&&r.TargetReactionPlayed&&r.DamageTextShown&&r.Diagnostic.StartsWith("source_impact_failed:",StringComparison.Ordinal),"bad_sound_rejects_partial_fx_keeps_saved_feedback");
        Check(m.HitSoundCount==0&&m.ImpactCount==0&&m.ActiveSoundCount==0&&m.ImpactForInspection is null&&Sound(m) is null,"bad_sound_no_half_created_hit_or_audio");
        Check(!m.ShowImpact(m.LogicalOwner)&&m.HitSoundCount==0&&m.ImpactCount==0,"bad_sound_attempt_watermark_blocks_retry");
        var replay=s.Adapter.Play(r.Receipt,s.Caster,s.State.Generation,s.Targets[Human],1);
        Check(!replay.ImpactPlayed&&!replay.DamageTextShown&&s.Adapter.DamageTextCount==1&&s.Adapter.HitSoundCount==0,"bad_sound_replay_does_not_repeat_feedback_or_borrow");
        await Wait(1.2);Observe("sound_failure_tail",s,r);Check(s.Adapter.ActiveVisualCount==0&&m.ActiveSoundCount==0&&s.Adapter.ActiveFeedbackTextCount==0,"bad_sound_cast_and_text_retire_naturally");
    }
    private async Task FemaleUnsupported()
    {
        var s=NewStage(Female);var r=Deliver(s,Cast(s.State,Human));
        Check(s.Caster.ModelPath==Female&&s.Caster.SourceMeshCount>0&&r.Coverage=="original_caster_unbound"&&!r.CastPlayed&&!r.ImpactPlayed,"female_actual_model_unbound_no_male_clip");
        Check(r.TargetReactionPlayed&&r.DamageTextShown&&s.Adapter.HitSoundCount==0&&s.Adapter.ChantCount==0&&!Nodes(s.Caster).OfType<WenshuSourceAnimation>().Any(),"female_saved_target_feedback_without_borrowed_layers");
        await Wait(1.2);Check(s.Adapter.ActiveFeedbackTextCount==0&&s.Targets[Human].CurrentClip=="idle","female_unbound_feedback_natural_tail");
    }
    public override async void _Ready()
    {
        bool passed=false;string? error=null;CombatTestRuntimeProducer.Evidence? producer=null;
        try
        {
            _output=OS.GetEnvironment("JIANXIA_WENSHU_HUMANOID_OUTPUT");_mode=OS.GetEnvironment("JIANXIA_WENSHU_HUMANOID_MODE");
            if(_mode is not ("main" or "sound-missing" or "sound-invalid"))throw new InvalidDataException("exact_mode_required");
            if(!Path.IsPathFullyQualified(_output)||Directory.Exists(_output)||File.Exists(_output))throw new InvalidDataException("fresh_absolute_output_required");
            Directory.CreateDirectory(_output);_ownsOutput=true;producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);_group="input";LoadActualBook();AddChild(new SourceRenderOrder());
            if(_mode=="main")
            {
                await Group("human_nonlethal",Nonlethal);await Group("human_lethal",Lethal);await Group("human_miss",Miss);
                await Group("three_humanoids",Multiple);await Group("replay_retirement",Retirement);await Group("anchor_negative",Anchors);await Group("female_negative",FemaleUnsupported);
            }
            else await Group("sound_negative",SoundNegative);
            passed=_failures.Count==0&&_groups.Count==(_mode=="main"?7:1);
        }
        catch(Exception e){error=e.ToString();_failures.Add(error);}
        finally
        {
            try{foreach(var s in _stages)await Close(s);foreach(var view in _views)await CloseView(view);_group="cleanup";Check(_stages.All(s=>!GodotObject.IsInstanceValid(s.Root))&&_views.All(v=>!GodotObject.IsInstanceValid(v)),"all_owned_stage_roots_released");}
            catch(Exception e){passed=false;error??=e.ToString();_failures.Add(e.ToString());}
            passed=passed&&_failures.Count==0;error??=passed?null:string.Join("\n",_failures);
            var result=new{schema="wenshu-humanoid-native-v1",mode=_mode,passed,error,checks=_checks.Count,assertions=_checks,attempts=_attempts,groups=_groups,observations=_observations,failures=_failures,inputSha256=_inputSha,producer,
                actualHostServicePages=true,actualOriginalFieldAndMovement=true,syntheticSavedCasts=true,syntheticField40AndGenerations=true,fullServerConstructor=false,tcp=false,renderedPixelsCaptured=false,audibilityVerified=false};
            string json=JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true});if(_ownsOutput)File.WriteAllText(Path.Combine(_output,"result.json"),json);GD.Print(json);GetTree().Quit(passed?0:1);
        }
    }
}
