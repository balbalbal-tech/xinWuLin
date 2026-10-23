using System.Collections.ObjectModel;
using Jianxia2.MobileWorldRegions;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.ActiveAiOwnership;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;

namespace Jianxia2.Server.GS.WalkStep;

public sealed record OrdinaryProjectedInspection(New_MobileSourcePointSample SourcePoint,SourceLocation Location,
    MovementContext Context,WalkWorldSnapshot World,ObjectSampleState Sample,object RootLifetime);
public sealed record OrdinaryNpcHealth(int Hp,int MaxHp,int Mp,int MaxMp,bool IsDead);
public sealed record OrdinaryNpcInspection(object RootLifetime,object FifoLifetime,object RegionOwner,bool Live,
    bool PoolResolvesSame,bool SameFifo,bool AttributeOwnerIsSelf,int Kind,int Flags,int QueueCount,
    int Counter18B0,int Idle18C4,long LastFrame,long Completed,FiniteHeartbeatResult? LastResult,
    int Action,int Duration,bool OwnsOccupancy,long DeathNotifications,bool IsDead);

// NEW bounded managed slot/occupancy ownership for one stationary ordinary NPC.
// The explicit shared-pool profile reserves its actual NPC index beside avatars.
// Legacy fixtures retain a private slot. Constructor children/FIFO and finite
// authority remain exact-owned; this is not original native allocation/registration.
public sealed partial class NewOrdinaryNpcRuntime : IDisposable
{
    private New_MobileSourcePointSample? projectedSource;
    private readonly Jianxia2.Shared.MobileConfiguredSpawnDescriptor? configuredDescriptor;
    private readonly object gate;
    private readonly int? sourceHealthMaximum;
    private readonly NewMobileRuntimeRegistry.OrdinaryNpcMembership? poolMembership;
    private readonly object regionOwner;
    private readonly Recovered_NpcFreshConstruction?[] slots=new Recovered_NpcFreshConstruction?[2];
    private readonly Recovered_NpcFreshConstruction root;
    private readonly FiniteWalkAuthority authority;
    private readonly object fifo;
    private readonly ulong address;
    private bool disposed,blocked,walkQueued;
    private readonly bool walkDemo;
    private readonly int? stopAfterSteps;
    private int committedWalkSteps;
    private bool stopQueued;
    private MetricPoint walkTarget;
    private long lastFrame,completed;
    private FiniteHeartbeatResult? lastResult;
    private static long serial;
    public const string Policy="new-stationary-ordinary-npc-heartbeat-v1";
    // Explicit NEW actual-source-point constructor; legacy numeric constructor retains its fixture domain.
    public static NewOrdinaryNpcRuntime CreateProjected(uint sourceId,int template,object regionOwner,
        New_MobileSourcePointProjection projection,MetricPoint actualTemplateMetric,sbyte direction,NewMobileRuntimeRegistry playerRegistry,int initialHp=100,int initialMaxHp=100,bool practiceWander=false,bool enduranceTarget=false,bool rootEnemyChase=false,bool enduranceCamp=false,Jianxia2.Shared.MobileNpcHealthDomainV2? gsHealthDomain=null,Jianxia2.Shared.MobileNpcLifecycleDomainV1? gsLifecycleDomain=null,Jianxia2.Shared.MobileConfiguredSpawnDescriptor? configuredSpawn=null)
    {
        ArgumentNullException.ThrowIfNull(projection);ArgumentNullException.ThrowIfNull(playerRegistry);
        playerRegistry.ValidateOrdinarySourceWorld(projection.World);
        var point=projection.Classify(projection.World.Navigation,actualTemplateMetric)
            ??throw new NotSupportedException("ordinary_template_source_point_outside_supported_wor");
        return new(sourceId,template,regionOwner,point.ClassifiedNativeX,point.ClassifiedNativeY,direction,initialHp,initialMaxHp,playerRegistry,null,null,null,point,practiceWander,enduranceTarget:enduranceTarget,rootEnemyChase:rootEnemyChase,enduranceCamp:enduranceCamp,gsHealthDomain:gsHealthDomain,gsLifecycleDomain:gsLifecycleDomain,configuredSpawn:configuredSpawn);
    }
    public NewOrdinaryNpcRuntime(uint sourceId,int template,object regionOwner,int nativeX,int nativeY,sbyte direction,int hp=100,int maxHp=100,NewMobileRuntimeRegistry? playerRegistry=null,MetricNavigation? walkNavigation=null,MetricPoint? walkOrigin=null,int? stopAfterSteps=null)
        :this(sourceId,template,regionOwner,nativeX,nativeY,direction,hp,maxHp,playerRegistry,walkNavigation,walkOrigin,stopAfterSteps,null) {}
    private NewOrdinaryNpcRuntime(uint sourceId,int template,object regionOwner,int nativeX,int nativeY,sbyte direction,int hp,int maxHp,NewMobileRuntimeRegistry? playerRegistry,MetricNavigation? walkNavigation,MetricPoint? walkOrigin,int? stopAfterSteps, New_MobileSourcePointSample? sourcePoint,bool practiceWander=false, NewSourceTable5TemplateCapability? originalTable5=null, Recovered_Table5RegistryOwner? table5Registry=null,bool nativeSourcePair=false,bool enduranceTarget=false,bool rootEnemyChase=false,bool enduranceCamp=false,Jianxia2.Shared.MobileNpcHealthDomainV2? gsHealthDomain=null,Jianxia2.Shared.MobileNpcLifecycleDomainV1? gsLifecycleDomain=null,Jianxia2.Shared.MobileConfiguredSpawnDescriptor? configuredSpawn=null)
    {
        ArgumentNullException.ThrowIfNull(regionOwner);
        if(configuredSpawn is {} configured)
        {
            Jianxia2.Shared.MobileConfiguredSpawnCatalog.RequireCanonical(configured);
            if(sourcePoint is null||configured.RuntimeUid!=sourceId||configured.PrototypeId!=template||configured.MapId!=sourcePoint.Projection.World.Map.MobileMapId||sourcePoint.Metric!=new MetricPoint(configured.X,configured.Z)||practiceWander||rootEnemyChase||enduranceTarget||enduranceCamp||walkNavigation is not null||originalTable5 is not null||nativeSourcePair)
                throw new ArgumentException("configured_runtime_exact_stationary_owner");
            if(configured.Role==Jianxia2.Shared.MobileConfiguredSpawnRole.CombatMonster)
            {
                if(gsHealthDomain is null||gsLifecycleDomain is null||sourcePoint.ClassifiedNativeX!=configured.NativeX||sourcePoint.ClassifiedNativeY!=configured.NativeY||sourcePoint.Location.RegionArrayIndex!=configured.SourceRegion||sourcePoint.Location.CellX!=configured.CellX||sourcePoint.Location.CellY!=configured.CellY)
                    throw new ArgumentException("configured_runtime_source_health_binding");
            }
            else if(gsHealthDomain is not null||gsLifecycleDomain is not null||hp!=100||maxHp!=100)throw new ArgumentException("configured_noncombat_has_no_combat_domain");
        }
        if(sourceId==0 || nativeX<0 || nativeY<0)throw new ArgumentOutOfRangeException(nameof(sourceId));
        if((originalTable5 is null)!=(table5Registry is null) || originalTable5 is not null &&
            (playerRegistry is not null&&!nativeSourcePair || walkNavigation is not null || sourcePoint is not null || practiceWander || rootEnemyChase || stopAfterSteps is not null ||
             !NewSourceTable5TemplateCapability.IsCanonical(originalTable5) || template!=originalTable5.HpRecoveryFlag14D0))
            throw new ArgumentException("table5_capability_requires_explicit_isolated_native_profile");
        if(nativeSourcePair&&(originalTable5 is null||playerRegistry is null||regionOwner is not NewMobileRuntimeRegistry.NativeTable5PairWorld))throw new ArgumentException("exact_private_native_pair_required");
        if(enduranceCamp&&(!enduranceTarget||rootEnemyChase||sourceId is not (28733 or 28734 or 28735 or 28736 or 28742 or 28743 or 28744 or 28745 or 28746 or 28747 or 28748 or 28782 or 28783 or 28784 or 28785 or 28787 or 28788 or 28789 or 28790 or 28791 or 28817 or 28818 or 28819 or 28820 or 28821 or 28824 or 28825 or 28826)))throw new ArgumentException("ordinary_endurance_camp_exact_stationary_target");
        if(enduranceTarget&&(sourcePoint is null||(!enduranceCamp&&sourceId!=28732)||template!=1183||practiceWander||walkNavigation is not null||hp!=Jianxia2.Shared.MobileBladeRootEnduranceContract.TargetHealth.MaxHp||maxHp!=Jianxia2.Shared.MobileBladeRootEnduranceContract.TargetHealth.MaxHp||originalTable5 is not null||nativeSourcePair))
            throw new ArgumentException("ordinary_endurance_requires_exact_projected_stationary28732");
        if(gsHealthDomain is not null)
        {
            Jianxia2.Shared.MobileNpcHealthDomainContract.ValidateDescriptor(gsHealthDomain);
            if(sourcePoint is null||sourcePoint.Projection.World.Map.MobileMapId!=8||(configuredSpawn is null?sourceId!=28732:configuredSpawn.Role!=Jianxia2.Shared.MobileConfiguredSpawnRole.CombatMonster)||template!=1183||
                practiceWander||rootEnemyChase||enduranceTarget||enduranceCamp||walkNavigation is not null||originalTable5 is not null||nativeSourcePair||
                hp!=gsHealthDomain.MaxHp||maxHp!=gsHealthDomain.MaxHp)
                throw new ArgumentException("ordinary_gs_health_exact_projected_stationary_target");
        }
        sourceHealthMaximum=enduranceTarget?hp:null;
        configuredDescriptor=configuredSpawn;
        this.practiceWander=practiceWander;this.rootEnemyChase=rootEnemyChase;
        if(rootEnemyChase&&(practiceWander||sourcePoint is null||sourcePoint.Projection.World.Map.MobileMapId!=8||sourceId!=28732||template!=1183||hp!=maxHp||maxHp!=Jianxia2.Shared.MobileBladeRootEnduranceContract.TargetHealth.MaxHp||walkNavigation is not null||originalTable5 is not null||nativeSourcePair))throw new ArgumentException("ordinary_root_enemy_chase_profile");
        if(practiceWander&&(sourcePoint is null||sourceId is not (28732 or 28733 or 28734 or 28735 or 28736 or 28742 or 28743 or 28744 or 28745 or 28746 or 28747 or 28748 or 28782 or 28783 or 28784 or 28785 or 28787 or 28788 or 28789 or 28790 or 28791 or 28817 or 28818 or 28819 or 28820 or 28821 or 28824 or 28825 or 28826)||template!=1183||walkNavigation is not null))throw new ArgumentException("ordinary_wander_profile");
        projectedSource=sourcePoint;this.regionOwner=regionOwner;walkDemo=walkNavigation is not null;
        if(gsLifecycleDomain is not null)
        {
            Jianxia2.Shared.MobileNpcLifecycleDomainContract.RequireHealth(gsLifecycleDomain,gsHealthDomain);
            practiceRespawnFrames=gsLifecycleDomain.RespawnFrames;
        }
        practiceRespawn540=sourcePoint is not null&&(configuredSpawn?.Role==Jianxia2.Shared.MobileConfiguredSpawnRole.CombatMonster||sourceId is (28732 or 28733 or 28734 or 28735 or 28736 or 28742 or 28743 or 28744 or 28745 or 28746 or 28747 or 28748 or 28782 or 28783 or 28784 or 28785 or 28787 or 28788 or 28789 or 28790 or 28791 or 28817 or 28818 or 28819 or 28820 or 28821 or 28824 or 28825 or 28826))&&template==1183;
        if(walkDemo!=(walkOrigin is not null))throw new ArgumentException("Both actual navigation and metric origin are required.");
        if(stopAfterSteps is not null && (stopAfterSteps!=2 || !walkDemo))throw new ArgumentException("Controlled stop requires the walk demo and exactly two steps.");
        this.stopAfterSteps=stopAfterSteps;
        long id=Interlocked.Increment(ref serial);
        address=checked((ulong)id*0x10000UL); // NEW logical address for actual self-relative headers.
        int originX=nativeX/512*512,originY=nativeY/1024*1024,cx=(nativeX-originX)/32,cy=(nativeY-originY)/32;
        poolMembership=playerRegistry?.NewAcquireOrdinaryNpc();gate=poolMembership?.Gate??new object();
        FiniteWalkAuthority? claimed=null;
        try
        {
            root=Recovered_NpcFreshConstruction.New_ConstructCompactFreshAt5a8f9c().State??throw new InvalidOperationException("Ordinary root construction failed.");
            root.Recovered_StoreIdentityAt4d4878(sourceId);root.Recovered_SetupIndexAt5ae3ee(poolMembership?.Index??1);
            root.NewInitializeUnpublishedOrdinary(template,hp,maxHp,cx,cy,(nativeX-originX-cx*32)*1024,(nativeY-originY-cy*32)*1024,direction,sourcePoint?.Projection.World.WorldIndex??100,sourcePoint?.Location.RegionArrayIndex??0);
            if(originalTable5 is not null)root.NewInitializeUnpublishedTable5Identity(originalTable5);
            if(nativeSourcePair)root.NewInitializeUnpublishedTable5SearchD6(originalTable5!);
            if(gsHealthDomain is not null)root.NewInitializeUnpublishedGsHealthRespawn(gsHealthDomain.MaxHp,practiceRespawnFrames,configuredSpawn?.RuntimeUid??28732);
            else if(practiceRespawn540)root.NewInitializeUnpublishedPracticeRespawn540(enduranceTarget?hp:144,enduranceTarget,enduranceCamp);
            slots[1]=root;fifo=root.NewMobileQueueIdentity;
            // This actual owned overlay models only this stationary member. Unknown
            // terrain never becomes passable; no navigation or native occupancy claim.
            var occupancy=Enumerable.Repeat<byte?>(0,512).ToArray();occupancy[cy*16+cx]=1;
            // Actual construction-stage private membership, as in the Hero binding.
            // BindMetric then makes native space unknown and owns metricMembers;
            // this historical seed is never used as current metric occupancy.
            var empty=Enumerable.Repeat<byte?>(0,512).ToArray();
            string identity=$"{Policy}/{sourceId}/{id}";
            poolMembership?.Bind(root,identity);
            var world=new WalkWorldSnapshot(identity+"/region",0,sourcePoint?.Projection.World.WorldIndex??100,sourcePoint?.Location.RegionArrayIndex??0,sourcePoint?.Projection.World.Regions.Count??1,originX,originY,new uint?[512],new int?[512],occupancy,empty,empty,Policy+": actual managed stationary overlay, unknown terrain/trigger plane");
            var seed=new WalkRootSeed{Identity=identity,Basis=Policy,RootPoolIndex0C=K(root.CurrentIndexAt0c),PoolCount=K(poolMembership?.Count??slots.Length),
                PoolSlotRootIdentity=K(PoolResolves()?identity:throw new InvalidOperationException()),
                ContextOwnerRootIdentity=K(ReferenceEquals(root.CurrentOwnerAt118,root)?identity:throw new InvalidOperationException()),
                OwnsCurrentOccupancy=K(occupancy[cy*16+cx]==1),TriggerCache110C=K(I(0x110c))};
            claimed=FiniteWalkAuthority.BindHeldRoot(root,ReadInitial(originX,originY),new WalkWorldSeed(world),seed);
            authority=claimed;
            if(originalTable5 is not null && authority.NewInstallHeldOriginalTable5Ai(table5Registry!).Disposition!=AiBindingDisposition.Applied)
                throw new InvalidOperationException("Source table5 identity was not admitted by the actual held-root bridge.");
            if(walkDemo)
            {
                var point=walkOrigin!.Value;walkTarget=new(point.X-1,point.Z);
                if(!walkNavigation!.TryPlan(point,walkTarget,out var route,out _) || route!.Waypoints.Count!=1 || route.Waypoints[0]!=walkTarget)
                    throw new InvalidOperationException("ordinary_walk_demo_requires_direct_valid_navigation");
                authority.NewInitializeOrdinaryMetricSpeed(root);
                authority.BindMetric(walkNavigation,new(sourceId,checked((ulong)id),1),point,new(-1,0),1);
            }
            else
            {
                authority.NewBindOrdinaryDeathDomain(root,slots,playerRegistry,poolMembership is null?null:PoolResolves);
                if(practiceWander)authority.NewBindPracticeWander(root,sourcePoint!,new(sourceId,checked((ulong)id),1),NativeFacing(direction));
                else if(rootEnemyChase)authority.NewBindRootEnemyChase(root,sourcePoint!,new(sourceId,checked((ulong)id),1),NativeFacing(direction));
            }
        }
        catch {slots[1]=null;poolMembership?.Release();if(claimed is not null)claimed.DisposeHeldRoot();else root?.Dispose();throw;}
    }
    private void ValidateProjectedSource()
    {
        if(projectedSource is not{} point)return;
        var current=point.Projection.Classify(point.Projection.World.Navigation,point.Metric);
        if(current is null||current.ClassifiedNativeX!=point.ClassifiedNativeX||current.ClassifiedNativeY!=point.ClassifiedNativeY||
            !ReferenceEquals(current.Location.Region,point.Location.Region))throw new InvalidOperationException("ordinary_projected_source_owner_changed");
    }
    public New_MobileSourcePointSample? InspectProjectedSource()
    {lock(gate){RequireLive();ValidateProjectedSource();return projectedSource;}}
    public OrdinaryProjectedInspection InspectProjectedState()
    {
        lock(gate)
        {
            RequireLive();ValidateProjectedSource();var point=projectedSource??throw new NotSupportedException("legacy_ordinary_numeric_fixture_domain");
            var current=authority.Snapshot();
            return new(point,current.Root.Location.Value,current.Root.Context.Value,current.World,ReadSamplingState().Sample,root);
        }
    }
    public OrdinaryNpcHealth CaptureHealth()
    {lock(gate){RequireLive();var s=authority.Snapshot().Root;var a=s.Attributes;return new(a[2],a[1],a[15],a[14],(s.Flags138.Value&2)!=0);}}
    public SourceSubjectState ReadSamplingState()
    {
        lock(gate)
        {
            RequireLive();ValidateProjectedSource();var s=authority.Snapshot().Root;
            int hp=s.Attributes[2],max=s.Attributes[1];
            int x,y;byte direction;
            if(walkDemo)
            {
                var m=authority.CaptureMetricOwned().State;
                if(!MetricProjection.TryBusinessMirror(m.Position,out var mirror))throw new InvalidOperationException("ordinary_metric_projection");
                x=mirror.ScriptX;y=mirror.ScriptY;direction=checked((byte)(((int)Math.Round(Math.Atan2(m.Facing.Z,m.Facing.X)*32/Math.PI,MidpointRounding.AwayFromZero)%64+64)%64)); // Existing NEW metric output-only direction mirror.
            }
            else {var l=s.Location.Value;x=l.BaseX+(l.OffsetX>>10);y=l.BaseY+(l.OffsetY>>10);direction=(byte)l.Direction;}
            return new(s.Flags138.Value,s.Attributes[0xc1],I(0x1358),I(0x135c),I(0x133c),
                new(x,y,direction,s.Action140.Value,checked((byte)(max>10000?hp/(max/100):hp*100/max))));
        }
    }
    // Explicit controlled runtime transaction, not a recovered damage/heal/revive writer.
    public void SetHealth(int hp,int maxHp,sbyte? controlledLastHitDirection=null)
    {
        lock(gate)
        {
            RequireLive();if(sourceHealthMaximum is {} admittedMax&&maxHp!=admittedMax)throw new InvalidOperationException("ordinary_source_health_max_immutable");if(walkDemo)throw new InvalidOperationException("ordinary_walk_demo_health_fixed");
            if((practiceWander||rootEnemyChase)&&authority.NewPracticeWanderHasMotion)
            {
                retiredWanderMotion=rootEnemyChase?authority.NewSetRootEnemyChaseHealth(root,hp,maxHp,controlledLastHitDirection):authority.NewSetPracticeWanderHealth(root,hp,maxHp,controlledLastHitDirection);
                projectedSource=authority.NewReadPracticeWanderPoint();
            }
            else authority.NewSetStationaryOrdinaryHealth(root,hp,maxHp,controlledLastHitDirection);
            if(hp==0)authority.NewRetireLieyangSlow(root,Jianxia2.Shared.MobileLieyangSlowRetirement.Death);
            if(hp>0 && blocked && lastResult?.BoundaryPc==0x5aa992)blocked=false;
        }
    }
    public FiniteHeartbeatResult? Continue(AcceptedCoreFrame frame,Action<OrdinaryNpcDeathEvent>? onDeath=null,Action<int,NewMobileMetricSnapshot>? onWalk=null)
        =>ContinueWithWalkNotifications(frame,onDeath,onWalk is null?null:n=>onWalk(n.CommandKind,n.Snapshot));
    public FiniteHeartbeatResult? ContinueWithWalkNotifications(AcceptedCoreFrame frame,Action<OrdinaryNpcDeathEvent>? onDeath=null,Action<New_OrdinaryWalkNotification>? onWalk=null)
    {
        ArgumentNullException.ThrowIfNull(frame);
        lock(gate)
        {
            RequireLive();
            if(blocked)return lastResult;
            if(frame.Context.Frame<=lastFrame)throw new InvalidOperationException("Ordinary NPC accepted-frame replay.");
            var before=authority.Snapshot();lastFrame=frame.Context.Frame;
            var observations=new FiniteHeartbeatObservations{RootLifetime=root,ExpectedRevision=before.RootRevision,
                Provenance=Policy+"/actual-root-readback",RootAddress=K(address),GlobalR12EF08=K(NewMobileRuntimeProfile.GlobalR)};
            var previousMetric=walkDemo?authority.CaptureMetricOwned().State:null;
            if(walkDemo||(practiceWander||rootEnemyChase)&&authority.NewPracticeWanderHasMotion)
            {
                if(practiceWander||rootEnemyChase)
                {
                    var wasMoving=authority.CaptureMetricOwned().State.Moving;
                    New_OrdinarySuccessfulCommand? established=null;
                    var result=authority.NewContinuePracticeWander(frame,observations,(kind,sourceSnapshot)=>
                    {
                        if(established is not null)throw new InvalidOperationException("ordinary_duplicate_successful_command_callback");
                        established=New_OrdinarySuccessfulCommand.Capture(frame.Context.Frame,root,kind,sourceSnapshot);
                    });
                    lastResult=result.Heartbeat;
                    authority.NewSyncPracticeWanderPoint();projectedSource=authority.NewReadPracticeWanderPoint();
                    // Preserve the existing notification and post-sync snapshot. Only
                    // the actual permitted callback above supplies source provenance;
                    // diagnostic Events.Any or natural arrival cannot mint it.
                    var current=authority.CaptureMetricOwned();
                    if(result.Events.Any(e=>e.Kind=="established")||wasMoving&&!current.State.Moving)
                        onWalk?.Invoke(new(current.State.Moving?2:1,current,established));
                }
                else lastResult=authority.ContinueHeldMetricWithActualStop(frame,observations,(kind,sourceSnapshot)=>
                    onWalk?.Invoke(new(kind,sourceSnapshot,New_OrdinarySuccessfulCommand.Capture(frame.Context.Frame,root,kind,sourceSnapshot))),new ActualWalkDemoStopSource(this,root)).Heartbeat;
            }
            else lastResult=authority.ContinueHeldFiniteHeartbeatAndApply(frame,observations,e=>
                {
                    if(!ReferenceEquals(e.RootLifetime,root)||e.SourceId!=root.CurrentIdentityAt08)
                        throw new InvalidOperationException("ordinary_death_root_identity");
                    onDeath?.Invoke(e);
                });
            if(lastResult.FullHeartbeatCompleted)
            {
                completed++;
                if(stopAfterSteps is {} limit && !stopQueued && previousMetric is not null)
                {
                    var current=authority.CaptureMetricOwned().State;
                    // NEW optional gameplay rule. Count only actual committed movement,
                    // then enqueue; the NEXT source dispatch owns the stop/event.
                    if(current.Position!=previousMetric.Position)committedWalkSteps++;
                    if(committedWalkSteps==limit && current.Moving)
                    {
                        var queued=authority.QueueMetric(1,current.Position,true);
                        if(!queued.Accepted)throw new InvalidOperationException("ordinary_stop_demo_queue:"+queued.Code);
                        stopQueued=true;
                    }
                }
            }
            else blocked=true; // Preserve source prefix, contain only this NPC. Sampling remains live.
            return lastResult;
        }
    }
    // Bind the actual ordinary root to the already recovered companion-prefix reader.
    // NonPlayer is selected only by its live +138 flags; no Player data is invented.
    private sealed class ActualWalkDemoStopSource(NewOrdinaryNpcRuntime owner,Recovered_NpcFreshConstruction expected):IExternal_CompanionStopPrefix
    {
        public uint ReadNpc32(int offset)
        {
            if(!Monitor.IsEntered(owner.gate)||!owner.walkDemo||!ReferenceEquals(expected,owner.root)||offset!=0x138)
                throw new InvalidOperationException("ordinary_walk_stop_actual_owner");
            owner.RequireLive();
            return expected.ReadKnownDword(offset);
        }
        public ulong ResolvePlayer4d4f3c(int index)=>throw new NotSupportedException("ordinary_walk_stop_player_branch");
        public byte ReadPlayer8(ulong player,int offset)=>throw new NotSupportedException("ordinary_walk_stop_player_branch");
        public uint ReadPlayer32(ulong player,int offset)=>throw new NotSupportedException("ordinary_walk_stop_player_branch");
    }
    public NewMobileMetricSnapshot? FaceIdleTarget(AcceptedCoreFrame frame,Func<NewMobileMetricSnapshot?> resolveTarget)
    {
        lock(gate)
        {
            RequireLive();
            if(!walkDemo||blocked||!stopQueued||lastFrame!=frame.Context.Frame||lastResult?.FullHeartbeatCompleted!=true)return null;
            return authority.NewFaceIdleOrdinaryMetric(frame,resolveTarget);
        }
    }
    public NewMobileMetricSnapshot? CaptureMotion()
    {lock(gate){RequireLive();return walkDemo||(practiceWander||rootEnemyChase)&&authority.NewPracticeWanderHasMotion?authority.CaptureMetricOwned():retiredWanderMotion;}}
    public bool QueueWalkDemoOnce()
    {
        lock(gate)
        {
            RequireLive();if(!walkDemo||walkQueued||blocked)return false;
            var result=authority.QueueMetric(1,walkTarget,false);
            if(!result.Accepted)throw new InvalidOperationException("ordinary_walk_demo_queue:"+result.Code);
            walkQueued=true;return true;
        }
    }
    public OrdinaryNpcInspection Inspect()
    {
        lock(gate)
        {
            RequireLive();var s=authority.Snapshot().Root;var death=authority.NewInspectOrdinaryDeath();
            return new(root,fifo,regionOwner,true,PoolResolves(),authority.NewOwnsMobileFifo(root,fifo),
                root.NewMobileAttributeOwnerIsSelf,s.Kind15C.Value,s.Flags138.Value,s.QueueCount,s.Counter18B0.Value,s.Idle18C4.Value,lastFrame,completed,lastResult,death.Action,death.Duration,!walkDemo&&death.Occupancy,death.Notifications,death.Dead);
        }
    }
    public void Dispose()
    {
        lock(gate)
        {
            if(disposed)return;
            authority.InvalidateHeldRegistration();poolMembership?.Release();slots[1]=null;disposed=true;authority.DisposeHeldRoot();
        }
    }
    private void RequireLive(){ObjectDisposedException.ThrowIf(disposed,this);if(!PoolResolves())throw new InvalidOperationException("Ordinary root slot identity changed.");}
    private bool PoolResolves()=>poolMembership?.Resolves(root)??ReferenceEquals(slots[1],root);
    private static Known<T> K<T>(T v)=>Known<T>.Of(v);
    private int I(int offset)=>unchecked((int)root.ReadKnownDword(offset));
    private ulong Bits(int offset,int width)
    {ulong value=0;var bytes=root.CopyCurrentRange(offset,width);for(int i=0;i<width;i++){if(!bytes[i].IsKnown||bytes[i].Value is null)throw new InvalidOperationException($"Unknown ordinary field +{offset:x}.");value|=(ulong)bytes[i].Value!.Value<<(8*i);}return value;}
    private WalkInitialState ReadInitial(int originX,int originY)
    {
        Recovered_RawNpcCommand C(int o)=>new(I(o),I(o+4),I(o+8),I(o+12),I(o+16),I(o+20));
        var attrs=new Dictionary<int,int>();for(int i=0;i<0x7cc/4;i++)attrs.Add(i,I(0x1c0+4*i));
        int cx=I(0x80),cy=I(0x84);
        return new(){SourceId=K(root.CurrentIdentityAt08),OwnerIndex=K(I(0x13c)),Flags138=K(I(0x138)),Kind15C=K(I(0x15c)),Action140=K(I(0x140)),
            Callback148=K(Bits(0x148,8)),Callback150=K(unchecked((long)Bits(0x150,8))),DispatchFlag158=K((byte)Bits(0x158,1)),
            Flags1448=K(I(0x1448)),Field14CC=K(unchecked((short)Bits(0x14cc,2))),Counter18B0=K(I(0x18b0)),Idle18C4=K(I(0x18c4)),
            Counter18CC=K(I(0x18cc)),FieldEFC=K(I(0xefc)),C=K(C(0x12f0)),D=K(C(0x1308)),S=K(C(0x1320)),
            Location=K(new SourceLocation(I(0x74),I(0x7c),cx,cy,I(0x8c),I(0x90),unchecked((sbyte)Bits(0x94,1)),originX+cx*32,originY+cy*32)),
            Context=K(new MovementContext(I(0x128),I(0x12c),I(0x130),I(0x134))),Attributes=new ReadOnlyDictionary<int,int>(attrs)};
    }
}

public sealed partial class FiniteWalkAuthority
{
    // Explicit NEW movement capability initialization on the actual held attributes.
    // A99=1 only satisfies native establishment; metric movement never interprets it as speed.
    internal void NewInitializeOrdinaryMetricSpeed(Recovered_NpcFreshConstruction expected)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            if(!ReferenceEquals(heldRoot,expected)||metric is not null||state.Data.Flags138!=Known<int>.Of(0)||state.Data.Kind15C!=Known<int>.Of(0)||state.Data.Action140!=Known<int>.Of(0)||state.Queue.Count!=0)
                throw new InvalidOperationException("Unused ordinary root required for metric demo.");
            state.Data=state.Data with {Attributes=new ReadOnlyDictionary<int,int>(new Dictionary<int,int>(state.Data.Attributes){[0x99]=1})};
            revision=checked(revision+1);
        }
    }
    internal void NewSetStationaryOrdinaryHealth(Recovered_NpcFreshConstruction expected,int hp,int maxHp,sbyte? controlledLastHitDirection)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            if(!ReferenceEquals(heldRoot,expected)||metric is not null||state.Data.Flags138!=Known<int>.Of(0)||state.Data.Kind15C!=Known<int>.Of(0)||
                state.Data.Action140!=Known<int>.Of(0)||state.Data.Callback148!=Known<ulong>.Of(0x5bc85e)||state.Queue.Count!=0)
                throw new InvalidOperationException("Exact stationary non-player owner required.");
            if(hp<0||maxHp<1||hp>maxHp||maxHp>1_000_000)throw new ArgumentOutOfRangeException(nameof(hp));
            if(hp==0 && controlledLastHitDirection is not (>=0 and <64))
                throw new ArgumentException("Controlled HP0 requires explicit NEW last-hit direction",nameof(controlledLastHitDirection));
            long next=checked(revision+1);
            var attributes=new ReadOnlyDictionary<int,int>(new Dictionary<int,int>(state.Data.Attributes){[1]=maxHp,[2]=hp});
            if(hp==0)heldRoot!.NewSetOrdinaryLastHitDirection(owner,controlledLastHitDirection!.Value);
            state.Data=state.Data with{Attributes=attributes};pending=null;revision=next;
        }
    }
}
