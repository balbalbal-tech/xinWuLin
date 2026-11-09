using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;

namespace Jianxia2.BusinessHost.ConfiguredWorld;

// NEW isolated policy, not a recovered GS AI type or source spell entitlement.
internal sealed record NewFieldAiPolicy(double Speed=2.4,double Leash=12,double Range=1.5,
    int StrikeCooldownMilliseconds=1000,int AggroMilliseconds=15000,int MaximumStepMilliseconds=250)
{
    internal const string Id="NEW-map3-prototype1183-retaliate-chase-preview-v1";
    internal void Validate()
    {
        if(!double.IsFinite(Speed)||Speed is <=0 or >5||!double.IsFinite(Leash)||Leash is <2 or >30||
            !double.IsFinite(Range)||Range is <=0 or >1.5||Range>=Leash||StrikeCooldownMilliseconds is <500 or >10000||
            AggroMilliseconds is <1000 or >60000||MaximumStepMilliseconds is <1 or >250)
            throw new InvalidDataException("NEW_field_ai_policy");
    }
}
// Trusted Host callback data, never a packet. Lease must be the exact bound store lease;
// LeaseCurrent must come from its current authenticated owner, not a client-supplied flag.
internal sealed record NewFieldAiOwner(object Lease,long ConnectionGeneration,string CharacterId,
    NewConfiguredWorldPosition Position,bool Authenticated,bool LeaseCurrent,bool RosterAcknowledged,bool Alive);
internal sealed record NewFieldAiHealthBinding(long ConnectionGeneration,uint MapId,long MapEpoch,string InstanceId,string CharacterId);
internal enum NewFieldAiMode { Idle, Chasing, Returning, Blocked, Dead, DisabledNoNavigation, Retired }
internal sealed record NewFieldAiPose(uint EntityId,long Generation,long TargetRevision,long PoseRevision,
    double X,double Z,NewFieldAiMode Mode);
internal sealed record NewFieldAiStrike(string PolicyId,string InstanceId,uint MapId,long MapEpoch,
    long ConnectionGeneration,string CharacterId,long WorldRevision,double OwnerX,double OwnerZ,
    uint EntityId,uint PrototypeId,long Generation,long TargetRevision,long PoseRevision,double X,double Z,long IssuedAtMilliseconds,MonsterRow SourceIdentity)
{ internal long? ConsumedAtMilliseconds { get; init; } internal int? ConsumedCooldownMilliseconds {get;init;} }

// No Host/wire hook, no player HP writer and no persistent movement schema in this first candidate.
// Runtime pose is deliberately NOT written into MonsterRow's immutable source spawn identity.
internal sealed class NewFieldAiController : IDisposable
{
    internal sealed class StrikePermit
    {
        internal StrikePermit(NewFieldAiStrike context){Context=context;}
        internal NewFieldAiStrike Context { get; }
    }
    private sealed class Slot(TargetState target,bool walkable)
    {
        internal TargetState Target=target;
        internal double X=target.Identity.X,Z=target.Identity.Z;
        internal long PoseRevision=1,LastHit=-1,LastStrike=-1;
        internal NewFieldAiMode Mode=target.Hp<=0?NewFieldAiMode.Dead:walkable?NewFieldAiMode.Idle:NewFieldAiMode.DisabledNoNavigation;
        internal StrikePermit? Pending;
    }
    private readonly object gate,lease;
    private readonly WorldCombatCore core;
    private readonly WorldCombatCore.OwnerHandle owner;
    private readonly NewConfiguredWorldCatalog navigation;
    private readonly Func<NewFieldAiOwner> readOwner;
    private readonly NewFieldAiPolicy policy;
    private readonly TimeProvider clock;
    private readonly long started,connectionGeneration,mapEpoch;
    private readonly uint mapId;
    private readonly string instanceId,characterId;
    private readonly Dictionary<uint,Slot> slots;
    private long previousTime,lastTimestamp,lastWorldRevision;
    private bool retired,busy;
    private string? dispatchPolicyId;
    private double dispatchRange;
    private int dispatchCooldown;
    internal bool IsRetired { get { lock(gate)return retired; } }

    internal NewFieldAiController(object serializedHostGate,WorldCombatCore combat,WorldCombatCore.OwnerHandle owner,
        NewConfiguredWorldCatalog navigation,object authenticatedOwnerLease,long connectionGeneration,
        Func<NewFieldAiOwner> currentAuthenticatedOwner,NewFieldAiPolicy policy,TimeProvider? time=null)
    {
        ArgumentNullException.ThrowIfNull(serializedHostGate);ArgumentNullException.ThrowIfNull(combat);
        ArgumentNullException.ThrowIfNull(owner);ArgumentNullException.ThrowIfNull(navigation);
        ArgumentNullException.ThrowIfNull(authenticatedOwnerLease);ArgumentNullException.ThrowIfNull(currentAuthenticatedOwner);
        ArgumentNullException.ThrowIfNull(policy);policy.Validate();
        if(connectionGeneration<1)throw new InvalidDataException("NEW_field_ai_connection");
        gate=serializedHostGate;core=combat;this.owner=owner;this.navigation=navigation;lease=authenticatedOwnerLease;
        this.connectionGeneration=connectionGeneration;readOwner=currentAuthenticatedOwner;this.policy=policy;clock=time??TimeProvider.System;started=clock.GetTimestamp();lastTimestamp=started;
        var s=core.Snapshot();if(s.PolicyId==FieldRuntimeCombatPolicy.Id&&policy.Leash>FieldRuntimeCombatPolicy.Leash)throw new InvalidDataException("field_policy_leash");mapId=s.MapId;mapEpoch=s.MapEpoch;instanceId=s.InstanceId;characterId=s.CharacterId;
        // Explicit tiny field pilot; no city/newcomer/NPC inference from a numeric source bitmask.
        if(mapId!=3||s.RuntimeMapId!=1_000_003||core.IsFaulted)throw new InvalidDataException("NEW_field_ai_map3_only");
        if(!navigation.RequirePlayable(mapId).IsWild)throw new InvalidDataException("NEW_field_ai_wild_only");
        slots=s.Targets.Where(t=>Eligible(t.Identity)).ToDictionary(t=>t.Identity.EntityId,t=>new Slot(t,navigation.Contains(mapId,t.Identity.X,t.Identity.Z)));
        if(slots.Count is <1 or >40)throw new InvalidDataException("NEW_field_ai_pilot_budget");
        lock(gate){if(!TryOwner(false,out _))throw new InvalidDataException("NEW_field_ai_authenticated_owner_required");}
    }
    private static bool Eligible(MonsterRow row)=>row.MapId==3&&row.RuntimeMapId==1_000_003&&row.PrototypeId==1183&&
        row.Role=="Monster"&&row.SourceTable=="creature_spawn"&&row.SourceJoinCombat&&!row.SourceUndead;
    internal NewFieldAiPose[] Snapshot()
    {lock(gate){if(busy)throw new InvalidOperationException("NEW_field_ai_reentrant");return slots.Values.OrderBy(s=>s.Target.Identity.EntityId).Select(Pose).ToArray();}}
    private static NewFieldAiPose Pose(Slot s)=>new(s.Target.Identity.EntityId,s.Target.Generation,s.Target.Revision,s.PoseRevision,s.X,s.Z,s.Mode);

    // Read-only binding identity, not a network credential or transferable permit.
    internal NewFieldAiHealthBinding HealthBinding=>new(connectionGeneration,mapId,mapEpoch,instanceId,characterId);
    internal bool TryObserveHealthOwner(out NewFieldAiOwner frame)
    {lock(gate){frame=null!;return Clock(out _)&&TryOwner(false,out frame)&&Synchronize();}}
    internal bool OwnsHostGate(object candidate)=>ReferenceEquals(gate,candidate);
    internal bool OwnsRuntimePoseSource(IServerRuntimeTargetPose source)=>core.OwnsRuntimePoseSource(source);
    // Called only by the exact bound server pose source while the serialized Host gate is held.
    // Readable during our own Core/journal call; not a client DTO or general mutation entry.
    internal RuntimeTargetPoseObservation CaptureRuntimePose(RuntimeTargetPoseQuery query)
    {
        if(!Monitor.IsEntered(gate)||retired||core.IsFaulted||!ReferenceEquals(query.Owner,core)||query.InstanceId!=instanceId||query.MapId!=mapId||query.MapEpoch!=mapEpoch)
            throw new InvalidOperationException("field_runtime_pose_owner");
        var actual=core.Snapshot().Targets.SingleOrDefault(t=>t.Identity.EntityId==query.Target.Identity.EntityId);
        if(actual is null||actual.Identity!=query.Target.Identity||actual.Generation!=query.Target.Generation||actual.Revision!=query.Target.Revision||actual.Hp<=0)
            throw new InvalidOperationException("field_runtime_pose_life");
        if(slots.TryGetValue(actual.Identity.EntityId,out var slot))
        {
            if(slot.Target.Generation!=actual.Generation||slot.Target.Revision!=actual.Revision||slot.Mode is NewFieldAiMode.Dead or NewFieldAiMode.DisabledNoNavigation)
                throw new InvalidOperationException("field_runtime_pose_slot");
            return new(instanceId,mapId,mapEpoch,actual.Identity.EntityId,actual.Generation,actual.Revision,slot.PoseRevision,slot.X,slot.Z);
        }
        return new(instanceId,mapId,mapEpoch,actual.Identity.EntityId,actual.Generation,actual.Revision,1,actual.Identity.X,actual.Identity.Z);
    }
    // Only a real successful Core call may acquire aggro. A serialized/fabricated AttackOutcome is never accepted.
    internal AttackOutcome PlayerAttack(AttackIntent intent,long? expectedRuntimePoseRevision=null)
    {
        lock(gate)
        {
            if(!Clock(out long now)||!TryOwner(true,out var frame)||!Synchronize())return new("Rejected:NEW_ai_owner_or_life");
            if(!slots.TryGetValue(intent.EntityId,out var slot)||slot.Mode==NewFieldAiMode.DisabledNoNavigation)
                return new("Rejected:NEW_ai_pilot_target");
            // Main schema5 damage still addresses spawn. Do not enable ghost hits at the old spawn after a chase.
            bool field=core.Snapshot().PolicyId==FieldRuntimeCombatPolicy.Id;
            if(!field&&(slot.X!=slot.Target.Identity.X||slot.Z!=slot.Target.Identity.Z))return new("Rejected:NEW_ai_dynamic_player_hit_not_integrated");
            if(field&&expectedRuntimePoseRevision is null or <1)return new("Rejected:runtime_pose_required");
            if(intent.MapId!=mapId||intent.MapEpoch!=mapEpoch||intent.WorldRevision!=frame.Position.Revision)
                return new("Rejected:scope");
            AttackOutcome result;
            try{busy=true;result=field?core.AttackAtRuntimePose(owner,intent,expectedRuntimePoseRevision!.Value):core.Attack(owner,intent);}finally{busy=false;}
            if(result.Code=="Committed")
            {
                if(!Synchronize())return result;
                if(slot.Target.Hp>0){slot.LastHit=now;SetMode(slot,NewFieldAiMode.Chasing);}
            }
            return result;
        }
    }
    // Returns changed pose count; no background timer, unmanaged thread or catch-up burst.
    internal int Tick()
    {
        lock(gate)
        {
            if(!Clock(out long now)||!TryOwner(false,out var frame)||!Synchronize())return 0;
            long elapsed=Math.Min(policy.MaximumStepMilliseconds,now-previousTime);previousTime=now;int changed=0;
            foreach(var slot in slots.Values)
            {
                if(slot.Mode is NewFieldAiMode.Dead or NewFieldAiMode.DisabledNoNavigation or NewFieldAiMode.Idle)continue;
                var before=Pose(slot);double homeX=slot.Target.Identity.X,homeZ=slot.Target.Identity.Z;
                bool chase=frame.Alive&&slot.LastHit>=0&&now-slot.LastHit<policy.AggroMilliseconds&&
                    Distance(frame.Position.X,frame.Position.Z,homeX,homeZ)<=policy.Leash&&
                    navigation.Contains(mapId,frame.Position.X,frame.Position.Z);
                if(!chase){slot.LastHit=-1;SetMode(slot,NewFieldAiMode.Returning);}
                if(chase&&Distance(slot.X,slot.Z,frame.Position.X,frame.Position.Z)<=policy.Range&&
                    navigation.ContainsSegment(mapId,slot.X,slot.Z,frame.Position.X,frame.Position.Z))
                {SetMode(slot,NewFieldAiMode.Chasing);}
                else
                {
                    double destinationX=chase?frame.Position.X:homeX,destinationZ=chase?frame.Position.Z:homeZ;
                    if(!TryMove(slot,destinationX,destinationZ,policy.Speed*elapsed/1000d))
                    {slot.LastHit=-1;SetMode(slot,NewFieldAiMode.Blocked);}
                    else if(slot.X==homeX&&slot.Z==homeZ&&!chase)SetMode(slot,NewFieldAiMode.Idle);
                    else SetMode(slot,chase?NewFieldAiMode.Chasing:NewFieldAiMode.Returning);
                }
                if(Pose(slot)!=before)changed++;
            }
            return changed;
        }
    }
    private bool TryMove(Slot slot,double tx,double tz,double budget)
    {
        var route=navigation.FindAuthoritativePath(mapId,slot.X,slot.Z,tx,tz);
        if(route is null||route.Count is <1 or >256)return false;
        // Verify the entire route before mutating even one runtime coordinate. Leash is convex;
        // every waypoint/segment endpoint must remain in the source-spawn disk.
        double x=slot.X,z=slot.Z,length=0;
        foreach(var p in route)
        {
            if(!double.IsFinite(p.X)||!double.IsFinite(p.Z)||Distance(p.X,p.Z,slot.Target.Identity.X,slot.Target.Identity.Z)>policy.Leash||
                !navigation.ContainsSegment(mapId,x,z,p.X,p.Z))return false;
            length+=Distance(x,z,p.X,p.Z);if(length>policy.Leash*4)return false;x=p.X;z=p.Z;
        }
        if(Distance(x,z,tx,tz)>0.001)return false;
        x=slot.X;z=slot.Z;
        foreach(var p in route)
        {
            double d=Distance(x,z,p.X,p.Z);if(d<=budget){x=p.X;z=p.Z;budget-=d;}
            else {if(d>0){x+=(p.X-x)*budget/d;z+=(p.Z-z)*budget/d;}break;}
        }
        if(!navigation.ContainsSegment(mapId,slot.X,slot.Z,x,z))return false;
        if(x!=slot.X||z!=slot.Z){slot.X=x;slot.Z=z;Bump(slot);}return true;
    }
    // Bind once for this map-entry authority. Recreating a dispatcher never resets cooldown;
    // runtime rule changes require a new explicitly authenticated session, not a new helper object.
    internal void BindStrikePolicy(string policyId,double contactRange,int cooldownMilliseconds)
    {
        lock(gate)
        {
            if(retired||busy)throw new InvalidOperationException("NEW_field_ai_policy_owner_retired_or_busy");
            if(string.IsNullOrWhiteSpace(policyId)||policyId.Length>128||policyId.Any(char.IsControl)||
                !double.IsFinite(contactRange)||contactRange is <0.1||contactRange>policy.Range||cooldownMilliseconds is <100 or >60000)
                throw new InvalidDataException("NEW_field_ai_dispatch_policy");
            if(dispatchPolicyId is not null)
            {
                if(dispatchPolicyId!=policyId||dispatchRange!=contactRange||dispatchCooldown!=cooldownMilliseconds)
                    throw new InvalidDataException("NEW_field_ai_dispatch_policy_cannot_change_in_session");
                return;
            }
            dispatchPolicyId=policyId;dispatchRange=contactRange;dispatchCooldown=cooldownMilliseconds;
        }
    }
    internal StrikePermit? TryIssueStrike(uint entityId)
    {
        lock(gate)
        {
            if(!Clock(out long now)||!TryOwner(true,out var frame)||!Synchronize()||!slots.TryGetValue(entityId,out var slot)||
                !StrikeEligible(slot,frame,now))return null;
            if(slot.Pending is {} pending&&now-pending.Context.IssuedAtMilliseconds>policy.MaximumStepMilliseconds)slot.Pending=null;
            if(slot.Pending is not null)return null;
            var p=frame.Position;
            var permit=new StrikePermit(new(NewFieldAiPolicy.Id,instanceId,mapId,mapEpoch,connectionGeneration,characterId,p.Revision,p.X,p.Z,
                entityId,slot.Target.Identity.PrototypeId,slot.Target.Generation,slot.Target.Revision,slot.PoseRevision,slot.X,slot.Z,now,slot.Target.Identity));
            slot.Pending=permit;return permit;
        }
    }
    // At-most-once synchronous in-process dispatch. The context is informational; only THIS method
    // consuming the exact object grants dispatch. It is not an authorization transferable across awaits.
    internal bool TryConsume(StrikePermit permit,Action<NewFieldAiStrike> dispatch)
    {
        ArgumentNullException.ThrowIfNull(dispatch);
        lock(gate)
        {
            if(permit is null||!Clock(out long now)||!TryOwner(true,out var frame)||!Synchronize()||
                !slots.TryGetValue(permit.Context.EntityId,out var slot)||!ReferenceEquals(slot.Pending,permit))return false;
            slot.Pending=null; // A stale/failed attempt retires this capability too.
            var c=permit.Context;var p=frame.Position;
            if(!StrikeEligible(slot,frame,now)||now-c.IssuedAtMilliseconds>policy.MaximumStepMilliseconds||
                c.WorldRevision!=p.Revision||c.OwnerX!=p.X||c.OwnerZ!=p.Z||c.Generation!=slot.Target.Generation||
                c.TargetRevision!=slot.Target.Revision||c.PoseRevision!=slot.PoseRevision||c.X!=slot.X||c.Z!=slot.Z||
                dispatchPolicyId is not null&&(Distance(slot.X,slot.Z,p.X,p.Z)>dispatchRange||
                    slot.LastStrike>=0&&now-slot.LastStrike<Math.Max(policy.StrikeCooldownMilliseconds,dispatchCooldown)))return false;
            slot.LastStrike=now;
            try{busy=true;dispatch(c with{ConsumedAtMilliseconds=now});return true;}
            catch{Retire();throw;}
            finally{busy=false;}
        }
    }
    private bool StrikeEligible(Slot slot,NewFieldAiOwner frame,long now)=>slot.Mode==NewFieldAiMode.Chasing&&slot.Target.Hp>0&&
        slot.LastHit>=0&&now-slot.LastHit<policy.AggroMilliseconds&&(slot.LastStrike<0||now-slot.LastStrike>=policy.StrikeCooldownMilliseconds)&&
        Distance(slot.X,slot.Z,slot.Target.Identity.X,slot.Target.Identity.Z)<=policy.Leash&&
        Distance(frame.Position.X,frame.Position.Z,slot.Target.Identity.X,slot.Target.Identity.Z)<=policy.Leash&&
        Distance(slot.X,slot.Z,frame.Position.X,frame.Position.Z)<=policy.Range&&
        navigation.ContainsSegment(mapId,slot.X,slot.Z,frame.Position.X,frame.Position.Z);
    private bool TryOwner(bool requireAlive,out NewFieldAiOwner frame)
    {
        frame=null!;if(retired||busy)return false;
        try
        {
            busy=true;frame=readOwner();
            if(frame is null||!ReferenceEquals(frame.Lease,lease)||frame.ConnectionGeneration!=connectionGeneration||
                frame.CharacterId!=characterId||!frame.Authenticated||!frame.LeaseCurrent||!frame.RosterAcknowledged||
                frame.Position.ClientMapId!=mapId||frame.Position.RuntimeMapId!=1_000_000+mapId||frame.Position.MapEpoch!=mapEpoch||
                frame.Position.Revision<1||frame.Position.Revision<lastWorldRevision||!double.IsFinite(frame.Position.X)||!double.IsFinite(frame.Position.Z)||core.IsFaulted)
            {Retire();return false;}
            var p=frame.Position;
            // Actual Core's opaque owner fence is checked, including after any external rebind.
            if(!core.UpdateOwner(owner,mapId,mapEpoch,p.Revision,p.X,p.Z,frame.Alive)&&
                !core.RefreshOwnerPose(owner,mapId,mapEpoch,p.Revision,p.X,p.Z,frame.Alive)){Retire();return false;}
            lastWorldRevision=p.Revision;
            if(!frame.Alive){foreach(var s in slots.Values){s.Pending=null;s.LastHit=-1;if(s.Mode is NewFieldAiMode.Chasing or NewFieldAiMode.Blocked)SetMode(s,NewFieldAiMode.Returning);}return !requireAlive;}
            return true;
        }
        catch{Retire();return false;}
        finally{busy=false;}
    }
    private bool Synchronize()
    {
        if(retired)return false;
        try
        {
            var s=core.Snapshot();if(core.IsFaulted||s.InstanceId!=instanceId||s.MapId!=mapId||s.MapEpoch!=mapEpoch||s.CharacterId!=characterId){Retire();return false;}
            var targets=s.Targets.ToDictionary(t=>t.Identity.EntityId);
            foreach(var slot in slots.Values)
            {
                if(!targets.TryGetValue(slot.Target.Identity.EntityId,out var t)||t.Identity!=slot.Target.Identity||t.Generation<slot.Target.Generation||t.Revision<slot.Target.Revision){Retire();return false;}
                if(t.Generation!=slot.Target.Generation)
                {
                    slot.X=t.Identity.X;slot.Z=t.Identity.Z;slot.LastHit=-1;slot.LastStrike=-1;
                    slot.Mode=t.Hp>0?(navigation.Contains(mapId,slot.X,slot.Z)?NewFieldAiMode.Idle:NewFieldAiMode.DisabledNoNavigation):NewFieldAiMode.Dead;Bump(slot);
                }
                else if(t.Hp<=0&&slot.Mode!=NewFieldAiMode.Dead){slot.LastHit=-1;SetMode(slot,NewFieldAiMode.Dead);}
                if(t.Revision!=slot.Target.Revision)slot.Pending=null;slot.Target=t;
            }
            return true;
        }
        catch{Retire();return false;}
    }
    // Conservative age from the same monotonic origin as actual permit consumption.
    // +1 avoids understating a fractional millisecond truncated in the persisted context clock.
    internal bool TryGetCueAgeMilliseconds(NewFieldAiStrike observation,out int age)
    {
        lock(gate)
        {
            age=0;if(!Clock(out long now)||observation.ConsumedAtMilliseconds is not long consumed||
                observation.InstanceId!=instanceId||observation.MapId!=mapId||observation.MapEpoch!=mapEpoch||
                observation.ConnectionGeneration!=connectionGeneration||observation.CharacterId!=characterId||consumed<0||consumed>now)return false;
            long elapsed=now-consumed+1;if(elapsed>250)return false;age=(int)elapsed;return true;
        }
    }
    private bool Clock(out long now)
    {
        now=0;if(retired||busy)return false;
        try
        {
            busy=true;long timestamp=clock.GetTimestamp();
            if(timestamp<lastTimestamp){Retire();return false;}
            double elapsed=clock.GetElapsedTime(started,timestamp).TotalMilliseconds;
            if(!double.IsFinite(elapsed)||elapsed<0||elapsed>315_360_000_000L){Retire();return false;}
            lastTimestamp=timestamp;now=(long)elapsed;return true;
        }
        catch{Retire();return false;}
        finally{busy=false;}
    }
    private static double Distance(double x,double z,double a,double b)=>Math.Sqrt((x-a)*(x-a)+(z-b)*(z-b));
    private static void Bump(Slot s){s.PoseRevision=checked(s.PoseRevision+1);s.Pending=null;}
    private static void SetMode(Slot s,NewFieldAiMode mode){if(s.Mode!=mode){s.Mode=mode;Bump(s);}}
    private void Retire(){retired=true;foreach(var s in slots.Values){s.Mode=NewFieldAiMode.Retired;s.Pending=null;s.LastHit=-1;}}
    public void Dispose(){lock(gate){if(busy)throw new InvalidOperationException("NEW_field_ai_reentrant_dispose");Retire();}}
}
