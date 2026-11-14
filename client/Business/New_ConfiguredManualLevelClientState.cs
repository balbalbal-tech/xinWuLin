using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.Business;
public sealed record NewManualClientContext(long LocalConnection,long ServerConnection,uint MapId,long MapEpoch,long WorldRevision);
public sealed record NewManualClientDelivery(string Kind,string Code,NewManualLevelSnapshot? Snapshot=null,NewManualLevelUiReceipt? Receipt=null);
public sealed class NewConfiguredManualLevelClientState
{
 private sealed record Issued(NewManualLevelRequest Request,NewManualClientContext Context,NewManualLevelState? Before,long At);
 private readonly TimeProvider clock;private readonly Dictionary<long,Issued> requests=new();private readonly HashSet<Guid> retired=new();
 private string? expectedCharacter;
 private NewKillExperienceAgreement? killExperience;private NewDefault1267Agreement? default1267;private bool genericTalk1204,talkFamily,killTask,normalGeneric,trainingEquipment;private bool strictEntryReplies;private const int MaximumRetiredReads=16;private readonly Dictionary<long,Issued> retiredReads=new();
 private long local,server,sequence,promptAt;private string character="";private bool visualWanted;private NewManualLevelPrompt? prompt;private NewManualLevelState? promptState;
 public NewManualLevelState? Last{get;private set;}public bool Faulted{get;private set;}public bool ForegroundPending=>requests.Values.Any(x=>x.Request.Operation is NewManualLevelOperation.Open or NewManualLevelOperation.Confirm);public bool ConfirmPending=>requests.Values.Any(x=>x.Request.Operation==NewManualLevelOperation.Confirm);public bool ReadPending=>requests.Values.Any(x=>x.Request.Operation==NewManualLevelOperation.Read);
 public NewConfiguredManualLevelClientState(TimeProvider? time=null){clock=time??TimeProvider.System;}
 private static bool Hex(string? s)=>s?.Length==64&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 private bool Current(NewManualClientContext c)=>!Faulted&&c.LocalConnection==local&&c.ServerConnection==server&&local>0&&server>0&&c.MapId>0&&c.MapEpoch>0&&c.WorldRevision>0;
 public void Authenticate(NewManualClientContext c,bool genericTalk1204=false)=>AuthenticateCore(c,genericTalk1204,false);
 public void AuthenticateTrainingEquipment(NewManualClientContext c,NewDefault1267Agreement? agreement=null,string? selectedCharacter=null,NewKillExperienceAgreement? xp=null){if(!NewTrainingEquipmentProtocol.AgreementShape(agreement,xp)||(agreement is not null||xp is not null)&&(string.IsNullOrWhiteSpace(selectedCharacter)||selectedCharacter.Length>128)||agreement is null&&xp is null&&selectedCharacter is not null)throw new InvalidDataException("manual_default1267_selected_identity");AuthenticateCore(c,false,false);trainingEquipment=true;default1267=agreement;killExperience=xp;expectedCharacter=selectedCharacter;}
 public void AuthenticateNormalGeneric(NewManualClientContext c){AuthenticateCore(c,false,false);normalGeneric=true;}
 public void AuthenticateTalkFamily(NewManualClientContext c)=>AuthenticateCore(c,false,true);
 public void AuthenticateKillTask(NewManualClientContext c){AuthenticateCore(c,false,true);killTask=true;}
 private void AuthenticateCore(NewManualClientContext c,bool old1204,bool family){if(c.LocalConnection<=local||c.ServerConnection<=0)throw new InvalidDataException("manual_client_new_authenticated_join");Invalidate();killTask=false;normalGeneric=false;trainingEquipment=false;default1267=null;killExperience=null;genericTalk1204=old1204;talkFamily=family;local=c.LocalConnection;server=c.ServerConnection;Faulted=false;}
 private int ExpectedSchema=>trainingEquipment?NewTrainingEquipmentProtocol.SchemaFor(default1267,killExperience):normalGeneric?NewConfiguredManualLevelProtocol.NormalStorageSchemaVersion:genericTalk1204||talkFamily?8:5;
 private string ExpectedProfile=>trainingEquipment?NewTrainingEquipmentProtocol.ProfileFor(default1267,killExperience):normalGeneric?NewConfiguredManualLevelProtocol.NormalStorageProfile:talkFamily?NewConfiguredTalkFamily.Mode:genericTalk1204?NewGenericTalk1204Protocol.Mode:NewConfiguredManualLevelProtocol.StorageProfile;
 private string ExpectedUiContract=>trainingEquipment?(killExperience is not null?NewKillExperienceLaunch.LedgerUiContract:default1267 is null?NewTrainingEquipmentProtocol.LedgerUiContract:NewDefault1267Ledger.UiContract):normalGeneric?NewConfiguredManualLevelProtocol.NormalUiContractId:NewConfiguredManualLevelProtocol.UiContractId;
 private string ExpectedNotice=>trainingEquipment?(killExperience is not null?NewKillExperienceLaunch.Notice:default1267 is null?NewTrainingEquipmentProtocol.TrainingLedgerNotice:NewDefault1267Ledger.Notice):killTask?NewConfiguredKillTaskTransport.ManualLevelNotice:talkFamily?NewConfiguredTalkFamily.ManualLevelNotice:genericTalk1204?NewGenericTalk1204Protocol.ManualLevelNotice:NewConfiguredManualLevelProtocol.Notice;
 // Never source this owner from HUD metadata or an unvalidated reply. A new position requires a new current-scope Read.
 // Presentation only: a same-owner accepted ledger may predate the current movement revision.
 // It never grants Open/Confirm authority; callers label it as last server-confirmed.
 public NewManualLevelState? DisplayState(NewManualClientContext c)=>Current(c)&&Last is{} s&&
  s.Scope.CharacterId==character&&s.Scope.Connection==c.ServerConnection&&s.Scope.MapId==c.MapId&&
  s.Scope.MapEpoch==c.MapEpoch&&s.Scope.WorldRevision<=c.WorldRevision?s:null;
 public string? AuthenticatedCharacterId(NewManualClientContext c)=>Current(c)&&Last is{} s&&s.Scope.Connection==c.ServerConnection&&s.Scope.MapId==c.MapId&&s.Scope.MapEpoch==c.MapEpoch&&s.Scope.WorldRevision==c.WorldRevision?s.Scope.CharacterId:null;
 // Entry changes retire only reads; written Open/Confirm outcomes retain normal reconciliation.
 // The bounded association is scoped to this authenticated connection, not an arbitrary stale ID grant.
 public void RetireBackgroundReads()
 {
  strictEntryReplies=true;
  foreach(var pair in requests.Where(x=>x.Value.Request.Operation==NewManualLevelOperation.Read).ToArray())
  {
   if(retiredReads.Count>=MaximumRetiredReads)retiredReads.Remove(retiredReads.Keys.Min());
   retiredReads.Add(pair.Key,pair.Value);requests.Remove(pair.Key);
  }
 }
 public void Invalidate(){expectedCharacter=null;strictEntryReplies=false;retiredReads.Clear();RetirePrompt();requests.Clear();Last=null;character="";visualWanted=false;}
 private void RetirePrompt(){if(prompt is not null)retired.Add(prompt.Capability);prompt=null;promptState=null;}
 private NewManualLevelRequest? Issue(NewManualClientContext c,NewManualLevelOperation op,Guid token=default)
 {if(!Current(c)||requests.Count>=8)return null;var q=new NewManualLevelRequest(1,checked(++sequence),c.MapId,c.MapEpoch,c.WorldRevision,op,token);requests.Add(q.RequestId,new(q,c,Last,clock.GetTimestamp()));return q;}
 public NewManualLevelRequest? Read(NewManualClientContext c)=>!ReadPending&&!ForegroundPending?Issue(c,NewManualLevelOperation.Read):null;
 public NewManualLevelRequest? Open(NewManualClientContext c){if(!Current(c)||ForegroundPending||Last is null)return null;RetirePrompt();visualWanted=true;return Issue(c,NewManualLevelOperation.Open);}
 public NewManualLevelRequest? Confirm(NewManualClientContext c,NewManualLevelIntent intent)
 {
  if(!Current(c)||!visualWanted||ForegroundPending||prompt is null||promptState is null||retired.Contains(prompt.Capability)||intent.Capability!=prompt.Capability.ToString("N")||intent.Scope!=UiScope(promptState.Scope)||promptState.Scope.MapId!=c.MapId||promptState.Scope.MapEpoch!=c.MapEpoch||promptState.Scope.WorldRevision!=c.WorldRevision)return null;
  double elapsed;try{elapsed=clock.GetElapsedTime(promptAt,clock.GetTimestamp()).TotalMilliseconds;}catch{RetirePrompt();return null;}if(!double.IsFinite(elapsed)||elapsed<0||elapsed>=prompt.ExpiresAfterMilliseconds){RetirePrompt();return null;}
  var token=prompt.Capability;RetirePrompt();return Issue(c,NewManualLevelOperation.Confirm,token);
 }
 public NewManualLevelRequest? Cancel(NewManualClientContext? c)
 {bool needed=visualWanted||prompt is not null;visualWanted=false;RetirePrompt();return needed&&c is{} value&&Current(value)?Issue(value,NewManualLevelOperation.Cancel):null;}
 private NewManualLevelSnapshot Project(NewManualLevelState state,NewManualLevelPrompt? p=null)=>new(UiScope(state.Scope),state.UiContractId,state.Policy,state.TableSha256,state.DerivedLevel,state.Earned,state.Spent,state.Available,state.NextCost,p?.Capability.ToString("N")??"",p?.ExpiresAfterMilliseconds??0);
 private Jianxia2.Client.UI.NewManualLevelScope UiScope(Jianxia2.Shared.ConfiguredWorld.NewManualLevelScope s)=>new(s.CharacterId,local,s.MapId,s.MapEpoch,s.WorldRevision,s.StoreRevision,s.AggregateSha256);
 private bool Validate(NewManualLevelState s,Issued issued)
 {
  var c=issued.Context;var q=issued.Request;
  if(s.Scope is null||s.Scope.CharacterId is null)throw new InvalidDataException("manual_client_scope_missing");
  if(s.StorageSchemaVersion!=ExpectedSchema||s.StorageProfile!=ExpectedProfile||s.UiContractId!=ExpectedUiContract||s.Policy!=NewConfiguredManualLevelProtocol.Policy||s.TableSha256!=NewConfiguredManualLevelProtocol.TableSha256||s.CreationSeedLevel!=1||s.DerivedLevel is <1 or >120||s.Earned<0||s.Spent<0||s.Spent>s.Earned||s.Available!=s.Earned-s.Spent||s.DerivedLevel==120&&s.NextCost is not null||s.DerivedLevel<120&&s.NextCost is not >0||s.Scope.CharacterId.Length is <1 or >128||(default1267 is not null||killExperience is not null)&&(expectedCharacter is null||s.Scope.CharacterId!=expectedCharacter)||character.Length>0&&s.Scope.CharacterId!=character||s.Scope.Connection!=server||s.Scope.MapId!=q.MapId||s.Scope.MapEpoch!=q.MapEpoch||s.Scope.WorldRevision!=q.WorldRevision||s.Scope.StoreRevision<0||!Hex(s.Scope.AggregateSha256))throw new InvalidDataException("manual_client_real_schema_owner_ledger_scope");
  if(Last is{} old){if(s.Scope.StoreRevision<old.Scope.StoreRevision)return false;if(s.Scope.StoreRevision>old.Scope.StoreRevision&&(s.DerivedLevel<old.DerivedLevel||s.Spent<old.Spent||s.Earned<old.Earned||s.DerivedLevel==old.DerivedLevel&&s.Spent!=old.Spent||s.DerivedLevel>old.DerivedLevel&&s.Spent<=old.Spent))throw new InvalidDataException("manual_client_higher_revision_ledger_rollback");if(s.Scope.StoreRevision==old.Scope.StoreRevision&&(s.Scope.AggregateSha256!=old.Scope.AggregateSha256||s.DerivedLevel!=old.DerivedLevel||s.Earned!=old.Earned||s.Spent!=old.Spent||s.Available!=old.Available||s.NextCost!=old.NextCost))throw new InvalidDataException("manual_client_same_revision_equivocation");}
  return true;
 }
 private static bool Terminal(string code)=>code is not ("world_or_owner" or "max_level_or_insufficient_balance" or "stale_capability" or "rejected_or_stale" or "changed_during_prepare" or "aggregate_pose");
 public NewManualClientDelivery Receive(ushort opcode,NewManualLevelReply reply,NewManualClientContext current)
 {try{return ReceiveCore(opcode,reply,current);}catch{Faulted=true;Last=null;visualWanted=false;requests.Clear();RetirePrompt();throw;}}
 private NewManualClientDelivery ReceiveCore(ushort opcode,NewManualLevelReply reply,NewManualClientContext current)
 {
  if(!Current(current))return new("Ignored","retired_request_or_connection");
  // Drain may precede Tick. Never let an elapsed Confirm be settled by a late reply.
  if(ExpireConfirm())return new("Ignored","manual_confirm_outcome_unknown");
  if(retiredReads.TryGetValue(reply.RequestId,out var read))
  {
   if(opcode!=NewConfiguredManualLevelProtocol.State||reply.Prompt is not null||reply.Receipt is not null)throw new InvalidDataException("manual_retired_read_reply_shape");
   if(reply.Accepted){if(reply.Code!="state"||reply.State is not{} value)throw new InvalidDataException("manual_retired_read_reply_kind");_=Validate(value,read);}
   else if(reply.State is not null||reply.Code!="world_or_owner")throw new InvalidDataException("manual_retired_read_rejection_shape");
   return new("Ignored","retired_entry_read");
  }
  if(!requests.TryGetValue(reply.RequestId,out var issued))
  {if(strictEntryReplies)throw new InvalidDataException("manual_entry_unknown_reply");return new("Ignored","retired_request_or_connection");}
  if(opcode!=(issued.Request.Operation==NewManualLevelOperation.Read?NewConfiguredManualLevelProtocol.State:NewConfiguredManualLevelProtocol.Reply))throw new InvalidDataException("manual_client_reply_opcode");
  requests.Remove(reply.RequestId);
  if(!reply.Accepted)
  {
   if(reply.State is not null||reply.Prompt is not null||reply.Receipt is not null)throw new InvalidDataException("manual_client_rejection_payload");
   RetirePrompt();if(Terminal(reply.Code)){Faulted=true;visualWanted=false;Last=null;requests.Clear();return new("Fatal",reply.Code);}
   return new(issued.Request.Operation==NewManualLevelOperation.Read?"ReadRejected":"Rejected",reply.Code);
  }
  string expected=issued.Request.Operation switch{NewManualLevelOperation.Read=>"state",NewManualLevelOperation.Open=>"prompt",NewManualLevelOperation.Confirm=>"committed",_=>"cancelled"};
  if(reply.Code!=expected||reply.State is not{} state)throw new InvalidDataException("manual_client_accepted_response_kind");
  bool fresh=Validate(state,issued);
  if(issued.Request.Operation!=NewManualLevelOperation.Open&&reply.Prompt is not null||issued.Request.Operation!=NewManualLevelOperation.Confirm&&reply.Receipt is not null)throw new InvalidDataException("manual_client_unexpected_cap_or_receipt");
  bool visible=visualWanted&&current.MapId==issued.Context.MapId&&current.MapEpoch==issued.Context.MapEpoch&&current.WorldRevision==issued.Context.WorldRevision;
  if(issued.Request.Operation==NewManualLevelOperation.Open)
  {
   if(reply.Prompt is not{} p||p.Capability==Guid.Empty||retired.Contains(p.Capability)||p.ExpiresAfterMilliseconds is <=0 or >10000||p.Notice!=ExpectedNotice||state.DerivedLevel>=120)throw new InvalidDataException("manual_client_open_capability");
   if(fresh&&visible){prompt=p;promptState=state;promptAt=clock.GetTimestamp();}
   else retired.Add(p.Capability);
  }
  NewManualLevelUiReceipt? receipt=null;
  if(issued.Request.Operation==NewManualLevelOperation.Confirm)
  {
   var before=issued.Before;var r=reply.Receipt;
   if(before is null||r is null||r.Scope!=state.Scope||!Guid.TryParseExact(r.OperationId,"N",out var op)||op==Guid.Empty||!Hex(r.ReceiptSha256)||r.FromLevel!=before.DerivedLevel||r.ToLevel!=state.DerivedLevel||r.ToLevel!=r.FromLevel+1||r.Cost<=0||r.Cost!=before.NextCost||state.Scope.StoreRevision!=before.Scope.StoreRevision+1||state.Scope.AggregateSha256==before.Scope.AggregateSha256||state.Earned!=before.Earned||state.Spent-before.Spent!=r.Cost||before.Available-state.Available!=r.Cost)throw new InvalidDataException("manual_client_current_durable_receipt");
   if(fresh&&visible)receipt=new(UiScope(state.Scope),r.ReceiptSha256,r.FromLevel,r.ToLevel,r.Cost,true);
  }
  if(fresh){if(promptState is{} held&&(held.Scope.StoreRevision!=state.Scope.StoreRevision||held.Scope.AggregateSha256!=state.Scope.AggregateSha256))RetirePrompt();Last=state;character=state.Scope.CharacterId;}
  if(!fresh)return new("Ignored","older_acknowledged_ledger");
  if(issued.Request.Operation==NewManualLevelOperation.Open&&visible)return new("Prompt",reply.Code,Project(state,reply.Prompt));
  if(issued.Request.Operation==NewManualLevelOperation.Confirm)return visible?new("Committed",reply.Code,Project(state),receipt):new("State",reply.Code);
  return new("State",reply.Code);
 }
 // A timeout means the durable outcome is unknown, not that the server did not commit.
 // Keep the Confirm flight until a newer authenticated generation reads authority again.
 private bool Expired(Issued issued)
 {
  double elapsed;try{elapsed=clock.GetElapsedTime(issued.At,clock.GetTimestamp()).TotalSeconds;}catch{return true;}
  return !double.IsFinite(elapsed)||elapsed<0||elapsed>=30;
 }
 private bool ExpireConfirm()
 {
  if(!requests.Values.Any(x=>x.Request.Operation==NewManualLevelOperation.Confirm&&Expired(x)))return false;
  Faulted=true;Last=null;RetirePrompt();return true;
 }
 public bool TimedOut()
 {
  if(ExpireConfirm())return true;
  foreach(var pair in requests.ToArray())if(Expired(pair.Value))requests.Remove(pair.Key);
  return false;
 }
}
