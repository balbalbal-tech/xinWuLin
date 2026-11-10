using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text.Json;
static class StaticAudit
{
 internal static void Run()
 {
  const string root="tests/ConfiguredPreparedStrikeClient";
  foreach(string file in Directory.GetFiles(root+"/Candidates","*.cs"))
  {var errors=CSharpSyntaxTree.ParseText(File.ReadAllText(file),new CSharpParseOptions(LanguageVersion.Preview)).GetDiagnostics().Where(x=>x.Severity==DiagnosticSeverity.Error).ToArray();if(errors.Length>0)throw new Exception(file+":"+string.Join(";",errors.Select(x=>x.ToString())));}
  string main=File.ReadAllText(root+"/Candidates/New_ConfiguredWorldMain.cs"),all=File.ReadAllText(root+"/Candidates/New_ConfiguredWorldMain.All31.cs"),options=File.ReadAllText(root+"/Candidates/New_ConfiguredWorldLaunchOptions.cs");
  if(!main.Contains("TickPreparedStrike();")||!main.Contains("AcceptPreparedStrike(NewPreparedStrikeClientState.Decode(packet.Payload))")||!main.Contains("if(HandlePreparedStrikeShortcut(input))return;")||!all.Contains("if(preparedClient.Busy||!PlayerHealthAllowsAction")||!all.Contains("ClearAll31Map(){RetirePreparedStrike();")||!options.Contains("PreparedStrikeEnabled=preparedStrike"))throw new Exception("actual_client_calls_missing");
  string pdb=Path.ChangeExtension(typeof(Probe).Assembly.Location,".pdb");using var stream=File.OpenRead(pdb);using var provider=MetadataReaderProvider.FromPortablePdbStream(stream);var meta=provider.GetMetadataReader();var hashes=meta.Documents.Select(h=>meta.GetDocument(h)).ToDictionary(d=>Path.GetFullPath(meta.GetString(d.Name)),d=>Convert.ToHexString(meta.GetBlobBytes(d.Hash)).ToLowerInvariant());
  var sources=JsonSerializer.Deserialize<string[]>(File.ReadAllText(root+"/compiled-sources.json"))!;
  foreach(string file in sources)if(!hashes.TryGetValue(file,out string? h)||h!=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))).ToLowerInvariant())throw new Exception("compiled_source_identity:"+file);
  Console.WriteLine($"PASS {sources.Length} actual compiled source PDB identities; six candidate syntax and real call sites only, NOT full Main semantic compile/Godot/TCP");
 }
}
