namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private sealed partial class Peer
    {
        // Dormant transport adapter. No profile/Ready/frame/lifecycle call site
        // activates it in this slice. Caller must hold the Host gate and supply
        // exact current-scope/root/creation/generation/visible/known validation.
        internal MobileInitialNpcSnapshotAdmission TryAdmitInitialNpcSnapshot(
            Func<MobileInitialNpcSnapshotEligibility> inspect,
            Func<byte[]> buildCurrent, Action markKnown)
            => InitialNpcSnapshotAdmission.TryAdmit(_sendGate,
                () => IsClosing || Stop.IsCancellationRequested || _sourceOrder?.Closed == true,
                maximumBytes => _sourceOrder is not null
                    ? _sourceOrder.CanReserve(1, maximumBytes)
                    : _out.Reader.CanCount && InitialNpcSnapshotAdmission.HasCredit(
                        _out.Reader.Count, System.Threading.Volatile.Read(ref _queuedBytes), maximumBytes),
                inspect, buildCurrent, frame => Enqueue(frame), markKnown);
    }
}
