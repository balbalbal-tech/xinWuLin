using System.Globalization;
using System.Text;
using Jianxia2.Shared.SourceVisuals;

namespace Jianxia2.Shared.SourceWorld;

/// <summary>Fixed-record source facts. Empty numeric source cells stay unknown, never engine defaults.</summary>
public sealed class SourceFixedTemplate
{
    private readonly SourceVisualCatalog catalog;
    public SourceSpawnMapIdentity Map { get; }
    public SourceSpawnFileDigest Table { get; }
    public int PhysicalLine { get; }
    public string RowSha256 { get; }
    public string Key { get; }
    public uint LookupHash { get; }
    public IReadOnlyList<string> Cells { get; }
    public int? SourceKind { get; }
    public int? SourceLevel { get; }
    public int? SourceHp { get; }
    public SourceVisualBinding? Visual { get; }
    public SourceFixedPlaceholderPolicy? PresentationFallbackPolicy { get; }
    public SourceVisualClientDescriptor? PresentationDescriptor=>Visual?.Client??PresentationFallbackPolicy?.Descriptor;
    public string? VisualBindingKind=>!catalog.IsFixedOriginsV3?null:Visual is not null?"OriginMapped":PresentationFallbackPolicy is not null?"UnmappedClientPlaceholder":null;
    public string? MappedVisualIdentitySha256=>Visual?.FixedScope?.IdentitySha256;
    public bool UsesPresentationContractV2=>catalog.IsFixedOriginsV3;
    public string VisualCatalogSha256 { get; }
    public string IdentitySha256 { get; }
    private SourceFixedTemplate(SourceSpawnMapIdentity map,SourceSpawnFileDigest table,int line,string row,
        uint keyHash,string[] cells,SourceVisualCatalog visuals,SourceVisualBinding? scopedBinding=null)
    {
        catalog=visuals;Map=map;Table=table;PhysicalLine=line;RowSha256=row;Key=cells[0];LookupHash=keyHash;
        Cells=Array.AsReadOnly(cells);SourceKind=Optional(cells,2);SourceLevel=Optional(cells,40);SourceHp=Optional(cells,5);
        visuals.TryResolve(new(map.SourceGsMapId,Key,keyHash,map.RevisionSha1,table.Sha256,row),out var visual);
        if(scopedBinding is not null)visual=scopedBinding;
        if(visual is not null && visual.Source.TemplatePhysicalLine!=line)throw Bad("visual_line");
        if(visuals.IsFixedOriginsV3)
        {
            var verified=visuals.RequireFixedSource(new(map.SourceGsMapId,Key,keyHash,map.RevisionSha1,table.Sha256,row));
            if(verified.TemplatePhysicalLine!=line||verified.NpcResType!=cells[10])throw Bad("fixed_source_evidence");
            if(visual is null&&visuals.FixedPlaceholderPolicy is {} fallback)
            {
                _=visuals.FixedPlaceholderTemplateIdentity(verified.Identity,map.IdentitySha256);
                PresentationFallbackPolicy=fallback;
            }
        }
        Visual=visual;VisualCatalogSha256=visuals.ConfigurationSha256;
        IdentitySha256=scopedBinding is not null?visuals.FixedOriginTemplateIdentity(scopedBinding,map.IdentitySha256):
            PresentationFallbackPolicy is not null?visuals.FixedPlaceholderTemplateIdentity(new(map.SourceGsMapId,Key,keyHash,map.RevisionSha1,table.Sha256,row),map.IdentitySha256):SourceSpawnIdentity.Digest(w=>{w.Write("source-fixed-template-v1");w.Write(map.IdentitySha256);
            w.Write(table.VirtualPath);w.Write(table.Sha256);w.Write(line);w.Write(row);w.Write(Key);w.Write(keyHash);
            w.Write(VisualCatalogSha256);w.Write(visual?.Client.DescriptorId??"");});
    }
    public static SourceFixedTemplate Create(SourceSpawnMapIdentity map,SourceSpawnFileDigest table,int physicalLine,
        string rowSha256,uint keyHash,IEnumerable<string> cells,SourceVisualCatalog visuals)
    {
        ArgumentNullException.ThrowIfNull(map);ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(cells);ArgumentNullException.ThrowIfNull(visuals);map.RequireFile(table);
        var copy=cells.Take(55).ToArray();
        if(copy.Length!=54||copy.Any(c=>c is null||c.IndexOfAny(['\t','\r','\n','\0'])>=0)||
            string.IsNullOrWhiteSpace(copy[0])||physicalLine<2||keyHash==0)throw Bad("row");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        rowSha256=SourceSpawnIdentity.Hex(rowSha256,64,"fixed_row_sha");
        if(SourceSpawnIdentity.Sha(gbk.GetBytes(string.Join('\t',copy)))!=rowSha256)throw Bad("row_hash");
        if(visuals.Pins.SourceRevisionSha1!=map.RevisionSha1||visuals.Pins.TemplateTableSha256!=table.Sha256||
            "\\"+visuals.Pins.TemplateTablePath.Replace('/','\\')!=table.VirtualPath)throw Bad("source_pin");
        return new(map,table,physicalLine,rowSha256,keyHash,copy,visuals);
    }
    internal void RequireRecordPresentation(SourceTypedFixedPlan plan)
    {
        if(!ReferenceEquals(plan.Template,this))throw Bad("presentation_template_owner");
        if(catalog.IsFixedOriginsV3&&Visual is null&&
            catalog.IsExplicitlyMappedOrigin(Map.IdentitySha256,plan.OriginIdentitySha256))
            throw Bad("configured_origin_requires_binding");
    }
    internal SourceFixedTemplate BindFixedOrigin(SourceTypedFixedPlan original,SourceVisualBinding binding)
    {
        if(!ReferenceEquals(original.Template,this)||!catalog.IsFixedOriginsV3||binding.FixedScope is null||
            !binding.FixedScope.Contains(Map.IdentitySha256,original.Region.VirtualPath,original.Region.Sha256,original.RecordIndex,
                original.RecordOffset,original.RecordSha256,original.OriginIdentitySha256)||!catalog.TryResolveFixedOrigin(new(Map.SourceGsMapId,Key,LookupHash,
                Map.RevisionSha1,Table.Sha256,RowSha256),Map.IdentitySha256,original.OriginIdentitySha256,out var selected)||
            !ReferenceEquals(selected,binding))throw Bad("origin_visual_binding");
        return new(Map,Table,PhysicalLine,RowSha256,LookupHash,Cells.ToArray(),catalog,binding);
    }
    private static int? Optional(string[] cells,int column)
    {
        string raw=cells[column-1];if(raw.Length==0)return null;
        if(!int.TryParse(raw,NumberStyles.Integer,CultureInfo.InvariantCulture,out int value))throw Bad("numeric_column_"+column);
        return value;
    }
    private static SourceSpawnDescriptorException Bad(string code)=>new("source_fixed_template_"+code);
}

/// <summary>Explicit noncombat initialization. Legacy scalars are NEW; the opt-in profile binds only HP/level from a validated source row. No full native initialization is claimed.</summary>
public sealed class NewFixedNoncombatPolicy
{
    public const string Profile="NEW-fixed-noncombat-display-v1";
    public const string SourceScalarsProfile=SourceFixedWire.SourceScalarInitializationProfile;
    public const string SourceDefaultsProfile=SourceFixedWire.SourceDefaultInitializationProfile;
    // NEW safety budget only: kind0 positive HP/level display, never original combat/AI initialization.
    public const string Kind0PositiveProfile=SourceFixedWire.Kind0PositiveInitializationProfile;
    public bool UsesSourceDefaults=>SelectedProfile==SourceDefaultsProfile;
    public string? HpSourceRule { get; }
    public string? LevelSourceRule { get; }
    public string SelectedProfile { get; }
    public bool UsesSourceScalars=>SelectedProfile is SourceScalarsProfile or SourceDefaultsProfile or Kind0PositiveProfile;
    public string? ResolvedTemplateIdentitySha256 { get; }
    public int InternalLevel { get; }
    public int InternalHp { get; }
    public int InternalKind=>0;
    public int InternalHpRecoveryGate=>0;
    public IReadOnlyList<int> AcceptedSourceKinds { get; }
    public string Reason { get; }
    public string IdentitySha256 { get; }
    public NewFixedNoncombatPolicy(string profile,int internalLevel,int internalHp,IEnumerable<int> acceptedSourceKinds,string reason)
        :this(profile,internalLevel,internalHp,acceptedSourceKinds,reason,null) { }
    private NewFixedNoncombatPolicy(string profile,int internalLevel,int internalHp,IEnumerable<int> acceptedSourceKinds,string reason,string? resolvedTemplate,string? hpRule=null,string? levelRule=null)
    {
        ArgumentNullException.ThrowIfNull(acceptedSourceKinds);
        var kinds=acceptedSourceKinds.Take(257).ToArray();
        bool source=profile is SourceScalarsProfile or SourceDefaultsProfile or Kind0PositiveProfile;
        bool defaults=profile==SourceDefaultsProfile;
        bool scalarDomain=source&&resolvedTemplate is null ? internalLevel==0&&internalHp==0 :
            internalLevel>=(defaults?0:1)&&internalLevel<=ushort.MaxValue&&internalHp is >=1 and <=1_000_000;
        if(profile is not (Profile or SourceScalarsProfile or SourceDefaultsProfile or Kind0PositiveProfile)||!scalarDomain||
            (profile==Kind0PositiveProfile&&(kinds.Length!=1||kinds[0]!=0))||
            kinds.Length is <1 or >256||kinds.Any(k=>k is <0 or >255)||kinds.Distinct().Count()!=kinds.Length||
            string.IsNullOrWhiteSpace(reason)||reason.Length>1024)throw new SourceSpawnDescriptorException("fixed_noncombat_policy");
        Array.Sort(kinds);SelectedProfile=profile;ResolvedTemplateIdentitySha256=resolvedTemplate;
        HpSourceRule=hpRule;LevelSourceRule=levelRule;
        InternalLevel=internalLevel;InternalHp=internalHp;AcceptedSourceKinds=Array.AsReadOnly(kinds);Reason=reason;
        IdentitySha256=SourceSpawnIdentity.Digest(w=>{w.Write(profile);w.Write(internalLevel);w.Write(internalHp);
            w.Write(InternalKind);w.Write(InternalHpRecoveryGate);w.Write(kinds.Length);foreach(int k in kinds)w.Write(k);w.Write(reason);
            if(source){w.Write(defaults?"source-default-hp-level-no-wrap-v1":"source-hp-level-positive-no-wrap-v1");w.Write(resolvedTemplate??"UNRESOLVED");}
            if(defaults){w.Write(hpRule??"");w.Write(levelRule??"");}});
    }
    /// <summary>Only an admitted, validated template resolves the source-mode zero markers.
    /// The positive profile still rejects empty/nonpositive scalars. Only the distinct defaults profile
    /// admits proven empty-loader0 and nonpositive-HP1 rules, with nonwrapping WORD levels including zero.</summary>
    internal NewFixedNoncombatPolicy Resolve(SourceFixedTemplate template)
    {
        ArgumentNullException.ThrowIfNull(template);
        if(!UsesSourceScalars)return this;
        if(UsesSourceDefaults)
        {
            // Source reader already distinguishes exact empty cells (null) from malformed numbers (rejected).
            int level=template.SourceLevel??0,hpRaw=template.SourceHp??0;
            if(template.SourceKind is not (3 or 6)||level is <0 or >ushort.MaxValue||hpRaw>1_000_000)
                throw new SourceSpawnDescriptorException("fixed_preallocation_source_default_domain");
            int hp=hpRaw<=0?1:hpRaw;
            string hpRule=SourceFixedWire.HpDefaultRule(template.SourceHp),levelRule=SourceFixedWire.LevelDefaultRule(template.SourceLevel);
            if(ResolvedTemplateIdentitySha256 is not null)
            {
                if(ResolvedTemplateIdentitySha256!=template.IdentitySha256||InternalLevel!=level||InternalHp!=hp||HpSourceRule!=hpRule||LevelSourceRule!=levelRule)
                    throw new SourceSpawnDescriptorException("fixed_preallocation_source_default_template");
                return this;
            }
            return new(SelectedProfile,level,hp,AcceptedSourceKinds,Reason,template.IdentitySha256,hpRule,levelRule);
        }
        if((SelectedProfile==Kind0PositiveProfile?template.SourceKind!=0:template.SourceKind is not (3 or 6))||template.SourceLevel is not (>=1 and <=ushort.MaxValue)||
            template.SourceHp is not (>=1 and <=1_000_000))
            throw new SourceSpawnDescriptorException("fixed_preallocation_source_scalar_domain");
        if(ResolvedTemplateIdentitySha256 is not null)
        {
            if(ResolvedTemplateIdentitySha256!=template.IdentitySha256||InternalLevel!=template.SourceLevel||InternalHp!=template.SourceHp)
                throw new SourceSpawnDescriptorException("fixed_preallocation_source_scalar_template");
            return this;
        }
        return new(SelectedProfile,template.SourceLevel.Value,template.SourceHp.Value,AcceptedSourceKinds,Reason,template.IdentitySha256);
    }
    public void RequireResolvedFor(SourceFixedTemplate template)
    {
        if(UsesSourceScalars&&(ResolvedTemplateIdentitySha256 is null||!ReferenceEquals(Resolve(template),this)))
            throw new SourceSpawnDescriptorException("fixed_preallocation_source_scalar_unresolved");
    }
}
