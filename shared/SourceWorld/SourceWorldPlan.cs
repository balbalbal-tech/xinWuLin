namespace Jianxia2.Shared.SourceWorld;

public enum SourceOriginalSelectionStatus { NotReplayed, Unsupported, ReplayedCandidate }
public enum SourceNewDisplayAdmissionStatus { NotEvaluated, WithinNewNavigation, OutsideNewNavigation, UnsupportedProjection }

/// <summary>No status in this contract means allocated, attached, live, known, sent or visible.</summary>
public sealed record SourceWorldDisplayAssessment(string PolicyIdentitySha256, NewSourceSpawnDisplaySample Projection,
    SourceNewDisplayAdmissionStatus Status);

public sealed class SourceWorldSortPlan
{
    public int IniSortIndex { get; }
    public int IniNameLine { get; }
    public string DisplayName { get; }
    public int LevelOperand1 { get; }
    public int LevelOperand2 { get; }
    public int RequestedAttempts { get; }
    public int NativeJoinedDatIndex { get; }
    public int NativeAnchorNumberOperand { get; }
    public IReadOnlyList<int> MatchingDatIndices { get; }
    public SourceBoundTemplate Template { get; }
    public byte Raw64 { get; }
    public byte Raw65 { get; }
    public ushort Raw66 { get; }
    public string Script { get; }
    public string ScriptRawHex { get; }
    public string ScriptKnowledge => Script.Length == 0 ? "NOT_REFERENCED" : "UNKNOWN";
    public IReadOnlyList<SourceNativeSpawnDescriptor> Anchors { get; }
    public SourceWorldSortPlan(int iniIndex, int iniLine, string name, int level1, int level2, int attempts, int datIndex,
        int helperThreshold, IEnumerable<int> matches, SourceBoundTemplate template, byte raw64, byte raw65,
        ushort raw66, string script, string scriptRawHex, IEnumerable<SourceNativeSpawnDescriptor> anchors)
    {
        if (iniIndex < 0 || iniLine < 1 || attempts < 0 || datIndex < 0 || helperThreshold < 0) throw Bad("sort_indices");
        ArgumentNullException.ThrowIfNull(template); ArgumentNullException.ThrowIfNull(matches); ArgumentNullException.ThrowIfNull(anchors);
        IniSortIndex=iniIndex; IniNameLine=iniLine; DisplayName=name; LevelOperand1=level1; LevelOperand2=level2;
        RequestedAttempts=attempts; NativeJoinedDatIndex=datIndex; NativeAnchorNumberOperand=helperThreshold;
        var matchCopy=matches.Take(10001).ToArray();
        if(matchCopy.Length is <1 or >10000||!matchCopy.Contains(datIndex)||matchCopy.Distinct().Count()!=matchCopy.Length)throw Bad("sort_join_identity");
        MatchingDatIndices=Array.AsReadOnly(matchCopy); Template=template;
        Raw64=raw64; Raw65=raw65; Raw66=raw66; Script=script; ScriptRawHex=scriptRawHex;
        var copy=anchors.Take(SourceWorldPlan.MaximumAnchors+1).ToArray();
        if(copy.Length>SourceWorldPlan.MaximumAnchors||copy.Any(x=>x is null||x.Kind!=SourceSpawnPointKind.CandidateAnchor||
            x.IniSortIndex!=iniIndex||x.DatRecordIndex!=datIndex||x.Map.IdentitySha256!=template.Map.IdentitySha256||
            x.SourceTemplateKey!=template.SourceTemplateKey||x.SourceTemplateLookupHash!=template.SourceTemplateLookupHash||
            x.TemplateRowSha256!=template.TemplateRowSha256))throw Bad("sort_anchor_identity");
        SourceNativeSpawnValidation.RequireDistinctOrigins(template.Map,copy); Anchors=Array.AsReadOnly(copy);
        if(attempts>0&&copy.Length==0)throw Bad("attempts_without_anchors");
    }
    private static SourceSpawnDescriptorException Bad(string code)=>new("source_world_"+code);
}

public sealed class SourceWorldAttempt
{
    public SourceWorldSortPlan Sort { get; }
    public int AttemptIndex { get; }
    public string IdentitySha256 { get; }
    public string PlacementPolicyId { get; }
    public string PlacementPolicyIdentitySha256 { get; }
    public SourceOriginalSelectionStatus OriginalSelectionStatus { get; }
    public SourceNativeSpawnDescriptor Anchor { get; }
    public SourceNativePoint RawAnchorPoint => Anchor.Native;
    public SourceNativePoint? OriginalSelectedPoint { get; }
    public SourceNativeSpawnDescriptor Candidate { get; }
    public SourceNativePoint NewCandidatePoint => Candidate.Native;
    public SourceNativeGridCoordinates NativeGrid => Candidate.Grid;
    public SourceNativeLocation SourceLocation { get; }
    public SourceWorldDisplayAssessment Display { get; }
    public bool RuntimeAdmissionPerformed => false;
    public SourceWorldAttempt(SourceWorldSortPlan sort, int attemptIndex, string policyId, string policySha256,
        SourceOriginalSelectionStatus originalStatus, SourceNativeSpawnDescriptor anchor, SourceNativePoint? originalSelected,
        SourceNativeSpawnDescriptor candidate, SourceNativeLocation location, SourceWorldDisplayAssessment display)
    {
        ArgumentNullException.ThrowIfNull(sort); ArgumentNullException.ThrowIfNull(anchor); ArgumentNullException.ThrowIfNull(candidate); ArgumentNullException.ThrowIfNull(display);
        if(attemptIndex<0||attemptIndex>=sort.RequestedAttempts||candidate.Kind!=SourceSpawnPointKind.PlacementCandidate||
            candidate.AttemptIndex!=attemptIndex||candidate.IniSortIndex!=sort.IniSortIndex||
            !sort.Anchors.Any(x=>ReferenceEquals(x,anchor))||candidate.Map.IdentitySha256!=anchor.Map.IdentitySha256||
            candidate.AnchorIndex!=anchor.AnchorIndex||candidate.AnchorNative!=anchor.Native||candidate.SourceTemplateKey!=anchor.SourceTemplateKey||
            candidate.SourceTemplateLookupHash!=anchor.SourceTemplateLookupHash||candidate.TemplateRowSha256!=anchor.TemplateRowSha256||
            candidate.DatRecordSha256!=anchor.DatRecordSha256||candidate.DatRecordIndex!=anchor.DatRecordIndex||
            candidate.DatRecordOffset!=anchor.DatRecordOffset||candidate.AnchorFileOffset!=anchor.AnchorFileOffset||
            candidate.SpawnDat.VirtualPath!=anchor.SpawnDat.VirtualPath||candidate.SpawnDat.Sha256!=anchor.SpawnDat.Sha256||
            candidate.TemplatePhysicalLine!=anchor.TemplatePhysicalLine||candidate.TemplateTable.Sha256!=anchor.TemplateTable.Sha256||
            !ReferenceEquals(display.Projection.Source,candidate)||location.Grid!=candidate.Grid)throw Bad("attempt_identity");
        if(originalStatus==SourceOriginalSelectionStatus.NotReplayed&&originalSelected is not null||
            originalStatus==SourceOriginalSelectionStatus.ReplayedCandidate&&originalSelected is null||
            !Enum.IsDefined(originalStatus))throw Bad("original_selection_evidence");
        SourceSpawnIdentity.RequireText(policyId,"placement_policy_id");
        Sort=sort; AttemptIndex=attemptIndex; PlacementPolicyId=policyId;
        PlacementPolicyIdentitySha256=SourceSpawnIdentity.Hex(policySha256,64,"placement_policy_sha");
        OriginalSelectionStatus=originalStatus; Anchor=anchor; OriginalSelectedPoint=originalSelected;
        Candidate=candidate; SourceLocation=location; Display=display;
        // Stable attempt identity deliberately excludes selected anchor/policy/coordinates. A policy change does not mint another attempt.
        IdentitySha256=SourceSpawnIdentity.Digest(w=>{w.Write("source-world-attempt-v1");w.Write(sort.Template.Map.IdentitySha256);w.Write(sort.IniSortIndex);w.Write(attemptIndex);});
    }
    private static SourceSpawnDescriptorException Bad(string code)=>new("source_world_"+code);
}

public sealed class SourceWorldFixedPlan
{
    public SourceBoundTemplate Template { get; }
    public SourceSpawnFileDigest RegionFile { get; }
    public int SourceRegionX { get; }
    public int SourceRegionY { get; }
    public int RecordIndex { get; }
    public int RecordOffset { get; }
    public string RecordSha256 { get; }
    public string DisplayName { get; }
    public SourceNativePoint Native { get; }
    public SourceNativeLocation SourceLocation { get; }
    public ushort Raw72 { get; }
    public ushort Raw74 { get; }
    public ushort Raw76 { get; }
    public string Script { get; }
    public string ScriptRawHex { get; }
    public string ScriptKnowledge => Script.Length == 0 ? "NOT_REFERENCED" : "UNKNOWN";
    public IReadOnlyList<string> UnsupportedReasons { get; }
    public string OriginIdentitySha256 { get; }
    public string IdentitySha256 { get; }
    public bool RuntimeAdmissionPerformed => false;
    public SourceWorldFixedPlan(SourceBoundTemplate template,SourceSpawnFileDigest region,int regionX,int regionY,
        int index,int offset,string sha,string display,SourceNativePoint point,SourceNativeLocation location,
        ushort raw72,ushort raw74,ushort raw76,string script,string scriptHex)
    {
        ArgumentNullException.ThrowIfNull(template);template.Map.RequireFile(region);
        if(index<0||offset<0||(long)offset+80>region.ByteCount||location.Grid!=SourceNativeGridCoordinates.From(point)||location.Grid.RegionX!=regionX||location.Grid.RegionY!=regionY)throw new SourceSpawnDescriptorException("source_world_fixed_record");
        Template=template;RegionFile=region;SourceRegionX=regionX;SourceRegionY=regionY;RecordIndex=index;RecordOffset=offset;
        RecordSha256=SourceSpawnIdentity.Hex(sha,64,"fixed_record_sha");DisplayName=display;Native=point;SourceLocation=location;
        Raw72=raw72;Raw74=raw74;Raw76=raw76;Script=script;ScriptRawHex=scriptHex;
        // Fixed-NPC creation needs its own native closure; it is never silently promoted into the dynamic path.
        UnsupportedReasons=Array.AsReadOnly(template.UnsupportedReasons.Concat(new[]{"fixed_npc_creation_not_implemented"}).ToArray());
        OriginIdentitySha256=SourceSpawnIdentity.Digest(w=>{w.Write("source-fixed-origin-v1");w.Write(template.Map.IdentitySha256);w.Write(region.VirtualPath);w.Write(region.Sha256);w.Write(index);w.Write(offset);w.Write(RecordSha256);});
        IdentitySha256=SourceSpawnIdentity.Digest(w=>{w.Write("source-fixed-record-v1");w.Write(OriginIdentitySha256);w.Write(point.X);w.Write(point.Y);});
    }
}

public sealed class SourceWorldRegionPlan
{
    public int X { get; } public int Y { get; } public string VirtualPath { get; }
    public SourceSpawnFileDigest? File { get; }
    public IReadOnlyList<uint> DirectoryWords { get; } public IReadOnlyList<uint> NpcHeaderWords { get; }
    public bool Missing => File is null;
    public SourceWorldRegionPlan(int x,int y,string path,SourceSpawnFileDigest? file,IEnumerable<uint> directory,IEnumerable<uint> header)
    {
        ArgumentNullException.ThrowIfNull(directory);ArgumentNullException.ThrowIfNull(header);
        var ds=directory.Take(129).ToArray();var hs=header.Take(4).ToArray();
        if(ds.Length>128||hs.Length>3||(file is null&&(ds.Length!=0||hs.Length!=0))||file is not null&&file.VirtualPath!=path)
            throw new SourceSpawnDescriptorException("source_world_region_metadata");
        X=x;Y=y;VirtualPath=path;File=file;DirectoryWords=Array.AsReadOnly(ds);NpcHeaderWords=Array.AsReadOnly(hs);
    }
}

/// <summary>Required conservative pool capacities, not allocation or memory measurement. Includes every unsupported fixed record.</summary>
public sealed record SourceWorldBudgetRequirements(int DynamicAttemptCapacity,int FixedRecordCapacity,int RetainedOrdinaryCapacity,
    int PlayerCapacity,int OrdinaryCapacity,int AvatarNpcCapacity,int NpcSlotArrayLength,long RequiredAdmissionBytes,long ApprovedAdmissionBytes);

public sealed class SourceWorldPlan
{
    public bool IsDynamicPartV2 { get; }
    public string? JoinExclusionPolicyIdentitySha256 { get; }
    public const int MaximumAttempts=10000, MaximumAnchors=100000, MaximumFixedRecords=10000;
    public SourceSpawnMapIdentity Map { get; }
    public SourceNativeRegionRect RegionRect { get; }
    public IReadOnlyList<SourceBoundTemplate> Templates { get; }
    public IReadOnlyList<SourceWorldSortPlan> Sorts { get; }
    public IReadOnlyList<SourceNativeSpawnDescriptor> Anchors { get; }
    public IReadOnlyList<SourceWorldAttempt> Attempts { get; }
    public IReadOnlyList<SourceWorldFixedPlan> FixedRecords { get; }
    public IReadOnlyList<SourceWorldRegionPlan> Regions { get; }
    public SourceWorldBudgetRequirements Budget { get; }
    public string PlacementPolicyId { get; } public string PlacementPolicyIdentitySha256 { get; }
    public string DisplayPolicyIdentitySha256 { get; } public string IdentitySha256 { get; }
    public string SourceInventoryIdentitySha256=>Map.IdentitySha256;
    public bool Activatable=>false;
    public SourceWorldPlan(SourceSpawnMapIdentity map,SourceNativeRegionRect rect,IEnumerable<SourceBoundTemplate> templates,
        IEnumerable<SourceWorldSortPlan> sorts,IEnumerable<SourceWorldAttempt> attempts,IEnumerable<SourceWorldFixedPlan> fixedRecords,
        IEnumerable<SourceWorldRegionPlan> regions,SourceWorldBudgetRequirements budget,string placementId,string placementSha,string displaySha,bool dynamicPartV2=false,string? joinExclusionPolicyIdentitySha256=null)
    {
        ArgumentNullException.ThrowIfNull(map);ArgumentNullException.ThrowIfNull(budget);
        IsDynamicPartV2=dynamicPartV2;
        if(map.ReadCompatibilityProfile is not null&&!dynamicPartV2)throw Bad("reader_compatibility_requires_dynamic_v2");
        if(joinExclusionPolicyIdentitySha256 is not null&&!dynamicPartV2)throw Bad("exclusions_require_dynamic_v2");
        JoinExclusionPolicyIdentitySha256=joinExclusionPolicyIdentitySha256 is null?null:SourceSpawnIdentity.Hex(joinExclusionPolicyIdentitySha256,64,"join_exclusion_policy_sha");
        if(dynamicPartV2&&budget.FixedRecordCapacity!=0)throw Bad("dynamic_part_fixed_capacity");
        var ss=sorts.Take(10001).ToArray();var aa=attempts.Take(MaximumAttempts+1).ToArray();
        var ff=fixedRecords.Take(MaximumFixedRecords+1).ToArray();var tt=templates.Take(10001).ToArray();var rr=regions.Take(10001).ToArray();
        if(ss.Length>10000||aa.Length>MaximumAttempts||ff.Length>MaximumFixedRecords||tt.Length>10000||rr.Length>10000||
            aa.Length!=budget.DynamicAttemptCapacity||ff.Length!=budget.FixedRecordCapacity||ss.Sum(x=>(long)x.RequestedAttempts)!=aa.Length)throw Bad("plan_count_budget");
        if(tt.Any(x=>x.Map.IdentitySha256!=map.IdentitySha256)||tt.Select(x=>x.SourceIdentitySha256).Distinct().Count()!=tt.Length||
            ss.Select(x=>x.IniSortIndex).Distinct().Count()!=ss.Length||aa.Select(x=>x.IdentitySha256).Distinct().Count()!=aa.Length||
            ff.Select(x=>x.IdentitySha256).Distinct().Count()!=ff.Length)throw Bad("duplicate_or_foreign_identity");
        long regionWidth=(long)rect.Right-rect.Left+1,regionHeight=(long)rect.Bottom-rect.Top+1;
        if(regionWidth<=0||regionHeight<=0||regionWidth*regionHeight!=rr.Length||rr.Select(x=>(x.X,x.Y)).Distinct().Count()!=rr.Length||
            rr.Select(x=>x.VirtualPath).Distinct(StringComparer.Ordinal).Count()!=rr.Length)throw Bad("region_coverage");
        foreach(var r in rr)
        {
            if(r.X<rect.Left||r.X>rect.Right||r.Y<rect.Top||r.Y>rect.Bottom)throw Bad("foreign_region");
            if(r.File is not null)map.RequireFile(r.File);
        }
        if(budget.RetainedOrdinaryCapacity<0||budget.PlayerCapacity is <1 or >2||
            (long)budget.DynamicAttemptCapacity+budget.FixedRecordCapacity+budget.RetainedOrdinaryCapacity!=budget.OrdinaryCapacity||
            (long)budget.OrdinaryCapacity+budget.PlayerCapacity!=budget.AvatarNpcCapacity||
            (long)budget.AvatarNpcCapacity+1!=budget.NpcSlotArrayLength||budget.RequiredAdmissionBytes<1||
            budget.RequiredAdmissionBytes>budget.ApprovedAdmissionBytes||budget.ApprovedAdmissionBytes>512L*1024*1024)throw Bad("budget_requirements");
        if(ff.Select(x=>x.OriginIdentitySha256).Distinct().Count()!=ff.Length)throw Bad("conflicting_fixed_origin");
        var anchors=ss.SelectMany(x=>x.Anchors).Take(MaximumAnchors+1).ToArray();
        if(anchors.Length>MaximumAnchors)throw Bad("anchor_budget");SourceNativeSpawnValidation.RequireDistinctOrigins(map,anchors);
        PlacementPolicyId=placementId;PlacementPolicyIdentitySha256=SourceSpawnIdentity.Hex(placementSha,64,"placement_sha");
        DisplayPolicyIdentitySha256=SourceSpawnIdentity.Hex(displaySha,64,"display_sha");
        foreach(var s in ss)if(!tt.Any(x=>ReferenceEquals(x,s.Template))||aa.Count(x=>ReferenceEquals(x.Sort,s))!=s.RequestedAttempts)throw Bad("sort_attempt_coverage");
        foreach(var a in aa)if(!ss.Any(x=>ReferenceEquals(x,a.Sort))||a.PlacementPolicyId!=placementId||a.PlacementPolicyIdentitySha256!=placementSha||a.Display.PolicyIdentitySha256!=displaySha)throw Bad("foreign_attempt_policy");
        foreach(var f in ff)if(!tt.Any(x=>ReferenceEquals(x,f.Template))||f.Template.Map.IdentitySha256!=map.IdentitySha256)throw Bad("foreign_fixed_template");
        Map=map;RegionRect=rect;Templates=Array.AsReadOnly(tt);Sorts=Array.AsReadOnly(ss);Anchors=Array.AsReadOnly(anchors);
        Attempts=Array.AsReadOnly(aa);FixedRecords=Array.AsReadOnly(ff);Regions=Array.AsReadOnly(rr);Budget=budget;
        IdentitySha256=SourceSpawnIdentity.Digest(w=>{
            w.Write(dynamicPartV2?"source-world-dynamic-part-v2":"source-world-plan-v1");w.Write(map.IdentitySha256);w.Write(placementId);w.Write(placementSha);w.Write(displaySha);
            w.Write(budget.DynamicAttemptCapacity);w.Write(budget.FixedRecordCapacity);w.Write(budget.RetainedOrdinaryCapacity);w.Write(budget.PlayerCapacity);w.Write(budget.RequiredAdmissionBytes);w.Write(budget.ApprovedAdmissionBytes);
            foreach(var t in tt)w.Write(t.IdentitySha256);
            foreach(var a in aa){w.Write(a.IdentitySha256);w.Write(a.Candidate.IdentitySha256);w.Write((int)a.OriginalSelectionStatus);w.Write(a.OriginalSelectedPoint?.X??0);w.Write(a.OriginalSelectedPoint?.Y??0);w.Write((int)a.Display.Status);}
            foreach(var f in ff)w.Write(f.IdentitySha256);
            if(JoinExclusionPolicyIdentitySha256 is not null){w.Write("NEW-source-join-exclusions-v1");w.Write(JoinExclusionPolicyIdentitySha256);}
        });
    }
    private static SourceSpawnDescriptorException Bad(string code)=>new("source_world_"+code);
}
