using System.Globalization;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;

namespace Jianxia2.BusinessHost;

public sealed record SourceMonsterCallerTableField(int ColumnIndex, string Header, string RawValue, int? CanonicalInteger)
{
    public bool RuntimeEnabled => false;
}

/// <summary>Declared master fields and conditional native initialization seeds only.
/// Not an initialized KSkill, level-script result, current actor range or lookup success.</summary>
public sealed class SourceMonsterSkillCallerConfiguration
{
    public int SourceSkillId { get; }
    public int SourceLine { get; }
    public string Name { get; }
    public string RawRowSha256 { get; }
    public JsonElement MasterSource { get; }
    public IReadOnlyList<SourceMonsterCallerTableField> Fields { get; }
    public SourceMonsterCallerTableField MaxLevel => Fields[0];
    public SourceMonsterCallerTableField RawType => Fields[1];
    public SourceMonsterCallerTableField ValidObjectSeed => Fields[2];
    public SourceMonsterCallerTableField UseRangeSeed => Fields[3];
    public string RawLevelScript { get; }
    public int? NativeBaseTypeSelector4 { get; }
    public int? NativeBaseTypeQuotient { get; }
    public bool RuntimeEnabled => false;
    public bool EffectiveRangeAvailable => false;
    public string Unavailable => "native_manager_row_object_and_cache;level_initialization_and_script_effects;actor_ledger_cc214e;current_skill_and_target_state";
    private SourceMonsterSkillCallerConfiguration(SourceSkillConfiguration catalog, SourceSkillDefinition skill)
    {
        SourceSkillId=skill.SourceSkillId;SourceLine=skill.SourceLine;Name=skill.Name;RawRowSha256=skill.RawRowSha256;
        MasterSource=catalog.Coverage!.Document.GetProperty("source").Clone();
        if(MasterSource.GetProperty("commit").GetString()!="5988037fa7f800370581c30c23d3b12a37655a9c")
            throw new InvalidDataException("source_monster_caller_revision");
        (int Index,string Header)[] expected=[(2,"MaxLevel"),(7,"Type"),(38,"ValidObject"),(39,"UseRange")];
        var fields=new List<SourceMonsterCallerTableField>();
        foreach(var (index,header) in expected)
        {
            if(catalog.Columns.Count!=61||catalog.Columns[index]!=header)throw new InvalidDataException("source_monster_caller_header");
            string raw=skill.Cells[index];fields.Add(new(index,header,raw,index==2?skill.MaxLevel:ReadCanonicalSeed(raw)));
        }
        if(catalog.Columns[46]!="LvlSetScript")throw new InvalidDataException("source_monster_caller_script_header");
        Fields=Array.AsReadOnly(fields.ToArray());RawLevelScript=skill.Cells[46];
        if(RawType.CanonicalInteger is int type)
        {
            if(type==-1)type=0; // 6a5afe..6a5b07, before signed /100 and remainder.
            NativeBaseTypeSelector4=type%100;NativeBaseTypeQuotient=type/100;
        }
    }
    public static SourceMonsterSkillCallerConfiguration? Read(int sourceSkillId)
    {
        var catalog=SourceSkillConfiguration.Current;var skill=catalog.Find(sourceSkillId);
        return skill is null?null:new(catalog,skill);
    }
    // NEW deliberately narrow projection domain, not a replacement for native atoi:
    // blank/default-zero or canonical signed decimal int32 only. All other raw cells stay unknown.
    public static int? ReadCanonicalSeed(string raw)
    {
        ArgumentNullException.ThrowIfNull(raw);if(raw.Length==0)return 0;
        if(raw=="0")return 0;
        int start=raw[0]=='-'?1:0;
        if(start==raw.Length||raw[start]<'1'||raw[start]>'9'||raw.Length>11)return null;
        for(int i=start+1;i<raw.Length;i++)if(raw[i]<'0'||raw[i]>'9')return null;
        return int.TryParse(raw,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out int value)?value:null;
    }
}

public enum SourceMonsterCallerDecisionKind
{
    Unavailable, NotEntered, LocalGateFalse, MemberResolutionBoundary, BossOverrideBoundary,
    NativeReturnZero, CurrentSkillComparisonBoundary, CurrentSkillSetterBoundary, RangeObservationBoundary, SkillLookupBoundary,
    NativeReturnOneWithoutCommand, SelfCommandBoundary, OtherCommandBoundary, ComputedValue
}
public sealed record SourceMonsterCallerDecision(SourceMonsterCallerDecisionKind Kind,uint BoundaryPc,
    int? Value,int? SecondaryValue,int? NativeReturn,string Detail)
{
    public bool RuntimeEnabled=>false;
    public bool InvocationOrAdmissionEstablished=>false;
}

/// <summary>Independent address-local leaves with explicitly supplied scalar observations.
/// These do not chain into a state machine, resolve pointers, create actors, read clocks,
/// install callbacks, run the published selector/RNG or issue commands.</summary>
public static class SourceMonsterSkillCallerPolicy
{
    public const uint CallerEntry=0xe09e1c;
    public const uint LocalMemberCall=0xe09503;
    public const ulong PinnedConstructorMemberToken=0x59;
    public const long PinnedConstructorThisAdjustment=0;
    public const uint PinnedVtableSlotOffset=0x58;

    /// <summary>Only e0941a..e094a5. Reaching this local window is a required observation,
    /// NOT derived here. Preserve the two separate actor+f18 reads; no stability assumption.</summary>
    public static SourceMonsterCallerDecision EvaluateLocalInterval(bool? localWindowReached,bool? memberNonzero,
        int? clockReturn,int? previousF1C,int? baseFirstF18,int? baseSecondF18,int? attribute2F)
    {
        if(localWindowReached is null)return Unknown(0xe0941a,"upstream local-window reachability");
        if(!localWindowReached.Value)return Result(SourceMonsterCallerDecisionKind.NotEntered,0xe0941a,"local window not supplied as reached");
        if(memberNonzero is null)return Unknown(0xe0941e,"object member +30 presence");
        if(!memberNonzero.Value)return Result(SourceMonsterCallerDecisionKind.LocalGateFalse,0xe09425,"zero encoded member");
        if(clockReturn is null)return Unknown(0xe09431,"clock getter EAX");
        if(previousF1C is null)return Unknown(0xe0943a,"actor +f1c");
        if(baseFirstF18 is null)return Unknown(0xe0944a,"first actor +f18 read");
        if(baseSecondF18 is null)return Unknown(0xe09454,"second actor +f18 read");
        if(attribute2F is null)return Unknown(0xe0946d,"attribute 2f getter return");
        int elapsed,threshold;
        unchecked {elapsed=clockReturn.Value-previousF1C.Value;threshold=baseFirstF18.Value+(baseSecondF18.Value*attribute2F.Value)/100;}
        return new(elapsed>threshold?SourceMonsterCallerDecisionKind.MemberResolutionBoundary:SourceMonsterCallerDecisionKind.LocalGateFalse,
            0xe09495,elapsed,threshold,null,"strict signed comparison; encoded member resolution/ownership still not executed");
    }

    public static SourceMonsterCallerDecision InspectPostSelector(uint? flags1448,int? outputId)
    {
        if(flags1448 is null)return Unknown(0xe09e86,"actor flags +1448");
        if((flags1448.Value&0x4000)!=0)return Result(SourceMonsterCallerDecisionKind.BossOverrideBoundary,0xe09e98,"g_SuperBoss path can overwrite both selector outputs; not evaluated");
        if(outputId is null)return Unknown(0xe0a0a2,"signed selector output ID");
        return outputId.Value<=0?Returned(0,0xe0a0a7,"nonpositive output ID"):
            Result(SourceMonsterCallerDecisionKind.CurrentSkillComparisonBoundary,0xe0a0ad,"positive output ID; current-skill comparison precedes range lookup");
    }

    public static SourceMonsterCallerDecision InspectCurrentSkillComparison(int selectedId,int selectedLevel,
        short? currentId1390,sbyte? currentLevel1392)
    {
        if(selectedId<=0)return Returned(0,0xe0a0a7,"nonpositive output ID");
        if(currentId1390 is null)return Unknown(0xe0a0b7,"signed current WORD ID");
        if(currentId1390.Value!=selectedId)return Setter();
        if(currentLevel1392 is null)return Unknown(0xe0a0cd,"signed current BYTE level");
        return currentLevel1392.Value!=selectedLevel?Setter():Result(SourceMonsterCallerDecisionKind.RangeObservationBoundary,0xe0a100,"current signed pair matches; effective range remains an observation");
        SourceMonsterCallerDecision Setter()=>new(SourceMonsterCallerDecisionKind.CurrentSkillSetterBoundary,0xe0a0fb,selectedId,selectedLevel,null,
            "5c115e may fail; caller ignores its return. Do not substitute selected pair for current range pair");
    }

    /// <summary>56d66a's range return, conditional on supplied lookup/actor-ledger observations.
    /// attribute16EFirst/HighRead/LowRead are separate native reads, not one shared state.</summary>
    public static SourceMonsterCallerDecision EvaluateRangeReturn(bool? currentSkillLookupIsNull,int? targetIndexF00,
        int? targetMarkerEFC,int? attribute16EFirst,int? rangeAfterActorLedger,
        int? attribute16EHighRead,int? attribute16ELowRead,short? currentId1390)
    {
        if(currentSkillLookupIsNull is null)return Unknown(0x56d6b1,"current-skill lookup pointer");
        if(currentSkillLookupIsNull.Value)return Computed(0,0x56d7f6,"null current-skill lookup");
        if(targetIndexF00 is null)return Unknown(0x56d6c0,"actor +f00");
        if(targetIndexF00.Value<=0)return Computed(0,0x56d7f6,"nonpositive +f00");
        if(targetMarkerEFC is null)return Unknown(0x56d6d2,"actor +efc");
        if(targetMarkerEFC.Value==0)return Computed(0,0x56d7f6,"zero +efc");
        if(attribute16EFirst is null)return Unknown(0x56d6f2,"first attribute 16e read");
        if(rangeAfterActorLedger is null)return Unknown(attribute16EFirst.Value==0?0x56d7f2u:0x56d730u,"virtual +20 selector3 result after actor ledger cc214e");
        if(attribute16EFirst.Value==0)return Computed(rangeAfterActorLedger.Value,0x56d7f4,"unmodified return; negative is NOT clamped on this branch");
        if(attribute16EHighRead is null)return Unknown(0x56d747,"second attribute16e read for high word");
        if(attribute16ELowRead is null)return Unknown(0x56d764,"third attribute16e read for low word");
        int high=(int)(unchecked((uint)attribute16EHighRead.Value)>>16),low=attribute16ELowRead.Value&65535;
        if(high!=0&&currentId1390 is null)return Unknown(0x56d77b,"signed current WORD ID for high-word match");
        int result=rangeAfterActorLedger.Value;
        if((high==0||high==currentId1390)&&low>0)unchecked{result=(result*(low+100))/100;}
        if(result<0)result=0;
        return Computed(result,0x56d7c1,"conditional wrapped scaling then negative clamp; no live range or state claimed");
    }

    public static SourceMonsterCallerDecision InspectDistance(int? distance4CA0A4,int? range56D66A)
    {
        if(distance4CA0A4 is null)return Unknown(0xe0a12f,"signed distance helper result");
        if(range56D66A is null)return Unknown(0xe0a140,"range helper result (CURRENT skill pair)");
        return distance4CA0A4.Value<range56D66A.Value?Result(SourceMonsterCallerDecisionKind.SkillLookupBoundary,0xe0a152,"strict distance<range; SELECTED ID/level lookup follows"):
            Returned(0,0xe0a14c,"distance equal to or greater than range");
    }

    /// <summary>Post-lookup local gates only. typeSelector4 and validObjectSelector1 are
    /// observed effective getter results, NOT substituted table seeds. No command is built.</summary>
    public static SourceMonsterCallerDecision InspectSelectedSkill(bool? selectedLookupIsNull,int? typeSelector4,
        int? actorAction140,int? validObjectSelector1)
    {
        if(selectedLookupIsNull is null)return Unknown(0xe0a178,"selected-skill lookup pointer");
        if(selectedLookupIsNull.Value)return Returned(1,0xe0a17d,"null skill still returns1 WITHOUT command");
        if(typeSelector4 is null)return Unknown(0xe0a19d,"effective base selector4");
        if(typeSelector4.Value is 3 or 25)return Returned(1,0xe0a1e2,"type3/25 rejection still returns1 WITHOUT command");
        if(typeSelector4.Value==0)
        {
            if(actorAction140 is null)return Unknown(0xe0a1c3,"actor action +140");
            if(actorAction140.Value==7)return Returned(1,0xe0a1e2,"type0/action7 rejection still returns1 WITHOUT command");
        }
        if(validObjectSelector1 is null)return Unknown(0xe0a205,"effective level selector1 (ValidObject seed, not TargetType)");
        bool self=(validObjectSelector1.Value&2)!=0;
        return Result(self?SourceMonsterCallerDecisionKind.SelfCommandBoundary:SourceMonsterCallerDecisionKind.OtherCommandBoundary,
            self?0xe0a268u:0xe0a2c4u,"source would call command3 with this/other UID; call unexecuted, return ignored, not cast success");
    }

    public static SourceMonsterCallerDecision ComputeBossAttributeRatio(int? attribute2,int? attribute1)
    {
        if(attribute2 is null)return Unknown(0xe09eb4,"attribute2 getter return");
        if(attribute1 is null)return Unknown(0xe09ed1,"attribute1 getter return");
        if(attribute1.Value<=0)return Returned(0,0xe09f2c,"nonpositive denominator exits caller");
        int ratio;unchecked{ratio=attribute1.Value>10000?attribute2.Value/(attribute1.Value/100):(attribute2.Value*100)/attribute1.Value;}
        return Computed(ratio,0xe09f34,"exact two-branch scaling only; g_SuperBoss and later byte write not executed");
    }
    private static SourceMonsterCallerDecision Unknown(uint pc,string name)=>new(SourceMonsterCallerDecisionKind.Unavailable,pc,null,null,null,"Unavailable: "+name);
    private static SourceMonsterCallerDecision Result(SourceMonsterCallerDecisionKind kind,uint pc,string detail)=>new(kind,pc,null,null,null,detail);
    private static SourceMonsterCallerDecision Computed(int value,uint pc,string detail)=>new(SourceMonsterCallerDecisionKind.ComputedValue,pc,value,null,null,detail);
    private static SourceMonsterCallerDecision Returned(int value,uint pc,string detail)=>new(value==0?SourceMonsterCallerDecisionKind.NativeReturnZero:SourceMonsterCallerDecisionKind.NativeReturnOneWithoutCommand,pc,null,null,value,detail);
}
