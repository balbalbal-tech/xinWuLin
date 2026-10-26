using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.Loader;
using System.Security.Cryptography;
if(args.Length!=3)throw new ArgumentException("usage: <baseline-managed-directory> <checker-dll> <baseline-host-sha256>");
string baseline=Path.GetFullPath(args[0]),checker=Path.GetFullPath(args[1]);
string host=Path.Combine(baseline,"Jianxia2.BusinessHost.dll");
if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(host))).ToLowerInvariant()!=args[2])throw new InvalidDataException("thin_baseline_host_identity");
AssemblyLoadContext.Default.Resolving+=(context,name)=>{
 string path=Path.Combine(baseline,name.Name+".dll");
 return File.Exists(path)?context.LoadFromAssemblyPath(path):null;
};
var assembly=AssemblyLoadContext.Default.LoadFromAssemblyPath(checker);
try { var result=assembly.EntryPoint!.Invoke(null,[Array.Empty<string>()]);return result is int code?code:0; }
catch(TargetInvocationException e) when(e.InnerException is not null){ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}
