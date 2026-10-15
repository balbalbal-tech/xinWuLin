using System.Collections.ObjectModel;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.MovementOccupancy;
using Jianxia2.Server.GS.WalkDispatch;

namespace Jianxia2.Server.GS.WalkStep;

// Constructed only at the successful source command8 notification point.
public sealed class OrdinaryNpcDeathEvent
{
    internal OrdinaryNpcDeathEvent(object root,uint sourceId,uint frame,long transition)
    {RootLifetime=root;SourceId=sourceId;Frame=frame;Transition=transition;}
    public object RootLifetime {get;}
    public uint SourceId {get;}
    public uint Frame {get;}
    public long Transition {get;}
}

public sealed partial class FiniteWalkAuthority
{
    private bool ordinaryDeathEnabled,ordinaryOccupancyRemoved;
    private Recovered_NpcFreshConstruction?[]? ordinaryNpcSlots;
    private NewMobileRuntimeRegistry? ordinaryPlayers;
    private Func<bool>? ordinaryActualPoolResolves;
    private long ordinaryDeathNotifications;
    internal void NewBindOrdinaryDeathDomain(Recovered_NpcFreshConstruction expected,Recovered_NpcFreshConstruction?[] slots,NewMobileRuntimeRegistry? players,Func<bool>? actualPoolResolves=null)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            if(metric is not null || !ReferenceEquals(expected,heldRoot)||slots.Length!=2||slots[0] is not null||!ReferenceEquals(slots[1],expected))
                throw new InvalidOperationException("Exact ordinary managed slot required.");
            if(actualPoolResolves is not null&&!actualPoolResolves())throw new InvalidOperationException("Exact actual ordinary NPC pool membership required.");
            ordinaryActualPoolResolves=actualPoolResolves;ordinaryNpcSlots=slots;ordinaryPlayers=players;ordinaryDeathEnabled=true;
        }
    }
    internal (int Action,int Duration,bool Occupancy,long Notifications,bool Dead) NewInspectOrdinaryDeath()
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            int duration=heldRoot!.NewTryReadScalar(owner,0x18ac,4,out var b)?unchecked((int)b):throw new InvalidOperationException("Unknown18ac");
            return(state.Data.Action140.Value,duration,!ordinaryOccupancyRemoved,ordinaryDeathNotifications,(state.Data.Flags138.Value&2)!=0);
        }
    }
    private static void DeathNeed(bool condition,uint pc,string why)
    {if(!condition)throw new PrefixStop(pc,why,-1);}
    private int DeathRead(int offset,uint pc)
    {
        DeathNeed(heldRoot!.NewTryReadScalar(owner,offset,4,out var value),pc,$"Unknown death field +{offset:x}");
        return unchecked((int)(uint)value);
    }
    private void AdmitOrdinaryDeathAt5aa992(uint frame,Action<uint,string,int,ulong?> mark)
    {
        DeathNeed(ordinaryDeathEnabled && metric is null,0x5aa992,"Ordinary death domain not bound");
        int action=state.Data.Action140.Value;
        if(action==6 || action==5){mark(0x5acce2,"Source.command8.rejected-by-action",0x140,(uint)action);return;}
        DeathNeed(action==0 && state.Queue.Count==0,0x5acce2,"Only stationary empty-FIFO command8 admission supported");
        int numerator=unchecked(DeathRead(0x1248,0x5aa996)*100),denominator=unchecked(DeathRead(0x1808,0x5aa9a3)+1);
        DeathNeed(denominator!=0 && !(numerator==int.MinValue&&denominator==-1),0x5aa9b4,"Unsupported source idiv domain");
        int knockback=Math.Clamp(numerator/denominator,0,100)*8/100;
        DeathNeed(knockback==0,0x5aa9d6,"Nonzero death knockback unsupported");
        DeathNeed(heldRoot!.NewTryReadScalar(owner,0x95,1,out var direction),0x5aa9f9,"Unknown last-hit direction");
        var command=new Recovered_RawNpcCommand(8,unchecked((sbyte)(byte)direction),knockback,0,0,0);
        // NEW complete executor preflight before admission. Existing source stamp
        // and counter prefix remain committed on refusal.
        PreflightOrdinaryDeath();
        DeathNeed(state.Queue.MutationVersion<=long.MaxValue-5,0x5acbc9,"FIFO fence exhausted");
        state.Queue.Recovered_ClearCursors();mark(0x5acbc9,"ClearFIFO.admission",0x144c,null);
        DeathNeed(state.Queue.Recovered_StoreRaw(command)==Recovered_RawCommandStoreResult.StoredLocally,0x5acc43,"FIFO store rejected");
        mark(0x5acc43,"Store.command8",0x144c,8);revision++;
    }
    private void PreflightOrdinaryDeath()
    {
        DeathNeed((ordinaryActualPoolResolves?.Invoke()??true) && ordinaryNpcSlots is {Length:2} && ordinaryNpcSlots[0] is null && ReferenceEquals(ordinaryNpcSlots[1],heldRoot),0x5e1774,"Actual managed NPC slot changed");
        DeathNeed(ordinaryPlayers is not null && ordinaryPlayers.NewOrdinaryRewardPlayerZeroIsEmpty(),0x4cc7ed,"Actual metric player slot0 is unavailable or occupied");
        DeathNeed(state.Data.OwnerIndex==Known<int>.Of(0)&&state.Data.Flags138==Known<int>.Of(0)&&state.Data.Kind15C==Known<int>.Of(0)&&state.Data.Action140==Known<int>.Of(0)&&
            state.Data.Callback148==Known<ulong>.Of(0x5bc85e)&&state.Data.Callback150==Known<long>.Of(0),0x5b6bfe,"Exact living ordinary kind0 action pair required");
        DeathNeed(heldRoot!.NewTryReadScalar(owner,0x1388,2,out var skill)&&skill==0,0x5aea19,"Readiness skill word outside empty domain");
        DeathNeed(state.Data.Location.IsKnown && state.Data.Location.Value.Region>=0 && !ordinaryOccupancyRemoved,0x5b6c1e,"Death requires current owned region cell");
        DeathNeed(state.Data.Attributes[0x164]==0 && state.Data.Attributes[0x188]==0 && state.Data.Attributes[0x189]==0 &&
            (state.Data.Attributes[0xc2]&1)==0&&state.Data.Attributes[0x117]==0&&state.Data.Attributes[0x118]==0&&heldRoot!.NewAttributeOwnerIsSelf(owner),0x60ae35,"Unsupported death attribute writer side effect");
        DeathNeed(heldRoot!.NewOrdinaryDeathChildrenEmpty(owner),0x60df58,"Death requires actual empty attribute/reward children");
        DeathNeed(DeathRead(0x1808,0x5e1774)==0&&DeathRead(0xe8,0x5b80c4)==0&&DeathRead(0xec,0x5b80d5)==0&&
            DeathRead(0x1844,0x5b8166)==-1&&DeathRead(0x1220,0x4cc855)==2,0x4cbe3a,"Only NEW no-owner/no-drop policy admitted");
        DeathNeed(state.Data.Flags1448==Known<int>.Of(0),0x5b84e0,"Additional ordinary flags require unsupported branches");
        var l=state.Data.Location.Value;var w=world.Capture();
        DeathNeed(w.Map==l.Map&&w.Region==l.Region&&l.CellX is >=0 and <16&&l.CellY is >=0 and <32&&w.CopyOverlay(0x1170)[l.CellY*16+l.CellX]==1,
            0x5ce1e2,"Exact owned ordinary occupancy required");
        world.ReserveRevision(true);
    }
    private void ContinueOrdinaryDeathDispatchAndAction(uint frame,Action<uint,string,int,ulong?> mark,Action<OrdinaryNpcDeathEvent>? onDeath)
    {
        DeathNeed(ordinaryDeathEnabled,0x5aaa6a,"Ordinary death binding required");
        if(state.Queue.Recovered_TryPeekRaw(out var command))
        {
            DeathNeed(command.KindAt0x00==8 && command.OperandAt0x08==0,0x5ae9ee,"Only no-knockback command8 supported");
            PreflightOrdinaryDeath();
            heldRoot!.NewCommitOrdinaryDeathReadiness(owner,frame);
            mark(0x5aea4b,"Readiness.reason8.action0.stamps-only",0x18e4,frame);
            state.Data=state.Data with{C=Known<Recovered_RawNpcCommand>.Of(command)};mark(0x5af3cc,"CurrentCopy",0x12f0,8);
            DeathNeed(state.Queue.Recovered_TryPopRaw(out var popped)&&popped==command,0x5daacc,"FIFO identity changed");
            state.Data=state.Data with{D=state.Data.C,DispatchFlag158=Known<byte>.Of(0)};
            state.Queue.Recovered_ClearCursors();mark(0x5ae680,"ClearFIFO.executor",0x144c,null);
            state.Data=state.Data with{Flags1448=Known<int>.Of(state.Data.Flags1448.Value|0x04000000)};
            heldRoot!.NewCommitOrdinaryDeathMarkers(owner);
            state.Data=state.Data with{Flags138=Known<int>.Of(state.Data.Flags138.Value|2),Flags1448=Known<int>.Of(state.Data.Flags1448.Value|0x80),
                Action140=Known<int>.Of(5),Callback148=Known<ulong>.Of(0x5bf086),Callback150=Known<long>.Of(0),DispatchFlag158=Known<byte>.Of(1),FieldEFC=Known<int>.Of(0)};
            heldRoot.NewCommitOrdinaryDeathAiClear(owner);
            mark(0x5b6ee6,"Install.action5",0x140,5);
            // 5e1774 sees the real empty three slots and actual null NPC slot0.
            // 60df58 still executes its five empty header resets.
            heldRoot.NewRepeatOrdinaryEmptyAttributeClear(owner);mark(0x60e098,"Clear.actual-empty-attribute-children",-1,null);
            mark(0x4cc855,"Read.no-drop.range2.no-rng",0x1220,2);
            heldRoot.NewCommitOrdinaryDeathZ(owner);
            var a=new ReadOnlyDictionary<int,int>(new Dictionary<int,int>(state.Data.Attributes){[2]=1,[0xc1]=0,[0xc2]=0});
            state.Data=state.Data with{Attributes=a};
            heldRoot.NewCommitOrdinaryDeathLastFields(owner);
            state.Data=state.Data with{Counter18B0=Known<int>.Of(0)};mark(0x5b85c8,"Write.HP1.dead-remains-set",0x1c8,1);
            RemoveOrdinaryOccupancy();mark(0x5ce1e2,"Remove.actual-overlay",-1,null);
            state.Data=state.Data with{Flags1448=Known<int>.Of(state.Data.Flags1448.Value&~0x04000000),C=Known<Recovered_RawNpcCommand>.Of(command),S=Known<Recovered_RawNpcCommand>.Of(command)};
            ordinaryDeathNotifications++;
            mark(0x5afb01,"PC26.command8.success-notification",0x1320,8);revision++;
            // Synchronous source send point, before the action callback below.
            // Payload adaptation and observer safety belong to the real Host.
            onDeath?.Invoke(new(heldRoot!,state.Data.SourceId.Value,frame,ordinaryDeathNotifications));
        }
        int action=state.Data.Action140.Value;
        DeathNeed(state.Data.Flags138==Known<int>.Of(2)&&state.Data.Kind15C==Known<int>.Of(0)&&state.Data.Callback150==Known<long>.Of(0)&&
            ordinaryOccupancyRemoved&&state.Queue.Count==0,0x5aaa73,"Committed ordinary death domain changed");
        if(action==5)
        {
            DeathNeed(state.Data.Callback148==Known<ulong>.Of(0x5bf086)&&state.Data.C.IsKnown&&state.Data.C.Value.KindAt0x00==8,0x5bf086,"Death callback/current command mismatch");
            int counter=state.Data.Counter18B0.Value,knockback=state.Data.C.Value.OperandAt0x08;
            DeathNeed(counter>=knockback,0x5bf0fd,"Death knockback branch unsupported");
            if(counter<DeathRead(0x18ac,0x5b55b6)){mark(0x5bf1df,"Action5.counter-not-due",0x18b0,unchecked((uint)counter));return;}
            DeathNeed(DeathRead(0xe8,0x5ba14b)==0&&DeathRead(0xec,0x5ba15c)==0,0x5ba0e0,"Command9 owner branch unsupported");
            int delay=DeathRead(0x18c0,0x5ba2c7),remaining=DeathRead(0x1844,0x5ba2f5);
            int deadline=unchecked(delay+(int)frame);
            state.Queue.Recovered_ClearCursors();mark(0x5ba0fa,"ClearFIFO.command9",0x144c,null);
            heldRoot!.NewCommitOrdinaryCommand9Deadline(owner,deadline);
            state.Data=state.Data with{Counter18B0=Known<int>.Of(0)};
            heldRoot.NewCommitOrdinaryCommand9LastFields(owner,remaining);
            state.Data=state.Data with{Action140=Known<int>.Of(6),Callback148=Known<ulong>.Of(0x5bf1e6),Callback150=Known<long>.Of(0),DispatchFlag158=Known<byte>.Of(1)};
            mark(0x5ba32d,"Install.action6.direct-no-notification",0x140,6);revision++;return;
        }
        DeathNeed(action==6&&state.Data.Callback148==Known<ulong>.Of(0x5bf1e6),0x5aaa73,"Unsupported ordinary dead action");
        int expires=DeathRead(0x18ac,0x5b55e4);
        if(unchecked((int)frame)<=expires){mark(0x5bf1e6,"Action6.strict-deadline-not-due",0x18ac,unchecked((uint)expires));return;}
        // NEW safe terminal before5bf225's first FIFO mutation. The original next
        // stage needs birth-group tables/template reset/scripts and is not a revive.
        throw new PrefixStop(0x5bf215,"Action6 expired: respawn source dependencies unsupported; pause this NPC",0x18ac);
    }
    private void RemoveOrdinaryOccupancy()
    {
        var w=world.Capture();var l=state.Data.Location.Value;
        var prepared=new New_OwnedOccupancyState(w.CopyOverlay(0x1170),w.CopyOverlay(0x1370),w.CopyOverlay(0x1570),w.Provenance);
        var result=Recovered_MovementOccupancy.RemoveAt6d048c(prepared,l.CellX,l.CellY,0);
        if(result.Status!=Recovered_OccupancyStatus.SourceReturned||result.SourceReturn!=1)throw new InvalidOperationException("Prepared ordinary occupancy changed.");
        foreach(var access in result.Accesses.Where(x=>x.Kind==Recovered_OccupancyAccessKind.Write))world.CommitByte(access.RegionByteOffset,access.After!.Value);
        world.CommitRevision(true);ordinaryOccupancyRemoved=true;
    }
}

public sealed partial class NewMobileRuntimeRegistry
{
    // Actual current Metric player slot, not an assumed null global/native pool.
    internal bool NewOrdinaryRewardPlayerZeroIsEmpty()
    {lock(gate)return !disposed&&IsMetric&&playerPoolState is {} pool&&!pool.Disposed&&
        ReferenceEquals(players,pool.Players)&&players.Length>0&&players[0] is null&&pool.Slots[0] is null&&pool.Reservations[0] is null;}
}
