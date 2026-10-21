using System.Security.Cryptography;
namespace UpgradeProcess.Tests;
internal static class StoppedFiles
{
 internal static string Hash(byte[] value)=>Convert.ToHexString(SHA256.HashData(value)).ToLowerInvariant();
 internal static Dictionary<string,byte[]> Read(string save)
 {
  var result=new Dictionary<string,byte[]>(StringComparer.Ordinal);
  foreach(string path in Directory.EnumerateFileSystemEntries(save,"*",SearchOption.AllDirectories))
  {
   if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new IOException("save_reparse_forbidden");
   if(!Directory.Exists(path))result.Add(Path.GetRelativePath(save,path),File.ReadAllBytes(path));
  }
  if(!result.ContainsKey("business-world.json")||!result.ContainsKey("business-world.lock"))throw new InvalidDataException("save_required_files");return result;
 }
 internal static bool Same(Dictionary<string,byte[]> before,string save,bool heldLease)
 {
  var actual=Directory.GetFiles(save,"*",SearchOption.AllDirectories).Select(p=>Path.GetRelativePath(save,p)).Order().ToArray();
  return actual.SequenceEqual(before.Keys.Order())&&before.All(p=>heldLease&&p.Key=="business-world.lock"?new FileInfo(Path.Combine(save,p.Key)).Length==p.Value.Length:File.ReadAllBytes(Path.Combine(save,p.Key)).SequenceEqual(p.Value));
 }
}
