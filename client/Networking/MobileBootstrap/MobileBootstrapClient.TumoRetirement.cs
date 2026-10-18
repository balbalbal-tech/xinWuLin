using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    // One admitted old owner/root only. Never retain a live inventory or registry.
    private sealed record TumoRetiredPrefix(long Connection, long Epoch, ObjGuid Hero, int Map,
        string? Request, int Generation, string Session, uint Serial, ulong Instance, ObjGuid Target, MobileBladeActionDefinition? Definition);
    private TumoRetiredPrefix? _tumoRetiredPrefix;
    private bool TumoRetiredPrefixCurrent => _tumoRetiredPrefix is { } held && Phase == MobileBootstrapPhase.Leaving &&
        held.Connection == ConnectionGeneration && held.Epoch + 1 == ScopeEpoch && _worldOwner is null;
    private TumoRetiredPrefix? CaptureTumoLeavingPrefix()
    {
        if (TumoRetiredPrefixCurrent && _tumoRetiredPrefix is { } old) return old with { Epoch = ScopeEpoch };
        if (!CanUseBladeActionDemo || Presentation.Hero is not { } hero) return null;
        return new(ConnectionGeneration, ScopeEpoch, hero.Guid, (int)EnteredMap!.InstanceGuid.MapId, _tumoStateRequest,
            _tumoState?.Generation ?? 0, _tumoState?.MovementSession ?? "", _tumoRoot?.Serial ?? 0,
            _tumoRoot?.Instance ?? 0, _tumoRoot?.Target.Guid ?? default, _tumoRoot?.Definition);
    }
    private bool TryDrainRetiredTumoPacket(Jianxia2.Shared.Packet packet)
    {
        if (!TumoRetiredPrefixCurrent || _tumoRetiredPrefix is not { } held) return false;
        if (packet.Opcode == MobileTumoDemoOp.State)
        {
            var state = ReadControl<MobileTumoDemoState>(packet);
            return state.CharacterId == held.Hero.Uid && state.MapId == held.Map && state.PolicyId == MobileBladeActionContract.PolicyId && state.ActionCatalogVersion == 2 &&
                (state.RequestId.Length == 0 || state.RequestId == held.Request) &&
                (held.Generation == 0 || state.Generation == held.Generation && state.MovementSession == held.Session);
        }
        if (held.Serial == 0 || held.Definition is not { } definition) return false;
        if (packet.Opcode == 188)
        {
            var reply = MobileWorldCodec.DecodeSpellCastResponse(new(packet.Opcode, packet.Payload));
            if (reply.SpellSerial != held.Serial || held.Instance != 0) return false;
            if (reply.Error == 0 && reply.InstanceId != 0) { _tumoRetiredPrefix = held with { Instance = reply.InstanceId }; return true; }
            return reply.Error == 1 && reply.InstanceId == 0;
        }
        if (packet.Opcode is 193 or 194 or 195)
        {
            var s = MobileWorldCodec.DecodeSpellStage(new(packet.Opcode, packet.Payload));
            return held.Instance != 0 && s.Caster == held.Hero && s.Target == held.Target && s.SpellSerial == held.Serial &&
                s.InstanceId == held.Instance && s.SpellId == definition.DisplaySkillId && s.Level == definition.Level && s.SubSkillId == 0 && s.CastSpeed == 1 && s.Flags == 0 &&
                s.AnimationTime == (packet.Opcode == 193 ? definition.ChantMilliseconds : packet.Opcode == 194 ? definition.ChannelMilliseconds : definition.CastMilliseconds);
        }
        if (packet.Opcode == 197)
        {
            var s = MobileWorldCodec.DecodeSpellStop(new(packet.Opcode, packet.Payload));
            return held.Instance != 0 && s.Caster == held.Hero && s.Target == held.Target && s.SpellSerial == held.Serial &&
                s.InstanceId == held.Instance && s.SpellId == definition.DisplaySkillId && s.Level == definition.Level && s.Flags == 0;
        }
        return false;
    }
}
