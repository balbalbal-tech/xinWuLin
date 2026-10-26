using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

// Parses product source; never loads Godot, product assemblies or servers.
if (args.Length != 2) throw new ArgumentException("Usage: SourceTextCheck CONTRACT_JSON PRODUCT_ROOT");
using var contract = JsonDocument.Parse(File.ReadAllBytes(args[0]));
var results = new List<object>();
int checks = 0;
foreach (var file in contract.RootElement.GetProperty("files").EnumerateArray())
{
    string relative = file.GetProperty("path").GetString()!;
    if (!relative.EndsWith(".cs", StringComparison.Ordinal)) continue;
    string patched = File.ReadAllText(Path.Combine(args[1], relative));
    string original = patched;
    foreach (var edit in file.GetProperty("replacements").EnumerateArray().Reverse())
        original = original.Replace(edit.GetProperty("after").GetString()!, edit.GetProperty("before").GetString()!, StringComparison.Ordinal);
    var options = new CSharpParseOptions(LanguageVersion.CSharp12);
    var before = CSharpSyntaxTree.ParseText(original, options);
    var after = CSharpSyntaxTree.ParseText(patched, options);
    static string[] Errors(SyntaxTree tree) => tree.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).Select(d => d.ToString()).ToArray();
    if (Errors(before).Length != 0 || Errors(after).Length != 0) throw new InvalidOperationException(relative + ": syntax errors: " + string.Join(";", Errors(after)));
    checks += 2;
    var oldTokens = before.GetRoot().DescendantTokens().ToArray();
    var newTokens = after.GetRoot().DescendantTokens().ToArray();
    if (oldTokens.Length != newTokens.Length) throw new InvalidOperationException(relative + ": token count changed");
    checks++;
    int changedText = 0;
    for (int i = 0; i < oldTokens.Length; i++)
    {
        var a = oldTokens[i]; var b = newTokens[i];
        if (a.RawKind != b.RawKind) throw new InvalidOperationException(relative + ": token kind changed");
        if (a.Text == b.Text) continue;
        if (!a.IsKind(SyntaxKind.StringLiteralToken) && !a.IsKind(SyntaxKind.InterpolatedStringTextToken))
            throw new InvalidOperationException(relative + ": non-text token changed: " + a.Text + " / " + b.Text);
        changedText++;
    }
    checks++;
    results.Add(new { path = relative, tokenCount = oldTokens.Length, changedTextTokens = changedText, syntaxErrors = 0, nonTextTokenChanges = 0 });
}
if (results.Count != 2) throw new InvalidOperationException("Expected exactly two C# source files");
checks++;
Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", scope = "Roslyn syntax and token comparison only; not a client semantic build or engine execution", checks, results }, new JsonSerializerOptions { WriteIndented = true }));
