namespace Jianxia2.SourceComponents;
public readonly record struct FiniteReceiverExecution(int ReceiverReturn, int AdvancedE8, ReceiverHistoryWrite History);
public sealed partial class MissileCreationSlice
{
    // NEW finite sequential invocation bridge; entry is AFTER history/AI/candidate+95 work.
    // Receiver adapter owns every remaining native argument and virtual skill dependency.
    // It is NOT supplied by this component, and an arbitrary delegate is not native damage.
    public FiniteReceiverExecution ExecuteReachedSequentialReceiver(int index,int observedLocalStep,
        Func<ReachedReceiverParameters,int> receiver,Func<int> rereadCandidateIdentityAt8)
    {
        ArgumentNullException.ThrowIfNull(receiver);ArgumentNullException.ThrowIfNull(rereadCandidateIdentityAt8);
        RequireLive();
        if(index<=0||index>=bodies.Length||Read(bodies[index],0x2c)!=index)
            throw new InvalidOperationException("Held active missile required");
        var body=bodies[index];
        // NEW preflight before externally visible work: only this branch/canonical ring is supported.
        if(body[0x6c]==0||Read(body,0xe4)<0||Read(body,0xe4)>=5)
            throw new InvalidOperationException("Sequential branch and canonical history cursor required");
        var parameters=PrepareReachedReceiverParameters(index,observedLocalStep);
        // Fail-stop on exception and reject mutation/reentry through this owner during adapters.
        // Never compensate, retry a callback, or infer that failure means no external effects.
        faulted=true;
        int returned=receiver(parameters);
        faulted=false;
        int advanced=AdvanceReachedSequentialReceiverParameter(index,parameters.ClampedLocalStep);
        faulted=true;
        int identity=rereadCandidateIdentityAt8();
        faulted=false;
        var history=RecordReachedReceiverTail(index,identity);
        return new(returned,advanced,history);
    }
}
