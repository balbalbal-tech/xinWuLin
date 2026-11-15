using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// NEW v4 map-owned complete-roster controller. No Host registration or HP writer here; published v1/v2/v3 classes stay untouched.
// Runtime pose is deliberately NOT written into MonsterRow's immutable source spawn identity.
internal sealed partial class NewMapScopedFieldAiController : IDisposable
{
    internal sealed class StrikePermit
    {
        internal StrikePermit(NewFieldAiStrike context){Context=context;}
        internal NewFieldAiStrike Context { get; }
    }
    private sealed class Slot(TargetState target,bool walkable,NewMapScopedFieldPolicySelection selection,NewFieldAiPolicy? settings)
    {
        internal TargetState Target=target;
        internal readonly NewMapScopedFieldPolicySelection Selection=selection;
        internal readonly NewFieldAiPolicy? Settings=settings;
        internal double X=target.Identity.X,Z=target.Identity.Z;
        internal long PoseRevision=1,LastHit=-1,LastStrike=-1;
        internal NewFieldAiMode Mode=target.Hp<=0?NewFieldAiMode.Dead:walkable?NewFieldAiMode.Idle:NewFieldAiMode.DisabledNoNavigation;
        internal StrikePermit? Pending;
        internal int PatrolWaypoint;internal bool PatrolDisplaced;internal long PatrolResumeAt;
        internal bool ProtectNextWindup;internal int LockedStrikeCooldown;
        internal NewFieldAggroSource AggroSource;internal long AcquiredAt=-1,AggroLife=-1;
    }
    private readonly object gate,lease;
    private readonly WorldCombatCore core;
    private readonly WorldCombatCore.OwnerHandle owner;
    private readonly NewConfiguredWorldCatalog navigation;
    private readonly Func<NewFieldAiOwner> readOwner;
    private readonly NewFieldAiPolicy policy=new();
    private readonly NewMapScopedFieldPolicySet policySet;
    private readonly TimeProvider clock;
    private readonly long started,connectionGeneration,mapEpoch;
    private readonly uint mapId;
    private readonly string instanceId,characterId;
    private readonly Dictionary<uint,Slot> slots;
    private long previousTime,lastTimestamp,lastWorldRevision;
    private bool retired,busy;
    internal string PolicyIdentity=>policySet.Identity;
    internal bool IsRetired { get { lock(gate)return retired; } }

    internal NewMapScopedFieldAiController(object serializedHostGate,WorldCombatCore combat,WorldCombatCore.OwnerHandle owner,
        NewConfiguredWorldCatalog navigation,object authenticatedOwnerLease,long connectionGeneration,
        Func<NewFieldAiOwner> currentAuthenticatedOwner,NewMapScopedFieldPolicySet policySet,TimeProvider? time=null)
    {
        ArgumentNullException.ThrowIfNull(serializedHostGate);ArgumentNullException.ThrowIfNull(combat);
        ArgumentNullException.ThrowIfNull(owner);ArgumentNullException.ThrowIfNull(navigation);
        ArgumentNullException.ThrowIfNull(authenticatedOwnerLease);ArgumentNullException.ThrowIfNull(currentAuthenticatedOwner);
        ArgumentNullException.ThrowIfNull(policySet);policy.Validate();
        if(!policySet.Enabled)throw new InvalidDataException("NEW_map_scoped_explicit_enabled_policy_required");
        if(connectionGeneration<1)throw new InvalidDataException("NEW_field_ai_connection");
        gate=serializedHostGate;core=combat;this.owner=owner;this.navigation=navigation;lease=authenticatedOwnerLease;
        this.connectionGeneration=connectionGeneration;readOwner=currentAuthenticatedOwner;this.policySet=policySet;clock=time??TimeProvider.System;started=clock.GetTimestamp();lastTimestamp=started;
        var s=core.Snapshot();var ownedPolicy=core.RuntimePrototypePolicy;
        if(ownedPolicy is null||!ownedPolicy.IsMapScopedV4||s.PolicyId!=ownedPolicy.PolicyId||ownedPolicy.SourcePolicyIdentity!=policySet.Identity||ownedPolicy.SourceEntities.Length!=policySet.Actors.Count||ownedPolicy.AllowedEntities.Length!=policySet.Actors.Values.Count(x=>x.Rule.Attack is not null))throw new InvalidDataException("NEW_map_scoped_runtime_field_profile_required");mapId=s.MapId;mapEpoch=s.MapEpoch;instanceId=s.InstanceId;characterId=s.CharacterId;
        // Explicit tiny field pilot; no city/newcomer/NPC inference from a numeric source bitmask.
        if(mapId!=policySet.MapId||ownedPolicy.MapId!=mapId||s.RuntimeMapId!=1_000_000+mapId||core.IsFaulted)throw new InvalidDataException("NEW_field_ai_owned_map_only");
        if(!navigation.RequirePlayable(mapId).IsWild)throw new InvalidDataException("NEW_field_ai_wild_only");
        // Restore keeps deserialized immutable identity objects. Validate their complete source
        // values against the canonical policy selection, then retain THIS Core-owned object.
        // No packet/DTO enters this binding; equal user-provided rows are never permits.
        slots=new();
        var targets=s.Targets.ToDictionary(t=>t.Identity.EntityId);
        foreach(var canonical in policySet.Actors.Values)
        {
            if(!targets.TryGetValue(canonical.Identity.EntityId,out var target)||target.Identity!=canonical.Identity||
                !Eligible(target.Identity)||!ownedPolicy.SourceEntities.Contains(target.Identity))throw new InvalidDataException("NEW_map_scoped_actual_core_source_binding");
            var rule=canonical.Rule;
            if(!ownedPolicy.FullRosterRules.Any(r=>r.PrototypeId==rule.PrototypeId&&r.ModelId==rule.SourceModelId&&r.MotionKind==rule.MotionKind&&r.StrikeEnabled==(rule.Attack is not null)&&r.MaximumLeash==rule.LeashRange)||ownedPolicy.CanStrike(target.Identity)!=(rule.Attack is not null))throw new InvalidDataException("NEW_map_scoped_rule_domain_policy_binding");
            NewFieldAiPolicy? settings=null;
            if(rule.Attack is {} attack){settings=new NewFieldAiPolicy(rule.MovementSpeed,rule.LeashRange,attack.ContactRange,attack.CooldownMilliseconds);settings.Validate();if(settings.Leash>FieldRuntimeCombatPolicy.Leash)throw new InvalidDataException("NEW_map_scoped_core_leash_limit");}
            else if(rule.MotionKind!="Static"||rule.MovementSpeed!=0||rule.LeashRange!=0)throw new InvalidDataException("NEW_map_scoped_static_policy_binding");
            var selection=canonical with{Identity=target.Identity};
            slots.Add(target.Identity.EntityId,new(target,navigation.Contains(mapId,target.Identity.X,target.Identity.Z),selection,settings));
        }
        if(slots.Count!=policySet.Actors.Count||slots.Count is <1 or >NewMapScopedFieldPolicySet.MaximumActors)throw new InvalidDataException("NEW_map_scoped_actor_budget");
        lock(gate){if(!TryOwner(false,out _))throw new InvalidDataException("NEW_field_ai_authenticated_owner_required");}
    }
    private bool Eligible(MonsterRow row)=>row.MapId==mapId&&row.RuntimeMapId==1_000_000+mapId&&
        row.Role=="Monster"&&row.SourceTable=="creature_spawn"&&row.SourceJoinCombat&&!row.SourceUndead&&!row.Placeholder;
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
    // Only a real successful Core call may record PlayerHit aggro. A serialized/fabricated AttackOutcome is never accepted.
    internal AttackOutcome PlayerAttack(AttackIntent intent,long? expectedRuntimePoseRevision=null)=>PlayerAttack(intent,expectedRuntimePoseRevision,out _);
    internal AttackOutcome PlayerAttack(AttackIntent intent,long? expectedRuntimePoseRevision,out NewFieldWindupHitFeedback? feedback)
    {
        feedback=null;
        lock(gate)
        {
            if(!Clock(out long now)||!TryOwner(true,out var frame)||!Synchronize())return new("Rejected:NEW_ai_owner_or_life");
            if(!slots.TryGetValue(intent.EntityId,out var slot)||slot.Mode==NewFieldAiMode.DisabledNoNavigation)
                return new("Rejected:NEW_ai_pilot_target");
            // Main schema5 damage still addresses spawn. Do not enable ghost hits at the old spawn after a chase.
            bool field=core.RuntimePrototypePolicy is not null;
            if(!field&&(slot.X!=slot.Target.Identity.X||slot.Z!=slot.Target.Identity.Z))return new("Rejected:NEW_ai_dynamic_player_hit_not_integrated");
            if(field&&expectedRuntimePoseRevision is null or <1)return new("Rejected:runtime_pose_required");
            if(intent.MapId!=mapId||intent.MapEpoch!=mapEpoch||intent.WorldRevision!=frame.Position.Revision)
                return new("Rejected:scope");
            var beforeTarget=slot.Target;var beforeHitPose=Pose(slot);
            long displacementLife=(proactive.HitDisplacement||proactive.CompanionAssist)?ReadProactiveLife():-1;
            if(retired)return new("Rejected:NEW_ai_owner_or_life");
            AttackOutcome result;
            try{busy=true;result=field?core.AttackAtRuntimePose(owner,intent,expectedRuntimePoseRevision!.Value):core.Attack(owner,intent);}finally{busy=false;}
            if(result.Code=="Committed")
            {
                if(!Synchronize())return result;
                if(interruptOnHit&&result.Damage>0&&slot.Target.Hp>0&&slot.Target.Generation==beforeTarget.Generation&&
                    ReferenceEquals(slot.Target.Identity,beforeTarget.Identity)&&beforeTarget.Hp-slot.Target.Hp==result.Damage&&Clock(out long hitAt))
                    feedback=InterruptPendingWindup(slot,hitAt);
                if(proactive.HitDisplacement)TryDisplaceAfterCommittedHit(slot,beforeTarget,beforeHitPose,frame,displacementLife,result);
                if(retired)return result; // Core already committed; never revive retired AI or retry the hit.
                if(slot.Target.Hp>0&&slot.Settings is not null){slot.LastHit=now;slot.AcquiredAt=now;slot.AggroSource=NewFieldAggroSource.PlayerHit;SetMode(slot,NewFieldAiMode.Chasing);}
                if(proactive.CompanionAssist)TryAssistAfterCommittedHit(slot,beforeTarget,frame,displacementLife,result,now);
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
            var initial=proactive.Enabled?slots.ToDictionary(x=>x.Key,x=>Pose(x.Value)):null;
            ExpireWindups(now);_=TryAcquireProactive(now,frame);if(retired)return 0;long elapsed=Math.Min(policy.MaximumStepMilliseconds,now-previousTime);previousTime=now;int changed=0;
            TickIdlePatrol(now,frame);if(retired)return 0;
            foreach(var slot in slots.Values)
            {
                if(slot.Settings is not {} settings||slot.Mode is NewFieldAiMode.Dead or NewFieldAiMode.DisabledNoNavigation or NewFieldAiMode.Idle)continue;var before=Pose(slot);double homeX=slot.Target.Identity.X,homeZ=slot.Target.Identity.Z;
                bool chase=frame.Alive&&HasAggro(slot,now)&&
                    Distance(frame.Position.X,frame.Position.Z,homeX,homeZ)<=settings.Leash&&
                    navigation.Contains(mapId,frame.Position.X,frame.Position.Z);
                if(retired)return 0;
                // NEW disengagement policy: a windup locks movement only while chase
                // remains eligible. Leaving contact range alone does not cancel it.
                // Do not refund LastStrike or LockedStrikeCooldown on cancellation.
                if(windups.ContainsKey(slot.Target.Identity.EntityId))
                {
                    if(chase)continue;
                    windups.Remove(slot.Target.Identity.EntityId);
                }
                if(!chase){ClearAggro(slot);SetMode(slot,NewFieldAiMode.Returning);}
                if(chase&&Distance(slot.X,slot.Z,frame.Position.X,frame.Position.Z)<=settings.Range&&
                    navigation.ContainsSegment(mapId,slot.X,slot.Z,frame.Position.X,frame.Position.Z))
                {SetMode(slot,NewFieldAiMode.Chasing);}
                else
                {
                    double destinationX=chase?frame.Position.X:homeX,destinationZ=chase?frame.Position.Z:homeZ;
                    double step=settings.Speed*elapsed/1000d;
                    // NEW contact-spacing rule for this existing opt-in owner. Keep full route
                    // budget around obstructions; direct visible chase must not step into the player.
                    if(chase&&navigation.ContainsSegment(mapId,slot.X,slot.Z,destinationX,destinationZ))
                        step=ContactLimitedStep(step,Distance(slot.X,slot.Z,destinationX,destinationZ),settings.Range);
                    if(!TryMove(slot,destinationX,destinationZ,step,out bool reachedDestination))
                    {ClearAggro(slot);SetMode(slot,NewFieldAiMode.Blocked);}
                    else if(reachedDestination&&!chase){slot.PatrolDisplaced=false;SetMode(slot,NewFieldAiMode.Idle);}
                    else SetMode(slot,chase?NewFieldAiMode.Chasing:NewFieldAiMode.Returning);
                }
                if(Pose(slot)!=before)changed++;
            }
            return initial is null?changed:slots.Count(x=>Pose(x.Value)!=initial[x.Key]);
        }
    }
    // Tiny NEW inward allowance avoids floating-point stalls just outside exact attack range.
    // Callers supply the already validated finite policy and bounded movement/owner values.
    internal static double ContactLimitedStep(double budget,double distance,double range)=>
        Math.Min(budget,Math.Max(0,distance-(range-Math.Min(0.000001,range/2))));
    private bool TryMove(Slot slot,double tx,double tz,double budget,out bool reachedDestination)
    {
        reachedDestination=false;
        if(slot.Settings is not {} settings)return false;
        var route=navigation.FindAuthoritativePath(mapId,slot.X,slot.Z,tx,tz);
        if(route is null||route.Count is <1 or >256)return false;
        // Verify the entire route before mutating even one runtime coordinate. Leash is convex;
        // every waypoint/segment endpoint must remain in the source-spawn disk.
        double x=slot.X,z=slot.Z,length=0;
        foreach(var p in route)
        {
            if(!double.IsFinite(p.X)||!double.IsFinite(p.Z)||Distance(p.X,p.Z,slot.Target.Identity.X,slot.Target.Identity.Z)>settings.Leash||
                !navigation.ContainsSegment(mapId,x,z,p.X,p.Z))return false;
            length+=Distance(x,z,p.X,p.Z);if(length>settings.Leash*4)return false;x=p.X;z=p.Z;
        }
        if(Distance(x,z,tx,tz)>0.001)return false;
        double routeEndX=x,routeEndZ=z;
        // Do not consume across a corner and then reject the whole safe route because
        // its start-to-end chord cuts an obstacle. Keep the last directly reachable
        // waypoint; straight paths keep their budget and unused corner budget is discarded.
        if(!NewFieldPathCornerStep.TryStep(slot.X,slot.Z,route.Select(p=>(p.X,p.Z)),budget,
            (nextX,nextZ)=>navigation.ContainsSegment(mapId,slot.X,slot.Z,nextX,nextZ),out x,out z))return false;
        if(!navigation.ContainsSegment(mapId,slot.X,slot.Z,x,z))return false;
        if(x!=slot.X||z!=slot.Z){slot.X=x;slot.Z=z;Bump(slot);}
        // The admitted nav endpoint may be a float-quantized version of the
        // double source home. Never snap: settle only after reaching THIS full-route
        // endpoint, whose existing <=0.001 requested-destination check already passed.
        reachedDestination=x==routeEndX&&z==routeEndZ;return true;
    }
    // A helper may rebind only this exact immutable policy object. All cooldown lives
    // on controller slots and is measured at consumption, never on dispatcher lifetime.
    internal void BindPolicy(NewMapScopedFieldPolicySet candidate)
    {lock(gate){if(retired||busy||!ReferenceEquals(candidate,policySet))throw new InvalidOperationException("NEW_map_scoped_foreign_policy_or_retired");}}
    internal StrikePermit? TryIssueStrike(uint entityId)
    {
        lock(gate)
        {
            if(!Clock(out long now)||!TryOwner(true,out var frame)||!Synchronize()||!slots.TryGetValue(entityId,out var slot)||
                !StrikeEligible(slot,frame,now))return null;
            if(slot.Pending is {} pending&&now-pending.Context.IssuedAtMilliseconds>policy.MaximumStepMilliseconds)slot.Pending=null;
            if(slot.Pending is not null)return null;
            var p=frame.Position;
            var permit=new StrikePermit(new(policySet.Identity,instanceId,mapId,mapEpoch,connectionGeneration,characterId,p.Revision,p.X,p.Z,
                entityId,slot.Target.Identity.PrototypeId,slot.Target.Generation,slot.Target.Revision,slot.PoseRevision,slot.X,slot.Z,now,slot.Target.Identity));
            slot.Pending=permit;return permit;
        }
    }
    // At-most-once synchronous in-process dispatch. The context is informational; only THIS method
    // consuming the exact object grants dispatch. It is not an authorization transferable across awaits.
    internal bool TryConsume(StrikePermit permit,Action<NewFieldAiStrike,NewMapScopedFieldPolicySelection> dispatch)
    {
        ArgumentNullException.ThrowIfNull(dispatch);
        lock(gate)
        {
            if(windupLife is not null&&!beginningWindup)return false;
            if(permit is null||!Clock(out long now)||!TryOwner(true,out var frame)||!Synchronize()||
                !slots.TryGetValue(permit.Context.EntityId,out var slot)||!ReferenceEquals(slot.Pending,permit))return false;
            slot.Pending=null; // A stale/failed attempt retires this capability too.
            var c=permit.Context;var p=frame.Position;
            if(!StrikeEligible(slot,frame,now)||now-c.IssuedAtMilliseconds>policy.MaximumStepMilliseconds||
                c.WorldRevision!=p.Revision||c.OwnerX!=p.X||c.OwnerZ!=p.Z||c.Generation!=slot.Target.Generation||
                c.TargetRevision!=slot.Target.Revision||c.PoseRevision!=slot.PoseRevision||c.X!=slot.X||c.Z!=slot.Z||
                c.PolicyId!=policySet.Identity||!ReferenceEquals(c.SourceIdentity,slot.Selection.Identity))return false;
            // NEW enrage is sampled only at actual consumption. Never rewrite an owed cooldown on damage.
            int? interval=proactive.EnrageAtQuarterHealth&&SourceSenseAdmitted(slot)?(slot.Target.Hp<=NewCombatPolicy.MaximumHp/4?1000:slot.Settings!.StrikeCooldownMilliseconds):null;
            slot.LastStrike=now;slot.LockedStrikeCooldown=interval??0;
            try{busy=true;dispatch(c with{ConsumedAtMilliseconds=now,ConsumedCooldownMilliseconds=interval},slot.Selection);return true;}
            catch{Retire();throw;}
            finally{busy=false;}
        }
    }
    private bool StrikeEligible(Slot slot,NewFieldAiOwner frame,long now)=>slot.Settings is not null&&!windups.ContainsKey(slot.Target.Identity.EntityId)&&
        (slot.LastStrike<0||now-slot.LastStrike>=(slot.LockedStrikeCooldown>0?slot.LockedStrikeCooldown:slot.Settings!.StrikeCooldownMilliseconds))&&ContactEligible(slot,frame,now);
    private bool ContactEligible(Slot slot,NewFieldAiOwner frame,long now)=>slot.Settings is {} settings&&slot.Mode==NewFieldAiMode.Chasing&&slot.Target.Hp>0&&
        HasAggro(slot,now)&&
        Distance(slot.X,slot.Z,slot.Target.Identity.X,slot.Target.Identity.Z)<=settings.Leash&&
        Distance(frame.Position.X,frame.Position.Z,slot.Target.Identity.X,slot.Target.Identity.Z)<=settings.Leash&&
        Distance(slot.X,slot.Z,frame.Position.X,frame.Position.Z)<=settings.Range&&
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
            // Idle patrol retains Idle while displaced. Death must return that live mobile slot too;
            // static/home slots stay idle, and map/lease changes above still retire the controller.
            if(!frame.Alive){windups.Clear();foreach(var s in slots.Values){s.Pending=null;s.LockedStrikeCooldown=0;ClearAggro(s);if(s.Mode is NewFieldAiMode.Chasing or NewFieldAiMode.Blocked||s.Mode==NewFieldAiMode.Idle&&s.Settings is not null&&s.PatrolDisplaced)SetMode(s,NewFieldAiMode.Returning);}return !requireAlive;}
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
                if(!targets.TryGetValue(slot.Target.Identity.EntityId,out var t)||!ReferenceEquals(t.Identity,slot.Selection.Identity)||t.Identity!=slot.Target.Identity||t.Generation<slot.Target.Generation||t.Revision<slot.Target.Revision){Retire();return false;}
                if(t.Generation!=slot.Target.Generation)
                {
                    windups.Remove(t.Identity.EntityId);slot.PatrolWaypoint=0;slot.PatrolDisplaced=false;slot.PatrolResumeAt=0;slot.X=t.Identity.X;slot.Z=t.Identity.Z;ClearAggro(slot);slot.LastStrike=-1;slot.LockedStrikeCooldown=0;
                    slot.Mode=t.Hp>0?(navigation.Contains(mapId,slot.X,slot.Z)?NewFieldAiMode.Idle:NewFieldAiMode.DisabledNoNavigation):NewFieldAiMode.Dead;Bump(slot);
                }
                else if(t.Hp<=0&&slot.Mode!=NewFieldAiMode.Dead){windups.Remove(t.Identity.EntityId);ClearAggro(slot);slot.LockedStrikeCooldown=0;SetMode(slot,NewFieldAiMode.Dead);}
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
    private static void Bump(Slot s){if(s.Settings is not null)s.PoseRevision=checked(s.PoseRevision+1);s.Pending=null;}
    private static void SetMode(Slot s,NewFieldAiMode mode){if(mode!=NewFieldAiMode.Idle)s.PatrolResumeAt=0;if(s.Mode!=mode){s.Mode=mode;Bump(s);}}
    private void Retire(){retired=true;windups.Clear();foreach(var s in slots.Values){s.Mode=NewFieldAiMode.Retired;s.Pending=null;s.PatrolResumeAt=0;s.LockedStrikeCooldown=0;ClearAggro(s);}}
    public void Dispose(){lock(gate){if(busy)throw new InvalidOperationException("NEW_field_ai_reentrant_dispose");Retire();}}
}
