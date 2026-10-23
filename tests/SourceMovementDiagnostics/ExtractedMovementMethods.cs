#if CANDIDATE
using MobilePacket=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    private void QueueMovement(MobilePacket packet)
    {
        var stop = _movementScope.Token;
        _movementTail = SendMovementAfter(_movementTail, packet, stop, CaptureSourceMovementQueued(packet));
    }
    private async Task SendMovementAfter(Task prior, MobilePacket packet, CancellationToken stop, Jianxia2.Shared.SourceWorld.SourceMovementDiagnosticEvent? observation)
    {
        await prior;
        if (stop.IsCancellationRequested)
        { ObserveSourceMovementWrite(observation, GameConnection.BinaryWriteOutcome.CancelledBeforeWrite); return; }
        if (observation is null) await Connection.SendPacketAsync(new(packet.Opcode, packet.Payload), stop);
        else await SendSourceMovementObserved(packet, stop, observation);
    }
}
#endif
