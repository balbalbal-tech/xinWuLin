using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryRetaliation;
// All methods are serialized by the same Host gate as Start/Close/commit.
internal sealed partial class OrdinaryRetaliationService
{
 private sealed record Admission(RetaliationCaller Caller,string Token,string MovementSession,long PlayerCut,long ActorCut);
 private readonly Dictionary<long,Admission> admissions=[];
 internal long ControlHighWater(RetaliationCaller c)=>controls.GetValueOrDefault(c.OwnerToken);
 internal string ActiveSession(RetaliationCaller c)
  =>leases.TryGetValue(c.OwnerToken,out var l)&&l.Caller==c?l.SessionId:"";
 internal string ReadAdmission(RetaliationCaller c)
 {
  if(!Owner(c)||authorize(c,false) is not null||executing||faulted||!saved())return "";
  var p=state.AdventurePlayers[c.CharacterId];var a=state.Gameplay.Actors[c.CharacterId];var m=movement(c);
  if(m is null||!m.Saved||m.Moving||m.GsMap is not (100 or 204)||m.PositionRevision!=p.Revision)return "";
  if(!admissions.ContainsKey(c.OwnerToken)&&admissions.Count>=4096)return "";
  var token=Guid.NewGuid().ToString("N");
  admissions[c.OwnerToken]=new(c,token,m.Session,p.Revision,a.Revision);return token;
 }
 private bool AdmissionCurrent(RetaliationCaller c,string token,long playerCut,long actorCut)
  =>admissions.TryGetValue(c.OwnerToken,out var entry)&&entry.Caller==c&&entry.Token==token&&
   entry.PlayerCut==playerCut&&entry.ActorCut==actorCut&&Owner(c)&&
   state.AdventurePlayers[c.CharacterId].Revision==playerCut&&state.Gameplay.Actors[c.CharacterId].Revision==actorCut&&
   movement(c) is{} m&&m.Session==entry.MovementSession;
 // A check certifies durable business fields, never a nonce alone. The echoed
 // admission token is correlation only: it is ephemeral and not cold evidence.
 internal RetaliationResult CheckStart(RetaliationCaller c,RetaliationStart request)
 {
  if(!CheckReady(c)||!OrdinaryCrafting.OrdinaryCraftingPolicy.RequestValid(request.RequestId)||request.Target is null)return Deny("retaliation_check_unavailable");
  var history=state.AdventurePlayers[c.CharacterId].Retaliation;
  var prior=history?.Sessions.SingleOrDefault(s=>s.Birth.RequestId==request.RequestId);
  if(prior is not null)return prior.Birth.Target==request.Target&&prior.Birth.Cut.PlayerBefore==request.PlayerBefore&&prior.Birth.Cut.ActorBefore==request.ActorBefore?
   new(true,true,"retaliation_committed",prior.Birth.SessionId,true):Deny("retaliation_nonce_conflict");
  if(history?.Sessions.Any(s=>s.Close?.RequestId==request.RequestId)==true)return Deny("retaliation_nonce_conflict");
  InvalidateAdmission(c);return new(false,true,"retaliation_not_committed");
 }
 internal RetaliationResult CheckClose(RetaliationCaller c,RetaliationEnd request)
 {
  if(!CheckReady(c)||!OrdinaryCrafting.OrdinaryCraftingPolicy.RequestValid(request.RequestId))return Deny("retaliation_check_unavailable");
  var history=state.AdventurePlayers[c.CharacterId].Retaliation;
  var prior=history?.Sessions.SingleOrDefault(s=>s.Close?.RequestId==request.RequestId);
  if(prior is not null)return prior.Birth.SessionId==request.SessionId&&prior.Close!.Cut.PlayerBefore==request.PlayerBefore&&prior.Close.Cut.ActorBefore==request.ActorBefore?
   new(true,true,"retaliation_committed",request.SessionId,true):Deny("retaliation_nonce_conflict");
  if(history?.Sessions.Any(s=>s.Birth.RequestId==request.RequestId)==true)return Deny("retaliation_nonce_conflict");
  InvalidateAdmission(c);return new(false,true,"retaliation_not_committed",request.SessionId);
 }
 private bool CheckReady(RetaliationCaller c)
 {
  if(!Owner(c)||authorize(c,false) is not null||executing||faulted||!saved())return false;
  // A malformed saved root cannot establish committed or absent evidence.
  BusinessStore.Validate(state);
  return true;
 }
 private void InvalidateAdmission(RetaliationCaller c)
 {if(admissions.TryGetValue(c.OwnerToken,out var entry)&&entry.Caller==c)admissions.Remove(c.OwnerToken);}
}
