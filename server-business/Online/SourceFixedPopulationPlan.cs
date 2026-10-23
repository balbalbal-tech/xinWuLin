using System.Text;
using System.Text.Json.Serialization;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

public sealed record SourceFixedInitializationConfiguration(string Profile,int InternalLevel,int InternalHp,int[] AcceptedSourceKinds,string Reason);
public sealed record SourceFixedPopulationConfiguration(int Version,int MaximumRecords,string ExpectedPlanSha256,
    string VisualCatalogPath,string VisualEvidencePath,string VisualEvidenceSha256,SourceFixedInitializationConfiguration? Initialization,
    [property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? MembershipProfile=null);
public sealed record SourceFixedPopulationEntry(string RegionPath,int RecordIndex,string SourceTemplateKey,
    SourceTypedFixedPlan? Plan,SourceFixedAdmission? Preallocation,string Blocker)
{
    public string? DisplayName=>Plan?.DisplayName;
    public bool ReadyForAllocation=>Preallocation is not null;
}

/// <summary>Actual launch-config consumption, but not allocation, membership or wire publication.</summary>
public sealed class SourceFixedPopulationPlan
{
    public const string SharedStationaryMembershipProfile="NEW-fixed-shared-stationary-v1";
    public string? MembershipProfile {get;}
    public IReadOnlyList<SourceFixedPopulationEntry> Entries { get; }
    public IReadOnlyList<string> MissingRegions { get; }
    public string IdentitySha256 { get; }
    public string SourceInventorySha256 { get; }
    public string VisualCatalogSha256 {get;}
    public bool UsesPresentationContractV2 {get;}
    public NewFixedNoncombatPolicy? InitializationPolicy {get;}
    public string ProjectionSha256 {get;}
    public string NavigationSha256 {get;}
    public int SourceRecordCount=>Entries.Count;
    public int ReadyCount=>Entries.Count(e=>e.ReadyForAllocation);
    public int AllocatedCount=>0; // This prerequisite intentionally performs no allocation.
    private SourceFixedPopulationPlan(SourceSpawnMapIdentity map,SourceVisualCatalog visuals,NewFixedNoncombatPolicy? policy,
        SourceFixedPopulationEntry[] entries,string[] missing,string projection,string navigation,string? membershipProfile)
    {
        SourceInventorySha256=map.IdentitySha256;VisualCatalogSha256=visuals.ConfigurationSha256;UsesPresentationContractV2=visuals.IsFixedOriginsV3;
        InitializationPolicy=policy;ProjectionSha256=projection;NavigationSha256=navigation;MembershipProfile=membershipProfile;
        Entries=Array.AsReadOnly(entries);MissingRegions=Array.AsReadOnly(missing);
        IdentitySha256=SourceWorldPlanningIdentity.Digest(w=>{
            w.Write("NEW-fixed-population-preallocation-v1");w.Write(map.IdentitySha256);w.Write(visuals.ConfigurationSha256);
            w.Write(policy?.IdentitySha256??"NO_POLICY");w.Write(projection);w.Write(navigation);w.Write(entries.Length);
            foreach(var e in entries){w.Write(e.RegionPath);w.Write(e.RecordIndex);w.Write(e.SourceTemplateKey);
                w.Write(e.Plan?.IdentitySha256??"");w.Write(e.Preallocation?.IdentitySha256??"");w.Write(e.Blocker);}
            w.Write(missing.Length);foreach(string p in missing)w.Write(p);
            // Null preserves the complete legacy byte stream, not merely equivalent fields.
            if(membershipProfile is not null){w.Write("NEW-fixed-membership-profile-v1");w.Write(membershipProfile);}
        });
    }
    internal static SourceFixedPopulationPlan Compile(SourceFixedPopulationConfiguration config,New_GsSpawnCatalog catalog,
        SourceSpawnMapIdentity map,SourceVisualCatalog visuals,Recovered_GsFileSource source,
        NewSourceSpawnDisplayProjection projection,string navigation,Func<NewSourceDisplayPoint,bool> contains,int reservedFixedCapacity,string? readerCompatibilityMode=null)
    {
        return CompileCore(config,catalog,map,visuals,source,projection,navigation,contains,reservedFixedCapacity,true,readerCompatibilityMode);
    }
    internal static SourceFixedPopulationPlan CompileForContractPreparation(SourceFixedPopulationConfiguration config,New_GsSpawnCatalog catalog,
        SourceSpawnMapIdentity map,SourceVisualCatalog visuals,Recovered_GsFileSource source,
        NewSourceSpawnDisplayProjection projection,string navigation,Func<NewSourceDisplayPoint,bool> contains,int reservedFixedCapacity,string? readerCompatibilityMode=null)
        =>CompileCore(config,catalog,map,visuals,source,projection,navigation,contains,reservedFixedCapacity,false,readerCompatibilityMode);
    private static SourceFixedPopulationPlan CompileCore(SourceFixedPopulationConfiguration config,New_GsSpawnCatalog catalog,
        SourceSpawnMapIdentity map,SourceVisualCatalog visuals,Recovered_GsFileSource source,
        NewSourceSpawnDisplayProjection projection,string navigation,Func<NewSourceDisplayPoint,bool> contains,int reservedFixedCapacity,bool validateExpected,string? readerCompatibilityMode)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        if(readerCompatibilityMode is null&&catalog.ReadCompatibilityProfile is not null)
            throw new InvalidDataException("fixed_population_reader_compatibility_requires_identity");
        SourceWorldPlanner.RequireReaderCompatibility(catalog,map,readerCompatibilityMode,readerCompatibilityMode is not null);
        ArgumentNullException.ThrowIfNull(config);
        if(config.MembershipProfile is not (null or SharedStationaryMembershipProfile))
            throw new InvalidDataException("fixed_membership_profile");
        if(config.MembershipProfile is not null&&config.Initialization is null)
            throw new InvalidDataException("fixed_membership_initialization_required");
        if(config.Version!=1||config.MaximumRecords is <0 or >SourceWorldPlan.MaximumFixedRecords||
            catalog.MapId!=map.SourceGsMapId||catalog.MapStem!=map.MapStem||catalog.RevisionLabel!=map.RevisionSha1)
            throw new InvalidDataException("fixed_population_configuration");
        int count=checked(catalog.Regions.Sum(r=>r.FixedNpcs.Count));
        if(count>config.MaximumRecords||count>reservedFixedCapacity)throw new InvalidDataException("fixed_population_reserved_budget");
        var initialization=config.Initialization;
        var policy=initialization is null?null:new NewFixedNoncombatPolicy(initialization.Profile,initialization.InternalLevel,
            initialization.InternalHp,initialization.AcceptedSourceKinds,initialization.Reason);
        var proofs=map.Files.ToDictionary(f=>f.VirtualPath,StringComparer.Ordinal);
        var table=proofs["\\settings\\npcs.txt"];
        var rectangle=new SourceNativeRegionRect(catalog.RegionRect.Left,catalog.RegionRect.Top,catalog.RegionRect.Right,catalog.RegionRect.Bottom);
        var templates=new Dictionary<string,SourceFixedTemplate>(StringComparer.Ordinal);
        var consumedVisualOrigins=new HashSet<string>(StringComparer.Ordinal);
        var hashes=new Dictionary<uint,string>();var entries=new List<SourceFixedPopulationEntry>();var missing=new List<string>();
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        long validationWork=0;
        foreach(var region in catalog.Regions)
        {
            if(region.Source is null){missing.Add(region.VirtualPath);continue;}
            if(!proofs.TryGetValue(region.VirtualPath,out var proof)||!source.TryRead(gbk.GetBytes(region.VirtualPath),out var read))
                throw new InvalidDataException("fixed_population_source_disappeared");
            // The first increment uses existing single-record verified reader. Bound repeated
            // validation explicitly; a later batch can add single-pass whole-region reading.
            validationWork=checked(validationWork+proof.ByteCount*region.FixedNpcs.Count);
            if(validationWork>128L*1024*1024)throw new InvalidDataException("fixed_population_record_validation_work_budget");
            foreach(var npc in region.FixedNpcs)
            {
                var reference=npc.Template;var row=reference.UniqueRow;
                if(row is null){entries.Add(new(region.VirtualPath,npc.Index,reference.RawKey,null,null,"template_resolution:"+reference.Resolution));continue;}
                if(row.TemplateKey!=reference.RawKey||row.NativeLookupHash!=reference.RawKeyHash||
                    New_GsSpawnCatalogReader.NativeTemplateHash(row.TemplateKey)!=row.NativeLookupHash)
                    throw new InvalidDataException("fixed_population_template_key_hash");
                if(hashes.TryGetValue(row.NativeLookupHash,out var oldKey)&&oldKey!=row.TemplateKey)
                    throw new InvalidDataException("fixed_population_template_hash_collision");
                hashes[row.NativeLookupHash]=row.TemplateKey;
                if(!templates.TryGetValue(row.TemplateKey,out var template))
                {template=SourceFixedTemplate.Create(map,table,row.PhysicalLine,row.RawRowSha256,row.NativeLookupHash,row.Cells,visuals);templates.Add(row.TemplateKey,template);}
                else if(template.PhysicalLine!=row.PhysicalLine||template.RowSha256!=row.RawRowSha256)
                    throw new InvalidDataException("fixed_population_template_row_conflict");
                var plan=SourceTypedFixedPlan.Read(template,proof,read!.Bytes,npc.Index,region.X,region.Y,rectangle);
                if(plan.RecordOffset!=npc.FileOffset||plan.RecordSha256!=npc.RecordSha256||plan.DisplayName!=npc.DisplayName||plan.Native!=new SourceNativePoint(npc.X,npc.Y))
                    throw new InvalidDataException("fixed_population_original_record_mismatch");
                if(visuals.IsFixedOriginsV3&&visuals.TryResolveFixedOrigin(new(map.SourceGsMapId,template.Key,template.LookupHash,
                    map.RevisionSha1,table.Sha256,template.RowSha256),map.IdentitySha256,plan.OriginIdentitySha256,out var scopedVisual))
                {
                    plan=plan.BindFixedOriginVisual(scopedVisual!);template=plan.Template;
                    if(!consumedVisualOrigins.Add(plan.OriginIdentitySha256))throw new InvalidDataException("fixed_population_duplicate_visual_origin");
                }
                string blocker="";SourceFixedAdmission? admission=null;
                if(template.PresentationDescriptor is null)blocker="missing_visual_binding";
                else if(template.PresentationDescriptor.PresentationKind!=SourceVisualPresentationKind.FixedIdleOnly)blocker="visual_not_fixed_idle_only";
                else if(policy is null)blocker="missing_explicit_new_initialization_policy";
                else
                {
                    try{admission=SourceFixedAdmission.Require(plan,policy,projection,navigation,contains);}
                    catch(SourceSpawnDescriptorException error) when(error.Message.StartsWith("fixed_preallocation_",StringComparison.Ordinal))
                    {blocker=error.Message;}
                }
                entries.Add(new(region.VirtualPath,npc.Index,row.TemplateKey,plan,admission,blocker));
            }
        }
        if(visuals.IsFixedOriginsV3)visuals.RequireFixedOriginsConsumed(map.SourceGsMapId,map.IdentitySha256,consumedVisualOrigins);
        var result=new SourceFixedPopulationPlan(map,visuals,policy,entries.ToArray(),missing.ToArray(),projection.IdentitySha256,navigation,config.MembershipProfile);
        if(validateExpected&&result.IdentitySha256!=config.ExpectedPlanSha256)
            throw new InvalidDataException("fixed_population_plan_pin:expected="+config.ExpectedPlanSha256+":actual="+result.IdentitySha256);
        return result;
    }
}
