// Source-schema integrity only: no BusinessServer, evaluator, listener or game loop.
// GsTaskSourceRow below mirrors the production immutable record to isolate compilation.
using System.Text.Json;
using System.IO.Compression;
using Jianxia2.BusinessHost.StarterStory;
if(args.Length!=1)throw new ArgumentException("Expected authenticated source-task-configuration.v1.json.gz path");
using var input=File.OpenRead(args[0]);
using var gzip=new GZipStream(input,CompressionMode.Decompress);
using var doc=JsonDocument.Parse(gzip);
var tables=doc.RootElement.GetProperty("tables").EnumerateObject().ToDictionary(t=>t.Name,t=>(IReadOnlyList<GsTaskSourceRow>)t.Value.EnumerateArray().Select(r=>new GsTaskSourceRow(t.Name,r.GetProperty("line").GetInt32(),r.GetProperty("id").GetInt32(),Array.AsReadOnly(r.GetProperty("cells").EnumerateArray().Select(c=>c.GetString()!).ToArray()),"original-gs-pinned")).ToArray());
var index=new GsTaskReferenceIndex(tables);
int expressions=0,structured=0,empty=0,missing=0,legacyUninterpreted=0,tokens=0,groups=0,operators=0;
void VerifyNode(GsTaskSyntaxNode node,string raw)
{
    if(node.CharacterOffset<0||node.CharacterLength<0||node.CharacterOffset+node.CharacterLength>raw.Length)throw new Exception("node-span");
    if(node.Kind=="group")groups++;
    if(node.Token is {} token && raw.Substring(token.CharacterOffset,token.CharacterLength)!=token.RawText)throw new Exception("leaf-source");
    foreach(var child in node.Children)VerifyNode(child,raw);
}
foreach(var task in index.Tasks)foreach(var expression in task.Expressions)
{
    expressions++; var syntax=expression.SyntaxTree;
    if(syntax.RawExpression!=expression.RawExpression||syntax.RawExpression!=(task.MainRow.Cells.Count>expression.SourceColumn?task.MainRow.Cells[expression.SourceColumn]:null))throw new Exception("source-cell");
    if(syntax.Diagnostics.Count!=0)throw new Exception("source-syntax-diagnostics:"+task.MainRow.Id);
    if(syntax.Status=="empty")empty++;else if(syntax.Status=="missing-cell")missing++;else structured++;
    if(expression.SyntaxStatus=="uninterpreted-expression-not-admission")legacyUninterpreted++;
    if(string.Concat(syntax.Tokens.Select(t=>t.RawText))!=(syntax.RawExpression??""))throw new Exception("lossy-tokenization");
    int offset=0;
    foreach(var token in syntax.Tokens){if(token.CharacterOffset!=offset)throw new Exception("noncontiguous-token");offset+=token.CharacterLength;tokens++;if(token.Kind.EndsWith("-operator",StringComparison.Ordinal))operators++;}
    var refs=syntax.Tokens.Where(t=>t.Kind=="reference").ToArray();
    if(refs.Length!=expression.Tokens.Count)throw new Exception("lexical-reference-count");
    for(int i=0;i<refs.Length;i++)if(refs[i].RawText!=expression.Tokens[i].RawToken||refs[i].CharacterOffset!=expression.Tokens[i].CharacterOffset||refs[i].SourceId!=expression.Tokens[i].SourceId)throw new Exception("reference-changed");
    if(syntax.Root is {} root)VerifyNode(root,syntax.RawExpression!);
}
Console.WriteLine(JsonSerializer.Serialize(new{tasks=index.Tasks.Count,expressions,structured,empty,missing,legacyUninterpreted,syntaxTokens=tokens,groups,operators,diagnostics=0,sourceSpansVerified=true,lexicalReferencesUnchanged=true,runtimeAdmissionChanged=false,functionalTestsExecuted=false},new JsonSerializerOptions{WriteIndented=true}));
namespace Jianxia2.BusinessHost.StarterStory { internal sealed record GsTaskSourceRow(string Table,int Line,int Id,IReadOnlyList<string> Cells,string Origin); }
