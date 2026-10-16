using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

internal sealed record BoundedNpcTalkTarget(Recovered_NpcFreshConstruction Root,string PoolIdentity,int Index,uint Uid);
public sealed partial class FiniteWalkAuthority
{
    private BoundedNpcTalkTarget? boundedNpcTalkTarget;
    internal void BindBoundedNpcTalkTarget(Recovered_NpcFreshConstruction expected,Recovered_NpcFreshConstruction target,string poolIdentity)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();ReadCurrentMetricWorld();
            if(!ReferenceEquals(heldRoot,expected)||target.CurrentIdentityAt08!=24860||!state.Data.Flags1448.IsKnown)
                throw new InvalidOperationException("bounded_talk_actual_pair_required");
            int index=target.CurrentIndexAt0c;
            long next=checked(revision+1);
            // Explicit NEW lookup/admission; source 5B6A60 -> 5B6A76 -> 5B6A8D effects.
            heldRoot!.NewStoreBoundedTalkTargetIndex(owner,index);
            uint uid=target.CurrentIdentityAt08;
            state.Data=state.Data with{FieldEFC=Known<int>.Of(unchecked((int)uid))};
            state.Data=state.Data with{Flags1448=Known<int>.Of(state.Data.Flags1448.Value|0x20000)};
            boundedNpcTalkTarget=new(target,poolIdentity,index,uid);
            pending=null;revision=next;
        }
    }
    internal BoundedNpcTalkTarget ReadBoundedNpcTalkTarget(Recovered_NpcFreshConstruction expected)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();ReadCurrentMetricWorld();
            if(!ReferenceEquals(heldRoot,expected)||boundedNpcTalkTarget is not {} target||
               heldRoot!.ReadKnownDword(0xf00)!=(uint)target.Index||
               heldRoot.ReadKnownDword(0xefc)!=target.Uid||
               (heldRoot.ReadKnownDword(0x1448)&0x20000)==0)
                throw new InvalidOperationException("bounded_talk_target_state_changed");
            return target;
        }
    }
}

public sealed partial class NewMobileRuntimeRegistry
{
    // The caller must be the explicit bounded test ingress, after actual known /
    // creation / map / distance proof. This is not original cmd4 or region lookup.
    public void BindBoundedPlayerTalkTarget(NewMobileRuntimeHandle handle,object actualTargetRoot)
    {
        lock(gate)
        {
            var entry=ResolvePlayerBacking(handle,true);
            if(playerPoolState is null||playerPoolState.OrdinaryNpcCapacity==0||actualTargetRoot is not Recovered_NpcFreshConstruction target||
               entry.Player.Read(0x178,4)!=(uint)entry.NpcPoolIndex||entry.Player.Read(0x180,8)!=entry.Topology)
                throw new InvalidOperationException("bounded_talk_target_pool_or_pair");
            int index=target.CurrentIndexAt0c;var pool=playerPoolState.AvatarNpcs;
            if(target.CurrentIdentityAt08!=24860||!ReferenceEquals(pool.Resolve(index),target)||ReferenceEquals(entry.Root,target))
                throw new InvalidOperationException("bounded_talk_target_actual_membership");
            string identity=pool.IdentityAt(index)??throw new InvalidOperationException("bounded_talk_target_creation_missing");
            entry.Authority.BindBoundedNpcTalkTarget(entry.Root,target,identity);
        }
    }
    public byte[]? ReadBoundedPlayerTalkTargetName(NewMobileRuntimeHandle handle)
    {
        lock(gate)
        {
            var entry=ResolvePlayerBacking(handle,true);
            if(entry.Player.Read(0x178,4)!=(uint)entry.NpcPoolIndex||entry.Player.Read(0x180,8)!=entry.Topology||playerPoolState is null)
                throw new InvalidOperationException("bounded_talk_name_pair");
            var binding=entry.Authority.ReadBoundedNpcTalkTarget(entry.Root);
            int index=unchecked((int)entry.Root.ReadKnownDword(0xf00));
            var target=playerPoolState.AvatarNpcs.Resolve(index);
            if(target is null)return null; // original getter's missing global-pool target
            if(!ReferenceEquals(target,binding.Root)||target.CurrentIdentityAt08!=binding.Uid||playerPoolState.AvatarNpcs.IdentityAt(index)!=binding.PoolIdentity)
                throw new InvalidOperationException("bounded_talk_name_target_creation_changed");
            var bytes=target.CopyCurrentRange(0xac,32);var name=new List<byte>(31);
            foreach(var value in bytes)
            {
                if(!value.IsKnown||value.Value is null||value.ReferenceTag is not null)throw new InvalidOperationException("bounded_talk_name_unknown");
                if(value.Value.Value==0)return name.ToArray();
                name.Add(value.Value.Value);
            }
            throw new InvalidOperationException("bounded_talk_name_not_terminated");
        }
    }
}
