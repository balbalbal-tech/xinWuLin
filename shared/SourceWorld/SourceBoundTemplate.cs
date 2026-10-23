using System.Globalization;
using System.Text;
using Jianxia2.Shared.SourceVisuals;

namespace Jianxia2.Shared.SourceWorld;

public enum SourceFieldKnowledge { BoundSource, ObservedRaw, NewPolicy, Unknown }
public sealed record SourceRawTemplateField(int Column, string Header, string RawValue, SourceFieldKnowledge Knowledge);
public sealed record SourceBoundInteger(int Value, int Column, string RawValue, bool UsedSourceDefault,
    string Conversion, string Evidence)
{
    public SourceFieldKnowledge Knowledge => SourceFieldKnowledge.BoundSource;
}
public sealed record SourcePolicyField(string Name, string Value, string Explanation)
{
    public SourceFieldKnowledge Knowledge => SourceFieldKnowledge.NewPolicy;
}

/// <summary>Planning eligibility only, never an authority to allocate, publish, attack or activate.</summary>
public sealed class SourceWorldCapabilities
{
    internal SourceWorldCapabilities(bool eligible) { StationaryDisplayPlan = eligible; Display = eligible; }
    public bool StationaryDisplayPlan { get; }
    public bool Display { get; }
    public bool BasicDamage => false;
    public bool SkillDamage => false;
    public bool AI => false;
    public bool Drops => false;
    public bool Respawn => false;
}

/// <summary>
/// Immutable narrow source binding, independent of Unity prototype/model IDs. Raw 54-column evidence is retained.
/// A future explicit profile must separately validate actual roots and all admission phases. This is not that profile.
/// </summary>
public sealed class SourceBoundTemplate
{
    public const string ContractVersion = "source-bound-stationary-template-v1";
    public SourceSpawnMapIdentity Map { get; }
    public string SourceTemplateKey { get; }
    public uint SourceTemplateLookupHash { get; }
    public SourceSpawnFileDigest TemplateTable { get; }
    public int TemplatePhysicalLine { get; }
    public string TemplateRowSha256 { get; }
    public IReadOnlyList<SourceRawTemplateField> RawFields { get; }
    public SourceBoundInteger KindBinding { get; }
    public SourceBoundInteger InitialLevelBinding { get; }
    public SourceBoundInteger InitialHpBinding { get; }
    public SourceBoundInteger HpRecoveryGateBinding { get; }
    public SourceBoundInteger RespawnFramesBinding { get; }
    public int SourceKind => KindBinding.Value;
    public ushort NativeTemplateInitialLevel => checked((ushort)InitialLevelBinding.Value);
    public int InitialHp => InitialHpBinding.Value;
    public int HpRecoveryGate => HpRecoveryGateBinding.Value;
    public int SourceRespawnFrames => RespawnFramesBinding.Value;
    public SourceVisualBinding? VisualBinding { get; }
    public string VisualCatalogIdentitySha256 { get; }
    public SourceVisualClientDescriptor? PresentationDescriptor {get;}
    public string? VisualBindingKind {get;}
    public string? MappedVisualIdentitySha256 {get;}
    public string? FallbackPolicySha256 {get;}
    public SourceWorldCapabilities Capabilities { get; }
    public IReadOnlyList<string> UnsupportedReasons { get; }
    public IReadOnlyList<SourcePolicyField> NewPolicyFields { get; }
    public string SourceIdentitySha256 { get; }
    public string IdentitySha256 { get; }
    public bool Activatable => false;

    private SourceBoundTemplate(SourceSpawnMapIdentity map, SourceSpawnFileDigest table, int line, string rowSha,
        uint keyHash, string[] headers, string[] cells, SourceVisualCatalog visuals)
    {
        Map = map; TemplateTable = table; TemplatePhysicalLine = line; TemplateRowSha256 = rowSha;
        SourceTemplateKey = cells[0]; SourceTemplateLookupHash = keyHash;
        KindBinding = Bind(cells, 2, 0, byte.MaxValue, "checked source BYTE to native DWORD", "5f710c/5f711c;5ad57d/5ad588: col2 -> template+44 -> NPC+15c");
        InitialLevelBinding = Bind(cells, 40, 1, ushort.MaxValue, "checked source int32 to native WORD; no INI Level arithmetic", "5f789e;5ad5e7/5ad5f0: col40 -> template+5c -> NPC+d6");
        var hp = Bind(cells, 5, int.MinValue, int.MaxValue, "source positive int32; nonpositive source constructor fallback1", "5ad727/5ad77f;5ad74e/5ad774: template+48 -> base/max/current HP");
        InitialHpBinding = hp.Value > 0 ? hp : hp with { Value = 1, UsedSourceDefault = true };
        HpRecoveryGateBinding = Bind(cells, 46, int.MinValue, int.MaxValue, "empty source cell defaults1; zero/nonzero gate, not display identity", "5f7a53..5f7a68;5ad592/5ad59c;5b0789/5b0791", 1);
        RespawnFramesBinding = Bind(cells, 10, 0, int.MaxValue, "source int32 metadata only; Respawn capability disabled", "5f7301/5f7310;5adb1b/5adb22: col10 -> template+54 -> NPC+18c0");
        int[] bound = [1, 2, 5, 10, 40, 46];
        RawFields = Array.AsReadOnly(cells.Select((raw, i) => new SourceRawTemplateField(i + 1, headers[i], raw,
            bound.Contains(i + 1) ? SourceFieldKnowledge.BoundSource : raw.Length == 0 ? SourceFieldKnowledge.Unknown : SourceFieldKnowledge.ObservedRaw)).ToArray());
        var identity = new SourceVisualIdentity(map.SourceGsMapId, SourceTemplateKey, keyHash, map.RevisionSha1, table.Sha256, rowSha);
        visuals.TryResolve(identity, out var visual);
        if (visual is not null && visual.Source.TemplatePhysicalLine != line) throw Bad("visual_line_mismatch");
        VisualBinding = visual; VisualCatalogIdentitySha256 = visuals.ConfigurationSha256;
        PresentationDescriptor=visual?.Client;
        if(visuals.IsDynamicPresentationV2)
        {
            var verified=visuals.RequireDynamicSource(identity);visuals.RequireDynamicInventory(identity,map.IdentitySha256);
            if(verified.TemplatePhysicalLine!=line||verified.NpcResType!=cells[10])throw Bad("dynamic_source_evidence");
            VisualBindingKind=visual is null?"UnmappedClientPlaceholder":"SourceMapped";
            if(visual is null){PresentationDescriptor=visuals.DynamicPlaceholderPolicy!.Descriptor;FallbackPolicySha256=visuals.DynamicPlaceholderPolicy.IdentitySha256;}
            else MappedVisualIdentitySha256=visuals.DynamicMappedIdentity(identity,map.IdentitySha256);
        }
        var reasons = new List<string>();
        if (SourceKind != 0) reasons.Add("unsupported_stationary_source_kind");
        if (InitialHp > 1_000_000) reasons.Add("unsupported_new_stationary_hp_bound");
        if (PresentationDescriptor is null) reasons.Add("missing_visual_binding");
        UnsupportedReasons = Array.AsReadOnly(reasons.ToArray());
        Capabilities = new(reasons.Count == 0);
        NewPolicyFields = Array.AsReadOnly(new[] {
            new SourcePolicyField("Capabilities", "stationary-display-plan-only", "No gameplay, original selection, root or world activation is granted."),
            new SourcePolicyField("VisualBinding", visual?.Client.DescriptorId ?? "unsupported", "Explicit NEW bridge; historical cross-engine foreign key remains UNKNOWN.") });
        SourceIdentitySha256 = SourceSpawnIdentity.Digest(w => {
            w.Write("source-template-identity-v1"); w.Write(map.IdentitySha256); w.Write(table.VirtualPath); w.Write(table.Sha256);
            w.Write(line); w.Write(rowSha); w.Write(SourceTemplateKey); w.Write(keyHash);
        });
        IdentitySha256 = SourceSpawnIdentity.Digest(w => {
            w.Write(ContractVersion); w.Write(SourceIdentitySha256); w.Write(VisualCatalogIdentitySha256);
            w.Write(visual?.Client.DescriptorId ?? ""); w.Write(SourceKind); w.Write(NativeTemplateInitialLevel);
            w.Write(InitialHp); w.Write(HpRecoveryGate); w.Write(SourceRespawnFrames);
            if(VisualBindingKind is not null){w.Write("NEW-source-template-presentation-v2");w.Write(VisualBindingKind);
                w.Write(MappedVisualIdentitySha256??"");w.Write(FallbackPolicySha256??"");}
        });
    }

    /// <summary>
    /// Requires a byte-validated catalog row and matching map/table pins. Revision labels alone do not authenticate repositories.
    /// Raw-row SHA is independently recomputed from all 54 canonical GBK cells; no fields are silently dropped.
    /// </summary>
    public static SourceBoundTemplate Create(SourceSpawnMapIdentity map, SourceSpawnFileDigest table, int physicalLine,
        string rowSha256, uint sourceTemplateLookupHash, IEnumerable<string> headers, IEnumerable<string> cells, SourceVisualCatalog visuals)
    {
        ArgumentNullException.ThrowIfNull(map); ArgumentNullException.ThrowIfNull(table); ArgumentNullException.ThrowIfNull(visuals);
        ArgumentNullException.ThrowIfNull(headers); ArgumentNullException.ThrowIfNull(cells); map.RequireFile(table);
        if(visuals.IsFixedOriginsV3)throw Bad("fixed_catalog_in_dynamic_template");
        var hs = headers.Take(55).ToArray(); var cs = cells.Take(55).ToArray();
        if (hs.Length != 54 || cs.Length != 54 || hs.Any(x => x is null) || cs.Any(x => x is null || x.Contains('\t') || x.Contains('\r') || x.Contains('\n') || x.Contains('\0')))
            throw Bad("raw_54_columns");
        if (physicalLine < 2 || sourceTemplateLookupHash == 0 || string.IsNullOrWhiteSpace(cs[0])) throw Bad("source_identity");
        rowSha256 = SourceSpawnIdentity.Hex(rowSha256, 64, "source_template_row_sha256");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        if (SourceSpawnIdentity.Sha(gbk.GetBytes(string.Join('\t', cs))) != rowSha256) throw Bad("raw_row_hash");
        if (visuals.Pins.SourceRevisionSha1 != map.RevisionSha1 || visuals.Pins.TemplateTableSha256 != table.Sha256 || ("\\" + visuals.Pins.TemplateTablePath.Replace('/', '\\')) != table.VirtualPath)
            throw Bad("visual_source_pin");
        return new(map, table, physicalLine, rowSha256, sourceTemplateLookupHash, hs, cs, visuals);
    }
    private static SourceBoundInteger Bind(string[] cells, int column, int min, int max, string conversion, string evidence, int? emptyDefault = null)
    {
        string raw = cells[column - 1]; bool useDefault = raw.Length == 0 && emptyDefault.HasValue;
        int value = useDefault ? emptyDefault!.Value : int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed) ? parsed : throw Bad("unknown_mandatory_column_" + column);
        if (value < min || value > max) throw Bad("mandatory_column_range_" + column);
        return new(value, column, raw, useDefault, conversion, evidence);
    }
    private static SourceSpawnDescriptorException Bad(string code) => new("source_bound_template_" + code);
}
