using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.SourcePresentationAuthoring;
public sealed record AuthoringRequest(int Version,string Mode,int SourceGsMapId,uint MobileMapId,string EnvelopePath,string EnvelopeSha256,
 string DynamicCatalogSha256,string? FixedCatalogSha256,string DescriptorCatalogPath,string DescriptorCatalogSha256,string DescriptorEvidencePath,string DescriptorEvidenceSha256,string DescriptorId,string MapsPath,string NavigationPath,
 string AssetRoot,string HostProjectionPath,string HostProjectionSha256,string BusinessDataPath,
 string AdventureNavigationPath,string AdventureNavigationSha256,string HostMobileNavigationPath,string HostMobileNavigationSha256,string SaveDirectory,int Port);
internal static class Input
{
 internal static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=32,WriteIndented=true};
 internal static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
 internal static void Require(bool value,string reason){if(!value)throw new InvalidDataException("presentation_authoring:"+reason);}
 internal static void Hex(string h,int n){Require(h is not null&&h.Length==n&&h.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f'),"hash_format");}
 internal static string PathCheck(string path,bool exists=true,bool directory=false)
 {
  Require(!string.IsNullOrWhiteSpace(path)&&Path.IsPathFullyQualified(path)&&!path.Split(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar).Any(x=>x is "." or ".."),"absolute_safe_path");
  string full=Path.GetFullPath(path);string? at=full;
  while(at is not null){if(File.Exists(at)||Directory.Exists(at))Require((File.GetAttributes(at)&FileAttributes.ReparsePoint)==0,"symlink");at=Path.GetDirectoryName(at);}
  if(exists)Require(directory?Directory.Exists(full):File.Exists(full),"missing_input");return full;
 }
 internal static byte[] Read(string path,int budget,string? pin=null)
 {
  PathCheck(path);using var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
  Require(f.Length>0&&f.Length<=budget,"file_budget");var b=new byte[checked((int)f.Length)];f.ReadExactly(b);
  if(pin is not null){Hex(pin,64);Require(Hash(b)==pin,"input_hash");}return b;
 }
 internal static void Unique(JsonElement e)
 {
  if(e.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in e.EnumerateObject()){Require(names.Add(p.Name),"duplicate_field");Unique(p.Value);}}
  else if(e.ValueKind==JsonValueKind.Array)foreach(var x in e.EnumerateArray())Unique(x);
 }
 internal static T Parse<T>(byte[] bytes){using var d=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=32});Unique(d.RootElement);if(typeof(T)==typeof(AuthoringRequest)){var required=typeof(T).GetProperties().Select(p=>JsonNamingPolicy.CamelCase.ConvertName(p.Name)).ToArray();Require(d.RootElement.ValueKind==JsonValueKind.Object&&required.All(n=>d.RootElement.TryGetProperty(n,out _)),"missing_request_field");foreach(var p in typeof(T).GetProperties().Where(p=>p.PropertyType==typeof(string)&&p.Name!="FixedCatalogSha256")){var v=d.RootElement.GetProperty(JsonNamingPolicy.CamelCase.ConvertName(p.Name));Require(v.ValueKind==JsonValueKind.String&&!string.IsNullOrWhiteSpace(v.GetString()),"null_or_empty_request_field");}}return JsonSerializer.Deserialize<T>(bytes,Json)??throw new InvalidDataException("authoring_null");}
 internal static void Write(string path,byte[] bytes){using var f=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None);f.Write(bytes);f.Flush(true);}
 internal static void WriteJson(string path,object value)=>Write(path,JsonSerializer.SerializeToUtf8Bytes(value,Json));
}
