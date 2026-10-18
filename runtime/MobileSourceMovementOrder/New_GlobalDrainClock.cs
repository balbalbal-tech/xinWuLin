using Jianxia2.Server.GS.SendBuffer;
namespace Jianxia2.MobileSourceMovementOrder;

public sealed class New_GlobalDrainObservation
{
    internal New_GlobalDrainObservation(object owner,long sequence,long frame,bool outer,bool drain)
    {Owner=owner;Sequence=sequence;Frame=frame;Outer=outer;Drain=drain;}
    internal object Owner {get;}
    public long Sequence {get;}
    public long Frame {get;}
    public bool Outer {get;}
    public bool Drain {get;}
}
// One owner per running Host scheduler, not per socket. No clock/time inference.
public sealed class New_GlobalDrainClock
{
    private readonly object owner=new();
    private byte toggle;
    private long frame,sequence;
    private bool awaitingOuter;
    public byte OuterToggle=>toggle;
    public New_GlobalDrainObservation AcceptedMainTail(long acceptedFrame)
    {
        if(awaitingOuter||acceptedFrame!=frame+1||acceptedFrame<=0||acceptedFrame>int.MaxValue)
            throw new InvalidOperationException("source_drain_main_frame");
        frame=acceptedFrame;awaitingOuter=true;
        return new(owner,checked(++sequence),frame,false,Recovered_DrainOpportunities.MainTailAt453E2B(true,(uint)frame));
    }
    public New_GlobalDrainObservation NormalAcceptedOuterReturn(long acceptedFrame)
    {
        if(!awaitingOuter||acceptedFrame!=frame)throw new InvalidOperationException("source_drain_outer_return");
        var next=Recovered_DrainOpportunities.OuterAt453264(true,toggle);
        toggle=next.NextToggle;awaitingOuter=false;
        return new(owner,checked(++sequence),frame,true,next.DrainAll);
    }
}
