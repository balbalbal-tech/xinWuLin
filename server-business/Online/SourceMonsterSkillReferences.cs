using Jianxia2.BusinessHost.ActiveSkills;
using System.Text.Json;

namespace Jianxia2.BusinessHost;

public enum SourceMonsterSkillIntegerStatus { EmptyCellDefaultZero, ParsedBoundedAtoi, Unsupported }
public sealed record SourceMonsterSkillInteger(SourceMonsterFieldConfiguration Field,SourceMonsterSkillIntegerStatus Status,
    string CopiedText,int? IntegerValue,int? StoredValue,int StorageBits)
{
    public bool RuntimeEnabled=>false;
    public string? UnsupportedReason=>Status==SourceMonsterSkillIntegerStatus.Unsupported?"new_ascii_no_nul_4096_byte_and_int32_atoi_projection_domain":null;
}
public enum SourceMonsterSkillMatchStatus { UnsupportedId, NoPositiveMasterKey, MissingMasterId, UniqueMasterId }
public sealed record SourceMonsterSkillCandidate(int SourceSkillId,string Name,int? MaxLevel,int SourceLine,
    string RawRowSha256,IReadOnlyList<string> Columns,IReadOnlyList<string> Cells);
public sealed record SourceMonsterSkillMatch(int? Id,SourceMonsterSkillMatchStatus Status,IReadOnlyList<SourceMonsterSkillCandidate> Candidates);
public sealed record SourceMonsterSkillSlot(int Slot,SourceMonsterSkillInteger Id,SourceMonsterSkillInteger Level,
    SourceMonsterSkillInteger RawChance,SourceMonsterSkillMatch DeclaredIntegerMatch,SourceMonsterSkillMatch NativeStoredIdMatch)
{
    public bool RuntimeEnabled=>false;
    public string UnsupportedReason=>"reference_only_ai_selection_chance_units_cast_admission_and_level_execution_not_bound";
}
public sealed record SourceMonsterSkillReferences(SourceMonsterBehaviorConfiguration Behavior,JsonElement MasterSource,IReadOnlyList<SourceMonsterSkillSlot> Slots)
{
    public bool RuntimeEnabled=>false;
    public string MasterIdentityPolicy=>"existing_SourceSkillConfiguration_and_coverage_identity_checks_duplicate_ids_rejected_not_first_match";
}

public static class SourceMonsterSkillReferenceReader
{
    public static SourceMonsterSkillReferences ReadTemplateSkills(this SourceMonsterConfiguration configuration,string sourceRowId)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        return configuration.ReadBehavior(sourceRowId).ReadSkillReferences();
    }
    // Lexical entry point retains its supplied fields; only ReadTemplateSkills certifies imported row ownership.
    public static SourceMonsterSkillReferences ReadSkillReferences(this SourceMonsterBehaviorConfiguration behavior)
    {
        ArgumentNullException.ThrowIfNull(behavior);
        if(behavior.Fields.Count!=54)throw new InvalidDataException("source_monster_skill_width");
        var master=SourceSkillConfiguration.Current;
        var source=(master.Coverage??throw new InvalidDataException("source_skill_coverage_missing")).Document.GetProperty("source");
        if(source.GetProperty("repository").GetString()!="balbalbal-tech/gs"||source.GetProperty("commit").GetString()!=behavior.SourceRevisionSha1)
            throw new InvalidDataException("source_monster_skill_revision");
        var slots=new List<SourceMonsterSkillSlot>();
        for(int slot=0;slot<4;slot++)
        {
            int index=25+slot*3;
            string[] suffixes=["编号","等级","几率"];
            for(int n=0;n<3;n++)if(behavior.Fields[index+n].ColumnIndex!=index+n||behavior.Fields[index+n].Header!=$"技能{slot+1}{suffixes[n]}")
                throw new InvalidDataException("source_monster_skill_header");
            var id=ReadInteger(behavior.Fields[index],16);var level=ReadInteger(behavior.Fields[index+1],16);var chance=ReadInteger(behavior.Fields[index+2],8);
            slots.Add(new(slot+1,id,level,chance,Match(id.IntegerValue),Match(id.StoredValue)));
        }
        return new(behavior,source.Clone(),slots.AsReadOnly());
        SourceMonsterSkillMatch Match(int? id)
        {
            if(id is null)return new(null,SourceMonsterSkillMatchStatus.UnsupportedId,Array.Empty<SourceMonsterSkillCandidate>());
            if(id<=0)return new(id,SourceMonsterSkillMatchStatus.NoPositiveMasterKey,Array.Empty<SourceMonsterSkillCandidate>());
            var candidate=master.Find(id.Value);
            if(candidate is null)return new(id,SourceMonsterSkillMatchStatus.MissingMasterId,Array.Empty<SourceMonsterSkillCandidate>());
            return new(id,SourceMonsterSkillMatchStatus.UniqueMasterId,Array.AsReadOnly(new[]{new SourceMonsterSkillCandidate(candidate.SourceSkillId,candidate.Name,candidate.MaxLevel,candidate.SourceLine,candidate.RawRowSha256,master.Columns,candidate.Cells)}));
        }
    }
    public static SourceMonsterSkillInteger ReadInteger(SourceMonsterFieldConfiguration field,int storageBits)
    {
        ArgumentNullException.ThrowIfNull(field);
        if(storageBits is not (8 or 16))throw new ArgumentOutOfRangeException(nameof(storageBits));
        string raw=field.RawValue;ArgumentNullException.ThrowIfNull(raw);
        if(raw.Length>4096||raw.Any(c=>c>127||c=='\0'))return new(field,SourceMonsterSkillIntegerStatus.Unsupported,"",null,null,storageBits);
        string copied=raw[..Math.Min(31,raw.Length)];
        int i=0;while(i<copied.Length&&copied[i] is ' ' or '\t' or '\r' or '\n' or '\v' or '\f')i++;
        bool negative=false;if(i<copied.Length&&copied[i] is '+' or '-')negative=copied[i++]=='-';
        long value=0,limit=negative?2147483648L:int.MaxValue;
        while(i<copied.Length&&copied[i]>='0'&&copied[i]<='9')
        {int digit=copied[i++]-'0';if(value>(limit-digit)/10)return new(field,SourceMonsterSkillIntegerStatus.Unsupported,copied,null,null,storageBits);value=value*10+digit;}
        int parsed=(int)(negative?-value:value);int stored=storageBits==8?unchecked((byte)parsed):unchecked((ushort)parsed);
        return new(field,raw.Length==0?SourceMonsterSkillIntegerStatus.EmptyCellDefaultZero:SourceMonsterSkillIntegerStatus.ParsedBoundedAtoi,copied,parsed,stored,storageBits);
    }
}
