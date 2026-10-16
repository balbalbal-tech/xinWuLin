using System.Runtime.CompilerServices;
using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.RegionReceivers;
using Jianxia2.MobileWorldRegions;

namespace Jianxia2.Server.GS.WalkStep;

public sealed record NewTypedRegionMembershipInspection(object RootLifetime, object PlayerDataLifetime,
    object NpcNodeLifetime, object PlayerNodeLifetime, int NpcPoolIndex, int PlayerPoolIndex,
    int WorldIndex, int RegionArrayIndex, uint SourceId, long SlotGeneration, string PolicyId);

public sealed partial class NewMobileRuntimeRegistry
{
    private static readonly ConditionalWeakTable<object,RegionEntityNodes> typedRegionEntities=new();
    private sealed partial class Player
    {
        internal object RegionDataOwner { get { Live(); return data!; } }
    }
    internal sealed class RegionEntityNodes(object entity,object root,object playerData,object pool,object syncGate)
    {
        internal readonly object Entity=entity,Root=root,PlayerData=playerData,Pool=pool,Gate=syncGate;
        internal readonly Recovered_KNode Npc=Recovered_KNode.Recovered_ConstructAt4b9cc6();
        internal readonly Recovered_KNode Player=Recovered_KNode.Recovered_ConstructAt4b9cc6();
        internal TypedRegionLease? Current;
        internal bool Retired;
    }
    public sealed class TypedRegionLease : IDisposable
    {
        internal readonly TypedRegionMembership Owner;
        internal readonly NewMobileRuntimeHandle Handle;
        internal readonly SourcePointReader Reader;
        internal readonly RegionEntityNodes Nodes;
        internal readonly int NpcIndex,PlayerIndex,NpcList;
        internal int RegionIndex;
        internal bool Ended;
        internal TypedRegionLease(TypedRegionMembership owner,NewMobileRuntimeHandle handle,SourcePointReader reader,
            RegionEntityNodes nodes,int npcIndex,int playerIndex,int npcList,int region)
        {Owner=owner;Handle=handle;Reader=reader;Nodes=nodes;NpcIndex=npcIndex;PlayerIndex=playerIndex;NpcList=npcList;RegionIndex=region;}
        public NewTypedRegionMembershipInspection Inspect()=>Owner.Inspect(this);
        public void Refresh()=>Owner.Refresh(this);
        public TypedRegionDetachedMember DetachForTransfer()=>Owner.Detach(this);
        public void Dispose()=>Owner.End(this);
    }
    public sealed class TypedRegionDetachedMember : IDisposable
    {
        internal readonly RegionEntityNodes Nodes;
        internal bool Used;
        internal TypedRegionDetachedMember(RegionEntityNodes nodes)=>Nodes=nodes;
        public void Dispose()
        {
            lock(Nodes.Gate)
            {
                if(Used)return;
                if(Nodes.Current is not null)throw new InvalidOperationException("detached_member_has_live_lease");
                Used=true;Nodes.Retired=true;typedRegionEntities.Remove(Nodes.Entity);
            }
        }
    }
    public TypedRegionMembership CreateTypedRegionMembership(New_MobileWorldRegionOwner world,
        NewRegionObserverDomain observerDomain=NewRegionObserverDomain.Unbound)
    {
        ArgumentNullException.ThrowIfNull(world);
        lock(gate)
        {
            ObjectDisposedException.ThrowIf(disposed,this);
            if(!IsMetric||!ReferenceEquals(navigation,world.Navigation)||!ReferenceEquals(navigation!.Map,world.Map))
                throw new InvalidOperationException("exact_registry_world_navigation_required");
            if(world.IsRetired)throw new InvalidOperationException("mobile_world_region_owner_retired");
            if(sourceWorldOwner is not null&&!ReferenceEquals(sourceWorldOwner,world))
                throw new InvalidOperationException("registry_source_world_owner_replacement");
            if(sourceWorldOwner is null&&(roots.Any(x=>x is not null)||incomingTransfers.Count!=0||outgoingTransfers.Count!=0))
                throw new InvalidOperationException("source_world_binding_requires_empty_registry");
            var membership=new TypedRegionMembership(this,world,observerDomain);
            sourceWorldOwner=world;return membership;
        }
    }
    // NEW exact-entity sidecar lists. No native +F0/+5F48 representation,
    // native location/count writes, activation or original transfer completion.
    public sealed class TypedRegionMembership : IRegionReceiverFields, IDisposable
    {
        private readonly NewMobileRuntimeRegistry registry;
        public New_MobileWorldRegionOwner World {get;}
        private readonly Recovered_DualSentinelList[,] chains;
        private readonly Dictionary<int,TypedRegionLease> npcs=new(),players=new();
        private readonly Dictionary<object,TypedRegionLease> playerNodes=new(),playerObjects=new();
        private readonly NewFiniteObserverEmptyDomain? observers;
        public NewRegionObserverDomain ObserverDomain {get;}
        private bool retired;
        internal TypedRegionMembership(NewMobileRuntimeRegistry registry,New_MobileWorldRegionOwner world,NewRegionObserverDomain observerDomain)
        {
            this.registry=registry;World=world;
            if(observerDomain is not (NewRegionObserverDomain.Unbound or NewRegionObserverDomain.DisabledForFiniteAvatarDeployment))
                throw new NotSupportedException("observer_producer_domain_not_supported");
            ObserverDomain=observerDomain;
            if(observerDomain==NewRegionObserverDomain.DisabledForFiniteAvatarDeployment)
                observers=new(this,world.Regions.Count);
            chains=new Recovered_DualSentinelList[world.Regions.Count,3];
            for(int i=0;i<chains.GetLength(0);i++)for(int j=0;j<3;j++)chains[i,j]=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(2);
            world.NewBindReceiverFields(this);
        }
        private void Live()
        {
            if(retired||World.IsRetired||registry.disposed)throw new InvalidOperationException("typed_region_membership_retired");
            if(!ReferenceEquals(World.ReceiverFields,this))throw new InvalidOperationException("typed_region_receiver_owner_changed");
        }
        private Entry Exact(TypedRegionLease lease,bool checkPosition)
        {
            Live();
            if(lease.Ended||!ReferenceEquals(lease.Owner,this)||!ReferenceEquals(lease.Nodes.Current,lease)||
                !npcs.TryGetValue(lease.NpcIndex,out var n)||!ReferenceEquals(n,lease)||
                !players.TryGetValue(lease.PlayerIndex,out var p)||!ReferenceEquals(p,lease)||
                !ReferenceEquals(lease.Nodes.Npc.ManagedOwner,chains[lease.RegionIndex,lease.NpcList])||
                !ReferenceEquals(lease.Nodes.Player.ManagedOwner,chains[lease.RegionIndex,2]))
                throw new InvalidOperationException("exact_typed_region_lease_required");
            var e=registry.Resolve(lease.Handle);
            if(!ReferenceEquals(e.Entity,lease.Nodes.Entity)||!ReferenceEquals(e.Root,lease.Nodes.Root)||
                !ReferenceEquals(e.Player.RegionDataOwner,lease.Nodes.PlayerData)||e.PlayerPoolIndex!=lease.PlayerIndex||
                e.NpcPoolIndex!=lease.NpcIndex||e.Root.ReadKnownDword(0x108)!=(uint)lease.NpcIndex||
                e.Player.Read(0x5f60,4)!=(uint)lease.PlayerIndex||
                (e.Root.ReadKnownDword(0x15c)==4?1:0)!=lease.NpcList||!ReferenceEquals(e.Player,playerObjects.Single(x=>ReferenceEquals(x.Value,lease)).Key))
                throw new InvalidOperationException("typed_region_entity_owner_changed");
            var current=lease.Reader.Capture();
            if(checkPosition&&current.ComputedPoint.Location.RegionArrayIndex!=lease.RegionIndex)
                throw new InvalidOperationException("typed_region_membership_requires_refresh");
            return e;
        }
        public TypedRegionLease Attach(NewMobileRuntimeHandle handle,TypedRegionDetachedMember? detached=null)
        {
            lock(registry.gate)
            {
                Live();var e=registry.Resolve(handle);
                var reader=registry.CreateSourcePointReader(handle,World);var point=reader.Capture();
                int region=point.ComputedPoint.Location.RegionArrayIndex;
                if(npcs.ContainsKey(e.NpcPoolIndex)||players.ContainsKey(e.PlayerPoolIndex))throw new InvalidOperationException("typed_region_duplicate_index");
                int kind=unchecked((int)e.Root.ReadKnownDword(0x15c));
                RegionEntityNodes nodes;
                bool fresh=detached is null;
                if(fresh)
                {
                    if(typedRegionEntities.TryGetValue(e.Entity,out _))throw new InvalidOperationException("entity_already_has_typed_region_nodes");
                    nodes=new(e.Entity,e.Root,e.Player.RegionDataOwner,registry.playerPoolState!,registry.gate);
                }
                else
                {
                    nodes=detached!.Nodes;
                    if(detached.Used||nodes.Retired||nodes.Current is not null||!ReferenceEquals(nodes.Gate,registry.gate)||
                        !ReferenceEquals(nodes.Pool,registry.playerPoolState)||!ReferenceEquals(nodes.Entity,e.Entity)||
                        !ReferenceEquals(nodes.Root,e.Root)||!ReferenceEquals(nodes.PlayerData,e.Player.RegionDataOwner)||
                        !typedRegionEntities.TryGetValue(e.Entity,out var exact)||!ReferenceEquals(exact,nodes))
                        throw new InvalidOperationException("exact_detached_same_entity_player_required");
                }
                var lease=new TypedRegionLease(this,handle,reader,nodes,e.NpcPoolIndex,e.PlayerPoolIndex,kind==4?1:0,region);
                // NEW sidecar transaction; original migration has additional
                // reset/activation/native writes and is not claimed here.
                if(fresh)typedRegionEntities.Add(e.Entity,nodes);
                try
                {
                    npcs.Add(lease.NpcIndex,lease);players.Add(lease.PlayerIndex,lease);
                    playerNodes.Add(nodes.Player,lease);playerObjects.Add(e.Player,lease);
                    chains[region,lease.NpcList].Recovered_AppendAt4d4810(nodes.Npc);
                    chains[region,2].Recovered_AppendAt4d4810(nodes.Player);
                    nodes.Current=lease;if(detached is not null)detached.Used=true;
                    return lease;
                }
                catch
                {
                    nodes.Player.Recovered_UnlinkAt4f2344();nodes.Npc.Recovered_UnlinkAt4f2344();
                    npcs.Remove(lease.NpcIndex);players.Remove(lease.PlayerIndex);playerNodes.Remove(nodes.Player);playerObjects.Remove(e.Player);
                    if(fresh)typedRegionEntities.Remove(e.Entity);throw;
                }
            }
        }
        internal NewTypedRegionMembershipInspection Inspect(TypedRegionLease lease)
        {
            lock(registry.gate)
            {
                var e=Exact(lease,true);
                return new(e.Root,e.Player.RegionDataOwner,lease.Nodes.Npc,lease.Nodes.Player,lease.NpcIndex,lease.PlayerIndex,
                    World.WorldIndex,lease.RegionIndex,e.Entity.SourceId,lease.Handle.SlotGeneration,lease.Reader.Projection.PolicyId);
            }
        }
        internal void Refresh(TypedRegionLease lease)
        {
            lock(registry.gate)
            {
                Exact(lease,false);int next=lease.Reader.Capture().ComputedPoint.Location.RegionArrayIndex;
                if(next==lease.RegionIndex)return;
                if(chains[next,lease.NpcList].ManagedCount>=2||chains[next,2].ManagedCount>=2)throw new InvalidOperationException("typed_region_capacity");
                _=chains[lease.RegionIndex,lease.NpcList].ManagedCopyMembers();_=chains[lease.RegionIndex,2].ManagedCopyMembers();
                _=chains[next,lease.NpcList].ManagedCopyMembers();_=chains[next,2].ManagedCopyMembers();
                lease.Nodes.Npc.Recovered_UnlinkAt4f2344();lease.Nodes.Player.Recovered_UnlinkAt4f2344();
                chains[next,lease.NpcList].Recovered_AppendAt4d4810(lease.Nodes.Npc);chains[next,2].Recovered_AppendAt4d4810(lease.Nodes.Player);
                lease.RegionIndex=next;
            }
        }
        private void Unlink(TypedRegionLease lease)
        {
            if(!ReferenceEquals(lease.Owner,this)||!ReferenceEquals(lease.Nodes.Current,lease)||lease.Ended)
                throw new InvalidOperationException("exact_current_typed_region_lease_required");
            if(!npcs.TryGetValue(lease.NpcIndex,out var n)||!ReferenceEquals(n,lease)||
                !players.TryGetValue(lease.PlayerIndex,out var p)||!ReferenceEquals(p,lease)||
                !ReferenceEquals(lease.Nodes.Npc.ManagedOwner,chains[lease.RegionIndex,lease.NpcList])||
                !ReferenceEquals(lease.Nodes.Player.ManagedOwner,chains[lease.RegionIndex,2]))
                throw new InvalidOperationException("typed_region_chain_identity_corrupt");
            var playerObject=playerObjects.Single(x=>ReferenceEquals(x.Value,lease)).Key;
            _=chains[lease.RegionIndex,lease.NpcList].ManagedCopyMembers();_=chains[lease.RegionIndex,2].ManagedCopyMembers();
            lease.Nodes.Player.Recovered_UnlinkAt4f2344();lease.Nodes.Npc.Recovered_UnlinkAt4f2344();
            npcs.Remove(lease.NpcIndex);players.Remove(lease.PlayerIndex);playerNodes.Remove(lease.Nodes.Player);
            playerObjects.Remove(playerObject);
            lease.Nodes.Current=null;lease.Ended=true;
        }
        internal TypedRegionDetachedMember Detach(TypedRegionLease lease)
        {lock(registry.gate){Exact(lease,false);var ticket=new TypedRegionDetachedMember(lease.Nodes);Unlink(lease);return ticket;}}
        internal void End(TypedRegionLease lease)
        {
            lock(registry.gate)
            {
                if(lease.Ended)return; // stale old lease cannot unlink a later attachment
                Unlink(lease);lease.Nodes.Retired=true;typedRegionEntities.Remove(lease.Nodes.Entity);
            }
        }
        private int Region(object region)
        {
            Live();if(region is not New_MobileRegionOwner r||!ReferenceEquals(r.World,World)||
                !ReferenceEquals(World.Regions[r.RegionArrayIndex],r))throw new InvalidOperationException("foreign_typed_region");
            return r.RegionArrayIndex;
        }
        public IReadOnlyList<NewTypedRegionMembershipInspection> CaptureNpcChain(object region,bool kind4Chain=false)
        {
            lock(registry.gate)
            {
                int index=Region(region);
                foreach(var lease in npcs.Values.Where(x=>x.RegionIndex==index))Exact(lease,true);
                return Array.AsReadOnly(chains[index,kind4Chain?1:0].ManagedCopyMembers()
                    .Select(node=>Inspect(npcs.Values.Single(x=>ReferenceEquals(x.Nodes.Npc,node)))).ToArray());
            }
        }
        public object? First(object region,RegionReceiverChain chain)
        {
            lock(registry.gate)
            {
                int index=Region(region);
                if(chain==RegionReceiverChain.AuxiliaryAtF8)
                    return (observers??throw new NotSupportedException("auxiliary_region_membership_not_bound")).First(this,index);
                if(chain!=RegionReceiverChain.OrdinaryAtC8)throw new ArgumentOutOfRangeException(nameof(chain));
                foreach(var lease in npcs.Values.Where(x=>x.RegionIndex==index))Exact(lease,true);
                var node=chains[index,2].Recovered_FirstAt4f23a8();
                if(node is not null)Exact(playerNodes[node],true);return node;
            }
        }
        public object? Next(object node)
        {lock(registry.gate){Live();if(!playerNodes.TryGetValue(node,out var lease))throw new InvalidOperationException("unknown_region_player_node");Exact(lease,true);var next=lease.Nodes.Player.Recovered_NextAt4f230c();if(next is not null)Exact(playerNodes[next],true);return next;}}
        public int ReadIndexAt18(object node)
        {lock(registry.gate){Live();if(!playerNodes.TryGetValue(node,out var lease))throw new InvalidOperationException("unknown_region_player_node");return unchecked((int)Exact(lease,true).Player.Read(0x5f60,4));}}
        public object ResolvePlayer(int index)
        {lock(registry.gate){Live();if(!players.TryGetValue(index,out var lease))throw new InvalidOperationException("unknown_region_player_index");return Exact(lease,true).Player;}}
        private Entry PlayerEntry(object player)
        {Live();if(!playerObjects.TryGetValue(player,out var lease))throw new InvalidOperationException("foreign_region_player");return Exact(lease,true);}
        public object ResolvePlayerNpcAt178(object player)
        {lock(registry.gate){var e=PlayerEntry(player);if(e.Player.Read(0x178,4)!=(uint)e.NpcPoolIndex||e.Player.Read(0x180,8)!=e.Topology)throw new InvalidOperationException("player_npc_backing_mismatch");return e.Root;}}
        public int ReadPlayerLinkAt2FC(object player)
        {lock(registry.gate){return unchecked((int)PlayerEntry(player).Player.Read(0x2fc,4));}}
        public bool PlayerHasFlag4(object player)
        {lock(registry.gate){return (PlayerEntry(player).Player.Flags8720C&4)!=0;}}
        public object ResolveAuxiliary(int index)=>throw new NotSupportedException("auxiliary_region_membership_not_bound");
        public int ReadAuxiliaryLinkAt150(object auxiliary)=>throw new NotSupportedException("auxiliary_region_membership_not_bound");
        public int ReadAuxiliaryEnabledAt198(object auxiliary)=>throw new NotSupportedException("auxiliary_region_membership_not_bound");
        public void Dispose()
        {
            lock(registry.gate)
            {
                if(retired)return;
                foreach(var lease in npcs.Values.ToArray())End(lease);
                World.NewUnbindReceiverFields(this);retired=true;
            }
        }
    }
}
