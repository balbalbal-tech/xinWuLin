using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared.SourceSkills;
using Jianxia2.Shared.SourceVisuals;
using Jianxia2.BusinessHost.StarterStory;
if(args.Length!=4)throw new ArgumentException("ROOT NPC_MANIFEST_SHA256 SKILL_DECODED_SHA256 OUTPUT");
string root=Path.GetFullPath(args[0]);string PathAt(string path)=>Path.Combine(root,path);
byte[] Read(string path,int maximum=16*1024*1024){using var s=File.OpenRead(path);if(s.Length<1||s.Length>maximum)throw new InvalidDataException("probe_file_budget");var b=new byte[checked((int)s.Length)];s.ReadExactly(b);if(s.ReadByte()!=-1)throw new InvalidDataException("probe_file_changed");return b;}
string npcRoot=PathAt("config/source-npc-presentation");var npc=SourceNpcPresentationConfiguration.LoadBundle(Read(Path.Combine(npcRoot,"manifest.json")),args[1],entry=>Read(Path.Combine(npcRoot,entry.Path)));
byte[] packed=Read(PathAt("config/skill-configuration/all-source-skills.v1.json.gz"),2*1024*1024);
using var memory=new MemoryStream(packed);using var decoded=new GZipStream(memory,CompressionMode.Decompress);
var skill=SkillConfigurationCoverage.Load(decoded,Convert.FromHexString(args[2]));
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
var pinned=new Dictionary<string,IReadOnlyList<GsTaskSourceRow>>();
foreach(string table in new[]{"main","condition","prize","dialog"}) {
 var rows=new List<GsTaskSourceRow>();int key=table=="main"?1:0,line=0;
 foreach(string raw in gbk.GetString(Read(PathAt("server-business/Online/StarterStory/Resources/original/settings/gtask/gtask_"+table+".txt"))).Replace("\r\n","\n").Split('\n')) {
  line++;var cells=raw.Split('\t');if(cells.Length>key&&cells[key].Length>0&&cells[key].All(char.IsAsciiDigit)&&int.TryParse(cells[key],out int id))rows.Add(new(table,line,id,Array.AsReadOnly(cells),"original-gs-pinned"));
 }
 pinned.Add(table,rows.AsReadOnly());
}
var tasks=SourceTaskConfiguration.LoadFile(PathAt("server-business/Online/StarterStory/Resources/source-task-configuration.v1.json.gz"),pinned);var index=new GsTaskReferenceIndex(tasks);
var skills=skill.Document.GetProperty("skills").EnumerateArray().ToArray();
var result=new {
 npc=new {imported=npc.Rows.Count,source=npc.Source,sourceRowIds=npc.Rows.Select(r=>r.SourceRowId),unknownSourceModelMappings=npc.Rows.Count(r=>r.SourceModelMapping is null),lookupStates=npc.Rows.GroupBy(r=>r.LookupState).ToDictionary(g=>g.Key,g=>g.Count()),runtimeAdmissionGranted=false},
 task=new{imported=tasks["main"].Count,sourceIds=tasks["main"].Select(r=>r.Id),tables=tasks.ToDictionary(t=>t.Key,t=>t.Value.Count),missingReferences=index.Tasks.Sum(t=>t.Expressions.Sum(e=>e.Tokens.Count(x=>x.Resolution=="missing-source-row"))),ambiguousReferences=index.Tasks.Sum(t=>t.Expressions.Sum(e=>e.Tokens.Count(x=>x.Resolution=="ambiguous-source-rows"))),uninterpretedExpressions=index.Tasks.Sum(t=>t.Expressions.Count(e=>e.SyntaxStatus=="uninterpreted-expression-not-admission")),missingDialogKeys=index.Tasks.Sum(t=>new[]{"get_talk","finish_talk"}.Count(k=>index.FindDialogRows(t.MainRow.Id,k).Count==0)),runtimeAdmissionGranted=false},
 skill=new {imported=skills.Length,source=skill.Document.GetProperty("source"),sourceIds=skills.Select(s=>s.GetProperty("sourceSkillId").GetInt32()),unresolvedRelations=skill.Relations.UnresolvedNumericReferences.Count,positiveSourceReferences=skill.Relations.PositiveReferenceCount,declaredLearnEdges=skill.Relations.LearnListDeclaredEdgeCount,unsupportedSemantics=skills.SelectMany(s=>s.GetProperty("unsupportedSemantics").EnumerateArray().Select(x=>x.GetString())).Distinct(),runtimeAdmissionGranted=false},functionalTestsRun=false};
File.WriteAllText(args[3],JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");
// Identical immutable row carrier used only by the linked production data readers.
namespace Jianxia2.BusinessHost.StarterStory {internal sealed record GsTaskSourceRow(string Table,int Line,int Id,IReadOnlyList<string> Cells,string Origin);}
