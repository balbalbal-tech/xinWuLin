using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
internal static class RuntimeClosure
{
 private static string Definition(MetadataReader m)
 {
  var a=m.GetAssemblyDefinition();return $"{m.GetString(a.Name)}|{a.Version}|{m.GetString(a.Culture)}|{Convert.ToHexString(m.GetBlobBytes(a.PublicKey))}|{(int)a.Flags}";
 }
 private static string[] References(MetadataReader m)=>m.AssemblyReferences.Select(h=>
 {
  var a=m.GetAssemblyReference(h);return $"{m.GetString(a.Name)}|{a.Version}|{m.GetString(a.Culture)}|{Convert.ToHexString(m.GetBlobBytes(a.PublicKeyOrToken))}|{(int)a.Flags}";
 }).Order(StringComparer.Ordinal).ToArray();
 internal static void Verify(string pinsFile,string bundle,string output)
 {
  using var document=JsonDocument.Parse(File.ReadAllBytes(pinsFile));var rows=new List<object>();var names=new HashSet<string>(StringComparer.Ordinal);
  foreach(var row in document.RootElement.EnumerateArray())
  {
   string name=row.GetProperty("stageName").GetString()!;if(!name.EndsWith(".dll",StringComparison.Ordinal))continue;
   if(!names.Add(name))throw new InvalidDataException("duplicate_runtime_name");
   string actual=Path.Combine(bundle,name),original=row.GetProperty("baselinePath").GetString()!;
   string actualHash=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(actual))).ToLowerInvariant();
   string originalHash=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(original))).ToLowerInvariant();
   if(actualHash!=row.GetProperty("sha256").GetString()||originalHash!=row.GetProperty("baselineSha256").GetString())throw new InvalidDataException("runtime_pin");
   using var af=File.OpenRead(actual);using var of=File.OpenRead(original);using var ap=new PEReader(af);using var op=new PEReader(of);var am=ap.GetMetadataReader();var om=op.GetMetadataReader();
   string identity=Definition(am);var refs=References(am);
   if(identity!=Definition(om)||!refs.SequenceEqual(References(om)))throw new InvalidDataException("runtime_definition_or_reference_difference:"+name);
   rows.Add(new{name,identity,actualHash,originalHash,references=refs});
  }
  var deps=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(bundle,"Jianxia2.BusinessHost.deps.json")));var target=deps.RootElement.GetProperty("targets").EnumerateObject().Single().Value;
  var dependencyNames=new HashSet<string>(StringComparer.Ordinal);int runtimeRows=0;
  foreach(var library in target.EnumerateObject())if(library.Value.TryGetProperty("runtime",out var runtime))foreach(var entry in runtime.EnumerateObject()){dependencyNames.Add(entry.Name);runtimeRows++;}
  if(names.Count!=86||runtimeRows!=90||!names.SetEquals(dependencyNames))throw new InvalidDataException("runtime_deps_name_closure");
  File.WriteAllText(output,JsonSerializer.Serialize(new{status="PASS_PE_BASELINE_IDENTITIES_REFERENCES",assemblyCount=names.Count,runtimeRows,rows},new JsonSerializerOptions{WriteIndented=true}));
 }
}
