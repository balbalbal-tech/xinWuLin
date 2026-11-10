using System.Runtime.Loader;
using System.Text.Json;
static class Program
{
 static void Main(){var refs=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllText("tests/ObservedPreparedHost/reference-map.json"))!;AssemblyLoadContext.Default.Resolving+=(_,n)=>refs.TryGetValue(n.Name!,out var f)?AssemblyLoadContext.Default.LoadFromAssemblyPath(f):null;LegacyDonorIdentity.Verify("tests/ObservedPreparedHost");SourceIdentity.Run();StaticHostAudit.Run();Probe.Run();}
}
