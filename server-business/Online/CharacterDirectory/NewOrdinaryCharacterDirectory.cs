using System.Security.Cryptography;
using Jianxia2.Shared.ConfiguredWorld;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201.Persistence.Durability;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// NEW local account directory component. No RPC/default startup or shared-world admission.
// A root factory is trusted server code; clients never supply it or a filesystem path.
internal sealed record NewCharacterRootDescriptor(string CharacterId,string Name,int Career);
internal interface INewCharacterRootSession:IDisposable { NewCharacterRootDescriptor Descriptor{get;} NewConfiguredManualLevelWorldSave WorldSave{get;} }
internal interface INewCharacterRootFactory
{
 string Identity{get;}
 // Trusted composition chooses the creation domain; persisted/client integers do not.
 OrdinaryGenericFreshCreationPolicy CreatePolicy(string name,int career)=>OrdinaryGenericFreshCreationPolicy.CreateNamed(name,career);
 NewCharacterRootDescriptor Create(string directory,OrdinaryGenericFreshCreationPolicy creation);
 NewCharacterRootDescriptor Inspect(string directory,OrdinaryGenericFreshCreationPolicy creation);
 INewCharacterRootSession Open(string directory,OrdinaryGenericFreshCreationPolicy creation);
}
internal sealed class NewCharacterManagementLease { internal NewCharacterManagementLease(){} }
internal sealed class NewCharacterCreationPermit
{
 internal readonly NewCharacterManagementLease Owner;internal readonly Guid Operation;internal readonly OrdinaryGenericFreshCreationPolicy Creation;internal readonly long Revision,Issued;
 internal NewCharacterCreationPermit(NewCharacterManagementLease owner,Guid operation,OrdinaryGenericFreshCreationPolicy creation,long revision,long issued){Owner=owner;Operation=operation;Creation=creation;Revision=revision;Issued=issued;}
}
internal sealed class NewTrustedCharacterHandle
{
 public NewCharacterDirectoryRow Character{get;}
 internal NewTrustedCharacterHandle(NewCharacterDirectoryRow character){Character=character;}
 public override string ToString()=>"Trusted character selection (no path or credential)";
}
internal enum NewCharacterDirectoryFaultPoint { AfterIntent,AfterRootBeforeReceipt,AfterReceipt,AfterSnapshotRename }
internal sealed class NewOrdinaryCharacterDirectory:IDisposable
{
 internal const string Profile="NEW-ordinary-named-character-directory-v1";
 internal const int MaximumCharacters=16,MaximumSnapshots=4096;
 sealed record Entry(Guid Operation,string Slot,string Name,int Career,string NamePolicy,string Stage,string? Character,long ReceiptRevision);
 sealed record State(int Version,string Profile,string Durability,string Directory,string Factory,string CredentialHash,long Revision,string PreviousHash,Entry[] Entries);
 static readonly JsonSerializerOptions Json=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=12};
 readonly object gate=new();readonly string root;readonly INewCharacterRootFactory factory;readonly FileStream lease;readonly TimeProvider clock;readonly Action<NewCharacterDirectoryFaultPoint>? faults;
 State state;string stateHash;bool busy,disposed,writeFaulted;NewCharacterManagementLease? manager;NewCharacterCreationPermit? permit;NewTrustedCharacterHandle? selected;Gameplay? active;
 private NewOrdinaryCharacterDirectory(string root,INewCharacterRootFactory factory,FileStream lease,State state,string hash,TimeProvider clock,Action<NewCharacterDirectoryFaultPoint>? faults)
 {this.root=root;this.factory=factory;this.lease=lease;this.state=state;stateHash=hash;this.clock=clock;this.faults=faults;}
 internal string FactoryIdentity=>Run(()=>factory.Identity);
 internal bool RequiresColdReopen=>Run(()=>writeFaulted);
 internal static NewOrdinaryCharacterDirectory CreateFresh(string directory,INewCharacterRootFactory factory,string managementCredential,TimeProvider? clock=null,Action<NewCharacterDirectoryFaultPoint>? faults=null)
 {
  ValidateCredential(managementCredential);RequireFactory(factory);string root=Path.GetFullPath(directory);QuestStoreDurability.EnsureSupportedRoot(root);
  if(Directory.Exists(root))throw Bad("fresh_directory_required");if(!Directory.Exists(Path.GetDirectoryName(root)))throw Bad("existing_durable_parent_required");QuestStoreDurability.PrepareNewDirectory(root);
  FileStream? lease=null;
  try
  {
   lease=QuestStoreDurability.OpenFile(Path.Combine(root,"directory.lease"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
   QuestStoreDurability.PrepareNewDirectory(Path.Combine(root,"characters"));
   var state=new State(1,Profile,QuestStoreDurability.ContractId,Guid.NewGuid().ToString("N"),factory.Identity,Hash(Encoding.ASCII.GetBytes(managementCredential)),0,"",[]);
   var result=new NewOrdinaryCharacterDirectory(root,factory,lease,state,"",clock??TimeProvider.System,faults);result.Publish(state);QuestStoreDurability.SyncDirectory(Path.GetDirectoryName(root)!);return result;
  }
  catch{lease?.Dispose();throw;}
 }
 internal static NewOrdinaryCharacterDirectory Open(string directory,INewCharacterRootFactory factory,TimeProvider? clock=null,Action<NewCharacterDirectoryFaultPoint>? faults=null)
 {
  RequireFactory(factory);string root=Path.GetFullPath(directory);QuestStoreDurability.EnsureSupportedRoot(root);NoLink(root);
  if(!Directory.Exists(root)||!File.Exists(Path.Combine(root,"directory-0000000000000000.json"))||!File.Exists(Path.Combine(root,"directory.lease")))throw Bad("directory_missing_or_incomplete");NoLink(Path.Combine(root,"directory.lease"));var lease=QuestStoreDurability.OpenFile(Path.Combine(root,"directory.lease"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
  try
  {
   var files=Directory.GetFiles(root,"directory-*.json").Order(StringComparer.Ordinal).ToArray();if(files.Length is <1 or >MaximumSnapshots)throw Bad("history_budget");
   State? previous=null;string hash="";
   for(int i=0;i<files.Length;i++)
   {
    if(Path.GetFileName(files[i])!=$"directory-{i:D16}.json")throw Bad("history_gap");NoLink(files[i]);var info=new FileInfo(files[i]);if(info.Length is <1 or >1024*1024)throw Bad("snapshot_budget");
    byte[] bytes=File.ReadAllBytes(files[i]);var next=JsonSerializer.Deserialize<State>(bytes,Json)??throw Bad("snapshot_null");ValidateState(next,factory);
    if(next.Revision!=i||next.PreviousHash!=hash)throw Bad("history_identity");if(previous is not null)ValidateTransition(previous,next);else if(next.Entries.Length!=0)throw Bad("nonempty_genesis");previous=next;hash=Hash(bytes);
   }
   NoLink(Path.Combine(root,"characters"));QuestStoreDurability.SyncDirectory(root);return new(root,factory,lease,previous!,hash,clock??TimeProvider.System,faults);
  }
  catch{lease.Dispose();throw;}
 }
 internal NewCharacterManagementLease Authenticate(string credential)=>Run(()=>
 {
  Menu();ValidateCredential(credential);var digest=Hash(Encoding.ASCII.GetBytes(credential));if(!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(digest),Encoding.ASCII.GetBytes(state.CredentialHash)))throw Bad("management_authentication");
  permit=null;selected=null;return manager=new();
 });
 internal NewCharacterDirectoryListing List(NewCharacterManagementLease owner)=>Run<NewCharacterDirectoryListing>(()=>{Owner(owner);return new(state.Directory,state.Revision,state.Entries.Where(x=>x.Stage=="Committed").Select(Row).ToArray());});
 internal NewCharacterCreationOutcome Outcome(NewCharacterManagementLease owner,Guid operation)=>Run(()=>{Owner(owner);return OutcomeOf(state.Entries.SingleOrDefault(x=>x.Operation==operation),operation);});
 internal NewCharacterCreationPermit PrepareCreate(NewCharacterManagementLease owner,long revision,Guid operation,string name,int career)=>Run(()=>
 {
  Owner(owner);Menu();Writable();var creation=factory.CreatePolicy(name,career);if(operation==Guid.Empty||revision!=state.Revision)throw Bad("create_scope");
  var old=state.Entries.SingleOrDefault(x=>x.Operation==operation);if(old is not null&&!Same(old,creation))throw Bad("operation_payload_conflict");
  if(old is null&&(state.Entries.Length>=MaximumCharacters||state.Entries.Any(x=>x.Stage=="Pending")))throw Bad("creation_budget_or_pending");
  selected=null;return permit=new(owner,operation,creation,revision,clock.GetTimestamp());
 });
 internal NewCharacterCreationOutcome ConfirmCreate(NewCharacterManagementLease owner,NewCharacterCreationPermit proof)=>Run(()=>
 {
  Owner(owner);Menu();Writable();if(proof is null||!ReferenceEquals(proof.Owner,owner))throw Bad("create_permit_owner");
  var entry=state.Entries.SingleOrDefault(x=>x.Operation==proof.Operation);if(entry is not null&&!Same(entry,proof.Creation))throw Bad("operation_payload_conflict");
  if(entry?.Stage=="Committed")return OutcomeOf(entry,proof.Operation);
  var elapsed=clock.GetElapsedTime(proof.Issued);if(!ReferenceEquals(permit,proof)||proof.Revision!=state.Revision||elapsed<TimeSpan.Zero||elapsed>TimeSpan.FromSeconds(60))throw Bad("create_permit_expired_or_retired");
  try
  {
   if(entry is null)
   {
    entry=new(proof.Operation,Guid.NewGuid().ToString("N"),proof.Creation.Name,proof.Creation.Career,proof.Creation.NamePolicyId!,"Pending",null,0);
    Append(state.Entries.Append(entry).ToArray());faults?.Invoke(NewCharacterDirectoryFaultPoint.AfterIntent);
   }
   string path=RootPath(entry);var descriptor=Directory.Exists(path)?factory.Inspect(path,proof.Creation):factory.Create(path,proof.Creation);Match(entry,descriptor);
   faults?.Invoke(NewCharacterDirectoryFaultPoint.AfterRootBeforeReceipt);var committed=Commit(entry,descriptor);permit=null;faults?.Invoke(NewCharacterDirectoryFaultPoint.AfterReceipt);return OutcomeOf(committed,proof.Operation);
  }
  catch{writeFaulted=true;permit=null;selected=null;throw;}
 });
 // Reopen/explicit recovery can publish a receipt for an already completed managed root.
 // Partial/foreign roots fail closed. No root is deleted, renamed, repaired or relabelled here.
 internal NewCharacterCreationOutcome Recover(NewCharacterManagementLease owner,Guid operation)=>Run(()=>
 {
  Owner(owner);Menu();Writable();var entry=state.Entries.SingleOrDefault(x=>x.Operation==operation)??throw Bad("unknown_operation");if(entry.Stage=="Committed")return OutcomeOf(entry,operation);
  string path=RootPath(entry);if(!Directory.Exists(path))return OutcomeOf(entry,operation);
  try{var descriptor=factory.Inspect(path,Creation(entry,factory));Match(entry,descriptor);var done=Commit(entry,descriptor);writeFaulted=false;permit=null;return OutcomeOf(done,operation);}catch{writeFaulted=true;throw;}
 });
 internal NewTrustedCharacterHandle Select(NewCharacterManagementLease owner,long revision,string slotId)=>Run(()=>
 {
  Owner(owner);Menu();Writable();if(revision!=state.Revision)throw Bad("selection_revision");var entry=state.Entries.SingleOrDefault(x=>x.Slot==slotId&&x.Stage=="Committed")??throw Bad("unknown_owned_slot");
  var descriptor=factory.Inspect(RootPath(entry),Creation(entry,factory));Match(entry,descriptor);permit=null;return selected=new(Row(entry));
 });
 internal INewCharacterRootSession OpenGameplay(NewCharacterManagementLease owner,NewTrustedCharacterHandle handle)=>Run(()=>
 {
  Owner(owner);Menu();Writable();if(handle is null||!ReferenceEquals(selected,handle))throw Bad("selection_handle_retired");
  var entry=state.Entries.Single(x=>x.Slot==handle.Character.SlotId&&x.Stage=="Committed");INewCharacterRootSession? opened=null;
  try{opened=factory.Open(RootPath(entry),Creation(entry,factory));Match(entry,opened.Descriptor);permit=null;selected=null;return (INewCharacterRootSession)(active=new Gameplay(this,opened));}
  catch{opened?.Dispose();selected=null;throw;}
 });
 internal bool IsCurrentGameplay(NewCharacterManagementLease owner,INewCharacterRootSession game,string directoryId,long revision,NewCharacterDirectoryRow character)=>Run(()=>
  ReferenceEquals(manager,owner)&&ReferenceEquals(active,game)&&!writeFaulted&&state.Directory==directoryId&&state.Revision==revision&&state.Entries.Any(e=>e.Stage=="Committed"&&Row(e)==character));
 sealed class Gameplay(NewOrdinaryCharacterDirectory owner,INewCharacterRootSession inner):INewCharacterRootSession
 {
  public NewCharacterRootDescriptor Descriptor=>inner.Descriptor;bool closed;
  public NewConfiguredManualLevelWorldSave WorldSave=>owner.Run(()=>{if(closed||owner.writeFaulted||!ReferenceEquals(owner.active,this))throw Bad("gameplay_owner_retired");return inner.WorldSave;});
  public void Dispose(){owner.Run(()=>{if(closed)return 0;if(!ReferenceEquals(owner.active,this))throw Bad("gameplay_owner_retired");try{inner.Dispose();closed=true;owner.active=null;owner.selected=null;return 0;}catch{owner.writeFaulted=true;throw;}});}
 }
 Entry Commit(Entry entry,NewCharacterRootDescriptor descriptor)
 {var done=entry with{Stage="Committed",Character=descriptor.CharacterId,ReceiptRevision=checked(state.Revision+1)};Append(state.Entries.Select(x=>x.Operation==entry.Operation?done:x).ToArray());return done;}
 void Append(Entry[] entries){if(state.Revision>=MaximumSnapshots-1)throw Bad("history_budget");var next=state with{Revision=checked(state.Revision+1),PreviousHash=stateHash,Entries=entries};ValidateTransition(state,next);Publish(next);}
 void Publish(State next)
 {
  ValidateState(next,factory);string target=Path.Combine(root,$"directory-{next.Revision:D16}.json"),pending=Path.Combine(root,$"pending-{Guid.NewGuid():N}.json");byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(next,Json);
  using(var f=QuestStoreDurability.OpenFile(pending,FileMode.CreateNew,FileAccess.Write,FileShare.None,FileOptions.WriteThrough)){f.Write(bytes);f.Flush(true);}QuestStoreDurability.MoveNoReplace(pending,target);faults?.Invoke(NewCharacterDirectoryFaultPoint.AfterSnapshotRename);QuestStoreDurability.SyncDirectory(root);state=next;stateHash=Hash(bytes);
 }
 string RootPath(Entry e){if(!Guid.TryParseExact(e.Slot,"N",out _))throw Bad("storage_key");string parent=Path.Combine(root,"characters"),path=Path.Combine(parent,e.Slot);NoLink(parent);if(Directory.Exists(path)||File.Exists(path))NoLink(path);return path;}
 static OrdinaryGenericFreshCreationPolicy Creation(Entry e,INewCharacterRootFactory factory)=>factory.CreatePolicy(e.Name,e.Career);
 static bool Same(Entry e,OrdinaryGenericFreshCreationPolicy p)=>e.Name==p.Name&&e.Career==p.Career&&e.NamePolicy==p.NamePolicyId;
 static NewCharacterDirectoryRow Row(Entry e)=>new(e.Slot,e.Character!,e.Name,e.Career,e.NamePolicy);
 NewCharacterCreationOutcome OutcomeOf(Entry? e,Guid id)=>new(e?.Stage??"NotFound",state.Directory,e?.Stage=="Committed"?e.ReceiptRevision:state.Revision,id,e?.Stage=="Committed"?Row(e):null);
 static void Match(Entry entry,NewCharacterRootDescriptor actual){if(string.IsNullOrEmpty(actual.CharacterId)||actual.CharacterId.Length>128||actual.Name!=entry.Name||actual.Career!=entry.Career||entry.Character is not null&&entry.Character!=actual.CharacterId)throw Bad("actual_root_descriptor");}
 static void ValidateState(State s,INewCharacterRootFactory factory)
 {
  if(s.Version!=1||s.Profile!=Profile||s.Durability!=QuestStoreDurability.ContractId||s.Factory!=factory.Identity||!Guid.TryParseExact(s.Directory,"N",out _)||s.Revision<0||s.CredentialHash.Length!=64||s.CredentialHash.Any(c=>!char.IsAsciiHexDigit(c))||s.Entries is null||s.Entries.Length>MaximumCharacters)throw Bad("directory_shape");
  if(s.Entries.Select(x=>x.Operation).Distinct().Count()!=s.Entries.Length||s.Entries.Select(x=>x.Slot).Distinct().Count()!=s.Entries.Length)throw Bad("directory_duplicates");
  foreach(var e in s.Entries){var p=Creation(e,factory);if(e.Operation==Guid.Empty||!Guid.TryParseExact(e.Slot,"N",out _)||!Same(e,p)||e.Stage is not("Pending" or "Committed")||e.Stage=="Pending"&&(e.Character is not null||e.ReceiptRevision!=0)||e.Stage=="Committed"&&(string.IsNullOrEmpty(e.Character)||e.ReceiptRevision<1||e.ReceiptRevision>s.Revision))throw Bad("entry_shape");}
 }
 static void ValidateTransition(State a,State b)
 {
  if(a.Durability!=b.Durability||a.Directory!=b.Directory||a.Factory!=b.Factory||a.CredentialHash!=b.CredentialHash||b.Revision!=a.Revision+1)throw Bad("history_scope");
  if(b.Entries.Length==a.Entries.Length+1){if(!a.Entries.SequenceEqual(b.Entries.Take(a.Entries.Length))||b.Entries[^1].Stage!="Pending")throw Bad("intent_transition");return;}
  if(b.Entries.Length!=a.Entries.Length)throw Bad("history_entry_count");int changed=0;
  for(int i=0;i<a.Entries.Length;i++)if(a.Entries[i]!=b.Entries[i]){var old=a.Entries[i];var next=b.Entries[i];if(old.Stage!="Pending"||next.Stage!="Committed"||next.ReceiptRevision!=b.Revision||(old with{Stage=next.Stage,Character=next.Character,ReceiptRevision=next.ReceiptRevision})!=next)throw Bad("receipt_transition");changed++;}
  if(changed!=1)throw Bad("one_receipt_transition");
 }
 void Owner(NewCharacterManagementLease owner){if(!ReferenceEquals(manager,owner)||owner is null)throw Bad("management_lease_retired");}
 void Menu(){if(active is not null)throw Bad("gameplay_session_busy");}
 void Writable(){if(writeFaulted)throw Bad("directory_outcome_unknown_reopen_required");}
 T Run<T>(Func<T> action){lock(gate){if(disposed||busy)throw Bad("disposed_or_reentrant");busy=true;try{return action();}finally{busy=false;}}}
 static void ValidateCredential(string s){if(s is null||s.Length!=64||s.Any(c=>!char.IsAsciiHexDigit(c)))throw Bad("credential_shape");}
 static void RequireFactory(INewCharacterRootFactory f){if(f is null||string.IsNullOrWhiteSpace(f.Identity)||f.Identity.Length>256)throw Bad("trusted_factory");}
 static void NoLink(string path){if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw Bad("reparse_point");}
 static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
 static InvalidDataException Bad(string code)=>new("ordinary_character_directory_"+code);
 public void Dispose(){lock(gate){if(disposed)return;if(busy||active is not null)throw Bad("close_gameplay_before_directory");disposed=true;manager=null;permit=null;selected=null;lease.Dispose();}}
}
