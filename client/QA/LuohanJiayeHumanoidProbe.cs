using Godot;
using System.Collections;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Real Host-produced 26 pages -> original book/Capture/five-argument receipts.
// Cast replies and generation snapshots below are synthetic. No TCP, pixel or
// audibility claim. The unavailable 10001 resource is covered by the parent
// source-only regression, never forged into CombatTestDeployment or runtime proof.
public partial class LuohanJiayeHumanoidProbe : Node3D
{
    private const long Human=105004, Rabbit=105001;
    private const string Female="res://assets/characters/player_unity_10212.gltf";
    private const string Env="JIANXIA_LUOHAN_JIAYE_HUMANOID_";
    private readonly List<string> _checks=[],_failures=[];
    private readonly List<object> _attempts=[],_groups=[],_observations=[];
    private readonly List<Stage> _stages=[];
    private CombatTestState _source=null!;
    private CombatTestLearnedExecutionSkill[] _skills=[];
    private AdventureMovementState _movement=null!;
    private string _output="",_inputSha="",_group="input";
    private bool _ownsOutput;
    private int _nonce,_checkpoint,_skill;
    private sealed class Stage
    {
        internal Node3D Root=null!;
        internal ActorView Caster=null!,Target=null!;
        internal CombatTestVisualAdapter Adapter=null!;
        internal CombatTestVisualReceipts Receipts=new();
        internal CombatTestViewBinding Binding=null!;
        internal CombatTestState State=null!;
        internal bool Closed;
        internal AudioStart? Audio;
    }
    // Captured synchronously from this cast's real player, before any evidence I/O.
    private sealed class AudioStart
    {
        internal AudioStreamPlayer Player=null!;
        internal AudioStream? Stream;
        internal bool Playing,Finished;
        internal float Pitch,Volume;
        internal string Bus="";
        internal int Count;
        internal double? Length;
    }
    private sealed record ExpectedSound(string Path,string Sha256,double Length);
    private ExpectedSound ReadExpectedSound()
    {
        byte[] bytes=ReadBounded(ProjectSettings.GlobalizePath("res://"+SoundPath),20000);
        using var expected=AudioStreamOggVorbis.LoadFromBuffer(bytes)??throw new InvalidDataException("expected_original_ogg_decode");
        return new(SoundPath,Hash(bytes),expected.GetLength());
    }
    private static AudioStart CaptureAudioStart(AudioStreamPlayer sound,int count)
    {
        var start=new AudioStart{Player=sound,Stream=sound.Stream,Playing=sound.Playing,
            Pitch=sound.PitchScale,Volume=sound.VolumeDb,Bus=sound.Bus.ToString(),Count=count,Length=sound.Stream?.GetLength()};
        sound.Finished+=()=>start.Finished=true;
        return start;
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
    private string SocketPath=>_skill==35?LuohanSourceData.HitSocket:JiayeSourceData.HitSocket;
    private string SoundPath=>_skill==35?"SkillVisual/Source/lhq.ogg":"SkillVisual/JiayeSource/jyt.ogg";
    private double ClipDuration=>_skill==35?LuohanSourceData.ClipDuration:JiayeSourceData.ClipDuration;
    private Node? Module(Stage s)=>Nodes(s.Adapter).SingleOrDefault(n=>_skill==35?n is LuohanUnityVisuals:n is JiayeUnityVisuals);
    private static AudioStreamPlayer[] Sounds(Node? root)=>root is null?[]:Nodes(root).OfType<AudioStreamPlayer>().Where(Live).ToArray();
    private Node3D? Impact(Stage s)=>Nodes(s.Root).OfType<Node3D>().SingleOrDefault(n=>Live(n)&&(_skill==35?n is LuohanMeshImpact:n is JiayeMeshImpact));
    private Node? Animation(Stage s)=>Nodes(s.Caster).SingleOrDefault(n=>Live(n)&&(_skill==35?n is LuohanSourceAnimation:n is JiayeSourceAnimation));
    private static bool Finished(Node n)=>n switch{LuohanMeshImpact a=>a.Finished,JiayeMeshImpact a=>a.Finished,LuohanSourceAnimation a=>a.Finished,JiayeSourceAnimation a=>a.Finished,_=>throw new InvalidDataException("visual_type")};
    private static double Age(Node n)=>n switch{LuohanMeshImpact a=>a.Age,JiayeMeshImpact a=>a.Age,LuohanSourceAnimation a=>a.Age,JiayeSourceAnimation a=>a.Age,_=>throw new InvalidDataException("visual_type")};
    private static int Tracks(Node n)=>n switch{LuohanSourceAnimation a=>a.BoundTrackCount,JiayeSourceAnimation a=>a.BoundTrackCount,_=>0};
    private static int Particles(Node n)=>n switch{LuohanMeshImpact a=>a.AllocatedParticleCount,JiayeMeshImpact a=>a.AllocatedParticleCount,_=>0};
    private static string Placement(Node n)=>n switch{LuohanMeshImpact a=>a.Placement.Id,JiayeMeshImpact a=>a.Placement.Id,_=>"none"};
    private static Action[] OwnerExits(Node? module,Node? ownedImpact=null)
    {
        if(module is null)return [];
        var rows=(IEnumerable?)module.GetType().GetField("_active",BindingFlags.Instance|BindingFlags.NonPublic)?.GetValue(module)??throw new InvalidDataException("module_active_inspection");
        var callbacks=new List<Action>();foreach(var row in rows)if((ownedImpact is null||ReferenceEquals(row!.GetType().GetProperty("Node")?.GetValue(row),ownedImpact))&&row!.GetType().GetProperty("OwnerExit",BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic)?.GetValue(row) is Action callback)callbacks.Add(callback);
        return callbacks.ToArray();
    }
    private static int WatchCount(Node? module)=>OwnerExits(module).Length;
    private async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
    private async Task Wait(double seconds){ulong start=Time.GetTicksMsec();while(Time.GetTicksMsec()-start<seconds*1000)await Frame();}
    private void Check(bool value,string suffix)
    {string label=_group+"."+suffix;_attempts.Add(new{group=_group,label,passed=value});if(!value){_failures.Add(label);Checkpoint("assertion_failed");throw new InvalidDataException(label);}_checks.Add(label);GD.Print("PASS LUOHAN_JIAYE_HUMANOID "+label);}
    private void Checkpoint(string phase)
    {
        if(!_ownsOutput)return;
        using var file=new FileStream(Path.Combine(_output,$"checkpoint-{++_checkpoint:D3}.json"),FileMode.CreateNew,System.IO.FileAccess.Write,FileShare.Read);
        JsonSerializer.Serialize(file,new{phase,group=_group,inputSha256=_inputSha,assertions=_checks,attempts=_attempts,groups=_groups,observations=_observations,failures=_failures});file.Flush(true);
    }
    private async Task Close(Stage s)
    {
        if(s.Closed)return;
        s.Adapter.Invalidate();s.Receipts.Retire();
        s.Root.QueueFree();await Frame();await Frame();
        if(GodotObject.IsInstanceValid(s.Root))throw new InvalidDataException("stage_not_released");s.Closed=true;
    }
    private async Task Group(string name,Func<Task> action)
    {
        _group=$"gs{_skill}_"+name;int first=_stages.Count,failures=_failures.Count;string? error=null;bool clean=true;
        try{await action();}catch(Exception e){error=e.ToString();_failures.Add(_group+":"+e);Checkpoint("group_failed");}
        finally
        {
            foreach(var stage in _stages.Skip(first))try{await Close(stage);}catch(Exception e){clean=false;error??=e.ToString();_failures.Add(_group+":cleanup:"+e);}
            _groups.Add(new{name=_group,passed=failures==_failures.Count,cleanupComplete=clean,error});Checkpoint("group_finished");
        }
        if(!clean)throw new InvalidDataException("cleanup_blocks_following_group");
    }
    private void LoadActualBook()
    {
        string path=OS.GetEnvironment(Env+"INPUT"),expected=OS.GetEnvironment(Env+"INPUT_SHA256");
        if(!Path.IsPathFullyQualified(path)||expected.Length!=64||!expected.All(c=>char.IsAsciiDigit(c)||c is >= 'a' and <= 'f'))throw new InvalidDataException("absolute_input_and_lowercase_sha_required");
        byte[] raw=ReadBounded(path,8*1024*1024);_inputSha=Hash(raw);if(_inputSha!=expected)throw new InvalidDataException("exact_parent_input_sha_required");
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
        Check(_skills.Single(s=>s.SkillId==35).SourceClientSkillId==11069&&_skills.Single(s=>s.SkillId==36).SourceClientSkillId==11070&&_skills.Single(s=>s.SkillId==39).SourceClientSkillId==11073,"actual_26_pages_1245_original_book_mapping");
        Check(new[]{35,36}.All(k=>CombatTestLearnedExecutionContext.Capture(first,session,_skills,k) is not null&&CombatTestLearnedExecutionContext.Capture(first,session,_skills.Take(48).ToArray(),k) is null),"both_original_complete_contexts_only");
        Check(first.Combat.Monsters.Single(m=>m.EntityId==Human) is{Generation:1,ModelResource:"monster_10019",Lifecycle:"alive",Hp:>25}&&first.Combat.Monsters.Single(m=>m.EntityId==Rabbit) is{ModelResource:"monster_10025",Lifecycle:"alive",Hp:>25},"actual_gen1_human_and_rabbit_baselines");
    }
    private ActorView Actor(Stage s,uint id,string model,Vector3 position)
    {var a=new ActorView();s.Root.AddChild(a);a.Initialize(id,"",model,Colors.White,true);a.UpdateState(position,false,false,true);return a;}
    private Stage NewStage(string caster=TrainingAssets.Model,long id=Human)
    {
        var s=new Stage{Root=new Node3D(),State=_source};AddChild(s.Root);_stages.Add(s);
        s.Binding=new(1,_stages.Count,s.State.CharacterId,s.State.Generation,_movement.Session,"luohan-jiaye-human-"+_stages.Count,105,10008);
        s.Caster=Actor(s,s.State.CharacterId,caster,new(-.6f,0,0));var row=s.State.Combat!.Monsters.Single(m=>m.EntityId==id);
        s.Target=Actor(s,checked((uint)id),"res://assets/characters/"+row.ModelResource+".gltf",Vector3.Zero);
        s.Root.AddChild(new Camera3D{Current=true,Projection=Camera3D.ProjectionType.Orthogonal,Size=5,Near=.001f,Far=30,Position=new(0,14,0),RotationDegrees=new(-90,0,0)});
        s.Adapter=new CombatTestVisualAdapter();s.Root.AddChild(s.Adapter);
        if(!s.Receipts.Bind(s.Binding)||!s.Receipts.ObserveSnapshot(s.Binding,s.State)||!s.Adapter.Activate(s.Binding,s.State.Combat!.Epoch))throw new InvalidDataException("strict_baseline:"+s.Receipts.Diagnostic);
        return s;
    }
    private (CombatTestActionRequest Request,CombatTestReply Reply) Cast(Stage s,bool miss=false,bool lethal=false)
    {
        var before=s.State;var old=before.Combat!;long id=s.Target.EntityId;var target=old.Monsters.Single(m=>m.EntityId==id);string nonce=(++_nonce).ToString("x32");int hp=lethal?0:miss?target.Hp:target.Hp-25,mana=before.Mana-1;
        var q=new CombatTestActionRequest{RequestId=nonce,OperationId=nonce,Action="cast-skill",Generation=before.Generation,ExpectedActorRevision=before.ActorRevision,ExpectedPlayerRevision=before.PlayerRevision,ExpectedTestRevision=before.Revision,MovementSession=_movement.Session,CombatEpoch=old.Epoch,SkillId=_skill,SkillLevel=1,TargetId=id,TargetGeneration=target.Generation,ExpectedTargetRevision=target.Revision};
        var events=new List<CombatTestCombatEvent>();void Add(string kind,int damage,int from,int to)=>events.Add(new(old.LastEventId+events.Count+1,nonce,kind,_skill,1,id,target.Generation,damage,from,to,before.Hp,before.Hp,before.Mana,mana,old.ServerTimeMs+1000));
        Add("Cast",0,target.Hp,target.Hp);Add(miss?"Miss":"Damage",miss?0:target.Hp-hp,target.Hp,hp);if(!miss)Add("Hurt",0,hp,hp);if(lethal)Add("Death",0,0,0);Add("Completed",0,hp,hp);
        return(q,new(){RequestId=nonce,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=before with{ActorRevision=before.ActorRevision+1,PlayerRevision=before.PlayerRevision+1,Revision=before.Revision+1,Mana=mana,Combat=old with{LastEventId=events[^1].EventId,Events=events,ServerTimeMs=old.ServerTimeMs+1000,Monsters=old.Monsters.Select(m=>m.EntityId==id?m with{Revision=m.Revision+1,Hp=hp,Lifecycle=hp==0?"dead":"alive"}:m).ToArray()}}});
    }
    private CombatTestVisualResult Deliver(Stage s,(CombatTestActionRequest Request,CombatTestReply Reply) op)
    {
        var context=CombatTestLearnedExecutionContext.Capture(s.State,_movement.Session,_skills,_skill)??throw new InvalidDataException("actual_page_context");
        if(!s.Receipts.TryConsume(s.Binding,op.Reply,op.Request,context,out var batch))throw new InvalidDataException("strict_receipt:"+s.Receipts.Diagnostic);
        int displayedGeneration=s.State.Combat!.Monsters.Single(m=>m.EntityId==s.Target.EntityId).Generation;
        var result=s.Adapter.Play(batch,s.Caster,s.State.Generation,s.Target,displayedGeneration);
        var sound=Sounds(Module(s)).SingleOrDefault();s.Audio=sound is null?null:CaptureAudioStart(sound,s.Adapter.HitSoundCount);
        s.State=op.Reply.State!;
        var row=s.State.Combat!.Monsters.Single(m=>m.EntityId==s.Target.EntityId);s.Target.UpdateState(s.Target.Position,false,row.Hp==0,true);Observe("receipt",s,result);return result;
    }
    private void Observe(string phase,Stage s,CombatTestVisualResult? r=null)
    {
        var m=Module(s);var sound=Sounds(m).SingleOrDefault();var impact=Impact(s);var socket=s.Target.ResolveSourceSocket(SocketPath);
        _observations.Add(new{group=_group,phase,skill=_skill,stage=s.Binding.MapEpoch,sourceClientSkillId=r?.Receipt.SourceClientSkillId,targetGeneration=r?.Receipt.TargetGeneration,
            firstEvent=r?.Receipt.FirstEventId,lastEvent=r?.Receipt.LastEventId,cast=r?.CastPlayed,impact=r?.ImpactPlayed,hurt=r?.TargetReactionPlayed,death=r?.TargetDeathPlayed,damageText=r?.DamageTextShown,missText=r?.MissTextShown,diagnostic=r?.Diagnostic,
            s.Adapter.ChantCount,s.Adapter.ImpactCount,s.Adapter.HitSoundCount,s.Adapter.HurtCount,s.Adapter.DeathCount,s.Adapter.DamageTextCount,s.Adapter.MissTextCount,s.Adapter.ActiveVisualCount,s.Adapter.ActiveFeedbackTextCount,
            activeSound=Sounds(m).Length,soundPlaying=sound?.Playing??false,streamLength=sound?.Stream?.GetLength(),soundPath=SoundPath,ownerExitCount=WatchCount(m),impactAge=impact is null?(double?)null:Age(impact),placement=impact is null?null:Placement(impact),impactPosition=impact is null?null:V(impact.Position),
            impactOwnSocket=impact is not null&&ReferenceEquals(impact.GetParent(),socket),socketPath=SocketPath,socketPosition=socket is null?null:V(socket.Position),socketParent=socket?.GetParent()?.Name.ToString(),
            casterInstance=s.Caster.GetInstanceId().ToString(),casterModel=s.Caster.ModelPath,targetInstance=s.Target.GetInstanceId().ToString(),targetModel=s.Target.ModelPath,targetId=s.Target.EntityId,targetDead=s.Target.Dead,targetClip=s.Target.CurrentClip});Checkpoint(phase);
    }
    private void OriginalSound(Stage s,ExpectedSound expected)
    {
        var start=s.Audio??throw new InvalidDataException("same_cast_audio_start_required");
        if(!ReferenceEquals(start.Player,Sounds(Module(s)).Single())||!ReferenceEquals(start.Stream,start.Player.Stream))
            throw new InvalidDataException("same_cast_audio_identity_required");
        // This row describes the real Play-return snapshot, not a later Playing read.
        _observations.Add(new{group=_group,phase="original_audio",path=expected.Path,sha256=expected.Sha256,length=expected.Length,actualLength=start.Length,playing=start.Playing});Checkpoint("original_audio");
        Check(start.Stream is AudioStreamOggVorbis{Loop:false}&&start.Playing&&start.Length is double length&&length>0&&Math.Abs(length-expected.Length)<.000001&&start.Pitch==1&&start.Volume==0&&start.Bus=="Master"&&start.Count==1,"original_ogg_started_once");
    }
    private async Task Hit(bool lethal)
    {
        var s=NewStage();var socket=s.Target.ResolveSourceSocket(SocketPath)!;var expectedSound=ReadExpectedSound();
        Check(s.Caster.ModelPath==TrainingAssets.Model&&s.Caster.SourceMeshCount>0&&s.Target.ModelPath==HumanoidImpactTargets.Model&&s.Target.SourceMeshCount>0&&socket.Position.DistanceTo(_skill==35?Vector3.Zero:new(0,.642f,0))<.00001f&&socket.GetParent()?.Name=="$hit","actual_male_human_original_socket");
        var r=Deliver(s,Cast(s,lethal:lethal));var impact=Impact(s)!;var sampler=Animation(s)!;
        Check(r.CastPlayed&&r.ImpactPlayed&&r.DamageTextShown&&r.TargetReactionPlayed==!lethal&&r.TargetDeathPlayed==lethal&&s.Target.Dead==lethal,"strict_saved_layers_started");
        Check(Tracks(sampler)==123&&ReferenceEquals(impact.GetParent(),socket)&&impact.Position==Vector3.Zero&&impact.GlobalBasis.IsEqualApprox(Basis.Identity)&&Placement(impact)==(_skill==35?LuohanImpactPlacement.HumanoidId:JiayeImpactPlacement.HumanoidId),"own_123_tracks_original_socket_zero_offset");
        OriginalSound(s,expectedSound);
        var a=Arm(s.Target);var c=Arm(s.Caster);var start=a.Skeleton.GetBonePoseRotation(a.Bone);var castStart=c.Skeleton.GetBonePoseRotation(c.Bone);
        double? impactEnd=null,chantEnd=null;int particles=Particles(impact);var audioStart=s.Audio??throw new InvalidDataException("audio_start_missing");
        impact.TreeExiting+=()=>impactEnd=Age(impact);sampler.TreeExiting+=()=>chantEnd=Age(sampler);
        await Wait(.17);var middle=a.Skeleton.GetBonePoseRotation(a.Bone);var castMiddle=c.Skeleton.GetBonePoseRotation(c.Bone);
        Check(start!=middle&&castStart!=castMiddle&&Live(impact)&&!Finished(impact)&&Age(impact)>0&&s.Adapter.ActiveFeedbackTextCount>0&&(!lethal||s.Target.CurrentClip=="death"),"actual_weighted_poses_move_and_impact_survives");
        await Wait(1.65);
        _observations.Add(new{group=_group,phase="natural_tail",impactEnd,chantEnd,soundDone=audioStart.Finished,particles,start=Q(start),middle=Q(middle),castStart=Q(castStart),castMiddle=Q(castMiddle),activeVisual=s.Adapter.ActiveVisualCount,activeSound=Sounds(Module(s)).Length,activeText=s.Adapter.ActiveFeedbackTextCount,targetDead=s.Target.Dead,targetClip=s.Target.CurrentClip});Checkpoint("natural_tail");
        Check(particles==(_skill==35?8:6)&&impactEnd>=1.5&&chantEnd>=ClipDuration&&audioStart.Finished&&s.Adapter.ActiveVisualCount==0&&Sounds(Module(s)).Length==0&&s.Adapter.ActiveFeedbackTextCount==0&&s.Target.CurrentClip==(lethal?"death":"idle"),"natural_original_tails_and_feedback_retire");
    }
    private async Task Miss()
    {
        var s=NewStage();var r=Deliver(s,Cast(s,miss:true));
        Check(r is{CastPlayed:true,ImpactPlayed:false,TargetReactionPlayed:false,TargetDeathPlayed:false,DamageTextShown:false,MissTextShown:true},"cast_and_miss_text_only");
        Check(s.Adapter.HitSoundCount==0&&Sounds(Module(s)).Length==0&&Impact(s) is null&&s.Target.CurrentClip=="idle","no_impact_or_audio");
        await Wait(1.2);Observe("miss_tail",s);Check(s.Adapter.ActiveVisualCount==0&&s.Adapter.ActiveFeedbackTextCount==0,"miss_natural_retirement");
    }
    private async Task Retirement()
    {
        var s=NewStage();var op=Cast(s);var r=Deliver(s,op);var sound=Sounds(Module(s)).Single();var impact=Impact(s)!;var old=s.Target;ulong oldId=old.GetInstanceId();var oldExit=OwnerExits(Module(s),impact).Single();
        var context=CombatTestLearnedExecutionContext.Capture(_source,_movement.Session,_skills,_skill)!;
        Check(!s.Receipts.TryConsume(s.Binding,op.Reply with{WasReplay=true},op.Request,context,out _)&&!s.Adapter.Play(r.Receipt,s.Caster,s.State.Generation,s.Target,1).ImpactPlayed&&s.Adapter.HitSoundCount==1&&s.Adapter.DamageTextCount==1,"replay_and_duplicate_cannot_repeat");
        s.Adapter.RetireTarget(Human,1);
        Check(!sound.Playing&&sound.IsQueuedForDeletion()&&Finished(impact)&&s.Adapter.ActiveVisualCount==0&&Sounds(Module(s)).Length==0&&WatchCount(Module(s))==0,"retire_gen1_stops_owned_audio_fx_immediately");
        Observe("retired_gen1",s);old.QueueFree();await Frame();await Frame();
        Check(!GodotObject.IsInstanceValid(old)&&!GodotObject.IsInstanceValid(sound)&&!GodotObject.IsInstanceValid(impact),"old_actor_audio_fx_freed");
        var before=s.State;var combat=before.Combat!;
        // Synthetic authoritative-shaped snapshot, consumed as a new snapshot.
        // No visual batch is edited or copied into a fabricated server result.
        s.State=before with{Revision=before.Revision+1,Combat=combat with{Monsters=combat.Monsters.Select(m=>m.EntityId==Human||combat.DeploymentId!=CombatTestDeployment.HumanoidField?m with{Generation=m.Generation+1,Revision=1,Hp=m.MaxHp,Lifecycle="alive"}:m).ToArray()}};
        Check(s.Receipts.ObserveSnapshot(s.Binding,s.State),"synthetic_gen2_snapshot_accepted_by_original_projection");
        s.Target=Actor(s,checked((uint)Human),HumanoidImpactTargets.Model,Vector3.Zero);var fresh=Deliver(s,Cast(s));
        _observations.Add(new{group=_group,phase="new_life",oldInstance=oldId.ToString(),newInstance=s.Target.GetInstanceId().ToString(),generation=fresh.Receipt.TargetGeneration,hitSoundCount=s.Adapter.HitSoundCount,activeSound=Sounds(Module(s)).Length,sameAdapter=true,syntheticGenerationSnapshot=true});Checkpoint("new_life");
        Check(oldId!=s.Target.GetInstanceId()&&fresh.Receipt.TargetGeneration==2&&fresh.ImpactPlayed&&fresh.TargetReactionPlayed&&fresh.DamageTextShown&&s.Adapter.HitSoundCount==2&&Sounds(Module(s)).Length==1&&s.Adapter.DamageTextCount==2,"new_actor_gen2_new_receipt_plays_once");
        var freshSound=Sounds(Module(s)).Single();var freshImpact=Impact(s)!;oldExit();
        Check(freshSound.Playing&&!Finished(freshImpact)&&Sounds(Module(s)).Length==1&&WatchCount(Module(s))==1&&s.Adapter.HitSoundCount==2,"retired_owner_callback_cannot_stop_new_cast");
        Observe("stale_owner_callback",s,fresh);
    }
    private async Task WrongSocket(bool parent)
    {
        var s=NewStage();var socket=s.Target.ResolveSourceSocket(SocketPath)!;
        if(parent)socket.Reparent(s.Target,false);else socket.Position+=new Vector3(0,.125f,0);
        var r=Deliver(s,Cast(s));
        Check(r.CastPlayed&&!r.ImpactPlayed&&r.TargetReactionPlayed&&r.DamageTextShown&&!r.TargetDeathPlayed,"rejects_effect_preserves_hurt_and_number");
        Check(s.Adapter.HitSoundCount==0&&s.Adapter.ImpactCount==0&&Sounds(Module(s)).Length==0&&Impact(s) is null&&r.Diagnostic.StartsWith("source_effect_failed:",StringComparison.Ordinal),"no_partial_impact_or_audio");
        await Wait(1.2);Observe("negative_tail",s);Check(s.Adapter.ActiveVisualCount==0&&s.Adapter.ActiveFeedbackTextCount==0&&s.Target.CurrentClip=="idle","feedback_and_cast_retire");
    }
    private async Task RabbitRegression()
    {
        var s=NewStage(id:Rabbit);var socket=s.Target.ResolveSourceSocket(SocketPath)!;var expectedSound=ReadExpectedSound();var r=Deliver(s,Cast(s));var impact=Impact(s)!;
        Check(r.CastPlayed&&r.ImpactPlayed&&r.TargetReactionPlayed&&r.DamageTextShown&&s.Target.ModelPath==NoviceHuntingAssets.Model,"real_rabbit_original_adapter_hit");
        Vector3 expected=_skill==35?new(-.7100001f,-.37f,.050000012f):new(0,-.30000004f,.208f);
        Check(Placement(impact)==(_skill==35?LuohanImpactPlacement.RabbitId:JiayeImpactPlacement.RabbitId)&&impact.Position.DistanceTo(expected)<.000001f&&ReferenceEquals(impact.GetParent(),socket)&&socket.Position.DistanceTo(_skill==35?new(0,.0076f,-.0255f):new(0,.0394f,0))<.00001f,"independent_original_rabbit_placement_preserved");
        OriginalSound(s,expectedSound);await Wait(1.8);Observe("rabbit_tail",s);Check(s.Adapter.ActiveVisualCount==0&&Sounds(Module(s)).Length==0&&s.Adapter.ActiveFeedbackTextCount==0,"rabbit_natural_retirement");
    }
    private async Task FemaleBoundary()
    {
        var s=NewStage(Female);var r=Deliver(s,Cast(s));
        Check(s.Caster.ModelPath==Female&&s.Caster.SourceMeshCount>0&&r.Coverage=="original_caster_unbound"&&!r.CastPlayed&&!r.ImpactPlayed,"actual_female_unbound_no_male_cast");
        Check(r.TargetReactionPlayed&&r.DamageTextShown&&s.Adapter.ChantCount==0&&s.Adapter.HitSoundCount==0&&Module(s) is null&&Animation(s) is null,"saved_feedback_without_borrowed_male_layers");
        await Wait(1.2);Check(s.Adapter.ActiveFeedbackTextCount==0&&s.Target.CurrentClip=="idle","female_boundary_feedback_retires");
    }
    private async Task SameFrameExit(bool caster)
    {
        var s=NewStage();Deliver(s,Cast(s));var module=Module(s)!;var sound=Sounds(module).Single();var impact=Impact(s)!;
        Check(sound.Playing&&!Finished(impact)&&WatchCount(module)==1,"original_hit_has_one_owner_exit_subscription");
        var actor=caster?s.Caster:s.Target;var parent=actor.GetParent();parent.RemoveChild(actor);parent.AddChild(actor); // deliberately no awaited frame
        Check(!sound.Playing&&sound.IsQueuedForDeletion()&&Finished(impact)&&Sounds(module).Length==0&&s.Adapter.ActiveVisualCount==0&&WatchCount(module)==0,"same_frame_remove_readd_stops_all_owned_layers");
        Observe("same_frame_exit",s);await Frame();await Frame();
        Check(!GodotObject.IsInstanceValid(sound)&&!GodotObject.IsInstanceValid(impact),"no_next_frame_audio_fx_residue");
        // Real ActorView exit retires source registrations. Re-add is not a new life.
        s.Adapter.Invalidate();Check(WatchCount(module)==0&&Sounds(module).Length==0,"cleanup_unbinds_idempotently");await Close(s);
        var late=NewStage();Deliver(late,Cast(late));var lateModule=Module(late)!;var lateSound=Sounds(lateModule).Single();var lateImpact=Impact(late)!;bool finished=false;
        lateSound.Finished+=()=>finished=true;ulong start=Time.GetTicksMsec();
        while(!finished&&Time.GetTicksMsec()-start<1200)await Frame();
        Check(finished&&Sounds(lateModule).Length==0&&Live(lateImpact)&&!Finished(lateImpact)&&Age(lateImpact)<1.5&&WatchCount(lateModule)==1,"natural_audio_end_keeps_impact_owner_subscription");
        Observe("after_natural_audio",late);
        var lateActor=caster?late.Caster:late.Target;var lateParent=lateActor.GetParent();lateParent.RemoveChild(lateActor);lateParent.AddChild(lateActor);
        Check(Finished(lateImpact)&&late.Adapter.ActiveVisualCount==0&&Sounds(lateModule).Length==0&&WatchCount(lateModule)==0,"late_same_frame_exit_retires_remaining_impact");
        Observe("after_audio_same_frame_exit",late);await Frame();await Frame();
        Check(!GodotObject.IsInstanceValid(lateImpact)&&!GodotObject.IsInstanceValid(lateSound),"late_exit_has_no_residual_nodes");
        late.Adapter.Invalidate();Check(WatchCount(lateModule)==0&&Sounds(lateModule).Length==0,"late_cleanup_is_idempotent");
    }
    public override async void _Ready()
    {
        bool passed=false;string? error=null;CombatTestRuntimeProducer.Evidence? producer=null;
        try
        {
            _output=OS.GetEnvironment(Env+"OUTPUT");if(!Path.IsPathFullyQualified(_output)||Directory.Exists(_output)||File.Exists(_output))throw new InvalidDataException("fresh_absolute_output_required");
            Directory.CreateDirectory(_output);_ownsOutput=true;producer=CombatTestRuntimeProducer.Capture(GetType().Assembly);LoadActualBook();AddChild(new SourceRenderOrder());
            foreach(int skill in new[]{35,36})
            {
                _skill=skill;
                await Group("human_nonlethal",()=>Hit(false));await Group("human_lethal",()=>Hit(true));await Group("human_miss",Miss);
                await Group("generation_retirement",Retirement);await Group("wrong_socket_position",()=>WrongSocket(false));await Group("wrong_socket_parent",()=>WrongSocket(true));
                await Group("rabbit_regression",RabbitRegression);await Group("female_boundary",FemaleBoundary);
                await Group("target_same_frame_exit",()=>SameFrameExit(false));await Group("caster_same_frame_exit",()=>SameFrameExit(true));
            }
            passed=_failures.Count==0&&_groups.Count==20;
        }
        catch(Exception e){error=e.ToString();_failures.Add(error);Checkpoint("run_failed");}
        finally
        {
            foreach(var s in _stages)try{await Close(s);}catch(Exception e){passed=false;error??=e.ToString();_failures.Add(e.ToString());}
            _group="cleanup";try{Check(_stages.All(s=>!GodotObject.IsInstanceValid(s.Root)),"all_owned_stage_roots_released");}catch(Exception e){passed=false;error??=e.ToString();}
            passed=passed&&_failures.Count==0;error??=passed?null:string.Join("\n",_failures);
            var result=new{schema="luohan-jiaye-humanoid-native-v1",passed,error,checks=_checks.Count,assertions=_checks,attempts=_attempts,groups=_groups,observations=_observations,failures=_failures,inputSha256=_inputSha,producer,
                actualHostServicePages=true,actualOriginalFieldAndMovement=true,syntheticSavedCasts=true,syntheticGenerationSnapshots=true,practice10001RuntimeVerified=false,fullServerConstructor=false,tcp=false,renderedPixelsCaptured=false,audibilityVerified=false};
            string json=JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true});if(_ownsOutput)File.WriteAllText(Path.Combine(_output,"result.json"),json);GD.Print(json);GetTree().Quit(passed?0:1);
        }
    }
}
