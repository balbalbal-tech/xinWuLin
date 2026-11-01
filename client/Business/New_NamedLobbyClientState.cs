using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public enum NewNamedLobbyAction { List, Create, Outcome, Select }
// Local trusted-adapter command, deliberately NOT a wire packet or server authorization.
public sealed class NewNamedLobbyRequest
{
 public long Sequence{get;} public NewNamedLobbyAction Action{get;} public object Owner{get;}
 public string DirectoryId{get;} public long DirectoryRevision{get;} public Guid OperationId{get;}
 public string? Name{get;} public int? Career{get;} public NewCharacterSelectionIntent? Selection{get;}
 public string NamePolicyId=>NewOrdinaryCharacterDirectoryContract.NamePolicyId;
 internal bool Sent,Settled,Unknown;
 internal NewNamedLobbyRequest(long sequence,NewNamedLobbyAction action,object owner,string directory,long revision,Guid operation=default,string? name=null,int? career=null,NewCharacterSelectionIntent? selection=null)
 {Sequence=sequence;Action=action;Owner=owner;DirectoryId=directory;DirectoryRevision=revision;OperationId=operation;Name=name;Career=career;Selection=selection;}
}
// Pure state only. Caller supplies an authenticated owner and strictly decoded shared DTO.
// No credentials, files, public opcodes, root factory, gameplay Join or selection receipt here.
public sealed class NewNamedLobbyClientState
{
 readonly Action<NewNamedLobbyRequest> send;
 readonly ConditionalWeakTable<NewCareerCreationSnapshot,NewNamedLobbyRequest> createIssued=new();
 readonly ConditionalWeakTable<NewRoleSelectionSnapshot,NewNamedLobbyRequest> selectIssued=new();
 readonly ConditionalWeakTable<object,object> neverSent=new();
 object? owner;NewCharacterDirectoryListing? listing;NewNamedLobbyRequest? mutation,read;
 long sequence,display,lastCreatedRevision;int window;bool needsListing,gameplayPending;string? receiptDirectory;
 NewCareerCreationSnapshot? creation;NewRoleSelectionSnapshot? selection;
 public INewSourceCareerCreationAdapter Creator{get;}public INewSourceRoleSelectionAdapter Selector{get;}
 public NewNamedLobbyRequest? PendingMutation=>mutation;public NewNamedLobbyRequest? PendingRead=>read;
 public NewCharacterDirectoryRow? LastCreated{get;private set;}
 public bool NeedsListing=>needsListing;
 public NewNamedLobbyClientState(Action<NewNamedLobbyRequest> send){this.send=send;Creator=new CreatorAdapter(this);Selector=new SelectorAdapter(this);}
 public void BindAuthenticatedDirectory(object authenticatedOwner,NewCharacterDirectoryListing admitted)
 {
  ArgumentNullException.ThrowIfNull(authenticatedOwner);ValidateListing(admitted);
  ValidateListingContinuity(admitted);
  if(mutation is not null&&mutation.DirectoryId!=admitted.DirectoryId)throw new InvalidDataException("lobby_unresolved_other_directory");
  if(receiptDirectory is not null&&receiptDirectory!=admitted.DirectoryId){LastCreated=null;receiptDirectory=null;lastCreatedRevision=0;}ValidateKnownReceipt(admitted);owner=authenticatedOwner;listing=admitted with{Rows=admitted.Rows.ToArray()};read=null;needsListing=false;Refresh();
 }
 public void ShowCreator(){window=1;Refresh();}public void ShowSelector(){window=2;Refresh();}public void Close(){window=0;Refresh();}
 public void Disconnect(){gameplayPending=false;owner=null;read=null;if(mutation is not null)mutation.Unknown=true;Refresh();}
 public NewNamedLobbyRequest? RequestList()=>BeginRead(NewNamedLobbyAction.List);
 public NewNamedLobbyRequest? RequestOutcome()=>mutation?.Action==NewNamedLobbyAction.Create?BeginRead(NewNamedLobbyAction.Outcome):null;
 NewNamedLobbyRequest? BeginRead(NewNamedLobbyAction action)
 {
  if(owner is null||listing is null||read is not null||gameplayPending)return null;
  var request=read=new(++sequence,action,owner,listing.DirectoryId,listing.Revision,action==NewNamedLobbyAction.Outcome?mutation!.OperationId:default);Refresh();Dispatch(request);return request;
 }
 void Dispatch(NewNamedLobbyRequest request){try{send(request);}catch{AmbiguousFailure(request);throw;}}
 public void ObserveSendAccepted(NewNamedLobbyRequest request){if(ReferenceEquals(read,request)||ReferenceEquals(mutation,request))request.Sent=true;}
 // Trusted adapter can only call this after proving nothing was queued/sent. Generic socket failure is not proof.
 public bool ProveDefinitelyNotSent(NewNamedLobbyRequest request)
 {
  if(request.Sent||(!ReferenceEquals(read,request)&&!ReferenceEquals(mutation,request)))return false;
  request.Settled=true;if(ReferenceEquals(read,request))read=null;else{mutation=null;if(read?.Action==NewNamedLobbyAction.Outcome&&read.OperationId==request.OperationId)read=null;}Refresh();return true;
 }
 // Only the wire adapter may provide an exact authoritative pre-execution rejection.
 // Never use this for socket errors, a different request, or a prior unknown mutation.
 public bool AdmitPreExecutionRejection(NewNamedLobbyRequest request)
 {
  if(!ReferenceEquals(mutation,request)||!ReferenceEquals(owner,request.Owner)||request.Unknown)return false;
  request.Settled=true;mutation=null;read=null;Refresh();return true;
 }
 public bool AwaitSelectedGameplay(NewNamedLobbyRequest request)
 {if(!ReferenceEquals(mutation,request)||request.Action!=NewNamedLobbyAction.Select||!ReferenceEquals(owner,request.Owner))return false;gameplayPending=true;read=null;Refresh();return true;}
 // Called after the existing gameplay Join admission and matching selected-character check.
 // Leaving the lobby does not create a new usable lobby owner or unlock another Select.
 public bool AdmitSelectedGameplay(NewNamedLobbyRequest request)
 {
  if(!ReferenceEquals(mutation,request)||request.Action!=NewNamedLobbyAction.Select||!ReferenceEquals(owner,request.Owner))return false;
  request.Settled=true;mutation=null;read=null;owner=null;window=0;Refresh();return true;
 }
 // Wire adapter only: authenticated proof retires this exact old selection owner.
 // This does not assert that the old world never ran, and never settles Create.
 internal bool AdmitRetiredSelection(NewNamedLobbyRequest request,object authenticatedOwner)
 {
  if(!ReferenceEquals(owner,authenticatedOwner)||!ReferenceEquals(mutation,request)||
   request.Action!=NewNamedLobbyAction.Select||!request.Unknown||request.Settled||
   ReferenceEquals(request.Owner,authenticatedOwner))return false;
  request.Settled=true;mutation=null;gameplayPending=false;Refresh();return true;
 }
 public void AmbiguousFailure(NewNamedLobbyRequest request)
 {if(ReferenceEquals(read,request)){read=null;Refresh();}else if(ReferenceEquals(mutation,request)){request.Unknown=true;Refresh();}}
 public bool AdmitListing(NewNamedLobbyRequest request,NewCharacterDirectoryListing value)
 {
  if(!CurrentRead(request,NewNamedLobbyAction.List))return false;ValidateListing(value);
  if(value.DirectoryId!=request.DirectoryId||value.Revision<request.DirectoryRevision)throw new InvalidDataException("lobby_list_scope");
  ValidateListingContinuity(value);ValidateKnownReceipt(value);listing=value with{Rows=value.Rows.ToArray()};needsListing=false;read=null;request.Settled=true;Refresh();return true;
 }
 public bool AdmitCreationOutcome(NewNamedLobbyRequest request,NewCharacterCreationOutcome value)
 {
  var pending=mutation;
  bool direct=pending is not null&&ReferenceEquals(pending,request)&&request.Action==NewNamedLobbyAction.Create&&ReferenceEquals(owner,request.Owner);
  bool query=CurrentRead(request,NewNamedLobbyAction.Outcome)&&pending?.Action==NewNamedLobbyAction.Create&&pending.OperationId==request.OperationId;
  if(!direct&&!query)return false;
  if(value is null||value.Version!=NewOrdinaryCharacterDirectoryContract.Version||value.DirectoryId!=pending!.DirectoryId||value.OperationId!=pending.OperationId||value.Revision<0||value.State is not("NotFound" or "Pending" or "Committed"))throw new InvalidDataException("lobby_creation_outcome_scope");
  if(value.State==NewOrdinaryCharacterDirectoryContract.Committed)
  {
   ValidateRow(value.Character!);if(value.Revision<=pending.DirectoryRevision||value.Character!.Name!=pending.Name||value.Character.Career!=pending.Career)throw new InvalidDataException("lobby_creation_receipt_payload");
  }
  else if(value.Character is not null||value.Revision<request.DirectoryRevision)throw new InvalidDataException("lobby_uncommitted_character_or_revision");
  if(query){read=null;request.Settled=true;}
  if(value.State==NewOrdinaryCharacterDirectoryContract.Committed){pending.Settled=true;read=null;LastCreated=value.Character;lastCreatedRevision=value.Revision;receiptDirectory=value.DirectoryId;mutation=null;needsListing=true;}
  else pending.Unknown=true; // NotFound cannot prove a delayed Confirm will never arrive.
  Refresh();return true;
 }
 bool CurrentRead(NewNamedLobbyRequest request,NewNamedLobbyAction action)=>ReferenceEquals(read,request)&&request.Action==action&&ReferenceEquals(owner,request.Owner);
 bool Ready=>owner is not null&&listing is not null&&!needsListing&&mutation is null&&read is null;
 void Refresh()
 {
  display++;creation=null;selection=null;if(owner is null||listing is null)return;
  var phase=mutation is not null?(mutation.Unknown?NewCareerCreationPhase.OutcomeUnknown:NewCareerCreationPhase.Waiting):(Ready?NewCareerCreationPhase.Ready:NewCareerCreationPhase.Unavailable);
  string notice=mutation is not null?"先核对未决操作；关闭或刷新不会撤销请求。":needsListing?"创建已确认；须读取最新角色目录后选择。":"请选择目录角色；新建角色不改动已有角色。";
  if(window==1){creation=new(owner,display,phase,notice,NewNamedCharacterNamePolicy.Id){IssuedName=mutation?.Action==NewNamedLobbyAction.Create?mutation.Name:null,IssuedCareer=mutation?.Action==NewNamedLobbyAction.Create?mutation.Career:null};if(mutation is not null)createIssued.Add(creation,mutation);}
  if(window==2){selection=new(owner,listing.Revision,phase switch{NewCareerCreationPhase.Ready=>NewRoleSelectionPhase.Ready,NewCareerCreationPhase.Waiting=>NewRoleSelectionPhase.Waiting,NewCareerCreationPhase.OutcomeUnknown=>NewRoleSelectionPhase.OutcomeUnknown,_=>NewRoleSelectionPhase.Unavailable},listing.Rows.Select(x=>new NewRoleSelectionRow(x.SlotId,x.Name,x.Career)).ToImmutableArray(),notice);if(mutation is not null)selectIssued.Add(selection,mutation);}
 }
 bool CanCreate(NewCareerCreationSnapshot s,int career,string name)=>ReferenceEquals(creation,s)&&Ready&&career is 1 or 2 or 3&&NewNamedCharacterNamePolicy.Error(name) is null;
 void Create(NewCareerCreationSnapshot s,int career,string name)
 {
  if(!CanCreate(s,career,name)){if(!createIssued.TryGetValue(s,out _))neverSent.GetValue(s,_=>new());return;}
  var request=mutation=new(++sequence,NewNamedLobbyAction.Create,owner!,listing!.DirectoryId,listing.Revision,Guid.NewGuid(),name,career);createIssued.Add(s,request);Refresh();Dispatch(request);
 }
 bool CanSelect(NewRoleSelectionSnapshot s,string id)=>ReferenceEquals(selection,s)&&Ready&&listing!.Rows.Any(x=>x.SlotId==id);
 void Select(NewRoleSelectionSnapshot s,string id)
 {
  if(!CanSelect(s,id)){if(!selectIssued.TryGetValue(s,out _))neverSent.GetValue(s,_=>new());return;}
  var intent=new NewCharacterSelectionIntent(listing!.DirectoryId,listing.Revision,id);
  var request=mutation=new(++sequence,NewNamedLobbyAction.Select,owner!,listing.DirectoryId,listing.Revision,selection:intent);selectIssued.Add(s,request);Refresh();Dispatch(request);
  // There is intentionally no client Select-success method until a real public receipt/handoff is defined.
 }
 void ValidateListingContinuity(NewCharacterDirectoryListing value)
 {
  if(listing?.DirectoryId!=value.DirectoryId)return;
  if(value.Revision<listing.Revision)throw new InvalidDataException("lobby_directory_revision_rollback");
  if(value.Revision==listing.Revision&&!value.Rows.SequenceEqual(listing.Rows))throw new InvalidDataException("lobby_directory_same_revision_changed");
  if(listing.Rows.Any(old=>!value.Rows.Any(row=>row==old)))throw new InvalidDataException("lobby_directory_append_only_changed");
 }
 void ValidateKnownReceipt(NewCharacterDirectoryListing value){if(LastCreated is not null&&value.DirectoryId==receiptDirectory&&(value.Revision<lastCreatedRevision||!value.Rows.Any(x=>x==LastCreated)))throw new InvalidDataException("lobby_list_creation_receipt_conflict");}
 static void ValidateListing(NewCharacterDirectoryListing value)
 {if(value is null||value.Version!=NewOrdinaryCharacterDirectoryContract.Version||!Guid.TryParseExact(value.DirectoryId,"N",out var id)||id==Guid.Empty||value.Revision<0||value.Rows is null||value.Rows.Length>16)throw new InvalidDataException("lobby_directory_model");foreach(var row in value.Rows)ValidateRow(row);if(value.Rows.Select(x=>x.SlotId).Distinct(StringComparer.Ordinal).Count()!=value.Rows.Length||value.Rows.Select(x=>x.CharacterId).Distinct(StringComparer.Ordinal).Count()!=value.Rows.Length)throw new InvalidDataException("lobby_directory_duplicate");}
 static void ValidateRow(NewCharacterDirectoryRow row)
 {if(row is null||!Guid.TryParseExact(row.SlotId,"N",out var id)||id==Guid.Empty||string.IsNullOrWhiteSpace(row.CharacterId)||row.CharacterId.Length>128||row.Career is not(1 or 2 or 3)||row.NamePolicyId!=NewNamedCharacterNamePolicy.Id)throw new InvalidDataException("lobby_directory_row");NewNamedCharacterNamePolicy.Validate(row.Name);}
 sealed class CreatorAdapter(NewNamedLobbyClientState state):INewSourceCareerCreationAdapter
 {
  public NewCareerCreationSnapshot? Current=>state.creation;
  public bool IsCurrent(NewCareerCreationSnapshot s)=>ReferenceEquals(Current,s);
  public bool CanCreate(NewCareerCreationSnapshot s,int c,string n)=>state.CanCreate(s,c,n);
  public void RequestCreate(NewCareerCreationSnapshot s,int c,string n)=>state.Create(s,c,n);
  public bool HasDefinitiveOutcome(NewCareerCreationSnapshot s)=>state.neverSent.TryGetValue(s,out _)||state.createIssued.TryGetValue(s,out var r)&&r.Settled;
  public void CancelPresentation(NewCareerCreationSnapshot s){if(IsCurrent(s))state.Close();}
 }
 sealed class SelectorAdapter(NewNamedLobbyClientState state):INewSourceRoleSelectionAdapter
 {
  public NewRoleSelectionSnapshot? Current=>state.selection;
  public bool IsCurrent(NewRoleSelectionSnapshot s)=>ReferenceEquals(Current,s);
  public bool CanSelect(NewRoleSelectionSnapshot s,string id)=>state.CanSelect(s,id);
  public void RequestSelect(NewRoleSelectionSnapshot s,string id)=>state.Select(s,id);
  public bool HasDefinitiveOutcome(NewRoleSelectionSnapshot s)=>state.neverSent.TryGetValue(s,out _)||state.selectIssued.TryGetValue(s,out var r)&&r.Settled;
  public void CancelPresentation(NewRoleSelectionSnapshot s){if(IsCurrent(s))state.Close();}
 }
}
