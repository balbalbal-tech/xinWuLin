using Jianxia2.MobileMetric;
using System.Collections.ObjectModel;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

/// <summary>NEW bounded managed admission owner. BusinessHost must supply authenticated,
/// durable eligible identity under its gate. This component owns real root/player slots,
/// exact selection lifetimes and its opt-in idle region, and never grants movement.</summary>
public sealed partial class NewMobileRuntimeRegistry : IDisposable
{
    private readonly object gate;
    private readonly Recovered_NpcFreshConstruction?[] rootSlots;
    private readonly Entry?[] roots; // root slot zero remains invalid
    private readonly Player?[] players;
    private readonly MetricNavigation? navigation;
    private readonly Func<uint>? readSaveOwnerFrame;
    public NewMobileAdmissionMode Mode {get;}
    private bool IsMetric=>Mode is NewMobileAdmissionMode.MetricV1 or NewMobileAdmissionMode.MetricRepeatedV1;
    private string MetricDefinition=>NewMobileMetricProfile.DefinitionFor(navigation!.Map,Mode==NewMobileAdmissionMode.MetricRepeatedV1);
    private string MetricHash=>NewMobileMetricProfile.HashFor(navigation!.Map,Mode==NewMobileAdmissionMode.MetricRepeatedV1);
    private readonly long[] slotGenerations;
    private static long nextIdentity=0x40000000;
    private bool disposed;
    private sealed class Region
    {
        internal readonly int OriginX,OriginY;
        internal readonly object Member;
        internal readonly uint?[] Terrain=new uint?[512]; // UNKNOWN: no nav authority
        internal readonly int?[] Triggers=Enumerable.Repeat<int?>(0,512).ToArray(); // NEW configured no-trigger policy
        internal readonly byte?[] Occupancy=Enumerable.Repeat<byte?>(0,512).ToArray();
        internal readonly byte?[] Other=Enumerable.Repeat<byte?>(0,512).ToArray();
        internal Region(object member,int x,int y,int cx,int cy)
        {Member=member;OriginX=x;OriginY=y;Occupancy[cy*16+cx]=1;}
        internal WalkWorldSnapshot Seed(string identity)=>new(identity,0,100,0,1,OriginX,OriginY,
            Terrain,Triggers,Occupancy,Other,Other,NewMobileRuntimeProfile.WorldPolicy+": explicitly configured empty trigger plane, unknown terrain, no movement");
    }
    private sealed class Entry(NewMobileRuntimeHandle handle,Recovered_NpcFreshConstruction root,Player player,int playerPoolIndex,int npcPoolIndex,PlayerReservation? reservation,AvatarNpcReservation? npcReservation,Region region,FiniteWalkAuthority authority,ulong token,NpcEntity? retainedEntity=null,object? fifoIdentityToken=null,bool sourceKind5=false)
    {
        internal readonly NewMobileRuntimeHandle Handle=handle;
        internal readonly NpcEntity Entity=retainedEntity??new(handle,root,npcPoolIndex,authority,token);
        internal Recovered_NpcFreshConstruction Root=>Entity.Root;
        internal readonly Player Player=player;
        internal readonly int PlayerPoolIndex=playerPoolIndex;
        internal readonly PlayerReservation? Reservation=reservation;
        internal readonly AvatarNpcReservation? NpcReservation=npcReservation;
        internal int RootSlot=>Handle.Slot;
        internal int NpcPoolIndex=>Entity.PoolIndex;
        internal readonly Region Region=region;
        internal FiniteWalkAuthority Authority=>Entity.Authority;
        internal ulong Topology=>Entity.Address;
        internal readonly object FifoIdentityToken=fifoIdentityToken??new();
        internal readonly bool SourceKind5=sourceKind5;
        internal bool Published,Frozen;
        internal long LastFrame;
    }
    public NewMobileRuntimeRegistry(int capacity=1)
    {gate=new();if(capacity!=1)throw new ArgumentOutOfRangeException(nameof(capacity),"First idle profile admits exactly one concurrent Hero.");players=new Player?[1];rootSlots=new Recovered_NpcFreshConstruction?[2];roots=new Entry?[2];slotGenerations=new long[2];Mode=NewMobileAdmissionMode.IdleV1;}
    public NewMobileRuntimeRegistry(MetricNavigation navigation,NewMobileAdmissionMode mode=NewMobileAdmissionMode.MetricV1,int capacity=1,Func<uint>? readSaveOwnerFrame=null)
        :this(navigation,mode,capacity,readSaveOwnerFrame,new PlayerPoolState(capacity,false)) { }
    private NewMobileRuntimeRegistry(MetricNavigation navigation,NewMobileAdmissionMode mode,int capacity,Func<uint>? readSaveOwnerFrame,PlayerPoolState state)
    {
        if(capacity is <1 or >2 || capacity==2&&mode!=NewMobileAdmissionMode.MetricRepeatedV1)
            throw new ArgumentOutOfRangeException(nameof(capacity),"NEW bounded repeated-profile root capacity required");
        if(mode is not (NewMobileAdmissionMode.MetricV1 or NewMobileAdmissionMode.MetricRepeatedV1))throw new ArgumentOutOfRangeException(nameof(mode));
        this.navigation=navigation??throw new ArgumentNullException(nameof(navigation));this.readSaveOwnerFrame=readSaveOwnerFrame;
        gate=state.Gate;players=state.Players;rootSlots=new Recovered_NpcFreshConstruction?[capacity+1];roots=new Entry?[capacity+1];slotGenerations=new long[capacity+1];Mode=mode;
        lock(gate){state.RequireLive();InitializeOwnedPlayerPool(state);state.Registries=checked(state.Registries+1);}
    }
    public NewMobileRuntimeHandle Prepare(NewMobileAdmissionInput input)
    {
        if(Mode!=NewMobileAdmissionMode.IdleV1)throw new InvalidOperationException("Metric registry requires typed PrepareMetric.");
        return PrepareCore(input,null,null,null,0);
    }
    private NewMobileRuntimeHandle PrepareCore(NewMobileAdmissionInput input,MetricPoint? point,MetricFacing? facing,NewMobileResourceState? resources,uint speedEpoch,bool practiceDead=false,bool sourceKind5=false,bool sourceNativePair=false,bool rootEnemyDead=false)
    {
        ArgumentNullException.ThrowIfNull(input);
        if(sourceNativePair&&!sourceKind5)throw new InvalidOperationException("native_pair_requires_source_kind5");
        if(rootEnemyDead&&practiceDead)throw new InvalidOperationException("metric_dead_policy_conflict");
        if(sourceKind5 && (!IsMetric || practiceDead || rootEnemyDead))throw new InvalidOperationException("source_kind5_requires_unpublished_owned_player");
        ArgumentException.ThrowIfNullOrWhiteSpace(input.AccountId);ArgumentException.ThrowIfNullOrWhiteSpace(input.CharacterId);
        ArgumentException.ThrowIfNullOrWhiteSpace(input.PeerId);
        if(input.CharacterGeneration<1 || input.SelectionEpoch<1 || (practiceDead||rootEnemyDead ? input.Hp!=0 || input.MaxHp!=(rootEnemyDead?105:100) || Mode!=NewMobileAdmissionMode.MetricRepeatedV1 : input.Hp<1) || input.Hp>input.MaxHp || input.MaxHp>1000000 ||
            input.Direction is <0 or >=64 || input.XQ16<0 || input.YQ16<0 || (Mode==NewMobileAdmissionMode.IdleV1 && (input.XQ16%64!=0 || input.YQ16%64!=0)) ||
            input.XQ16/64>int.MaxValue || input.YQ16/64>int.MaxValue)
            throw new ArgumentException("NEW mobile identity/resources/position outside exact idle profile.",nameof(input));
        lock(gate)
        {
            ObjectDisposedException.ThrowIf(disposed,this);
            PlayerReservation? reservation=IsMetric?playerPoolState!.Acquire(this):null;
            int playerSlot=reservation?.Index??0;
            // Current NEW default keeps the same numeric allocation order; these
            // identities are separate, not an implicit root-to-Player conversion.
            int slot=0;
            Player? preparedPlayer=null;
            AvatarNpcReservation? npcReservation=null;
            try
            {
            slot=IsMetric?(playerPoolState!.Shared?FindAvailableRootSlot():playerSlot):1;
            if(roots[slot] is not null||rootSlots[slot] is not null||players[playerSlot] is not null)
                throw new InvalidOperationException("Bounded runtime slots are reserved or live.");
            if(IsMetric)npcReservation=playerPoolState!.AvatarNpcs.Acquire(this,playerPoolState.Shared?null:playerSlot);
            long nextGeneration=checked(slotGenerations[slot]+1);
            long serial=Interlocked.Increment(ref nextIdentity);
            if(serial>uint.MaxValue)throw new OverflowException("NEW source identity space exhausted; identities never reused.");
            var handle=new NewMobileRuntimeHandle(this,input,slot,nextGeneration,checked((uint)serial));
            var player=new Player(playerSlot,IsMetric,IsMetric?ownedPlayerSlots![playerSlot]:null);
            preparedPlayer=player;
            try
            {
                if(IsMetric)
                {
                    if(readSaveOwnerFrame is not null)player.BindSaveOwnerForNewAdmission(readSaveOwnerFrame);
                    player.BindCheckerOwnerForNewAdmission();
                }
            }
            catch {player.RetireCanonical();throw;} // NEW failed unpublished wrapper cleanup; outer catch releases membership.
            int fx=checked((int)(input.XQ16/64)),fy=checked((int)(input.YQ16/64));
            int x=fx>>10,y=fy>>10,originX=x/512*512,originY=y/1024*1024;
            int cx=(x-originX)/32,cy=(y-originY)/32;
            var built=Recovered_NpcFreshConstruction.New_ConstructCompactFreshAt5a8f9c();
            var root=built.State??throw new InvalidOperationException(built.NewFailure);
            FiniteWalkAuthority? authority=null;
            try
            {
                // Metric avatar identity belongs to the actual bounded shared owner,
                // independent of this map registry's local root registration slot.
                int npcPoolIndex=npcReservation?.Index??slot;
                root.Recovered_StoreIdentityAt4d4878(handle.SourceId);root.Recovered_SetupIndexAt5ae3ee(npcPoolIndex);
                if(IsMetric)playerPoolState!.AvatarNpcs.Bind(npcReservation!,this,root,handle.Identity);
                root.NewInitializeUnpublishedMobile(new(player.Index,practiceDead||rootEnemyDead?1:input.Hp,input.MaxHp,cx,cy,fx-(originX+cx*32)*1024,fy-(originY+cy*32)*1024,input.Direction,resources?.Mp??100,resources?.MaxMp??100,resources?.Third??100,resources?.MaxThird??100,
                    resources?.Counter18D4,resources?.Word18B4??0,resources?.Idle18C4??0,resources?.Counter18B0??0,resources?.Counter18CC??0));
                ulong topology=checked((ulong)serial*0x10000UL); // NEW logical address-space token, never native address
                if(sourceKind5)
                {
                    // Original4cb41b/4cb462/4cb470 actual paired storage precedes4cb491.
                    player.BindPairedNpcIdentity(root);player.NewBindNpc(npcPoolIndex,topology);
                    root.NewApplyUnpublishedPlayerKind5(player,player.Index,checked((uint)player.Read(8,4)),
                        checked((int)player.Read(0x178,4)),player.Read(0x180,8),topology);
                }
                var region=new Region(root,originX,originY,cx,cy);
                // Every known root value below is actual typed-writer/constructor readback.
                var initial=ReadInitial(root,player,region);
                rootSlots[slot]=root;players[playerSlot]=player; // reserve actual slots before binding; not publicly live
                if(!ReferenceEquals(rootSlots[slot],root) || root.CurrentIndexAt0c!=npcPoolIndex || !ReferenceEquals(players[initial.OwnerIndex.Value],player))
                    throw new InvalidOperationException("Reserved pools do not resolve the exact root/player.");
                int npcPoolCount=IsMetric?playerPoolState!.AvatarNpcs.Count:rootSlots.Length;
                string npcIdentity=handle.Identity;
                if(IsMetric)
                {
                    if(!ReferenceEquals(playerPoolState!.AvatarNpcs.Resolve(npcPoolIndex),root))throw new InvalidOperationException("Actual avatar pool lookup failed");
                    npcIdentity=playerPoolState.AvatarNpcs.IdentityAt(npcPoolIndex)??throw new InvalidOperationException("Avatar pool identity missing");
                }
                var seed=new WalkRootSeed {Identity=handle.Identity,Basis=IsMetric?MetricDefinition:NewMobileRuntimeProfile.Definition,
                    RootPoolIndex0C=K(root.CurrentIndexAt0c),PoolCount=K(npcPoolCount),PoolSlotRootIdentity=K(npcIdentity),
                    ContextOwnerRootIdentity=K(handle.Identity),OwnsCurrentOccupancy=K(ReferenceEquals(region.Member,root)),
                    TriggerCache110C=K(I(root,0x110c))};
                // Strict reconciliation is mandatory: neither observation-import API is used.
                authority=FiniteWalkAuthority.BindHeldRoot(root,initial,new WalkWorldSeed(region.Seed(handle.Identity+"/region")),seed);
                if(IsMetric&&!sourceNativePair)authority.BindMetric(navigation!,new(uint.Parse(input.CharacterId,System.Globalization.CultureInfo.InvariantCulture),checked((ulong)input.CharacterGeneration),checked((ulong)input.SelectionEpoch)),point!.Value,facing!.Value,speedEpoch,Mode==NewMobileAdmissionMode.MetricRepeatedV1);
                if(IsMetric&&sourceWorldOwner is {} sourceWorld)authority.BindMetricSourceWorldSlot(sourceWorld);
                if(practiceDead)authority.InitializeUnpublishedPracticeDead();
                if(rootEnemyDead)authority.InitializeUnpublishedRootEnemyDead();
                if(IsMetric&&!sourceKind5){player.BindPairedNpcIdentity(root);player.NewBindNpc(npcPoolIndex,topology);}
                var entry=new Entry(handle,root,player,playerSlot,npcPoolIndex,reservation,npcReservation,region,authority,topology,sourceKind5:sourceKind5);
                roots[slot]=entry;players[playerSlot]=player;slotGenerations[slot]=nextGeneration;
                return handle;
            }
            catch {player.RetireCanonical();rootSlots[slot]=null;players[playerSlot]=null;if(authority is not null)authority.DisposeHeldRoot();else root.Dispose();throw;}
            }
            catch {if(IsMetric)try {preparedPlayer?.RetireCanonical();}finally
                {
                    try {if(npcReservation is not null)playerPoolState!.AvatarNpcs.Release(npcReservation,this,npcReservation.Root);}
                    finally {playerPoolState!.Release(reservation!,this);}
                }throw;}
        }
    }
    public void Publish(NewMobileRuntimeHandle handle)
    {lock(gate){var e=Resolve(handle,false);if(e.SourceKind5)throw new NotSupportedException("source_kind5_creation_is_unpublished_only");if(e.Published)throw new InvalidOperationException("Already published.");e.Published=true;}}
    public bool IsLive(NewMobileRuntimeHandle handle)
    {lock(gate){return !disposed && ReferenceEquals(handle.Registry,this) && handle.Slot>0 && handle.Slot<roots.Length && ReferenceEquals(roots[handle.Slot]?.Handle,handle) && roots[handle.Slot]!.Published && !roots[handle.Slot]!.Frozen;}}
    private Entry Resolve(NewMobileRuntimeHandle handle,bool published=true)
    {
        ArgumentNullException.ThrowIfNull(handle);ObjectDisposedException.ThrowIf(disposed,this);
        if(!ReferenceEquals(handle.Registry,this)||handle.Slot<=0||handle.Slot>=roots.Length)throw new InvalidOperationException("Exact registry slot required.");
        int slot=handle.Slot;var e=roots[slot];
        if(!ReferenceEquals(handle.Registry,this) || e is null || !ReferenceEquals(e.Handle,handle) ||
            e.Handle.SlotGeneration!=slotGenerations[slot] || !ReferenceEquals(rootSlots[slot],e.Root) || e.PlayerPoolIndex<0 || e.PlayerPoolIndex>=players.Length ||
            !ReferenceEquals(players[e.PlayerPoolIndex],e.Player) || e.Player.Index!=e.PlayerPoolIndex || e.RootSlot!=slot ||
            !ReferenceEquals(e.Region.Member,e.Root) || (published&&(!e.Published||e.Frozen)))
            throw new InvalidOperationException("Exact live registry/root/player/region selection lifetime required.");
        if(IsMetric)
        {
            playerPoolState!.Validate(e.Reservation??throw new InvalidOperationException("Player reservation missing"),this,e.Player);
            playerPoolState.AvatarNpcs.Validate(e.NpcReservation??throw new InvalidOperationException("Avatar reservation missing"),this,e.Root);
            if(e.NpcPoolIndex!=e.NpcReservation.Index)throw new InvalidOperationException("Avatar index mismatch");
        }
        e.Entity.AssertRegistration(handle);
        return e;
    }
    public WalkAuthoritySnapshot Capture(NewMobileRuntimeHandle handle)
    {lock(gate){return Resolve(handle).Authority.Snapshot();}}
    public FiniteHeartbeatResult ContinueIdle(NewMobileRuntimeHandle handle,AcceptedCoreFrame frame)
    {
        ArgumentNullException.ThrowIfNull(frame);
        lock(gate)
        {
            var e=Resolve(handle);
            if(Mode!=NewMobileAdmissionMode.IdleV1)throw new InvalidOperationException("Metric registry requires ContinueMetric.");
            if(frame.Context.Frame<=e.LastFrame)throw new InvalidOperationException("Idle admission cannot replay or reverse an accepted frame.");
            var s=e.Authority.Snapshot();
            if(s.Root.QueueCount!=0 || s.Root.Action140!=K(0) || s.Root.Callback148!=K(WalkDispatcher.IdleCallback))
            {e.Frozen=true;throw new InvalidOperationException("Idle-only registry refuses command/movement state.");}
            e.LastFrame=frame.Context.Frame; // do not retry a partially committed invocation
            var p=e.Player;
            var o=new FiniteHeartbeatObservations {RootLifetime=e.Root,ExpectedRevision=s.RootRevision,
                Provenance=NewMobileRuntimeProfile.Id+"/actual-registry-readback",RootAddress=K(e.Topology),GlobalR12EF08=K(NewMobileRuntimeProfile.GlobalR),
                Player=new(){PlayerLifetime=p,PoolSlotPlayerLifetime=players[e.PlayerPoolIndex]!,Index13C=K(p.Index),PoolCount=K(players.Length),
                    Field6008=K(p.Field6008),Field6010=K(p.Field6010),Active0C=K(p.Active),Flags8720C=K(p.Flags8720C),Flags8721C=K(p.Flags8721C)}};
            try
            {
                var result=e.Authority.ContinueHeldFiniteHeartbeatAndApply(frame,o);
                if(result.Disposition!=FiniteHeartbeatDisposition.SourceReturned || result.BoundaryPc!=0x5aaec4)e.Frozen=true;
                return result;
            }
            catch {e.Frozen=true;throw;}
        }
    }
    public SourceSubjectState ReadSampleState(NewMobileRuntimeHandle handle)
    {
        lock(gate)
        {
            var e=Resolve(handle);if(Mode!=NewMobileAdmissionMode.IdleV1)throw new InvalidOperationException("Metric registry requires ReadMetricSampleState.");var s=e.Authority.Snapshot().Root;var l=s.Location.Value;
            int hp=I(e.Root,0x1c8),max=I(e.Root,0x1c4);
            return new(I(e.Root,0x138),I(e.Root,0x1c0+4*0xc1),I(e.Root,0x1358),I(e.Root,0x135c),I(e.Root,0x133c),
                new(l.BaseX+(l.OffsetX>>10),l.BaseY+(l.OffsetY>>10),(byte)l.Direction,I(e.Root,0x140),Recovered_SourceHpPercent.Encode(hp,max)));
        }
    }
    public NewMobileRuntimeInspection Inspect(NewMobileRuntimeHandle handle)
    {
        lock(gate)
        {
            var e=Resolve(handle,false);var r=e.Root;var s=e.Authority.Snapshot();
            return new(r,e.FifoIdentityToken,e.Player,IsMetric?e.Authority.MetricWorldLifetime:e.Region,handle.Slot,e.Player.Index,handle.SlotGeneration,e.Published,
                ReferenceEquals(rootSlots[handle.Slot],r),ReferenceEquals(players[e.PlayerPoolIndex],e.Player),r.NewMobileAttributeOwnerIsSelf,r.NewMobileSameAttributeConstruction,e.Authority.NewOwnsMobileFifo(r,r.NewMobileQueueIdentity),
                I(r,0x14d8),I(r,0x14d0),I(r,0x1c8),I(r,0x1c4),I(r,0x1fc),I(r,0x1f8),I(r,0x204),I(r,0x200),
                IsMetric?e.Authority.MetricMemberCount:s.World.CopyOverlay(0x1170).Sum(v=>(int)(v??0)),e.Player.Active,e.Player.Flags8720C,e.Player.Flags8721C,
                I(r,0x18d4),e.Topology,IsMetric?navigation!.Map.WorldPolicy:NewMobileRuntimeProfile.WorldPolicy,IsMetric?MetricHash:NewMobileRuntimeProfile.Hash);
        }
    }
    public void Retire(NewMobileRuntimeHandle handle)
    {
        lock(gate)
        {
            var e=Resolve(handle,false);
            int playerSlot=e.PlayerPoolIndex;
            e.Published=false;e.Frozen=true;
            CancelOutgoingTransfer(e.Handle);
            e.Player.RetireCanonical(); // NEW revoke canonical reads/connection before disposal
            e.Entity.RevokeRegistration(handle); // invalidate BEFORE unlink/reuse/dispose
            roots[handle.Slot]=null;rootSlots[handle.Slot]=null;players[playerSlot]=null;
            if(IsMetric)
            {
                playerPoolState!.AvatarNpcs.Release(e.NpcReservation!,this,e.Root);
                playerPoolState.Release(e.Reservation!,this);
            }
            e.Entity.DisposeRetired();
        }
    }
    public void Dispose()
    {lock(gate)
        {
            if(disposed)return;
            if(stationaryWorldOwners.Count!=0)throw new InvalidOperationException("Close shared stationary world owners before registry disposal.");
            if(playerPoolState?.AvatarNpcs.HasOrdinaryOwner(this)==true)throw new InvalidOperationException("Release owned ordinary NPCs before registry disposal.");
            CancelAllTransferReservations();
            List<Exception>? failures=null;
            for(int slot=1;slot<roots.Length;slot++)
                if(roots[slot] is {} e)try{Retire(e.Handle);}catch(Exception error){(failures??=new()).Add(error);}
            disposed=true;
            if(failures is null&&IsMetric)
            {
                playerPoolState!.Registries--;
                if(!playerPoolState.Shared)playerPoolState.Disposed=true;
            }
            if(failures is not null)throw new AggregateException("NEW runtime registry disposal failed.",failures);
        }}
    private static Known<T> K<T>(T value)=>Known<T>.Of(value);
    private static int I(Recovered_NpcFreshConstruction root,int offset)=>unchecked((int)root.ReadKnownDword(offset));
    private static ulong Bits(Recovered_NpcFreshConstruction root,int offset,int width)
    {
        ulong value=0;var bytes=root.CopyCurrentRange(offset,width);
        for(int i=0;i<width;i++){if(!bytes[i].IsKnown || bytes[i].Value is null)throw new InvalidOperationException("Missing initialized scalar readback.");value|=(ulong)bytes[i].Value!.Value<<(8*i);}return value;
    }
    private static WalkInitialState ReadInitial(Recovered_NpcFreshConstruction root,Player p,Region region)
    {
        int D(int offset)=>I(root,offset);
        Recovered_RawNpcCommand C(int offset)=>new(D(offset),D(offset+4),D(offset+8),D(offset+12),D(offset+16),D(offset+20));
        var attributes=new Dictionary<int,int>();for(int i=0;i<0x7cc/4;i++)attributes.Add(i,D(0x1c0+4*i));
        int cx=D(0x80),cy=D(0x84);
        return new(){SourceId=K(root.CurrentIdentityAt08),OwnerIndex=K(D(0x13c)),Flags138=K(D(0x138)),Kind15C=K(D(0x15c)),Action140=K(D(0x140)),
            Callback148=K(Bits(root,0x148,8)),Callback150=K(unchecked((long)Bits(root,0x150,8))),DispatchFlag158=K((byte)Bits(root,0x158,1)),
            Flags1448=K(D(0x1448)),Field14CC=K(unchecked((short)Bits(root,0x14cc,2))),Counter18B0=K(D(0x18b0)),Idle18C4=K(D(0x18c4)),
            Counter18CC=K(D(0x18cc)),FieldEFC=K(D(0xefc)),C=K(C(0x12f0)),D=K(C(0x1308)),S=K(C(0x1320)),
            Location=K(new SourceLocation(D(0x74),D(0x7c),cx,cy,D(0x8c),D(0x90),unchecked((sbyte)Bits(root,0x94,1)),region.OriginX+cx*32,region.OriginY+cy*32)),
            Context=K(new MovementContext(D(0x128),D(0x12c),D(0x130),D(0x134))),Player=K(new PlayerRelation(p.Index,p.Control5B20,p.Control5B24,p.Companion)),
            Attributes=new ReadOnlyDictionary<int,int>(attributes)};
    }
}

public sealed partial class FiniteWalkAuthority
{
    // Internal actual-reference check; a mutable raw FIFO never escapes through diagnostics.
    internal bool NewOwnsMobileFifo(Recovered_NpcFreshConstruction candidate,object fifo)
    {lock(state.Gate){return ReferenceEquals(heldRoot,candidate)&&ReferenceEquals(state.Queue,fifo);}}
}
