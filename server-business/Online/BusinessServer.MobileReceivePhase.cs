using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // NEW managed outer-network phase. Native client polling precedes Core's
    // frame gate (4536e0 -> 48645e); this is not WorldSet's internal MsgLoop.
    // One awaited packet per reader gives actual transport backpressure. There
    // is no native opcode translation, native budget, or delivery acknowledgement.
    private sealed class MobileReceiveItem(Peer peer,Packet packet)
    {
        internal readonly Peer Peer=peer;
        internal readonly Packet Packet=packet;
        internal readonly MobileSelection? Scope=peer.MobileWorld;
        internal readonly long SelectionEpoch=peer.WholeSelectionEpoch;
        internal readonly TaskCompletionSource<bool> Completion=new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal LinkedListNode<MobileReceiveItem>? Node;
    }
    private readonly LinkedList<MobileReceiveItem> _mobileReceivePending=new();

    private async Task<bool> DispatchMobileAtOuterPhaseAsync(Peer peer,Packet packet,CancellationToken cancellation)
    {
        MobileReceiveItem item;
        lock(_gate)
        {
            if(_disposed||_stop.IsCancellationRequested||peer.IsClosing||peer.Stop.IsCancellationRequested||
                !_peers.TryGetValue(peer.Id,out var current)||!ReferenceEquals(current,peer))return false;
            item=new(peer,packet);
            item.Node=_mobileReceivePending.AddLast(item);
        }
        try{return await item.Completion.Task.WaitAsync(cancellation);}
        catch(OperationCanceledException) when(cancellation.IsCancellationRequested)
        {
            lock(_gate)
            {
                if(item.Node!.List is not null)_mobileReceivePending.Remove(item.Node);
                // If dispatch already ran, observe its actual outcome (including
                // failure) rather than losing it to simultaneous cancellation.
                if(item.Completion.Task.IsCompleted)return item.Completion.Task.GetAwaiter().GetResult();
                item.Completion.TrySetResult(false);
                return false;
            }
        }
        finally
        {
            // WaitAsync cancellation never invokes user cancellation callbacks
            // under the gate. A dispatched item was already removed; never retry.
            lock(_gate)
            {
                if(item.Node!.List is not null)_mobileReceivePending.Remove(item.Node);
                item.Completion.TrySetResult(false);
            }
        }
    }

    private void DrainMobileReceivePhase()
    {
        if(!Monitor.IsEntered(_gate))throw new InvalidOperationException("mobile_receive_gate_required");
        while(_mobileReceivePending.First is {} node)
        {
            var item=node.Value;var peer=item.Peer;
            _mobileReceivePending.RemoveFirst();
            if(_disposed||_stop.IsCancellationRequested||peer.IsClosing||peer.Stop.IsCancellationRequested||
                !_peers.TryGetValue(peer.Id,out var current)||!ReferenceEquals(current,peer)||
                peer.WholeSelectionEpoch!=item.SelectionEpoch||!ReferenceEquals(peer.MobileWorld,item.Scope))
            {peer.RecordCloseReason(_disposed||_stop.IsCancellationRequested?MobileCloseReason.ServiceStop:MobileCloseReason.ScopeExpired);item.Completion.TrySetResult(false);continue;}
            try
            {
                if(Now-peer.Window>=1000){peer.Window=Now;peer.Count=0;}
                if(++peer.Count>60){peer.Close(MobileCloseReason.RateLimited);item.Completion.TrySetResult(false);continue;}
                BeforeHandle?.Invoke(item.Packet);
                if(!TryHandleMobileProfile(peer,item.Packet))Handle(peer,item.Packet);
                item.Completion.TrySetResult(true);
            }
            catch(Exception error)
            {
                // Preserve the Run task's existing error/finally policy. A failed
                // client's handler is not a source-heartbeat failure of all peers.
                item.Completion.TrySetException(error);
            }
        }
    }
}
