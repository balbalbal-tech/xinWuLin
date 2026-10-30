using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.NewQuest1201.Persistence.Durability;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Local bootstrap envelope. No character is created until an authenticated lobby request.
internal sealed class NewOrdinaryCharacterDirectoryBootstrap:IDisposable
{
 internal const string Marker="character-directory-launch.json",DirectoryName="directory",LeaseFile="character-directory-launch.lease",ReadyFile="character-directory-ready.json";
 sealed record Header(int Version,string Profile,string Durability,string Factory);
 sealed record Ready(int Version,string DirectoryId);
 static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=8};
 readonly FileStream lease;internal NewOrdinaryCharacterDirectory Directory{get;}
 NewOrdinaryCharacterDirectoryBootstrap(FileStream lease,NewOrdinaryCharacterDirectory directory){this.lease=lease;Directory=directory;}
 internal static NewOrdinaryCharacterDirectoryBootstrap OpenOrCreate(string path,INewCharacterRootFactory factory)
 {
  if(!Path.IsPathFullyQualified(path))throw Bad("absolute_path");string root=Path.GetFullPath(path);QuestStoreDurability.EnsureSupportedRoot(root);
  if(!System.IO.Directory.Exists(Path.GetDirectoryName(root)))throw Bad("existing_durable_parent_required");
  var expected=new Header(1,NewOrdinaryCharacterDirectoryLaunch.Profile,QuestStoreDurability.ContractId,factory.Identity);
  string marker=Path.Combine(root,Marker),tokenFile=Path.Combine(root,NewOrdinaryCharacterDirectoryLaunch.TokenFile),child=Path.Combine(root,DirectoryName);
  bool existing=System.IO.Directory.Exists(root)&&System.IO.Directory.EnumerateFileSystemEntries(root).Any();
  if(existing)
  {
   NoLink(root);foreach(string entry in System.IO.Directory.EnumerateFileSystemEntries(root))
   {NoLink(entry);string name=Path.GetFileName(entry);if(name!=Marker&&name!=NewOrdinaryCharacterDirectoryLaunch.TokenFile&&name!=DirectoryName&&name!=LeaseFile&&name!=ReadyFile&&!(name.StartsWith("pending-bootstrap-",StringComparison.Ordinal)&&name.EndsWith(".tmp",StringComparison.Ordinal)))throw Bad("foreign_root_no_import");}
   if(!File.Exists(marker))throw Bad("incomplete_envelope_no_reset");
   var bytes=Read(marker,4096);using var doc=JsonDocument.Parse(bytes);var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in doc.RootElement.EnumerateObject())if(!seen.Add(p.Name))throw Bad("duplicate_header");
   if(JsonSerializer.Deserialize<Header>(bytes,Json)!=expected)throw Bad("deployment_or_durability_mismatch_new_directory_required");
  }
  else{QuestStoreDurability.PrepareNewDirectory(root);QuestStoreDurability.SyncDirectory(Path.GetDirectoryName(root)!);}
  FileStream? lease=null;NewOrdinaryCharacterDirectory? directory=null;
  try
  {
   lease=QuestStoreDurability.OpenFile(Path.Combine(root,LeaseFile),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
   if(!existing){if(System.IO.Directory.EnumerateFileSystemEntries(root).Any(x=>Path.GetFileName(x)!=LeaseFile))throw Bad("creation_race");Publish(root,Marker,JsonSerializer.SerializeToUtf8Bytes(expected,Json));}
   bool readyExists=File.Exists(Path.Combine(root,ReadyFile));if(readyExists&&!System.IO.Directory.Exists(child))throw Bad("initialized_directory_missing_no_recreation");
   if(!File.Exists(tokenFile))
   {
    if(readyExists||System.IO.Directory.Exists(child)||File.Exists(child))throw Bad("missing_management_credential_no_regeneration");
    string generated=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();Publish(root,NewOrdinaryCharacterDirectoryLaunch.TokenFile,Encoding.ASCII.GetBytes(generated+"\n"));
   }
   string credential=Encoding.ASCII.GetString(Read(tokenFile,128)).Trim();if(credential.Length!=64||credential.Any(c=>!char.IsAsciiHexDigit(c)))throw Bad("credential_file_shape_no_regeneration");
   directory=System.IO.Directory.Exists(child)?NewOrdinaryCharacterDirectory.Open(child,factory):NewOrdinaryCharacterDirectory.CreateFresh(child,factory,credential);
   var owner=directory.Authenticate(credential); // Verifies the local credential, no root/character write.
   var ready=new Ready(1,directory.List(owner).DirectoryId);
   if(readyExists){if(JsonSerializer.Deserialize<Ready>(Read(Path.Combine(root,ReadyFile),1024),Json)!=ready)throw Bad("initialized_directory_identity");}
   else Publish(root,ReadyFile,JsonSerializer.SerializeToUtf8Bytes(ready,Json));
   QuestStoreDurability.SyncDirectory(root);return new(lease,directory);
  }
  catch{directory?.Dispose();lease?.Dispose();throw;}
 }
 static byte[] Read(string path,int maximum){NoLink(path);using var f=File.OpenRead(path);if(f.Length is <1||f.Length>maximum)throw Bad("bounded_regular_file");byte[] b=new byte[(int)f.Length];f.ReadExactly(b);return b;}
 static void Publish(string root,string name,byte[] bytes)
 {string pending=Path.Combine(root,"pending-bootstrap-"+Guid.NewGuid().ToString("N")+".tmp");using(var f=QuestStoreDurability.OpenFile(pending,FileMode.CreateNew,FileAccess.Write,FileShare.None,FileOptions.WriteThrough)){if(name==NewOrdinaryCharacterDirectoryLaunch.TokenFile&&!OperatingSystem.IsWindows())File.SetUnixFileMode(pending,UnixFileMode.UserRead|UnixFileMode.UserWrite);f.Write(bytes);f.Flush(true);}QuestStoreDurability.MoveNoReplace(pending,Path.Combine(root,name));QuestStoreDurability.SyncDirectory(root);}
 static void NoLink(string path){for(string? p=Path.GetFullPath(path);p is not null;p=Path.GetDirectoryName(p))if((File.Exists(p)||System.IO.Directory.Exists(p))&&(File.GetAttributes(p)&FileAttributes.ReparsePoint)!=0)throw Bad("reparse_point");}
 static InvalidDataException Bad(string code)=>new("character_directory_bootstrap_"+code);
 public void Dispose(){Directory.Dispose();lease.Dispose();}
}
