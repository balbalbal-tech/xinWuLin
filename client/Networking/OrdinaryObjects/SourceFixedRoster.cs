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
    private readonly SourceVisualBinding?[] visuals;
    private readonly SourceVisualClientDescriptor[] descriptors;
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
        var scopeIdentities = new HashSet<string>(StringComparer.Ordinal);
        if ((Identity.Version == SourceFixedWire.PresentationVersion) != catalog.IsFixedOriginsV3) throw Bad("presentation_version");
        descriptors = new SourceVisualClientDescriptor[templates.Length];
        visuals = templates.Select((template,index) => {
            if (template.VisualBindingKind == "UnmappedClientPlaceholder")
            {
                var policy = catalog.FixedPlaceholderPolicy ?? throw Bad("placeholder_policy");
                var descriptor = policy.Descriptor;
                if (Identity.Version != SourceFixedWire.PresentationVersion || policy.SourceInventorySha256 != Identity.SourceInventorySha256 ||
                    template.MappedVisualIdentitySha256 is not null || template.FallbackPolicySha256 != policy.IdentitySha256 ||
                    descriptor.DescriptorId != template.VisualDescriptorId || descriptor.PrototypeId != template.PrototypeId ||
                    descriptor.ModelId != template.ModelId || descriptor.PresentationKind != SourceVisualPresentationKind.FixedIdleOnly)
                    throw Bad("placeholder_identity");
                var sourceMatches = catalog.FixedSourceEvidence.Where(source =>
                    source.Identity.SourceTemplateLookupHash == template.NativeTemplateLookupHash &&
                    source.Identity.SourceGsMapId == policy.SourceGsMapId &&
                    catalog.FixedPlaceholderTemplateIdentity(source.Identity,Identity.SourceInventorySha256) == template.FixedTemplateIdentitySha256).ToArray();
                if (sourceMatches.Length != 1 || !scopeIdentities.Add(template.FixedTemplateIdentitySha256)) throw Bad("placeholder_source");
                descriptors[index] = descriptor;
                return (SourceVisualBinding?)null;
            }
            if (Identity.Version == SourceFixedWire.PresentationVersion && template.VisualBindingKind != "OriginMapped" ||
                Identity.Version == SourceFixedWire.Version && template.VisualBindingKind is not null) throw Bad("binding_kind");
            var matches = catalog.Bindings.Where(binding =>
                binding.Source.Identity.SourceTemplateLookupHash == template.NativeTemplateLookupHash &&
                binding.Client.DescriptorId == template.VisualDescriptorId &&
                binding.Client.PrototypeId == template.PrototypeId && binding.Client.ModelId == template.ModelId &&
                binding.Client.PresentationKind == SourceVisualPresentationKind.FixedIdleOnly &&
                (!catalog.IsFixedOriginsV3 || catalog.FixedOriginTemplateIdentity(binding,Identity.SourceInventorySha256)==template.FixedTemplateIdentitySha256)).ToArray();
            if (matches.Length != 1 || (catalog.IsFixedOriginsV3 ? !scopeIdentities.Add(matches[0].FixedScope!.IdentitySha256) :
                !sources.Add(matches[0].Source.Identity))) throw Bad("visual_binding");
            if (catalog.IsFixedOriginsV3 && (template.MappedVisualIdentitySha256 != matches[0].FixedScope!.IdentitySha256 ||
                template.FallbackPolicySha256 is not null)) throw Bad("mapped_scope_identity");
            descriptors[index] = matches[0].Client;
            return matches[0];
        }).ToArray();
        // The pinned catalog may also contain blocked or other-map descriptors.
        // Only this contract's validated template subset enters visuals and can
        // admit a map/ordinal; unused catalog bindings authorize no runtime UID.
        Templates = Array.AsReadOnly(templates);
    }
    internal bool HasVisualForMap(InstGuid instance) => descriptors.Any(value => value.MobileMapId == instance.MapId);
    internal SourceVisualClientDescriptor DescriptorForMap(int ordinal, InstGuid instance)
    {
        if (ordinal < 0 || ordinal >= descriptors.Length || descriptors[ordinal].MobileMapId != instance.MapId) throw Bad("visual_map");
        return descriptors[ordinal];
    }
    // Legacy mapped-binding callers must not receive a fabricated placeholder binding.
    internal SourceVisualBinding VisualForMap(int ordinal, InstGuid instance)
    {
        _ = DescriptorForMap(ordinal, instance);
        return visuals[ordinal] ?? throw Bad("placeholder_has_no_source_binding");
    }
    internal SourceVisualBinding? BindingForOrdinal(int ordinal) =>
        ordinal >= 0 && ordinal < visuals.Length ? visuals[ordinal] : throw Bad("visual_ordinal");
    internal void RequireOrigin(SourceFixedWireInstance row)
    {
        if(!VisualCatalog.IsFixedOriginsV3)return;
        if(row.TemplateOrdinal<0||row.TemplateOrdinal>=visuals.Length)throw Bad("visual_origin_scope");
        if(templates[row.TemplateOrdinal].VisualBindingKind=="UnmappedClientPlaceholder")
        {
            // A configured mapping may never be downgraded to an empty mapping.
            if(visuals[row.TemplateOrdinal] is not null ||
                VisualCatalog.IsExplicitlyMappedOrigin(Identity.SourceInventorySha256,row.OriginIdentitySha256))
                throw Bad("placeholder_mapped_origin");
            return;
        }
        if(visuals[row.TemplateOrdinal]?.FixedScope is not {} scope||
            !scope.Contains(Identity.SourceInventorySha256,row.RegionVirtualPath,row.RegionSha256,row.RecordIndex,row.RecordOffset,
                row.RecordSha256,row.OriginIdentitySha256))throw Bad("visual_origin_scope");
    }
    internal bool Matches(SourceFixedWireTemplate[] value) => value is not null && templates.SequenceEqual(value);
    internal static InvalidDataException Bad(string reason) => new("source_fixed_client_" + reason);
}

public sealed class SourceFixedPresentation : ISourceNpcPresentation
{
    internal SourceFixedPresentation(SourceFixedRoster owner, SourceFixedWireTemplate template, SourceFixedWireInstance instance, SourceVisualBinding? visual, SourceVisualClientDescriptor descriptor)
    { Owner = owner; Template = template; Instance = instance; Visual = visual; PresentationDescriptor = descriptor; }
    public SourceFixedRoster Owner { get; }
    public SourceFixedWireTemplate Template { get; }
    public SourceFixedWireInstance Instance { get; }
    public SourceVisualBinding? Visual { get; }
    public SourceVisualClientDescriptor PresentationDescriptor { get; }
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
                        _ = configuration.DescriptorForMap(row.TemplateOrdinal, Instance);
                        configuration.RequireOrigin(row);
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
                        var visual = configuration.DescriptorForMap(row.TemplateOrdinal, Instance);
                        configuration.RequireOrigin(row);
                        var item = new SourceFixedPresentation(this, begin.Templates[row.TemplateOrdinal], row, configuration.BindingForOrdinal(row.TemplateOrdinal), visual);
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
