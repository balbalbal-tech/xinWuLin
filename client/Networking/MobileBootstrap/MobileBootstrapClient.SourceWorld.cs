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
    public SourceFixedClientConfiguration? SourceFixedConfiguration { get; }
    public bool EnableSourceFixed => SourceFixedConfiguration is not null;
    public bool SourceFixedAccepted { get; private set; }
    public SourceFixedRoster? SourceFixedRoster { get; private set; }
    private string? _fixedWorldEpoch;
    private long _fixedSelectionHighWater = -1;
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
            AuthRequest auth when (auth.SourceWorld is null || auth.SourceWorld == SourceWorldConfiguration?.Identity) && (auth.SourceFixed is null || auth.SourceFixed == SourceFixedConfiguration?.Identity) => auth with { SourceWorld = SourceWorldConfiguration?.Identity, SourceFixed = SourceFixedConfiguration?.Identity, SourceOwnerMotionVersion = RequestedSourceOwnerMotionVersion },
            ResumeRequest resume when (resume.SourceWorld is null || resume.SourceWorld == SourceWorldConfiguration?.Identity) && (resume.SourceFixed is null || resume.SourceFixed == SourceFixedConfiguration?.Identity) => resume with { SourceWorld = SourceWorldConfiguration?.Identity, SourceFixed = SourceFixedConfiguration?.Identity, SourceOwnerMotionVersion = RequestedSourceOwnerMotionVersion },
            _ => throw new InvalidDataException("source_world_auth_request")
        };
    }
    private void ValidateSourceWorldAuthentication(AuthResult result)
    {
        if (result.SourceFixedAccepted != SourceFixedConfiguration?.Identity) throw new InvalidDataException("source_fixed_not_accepted");
        if (result.SourceFixedAccepted is { } fixedIdentity) SourceFixedWire.ValidateIdentity(fixedIdentity);
        if (result.SourceWorldAccepted != SourceWorldConfiguration?.Identity) throw new InvalidDataException("source_world_not_accepted");
        if (result.SourceWorldAccepted is { } identity) SourceWorldWire.ValidateIdentity(identity);
        if(result.SourceOwnerMotionVersionAccepted is not (0 or 1 or 2)||result.SourceOwnerMotionVersionAccepted>0&&result.SourceOwnerMotionVersionAccepted!=RequestedSourceOwnerMotionVersion)
            throw new InvalidDataException("owner_motion_unrequested_version");
        _sourceOwnerMotionAccepted=result.SourceOwnerMotionVersionAccepted>0;
        _sourceOwnerMotionAcceptedVersion=result.SourceOwnerMotionVersionAccepted;
    }
    private void ResetSourceWorldAuthentication()
    { SourceFixedAccepted = false; _fixedWorldEpoch = null; _fixedSelectionHighWater = -1; _sourceOwnerMotionAccepted=false; _sourceOwnerMotionAcceptedVersion=0; SourceWorldAccepted = false; _sourceWorldEpoch = null; _sourceSelectionHighWater = -1; _sourceGenerationHighWater.Clear(); }
    private bool AcceptSourceEpoch(string world, long selection)
    {
        if ((_sourceWorldEpoch is not null && _sourceWorldEpoch != world) || selection <= _sourceSelectionHighWater) return false;
        _sourceWorldEpoch = world; _sourceSelectionHighWater = selection; return true;
    }
    private bool AcceptFixedEpoch(string world, long selection)
    {
        if ((_fixedWorldEpoch is not null && _fixedWorldEpoch != world) || selection <= _fixedSelectionHighWater) return false;
        _fixedWorldEpoch = world; _fixedSelectionHighWater = selection; return true;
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
        if (EnableSourceFixed)
        {
            if (!SourceFixedAccepted || SourceFixedConfiguration is null) throw new InvalidDataException("source_fixed_unnegotiated_map");
            SourceFixedRoster = new(SourceFixedConfiguration, load.InstanceGuid,
                () => SourceFixedAccepted && SourceWorldAccepted && WorldOwnerCurrent && InstanceId == facade && ConnectionGeneration == connection &&
                      AuthenticationGeneration == authentication && ScopeEpoch == epoch && Phase is not (MobileBootstrapPhase.Failed or MobileBootstrapPhase.Disconnected or MobileBootstrapPhase.Leaving),
                AcceptFixedEpoch);
        }
    }
    private void RetireSourceWorldMap() { RetireFixedShopPreview(); RetireFixedTextPreview(); ObserveSourceMap(Jianxia2.Shared.SourceWorld.SourceMovementDiagnosticKind.MapRetired, SourceWorldRoster?.Instance.MapId ?? 0); _sourceRetiredDrainBytes = 0; _sourceRosterStartedAt = null; SourceWorldRoster?.Retire(); SourceWorldRoster = null; SourceFixedRoster?.Retire(); SourceFixedRoster = null; }
    private void TickSourceWorldRoster()
    { if (_sourceRosterStartedAt is { } start && _milliseconds() - start >= 120_000) Fail("source_world_roster_timeout"); }
    private bool TryReceiveSourceWorldControl(LegacyPacket packet)
    {
        bool isFixed = Jianxia2.Client.Networking.OrdinaryObjects.SourceFixedRoster.IsControl(packet.Opcode);
        if (!isFixed && !SourceNpcRoster.IsControl(packet.Opcode)) return false;
        if (isFixed && !EnableSourceFixed) throw new InvalidDataException("source_fixed_unnegotiated_control");
        if (EnableSourceWorld && Phase == MobileBootstrapPhase.Leaving)
        {
            if (packet.Payload.Length is < 1 or > SourceWorldWire.MaximumFramePayloadBytes) throw new InvalidDataException("source_world_retired_frame_budget");
            _sourceRetiredDrainBytes = checked(_sourceRetiredDrainBytes + packet.Payload.Length);
            int budget = SourceWorldWire.MaximumRosterPayloadBytes + (EnableSourceFixed ? SourceFixedWire.MaximumRosterPayloadBytes : 0);
            if (_sourceRetiredDrainBytes > budget) throw new InvalidDataException("source_world_retired_budget");
            return true;
        }
        if (!EnableSourceWorld || !SourceWorldAccepted || isFixed && !SourceFixedAccepted || !WorldOwnerCurrent || Phase != MobileBootstrapPhase.InMap ||
            EnteredMap is null || SourceWorldRoster is not { } roster || roster.Instance != EnteredMap.InstanceGuid ||
            !_objects.TryGetValue(HeroGuid, out var hero) || hero.Body is not HeroCreateBody)
            throw new InvalidDataException("source_world_control_scope");
        try
        {
            bool committed;
            if (isFixed)
            {
                if (SourceFixedRoster is not { } fixedRoster || fixedRoster.Instance != roster.Instance) throw new InvalidDataException("source_fixed_control_scope");
                committed = fixedRoster.Receive(new MobilePacket(packet.Opcode, packet.Payload));
            }
            else committed = roster.Receive(new MobilePacket(packet.Opcode, packet.Payload));
            if (committed) TryCommitCombinedSourceScope();
        }
        catch
        {
            SourceWorldRoster?.Retire(); SourceFixedRoster?.Retire(); OrdinaryScope?.Retire(); throw;
        }
        return true;
    }
    private void TryCommitCombinedSourceScope()
    {
        if (SourceWorldRoster is not { OwnerCurrent: true, IsCommitted: true } roster) return;
        var fixedRoster = SourceFixedRoster;
        if (EnableSourceFixed && fixedRoster is not { OwnerCurrent: true, IsCommitted: true }) return;
        if (fixedRoster is not null && (fixedRoster.Instance != roster.Instance || fixedRoster.WorldEpoch != roster.WorldEpoch || fixedRoster.SelectionEpoch != roster.SelectionEpoch))
            throw new InvalidDataException("source_roster_barrier_scope");
        var generations = roster.Entries.Select(row => (row.Instance.RuntimeUid, row.Instance.Generation)).ToList();
        if (fixedRoster is not null) generations.AddRange(fixedRoster.Entries.Select(row => (row.Instance.RuntimeUid, row.Instance.Generation)));
        if (generations.Count > SourceWorldWire.MaximumInstances || generations.Select(row => row.RuntimeUid).Distinct().Count() != generations.Count)
            throw new InvalidDataException("source_roster_combined_budget_or_uid");
        foreach (var row in generations)
            if (_sourceGenerationHighWater.TryGetValue(row.RuntimeUid, out var old) && row.Generation < old)
                throw new InvalidDataException("source_world_generation_replay");
        // Both immutable current rosters are complete before a single actor scope exists.
        // An already committed scope cannot be replaced by a second independent commit.
        if (OrdinaryScope is not null) throw new InvalidDataException("source_roster_scope_already_committed");
        OrdinaryScope = new(HeroGuid, roster.Instance, generations.Count, OrdinaryAdmissionPolicy.SourceNpcDisplayV1, sourceRoster: roster, fixedRoster: fixedRoster);
        foreach (var row in generations) _sourceGenerationHighWater[row.RuntimeUid] = row.Generation;
        _sourceRosterStartedAt = null;
        InitializeFixedShopPreview(); InitializeFixedTextPreview();
    }
    private void ValidateSourceWorldImmutablePacket(MobilePacket packet)
    {
        if (!EnableSourceWorld || packet.Opcode is 82 or 83 || packet.Opcode is not (69 or 63 or 64 or 84 or 85 or 86 or 87 or 171 or 172 or 215 or 216 or 217 or 218 or 219 or 220 or 221)) return;
        var guid = new PacketReader(packet.Payload).Guid();
        if (guid.TypeId == 10) throw new InvalidDataException("source_world_display_only_update");
    }
}
