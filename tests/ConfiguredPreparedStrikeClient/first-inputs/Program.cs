using System.Runtime.Loader;
static class Program
{
 static void Main()
 {
  string host="/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0",ros="/workspace/scratch/82170c2f696a/cloud-toolchain-20261108/dotnet/sdk/8.0.427/Roslyn/bincore";
  AssemblyLoadContext.Default.Resolving+=(_,name)=>{string path=Path.Combine(name.Name!.StartsWith("Microsoft.CodeAnalysis",StringComparison.Ordinal)?ros:host,name.Name+".dll");return File.Exists(path)?AssemblyLoadContext.Default.LoadFromAssemblyPath(path):null;};
  StaticAudit.Run();Probe.Run();
 }
}
