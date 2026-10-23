using System.Collections.ObjectModel;
using System.Text.Json;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

public sealed record SourceWorldPlannerOptions(int MaximumDynamicAttempts,int MaximumFixedRecords,int MaximumAnchors,
    int RetainedOrdinaryCount,int PlayerCount,long PoolAdmissionBudgetBytes);
public sealed record SourcePlacementRequest(SourceSpawnMapIdentity Map,SourceWorldSortPlan Sort,int AttemptIndex);
public sealed record SourcePlacementDecision(int AnchorOrdinal,SourceOriginalSelectionStatus OriginalStatus,
    SourceNativePoint? OriginalSelectedPoint,SourceNativePoint NewCandidatePoint);

/// <summary>
/// A future recovered-selector adapter may own one state across the ordered calls, including source DAT/INI, refs and RNG.
/// It must not create fresh native selector state per attempt or substitute NEW nav for the original terrain predicates.
/// </summary>
public interface ISourceWorldPlacementPolicy
{
    string PolicyId { get; }
    string IdentitySha256 { get; }
    SourcePlacementDecision Select(SourcePlacementRequest request);
}

/// <summary>Explicit temporary NEW policy. No offsets, clamp, backfill, spacing or original selection replay.</summary>
public sealed class SourceAnchorCyclePreviewV1 : ISourceWorldPlacementPolicy
{
    public string PolicyId=>"NEW-source-anchor-cycle-display-v1";
    public string IdentitySha256 { get; }
    public string ExpectedMapIdentitySha256 { get; }
    public int MaximumAttemptsPerSort { get; }
    public SourceAnchorCyclePreviewV1(string expectedMapIdentitySha256,int maximumAttemptsPerSort,string? populationLimitsIdentitySha256=null)
    {
        ExpectedMapIdentitySha256=SourceWorldPlanningIdentity.Hex(expectedMapIdentitySha256);
        if(populationLimitsIdentitySha256 is not null)populationLimitsIdentitySha256=SourceWorldPlanningIdentity.Hex(populationLimitsIdentitySha256);
        if(maximumAttemptsPerSort is <0 or >SourceWorldPlan.MaximumAttempts)throw new SourceSpawnDescriptorException("source_world_cycle_attempt_bound");
        MaximumAttemptsPerSort=maximumAttemptsPerSort;
        IdentitySha256=SourceWorldPlanningIdentity.Digest(w=>{w.Write(PolicyId);w.Write(ExpectedMapIdentitySha256);w.Write(maximumAttemptsPerSort);w.Write("anchor=attempt%count;no-offset;no-clamp;no-backfill;original=NotReplayed");if(populationLimitsIdentitySha256 is not null){w.Write("NEW-source-population-limits-v1");w.Write(populationLimitsIdentitySha256);}});
    }
    public SourcePlacementDecision Select(SourcePlacementRequest request)
    {
        if(request.Map.IdentitySha256!=ExpectedMapIdentitySha256||request.Sort.Template.Map.IdentitySha256!=ExpectedMapIdentitySha256)
            throw new SourceSpawnDescriptorException("source_world_cycle_foreign_map");
        if(request.Sort.RequestedAttempts>MaximumAttemptsPerSort||request.AttemptIndex<0||request.AttemptIndex>=request.Sort.RequestedAttempts||request.Sort.Anchors.Count==0)
            throw new SourceSpawnDescriptorException("source_world_cycle_request_bound");
        int ordinal=request.AttemptIndex%request.Sort.Anchors.Count;
        return new(ordinal,SourceOriginalSelectionStatus.NotReplayed,null,request.Sort.Anchors[ordinal].Native);
    }
}

/// <summary>Read-only NEW point-coverage diagnostic. A true predicate does not allocate or admit a root.</summary>
public sealed class SourceWorldDisplayAdmission
{
    private readonly Func<NewSourceDisplayPoint,bool>? contains;
    public NewSourceSpawnDisplayProjection Projection { get; }
    public string IdentitySha256 { get; }
    public string NavigationSha256 { get; }
    public SourceWorldDisplayAdmission(NewSourceSpawnDisplayProjection projection,string navigationSha256,Func<NewSourceDisplayPoint,bool>? pointContains)
    {
        ArgumentNullException.ThrowIfNull(projection);Projection=projection;NavigationSha256=SourceWorldPlanningIdentity.Hex(navigationSha256);contains=pointContains;
        IdentitySha256=SourceWorldPlanningIdentity.Digest(w=>{w.Write("NEW-point-only-display-coverage-v1");w.Write(projection.IdentitySha256);w.Write(NavigationSha256);w.Write(pointContains is not null);});
    }
    public SourceWorldDisplayAssessment Assess(SourceNativeSpawnDescriptor descriptor)
    {
        var sample=Projection.Project(descriptor);
        var status=sample.Status!=NewSourceDisplayStatus.DisplayOnly||sample.Display is null?SourceNewDisplayAdmissionStatus.UnsupportedProjection:
            contains is null?SourceNewDisplayAdmissionStatus.NotEvaluated:contains(sample.Display.Value)?SourceNewDisplayAdmissionStatus.WithinNewNavigation:SourceNewDisplayAdmissionStatus.OutsideNewNavigation;
        return new(IdentitySha256,sample,status);
    }
}

/// <summary>Pure catalog-to-plan compilation. No world, registry, root, network or mutable source input is accepted.</summary>
public static class SourceWorldPlanner
{
    public static SourceWorldPlan Compile(New_GsSpawnCatalog catalog,SourceSpawnMapIdentity map,SourceVisualCatalog visuals,
        SourceWorldPlannerOptions options,ISourceWorldPlacementPolicy placement,SourceWorldDisplayAdmission display,SourcePopulationRuntimePolicy? populationPolicy=null)
        =>CompileCore(catalog,map,visuals,options,placement,display,populationPolicy,false,null,null);
    public static SourceWorldPlan CompileDynamicPartV2(New_GsSpawnCatalog catalog,SourceSpawnMapIdentity map,SourceVisualCatalog visuals,
        SourceWorldPlannerOptions options,ISourceWorldPlacementPolicy placement,SourceWorldDisplayAdmission display,SourcePopulationRuntimePolicy? populationPolicy=null,SourceJoinExclusionPolicy? exclusions=null,string? readerCompatibilityMode=null)
        =>CompileCore(catalog,map,visuals,options,placement,display,populationPolicy,true,exclusions,readerCompatibilityMode);
    internal static void RequireReaderCompatibility(New_GsSpawnCatalog catalog,SourceSpawnMapIdentity map,string? mode,bool explicitV2)
    {
        if(mode is not (null or SourceSpawnMapIdentity.MissingNpcSortsZeroProfile)||mode is not null&&!explicitV2)
            throw Bad("reader_compatibility_mode");
        if(catalog.ReadCompatibilityProfile is not null&&
            (catalog.ReadCompatibilityProfile!=SourceSpawnMapIdentity.MissingNpcSortsZeroProfile||mode!=catalog.ReadCompatibilityProfile||!explicitV2))
            throw Bad("reader_compatibility_requires_identity");
        ArgumentNullException.ThrowIfNull(map);
        if(map.ReadCompatibilityProfile!=catalog.ReadCompatibilityProfile)
            throw Bad("reader_compatibility_identity");
    }
    private static SourceWorldPlan CompileCore(New_GsSpawnCatalog catalog,SourceSpawnMapIdentity map,SourceVisualCatalog visuals,
        SourceWorldPlannerOptions options,ISourceWorldPlacementPolicy placement,SourceWorldDisplayAdmission display,SourcePopulationRuntimePolicy? populationPolicy,bool dynamicPartV2,SourceJoinExclusionPolicy? exclusions,string? readerCompatibilityMode)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        RequireReaderCompatibility(catalog,map,readerCompatibilityMode,dynamicPartV2);
        ArgumentNullException.ThrowIfNull(map);ArgumentNullException.ThrowIfNull(visuals);
        if(visuals.IsDynamicPresentationV2&&!dynamicPartV2)throw Bad("dynamic_presentation_requires_v2");
        ArgumentNullException.ThrowIfNull(options);ArgumentNullException.ThrowIfNull(placement);ArgumentNullException.ThrowIfNull(display);
        if(options.MaximumDynamicAttempts is <0 or >SourceWorldPlan.MaximumAttempts||options.MaximumFixedRecords is <0 or >SourceWorldPlan.MaximumFixedRecords||
            options.MaximumAnchors is <0 or >SourceWorldPlan.MaximumAnchors||options.RetainedOrdinaryCount<0)throw Bad("configured_bounds");
        if(catalog.MapId!=map.SourceGsMapId||catalog.MapStem!=map.MapStem||catalog.RevisionLabel!=map.RevisionSha1||
            display.Projection.SourceGsMapId!=map.SourceGsMapId)throw Bad("cross_map_or_revision");
        var proofs=map.Files.ToDictionary(x=>x.VirtualPath,StringComparer.Ordinal);
        foreach(var file in catalog.Sources)
            if(!proofs.TryGetValue(file.VirtualPath,out var proof)||proof.Sha256!=file.ContentSha256||proof.ByteCount!=file.ByteCount)throw Bad("source_manifest_pin");
        if(exclusions is not null)
        {
            if(!dynamicPartV2)throw Bad("exclusions_require_v2");
            exclusions.RequireCatalog(catalog,map);
            if(populationPolicy is not null&&populationPolicy.InitialAttemptOverrides.Keys.Any(exclusions.ExcludesIni))
                throw Bad("override_targets_excluded_ini");
        }
        IReadOnlyList<New_GsSpawnSort> selectedSorts=exclusions is null?catalog.Sorts:catalog.Sorts.Where(s=>!exclusions.ExcludesIni(s.IniIndex)).ToArray();
        IReadOnlyList<New_GsDynamicRecord> selectedRecords=exclusions is null?catalog.DynamicRecords:catalog.DynamicRecords.Where(r=>!exclusions.ExcludesDat(r.Index)).ToArray();
        // Validate bounded checked totals before expanding attempts, binding rows or preparing root capacity.
        populationPolicy?.RequireSorts(catalog.Sorts.Select(s=>s.IniIndex));
        int Requested(New_GsSpawnSort sort)=>populationPolicy?.RequestedAttempts(sort.IniIndex,sort.InitialCreationAttempts)??sort.InitialCreationAttempts;
        int attempts=0,fixedCount=0,anchorCount=0;
        checked {foreach(var s in selectedSorts)attempts+=Requested(s);foreach(var r in catalog.Regions)fixedCount+=r.FixedNpcs.Count;foreach(var d in selectedRecords)anchorCount+=d.CandidateAnchors.Count;}
        if(attempts>options.MaximumDynamicAttempts||fixedCount>options.MaximumFixedRecords||anchorCount>options.MaximumAnchors)throw Bad("population_bound");
        int partFixedCount=dynamicPartV2?0:fixedCount;
        var budget=NewMobilePopulationBudget.CreateExplicit(attempts,checked(partFixedCount+options.RetainedOrdinaryCount),options.PlayerCount,options.PoolAdmissionBudgetBytes);
        var requirements=new SourceWorldBudgetRequirements(attempts,partFixedCount,options.RetainedOrdinaryCount,options.PlayerCount,
            budget.OrdinaryNpcCapacity,budget.AvatarNpcCapacity,budget.NpcSlotArrayLength,budget.RequiredAdmissionBytes,budget.MemoryBudgetBytes);
        var rect=new SourceNativeRegionRect(catalog.RegionRect.Left,catalog.RegionRect.Top,catalog.RegionRect.Right,catalog.RegionRect.Bottom);
        if(SourceNativeSpawnValidation.Locate(new(checked(rect.Left*512),checked(rect.Top*1024)),rect).Status!=SourceNativeLocationStatus.InRange)throw Bad("region_rectangle");
        if(catalog.Sorts.Select(x=>x.IniIndex).Distinct().Count()!=catalog.Sorts.Count||catalog.DynamicRecords.Select(x=>x.Index).Distinct().Count()!=catalog.DynamicRecords.Count)throw Bad("duplicate_sort_or_dat");
        if(selectedRecords.Any(x=>!selectedSorts.Any(s=>s.NativeJoinedDatIndex==x.Index)))throw JoinFailure("unjoined_dat_record_unsupported",catalog,map,exclusions);
        var table=proofs["\\settings\\npcs.txt"];var templates=new Dictionary<string,SourceBoundTemplate>(StringComparer.Ordinal);
        var keyHashes=new Dictionary<uint,string>();
        SourceBoundTemplate Bind(New_GsTemplateReference reference)
        {
            var row=reference.UniqueRow??throw Bad("unresolved_template_"+reference.Resolution);
            if(reference.RawKey!=row.TemplateKey||reference.RawKeyHash!=row.NativeLookupHash||New_GsSpawnCatalogReader.NativeTemplateHash(row.TemplateKey)!=row.NativeLookupHash)throw Bad("template_key_hash");
            if(keyHashes.TryGetValue(row.NativeLookupHash,out string? existing)&&existing!=row.TemplateKey)throw Bad("template_hash_conflict");
            keyHashes[row.NativeLookupHash]=row.TemplateKey;
            if(templates.TryGetValue(row.TemplateKey,out var prior))
            {if(prior.TemplateRowSha256!=row.RawRowSha256||prior.TemplatePhysicalLine!=row.PhysicalLine)throw Bad("template_row_conflict");return prior;}
            var bound=SourceBoundTemplate.Create(map,table,row.PhysicalLine,row.RawRowSha256,row.NativeLookupHash,catalog.TemplateHeaders,row.Cells,visuals);
            if(bound.PresentationDescriptor is not null&&bound.PresentationDescriptor.MobileMapId!=display.Projection.MobileMapId)throw Bad("visual_display_map_mismatch");
            templates.Add(row.TemplateKey,bound);return bound;
        }
        var sorts=new List<SourceWorldSortPlan>();
        var dat= selectedSorts.Count==0?null:proofs["\\maps\\"+catalog.MapStem+"Npc_S.dat"];
        foreach(var sort in selectedSorts)
        {
            if(sort.NativeJoinedDatIndex is not int joined||sort.NativeAnchorNumberOperand is not int threshold)throw JoinFailure("unresolved_sort_join",catalog,map,exclusions);
            var record=selectedRecords.SingleOrDefault(x=>x.Index==joined)??throw Bad("missing_dat_record");
            var template=Bind(record.Template);
            var anchors=record.CandidateAnchors.Select(p=>new SourceNativeSpawnDescriptor(map,template.SourceTemplateKey,template.SourceTemplateLookupHash,
                table,template.TemplatePhysicalLine,template.TemplateRowSha256,dat!,sort.IniIndex,record.Index,record.FileOffset,record.RecordSha256,
                p.Index,p.FileOffset,new(p.X,p.Y),SourceSpawnPointKind.CandidateAnchor,null,new(p.X,p.Y))).ToArray();
            foreach(var a in anchors)if(SourceNativeSpawnValidation.Locate(a.Native,rect).Status!=SourceNativeLocationStatus.InRange)throw Bad("anchor_outside_source_map");
            sorts.Add(new(sort.IniIndex,sort.IniNameLine,record.DisplayName,sort.LevelOperand1,sort.LevelOperand2,Requested(sort),joined,threshold,
                sort.MatchingDatIndices,template,record.Raw64,record.Raw65,record.Raw66,record.Script,record.ScriptRawHex,anchors));
        }
        var fixedPlans=new List<SourceWorldFixedPlan>();var regionPlans=new List<SourceWorldRegionPlan>();
        foreach(var region in catalog.Regions)
        {
            var proof=region.Source is null?null:proofs[region.VirtualPath];
            regionPlans.Add(new(region.X,region.Y,region.VirtualPath,proof,region.DirectoryWords,region.NpcHeaderWords));
            if(!dynamicPartV2)foreach(var npc in region.FixedNpcs)
            {
                var point=new SourceNativePoint(npc.X,npc.Y);var location=SourceNativeSpawnValidation.Locate(point,rect);
                if(proof is null||location.Status!=SourceNativeLocationStatus.InRange||location.Grid.RegionX!=region.X||location.Grid.RegionY!=region.Y)throw Bad("fixed_region_conflict");
                fixedPlans.Add(new(Bind(npc.Template),proof,region.X,region.Y,npc.Index,npc.FileOffset,npc.RecordSha256,npc.DisplayName,point,location,
                    npc.Raw72,npc.Raw74,npc.Raw76,npc.Script,npc.ScriptRawHex));
            }
        }
        // Explicit policy order: catalog INI order, then increasing attempt ordinal. Native replay adapters must preserve cross-call state.
        var result=new List<SourceWorldAttempt>(attempts);
        string policyId=placement.PolicyId,policySha=SourceWorldPlanningIdentity.Hex(placement.IdentitySha256);
        foreach(var sort in sorts)for(int n=0;n<sort.RequestedAttempts;n++)
        {
            var decision=placement.Select(new(map,sort,n));
            if(decision.AnchorOrdinal<0||decision.AnchorOrdinal>=sort.Anchors.Count)throw Bad("policy_anchor_ordinal");
            var a=sort.Anchors[decision.AnchorOrdinal];var p=decision.NewCandidatePoint;
            var location=SourceNativeSpawnValidation.Locate(p,rect);
            if(location.Status!=SourceNativeLocationStatus.InRange)throw Bad("candidate_outside_source_map");
            var candidate=new SourceNativeSpawnDescriptor(map,a.SourceTemplateKey,a.SourceTemplateLookupHash,table,a.TemplatePhysicalLine,a.TemplateRowSha256,
                a.SpawnDat,a.IniSortIndex,a.DatRecordIndex,a.DatRecordOffset,a.DatRecordSha256,a.AnchorIndex,a.AnchorFileOffset,a.Native,
                SourceSpawnPointKind.PlacementCandidate,n,p);
            result.Add(new(sort,n,policyId,policySha,decision.OriginalStatus,a,decision.OriginalSelectedPoint,candidate,location,display.Assess(candidate)));
        }
        if(placement.PolicyId!=policyId||placement.IdentitySha256!=policySha)throw Bad("policy_identity_changed");
        return new(map,rect,templates.Values,sorts,result,fixedPlans,regionPlans,requirements,policyId,policySha,display.IdentitySha256,dynamicPartV2,exclusions?.IdentitySha256);
    }
    private sealed record JoinDiagnosticRow(string Kind,int? IniSortIndex,int? DatRecordIndex,string SourceName,
        bool SourceNameTruncated,string? SourceFileSha256,string? RecordSha256,int? IniNameLine,int MatchingDatCount);
    private static SourceSpawnDescriptorException JoinFailure(string code,New_GsSpawnCatalog catalog,SourceSpawnMapIdentity map,SourceJoinExclusionPolicy? exclusions=null)
    {
        const int maximumRows=32,maximumNameCharacters=64,maximumPayloadBytes=32768;
        string Name(string value)=>value.Length<=maximumNameCharacters?value:value[..maximumNameCharacters];
        string prefix="\\maps\\"+catalog.MapStem;
        string? iniSha=catalog.Sources.FirstOrDefault(s=>s.VirtualPath==prefix+".ini")?.ContentSha256;
        string? datSha=catalog.Sources.FirstOrDefault(s=>s.VirtualPath==prefix+"Npc_S.dat")?.ContentSha256;
        var joined=catalog.Sorts.Where(s=>exclusions?.ExcludesIni(s.IniIndex)!=true&&s.NativeJoinedDatIndex.HasValue).Select(s=>s.NativeJoinedDatIndex!.Value).ToHashSet();
        var unjoined=catalog.DynamicRecords.Where(r=>exclusions?.ExcludesDat(r.Index)!=true&&!joined.Contains(r.Index)).OrderBy(r=>r.Index).ToArray();
        var unresolved=catalog.Sorts.Where(s=>exclusions?.ExcludesIni(s.IniIndex)!=true&&(s.NativeJoinedDatIndex is null||s.NativeAnchorNumberOperand is null)).OrderBy(s=>s.IniIndex).ToArray();
        var records=catalog.DynamicRecords.ToDictionary(r=>r.Index);
        var rows=unjoined.Select(r=>new JoinDiagnosticRow("unjoined_dat",null,r.Index,Name(r.DisplayName),
            r.DisplayName.Length>maximumNameCharacters,datSha,r.RecordSha256,null,0))
            .Concat(unresolved.Select(s=>new JoinDiagnosticRow("unresolved_ini",s.IniIndex,s.NativeJoinedDatIndex,Name(s.Name),
                s.Name.Length>maximumNameCharacters,iniSha,s.NativeJoinedDatIndex is int i&&records.TryGetValue(i,out var r)?r.RecordSha256:null,
                s.IniNameLine,s.MatchingDatIndices.Count))).Take(maximumRows).ToArray();
        var json=new JsonSerializerOptions(JsonSerializerDefaults.Web);
        int total=checked(unjoined.Length+unresolved.Length);
        byte[] payload;
        do
        {
            payload=JsonSerializer.SerializeToUtf8Bytes(new {
                kind="source-join-failure-v1",mapId=catalog.MapId,sourceInventorySha256=map.IdentitySha256,
                exclusionPolicySha256=exclusions?.IdentitySha256,excludedIniCount=exclusions?.ExcludedIni.Count??0,excludedDatCount=exclusions?.ExcludedDat.Count??0,
                iniSourceSha256=iniSha,datSourceSha256=datSha,
                declaredIniSortCount=catalog.Sorts.Count,datRecordCount=catalog.DynamicRecords.Count,
                datHeaderDeclaredCount=catalog.DatHeaderWords.Count>0?(uint?)catalog.DatHeaderWords[0]:null,
                unjoinedDatCount=unjoined.Length,unresolvedIniCount=unresolved.Length,
                reportedRows=rows.Length,omittedRows=total-rows.Length,rows},json);
            if(payload.Length<=maximumPayloadBytes)break;
            if(rows.Length==0)throw Bad(code+":diagnostic_budget");
            rows=rows[..^1];
        }while(true);
        // Original failure code prefix remains; neither planning mode nor join eligibility is changed.
        return Bad(code+":"+Encoding.UTF8.GetString(payload));
    }
    private static SourceSpawnDescriptorException Bad(string code)=>new("source_world_"+code);
}
internal static class SourceWorldPlanningIdentity
{
    internal static string Hex(string value)=>Hex(value,64,"source_world_policy_sha");
    internal static string Hex(string? value,int length,string code)
    {if(value is null||value.Length!=length||value.Any(c=>!Uri.IsHexDigit(c)))throw new SourceSpawnDescriptorException(code);return value.ToLowerInvariant();}
    internal static string Digest(Action<BinaryWriter> write)
    {using var stream=new MemoryStream();using(var writer=new BinaryWriter(stream,new UTF8Encoding(false,true),true))write(writer);return Convert.ToHexString(SHA256.HashData(stream.ToArray())).ToLowerInvariant();}
}

/// <summary>Explicit NEW gameplay counts. Immutable GS rows, coordinates, joins and scripts remain source facts.</summary>
public sealed class SourcePopulationRuntimePolicy
{
    public const string PolicyId = "NEW-source-population-attempt-overrides-v1";
    private readonly IReadOnlyDictionary<int, int> overrides;
    public IReadOnlyDictionary<int, int> InitialAttemptOverrides => overrides;
    private SourcePopulationRuntimePolicy(Dictionary<int, int> values) => overrides = new ReadOnlyDictionary<int, int>(values);
    internal static SourcePopulationRuntimePolicy Read(JsonElement value, IEnumerable<int> knownSorts)
    {
        if (value.GetProperty("policyId").GetString() != PolicyId) throw Bad("version");
        var entries = value.GetProperty("initialAttemptOverrides");
        if (entries.GetArrayLength() > SourceWorldPlan.MaximumAttempts) throw Bad("count");
        var values = new Dictionary<int, int>();
        foreach (var row in entries.EnumerateArray())
        {
            int sort = row.GetProperty("iniSort").GetInt32(), count = row.GetProperty("requestedAttempts").GetInt32();
            string? reason = row.GetProperty("reason").GetString();
            if (sort < 0 || count < 0 || count > SourceWorldPlan.MaximumAttempts ||
                string.IsNullOrWhiteSpace(reason) || reason.Length > 512 || !values.TryAdd(sort, count)) throw Bad("entry");
        }
        var policy = new SourcePopulationRuntimePolicy(values);
        policy.RequireSorts(knownSorts);
        return policy;
    }
    internal void RequireSorts(IEnumerable<int> knownSorts)
    {
        var known = knownSorts.ToHashSet();
        if (overrides.Keys.Any(key => !known.Contains(key))) throw Bad("unknown_sort");
    }
    public int RequestedAttempts(int iniSort, int sourceAttempts) => overrides.TryGetValue(iniSort, out var count) ? count : sourceAttempts;
    private static InvalidDataException Bad(string code) => new("source_population_runtime_policy_" + code);
}
