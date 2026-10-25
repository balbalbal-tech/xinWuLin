using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;

namespace Jianxia2.BusinessHost;

public sealed record SourceBossSkillDeclaration(int SectionNumber,SourceDropIniInteger SkillId,SourceDropIniInteger SkillLevel,
    int? StoredSkillId,int? StoredSkillLevel,SourceMonsterSkillMatch DeclaredIntegerMatch,SourceMonsterSkillMatch StoredIdMatch)
{ public bool RuntimeEnabled=>false; }
public sealed record SourceBossSkillReferences(SourceMonsterReferenceContentResult Reference,string? BytePreservingText,
    IReadOnlyList<SourceDropIniEntry> Entries,SourceDropIniInteger? SpringTypeNum,
    IReadOnlyList<SourceBossSkillDeclaration> Declarations,IReadOnlyList<string> UnsupportedReasons,JsonElement? MasterSource)
{
    public bool RuntimeEnabled=>false;
    public string Scope=>"SpringN_SkillId_SkillLevel_declarations_only_not_trigger_target_or_cast_authority";
}

public static class SourceBossSkillReferenceReader
{
    public static SourceBossSkillReferences ReadBossSkills(this SourceMonsterReferencedContent content,SourceMonsterConfiguration configuration,string sourceRowId)
    {
        ArgumentNullException.ThrowIfNull(content);
        return ReadReference(content.ReadTemplateReference(configuration,sourceRowId,46));
    }
    // Caller-created reference records are not certified as NPC ownership by this entry point.
    public static SourceBossSkillReferences ReadReference(SourceMonsterReferenceContentResult reference)
    {
        ArgumentNullException.ThrowIfNull(reference);
        var entries=new List<SourceDropIniEntry>();var declarations=new List<SourceBossSkillDeclaration>();var issues=new List<string>();
        SourceDropIniInteger? count=null;string? text=null;JsonElement? source=null;
        SourceBossSkillReferences Finish()=>new(reference,text,entries.AsReadOnly(),count,declarations.AsReadOnly(),issues.AsReadOnly(),source);
        if(reference.Status!=SourceMonsterReferenceContentStatus.VerifiedContentUnsupportedExecution||reference.Content is not {} file)
        {issues.Add("reference_content_unavailable_or_not_referenced");return Finish();}
        if(file.Bytes is <1 or >SourceMonsterReferencedContent.MaximumFileBytes||file.ContentBase64 is null||file.ContentBase64.Length>4*((SourceMonsterReferencedContent.MaximumFileBytes+2)/3))
            throw new InvalidDataException("source_boss_ini_content_budget");
        byte[] bytes=file.CopyRawBytes();
        if(bytes.Length!=file.Bytes||Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=file.Sha256||reference.RawReference!=file.RawReference)
            throw new InvalidDataException("source_boss_ini_content_identity");
        if(bytes.Contains((byte)0)){issues.Add("new_no_nul_projection_domain");return Finish();}
        // One character per original byte: preserves GBK comments/values without claiming text decoding.
        text=Encoding.Latin1.GetString(bytes);string section="MAIN";var sections=new List<string>();int line=0;
        foreach(string raw in text.Replace("\r\n","\n",StringComparison.Ordinal).Replace('\r','\n').Split('\n'))
        {
            line++;if(raw.Length==0)continue;
            if(raw[0]=='[')
            {
                if(raw.Length is <3 or >63||raw[^1]!=']'||raw[1..^1].Any(c=>!NameCharacter(c)))
                {issues.Add("unsupported_section_syntax:"+line);continue;}
                section=raw[1..^1];sections.Add(section);continue;
            }
            if(!NameCharacter(raw[0]))continue;
            int equals=raw.IndexOf('=');
            if(equals<1||equals>63||raw[..equals].Any(c=>c>127))
            {issues.Add("unsupported_key_syntax:"+line);continue;}
            entries.Add(new(line,section,raw[..equals],raw[(equals+1)..]));
            if(entries.Count>16384){issues.Add("new_entry_budget");return Finish();}
        }
        if(issues.Count>0)return Finish();
        foreach(var group in sections.GroupBy(s=>NativeHash("["+s+"]")))
            if(group.Count()>1)issues.Add("duplicate_or_colliding_sections_preserved");
        var byHash=entries.GroupBy(e=>(NativeHash("["+e.Section+"]"),NativeHash(e.Key))).ToDictionary(g=>g.Key,g=>g.ToArray());
        SourceDropIniInteger Read(string s,string key)
        {
            var candidates=byHash.GetValueOrDefault((NativeHash("["+s+"]"),NativeHash(key)))??Array.Empty<SourceDropIniEntry>();
            if(candidates.Length==0)return new(s,key,0,SourceDropIniValueStatus.NativeDefault,0,Array.AsReadOnly(candidates));
            if(candidates.Length!=1||candidates[0].Section!=s||candidates[0].Key!=key)
            {issues.Add("ambiguous_key:"+s+":"+key);return new(s,key,0,SourceDropIniValueStatus.Ambiguous,null,Array.AsReadOnly(candidates));}
            // Same 31-byte/atoi contract as the recovered table getter; reuse the bounded pure parser.
            var value=SourceMonsterSkillReferenceReader.ReadInteger(new(file.Sha256+":"+s+":"+key,-1,key,candidates[0].RawValue,SourceMonsterValueState.Opaque,null),16);
            if(value.IntegerValue is not int parsed)
            {issues.Add("unsupported_integer:"+s+":"+key);return new(s,key,0,SourceDropIniValueStatus.Unsupported,null,Array.AsReadOnly(candidates));}
            return new(s,key,0,SourceDropIniValueStatus.ParsedInteger,parsed,Array.AsReadOnly(candidates));
        }
        count=Read("Main","SpringTypeNum");
        if(count.Value is not int n){issues.Add("count_unresolved");return Finish();}
        if(n>96){issues.Add("new_projection_count96_fence_native_only_logs_and_continues");return Finish();}
        var master=SourceSkillConfiguration.Current;
        source=(master.Coverage??throw new InvalidDataException("source_skill_coverage_missing")).Document.GetProperty("source").Clone();
        if(source.Value.GetProperty("repository").GetString()!="balbalbal-tech/gs"||source.Value.GetProperty("commit").GetString()!=SourceMonsterReferencedContent.EvidenceRevision)
            throw new InvalidDataException("source_boss_skill_master_revision");
        bool ambiguousSections=issues.Contains("duplicate_or_colliding_sections_preserved");
        for(int i=1;i<=n;i++)
        {
            string s="Spring"+i.ToString(CultureInfo.InvariantCulture);var id=Read(s,"SkillId");var level=Read(s,"SkillLevel");
            int? storedId=id.Value is int x?unchecked((ushort)x):null,storedLevel=level.Value is int y?unchecked((ushort)y):null;
            // Duplicate section precedence is unknown: retain declarations but suppress candidate choices.
            declarations.Add(new(i,id,level,storedId,storedLevel,Match(ambiguousSections?null:id.Value),Match(ambiguousSections?null:storedId)));
        }
        return Finish();
        SourceMonsterSkillMatch Match(int? id)
        {
            if(id is null)return new(null,SourceMonsterSkillMatchStatus.UnsupportedId,Array.Empty<SourceMonsterSkillCandidate>());
            if(id<=0)return new(id,SourceMonsterSkillMatchStatus.NoPositiveMasterKey,Array.Empty<SourceMonsterSkillCandidate>());
            var candidate=master.Find(id.Value);
            if(candidate is null)return new(id,SourceMonsterSkillMatchStatus.MissingMasterId,Array.Empty<SourceMonsterSkillCandidate>());
            return new(id,SourceMonsterSkillMatchStatus.UniqueMasterId,Array.AsReadOnly(new[]{new SourceMonsterSkillCandidate(candidate.SourceSkillId,candidate.Name,candidate.MaxLevel,candidate.SourceLine,candidate.RawRowSha256,master.Columns,candidate.Cells)}));
        }
    }
    private static bool NameCharacter(char c)=>char.IsAsciiLetterOrDigit(c)||c is '$' or '.' or '_' or '-';
    private static uint NativeHash(string text)
    {
        uint hash=0;
        unchecked{for(int i=0;i<text.Length;i++){uint n=hash+(uint)(text[i]*(i+1));if(n>=0x8000000b)n-=0x8000000b;hash=0u-n*17u;}}
        return hash^0x12345678u;
    }
}
