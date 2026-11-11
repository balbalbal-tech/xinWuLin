using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
// Portable dependency resolution: the supplied verified runtime manifest owns the Shared path and hash.
// No workspace name, cached DLL location or machine-specific source path is compiled into this entry.
internal static class EquipmentSendBootstrap
{
 public static void Main(string[] args)
 {
  if(args.Length!=5)throw new InvalidDataException("navigation_bootstrap_args");
  using var document=JsonDocument.Parse(File.ReadAllBytes(args[0]));
  var shared=document.RootElement.GetProperty("assemblies").EnumerateArray().Single(x=>x.GetProperty("role").GetString()=="shared");
  string path=Path.GetFullPath(shared.GetProperty("path").GetString()??throw new InvalidDataException("shared_path"));
  string expected=shared.GetProperty("sha256").GetString()??throw new InvalidDataException("shared_hash");
  using(var input=File.OpenRead(path))
   if(Convert.ToHexString(SHA256.HashData(input)).ToLowerInvariant()!=expected)throw new InvalidDataException("shared_identity_changed");
  var assembly=AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
  if(assembly.Location!=path||assembly.GetName().Name!="Jianxia2.Shared")throw new InvalidDataException("shared_loaded_identity_changed");
  Program.Run(args);
 }
}
