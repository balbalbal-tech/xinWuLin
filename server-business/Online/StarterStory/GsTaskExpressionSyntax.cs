using System.Globalization;

namespace Jianxia2.BusinessHost.StarterStory;

// Authoring syntax only. A sequence preserves source order, NOT operator precedence,
// short-circuit rules, condition truth, action execution order or runtime admission.
internal sealed record GsTaskSyntaxToken(string Kind, string RawText, int CharacterOffset,
    int CharacterLength, int? SourceId);
internal sealed record GsTaskSyntaxNode(string Kind, int CharacterOffset, int CharacterLength,
    IReadOnlyList<GsTaskSyntaxNode> Children, GsTaskSyntaxToken? Token);
internal sealed record GsTaskSyntaxDiagnostic(string Code, int CharacterOffset, int CharacterLength);
internal sealed record GsTaskExpressionSyntax(string? RawExpression, string Status,
    GsTaskSyntaxNode? Root, IReadOnlyList<GsTaskSyntaxToken> Tokens,
    IReadOnlyList<GsTaskSyntaxDiagnostic> Diagnostics)
{
    internal const int MaximumCharacters = 8192;
    internal const int MaximumTokens = 4096;
    internal const int MaximumGroupDepth = 64;

    internal static GsTaskExpressionSyntax Parse(string? raw)
    {
        if (raw is null) return new(null, "missing-cell", null, [], []);
        if (raw.Length == 0) return new(raw, "empty", null, [], []);
        if (raw.Length > MaximumCharacters)
            return new(raw, "budget-exceeded-not-admission", null, [],
                [new("character-budget", 0, raw.Length)]);
        return new Parser(raw).Parse();
    }

    private sealed class Parser(string raw)
    {
        private readonly List<GsTaskSyntaxToken> tokens = [];
        private readonly List<GsTaskSyntaxDiagnostic> diagnostics = [];
        private int cursor;
        private bool budgetExceeded;

        internal GsTaskExpressionSyntax Parse()
        {
            // Keep every character, including whitespace and unknown punctuation.
            for (int offset = 0; offset < raw.Length;)
            {
                if (tokens.Count == MaximumTokens)
                { diagnostics.Add(new("token-budget", offset, raw.Length - offset)); budgetExceeded = true; break; }
                int start = offset++;
                char ch = raw[start];
                string kind;
                int? id = null;
                if (char.IsAsciiDigit(ch))
                {
                    while (offset < raw.Length && char.IsAsciiDigit(raw[offset])) offset++;
                    kind = "reference";
                    if (int.TryParse(raw.AsSpan(start, offset - start), NumberStyles.None,
                        CultureInfo.InvariantCulture, out int value) && value > 0) id = value;
                    else diagnostics.Add(new("invalid-reference-id", start, offset - start));
                }
                else
                {
                    kind = ch switch { '&' => "and-operator", '|' => "or-operator",
                        '(' => "open-group", ')' => "close-group", _ => "unsupported-token" };
                    if (kind == "unsupported-token") diagnostics.Add(new(kind, start, 1));
                }
                tokens.Add(new(kind, raw.Substring(start, offset - start), start, offset - start, id));
            }
            // A truncated token stream must never look like a complete syntax tree.
            GsTaskSyntaxNode? root = budgetExceeded ? null : Sequence(0, false);
            if (budgetExceeded) root = null;
            string status = budgetExceeded ? "budget-exceeded-not-admission" : diagnostics.Count > 0
                ? "unsupported-or-malformed-syntax-not-admission" : "structured-syntax-only-not-admission";
            return new(raw, status, root, tokens.AsReadOnly(), diagnostics.AsReadOnly());
        }

        private static GsTaskSyntaxNode Leaf(GsTaskSyntaxToken token) =>
            new(token.Kind, token.CharacterOffset, token.CharacterLength, [], token);

        private GsTaskSyntaxNode Sequence(int depth, bool inGroup)
        {
            int start = cursor < tokens.Count ? tokens[cursor].CharacterOffset : raw.Length;
            var children = new List<GsTaskSyntaxNode>();
            bool expectOperand = true;
            while (cursor < tokens.Count)
            {
                var token = tokens[cursor];
                if (token.Kind == "close-group" && inGroup) break;
                cursor++;
                if (token.Kind is "and-operator" or "or-operator")
                {
                    if (expectOperand) diagnostics.Add(new("missing-left-operand", token.CharacterOffset, token.CharacterLength));
                    children.Add(Leaf(token)); expectOperand = true; continue;
                }
                if (token.Kind == "open-group")
                {
                    if (!expectOperand) diagnostics.Add(new("missing-operator", token.CharacterOffset, 1));
                    if (depth >= MaximumGroupDepth)
                    {
                        diagnostics.Add(new("group-depth-budget", token.CharacterOffset, 1));
                        budgetExceeded = true;
                        // Root is discarded below; remaining exact text/tokens are retained.
                        cursor = tokens.Count;
                        break;
                    }
                    var nested = Sequence(depth + 1, true);
                    var group = new List<GsTaskSyntaxNode> { Leaf(token), nested };
                    int end = nested.CharacterOffset + nested.CharacterLength;
                    if (cursor < tokens.Count && tokens[cursor].Kind == "close-group")
                    { var close = tokens[cursor++]; group.Add(Leaf(close)); end = close.CharacterOffset + 1; }
                    else if (!budgetExceeded) diagnostics.Add(new("missing-close-group", token.CharacterOffset, 1));
                    children.Add(new("group", token.CharacterOffset, end - token.CharacterOffset, group.AsReadOnly(), null));
                    expectOperand = false; continue;
                }
                if (token.Kind == "reference")
                {
                    if (!expectOperand) diagnostics.Add(new("missing-operator", token.CharacterOffset, token.CharacterLength));
                    expectOperand = false;
                }
                else if (token.Kind == "close-group")
                    diagnostics.Add(new("unmatched-close-group", token.CharacterOffset, 1));
                children.Add(Leaf(token));
            }
            int finish = cursor < tokens.Count ? tokens[cursor].CharacterOffset : raw.Length;
            if (expectOperand && !budgetExceeded) diagnostics.Add(new(children.Count == 0 ? "empty-group" : "missing-right-operand", finish, 0));
            return new("sequence", start, finish - start, children.AsReadOnly(), null);
        }
    }
}
