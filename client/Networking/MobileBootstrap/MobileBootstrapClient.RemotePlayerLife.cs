using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    public bool EnableCombatRemoteLife { get; }
    private bool _combatRemoteLifeAccepted;
    private bool ReceiveRemotePlayerLife(MobilePacket packet)
    {
        var reader = new PacketReader(packet.Payload);
        var guid = reader.Guid();
        if (guid.TypeId != 11 || guid == HeroGuid) return false;
        if (packet.Opcode == 171)
        {
            _ = reader.String16();
            if (reader.Remaining != 0) { _ = reader.Guid(); _ = reader.String16(); }
        }
        reader.EnsureEnd();
        if (!(EnableCombatRemoteLife && _combatRemoteLifeAccepted || BladeRootMode && _bladeRootEnemyCombatAccepted) || !EnableTwoPlayer ||
            !WorldOwnerCurrent || guid.ServerId != 0 || guid.Uid == 0 ||
            Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter) ||
            RemotePlayerScope is not { } scope || !scope.Registry.Active ||
            scope.AdmissionPolicy != OrdinaryAdmissionPolicy.RemotePlayerV1 ||
            scope.Registry.FindController(guid) is not { } entry || !scope.Current(entry))
            throw new InvalidDataException("mobile_remote_player_life_scope");
        // The original life messages carry no creation serial. The current known
        // controller is authoritative; Host writer stamps and FIFO retire old sends.
        // ApplyDead stops the original path and changes the death identity. Health
        // remains exclusively owned by actual 85 updates (172 does not refill it).
        if (!scope.Registry.ApplyDead(guid, packet.Opcode == 171))
            throw new InvalidDataException("mobile_remote_player_life_retired");
        return true;
    }
}
