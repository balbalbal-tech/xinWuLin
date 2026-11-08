using System.Buffers.Binary;
namespace Jianxia2.SourceComponents;
public enum AbsorbDispatchBoundary { Ready, AwaitPostHandler, UnsupportedBinding, UnsupportedAttenuation, PostLoop }
// Original item stride8 and signed WORD ID. Known native bindings172/173 have
// direct function pointers and adjustor0; no generic vtable implementation here.
public sealed class AbsorbItemDispatch
{
    private readonly byte[] items;
    private readonly int count;
    private readonly NonPlayerDefenseRefresh target;
    private int currentId;
    public int Index {get;private set;}
    public AbsorbDispatchBoundary Boundary {get;private set;}
    public AbsorbItemDispatch(ReadOnlySpan<byte> observedItems,int observedCount,NonPlayerDefenseRefresh heldTarget)
    {
        if(observedCount<0||observedCount>observedItems.Length/8)throw new ArgumentOutOfRangeException(nameof(observedCount),"NEW bounded item memory domain.");
        items=observedItems.ToArray();count=observedCount;target=heldTarget;Boundary=count==0?AbsorbDispatchBoundary.PostLoop:AbsorbDispatchBoundary.Ready;
    }
    private void Advance(){Index++;Boundary=Index==count?AbsorbDispatchBoundary.PostLoop:AbsorbDispatchBoundary.Ready;}
    public void DispatchReachedCurrent()
    {
        if(Boundary!=AbsorbDispatchBoundary.Ready)throw new InvalidOperationException("Cannot replay or cross an unresolved boundary.");
        int id=BinaryPrimitives.ReadInt16LittleEndian(items.AsSpan(Index*8,2));
        if(id<=0||id>0x281){Advance();return;}
        if(id!=0x172&&id!=0x173){Boundary=AbsorbDispatchBoundary.UnsupportedBinding;return;}
        int value=BinaryPrimitives.ReadInt32LittleEndian(items.AsSpan(Index*8+4,4));
        target.ApplyReachedReserveEffect(id,value,0);
        currentId=id;Boundary=AbsorbDispatchBoundary.AwaitPostHandler; //7108b8, not loop completion
    }
    public void ContinueReachedNoAttenuation(bool stack28Enabled,IReadOnlySet<int> completeObservedRuleKeys)
    {
        if(Boundary!=AbsorbDispatchBoundary.AwaitPostHandler)throw new InvalidOperationException("Expected post-handler boundary.");
        if(stack28Enabled&&completeObservedRuleKeys.Contains(currentId)){Boundary=AbsorbDispatchBoundary.UnsupportedAttenuation;return;}
        Advance(); //710a0d; full call still has post-loop refresh/notification work
    }
}
