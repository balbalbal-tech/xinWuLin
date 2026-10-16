namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    // Main-thread observation only. Path batches wait on this tail before entering
    // the connection writer, so a separate RPC must not infer FIFO from49 queued.
    public bool MovementWritesFailed => _movementTail.IsFaulted || _movementTail.IsCanceled;
    public bool MovementWritesCompleted => _movementTail.IsCompletedSuccessfully;
}
