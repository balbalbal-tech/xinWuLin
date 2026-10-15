namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    // Reached by the existing NEW mobile47/49 -> source-kind2/1 adapter under
    // the same actual root/FIFO gate, before allocating a token or planning.
    // This is ONLY the original rejection prefix. A normal return is not proof
    // that full5acce2/5aca52 or the native queued-command suffix executed.
    private string? RejectMetricQueuedSourcePrefix()
    {
        // 5aca7c..5aca8d precedes every validation call and FIFO operation.
        if(!heldRoot!.NewTryReadScalar(owner,0x1448,4,out var flags))
            return "metric_queued_prefix_unknown_1448";
        if((flags&0x100000)!=0)return "source_5aca8d_command_blocked";
        // 5acab1 -> 5acce2, first two early returns. Both admitted mobile
        // command kinds (1/2) differ from original exception kind9.
        if(!heldRoot.NewTryReadScalar(owner,0x140,4,out var action))
            return "metric_queued_prefix_unknown_140";
        if(action is 5 or 6)return "source_5acd27_action_rejected";
        return null;
    }
}
