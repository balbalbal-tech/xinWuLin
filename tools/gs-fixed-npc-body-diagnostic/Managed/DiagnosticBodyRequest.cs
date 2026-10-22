using Jianxia2.Candidates.FixedNpcDisplay;
namespace Jianxia2.Diagnostics.FixedNpcBody;

// A diagnostic rendering request is not an authenticated world/roster entry.
// The immutable reviewed source record is retained. There is no UID allocator.
public sealed class DiagnosticBodyRequest
{
    public FixedNpcDisplayInstance SourceRecord { get; }
    public FixedNpcVisualEvidence Visual { get; }
    public NewFixedNpcPlacement Placement { get; }
    public string SourcePlanIdentity { get; }
    public string DisplayPlanIdentity { get; }
    public string Scope => "NEW-isolated-selected-body-diagnostic-not-world-NPC";
    public bool RuntimeAdmissionAllowed => false;
    public uint? RuntimeUid => null;
    private DiagnosticBodyRequest(FixedNpcDisplayPlan plan, FixedNpcDisplayInstance selected)
    { SourceRecord = selected; Visual = selected.DiagnosticVisual!; Placement = selected.ExplicitNewMapping!.Placement!;
      SourcePlanIdentity = plan.Source.IdentitySha256; DisplayPlanIdentity = plan.IdentitySha256; }
    public static DiagnosticBodyRequest Create(FixedNpcDisplayPlan plan, string originIdentity)
    {
        ArgumentNullException.ThrowIfNull(plan);
        if (originIdentity is not { Length: 64 } || originIdentity.Any(c => !(c is >= '0' and <= '9' or >= 'a' and <= 'f')))
            throw Bad("origin_identity");
        var selected = plan.Instances.SingleOrDefault(x => x.Source.OriginIdentitySha256 == originIdentity);
        if (plan.EvidenceKind != FixedNpcDisplayEvidenceKind.VerifiedSelectedBodyOnly || plan.RuntimeAdmissionAllowed ||
            plan.RealDisplayReadyCount != 0 || selected is null || selected.Status != FixedNpcDisplayStatus.RealSelectedBodyValidated ||
            selected.RuntimeAdmissionAllowed || selected.RuntimeUid is not null || selected.SelectedClientEntry is not null)
            throw Bad("not_verified_selected_body");
        if (selected.SourceKind != 6 || selected.InitialLevelWordAssignment != 0 || selected.InitialBaseHpAssignment != 1 ||
            selected.InitialMaxHpSetterInput != 1 || selected.InitialCurrentHpSetterInput != 1 || selected.NativeDirection is not null ||
            selected.OriginalWorldDbReverified || selected.FullPrefabAnimationCollectionComplete || selected.HistoricalAttachmentCompletenessKnown ||
            selected.Capabilities.Runtime || selected.Capabilities.Display || selected.Capabilities.ScriptExecution)
            throw Bad("source_semantics");
        if (selected.DiagnosticVisual is not { } visual || selected.ExplicitNewMapping?.Placement is null ||
            visual.RequiredAttachments.Count != 0 || visual.BodyFiles.Count != 3 || !visual.Animations.SequenceEqual(new[] { "idle" }) ||
            visual.BodyFiles.Any(p => !p.Path.StartsWith("res://assets/characters/", StringComparison.Ordinal) || p.ByteCount is not > 0))
            throw Bad("unsupported_diagnostic_scope");
        return new(plan, selected);
    }
    private static InvalidDataException Bad(string reason) => new("fixed_npc_body_probe_" + reason);
}
