using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessHost;

public enum SourceDropIniValueStatus { NativeDefault, ParsedInteger, Ambiguous, Unsupported }
public sealed record SourceDropIniEntry(int Line, string Section, string Key, string RawValue);
public sealed record SourceDropIniInteger(string Section, string Key, int NativeDefault,
    SourceDropIniValueStatus Status, int? Value, IReadOnlyList<SourceDropIniEntry> Occurrences);
public sealed record SourceDropIniRow(int SectionNumber, SourceDropIniInteger Genre,
    SourceDropIniInteger Detail, SourceDropIniInteger Particular, SourceDropIniInteger RandRate);
public sealed record SourceDropIniSelection(uint State, uint Draw, int RowIndex, SourceDropIniRow? Row);

/// <summary>Bounded source-data projection. A selected tuple is not an item or a grant.</summary>
public sealed class SourceMonsterDropIniConfiguration
{
    public SourceMonsterReferenceContentResult Reference { get; }
    public string? RawText { get; }
    public IReadOnlyList<SourceDropIniEntry> Entries { get; }
    public IReadOnlyDictionary<string, SourceDropIniInteger> Main { get; }
    public IReadOnlyList<SourceDropIniRow> Rows { get; }
    public IReadOnlyList<string> UnsupportedReasons { get; }
    public bool ArithmeticAvailable => UnsupportedReasons.Count == 0 && Rows.Count > 0;
    public bool RuntimeEnabled => false;
    public string ExecutionUnsupportedReason => "native_drop_eligibility_rng_ownership_item_transaction_and_money_magic_evaluation_not_bound";
    internal SourceMonsterDropIniConfiguration(SourceMonsterReferenceContentResult reference, string? text,
        List<SourceDropIniEntry> entries, Dictionary<string, SourceDropIniInteger> main,
        List<SourceDropIniRow> rows, List<string> issues)
    { Reference=reference;RawText=text;Entries=entries.AsReadOnly();Main=new ReadOnlyDictionary<string,SourceDropIniInteger>(main);Rows=rows.AsReadOnly();UnsupportedReasons=issues.AsReadOnly(); }
    public SourceDropIniSelection CalculateSelection(uint suppliedState)
    {
        if(!ArithmeticAvailable)throw new InvalidOperationException("source_drop_ini_arithmetic_unavailable");
        var draw=SourceMonsterDropSelection.Draw(suppliedState,unchecked((uint)Main["RandRange"].Value!.Value));
        int index=SourceMonsterDropSelection.SelectRow(Rows.Select(r=>r.RandRate.Value!.Value).ToArray(),draw.Draw);
        return new(draw.State,draw.Draw,index,index<0?null:Rows[index]);
    }
}

public static class SourceMonsterDropIniReader
{
    public static SourceMonsterDropIniConfiguration ReadDropTable(this SourceMonsterReferencedContent content,
        SourceMonsterConfiguration configuration,string sourceRowId)
    {
        ArgumentNullException.ThrowIfNull(content);
        return ReadReference(content.ReadTemplateReference(configuration,sourceRowId,37));
    }

    // This view does not confer provenance on a caller-created reference record.
    public static SourceMonsterDropIniConfiguration ReadReference(SourceMonsterReferenceContentResult reference)
    {
        ArgumentNullException.ThrowIfNull(reference);
        var entries=new List<SourceDropIniEntry>();var main=new Dictionary<string,SourceDropIniInteger>(StringComparer.Ordinal);
        var rows=new List<SourceDropIniRow>();var issues=new List<string>();string? text=null;
        SourceMonsterDropIniConfiguration Finish()=>new(reference,text,entries,main,rows,issues);
        if(reference.Status!=SourceMonsterReferenceContentStatus.VerifiedContentUnsupportedExecution||reference.Content is not {} file)
        {issues.Add("reference_content_unavailable_or_not_referenced");return Finish();}
        if(file.Bytes is <1 or >SourceMonsterReferencedContent.MaximumFileBytes||
            file.ContentBase64 is null||file.ContentBase64.Length>4*((SourceMonsterReferencedContent.MaximumFileBytes+2)/3))
            throw new InvalidDataException("source_drop_ini_content_budget");
        byte[] bytes=file.CopyRawBytes();
        if(bytes.Length!=file.Bytes||bytes.Length>SourceMonsterReferencedContent.MaximumFileBytes||
            Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=file.Sha256||reference.RawReference!=file.RawReference)
            throw new InvalidDataException("source_drop_ini_content_identity");
        if(bytes.Any(b=>b==0||b>127)){issues.Add("new_ascii_no_nul_projection_domain");return Finish();}
        text=Encoding.ASCII.GetString(bytes);
        string section="MAIN";var sections=new List<string>();int line=0;
        foreach(string raw in text.Replace("\r\n","\n",StringComparison.Ordinal).Replace('\r','\n').Split('\n'))
        {
            line++;
            if(raw.Length==0)continue;
            if(raw[0]=='[')
            {
                if(raw.Length is <3 or >63||raw[^1]!=']'||raw[1..^1].Any(c=>!NameCharacter(c)))
                {issues.Add("unsupported_section_syntax:"+line);continue;}
                section=raw[1..^1];sections.Add(section);continue;
            }
            // Native f5713a ignores lines whose first byte is not in this key-start set.
            if(!NameCharacter(raw[0]))continue;
            int equals=raw.IndexOf('=');
            if(equals<1||equals>63){issues.Add("unsupported_key_syntax:"+line);continue;}
            entries.Add(new(line,section,raw[..equals],raw[(equals+1)..]));
            if(entries.Count>16384){issues.Add("new_entry_budget");return Finish();}
        }
        if(issues.Count>0)return Finish(); // Do not attribute typed fields across unsupported syntax.
        foreach(var group in sections.GroupBy(s=>NativeHash("["+s+"]")))
            if(group.Count()>1)issues.Add("duplicate_or_colliding_sections_preserved");
        var byHash=entries.GroupBy(e=>(NativeHash("["+e.Section+"]"),NativeHash(e.Key))).ToDictionary(g=>g.Key,g=>g.ToArray());
        SourceDropIniInteger Read(string s,string key,int fallback)
        {
            uint sh=NativeHash("["+s+"]"),kh=NativeHash(key);
            var candidates=byHash.GetValueOrDefault((sh,kh))??Array.Empty<SourceDropIniEntry>();
            if(candidates.Length==0)return new(s,key,fallback,SourceDropIniValueStatus.NativeDefault,fallback,Array.AsReadOnly(candidates));
            if(candidates.Length!=1||candidates[0].Section!=s||candidates[0].Key!=key)
            {issues.Add("ambiguous_key:"+s+":"+key);return new(s,key,fallback,SourceDropIniValueStatus.Ambiguous,null,Array.AsReadOnly(candidates));}
            // Native getter copies at most31 bytes, NUL-terminates and calls atoi.
            // This bounded projection admits only complete signed-decimal/empty copied values.
            string value=candidates[0].RawValue;value=value[..Math.Min(31,value.Length)];
            bool good=value.Length==0||int.TryParse(value,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out _);
            if(!good){issues.Add("unsupported_integer:"+s+":"+key);return new(s,key,fallback,SourceDropIniValueStatus.Unsupported,null,Array.AsReadOnly(candidates));}
            int parsed=value.Length==0?0:int.Parse(value,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture);
            return new(s,key,fallback,SourceDropIniValueStatus.ParsedInteger,parsed,Array.AsReadOnly(candidates));
        }
        foreach(var pair in new[]{("Count",0),("RandRange",0),("MagicRate",0),("MoneyRate",20),("MoneyScale",50),
            ("MinItemLevelScale",20),("MaxItemLevelScale",10),("MinItemLevel",1),("MaxItemLevel",10)})main.Add(pair.Item1,Read("Main",pair.Item1,pair.Item2));
        if(main["Count"].Value is not int count){issues.Add("count_unresolved");return Finish();}
        if(count<=0){issues.Add("native_loader_count_nonpositive");return Finish();}
        if(count>4096){issues.Add("new_projection_row_budget");return Finish();}
        for(int i=1;i<=count;i++)
        {
            string s=i.ToString(CultureInfo.InvariantCulture);
            rows.Add(new(i,Read(s,"Genre",0),Read(s,"Detail",0),Read(s,"Particular",0),Read(s,"RandRate",0)));
        }
        return Finish();
    }
    private static bool NameCharacter(char c)=>char.IsAsciiLetterOrDigit(c)||c is '$' or '.' or '_' or '-';
    // f5744e, ASCII subset. Hash collisions are preserved as ambiguity, never a winner.
    private static uint NativeHash(string text)
    {
        uint hash=0;
        unchecked {for(int i=0;i<text.Length;i++){uint n=hash+(uint)(text[i]*(i+1));if(n>=0x8000000b)n-=0x8000000b;hash=0u-n*17u;}}
        return hash^0x12345678u;
    }
}
