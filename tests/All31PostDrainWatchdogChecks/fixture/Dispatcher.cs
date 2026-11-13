using Jianxia2.Shared;
namespace Jianxia2.Client.Networking;

public enum ReceiveDrainStop { Idle, Empty, Budget, Closed, OwnerChanged, Rejected }
public readonly record struct ReceiveDrainResult(long Packets, ReceiveDrainStop Stop);

/// Owner-thread receive dispatch shared by the two ordinary JSON frontends.
/// A packet admitted before closure may finish its prefix. No next packet or
/// caught old-owner error may cross a connection replacement. No wire metadata.
public static class ConnectionReceiveDispatcher
{
    public static ReceiveDrainResult Drain(GameConnection connection, Func<bool> currentOwner,
        Action<Packet> dispatch, Action closed, int? maximumPackets = null,
        Action<Exception>? rejected = null, Func<Exception, bool>? rejectException = null)
    {
        ArgumentNullException.ThrowIfNull(connection);ArgumentNullException.ThrowIfNull(currentOwner);
        ArgumentNullException.ThrowIfNull(dispatch);ArgumentNullException.ThrowIfNull(closed);
        if(maximumPackets is < 0)throw new ArgumentOutOfRangeException(nameof(maximumPackets));
        if((rejected is null)!=(rejectException is null))throw new ArgumentException("receive_exception_policy_pair");
        var lease=connection.CaptureReceiveLease();
        bool Current()=>currentOwner()&&connection.IsReceiveGeneration(lease.Generation);
        if(!Current())return new(0,ReceiveDrainStop.OwnerChanged);
        if(!lease.CanDrain)return new(0,ReceiveDrainStop.Idle);
        long count=0;
        while(maximumPackets is null || count<maximumPackets.Value)
        {
            if(!Current())return new(count,ReceiveDrainStop.OwnerChanged);
            // Generation comparison and dequeue occur under the SAME transport
            // lifecycle gate. A read-then-dequeue race cannot steal a new packet.
            var status=connection.TakeIncoming(out var packet,lease.Generation);
            if(status==ReceiveQueueStatus.OwnerChanged)return new(count,ReceiveDrainStop.OwnerChanged);
            if(status==ReceiveQueueStatus.Closed)
            {
                if(!Current())return new(count,ReceiveDrainStop.OwnerChanged);
                closed();return new(count,ReceiveDrainStop.Closed);
            }
            if(status==ReceiveQueueStatus.Empty)return new(count,ReceiveDrainStop.Empty);
            count++; // Unknown packets and throwing handlers consume the same slot.
            try { dispatch(packet!); }
            catch(Exception error) when(rejectException is not null && rejectException(error))
            {
                if(!Current())return new(count,ReceiveDrainStop.OwnerChanged);
                rejected!(error);return new(count,ReceiveDrainStop.Rejected);
            }
        }
        return new(count,Current()?ReceiveDrainStop.Budget:ReceiveDrainStop.OwnerChanged);
    }
}
