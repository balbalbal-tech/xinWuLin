using System.Collections.ObjectModel;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.Client.Networking.OrdinaryObjects;

// This catalog is independent from the legacy dynamic roster catalog. Local
// templates never authorize a runtime UID; only an atomic current roster does.
public sealed class SourceFixedClientConfiguration
{
    private readonly SourceFixedWireTemplate[] templates;
    private readonly SourceVisualBinding[] visuals;
    public SourceFixedIdentity Identity { get; }
    public SourceVisualCatalog VisualCatalog { get; }
    public IReadOnlyList<SourceFixedWireTemplate> Templates { get; }
    public SourceFixedClientConfiguration(SourceFixedPublicContract contract, SourceVisualCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(contract); ArgumentNullException.ThrowIfNull(catalog);
        SourceFixedWire.ValidatePublicContract(contract);
        if (contract.Identity.VisualCatalogSha256 != catalog.ConfigurationSha256) throw Bad("catalog_identity");
        Identity = contract.Identity; VisualCatalog = catalog;
        templates = (SourceFixedWireTemplate[])contract.Templates.Clone();
        // Distinct pinned GS sources may explicitly reuse the same verified NEW visual.
        // Deduplicate source identity, never the shared client descriptor.
        var sources = new HashSet<SourceVisualIdentity>();
        visuals = templates.Select(template => {
            var matches = catalog.Bindings.Where(binding =>
                binding.Source.Identity.SourceTemplateLookupHash == template.NativeTemplateLookupHash &&
                binding.Client.DescriptorId == template.VisualDescriptorId &&
                binding.Client.PrototypeId == template.PrototypeId && binding.Client.ModelId == template.ModelId &&
                binding.Client.PresentationKind == SourceVisualPresentationKind.FixedIdleOnly).ToArray();
            if (matches.Length != 1 || !sources.Add(matches[0].Source.Identity)) throw Bad("visual_binding");
            return matches[0];
        }).ToArray();
        // The pinned catalog may also contain blocked or other-map descriptors.
        // Only this contract's validated template subset enters visuals and can
        // admit a map/ordinal; unused catalog bindings authorize no runtime UID.
        Templates = Array.AsReadOnly(templates);
    }
    internal bool HasVisualForMap(InstGuid instance) => visuals.Any(value => value.Client.MobileMapId == instance.MapId);
    internal SourceVisualBinding VisualForMap(int ordinal, InstGuid instance)
    {
        if (ordinal < 0 || ordinal >= visuals.Length || visuals[ordinal].Client.MobileMapId != instance.MapId) throw Bad("visual_map");
        return visuals[ordinal];
    }
    internal bool Matches(SourceFixedWireTemplate[] value) => value is not null && templates.SequenceEqual(value);
    internal static InvalidDataException Bad(string reason) => new("source_fixed_client_" + reason);
}

public sealed class SourceFixedPresentation : ISourceNpcPresentation
{
    internal SourceFixedPresentation(SourceFixedRoster owner, SourceFixedWireTemplate template, SourceFixedWireInstance instance, SourceVisualBinding visual)
    { Owner = owner; Template = template; Instance = instance; Visual = visual; }
    public SourceFixedRoster Owner { get; }
    public SourceFixedWireTemplate Template { get; }
    public SourceFixedWireInstance Instance { get; }
    public SourceVisualBinding Visual { get; }
    public ObjGuid Guid => ObjGuid.Create(Instance.RuntimeUid, 10);
    public bool Current => Owner.Current(this);
    public InstGuid OwnerInstance => Owner.Instance;
    public string OriginKind => SourceFixedWire.FixedOriginKind;
}

public sealed class SourceFixedRoster
{
    private readonly SourceFixedClientConfiguration configuration;
    private readonly Func<bool> ownerCurrent;
    private readonly Func<string, long, bool> acceptEpoch;
    private SourceFixedRosterBegin? begin;
    private readonly List<SourceFixedWireInstance> pending = [];
    private readonly HashSet<uint> removed = [];
    private IReadOnlyDictionary<ObjGuid, SourceFixedPresentation> committed = new ReadOnlyDictionary<ObjGuid, SourceFixedPresentation>(new Dictionary<ObjGuid, SourceFixedPresentation>());
    private int chunks;
    private long bytes;
    public InstGuid Instance { get; }
    public bool Active { get; private set; } = true;
    public bool OwnerCurrent => Active && ownerCurrent();
    public bool IsCommitted { get; private set; }
    public int Count => Active && IsCommitted ? committed.Count : 0;
    public string? WorldEpoch => begin?.WorldEpoch;
    public long? SelectionEpoch => begin?.SelectionEpoch;
    public IEnumerable<SourceFixedPresentation> Entries => Active && IsCommitted ? committed.Values.ToArray() : [];
    public SourceFixedRoster(SourceFixedClientConfiguration configuration, InstGuid instance, Func<bool> ownerCurrent, Func<string, long, bool> acceptEpoch)
    { this.configuration = configuration; Instance = instance; this.ownerCurrent = ownerCurrent; this.acceptEpoch = acceptEpoch; }
    public static bool IsControl(ushort opcode) => opcode is SourceFixedWire.RosterBegin or SourceFixedWire.RosterChunk or SourceFixedWire.RosterCommit;
    public bool Receive(Packet packet)
    {
        try
        {
            if (!Active || !ownerCurrent() || IsCommitted || !IsControl(packet.Opcode)) throw Bad("scope");
            if (packet.Payload.Length is < 1 or > SourceFixedWire.MaximumFramePayloadBytes ||
                (bytes = checked(bytes + packet.Payload.Length)) > SourceFixedWire.MaximumRosterPayloadBytes) throw Bad("budget");
            switch (packet.Opcode)
            {
                case SourceFixedWire.RosterBegin:
                    if (begin is not null) throw Bad("duplicate_begin");
                    var incoming = SourceFixedWire.Decode<SourceFixedRosterBegin>(packet.Payload);
                    SourceFixedWire.ValidateBegin(incoming, configuration.Identity, Instance.Raw);
                    if (!configuration.Matches(incoming.Templates) || !acceptEpoch(incoming.WorldEpoch, incoming.SelectionEpoch)) throw Bad("template_or_epoch");
                    if (incoming.InstanceCount != 0 && !configuration.HasVisualForMap(Instance)) throw Bad("source_map");
                    begin = incoming with { Templates = (SourceFixedWireTemplate[])incoming.Templates.Clone() };
                    return false;
                case SourceFixedWire.RosterChunk:
                    if (begin is null) throw Bad("chunk_before_begin");
                    var chunk = SourceFixedWire.Decode<SourceFixedRosterChunk>(packet.Payload);
                    SourceFixedWire.ValidateChunk(chunk, begin, chunks);
                    foreach (var row in chunk.Instances)
                    {
                        _ = configuration.VisualForMap(row.TemplateOrdinal, Instance);
                        // Current native factory publishes stationary direction zero only.
                        if (row.NativeDirection64 != 0) throw Bad("direction");
                        pending.Add(row);
                    }
                    chunks++; return false;
                case SourceFixedWire.RosterCommit:
                    if (begin is null) throw Bad("commit_before_begin");
                    var commit = SourceFixedWire.Decode<SourceFixedRosterCommit>(packet.Payload);
                    SourceFixedWire.ValidateCommit(commit, begin, chunks, pending, bytes);
                    if (!ownerCurrent()) throw Bad("owner_retired");
                    var result = new Dictionary<ObjGuid, SourceFixedPresentation>();
                    foreach (var row in pending)
                    {
                        var visual = configuration.VisualForMap(row.TemplateOrdinal, Instance);
                        var item = new SourceFixedPresentation(this, begin.Templates[row.TemplateOrdinal], row, visual);
                        result.Add(item.Guid, item);
                    }
                    committed = new ReadOnlyDictionary<ObjGuid, SourceFixedPresentation>(result);
                    pending.Clear(); IsCommitted = true; return true;
                default: throw Bad("opcode");
            }
        }
        catch { Retire(); throw; }
    }
    public SourceFixedPresentation? Find(ObjGuid guid) => Active && IsCommitted && ownerCurrent() && !removed.Contains(guid.Uid) ? committed.GetValueOrDefault(guid) : null;
    public bool Current(SourceFixedPresentation value) => ReferenceEquals(value.Owner, this) && ReferenceEquals(Find(value.Guid), value);
    public void Remove(ObjGuid guid) { if (Find(guid) is null) throw Bad("remove_unknown"); removed.Add(guid.Uid); }
    public void Retire() { Active = false; IsCommitted = false; pending.Clear(); removed.Clear(); committed = new ReadOnlyDictionary<ObjGuid, SourceFixedPresentation>(new Dictionary<ObjGuid, SourceFixedPresentation>()); }
    private static InvalidDataException Bad(string reason) => SourceFixedClientConfiguration.Bad(reason);
}
