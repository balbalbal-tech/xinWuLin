using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.FieldAi;

internal sealed record NewFieldAiClientScope(long LocalConnectionGeneration,long ServerConnectionGeneration,uint MapId,int RuntimeMapId,long MapEpoch,string InstanceId);
internal sealed record NewFieldAiKnownLife(uint EntityId,long Generation,long TargetRevision,bool Alive);
internal sealed record NewFieldAiPresentationBatch(NewFieldAiClientScope Scope,NewFieldAiPose[] Poses,NewFieldAiAttackCue[] Cues);
// Godot-independent admission. Health is supplied ONLY by the existing admitted complete All31 health snapshot.
// Never set HP/Dead/life or source spawn coordinates from a pose/cue frame.
internal sealed class NewFieldAiPresentationState
{
    private NewFieldAiClientScope? scope, rememberedScope;
    private readonly Dictionary<uint,NewFieldAiKnownLife> lives=new();
    private readonly Dictionary<uint,NewFieldAiPose> poses=new();
    private readonly Dictionary<uint,double> poseTimes=new();
    private readonly HashSet<uint> allowed=new();
    private NewFieldAiPoll? pending;
    private long nextRequest,lastFrame,lastCue;
    private double sentAt,lastTime=-1;
    internal bool Active=>scope is not null;
    internal long AfterCueSequence=>lastCue;
    internal void Bind(NewFieldAiClientScope value,IEnumerable<uint> exactPilotIds)
    {
        Clear();
        var ids=exactPilotIds.ToArray();
        if(value.LocalConnectionGeneration<1||value.ServerConnectionGeneration<1||value.MapId!=3||value.RuntimeMapId!=1_000_003||value.MapEpoch<1||!NewConfiguredFieldAiProtocol.InstanceValid(value.InstanceId)||ids.Length is <1 or >40||ids.Any(x=>x==0)||ids.Distinct().Count()!=ids.Length)
            throw new InvalidDataException("field_ai_client_bind");
        if(rememberedScope!=value){lastFrame=lastCue=0;rememberedScope=value;}
        scope=value;allowed.UnionWith(ids);
    }
    internal void ObserveHealth(NewFieldAiClientScope current,IReadOnlyCollection<NewFieldAiKnownLife> admitted)
    {
        if(scope!=current){Clear();return;}
        var selected=admitted.Where(x=>allowed.Contains(x.EntityId)).ToArray();
        if(selected.Length!=allowed.Count||selected.Select(x=>x.EntityId).Distinct().Count()!=allowed.Count||selected.Any(x=>x.Generation<1||x.TargetRevision<1))throw new InvalidDataException("field_ai_health_closure");
        foreach(var row in selected)
        {
            if(lives.TryGetValue(row.EntityId,out var old)&&(row.Generation<old.Generation||row.Generation==old.Generation&&row.TargetRevision<old.TargetRevision))throw new InvalidDataException("field_ai_health_regression");
            if(!lives.TryGetValue(row.EntityId,out old)||old!=row){poses.Remove(row.EntityId);poseTimes.Remove(row.EntityId);}
            lives[row.EntityId]=row;
        }
    }
    private bool Clock(double now)
    {
        if(!double.IsFinite(now)||now<0||now<lastTime){Clear();return false;}
        lastTime=now;return true;
    }
    internal NewFieldAiPoll? BeginPoll(NewFieldAiClientScope current,long worldRevision,double nowMilliseconds)
    {
        if(scope!=current){Clear();return null;}
        if(!Clock(nowMilliseconds)||worldRevision<1||lives.Count!=allowed.Count)return null;
        if(pending is not null&&nowMilliseconds-sentAt<=NewConfiguredFieldAiProtocol.MaximumRoundTripMilliseconds)return null;
        if(nextRequest==long.MaxValue){Clear();return null;}
        pending=new(1,++nextRequest,current.ServerConnectionGeneration,current.MapId,current.RuntimeMapId,current.MapEpoch,worldRevision,current.InstanceId,lastCue);
        sentAt=nowMilliseconds;return pending;
    }
    internal NewFieldAiPresentationBatch? Accept(NewFieldAiClientScope current,long currentWorldRevision,NewFieldAiFrame frame,double nowMilliseconds)
    {
        if(scope!=current){Clear();return null;}
        if(!Clock(nowMilliseconds)||pending is not{} request)return null;
        // A wrong nonce/scope cannot consume a newer outstanding request.
        if(frame.RequestId!=request.RequestId||frame.ConnectionGeneration!=current.ServerConnectionGeneration||frame.MapId!=current.MapId||frame.RuntimeMapId!=current.RuntimeMapId||frame.MapEpoch!=current.MapEpoch||frame.InstanceId!=current.InstanceId)return null;
        pending=null;
        double roundTrip=nowMilliseconds-sentAt;
        if(roundTrip>NewConfiguredFieldAiProtocol.MaximumRoundTripMilliseconds||frame.WorldRevision!=request.WorldRevision||frame.WorldRevision!=currentWorldRevision||frame.FrameSequence<=lastFrame)return null;
        NewConfiguredFieldAiProtocol.Validate(frame);
        if(frame.Poses.Length!=allowed.Count||frame.Poses.Any(x=>!allowed.Contains(x.EntityId)))throw new InvalidDataException("field_ai_frame_source_closure");
        var accepted=new List<NewFieldAiPose>();var acceptedCues=new List<NewFieldAiAttackCue>();
        foreach(var p in frame.Poses)
        {
            var life=lives[p.EntityId];
            if(!life.Alive||p.Generation!=life.Generation||p.TargetRevision!=life.TargetRevision)continue;
            if(poses.TryGetValue(p.EntityId,out var previous)&&(p.Generation<previous.Generation||p.Generation==previous.Generation&&p.PoseRevision<previous.PoseRevision))continue;
            // PoseRevision binds immutable identity/coordinates. Moving is an ordered-frame sampling hint: a stop tick can retain the same pose revision.
            if(previous is not null&&p.Generation==previous.Generation&&p.PoseRevision==previous.PoseRevision&&(p with { Moving=previous.Moving })!=previous)throw new InvalidDataException("field_ai_pose_revision_alias");
            accepted.Add(p);
        }
        var byId=accepted.ToDictionary(p=>p.EntityId);
        foreach(var c in frame.Cues)
        {
            if(c.Sequence<=lastCue)continue;
            // Age is conservatively bounded by the WHOLE poll RTT, not an assumed synchronized wall clock.
            if(c.ServerAgeMilliseconds+roundTrip>NewConfiguredFieldAiProtocol.MaximumCueAgeMilliseconds||!byId.ContainsKey(c.EntityId))continue;
            acceptedCues.Add(c);
        }
        foreach(var p in accepted){poses[p.EntityId]=p;poseTimes[p.EntityId]=nowMilliseconds;}
        lastFrame=frame.FrameSequence;
        if(frame.Cues.Length>0)lastCue=Math.Max(lastCue,frame.Cues[^1].Sequence); // Stale/dead cues are retired, never queued for later health.
        return new(current,accepted.ToArray(),acceptedCues.ToArray());
    }
    internal bool IsPilot(uint entityId)=>allowed.Contains(entityId);
    internal bool TryPosition(NewFieldAiClientScope value,uint entity,long life,long targetRevision,double now,out double x,out double z)
    {x=z=0;if(!TryCurrentPoseRevision(value,entity,life,targetRevision,now,out _))return false;var p=poses[entity];x=p.X;z=p.Z;return true;}
    internal bool TryCurrentPoseRevision(NewFieldAiClientScope current,uint entityId,long generation,long targetRevision,double nowMilliseconds,out long revision)
    {
        revision=0;
        if(scope!=current||!Clock(nowMilliseconds)||!poses.TryGetValue(entityId,out var pose)||!poseTimes.TryGetValue(entityId,out var at)||nowMilliseconds-at>NewConfiguredFieldAiProtocol.MaximumRoundTripMilliseconds||pose.Generation!=generation||pose.TargetRevision!=targetRevision||!lives.TryGetValue(entityId,out var life)||!life.Alive)return false;
        revision=pose.PoseRevision;return true;
    }
    internal void Clear(){scope=null;lives.Clear();poses.Clear();poseTimes.Clear();allowed.Clear();pending=null;sentAt=0;lastTime=-1;}
}
