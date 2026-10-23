using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
using LegacyPacket = Jianxia2.Shared.Packet;

namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    public SourceNpcClientConfiguration? SourceWorldConfiguration { get; }
    public bool EnableSourceWorld => SourceWorldConfiguration is not null;
    public bool SourceWorldAccepted { get; private set; }
    public SourceNpcRoster? SourceWorldRoster { get; private set; }
    private long? _sourceRosterStartedAt;
    private int _sourceRetiredDrainBytes;
    private string? _sourceWorldEpoch;
    private long _sourceSelectionHighWater = -1;
    private readonly Dictionary<uint, long> _sourceGenerationHighWater = [];

    private Versioned PrepareSourceWorldAuthentication(ushort opcode, Versioned value)
    {
        if (opcode is not (Op.AuthLogin or Op.AuthRegister or Op.AuthResume)) return value;
        return value switch {
            AuthRequest auth when auth.SourceWorld is null || auth.SourceWorld == SourceWorldConfiguration?.Identity => auth with { SourceWorld = SourceWorldConfiguration?.Identity, SourceOwnerMotionVersion = RequestSourceOwnerMotion ? 1 : 0 },
            ResumeRequest resume when resume.SourceWorld is null || resume.SourceWorld == SourceWorldConfiguration?.Identity => resume with { SourceWorld = SourceWorldConfiguration?.Identity, SourceOwnerMotionVersion = RequestSourceOwnerMotion ? 1 : 0 },
            _ => throw new InvalidDataException("source_world_auth_request")
        };
    }
    private void ValidateSourceWorldAuthentication(AuthResult result)
    {
        if (result.SourceWorldAccepted != SourceWorldConfiguration?.Identity) throw new InvalidDataException("source_world_not_accepted");
        if (result.SourceWorldAccepted is { } identity) SourceWorldWire.ValidateIdentity(identity);
        if(result.SourceOwnerMotionVersionAccepted is not (0 or 1)||result.SourceOwnerMotionVersionAccepted==1&&!RequestSourceOwnerMotion)
            throw new InvalidDataException("owner_motion_unrequested_version");
        _sourceOwnerMotionAccepted=result.SourceOwnerMotionVersionAccepted==1;
    }
    private void ResetSourceWorldAuthentication()
    { _sourceOwnerMotionAccepted=false; SourceWorldAccepted = false; _sourceWorldEpoch = null; _sourceSelectionHighWater = -1; _sourceGenerationHighWater.Clear(); }
    private bool AcceptSourceEpoch(string world, long selection)
    {
        if ((_sourceWorldEpoch is not null && _sourceWorldEpoch != world) || selection <= _sourceSelectionHighWater) return false;
        _sourceWorldEpoch = world; _sourceSelectionHighWater = selection; return true;
    }
    private void BeginSourceWorldMap(PlayerLoadMap load)
    {
        if (!EnableSourceWorld) return;
        if (!SourceWorldAccepted || SourceWorldConfiguration is null) throw new InvalidDataException("source_world_unnegotiated_map");
        ObserveSourceMap(Jianxia2.Shared.SourceWorld.SourceMovementDiagnosticKind.MapBegin, load.InstanceGuid.MapId);
        var facade = InstanceId; long connection = ConnectionGeneration, authentication = AuthenticationGeneration, epoch = ScopeEpoch;
        SourceWorldRoster = new(SourceWorldConfiguration, load.InstanceGuid,
            () => SourceWorldAccepted && WorldOwnerCurrent && InstanceId == facade && ConnectionGeneration == connection &&
                  AuthenticationGeneration == authentication && ScopeEpoch == epoch && Phase is not (MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected or MobileBootstrapPhase.Leaving),
            AcceptSourceEpoch);
    }
    private void RetireSourceWorldMap() { ObserveSourceMap(Jianxia2.Shared.SourceWorld.SourceMovementDiagnosticKind.MapRetired, SourceWorldRoster?.Instance.MapId ?? 0); _sourceRetiredDrainBytes = 0; _sourceRosterStartedAt = null; SourceWorldRoster?.Retire(); SourceWorldRoster = null; }
    private void TickSourceWorldRoster()
    { if (_sourceRosterStartedAt is { } start && _milliseconds() - start >= 120_000) Fail("source_world_roster_timeout"); }
    private bool TryReceiveSourceWorldControl(LegacyPacket packet)
    {
        if (!SourceNpcRoster.IsControl(packet.Opcode)) return false;
        // Leave/Logout retires ownership synchronously, but a finite old roster
        // prefix may already be on this TCP stream. Drain, never deserialize or
        // commit it. The pending leave deadline still bounds elapsed time.
        if (EnableSourceWorld && Phase == MobileBootstrapPhase.Leaving)
        {
            if (packet.Payload.Length is < 1 or > SourceWorldWire.MaximumFramePayloadBytes) throw new InvalidDataException("source_world_retired_frame_budget");
            _sourceRetiredDrainBytes = checked(_sourceRetiredDrainBytes + packet.Payload.Length);
            if (_sourceRetiredDrainBytes > SourceWorldWire.MaximumRosterPayloadBytes) throw new InvalidDataException("source_world_retired_budget");
            return true;
        }
        if (!EnableSourceWorld || !SourceWorldAccepted || !WorldOwnerCurrent || Phase != MobileBootstrapPhase.InMap ||
            EnteredMap is null || SourceWorldRoster is not { } roster || roster.Instance != EnteredMap.InstanceGuid ||
            !_objects.TryGetValue(HeroGuid, out var hero) || hero.Body is not HeroCreateBody)
            throw new InvalidDataException("source_world_control_scope");
        if (roster.Receive(new MobilePacket(packet.Opcode, packet.Payload)))
        {
            // Check all generations before publishing even an empty scope. A
            // later re-entry may retain a generation, never regress or replace
            // a live UID within this immutable map roster.
            foreach (var row in roster.Entries)
                if (_sourceGenerationHighWater.TryGetValue(row.Instance.RuntimeUid, out var old) && row.Instance.Generation < old)
                { roster.Retire(); throw new InvalidDataException("source_world_generation_replay"); }
            foreach (var row in roster.Entries) _sourceGenerationHighWater[row.Instance.RuntimeUid] = row.Instance.Generation;
            OrdinaryScope?.Retire();
            OrdinaryScope = new(HeroGuid, roster.Instance, roster.Count, OrdinaryAdmissionPolicy.SourceNpcDisplayV1, sourceRoster: roster);
            _sourceRosterStartedAt = null;
        }
        return true;
    }
    private void ValidateSourceWorldImmutablePacket(MobilePacket packet)
    {
        if (!EnableSourceWorld || packet.Opcode is 82 or 83 || packet.Opcode is not (69 or 63 or 64 or 84 or 85 or 86 or 87 or 171 or 172 or 215 or 216 or 217 or 218 or 219 or 220 or 221)) return;
        var guid = new PacketReader(packet.Payload).Guid();
        if (guid.TypeId == 10) throw new InvalidDataException("source_world_display_only_update");
    }
}
