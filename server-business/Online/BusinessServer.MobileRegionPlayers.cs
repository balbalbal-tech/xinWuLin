using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly Dictionary<StableCurrentRegionSampler,MobileRegionPlayerChain> _mobileRegionPlayers=new();
    private MobileRegionPlayerMember PrepareMobileRegionPlayer(MobileSelection selection,MobilePlayerSenderLease lease)
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_region_player_gate_required");
        if(!_mobileRegionPlayers.TryGetValue(selection.Sampler,out var chain))
        {
            chain=new(_gate,selection.Sampler,selection.Registry);
            _mobileRegionPlayers.Add(selection.Sampler,chain);
        }
        if(!ReferenceEquals(chain.Registry,selection.Registry))throw new InvalidOperationException("mobile_region_player_registry_mismatch");
        return chain.Prepare(selection,selection.Runtime??throw new InvalidOperationException("mobile_region_player_runtime_missing"),lease);
    }
    // NEW bounded per-sampler membership. This is not a native spatial Region,
    // global Player index or permission to invoke the complete Player update.
    private sealed class MobileRegionPlayerChain(object gate, StableCurrentRegionSampler sampler, NewMobileRuntimeRegistry registry)
    {
        private readonly Recovered_DualSentinelList nodes=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(2);
        private readonly Dictionary<Recovered_KNode,MobileRegionPlayerMember> members=new();
        private readonly Dictionary<int,MobileRegionPlayerMember> indices=new();
        internal StableCurrentRegionSampler Sampler=>sampler;
        internal NewMobileRuntimeRegistry Registry=>registry;
        private void RequireGate()
        {if(!Monitor.IsEntered(gate))throw new InvalidOperationException("mobile_region_player_gate_required");}
        internal MobileRegionPlayerMember Prepare(MobileSelection selection,NewMobileRuntimeHandle runtime,MobilePlayerSenderLease lease)
        {
            RequireGate();var p=registry.InspectPlayerBacking(runtime);
            if(lease.Retired||!ReferenceEquals(lease.Selection,selection)||!ReferenceEquals(lease.Runtime,runtime)||
                !ReferenceEquals(lease.PlayerLifetime,p.PlayerLifetime)||lease.PlayerAddress!=p.PlayerAddress||
                !registry.IsPlayerConnectionCurrent(runtime,lease,lease.Link))
                throw new InvalidOperationException("mobile_region_player_identity");
            return new(this,selection,runtime,lease,p.PlayerLifetime,p.PlayerAddress,p.PlayerPoolIndex);
        }
        internal void Attach(MobileRegionPlayerMember member)
        {
            RequireGate();Validate(member,false);
            if(member.Removed||member.Attached||indices.ContainsKey(member.PoolIndex))
                throw new InvalidOperationException("mobile_region_player_duplicate");
            // NEW transaction bookkeeping is unwound if the original append fails.
            indices.Add(member.PoolIndex,member);
            try {members.Add(member.Node,member);}
            catch {indices.Remove(member.PoolIndex);throw;}
            try {nodes.Recovered_AppendAt4d4810(member.Node);member.Attached=true;}
            catch {members.Remove(member.Node);indices.Remove(member.PoolIndex);throw;}
        }
        internal void Remove(MobileRegionPlayerMember member)
        {
            RequireGate();if(!ReferenceEquals(member.Owner,this))throw new InvalidOperationException("mobile_region_player_foreign_chain");
            if(member.Removed)return;
            if(member.Attached)
            {
                if(!members.TryGetValue(member.Node,out var exact)||!ReferenceEquals(exact,member)||
                    !indices.TryGetValue(member.PoolIndex,out exact)||!ReferenceEquals(exact,member))
                    throw new InvalidOperationException("mobile_region_player_membership_corrupt");
                member.Node.Recovered_UnlinkAt4f2344();
                members.Remove(member.Node);indices.Remove(member.PoolIndex);member.Attached=false;
            }
            member.Removed=true;
        }
        internal Recovered_KNode? First(){RequireGate();return nodes.Recovered_FirstAt4f23a8();}
        internal MobileRegionPlayerMember Resolve(Recovered_KNode node)
        {
            RequireGate();if(!members.TryGetValue(node,out var member))throw new InvalidOperationException("mobile_region_player_unknown_node");
            Validate(member,true);return member;
        }
        private void Validate(MobileRegionPlayerMember member,bool attached)
        {
            if(!ReferenceEquals(member.Owner,this)||member.Removed||(attached&&!member.Attached))
                throw new InvalidOperationException("mobile_region_player_stale_node");
            var p=registry.InspectPlayerBacking(member.Runtime);
            if(member.Lease.Retired||!ReferenceEquals(member.Lease.Selection,member.Selection)||
                !ReferenceEquals(p.PlayerLifetime,member.PlayerLifetime)||p.PlayerAddress!=member.Address||p.PlayerPoolIndex!=member.PoolIndex||
                !registry.IsPlayerConnectionCurrent(member.Runtime,member.Lease,member.Lease.Link))
                throw new InvalidOperationException("mobile_region_player_stale_lifetime");
        }
    }
    private sealed class MobileRegionPlayerMember(MobileRegionPlayerChain owner,MobileSelection selection,NewMobileRuntimeHandle runtime,
        MobilePlayerSenderLease lease,object playerLifetime,ulong address,int poolIndex)
    {
        internal readonly MobileRegionPlayerChain Owner=owner;
        internal readonly MobileSelection Selection=selection;
        internal readonly object PlayerLifetime=playerLifetime;
        internal readonly NewMobileRuntimeHandle Runtime=runtime;
        internal readonly MobilePlayerSenderLease Lease=lease;
        internal readonly ulong Address=address;
        internal readonly int PoolIndex=poolIndex; // only within Owner.Registry
        internal readonly Recovered_KNode Node=Recovered_KNode.Recovered_ConstructAt4b9cc6();
        internal bool Attached,Removed;
    }
}
