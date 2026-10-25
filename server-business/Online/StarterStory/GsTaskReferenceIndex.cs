using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.RegularExpressions;
namespace Jianxia2.BusinessHost.StarterStory;

internal sealed record GsTaskReferenceToken(string RawToken,int CharacterOffset,int CharacterLength,
    int? SourceId,string Resolution,IReadOnlyList<GsTaskSourceRow> CandidateRows);
internal sealed record GsTaskReferenceExpression(string Phase,string TargetTable,string? RawExpression,
    string SyntaxStatus,IReadOnlyList<GsTaskReferenceToken> Tokens)
{
    // Zero-based original main-row cell; -1 only for callers constructing legacy records.
    internal int SourceColumn {get;init;} = -1;
    internal GsTaskExpressionSyntax SyntaxTree {get;init;} = GsTaskExpressionSyntax.Parse(RawExpression);
}
internal sealed record GsTaskReferenceEntry(GsTaskSourceRow MainRow,
    IReadOnlyList<GsTaskReferenceExpression> Expressions,IReadOnlyList<GsTaskSourceRow> DialogRows);

// Read-only authoring lookup, not a condition evaluator or runtime permission.
// All duplicate rows, expression text and lexical token positions survive unchanged.
internal sealed class GsTaskReferenceIndex
{
    private readonly IReadOnlyDictionary<(string Table,int Id),IReadOnlyList<GsTaskSourceRow>> rows;
    internal IReadOnlyList<GsTaskReferenceEntry> Tasks {get;}
    internal IReadOnlyList<GsTaskSourceRow> FindRows(string table,int id) =>
        rows.TryGetValue((table,id),out var found)?found:Array.Empty<GsTaskSourceRow>();
    internal IReadOnlyList<GsTaskSourceRow> FindDialogRows(int taskId,string kind) =>
        Array.AsReadOnly(FindRows("dialog",taskId).Where(r=>r.Cells.Count>1&&r.Cells[1]==kind).ToArray());
    internal GsTaskReferenceIndex(IReadOnlyDictionary<string,IReadOnlyList<GsTaskSourceRow>> tables)
    {
        rows=new ReadOnlyDictionary<(string,int),IReadOnlyList<GsTaskSourceRow>>(tables
            .SelectMany(t=>t.Value.Select(r=>(Table:t.Key,Row:r)))
            .GroupBy(x=>(x.Table,x.Row.Id)).ToDictionary(g=>g.Key,
                g=>(IReadOnlyList<GsTaskSourceRow>)Array.AsReadOnly(g.Select(x=>x.Row).ToArray())));
        var tasks=new List<GsTaskReferenceEntry>();
        foreach(var main in tables["main"])
        {
            var expressions=new List<GsTaskReferenceExpression>();
            foreach(var (phase,column,target) in new[]{("acceptConditions",5,"condition"),("finishConditions",6,"condition"),
                ("acceptActions",7,"prize"),("finishRewards",8,"prize"),("cancelActions",13,"prize")})
            {
                string? raw=main.Cells.Count>column?main.Cells[column]:null;
                string syntax=raw is null?"missing-cell":raw.Length==0?"empty":
                    Regex.IsMatch(raw,@"\A[0-9]+(?:&[0-9]+)*\z",RegexOptions.CultureInvariant)?"conjunction-syntax-only-not-admission":"uninterpreted-expression-not-admission";
                var tokens=new List<GsTaskReferenceToken>();
                foreach(Match token in Regex.Matches(raw??"","[0-9]+",RegexOptions.CultureInvariant))
                {
                    int? id=int.TryParse(token.Value,NumberStyles.None,CultureInfo.InvariantCulture,out int parsed)&&parsed>0?parsed:null;
                    var found=id is int valid?FindRows(target,valid):Array.Empty<GsTaskSourceRow>();
                    string resolution=id is null?"invalid-id":found.Count==0?"missing-source-row":found.Count==1?"one-source-row-not-admission":"ambiguous-source-rows";
                    tokens.Add(new(token.Value,token.Index,token.Length,id,resolution,found));
                }
                expressions.Add(new(phase,target,raw,syntax,tokens.AsReadOnly()) { SourceColumn=column });
            }
            tasks.Add(new(main,expressions.AsReadOnly(),FindRows("dialog",main.Id)));
        }
        Tasks=tasks.AsReadOnly();
    }
}


// Configuration inspection only. These types are deliberately not runtime conditions/actions.
internal sealed record GsTaskSourceInteger(string? Raw,int? Value,string Status);
internal sealed record GsKillTriggerDefinition(int Line,int Id,IReadOnlyList<string> RawCells,
    GsTaskSourceInteger EventType,GsTaskSourceInteger TriggerType,string? TargetName,
    GsTaskSourceInteger TargetMap,GsTaskSourceInteger TotalCount,string? ScriptFile,string? ScriptFunction,
    string? NativeEffectiveTargetNameHex,bool NativeTargetNameTruncated);
internal sealed record GsTaskTriggerReference(GsTaskSourceRow PrizeRow,GsTaskSourceInteger Type,
    GsTaskSourceInteger DefinitionId,string Resolution,IReadOnlyList<GsKillTriggerDefinition> Candidates);
internal sealed record GsTaskKillerSource(GsTaskSourceRow ConditionRow,string? TargetName,
    GsTaskSourceInteger RequestedCount,string RuntimeStatus);

internal sealed class GsKillTriggerCatalog
{
    internal const string SourceSha256="76b956bed14bb5b14b5423299d73b355f2c1c991264ba53f81995797f8e1084d";
    internal const string SourceGitBlob="aabc2615c8aa400ac35fd0336a11505834ff2afb";
    internal IReadOnlyList<GsKillTriggerDefinition> Definitions {get;}
    // Includes header and nonnumeric rows; no source cells or duplicate candidates disappear.
    internal IReadOnlyList<IReadOnlyList<string>> SourceRows {get;}
    private readonly IReadOnlyDictionary<int,IReadOnlyList<GsKillTriggerDefinition>> byId;
    private GsKillTriggerCatalog(List<GsKillTriggerDefinition> definitions,List<IReadOnlyList<string>> sourceRows)
    {
        Definitions=definitions.AsReadOnly();SourceRows=sourceRows.AsReadOnly();
        byId=new ReadOnlyDictionary<int,IReadOnlyList<GsKillTriggerDefinition>>(definitions.GroupBy(x=>x.Id)
            .ToDictionary(x=>x.Key,x=>(IReadOnlyList<GsKillTriggerDefinition>)Array.AsReadOnly(x.ToArray())));
    }
    internal IReadOnlyList<GsKillTriggerDefinition> Find(int id)=>byId.TryGetValue(id,out var rows)?rows:Array.Empty<GsKillTriggerDefinition>();
    internal static string? Cell(IReadOnlyList<string> cells,int index)=>index<cells.Count?cells[index]:null;
    internal static GsTaskSourceInteger Integer(string? text)
    {
        if(text is null)return new(null,null,"missing-cell");
        if(text.Length==0)return new(text,null,"empty-cell");
        bool lexical=text.All(char.IsAsciiDigit)||(text.Length>1&&text[0]=='-'&&text.Skip(1).All(char.IsAsciiDigit));
        return lexical&&int.TryParse(text,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out int n)
            ?new(text,n,"integer-source-value-not-admission"):new(text,null,"unsupported-integer-text");
    }
    internal static GsKillTriggerCatalog LoadFile(string path)
    {
        using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(stream.Length is <2 or >131072)throw new InvalidDataException("kill_trigger_resource_budget");
        byte[] bytes=new byte[checked((int)stream.Length)];stream.ReadExactly(bytes);
        if(stream.ReadByte()!=-1)throw new InvalidDataException("kill_trigger_resource_changed");
        return Load(bytes);
    }
    internal static GsKillTriggerCatalog Load(byte[] bytes)
    {
        if(bytes.Length is <2 or >131072)throw new InvalidDataException("kill_trigger_resource_budget");
        bytes=bytes.ToArray(); // Caller cannot mutate the parsed backing buffer.
        using var doc=System.Text.Json.JsonDocument.Parse(bytes,new System.Text.Json.JsonDocumentOptions{MaxDepth=4});
        var root=doc.RootElement;
        var names=new HashSet<string>(new[]{"schemaVersion","classification","sourceCommit","path","gitBlob","sha256","encoding","bytes","sourceBase64"},StringComparer.Ordinal);
        if(root.ValueKind!=System.Text.Json.JsonValueKind.Object)throw new InvalidDataException("kill_trigger_resource_shape");
        foreach(var property in root.EnumerateObject())if(!names.Remove(property.Name))throw new InvalidDataException("kill_trigger_resource_property");
        if(names.Count!=0||root.GetProperty("schemaVersion").GetInt32()!=1||
           root.GetProperty("classification").GetString()!="pinned-GS-kill-trigger-source"||
           root.GetProperty("sourceCommit").GetString()!="5988037fa7f800370581c30c23d3b12a37655a9c"||
           root.GetProperty("path").GetString()!="settings/trigger/kill.txt"||root.GetProperty("encoding").GetString()!="cp936"||
           root.GetProperty("bytes").GetInt32()!=63659||root.GetProperty("sha256").GetString()!=SourceSha256||root.GetProperty("gitBlob").GetString()!=SourceGitBlob)
            throw new InvalidDataException("kill_trigger_resource_identity");
        byte[] raw=Convert.FromBase64String(root.GetProperty("sourceBase64").GetString()??throw new InvalidDataException("kill_trigger_source_missing"));
        if(raw.Length!=63659||Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(raw)).ToLowerInvariant()!=SourceSha256)
            throw new InvalidDataException("kill_trigger_source_hash");
        using(var hash=System.Security.Cryptography.IncrementalHash.CreateHash(System.Security.Cryptography.HashAlgorithmName.SHA1))
        {
            hash.AppendData(System.Text.Encoding.ASCII.GetBytes("blob 63659\0"));hash.AppendData(raw);
            if(Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant()!=SourceGitBlob)throw new InvalidDataException("kill_trigger_source_blob");
        }
        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        var encoding=System.Text.Encoding.GetEncoding(936,System.Text.EncoderFallback.ExceptionFallback,System.Text.DecoderFallback.ExceptionFallback);
        string decoded=encoding.GetString(raw);
        if(!encoding.GetBytes(decoded).AsSpan().SequenceEqual(raw))throw new InvalidDataException("kill_trigger_encoding_roundtrip");
        string[] lines=decoded.Replace("\r\n","\n",StringComparison.Ordinal).Split('\n');
        if(lines.Length>4096)throw new InvalidDataException("kill_trigger_row_budget");
        var definitions=new List<GsKillTriggerDefinition>();var rows=new List<IReadOnlyList<string>>();
        for(int i=0;i<lines.Length;i++)
        {
            var cells=Array.AsReadOnly(lines[i].Split('\t'));rows.Add(cells);
            if(i==0&&!cells.SequenceEqual(new[]{"ID","EventType","TriggerType","TargetName","TargetMap","TotalCount","ScriptFile","ScriptFunc"}))
                throw new InvalidDataException("kill_trigger_header");
            var id=Integer(Cell(cells,0));if(id.Value is not int key||key<0)continue;
            string? target=Cell(cells,3);byte[]? targetBytes=target is null?null:encoding.GetBytes(target);
            // Preserve bytes, not a fabricated/replacement-decoded string if truncation splits CP936.
            string? effective=targetBytes is null?null:Convert.ToHexString(targetBytes.AsSpan(0,Math.Min(31,targetBytes.Length))).ToLowerInvariant();
            definitions.Add(new(i+1,key,cells,Integer(Cell(cells,1)),Integer(Cell(cells,2)),target,
                Integer(Cell(cells,4)),Integer(Cell(cells,5)),Cell(cells,6),Cell(cells,7),effective,targetBytes?.Length>31));
        }
        if(definitions.Count!=800)throw new InvalidDataException("kill_trigger_definition_count");
        return new(definitions,rows);
    }
}

internal sealed class GsTaskProgressSourceIndex
{
    internal GsKillTriggerCatalog KillDefinitions {get;}
    internal IReadOnlyList<GsTaskTriggerReference> TriggerReferences {get;}
    internal IReadOnlyList<GsTaskKillerSource> KillerConditions {get;}
    internal GsTaskProgressSourceIndex(IReadOnlyDictionary<string,IReadOnlyList<GsTaskSourceRow>> tables,GsKillTriggerCatalog definitions)
    {
        KillDefinitions=definitions;
        var triggers=new List<GsTaskTriggerReference>();var killers=new List<GsTaskKillerSource>();
        foreach(var row in tables["prize"].Where(r=>GsKillTriggerCatalog.Cell(r.Cells,1)=="Trigger"))
        {
            var type=GsKillTriggerCatalog.Integer(GsKillTriggerCatalog.Cell(row.Cells,2));
            var id=GsKillTriggerCatalog.Integer(GsKillTriggerCatalog.Cell(row.Cells,3));
            IReadOnlyList<GsKillTriggerDefinition> candidates=type.Value==0&&id.Value is int key?definitions.Find(key):Array.Empty<GsKillTriggerDefinition>();
            string status=type.Value is null?"unsupported-trigger-type-text":type.Value!=0?"trigger-type-not-indexed":
                id.Value is null?"unsupported-trigger-definition-id":candidates.Count==0?"missing-kill-definition":
                candidates.Count==1?"one-kill-definition-not-admission":"duplicate-kill-definitions-no-selected-winner";
            triggers.Add(new(row,type,id,status,candidates));
        }
        foreach(var row in tables["condition"].Where(r=>GsKillTriggerCatalog.Cell(r.Cells,1)=="Killer"))
            killers.Add(new(row,GsKillTriggerCatalog.Cell(row.Cells,2),GsKillTriggerCatalog.Integer(GsKillTriggerCatalog.Cell(row.Cells,3)),
                "unsupported-runtime-no-name-join-or-kill-receipt"));
        TriggerReferences=triggers.AsReadOnly();KillerConditions=killers.AsReadOnly();
    }
}
