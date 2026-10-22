using Jianxia2.Shared.SourceWorld.FixedNpcs;

namespace Jianxia2.Candidates.FixedNpcDisplay;

/// <summary>Explicit NEW renderer-space values, never recovered native coordinates or direction.</summary>
public sealed record NewFixedNpcPlacement(string PolicyId, string Rationale,
    double X, double Y, double Z, double HeadingDegrees, double ModelScale);
public sealed record FixedNpcVisualMapping(string OriginIdentitySha256, string SourceTemplateIdentitySha256,
    string DescriptorId, string PolicyId, string Rationale, NewFixedNpcPlacement? Placement);
public sealed record FixedNpcDisplayConfiguration(IReadOnlyList<FixedNpcVisualMapping> Mappings);

// The lost real visual evidence is not substituted with test data. There is intentionally
// no RealReady state in this recovered slice. A later reviewed real-evidence factory is required.
public enum FixedNpcDisplayStatus { Blocked, SyntheticValidationComplete }
public enum FixedNpcDisplayEvidenceKind { Unavailable, SyntheticOnly }

public sealed class FixedNpcDisplayInstance
{
    public SourceFixedNpcSeed Source { get; }
    public string SourceTemplateKey => Source.Template.SourceTemplateKey;
    public string InstanceDisplayName => Source.InstanceDisplayName;
    public int SourceKind => Source.Template.SourceKind;
    public ushort InitialLevelWordAssignment => Source.Template.Initialization.InitialLevelWordAssignment;
    public int InitialBaseHpAssignment => Source.Template.Initialization.InitialBaseHpAssignment;
    public int InitialMaxHpSetterInput => Source.Template.Initialization.InitialMaxHpSetterInput;
    public int InitialCurrentHpSetterInput => Source.Template.Initialization.InitialCurrentHpSetterInput;
    public string FutureVitalsKnowledge => Source.Template.Initialization.FutureStateKnowledge;
    public int NativeX => Source.NativeX;
    public int NativeY => Source.NativeY;
    public int? NativeDirection => Source.NativeDirection;
    public string NativeDirectionKnowledge => Source.NativeDirectionKnowledge;
    public string RequestedScript => Source.RequestedScript;
    public string ScriptRegistryKnowledge => Source.ScriptRegistryKnowledge;
    public FixedNpcVisualMapping? ExplicitNewMapping { get; }
    public FixedNpcVisualEvidence? DiagnosticVisual { get; }
    public FixedNpcDisplayEvidenceKind EvidenceKind { get; }
    public IReadOnlyList<string> Blockers { get; }
    public FixedNpcDisplayStatus Status => Blockers.Count == 0 && EvidenceKind == FixedNpcDisplayEvidenceKind.SyntheticOnly
        ? FixedNpcDisplayStatus.SyntheticValidationComplete : FixedNpcDisplayStatus.Blocked;
    public SourceFixedNpcCapabilities Capabilities => Source.Capabilities;
    public bool RealDisplayEvidenceComplete => false;
    public bool RuntimeAdmissionAllowed => false;
    public uint? RuntimeUid => null;
    public string? SelectedClientEntry => null;
    internal FixedNpcDisplayInstance(SourceFixedNpcSeed source, FixedNpcVisualMapping? mapping,
        FixedNpcVisualEvidence? visual, FixedNpcDisplayEvidenceKind kind, IEnumerable<string> blockers)
    {
        Source = source; ExplicitNewMapping = mapping; DiagnosticVisual = visual; EvidenceKind = kind;
        Blockers = Array.AsReadOnly(blockers.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray());
    }
}

public sealed class FixedNpcDisplayPlan
{
    public string ContractVersion => "NEW-fixed-npc-display-recovery-v1";
    public string Scope => "OFFLINE_VALIDATION_ONLY_NO_REAL_VISUAL_EVIDENCE_OR_RUNTIME_ADMISSION";
    public SourceFixedNpcPlan Source { get; }
    public IReadOnlyList<SourceFixedNpcTemplateSeed> Templates => Source.Templates;
    public IReadOnlyList<FixedNpcDisplayInstance> Instances { get; }
    public FixedNpcDisplayEvidenceKind EvidenceKind { get; }
    public string EvidenceProfile { get; }
    public string EvidenceIdentitySha256 { get; }
    public string IdentitySha256 { get; }
    public int BlockedCount => Instances.Count(x => x.Status == FixedNpcDisplayStatus.Blocked);
    public int SyntheticValidationCompleteCount => Instances.Count(x => x.Status == FixedNpcDisplayStatus.SyntheticValidationComplete);
    public int RealDisplayReadyCount => 0;
    public bool RuntimeAdmissionAllowed => false;
    public SourceFixedNpcCapabilities Capabilities => Source.Capabilities;
    public string? SelectedClientEntry => null;
    public string HistoricalForeignKeyKnowledge => "Unknown; explicit NEW mappings are not historical GS-to-client joins";
    public string RealEvidenceBlocker => "Prior city resource evidence was not in the restored checkpoint. Actual byte-pinned bodies, required attachments and binding evidence must be recovered or re-audited.";
    public string RuntimeGate => "No runtime UID, authenticated world roster, loaded model/skin/animation/socket/grounding validation or live actor integration exists in this slice";
    internal FixedNpcDisplayPlan(SourceFixedNpcPlan source, FixedNpcDisplayEvidenceCatalog evidence, FixedNpcDisplayInstance[] instances, string identity)
    {
        Source = source; EvidenceKind = evidence.Kind; EvidenceProfile = evidence.Profile; EvidenceIdentitySha256 = evidence.IdentitySha256;
        Instances = Array.AsReadOnly(instances); IdentitySha256 = identity;
    }
}

public sealed record FixedNpcResourcePin(string Path, string GitBlob, int? ByteCount);

public sealed class FixedNpcAttachmentEvidence
{
    public uint ModelId { get; }
    public string Side { get; }
    public string? Socket { get; }
    public string? TransformEvidence { get; }
    public string? BindingEvidenceSha256 { get; }
    public IReadOnlyList<FixedNpcResourcePin> Files { get; }
    public bool HasCompleteBinding => FixedNpcDisplayPlanner.ValidText(Socket, 160) && FixedNpcDisplayPlanner.ValidText(TransformEvidence, 2048)
        && FixedNpcDisplayBytes.IsHash(BindingEvidenceSha256, 64) && Files.Count > 0;
    internal FixedNpcAttachmentEvidence(uint modelId, string side, string? socket = null,
        string? transformEvidence = null, string? bindingEvidenceSha256 = null, FixedNpcResourcePin[]? files = null)
    {
        FixedNpcEvidenceBounds.Text(Side = side, 16);
        FixedNpcEvidenceBounds.OptionalText(socket, 160); FixedNpcEvidenceBounds.OptionalText(transformEvidence, 2048);
        FixedNpcEvidenceBounds.OptionalText(bindingEvidenceSha256, 64);
        FixedNpcEvidenceBounds.Pins(files ?? []);
        ModelId = modelId; Socket = socket; TransformEvidence = transformEvidence; BindingEvidenceSha256 = bindingEvidenceSha256;
        Files = Array.AsReadOnly((files ?? []).ToArray());
    }
}

public sealed class FixedNpcVisualEvidence
{
    public string DescriptorId { get; }
    public uint PrototypeId { get; }
    public uint ModelId { get; }
    public string ResourceName { get; }
    public string Scene { get; }
    public int MeshCount { get; }
    public int MaterialCount { get; }
    public int SkinCount { get; }
    public IReadOnlyList<FixedNpcResourcePin> BodyFiles { get; }
    public IReadOnlyList<string> Animations { get; }
    public IReadOnlyList<FixedNpcAttachmentEvidence> RequiredAttachments { get; }
    public bool BodyEvidenceComplete { get; }
    public bool RequiredAttachmentListKnown { get; }
    // No public constructor: arbitrary caller objects/hashes cannot impersonate reviewed evidence.
    internal FixedNpcVisualEvidence(string descriptorId, uint prototypeId, uint modelId, string resourceName,
        string scene, int meshes, int materials, int skins, FixedNpcResourcePin[] files, string[] animations,
        FixedNpcAttachmentEvidence[] attachments, bool bodyEvidenceComplete = true, bool attachmentListKnown = true)
    {
        FixedNpcEvidenceBounds.Text(descriptorId, 160); FixedNpcEvidenceBounds.Text(resourceName, 160); FixedNpcEvidenceBounds.Text(scene, 263);
        FixedNpcEvidenceBounds.Pins(files);
        if (animations is null || animations.Length > 32 || attachments is null || attachments.Length > 2 || attachments.Any(x => x is null))
            throw FixedNpcDisplayPlanner.Bad("evidence_nested_collection_budget");
        foreach (var animation in animations) FixedNpcEvidenceBounds.Text(animation, 160);
        DescriptorId = descriptorId; PrototypeId = prototypeId; ModelId = modelId; ResourceName = resourceName;
        Scene = scene; MeshCount = meshes; MaterialCount = materials; SkinCount = skins;
        BodyFiles = Array.AsReadOnly(files.ToArray()); Animations = Array.AsReadOnly(animations.ToArray());
        RequiredAttachments = Array.AsReadOnly(attachments.ToArray()); BodyEvidenceComplete = bodyEvidenceComplete; RequiredAttachmentListKnown = attachmentListKnown;
    }
}

internal static class FixedNpcEvidenceBounds
{
    internal static void Text(string? value, int maximum)
    { if (value is null || value.Length > maximum) throw FixedNpcDisplayPlanner.Bad("evidence_text_budget"); }
    internal static void OptionalText(string? value, int maximum)
    { if (value is not null && value.Length > maximum) throw FixedNpcDisplayPlanner.Bad("evidence_text_budget"); }
    internal static void Pins(FixedNpcResourcePin[]? values)
    {
        if (values is null || values.Length > 32 || values.Any(x => x is null)) throw FixedNpcDisplayPlanner.Bad("evidence_pin_budget");
        foreach (var value in values) { Text(value.Path, 263); Text(value.GitBlob, 40); }
        if (values.Select(x => x.Path).Distinct(StringComparer.Ordinal).Count() != values.Length)
            throw FixedNpcDisplayPlanner.Bad("duplicate_evidence_pin");
    }
}

public sealed class FixedNpcDisplayEvidenceCatalog
{
    public FixedNpcDisplayEvidenceKind Kind { get; }
    public string Profile { get; }
    public string IdentitySha256 { get; }
    public IReadOnlyList<FixedNpcVisualEvidence> Descriptors { get; }
    public static FixedNpcDisplayEvidenceCatalog UnavailableAfterReset() => new();
    private FixedNpcDisplayEvidenceCatalog()
    {
        Kind = FixedNpcDisplayEvidenceKind.Unavailable; Profile = "real-visual-evidence-unavailable-after-reset";
        IdentitySha256 = FixedNpcDisplayBytes.Sha(System.Text.Encoding.UTF8.GetBytes(Profile));
        Descriptors = Array.AsReadOnly(Array.Empty<FixedNpcVisualEvidence>());
    }
    // Internal tests only. The distinct kind travels into every output; cannot yield real-ready.
    internal FixedNpcDisplayEvidenceCatalog(FixedNpcVisualEvidence[] syntheticDescriptors)
    {
        if (syntheticDescriptors.Length is < 1 or > FixedNpcDisplayPlanner.MaximumDescriptors ||
            syntheticDescriptors.Any(x => x is null) || syntheticDescriptors.Select(x => x.DescriptorId).Distinct(StringComparer.Ordinal).Count() != syntheticDescriptors.Length)
            throw FixedNpcDisplayPlanner.Bad("synthetic_evidence_descriptors");
        Kind = FixedNpcDisplayEvidenceKind.SyntheticOnly; Profile = "SYNTHETIC_TEST_ONLY_NOT_RECOVERED_REAL_EVIDENCE";
        Descriptors = Array.AsReadOnly(syntheticDescriptors.ToArray());
        IdentitySha256 = FixedNpcDisplayBytes.Sha(System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(Descriptors.OrderBy(x => x.DescriptorId, StringComparer.Ordinal)));
    }
}
