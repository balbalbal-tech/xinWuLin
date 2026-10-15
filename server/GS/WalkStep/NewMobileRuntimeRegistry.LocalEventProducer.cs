using Jianxia2.Server.GS.IntrusiveLists;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewMobileRuntimeRegistry
{
    private sealed partial class Player
    {
        internal NewMobilePlayerLocalQueueInspection RunLocalEventProducer4e7024()
        {
            Live();
            var list=localEvents??throw new InvalidOperationException("mobile_local_queue_unavailable");
            var node=saveEventNode??throw new InvalidOperationException("mobile_local_queue_node_unavailable");
            var objects=new New_PlayerQueueObjects(
                new[]{new KeyValuePair<ulong,Recovered_KNode>(checked(Address+0x5fa0),node)},
                new[]{new KeyValuePair<ulong,Recovered_DualSentinelList>(checked(Address+0x5f70),list)});
            var bindings=new LocalEventProducerBindings(this);
            new Recovered_PlayerPreCheckerCallbacks(bindings,bindings,objects).Run4e7024(Address);
            return InspectLocalQueue();
        }
        private sealed class LocalEventProducerBindings(Player player)
            : IExternal_PlayerCallbackMemory,IExternal_PlayerCallbackBoundaries
        {
            private static Exception Unsupported()=>new NotSupportedException("mobile_local_event_unbound_provider");
            public uint Read32(ulong address)
            {
                player.Live();if(address!=checked(player.Address+0x5fc4))throw Unsupported();
                return checked((uint)player.Read(0x5fc4,4));
            }
            public ulong Read64(ulong address)=>throw Unsupported();
            public void Write32(ulong address,uint value)
            {
                player.Live();if(address!=checked(player.Address+0x5fc4))throw Unsupported();
                // The original producer's write makes this previously unknown
                // payload DWORD known. Adjacent counters remain untouched.
                player.Put32(0x5fc4,value);
            }
            public ulong ResolvePlayer4d4f3c(ulong pool,int index)=>throw Unsupported();
            public ulong ResolveNpc4bb42e(ulong pool,int index)=>throw Unsupported();
            public void LogF6029c(int level,ulong format,ulong playerString,ulong npcString)=>throw Unsupported();
        }
    }
    // Explicit isolated source producer on this exact owned Player. No automatic
    // special/offline exit selection, queue consumption or disconnect is implied.
    public NewMobilePlayerLocalQueueInspection RunPlayerLocalEventProducer4e7024(NewMobileRuntimeHandle handle)
    {lock(gate)return ResolvePlayerBacking(handle).Player.RunLocalEventProducer4e7024();}
}
