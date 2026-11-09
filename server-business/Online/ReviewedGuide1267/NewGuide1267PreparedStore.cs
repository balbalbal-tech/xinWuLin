using System.Text.Json;
using System.Text.Json.Serialization;
using G=XinWuLin.GenericNewQuest;
using D=XinWuLin.NewQuest1201.Persistence.Durability.QuestStoreDurability;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// A separate, pre-activation save envelope. Never an IQuestJournal or world/pose
// authority: opening this file cannot accept, complete or reward any task.
internal sealed class NewGuide1267PreparedStore : IDisposable
{
 internal const string Profile="NEW-guide1267-prepared-source-root-v1-20261108";
 const string RootFile="source-root.json",LeaseFile="owner.lease";
 sealed record Root(int Version,string Profile,string RootId,string BindingIdentity,string DeploymentIdentity,string NpcIdentity,string DurabilityContract,string Phase,string RootSha256);
 readonly FileStream lease;
 internal string RootIdentity{get;}
 internal string BindingIdentity{get;}
 internal bool RequiresAuthoritativeWorld=>true;
 NewGuide1267PreparedStore(FileStream lease,Root root){this.lease=lease;RootIdentity=root.RootSha256;BindingIdentity=root.BindingIdentity;}
 internal static NewGuide1267PreparedStore Create(string directory,NewGuide1267SourceBinding binding)
 {
  ArgumentNullException.ThrowIfNull(binding);string root=CheckedRoot(directory);
  if(Directory.Exists(root)||File.Exists(root))throw Bad("fresh_nonexistent_required");
  D.PrepareNewDirectory(root);D.SyncDirectory(Path.GetDirectoryName(root)!);
  var lease=D.OpenFile(Path.Combine(root,LeaseFile),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
  try
  {
   if(Directory.EnumerateFileSystemEntries(root).Any(p=>Path.GetFileName(p)!=LeaseFile))throw Bad("creation_race");
   var record=new Root(1,Profile,Guid.NewGuid().ToString("N"),binding.Identity,binding.Deployment.Sha256,NewGuide1267SourceBinding.NpcArtifactIdentity,D.ContractId,"AwaitingAuthoritativeWorld","");
   record=record with{RootSha256=G.Policy.Hash(record)};
   string pending=Path.Combine(root,"source-root.pending");
   using(var stream=D.OpenFile(pending,FileMode.CreateNew,FileAccess.Write,FileShare.None,FileOptions.WriteThrough))
   {byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(record);stream.Write(bytes);stream.Flush(true);}
   D.MoveNoReplace(pending,Path.Combine(root,RootFile));D.SyncDirectory(root);
   return new(lease,Read(root,binding));
  }
  catch{lease.Dispose();throw;}
 }
 internal static NewGuide1267PreparedStore Open(string directory,NewGuide1267SourceBinding binding)
 {
  ArgumentNullException.ThrowIfNull(binding);string root=CheckedRoot(directory);
  // Check all entries before opening any writer handle, including on foreign roots.
  Layout(root);if(!File.Exists(Path.Combine(root,LeaseFile)))throw Bad("lease_missing");
  var lease=D.OpenFile(Path.Combine(root,LeaseFile),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
  try{return new(lease,Read(root,binding));}catch{lease.Dispose();throw;}
 }
 static string CheckedRoot(string directory)
 {if(!Path.IsPathFullyQualified(directory))throw Bad("absolute_root_required");string root=Path.GetFullPath(directory);D.EnsureSupportedRoot(root);return root;}
 static void Layout(string root)
 {
  if(!Directory.Exists(root))throw Bad("missing_not_created");
  var names=Directory.EnumerateFileSystemEntries(root).Select(Path.GetFileName).Order(StringComparer.Ordinal).ToArray();
  if(!names.SequenceEqual(new[]{LeaseFile,RootFile}))throw Bad("exact_prepared_layout");
 }
 static Root Read(string directory,NewGuide1267SourceBinding binding)
 {
  Layout(directory);using var stream=D.OpenFile(Path.Combine(directory,RootFile),FileMode.Open,FileAccess.Read,FileShare.Read);
  if(stream.Length is <1 or >8192)throw Bad("root_budget");byte[] bytes=new byte[(int)stream.Length];stream.ReadExactly(bytes);if(stream.ReadByte()!=-1)throw Bad("root_changed");
  using var doc=JsonDocument.Parse(bytes);var names=new HashSet<string>();foreach(var p in doc.RootElement.EnumerateObject())if(!names.Add(p.Name))throw Bad("duplicate_field");
  var record=JsonSerializer.Deserialize<Root>(bytes,new JsonSerializerOptions{UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow})??throw Bad("root_required");
  if(record.Version!=1||record.Profile!=Profile||record.Phase!="AwaitingAuthoritativeWorld"||record.RootId is not {Length:32}||!record.RootId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')||record.DurabilityContract!=D.ContractId||record.BindingIdentity!=binding.Identity||record.DeploymentIdentity!=binding.Deployment.Sha256||record.NpcIdentity!=NewGuide1267SourceBinding.NpcArtifactIdentity||record.RootSha256!=G.Policy.Hash(record with{RootSha256=""}))throw Bad("root_identity_or_phase");
  return record;
 }
 public void Dispose()=>lease.Dispose();
 static InvalidDataException Bad(string reason)=>new("guide1267_prepared_store_"+reason);
}
