namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    public bool CompleteMapLoad(long expectedScopeEpoch)
    {
        if (Phase != MobileBootstrapPhase.Loading || LoadingMap is null || expectedScopeEpoch != ScopeEpoch) return false;
        var ready = MobileWorldCodec.EncodeLoadMapFinish(); Phase = MobileBootstrapPhase.AwaitingEnter;
        _phaseDeadline.Begin(_milliseconds());
        // A geometry completion can wait behind another socket writer. Retiring
        // this map must cancel that queued 45 before a later leave/reselect.
        _ = Connection.SendPacketAsync(new(ready.Opcode, ready.Payload), _movementScope.Token); return true;
    }
}
