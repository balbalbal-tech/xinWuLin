using Jianxia2.Server.GS.IntrusiveLists;
namespace Jianxia2.Server.GS.WalkStep;

public readonly record struct NewMobilePlayerLocalQueueInspection(
    ulong PlayerAddress,ulong ListAddress,ulong NodeAddress,int Count,bool NodeLinked,
    bool HeadPointsToTail,bool TailPointsToHead);

public sealed partial class NewMobileRuntimeRegistry
{
    private sealed partial class Player
    {
        // Actual per-allocation objects, never an empty list fabricated on callback.
        // This fresh construction does not import native pending events from a save.
        private Recovered_DualSentinelList? localEvents { get=>data!.LocalEvents; set=>data!.LocalEvents=value; }
        private Recovered_KNode? saveEventNode { get=>data!.SaveEventNode; set=>data!.SaveEventNode=value; }
        private void ConstructLocalQueueStorage()
        {
            localEvents=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa();
            // 4d91a6 -> 4b9cfa: two KNode constructors, then inward links.
            Put64(0x5f70,0x1c20bd0);Put64(0x5f78,0);Put64(0x5f80,0);
            Put64(0x5f88,0x1c20bd0);Put64(0x5f90,0);Put64(0x5f98,0);
            Put64(0x5f78,checked(Address+0x5f88));Put64(0x5f98,checked(Address+0x5f70));
            // 4d91b8 -> 4f3598 -> 4f24a4 -> 4b9cc6.
            // Symbol identities are data, never callable native pointers.
            saveEventNode=Recovered_KNode.Recovered_ConstructAt4b9cc6();
            Put64(0x5fa0,0x1c20bd0);Put64(0x5fa8,0);Put64(0x5fb0,0);
            Put64(0x5fa0,0x1c20df0);Put32(0x5fb8,0);Put32(0x5fbc,0);
            Put64(0x5fa0,0x1c20d30);
            // P+5fc0/+5fc4/+5fc8 are outside this 32-byte ctor: remain unknown.
        }
        private ulong QueueNodeAddress(Recovered_KNode? node)
        {
            if(node is null)return 0;
            if(ReferenceEquals(node,localEvents!.HeadAt00))return checked(Address+0x5f70);
            if(ReferenceEquals(node,localEvents.TailAt18))return checked(Address+0x5f88);
            if(ReferenceEquals(node,saveEventNode))return checked(Address+0x5fa0);
            throw new InvalidOperationException("NEW queue node has no exact Player address mapping.");
        }
        // Keep raw link observations tied to the actual persistent recovered lists.
        private bool TryReadQueueLinkByte(int offset,out byte value)
        {
            value=0;if(localEvents is null||saveEventNode is null)return false;
            int word=offset&~7;Recovered_KNode? link;
            switch(word)
            {
                case 0x5f78:link=localEvents.HeadAt00.LinkAt08;break;
                case 0x5f80:link=localEvents.HeadAt00.LinkAt10;break;
                case 0x5f90:link=localEvents.TailAt18.LinkAt08;break;
                case 0x5f98:link=localEvents.TailAt18.LinkAt10;break;
                case 0x5fa8:link=saveEventNode.LinkAt08;break;
                case 0x5fb0:link=saveEventNode.LinkAt10;break;
                default:return false;
            }
            value=unchecked((byte)(QueueNodeAddress(link)>>(8*(offset-word))));return true;
        }
        internal NewMobilePlayerLocalQueueInspection InspectLocalQueue()
        {
            Live();var list=localEvents??throw new InvalidOperationException("NEW local queue unavailable.");
            return new(Address,checked(Address+0x5f70),checked(Address+0x5fa0),list.ManagedCount,
                saveEventNode!.Recovered_BothLinksAt4d47dc()!=0,
                ReferenceEquals(list.HeadAt00.LinkAt08,list.TailAt18),ReferenceEquals(list.TailAt18.LinkAt10,list.HeadAt00));
        }
        private void RetireLocalQueueStorage()
        {
            // NEW allocation retirement. No callbacks/DB completion are inferred.
            // No active queue producer is exposed by this storage-only integration.
            saveEventNode?.Recovered_UnlinkAt4f2344();
            if(localEvents is not null)
                foreach(var node in localEvents.ManagedCopyMembers())node.Recovered_UnlinkAt4f2344();
            localEvents=null;saveEventNode=null;
        }
    }
    public NewMobilePlayerLocalQueueInspection InspectPlayerLocalQueue(NewMobileRuntimeHandle handle)
    {lock(gate)return ResolvePlayerBacking(handle).Player.InspectLocalQueue();}
}
