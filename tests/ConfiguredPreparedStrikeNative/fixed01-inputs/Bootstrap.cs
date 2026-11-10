using System.Runtime.CompilerServices;
using System.Runtime.Loader;
static class Bootstrap
{
 [ModuleInitializer]internal static void Init()
 {
  string host="/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0";
  AssemblyLoadContext.Default.Resolving+=(_,name)=>{string file=Path.Combine(host,name.Name+".dll");return File.Exists(file)?AssemblyLoadContext.Default.LoadFromAssemblyPath(file):null;};
 }
}
