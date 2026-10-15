using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.PlayerLocalQueueConsumer;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    private sealed partial class Player
    {
        internal NewMobilePlayerLocalQueueInspection RunConstructedEmptyLocalQueue()
        {
            Live();
            var list=localEvents??throw new InvalidOperationException("mobile_local_queue_unavailable");
            var node=saveEventNode??throw new InvalidOperationException("mobile_local_queue_node_unavailable");
            // NEW bounded admission, not original control flow. Never replace a
            // nonempty queue, consume unknown work, or invent timeout counter data.
            if(list.ManagedCount!=0||list.Recovered_FirstAt4f23a8() is not null||
                (Read(0x8720c,4)&0x50)!=0)
                throw new NotSupportedException("mobile_local_queue_requires_event_or_timeout_providers");
            ulong listAddress=checked(Address+0x5f70),nodeAddress=checked(Address+0x5fa0);
            var nodes=new[]{new KeyValuePair<ulong,Recovered_KNode>(nodeAddress,node)};
            var objects=new New_PlayerQueueObjects(nodes,
                new[]{new KeyValuePair<ulong,Recovered_DualSentinelList>(listAddress,list)});
            var bindings=new EmptyLocalQueueBindings(this,list,listAddress);
            var consumer=new Recovered_PlayerLocalQueueConsumer(bindings,bindings,objects,
                new New_PlayerEventPayloads(objects,nodes));
            consumer.Run4e72c0(Address,0);
            return InspectLocalQueue();
        }
        private sealed class EmptyLocalQueueBindings(Player player,Recovered_DualSentinelList list,ulong listAddress)
            : IExternal_PlayerCallbackMemory,IExternal_PlayerLocalQueueBoundaries
        {
            private static Exception Unsupported()=>new NotSupportedException("mobile_local_queue_unbound_reached_provider");
            public uint Read32(ulong address)
            {
                player.Live();
                if(address!=checked(player.Address+0x8720c))throw Unsupported();
                return checked((uint)player.Read(0x8720c,4));
            }
            public ulong Read64(ulong address)=>throw Unsupported();
            public void Write32(ulong address,uint value)=>throw Unsupported();
            public Recovered_DualSentinelList ResolveLocalQueue5f70(ulong address)
            {player.Live();if(address!=listAddress||!ReferenceEquals(player.localEvents,list))throw Unsupported();return list;}
            public ulong ResolvePlayer4d4f3c(ulong pool,int index)=>throw Unsupported();
            public ulong ResolveNpc4bb42e(ulong pool,int index)=>throw Unsupported();
            public void LogF6029c(int level,ulong format,ulong playerString,ulong npcString)=>throw Unsupported();
            public int PrepareRemovePlayer4cbb50(ulong sourceThis,int playerIndex)=>throw Unsupported();
            public void SetNpcFlag5a9398(ulong savedNpc,uint mask,int enabled)=>throw Unsupported();
            public void SetPlayerFlag4dcea8(ulong originalPlayer,uint mask,int enabled)=>throw Unsupported();
            public void ApplyPlayer4e3538(ulong originalPlayer,int value)=>throw Unsupported();
            public void LogDataEventTimeoutF6029c(int level,ulong format,ulong exchangingText,ulong quittingText,int diagnosticTag)=>throw Unsupported();
        }
    }
    // Executes only the real constructed empty queue branch on this owned Player.
    // It does not qualify the earlier WorldSet or WorkA notification boundaries.
    public NewMobilePlayerLocalQueueInspection RunConstructedEmptyPlayerLocalQueue(NewMobileRuntimeHandle handle)
    {lock(gate)return ResolvePlayerBacking(handle).Player.RunConstructedEmptyLocalQueue();}
}
