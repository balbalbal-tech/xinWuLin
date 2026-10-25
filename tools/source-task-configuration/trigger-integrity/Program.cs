// Source-schema verification only. No evaluator, server, listener or game loop.
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.StarterStory;
if(args.Length!=3)throw new ArgumentException("Expected source-kill-trigger resource, pinned condition.txt, pinned prize.txt");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var encoding=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
var tables=new Dictionary<string,IReadOnlyList<GsTaskSourceRow>>();
var hashes=new Dictionary<string,string>();
foreach(var (name,path) in new[]{("condition",args[1]),("prize",args[2])})
{
    if(new FileInfo(path).Length>2_000_000)throw new InvalidDataException("source_budget");byte[] raw=File.ReadAllBytes(path);
    hashes[name]=Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant();
    string expected=name=="condition"?"07142c8fc043276b71d4c61b16cfaadc86f86006f7c07672938e90ecc93af025":"2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f";
    if(hashes[name]!=expected)throw new InvalidDataException("task_source_hash");
    var rows=new List<GsTaskSourceRow>();string[] lines=encoding.GetString(raw).Replace("\r\n","\n",StringComparison.Ordinal).Split('\n');
    for(int i=0;i<lines.Length;i++){var cells=Array.AsReadOnly(lines[i].Split('\t'));if(GsKillTriggerCatalog.Integer(cells[0]).Value is int id)rows.Add(new(name,i+1,id,cells,"original-gs-pinned"));}
    tables[name]=rows.AsReadOnly();
}
var catalog=GsKillTriggerCatalog.LoadFile(args[0]);var index=new GsTaskProgressSourceIndex(tables,catalog);
foreach(var group in catalog.Definitions.GroupBy(r=>r.Id))if(!group.SequenceEqual(catalog.Find(group.Key)))throw new InvalidDataException("duplicate_rows_lost");
foreach(var row in catalog.Definitions)
{
    if(!row.RawCells.SequenceEqual(catalog.SourceRows[row.Line-1]))throw new InvalidDataException("source_line_changed");
    byte[] bytes=encoding.GetBytes(row.TargetName??"");if(row.NativeEffectiveTargetNameHex!=Convert.ToHexString(bytes.AsSpan(0,Math.Min(31,bytes.Length))).ToLowerInvariant())throw new InvalidDataException("native_bytes_changed");
}
foreach(var reference in index.TriggerReferences)
    if(reference.Type.Value==0&&reference.DefinitionId.Value is int id&&!reference.Candidates.SequenceEqual(catalog.Find(id)))throw new InvalidDataException("candidate_set_changed");
Console.WriteLine(JsonSerializer.Serialize(new{sourceSha256=GsKillTriggerCatalog.SourceSha256,inputSha256=hashes,
    definitions=catalog.Definitions.Count,duplicateIds=catalog.Definitions.GroupBy(x=>x.Id).Count(x=>x.Count()>1),
    triggerReferences=index.TriggerReferences.Count,statuses=index.TriggerReferences.GroupBy(x=>x.Resolution).ToDictionary(x=>x.Key,x=>x.Count()),
    killerConditions=index.KillerConditions.Count,emptyTargetMap=catalog.Definitions.Count(x=>x.TargetMap.Status=="empty-cell"),
    emptyTotalCount=catalog.Definitions.Count(x=>x.TotalCount.Status=="empty-cell"),nativeTargetNamesTruncated=catalog.Definitions.Count(x=>x.NativeTargetNameTruncated),
    rawDuplicatesRetained=true,runtimeAdmissionChanged=false,functionalTestsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
namespace Jianxia2.BusinessHost.StarterStory {internal sealed record GsTaskSourceRow(string Table,int Line,int Id,IReadOnlyList<string> Cells,string Origin);}
