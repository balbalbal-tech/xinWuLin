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

