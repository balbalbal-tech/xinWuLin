using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Security.Cryptography;
internal static class Resolver
{
 [ModuleInitializer] internal static void Initialize()=>AssemblyLoadContext.Default.Resolving+=(_,name)=>{
  if(name.Name!="Jianxia2.Shared")return null;
  var path=Environment.GetEnvironmentVariable("ABI_SHARED_PATH")??throw new InvalidOperationException("missing_explicit_shared");
  var assembly=AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
  if(Path.GetFullPath(assembly.Location)!=Path.GetFullPath(path))throw new Exception("wrong_loaded_path");
  Console.WriteLine("LOADED_SHARED "+assembly.Location+" MVID="+assembly.ManifestModule.ModuleVersionId+" SHA256="+Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(assembly.Location))));return assembly;
 };
}
