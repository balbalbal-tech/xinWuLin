using System.Text;

// Authoring syntax only. Decimal lexemes are never converted to numeric values.
// Latin1 provides one UTF16 code unit per ORIGINAL byte, including GB18030 comments.
internal static class SourceLiteralSyntax
{
    internal sealed record Node(string Kind, int ByteOffset, int ByteLength, string? Lexeme,
        string? Name, string NumericStatus, IReadOnlyList<Entry> Entries);
    internal sealed record Entry(string? Key, int? Position, Node Value);
    internal sealed record Token(string Path, int ByteOffset, int ByteLength, string Lexeme, string Status);
    internal sealed record Result(Node Ast, IReadOnlyList<Token> IntegerTokens);
    internal static Result Read(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 262144) throw Unsupported("byte_budget");
        var parser = new Parser(Encoding.Latin1.GetString(bytes));
        Node ast = parser.Read(); var tokens = new List<Token>();
        Walk(ast, "SKILL", tokens);
        foreach (var token in tokens)
            if (!bytes.AsSpan(token.ByteOffset, token.ByteLength).SequenceEqual(Encoding.ASCII.GetBytes(token.Lexeme)))
                throw new InvalidDataException("opaque_source_token_roundtrip");
        return new Result(ast, tokens.AsReadOnly());
    }
    private static void Walk(Node node, string path, List<Token> tokens)
    {
        if (node.Kind == "integer-token") tokens.Add(new Token(path, node.ByteOffset, node.ByteLength, node.Lexeme!, node.NumericStatus));
        foreach (var entry in node.Entries) Walk(entry.Value, path + (entry.Key is null ? "[" + entry.Position + "]" : "." + entry.Key), tokens);
    }
    private static string Status(string token)
    {
        // Lexical magnitude comparison, not parsing, floating arithmetic or packed interpretation.
        string digits = token.TrimStart('-').TrimStart('0');
        bool outside = digits.Length > 7 || digits.Length == 7 && string.CompareOrdinal(digits, "1000000") > 0;
        return outside ? "source-present-numeric-opaque-outside-runtime-literal-bound" : "source-present-integer-token-not-evaluated";
    }
    private static NotSupportedException Unsupported(string reason) => new("opaque_syntax_unsupported:" + reason);
    private sealed class Parser(string text)
    {
        private int position, nodes;
        internal Node Read()
        {
            Identifier("Include"); Punctuation('(');
            if (String().Name != "\\script\\skill\\skillfunctions.lua") throw Unsupported("include");
            Punctuation(')'); Optional(';'); Identifier("SKILL"); Punctuation('=');
            var root = Table(0); Optional(';'); Skip();
            if (position != text.Length) throw Unsupported("trailing_code");
            return root;
        }
        private Node Table(int depth)
        {
            if (depth > 12 || ++nodes > 8192) throw Unsupported("parse_budget");
            Skip(); int start = position; Punctuation('{'); var entries = new List<Entry>(); var keys = new HashSet<string>(StringComparer.Ordinal); int positional = 0;
            while (true)
            {
                Skip(); if (Optional('}')) return new Node("table", start, position - start, null, null, "not-numeric", entries.AsReadOnly());
                if (entries.Count >= 64) throw Unsupported("table_budget");
                string? key = null;
                if (position < text.Length && IsStart(text[position]))
                {
                    int saved = position; string candidate = Identifier();
                    if (Optional('=')) { key = candidate; if (!keys.Add(key)) throw Unsupported("duplicate_key"); }
                    else position = saved;
                }
                entries.Add(new Entry(key, key is null ? ++positional : null, Value(depth + 1)));
                Skip(); if (Optional('}')) return new Node("table", start, position - start, null, null, "not-numeric", entries.AsReadOnly());
                if (!Optional(',') && !Optional(';')) throw Unsupported("table_separator");
            }
        }
        private Node Value(int depth)
        {
            if (++nodes > 8192) throw Unsupported("parse_budget");
            Skip(); if (position >= text.Length) throw Unsupported("unexpected_end");
            char c = text[position]; if (c == '{') return Table(depth); if (c is '"' or '\'') return String();
            int start = position;
            if (c == '-' || char.IsAsciiDigit(c))
            {
                if (c == '-') position++;
                int digits = position;
                while (position < text.Length && char.IsAsciiDigit(text[position])) position++;
                if (position == digits || position - start > 128) throw Unsupported("integer_token");
                string token = text[start..position];
                return new Node("integer-token", start, position - start, token, null, Status(token), Array.Empty<Entry>());
            }
            if (IsStart(c) && Identifier() == "Line") return new Node("known-symbol-not-executed", start, position - start, "Line", "Line", "not-numeric", Array.Empty<Entry>());
            throw Unsupported("nonliteral_value");
        }
        private Node String()
        {
            Skip(); int start = position;
            if (position >= text.Length || text[position] is not ('"' or '\'')) throw Unsupported("expected_string");
            char quote = text[position++]; var output = new StringBuilder();
            while (position < text.Length)
            {
                char c = text[position++];
                if (c == quote) return new Node("string-token", start, position - start, text[start..position], output.ToString(), "not-numeric", Array.Empty<Entry>());
                if (c == '\\')
                {
                    if (position >= text.Length) throw Unsupported("string_escape");
                    c = text[position++]; if (c is not ('\\' or '"' or '\'')) throw Unsupported("string_escape");
                }
                if (c < 32 || c > 126 || output.Length >= 256) throw Unsupported("string_domain");
                output.Append(c);
            }
            throw Unsupported("unterminated_string");
        }
        private void Identifier(string expected) { if (Identifier() != expected) throw Unsupported("statement"); }
        private string Identifier()
        {
            Skip(); int start = position;
            if (position >= text.Length || !IsStart(text[position])) throw Unsupported("identifier");
            position++; while (position < text.Length && (IsStart(text[position]) || char.IsAsciiDigit(text[position]))) position++;
            return text[start..position];
        }
        private static bool IsStart(char c) => c is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or '_';
        private void Punctuation(char c) { if (!Optional(c)) throw Unsupported("expected_" + c); }
        private bool Optional(char c) { Skip(); if (position < text.Length && text[position] == c) { position++; return true; } return false; }
        private void Skip()
        {
            while (position < text.Length)
            {
                if (text[position] is ' ' or '\t' or '\r' or '\n') { position++; continue; }
                if (position + 1 < text.Length && text[position] == '-' && text[position + 1] == '-')
                {
                    position += 2;
                    if (position < text.Length && text[position] == '[') throw Unsupported("long_comment");
                    while (position < text.Length && text[position] != '\n') position++;
                    continue;
                }
                break;
            }
        }
    }
}
