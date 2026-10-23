using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;
using Packet = Jianxia2.MobileWorldProtocol.Packet;

namespace Jianxia2.Client.Networking.OrdinaryObjects;

// Local public template pins do not authorize even one runtime UID. Only an
// entire authenticated, current-world committed actual roster can do that.
public sealed class SourceNpcClientConfiguration
{
    private readonly SourceNpcWireTemplate[] templates;
    private readonly SourceVisualBinding[] visuals;
    public SourceWorldIdentity Identity { get; }
    public SourceFixedIdentity? RequiredFixedIdentity { get; }
    public SourceVisualCatalog VisualCatalog { get; }
    public IReadOnlyList<SourceNpcWireTemplate> Templates { get; }
    public SourceNpcClientConfiguration(SourceWorldPublicContract contract, SourceVisualCatalog catalog) : this(contract, catalog, null) { }
    internal SourceNpcClientConfiguration(SourceWorldPublicContract contract, SourceVisualCatalog catalog, SourceFixedClientConfiguration? fixedWorldV2)
    {
        ArgumentNullException.ThrowIfNull(contract); ArgumentNullException.ThrowIfNull(catalog);
        SourceWorldWire.ValidateIdentity(contract.Identity);
        if (fixedWorldV2 is not null)
        {
            SourceFixedWire.ValidateIdentity(fixedWorldV2.Identity);
            if (fixedWorldV2.Identity.SourceInventorySha256 != contract.Identity.SourceInventorySha256)
                throw Bad("fixed_world_inventory");
            RequiredFixedIdentity = fixedWorldV2.Identity;
        }
        if (contract.Identity.VisualCatalogSha256 != catalog.ConfigurationSha256 || contract.Templates is null ||
            contract.Templates.Length > SourceWorldWire.MaximumTemplates ||
            (contract.Templates.Length == 0 && fixedWorldV2 is null))
            throw Bad("configuration");
        Identity = contract.Identity; VisualCatalog = catalog; templates = (SourceNpcWireTemplate[])contract.Templates.Clone();
        // Reuse the one frozen shared template validator, without granting a roster.
        SourceWorldWire.ValidateBegin(new(SourceWorldWire.Version, Identity, Guid.Empty.ToString("N"), 0,
            InstGuid.Create(1, 8, 1).Raw, 0, 0, new string('0', 64), templates), Identity, InstGuid.Create(1, 8, 1).Raw);
        var hashes = new HashSet<uint>(); var descriptors = new HashSet<string>(StringComparer.Ordinal);
        visuals = templates.Select(t => {
            var matches = catalog.Bindings.Where(b => b.Source.Identity.SourceTemplateLookupHash == t.NativeTemplateLookupHash &&
                b.Client.DescriptorId == t.VisualDescriptorId && b.Client.PrototypeId == t.PrototypeId && b.Client.ModelId == t.ModelId).ToArray();
            if (matches.Length != 1 || !hashes.Add(t.NativeTemplateLookupHash) || !descriptors.Add(t.VisualDescriptorId)) throw Bad("visual_binding");
            return matches[0];
        }).ToArray();
        if (templates.Length != catalog.Bindings.Count) throw Bad("template_coverage");
        Templates = Array.AsReadOnly(templates);
    }
    internal SourceVisualBinding Visual(int ordinal) => visuals[ordinal];
    // Only descriptors bound to this exact public contract, never unrelated catalog entries.
    internal bool HasVisualForMap(InstGuid instance) => visuals.Any(visual => visual.Client.MobileMapId == instance.MapId);
    internal SourceVisualBinding VisualForMap(int ordinal, InstGuid instance)
    {
        if (ordinal < 0 || ordinal >= visuals.Length) throw Bad("visual_ordinal");
        var visual = visuals[ordinal];
        if (visual.Client.MobileMapId != instance.MapId) throw Bad("visual_map");
        return visual;
    }
    internal bool Matches(SourceNpcWireTemplate[] value) => value is not null && templates.SequenceEqual(value);
    internal static InvalidDataException Bad(string reason) => new("source_npc_" + reason);
}

// Immutable identity carried through the pending and shown actor records. It
// keeps GS key/hash, Unity appearance, and actual runtime UID/generation distinct.
public sealed class SourceNpcPresentation : ISourceNpcPresentation
{
    internal SourceNpcPresentation(SourceNpcRoster owner, SourceNpcWireTemplate template, SourceNpcWireInstance instance, SourceVisualBinding visual)
    { Owner = owner; Template = template; Instance = instance; Visual = visual; }
    public SourceNpcRoster Owner { get; }
    public SourceNpcWireTemplate Template { get; }
    public SourceNpcWireInstance Instance { get; }
    public SourceVisualBinding Visual { get; }
    public ObjGuid Guid => ObjGuid.Create(Instance.RuntimeUid, 10);
    public bool Current => Owner.Current(this);
    public InstGuid OwnerInstance => Owner.Instance;
    public string OriginKind => "DynamicSpawnAttempt";
}

// Atomic bounded assembler. Invalid, duplicate, replayed, out-of-order or
// retired controls poison this one scope; no partial capability is published.
public sealed class SourceNpcRoster
{
    private readonly SourceNpcClientConfiguration configuration;
    private readonly Func<bool> ownerCurrent;
    private readonly Func<string, long, bool> acceptEpoch;
    private SourceNpcRosterBegin? begin;
    private readonly List<SourceNpcWireInstance> pending = [];
    private readonly HashSet<uint> pendingUids = [];
    private readonly HashSet<string> pendingAttempts = new(StringComparer.Ordinal);
    private readonly HashSet<uint> removed = [];
    private IReadOnlyDictionary<ObjGuid, SourceNpcPresentation> committed = new ReadOnlyDictionary<ObjGuid, SourceNpcPresentation>(new Dictionary<ObjGuid, SourceNpcPresentation>());
    private int chunks, bytes;
    public InstGuid Instance { get; }
    public object ScopeIdentity { get; } = new();
    public bool Active { get; private set; } = true;
    public bool OwnerCurrent => Active && ownerCurrent();
    public bool IsCommitted { get; private set; }
    public int Count => IsCommitted && Active ? committed.Count : 0;
    public string? WorldEpoch => begin?.WorldEpoch;
    public long? SelectionEpoch => begin?.SelectionEpoch;
    public IEnumerable<SourceNpcPresentation> Entries => Active && IsCommitted ? committed.Values.ToArray() : [];
    public SourceNpcRoster(SourceNpcClientConfiguration configuration, InstGuid instance, Func<bool> ownerCurrent, Func<string, long, bool> acceptEpoch)
    { this.configuration = configuration; Instance = instance; this.ownerCurrent = ownerCurrent; this.acceptEpoch = acceptEpoch; }
    public static bool IsControl(ushort opcode) => opcode is SourceWorldWire.RosterBegin or SourceWorldWire.RosterChunk or SourceWorldWire.RosterCommit;
    public bool Receive(Packet packet)
    {
        try
        {
            if (!Active || !ownerCurrent() || IsCommitted || !IsControl(packet.Opcode)) throw Bad("roster_scope");
            if (packet.Payload.Length is < 1 or > SourceWorldWire.MaximumFramePayloadBytes ||
                (bytes = checked(bytes + packet.Payload.Length)) > SourceWorldWire.MaximumRosterPayloadBytes) throw Bad("roster_budget");
            switch (packet.Opcode)
            {
                case SourceWorldWire.RosterBegin:
                    if (begin is not null) throw Bad("duplicate_begin");
                    var incoming = Decode<SourceNpcRosterBegin>(packet.Payload);
                    SourceWorldWire.ValidateBegin(incoming, configuration.Identity, Instance.Raw);
                    if (!configuration.Matches(incoming.Templates) || !acceptEpoch(incoming.WorldEpoch, incoming.SelectionEpoch)) throw Bad("template_or_epoch");
                    // No client position-to-native reconstruction, and no local plan
                    // count is used here. InstanceCount is the server actual count.
                    if (incoming.InstanceCount != 0 && !configuration.HasVisualForMap(Instance)) throw Bad("source_map");
                    begin = incoming with { Templates = (SourceNpcWireTemplate[])incoming.Templates.Clone() };
                    return false;
                case SourceWorldWire.RosterChunk:
                    if (begin is null) throw Bad("chunk_before_begin");
                    var chunk = Decode<SourceNpcRosterChunk>(packet.Payload);
                    SourceWorldWire.ValidateChunk(chunk, begin, chunks);
                    foreach (var row in chunk.Instances)
                    {
                        _ = configuration.VisualForMap(row.TemplateOrdinal, Instance);
                        // First display policy fixes native direction0. Never treat
                        // native0 as +X or derive a GS identity from displayed floats.
                        if (row.NativeDirection64 != 0 || !pendingUids.Add(row.RuntimeUid) || !pendingAttempts.Add(row.AttemptIdentitySha256)) throw Bad("duplicate_or_direction");
                        pending.Add(row);
                    }
                    chunks++; return false;
                case SourceWorldWire.RosterCommit:
                    if (begin is null) throw Bad("commit_before_begin");
                    var commit = Decode<SourceNpcRosterCommit>(packet.Payload);
                    SourceWorldWire.ValidateCommit(commit, begin, chunks, pending);
                    if (!ownerCurrent()) throw Bad("commit_owner_retired");
                    var result = new Dictionary<ObjGuid, SourceNpcPresentation>();
                    foreach (var row in pending)
                    {
                        var visual = configuration.VisualForMap(row.TemplateOrdinal, Instance);
                        var item = new SourceNpcPresentation(this, begin.Templates[row.TemplateOrdinal], row, visual);
                        result.Add(item.Guid, item);
                    }
                    committed = new ReadOnlyDictionary<ObjGuid, SourceNpcPresentation>(result);
                    pending.Clear(); pendingUids.Clear(); pendingAttempts.Clear(); IsCommitted = true; return true;
                default: throw Bad("control_opcode");
            }
        }
        catch { Retire(); throw; }
    }
    public SourceNpcPresentation? Find(ObjGuid guid) => Active && IsCommitted && ownerCurrent() && !removed.Contains(guid.Uid) ? committed.GetValueOrDefault(guid) : null;
    public bool Current(SourceNpcPresentation value) => ReferenceEquals(value.Owner, this) && ReferenceEquals(Find(value.Guid), value);
    public void Remove(ObjGuid guid) { if (Find(guid) is null) throw Bad("remove_unknown"); removed.Add(guid.Uid); }
    public void Retire() { Active = false; IsCommitted = false; pending.Clear(); pendingUids.Clear(); pendingAttempts.Clear(); removed.Clear(); committed = new ReadOnlyDictionary<ObjGuid, SourceNpcPresentation>(new Dictionary<ObjGuid, SourceNpcPresentation>()); }

    // Exact v1 shape and raw byte budget before deserializing. Reject duplicate,
    // missing and unknown members, not only the last duplicate value.
    public static T Decode<T>(byte[] payload)
    {
        if (payload.Length is < 1 or > SourceWorldWire.MaximumFramePayloadBytes) throw Bad("frame_budget");
        using var document = JsonDocument.Parse(payload, new JsonDocumentOptions { MaxDepth = 16 });
        Unique(document.RootElement);
        var options = new JsonSerializerOptions(WireJson.Options) { PropertyNameCaseInsensitive = false, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, NumberHandling = JsonNumberHandling.Strict, MaxDepth = 16 };
        try
        {
            var result = JsonSerializer.Deserialize<T>(payload, options) ?? throw Bad("null_json");
            using var canonical = JsonDocument.Parse(JsonSerializer.SerializeToUtf8Bytes(result, options));
            SameShape(document.RootElement, canonical.RootElement);
            return result;
        }
        catch (Exception error) when (error is ArgumentException or OverflowException or FormatException)
        { throw new InvalidDataException("source_npc_json_value", error); }
    }
    private static void Unique(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object) { var seen = new HashSet<string>(StringComparer.Ordinal); foreach (var p in value.EnumerateObject()) { if (!seen.Add(p.Name)) throw Bad("duplicate_member"); Unique(p.Value); } }
        else if (value.ValueKind == JsonValueKind.Array) foreach (var v in value.EnumerateArray()) Unique(v);
        else if (value.ValueKind == JsonValueKind.Number && (!value.TryGetDouble(out double number) || !double.IsFinite(number))) throw Bad("nonfinite_json_number");
    }
    private static void SameShape(JsonElement input, JsonElement canonical)
    {
        if (input.ValueKind == JsonValueKind.Object && canonical.ValueKind == JsonValueKind.Object)
        { if (input.EnumerateObject().Count() != canonical.EnumerateObject().Count()) throw Bad("missing_member"); foreach (var p in canonical.EnumerateObject()) { if (!input.TryGetProperty(p.Name, out var value)) throw Bad("missing_member"); SameShape(value, p.Value); } }
        else if (input.ValueKind == JsonValueKind.Array && canonical.ValueKind == JsonValueKind.Array)
        { if (input.GetArrayLength() != canonical.GetArrayLength()) throw Bad("array_shape"); for (int i = 0; i < input.GetArrayLength(); i++) SameShape(input[i], canonical[i]); }
    }
    private static InvalidDataException Bad(string reason) => SourceNpcClientConfiguration.Bad(reason);
}
