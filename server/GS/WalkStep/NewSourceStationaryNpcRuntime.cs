using System.Collections.ObjectModel;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;

namespace Jianxia2.Server.GS.WalkStep;

public sealed record SourceStationaryRootInspection(object RootLifetime,object FifoLifetime,object PrivateShimOwner,
    uint RuntimeUid,int PoolIndex,bool PoolResolvesSame,bool SameFifo,bool AttributeOwnerIsSelf,
    uint SourceTemplateLookupHash,ushort NativeTemplateInitialLevel,int BaseHp,int Hp,int MaxHp,int HpRecoveryGate,
    int Kind,int NativeX,int NativeY,SourceLocation PrivateShimLocation,WalkWorldSnapshot PrivateShimWorld,
    long LastFrame,long Completed,FiniteHeartbeatResult? LastResult);

/// <summary>
/// NEW source-bound stationary root allocation and PRIVATE occupancy shim only.
/// It neither registers an original map/region nor admits a display recipient.
/// There is no movement, health mutation, Basic/SkillDamage, AI, drop or respawn API.
/// Full source/visual identities and actual-world/visibility receipts stay upstream.
/// </summary>
public sealed class NewSourceStationaryNpcRuntime : IDisposable
{
    public const string Policy="new-source-stationary-native-root-v1";
    public const int PrivateShimWorldSlot=100;
    public const int PrivateShimRegionIndex=0;
    private readonly object gate;
    private readonly NewSourceStationaryRegionOwner? sharedOwner;
    private NewSourceStationaryRegionOwner.PendingRegistration? sharedRegistration;
    private readonly NewMobileRuntimeRegistry.OrdinaryNpcMembership membership;
    private readonly Recovered_NpcFreshConstruction root;
    private readonly FiniteWalkAuthority authority;
    private readonly object fifo;
    private readonly object privateShimOwner;
    private readonly string privateWorldIdentity;
    private readonly ulong address;
    private readonly int nativeX,nativeY;
    private bool disposed,blocked;
    private long lastFrame,completed;
    private FiniteHeartbeatResult? lastResult;
    private static long serial;

    public static NewSourceStationaryNpcRuntime Create(uint runtimeUid,SourceStationaryNativeSeed seed,
        object privateShimOwner,int nativeX,int nativeY,sbyte direction,NewMobileRuntimeRegistry registry)
        =>new(runtimeUid,seed,privateShimOwner,nativeX,nativeY,direction,registry);

    public static NewSourceStationaryNpcRuntime CreateShared(uint runtimeUid,SourceStationaryNativeSeed seed,
        NewSourceStationaryRegionOwner owner,int nativeX,int nativeY,sbyte direction,NewMobileRuntimeRegistry registry)
        =>new(runtimeUid,seed,owner,nativeX,nativeY,direction,registry,owner);

    private NewSourceStationaryNpcRuntime(uint runtimeUid,SourceStationaryNativeSeed seed,
        object privateShimOwner,int nativeX,int nativeY,sbyte direction,NewMobileRuntimeRegistry registry,NewSourceStationaryRegionOwner? sharedOwner=null)
    {
        ArgumentNullException.ThrowIfNull(seed);ArgumentNullException.ThrowIfNull(privateShimOwner);
        ArgumentNullException.ThrowIfNull(registry);
        if(runtimeUid==0)throw new ArgumentOutOfRangeException(nameof(runtimeUid));
        // Explicit NEW bounded stationary domain. Do not clamp, float-roundtrip,
        // or silently reinterpret unsupported negative source coordinates.
        if(nativeX<0)throw new ArgumentOutOfRangeException(nameof(nativeX));
        if(nativeY<0)throw new ArgumentOutOfRangeException(nameof(nativeY));
        if(direction is <0 or >=64)throw new ArgumentOutOfRangeException(nameof(direction));
        this.sharedOwner=sharedOwner;
        this.privateShimOwner=privateShimOwner;this.nativeX=nativeX;this.nativeY=nativeY;
        int originX=nativeX/512*512,originY=nativeY/1024*1024;
        int cx=(nativeX-originX)/32,cy=(nativeY-originY)/32;
        int offsetX=(nativeX-originX-cx*32)*1024,offsetY=(nativeY-originY-cy*32)*1024;
        long id=Interlocked.Increment(ref serial);
        address=checked((ulong)id*0x10000UL); // Logical address for actual self-relative headers, not native memory.
        string identity=$"{Policy}/{runtimeUid}/{id}";privateWorldIdentity=identity+"/private-shim";
        // Unlike the legacy fixture, source allocation may not fall back to a
        // private slot when no explicit actual ordinary pool budget exists.
        membership=registry.NewAcquireOrdinaryNpc()
            ??throw new InvalidOperationException("source_stationary_requires_actual_budgeted_pool");
        gate=membership.Gate;
        FiniteWalkAuthority? claimed=null;
        try
        {
          lock(gate)lock(sharedOwner?.Gate??gate)
          {
            var sharedLocation=sharedOwner?.Resolve(nativeX,nativeY,registry);
            root=Recovered_NpcFreshConstruction.New_ConstructCompactFreshAt5a8f9c().State
                ??throw new InvalidOperationException("source_stationary_fresh_construction_failed");
            root.Recovered_StoreIdentityAt4d4878(runtimeUid);root.Recovered_SetupIndexAt5ae3ee(membership.Index);
            root.NewInitializeUnpublishedSourceStationary(seed,cx,cy,offsetX,offsetY,direction,
                sharedOwner?.WorldSlot??PrivateShimWorldSlot,sharedLocation?.Region??PrivateShimRegionIndex);
            fifo=root.NewMobileQueueIdentity;
            membership.Bind(root,identity);
            var rootSeed=new WalkRootSeed{Identity=identity,Basis=Policy,RootPoolIndex0C=K(root.CurrentIndexAt0c),
                PoolCount=K(membership.Count),PoolSlotRootIdentity=K(membership.Resolves(root)?identity:throw new InvalidOperationException()),
                ContextOwnerRootIdentity=K(ReferenceEquals(root.CurrentOwnerAt118,root)?identity:throw new InvalidOperationException()),
                OwnsCurrentOccupancy=K(sharedOwner is null),TriggerCache110C=K(I(0x110c))};
            if(sharedOwner is null)
            {
            var occupancy=new byte?[512];Array.Fill(occupancy,(byte)0);occupancy[cy*16+cx]=1;
            var empty=new byte?[512];Array.Fill(empty,(byte)0);
            var world=new WalkWorldSnapshot(privateWorldIdentity,0,PrivateShimWorldSlot,PrivateShimRegionIndex,1,
                originX,originY,new uint?[512],new int?[512],occupancy,empty,empty,
                Policy+": private single-root NEW shim; static/trigger planes unknown; no source-world membership");
                claimed=FiniteWalkAuthority.BindHeldRoot(root,ReadInitial(originX,originY),new WalkWorldSeed(world),rootSeed);
            }
            else
            {
                sharedRegistration=sharedOwner.Begin(root,membership,sharedLocation!.Value.Region,cx,cy);
                claimed=sharedRegistration.Register(ReadInitial(originX,originY),rootSeed);
            }
            authority=claimed;
            // Deliberately do not bind OrdinaryDeath, original Table5 AI, metric
            // movement, practice respawn, health domain or any combat adapter.
          }
        }
        catch
        {
            lock(gate)lock(sharedOwner?.Gate??gate)
            {
                sharedRegistration?.RetireOrAbort();
                membership.Release();
                if(claimed is not null)claimed.DisposeHeldRoot();else if(sharedRegistration is null)root?.Dispose();
            }
            throw;
        }
    }

    public SourceStationaryRootInspection Inspect()
    {
        lock(gate)lock(sharedOwner?.Gate??gate)
        {
            RequireLive();var current=authority.Snapshot();var a=current.Root.Attributes;
            return new(root,fifo,privateShimOwner,root.CurrentIdentityAt08,root.CurrentIndexAt0c,membership.Resolves(root),
                authority.NewOwnsMobileFifo(root,fifo),root.NewMobileAttributeOwnerIsSelf,root.ReadKnownDword(0x1380),
                checked((ushort)Bits(0xd6,2)),I(0x1808),a[2],a[1],I(0x14d0),current.Root.Kind15C.Value,
                nativeX,nativeY,current.Root.Location.Value,current.World,lastFrame,completed,lastResult);
        }
    }
    public SourceSubjectState ReadSamplingState()
    {
        lock(gate)lock(sharedOwner?.Gate??gate)
        {
            RequireLive();var s=authority.Snapshot().Root;var l=s.Location.Value;
            int x=checked(l.BaseX+(l.OffsetX>>10)),y=checked(l.BaseY+(l.OffsetY>>10));
            if(x!=nativeX||y!=nativeY)throw new InvalidOperationException("source_stationary_authoritative_point_changed");
            // Actual attributes are read back, but this is not a combat target or
            // proof that any recipient has received/accepted a create packet.
            return new(s.Flags138.Value,s.Attributes[0xc1],I(0x1358),I(0x135c),I(0x133c),
                new(x,y,(byte)l.Direction,s.Action140.Value,checked((byte)((long)s.Attributes[2]*100/s.Attributes[1]))));
        }
    }
    public FiniteHeartbeatResult Continue(AcceptedCoreFrame frame)
    {
        ArgumentNullException.ThrowIfNull(frame);
        lock(gate)lock(sharedOwner?.Gate??gate)
        {
            RequireLive();
            if(frame.Context.Frame<1||frame.Context.Frame>uint.MaxValue)throw new ArgumentOutOfRangeException(nameof(frame));
            if(frame.Context.Frame<=lastFrame)throw new InvalidOperationException("source_stationary_accepted_frame_replay");
            if(blocked)return lastResult!;
            var before=authority.Snapshot();
            lastResult=authority.ContinueHeldFiniteHeartbeatAndApply(frame,new FiniteHeartbeatObservations{
                RootLifetime=root,ExpectedRevision=before.RootRevision,Provenance=Policy+"/actual-root-readback",
                RootAddress=K(address),GlobalR12EF08=K(NewMobileRuntimeProfile.GlobalR)});
            lastFrame=frame.Context.Frame;
            if(lastResult.FullHeartbeatCompleted)completed++;else blocked=true;
            return lastResult;
        }
    }
    public void Dispose()
    {
        lock(gate)lock(sharedOwner?.Gate??gate)
        {
            if(disposed)return;
            if(sharedRegistration is null)authority.NewDetachSourceStationaryPrivateShim(root,privateWorldIdentity);
            else sharedRegistration.RetireOrAbort();
            authority.InvalidateHeldRegistration();membership.Release();disposed=true;authority.DisposeHeldRoot();
        }
    }
    private void RequireLive()
    {ObjectDisposedException.ThrowIf(disposed,this);if(!membership.Resolves(root))throw new InvalidOperationException("source_stationary_pool_root_changed");}
    private static Known<T> K<T>(T value)=>Known<T>.Of(value);
    private int I(int offset)=>unchecked((int)root.ReadKnownDword(offset));
    private ulong Bits(int offset,int width)
    {
        ulong value=0;var bytes=root.CopyCurrentRange(offset,width);
        for(int i=0;i<width;i++)
        {
            if(!bytes[i].IsKnown||bytes[i].Value is null)throw new InvalidOperationException($"Unknown source stationary field +{offset:x}.");
            value|=(ulong)bytes[i].Value!.Value<<(8*i);
        }
        return value;
    }
    private WalkInitialState ReadInitial(int originX,int originY)
    {
        Recovered_RawNpcCommand C(int o)=>new(I(o),I(o+4),I(o+8),I(o+12),I(o+16),I(o+20));
        var attrs=new Dictionary<int,int>();for(int i=0;i<0x7cc/4;i++)attrs.Add(i,I(0x1c0+4*i));
        int cx=I(0x80),cy=I(0x84);
        return new(){SourceId=K(root.CurrentIdentityAt08),OwnerIndex=K(I(0x13c)),Flags138=K(I(0x138)),Kind15C=K(I(0x15c)),Action140=K(I(0x140)),
            Callback148=K(Bits(0x148,8)),Callback150=K(unchecked((long)Bits(0x150,8))),DispatchFlag158=K((byte)Bits(0x158,1)),
            Flags1448=K(I(0x1448)),Field14CC=K(unchecked((short)Bits(0x14cc,2))),Counter18B0=K(I(0x18b0)),Idle18C4=K(I(0x18c4)),
            Counter18CC=K(I(0x18cc)),FieldEFC=K(I(0xefc)),C=K(C(0x12f0)),D=K(C(0x1308)),S=K(C(0x1320)),
            Location=K(new SourceLocation(I(0x74),I(0x7c),cx,cy,I(0x8c),I(0x90),unchecked((sbyte)Bits(0x94,1)),
                checked(originX+cx*32),checked(originY+cy*32))),
            Context=K(new MovementContext(I(0x128),I(0x12c),I(0x130),I(0x134))),Attributes=new ReadOnlyDictionary<int,int>(attrs)};
    }
}

public sealed partial class FiniteWalkAuthority
{
    // Only the separate source runtime calls this. Retire its actual private
    // occupancy before releasing the actual pool reservation and held root.
    internal void NewDetachSourceStationaryPrivateShim(Recovered_NpcFreshConstruction expected,string expectedWorldIdentity)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            var current=world.Capture();var location=state.Data.Location.Value;
            if(!ReferenceEquals(heldRoot,expected)||current.Identity!=expectedWorldIdentity||metric is not null||ordinaryDeathEnabled||
                state.Data.Kind15C!=Known<int>.Of(0)||state.Data.Action140!=Known<int>.Of(0)||state.Queue.Count!=0||
                location.CellX is <0 or >=16||location.CellY is <0 or >=32)
                throw new InvalidOperationException("source_stationary_private_shim_retirement_owner");
            var cells=current.CopyOverlay(0x1170);int index=location.CellY*16+location.CellX;
            if(cells[index]!=1||cells.Where((_,i)=>i!=index).Any(v=>v!=0))
                throw new InvalidOperationException("source_stationary_private_shim_occupancy_changed");
            world.ReserveRevision(true);world.CommitByte(0x1170+index,0);world.CommitRevision(true);
        }
    }
}
