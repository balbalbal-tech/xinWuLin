using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;

namespace Jianxia2.BusinessHost.StarterStory;

internal enum GsTaskScalarArgumentStatus { LiteralNonnegativeInt32, LevelExpressionUnevaluated, UnsupportedText }
internal enum GsTaskScalarSourceBehavior { ConditionalSourceCalls, NoActiveGrantCall, UnknownLocalHandlerSemantics }
internal sealed record GsTaskScalarSourceWindow(string SourcePath, string SourceSha256,
    int FirstPhysicalLine, int LastPhysicalLine, int ByteOffset, int ByteLength, string WindowSha256);
internal sealed record GsTaskScalarConditionalCall(int Ordinal, string Callee, int? LiteralAmount,
    IReadOnlyList<int> TrailingLiteralArguments, string SourceGuard, bool? LiteralSatisfiesSourceGuard,
    GsTaskScalarSourceWindow? SourceWindow)
{
    public bool RuntimeEnabled => false;
    public string Outcome => "unknown-not-called-not-awarded-not-a-transaction";
}
internal sealed record GsTaskScalarPrizeDeclaration(GsTaskFinishRowEvidence PrizeRow, string Kind,
    string SourceHandler, GsTaskScalarSourceWindow? HandlerWindow, GsTaskScalarSourceWindow? RegistrationWindow,
    string RawArgument, GsTaskScalarArgumentStatus ArgumentStatus, int? LiteralAmount,
    IReadOnlyList<string> UnevaluatedDependencies, string? SourceHelperSelector,
    GsTaskScalarSourceBehavior SourceBehavior, IReadOnlyList<GsTaskScalarConditionalCall> ConditionalCalls,
    IReadOnlyList<string> Diagnostics)
{
    public bool RuntimeEnabled => false;
    public bool TransactionAuthority => false;
    public bool CurrentValuesAvailable => false;
    public string CallMeaning => "historical_model_labels_only_local_handler_semantics_unknown_no_current_source_window_or_execution_proof";
}
internal sealed record GsTaskScalarPrizeReference(int Ordinal, string Identity, string SourceReferenceIdentity,
    GsTaskReferenceToken SourceReference, IReadOnlyList<GsTaskScalarPrizeDeclaration> ScalarDeclarations);
internal sealed record GsTaskScalarPrizeExpression(string Phase, int SourceColumn, string? RawExpression,
    GsTaskExpressionSyntax Syntax, IReadOnlyList<GsTaskScalarPrizeReference> References);
internal sealed record GsTaskScalarPrizeTaskView(GsTaskFinishRowEvidence MainRow,
    IReadOnlyList<GsTaskScalarPrizeExpression> Expressions)
{
    public bool RuntimeEnabled => false;
    public bool TransactionAuthority => false;
    public string ReferenceMeaning => "lexical-source-references-not-reachable-or-executed-branches";
}

// Read-only local declaration cohort. Reuses the schema-validated complete-prize
// validator and existing main/reference reader. No Lua/table expression parser,
// actor context, grant, effective balances, runtime admission or transaction API.
internal sealed class GsTaskScalarPrizeSourceIndex
{
    internal const string GlobalFunctionsSha256 = "2bc3f7c1ab77174760b28a7677874d7dbf6e63f7efd2edec63eb781f7b2da4ae";
    private const string HeadPath = "script/task/global_task/gtask_head.lua", GlobalPath = "script/lib/globalfunctions.lua";
    internal IReadOnlyList<GsTaskScalarPrizeDeclaration> Declarations { get; }
    internal IReadOnlyList<GsTaskScalarPrizeTaskView> Tasks { get; }
    internal string MainDocumentSha256 { get; }
    internal string PrizeDocumentSha256 { get; }
    internal string? HandlerDocumentSha256 { get; }
    internal string? HelperDocumentSha256 { get; }
    internal bool SyntheticFixture { get; }
    internal bool RuntimeEnabled => false;
    internal bool TransactionAuthority => false;
    internal string AmountDomain => "canonical-nonnegative-ascii-int32-literal-only-not-general-Lua-number-or-expression-equivalence";
    internal string DispatchReturnMeaning => "historical_dispatch_model_only_not_current_local_handler_return_or_award_proof";
    private readonly IReadOnlyDictionary<int, IReadOnlyList<GsTaskScalarPrizeDeclaration>> byPrize;
    private readonly IReadOnlyDictionary<int, IReadOnlyList<GsTaskScalarPrizeTaskView>> byTask;

    private GsTaskScalarPrizeSourceIndex(byte[] main, byte[] prize, byte[]? head, byte[]? global,
        IReadOnlyList<GsTaskSourceRow> prizeRows, bool fixture)
    {
        SyntheticFixture = fixture;
        main = Copy(main); prize = Copy(prize);
        if (!fixture)
        {
            head = Copy(head!); global = Copy(global!);
            HandlerDocumentSha256 = GsTaskFinishSourceEvidence.Hash(head);
            HelperDocumentSha256 = GsTaskFinishSourceEvidence.Hash(global);
            // Actual file digests are nonblocking provenance, never current semantic proof.
        }
        ArgumentNullException.ThrowIfNull(prizeRows);
        if (prizeRows.Count > GsTaskItemPrizeDeclarationIndex.MaximumPhysicalLines) throw Bad("prize_row_budget");
        // Copy before validation so caller collections cannot rewrite later output.
        var ownedRows = prizeRows.Select(r => {
            if (r is null || r.Cells is null || r.Cells.Count > 32 || r.Cells.Any(c => c is null || c.Length > 8192) || r.Cells.Sum(c => c.Length) > 8192)
                throw Bad("prize_row_shape");
            return r with { Cells = Array.AsReadOnly(r.Cells.ToArray()) };
        }).ToArray();
        _ = fixture ? GsTaskItemPrizeDeclarationIndex.Fixture(prize, ownedRows)
            : GsTaskItemPrizeDeclarationIndex.Pinned(prize, ownedRows);
        var references = fixture ? GsTaskPrizeTargetSourceIndex.Fixture(main, prize)
            : GsTaskPrizeTargetSourceIndex.Pinned(main, prize, head!);
        MainDocumentSha256 = references.MainDocumentSha256;
        PrizeDocumentSha256 = references.PrizeDocumentSha256;
        var prizeLines = Lines(prize);
        var headLines = fixture ? null : Lines(head!); var globalLines = fixture ? null : Lines(global!);
        var declarations = new List<GsTaskScalarPrizeDeclaration>();
        foreach (var row in ownedRows.Where(r => r.Cells[1] is "Exp" or "Money" or "Score" or "YinQuan" or "Activity"))
        {
            var line = prizeLines[row.Line - 1];
            var proof = new GsTaskFinishRowEvidence((fixture ? "synthetic-fixture/" : "") + GsTaskItemPrizeDeclarationIndex.SourcePath,
                PrizeDocumentSha256, row.Line, row.Id, GsTaskFinishSourceEvidence.Hash(prize.AsSpan(line.Start==0&&prize.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf})?3:line.Start,
                    line.ContentLength-(line.Start==0&&prize.AsSpan().StartsWith(new byte[]{0xef,0xbb,0xbf})?3:0))), row.Cells, fixture ? row.Origin : "local-gs-schema-validated");
            string kind = row.Cells[1], raw = row.Cells[2];
            int? literal = int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out int n) && n >= 0 &&
                n.ToString(CultureInfo.InvariantCulture) == raw ? n : null;
            var status = literal.HasValue ? GsTaskScalarArgumentStatus.LiteralNonnegativeInt32
                : kind == "Exp" && raw == "Lv*Lv*Lv" ? GsTaskScalarArgumentStatus.LevelExpressionUnevaluated
                : GsTaskScalarArgumentStatus.UnsupportedText;
            var diagnostics = new List<string>();
            if (status == GsTaskScalarArgumentStatus.LevelExpressionUnevaluated) diagnostics.Add("GetLevel-substitution-and-Lua-expression-not-evaluated");
            if (status == GsTaskScalarArgumentStatus.UnsupportedText) diagnostics.Add("outside-bounded-literal-or-retained-Lv-cube-declaration");
            string handler; int first, last, registration; string? selector = null;
            var calls = new List<GsTaskScalarConditionalCall>();
            void Call(string callee, string guard, bool? passes, string path, int from, int to, params int[] trailing) =>
                calls.Add(new(calls.Count, callee, literal, Array.AsReadOnly(trailing), guard, passes, Window(path, from, to)));
            switch (kind)
            {
                case "Exp":
                    handler = "tGtPrize.give_exp"; first = 1668; last = 1675; registration = 1899; selector = "Exp";
                    bool? expGuard = literal.HasValue ? literal.Value <= 2_000_000_000 : null;
                    Call("ModifyExp", "gf_Modify: nCount present and -2000000000 <= nCount <= 2000000000", expGuard, GlobalPath, 336, 342);
                    if (expGuard == false) diagnostics.Add("literal-rejected-by-source-gf_Modify-Exp-guard");
                    break;
                case "Money":
                    handler = "tGtPrize.give_money"; first = 1735; last = 1740; registration = 1903; selector = "Money";
                    Call("Earn", "gf_Modify: nCount >= 0; native Earn outcome unknown", literal.HasValue ? true : null, GlobalPath, 347, 354); break;
                case "YinQuan":
                    handler = "tGtPrize.give_yinquan"; first = 1743; last = 1748; registration = 1918; selector = "YinJuan";
                    Call("ModifyYinJuan", "gf_Modify YinJuan branch: source forwards nCount and fixed second argument1", literal.HasValue ? true : null, GlobalPath, 367, 369, 1); break;
                case "Score":
                    handler = "tGtPrize.tong_score"; first = 1766; last = 1774; registration = 1907;
                    Call("ModifyPlayerCurWeekScore", "tonumber(nValue1) nonnil; no current player/tong state established", literal.HasValue ? true : null, HeadPath, 1766, 1774);
                    Call("ModifyTongCurWeekScore", "tonumber(nValue1) nonnil; only if preceding call returns normally", literal.HasValue ? true : null, HeadPath, 1766, 1774); break;
                default:
                    handler = "tGtPrize.give_activity"; first = 1751; last = 1756; registration = 1919;
                    diagnostics.Add("source-handler-has-no-active-grant-call-commented-code-is-not-executed"); break;
            }
            if(!fixture){calls.Clear();selector=null;diagnostics.Clear();
                if(status==GsTaskScalarArgumentStatus.UnsupportedText)diagnostics.Add("outside-bounded-local-table-literal-or-Lv-text-domain");
                diagnostics.Add("local-handler-helper-semantics-unknown-historical-line-windows-not-attested");}
            declarations.Add(new(proof, kind, fixture ? handler : "historical-model:"+handler, Window(HeadPath, first, last), Window(HeadPath, registration, registration),
                raw, status, literal, Array.AsReadOnly(fixture && status == GsTaskScalarArgumentStatus.LevelExpressionUnevaluated
                    ? new[] { "GetLevel() source read", "gsub Lv substitution", "dostring Lua expression evaluation" } : Array.Empty<string>()), selector,
                !fixture ? GsTaskScalarSourceBehavior.UnknownLocalHandlerSemantics : kind == "Activity" ? GsTaskScalarSourceBehavior.NoActiveGrantCall : GsTaskScalarSourceBehavior.ConditionalSourceCalls,
                calls.AsReadOnly(), diagnostics.AsReadOnly()));
        }
        Declarations = declarations.AsReadOnly();
        byPrize = new ReadOnlyDictionary<int, IReadOnlyList<GsTaskScalarPrizeDeclaration>>(declarations.GroupBy(d => d.PrizeRow.SourceId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<GsTaskScalarPrizeDeclaration>)Array.AsReadOnly(g.ToArray())));
        Tasks = Array.AsReadOnly(references.Tasks.Select(t => new GsTaskScalarPrizeTaskView(t.MainRow,
            Array.AsReadOnly(t.Expressions.Select(e => new GsTaskScalarPrizeExpression(e.Phase, e.SourceColumn, e.RawExpression, e.Syntax,
                Array.AsReadOnly(e.References.Select(r => new GsTaskScalarPrizeReference(r.Ordinal,
                    GsTaskFinishSourceEvidence.Hash(Encoding.UTF8.GetBytes("scalar-prize-reference\n" + r.Identity)), r.Identity,
                    r.SourceReference, r.SourceReference.SourceId is int id ? FindPrize(id) : Array.Empty<GsTaskScalarPrizeDeclaration>())).ToArray()))).ToArray()))).ToArray());
        byTask = new ReadOnlyDictionary<int, IReadOnlyList<GsTaskScalarPrizeTaskView>>(Tasks.GroupBy(t => t.MainRow.SourceId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<GsTaskScalarPrizeTaskView>)Array.AsReadOnly(g.ToArray())));

        GsTaskScalarSourceWindow? Window(string path, int first, int last)
        {
            // No semantic locator is implemented for arbitrary local scripts. Do not
            // label old physical line numbers as verified windows of changed files.
            return null;
        }
    }
    internal static GsTaskScalarPrizeSourceIndex Pinned(byte[] main, byte[] prize, byte[] head, byte[] global,
        IReadOnlyList<GsTaskSourceRow> prizeRows) => new(main, prize, head, global, prizeRows, false);
    internal static GsTaskScalarPrizeSourceIndex Fixture(byte[] main, byte[] prize,
        IReadOnlyList<GsTaskSourceRow> prizeRows) => new(main, prize, null, null, prizeRows, true);
    internal IReadOnlyList<GsTaskScalarPrizeDeclaration> FindPrize(int id) => byPrize.TryGetValue(id, out var rows) ? rows : Array.Empty<GsTaskScalarPrizeDeclaration>();
    internal IReadOnlyList<GsTaskScalarPrizeTaskView> FindTask(int id) => byTask.TryGetValue(id, out var rows) ? rows : Array.Empty<GsTaskScalarPrizeTaskView>();
    private static byte[] Copy(byte[] value)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.Length is < 1 or > GsTaskPrizeTargetSourceIndex.MaximumSourceBytes) throw Bad("source_budget");
        return value.ToArray();
    }
    // Byte offsets only, not another table or script parser. Preserve CR/LF bytes
    // in source windows, exclude them only from the established raw-row hash.
    private static IReadOnlyList<(int Start, int ContentLength, int End)> Lines(byte[] bytes)
    {
        var lines = new List<(int, int, int)>();
        for (int start = 0; start < bytes.Length;)
        {
            int lf = Array.IndexOf(bytes, (byte)'\n', start), end = lf < 0 ? bytes.Length : lf;
            int content = end > start && bytes[end - 1] == '\r' ? end - 1 : end;
            int next = lf < 0 ? bytes.Length : lf + 1; lines.Add((start, content - start, next)); start = next;
            if (lines.Count > 8192) throw Bad("source_line_budget");
        }
        return lines.AsReadOnly();
    }
    private static InvalidDataException Bad(string reason) => new("task_scalar_prize_source_" + reason);
}
