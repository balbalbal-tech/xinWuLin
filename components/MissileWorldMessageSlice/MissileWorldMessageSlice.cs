using Jianxia2.Server.GS.IntrusiveLists;
namespace Jianxia2.SourceComponents;
public readonly record struct WorldMessage(int Command,int Arg1,int Arg2,int Arg3);
public enum MessageDispatchBoundary { Empty, UnsupportedCommandConsumed, ReleaseDispatched }
public readonly record struct MessageDispatchResult(MessageDispatchBoundary Boundary,WorldMessage? Message,ReleaseBoundary? Release);
/// <summary>NEW finite managed message owner. One recovered pop/dispatch slice,
/// not native allocation/destruction or a world scheduler. Single-threaded.</summary>
public sealed class MissileWorldMessageSlice
{
    private readonly Recovered_DualSentinelList list;
    private readonly Dictionary<Recovered_KNode,WorldMessage> owned=[];
    private readonly int limit;
    public int Count=>owned.Count;
    public int RetiredMessageCount {get;private set;}
    public MissileWorldMessageSlice(int capacity)
    {
        if(capacity<1||capacity>65536)throw new ArgumentOutOfRangeException(nameof(capacity));
        limit=capacity;list=Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa(capacity);
    }
    // NEW finite capacity failure, not simulation of native malloc outcome.
    public bool TryAppend(WorldMessage message)
    {
        if(owned.Count==limit)return false;
        var node=Recovered_KNode.Recovered_ConstructAt4b9cc6();
        list.Recovered_AppendAt4d4810(node);owned.Add(node,message);return true;
    }
    public bool TryPop(out WorldMessage message)
    {
        var node=list.Recovered_FirstAt4f23a8();
        if(node is null){message=default;return false;}
        message=owned[node]; //6ef994 copies command and three int32 args before unlink
        node.Recovered_UnlinkAt4f2344();owned.Remove(node);
        RetiredMessageCount=unchecked(RetiredMessageCount+1);
        // Native virtual destructor is not invoked; the managed node has no native payload.
        return true;
    }
    public MessageDispatchResult DispatchOne(MissileCreationSlice missiles,Func<int,ReleaseTemplateObservation?> observeTemplate)
    {
        ArgumentNullException.ThrowIfNull(missiles);ArgumentNullException.ThrowIfNull(observeTemplate);
        if(!TryPop(out var message))return new(MessageDispatchBoundary.Empty,null,null);
        if(message.Command!=0xfa1)return new(MessageDispatchBoundary.UnsupportedCommandConsumed,message,null);
        //6dd0bc uses arg1 only. No invented arg2 identity check or requeue on failure.
        var result=missiles.ReleaseOwned(message.Arg1,observeTemplate(message.Arg1));
        return new(MessageDispatchBoundary.ReleaseDispatched,message,result);
    }
}
