using Jianxia2.BusinessHost.OrdinaryLethalTraining;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
 private bool PublishLethalMutation(Peer peer,LethalCaller c,long before,int beforeHp)
 {
  if(_ordinaryLethalTraining is null||LethalCallerFor(peer)!=c)return false;
  var p=_store.State.AdventurePlayers[c.CharacterId];var h=p.LethalTraining;
  bool sameHp=p.Hp==beforeHp,transition=false;
  if(h is not null)
  {
   if(h.Hits.LastOrDefault() is{} hit&&hit.Cut.PlayerBefore==before)
    transition=hit.HpBefore==beforeHp&&hit.HpAfter==p.Hp;
   else if(h.Revive is{} revive&&revive.Cut.PlayerBefore==before)
    transition=beforeHp==0&&p.Hp==1&&revive.HpBefore==0&&revive.HpAfter==1&&revive.LifeBefore==1&&revive.LifeAfter==2;
   else transition=sameHp&&(h.Birth.Cut.PlayerBefore==before||h.End?.Cut.PlayerBefore==before);
  }
  // Only the already validated committed receipt can hand off the same stopped
  // session. No new position, session, generation or synthetic resurrection.
  if(!transition||p.Revision!=before+1||_adventureMovement?.ObserveStoppedRevision(c.CharacterId,peer.Id,c.Generation,before,p.Revision,p.Position)!=true)
  {
   _ordinaryLethalTraining.Retire(peer.Id,c.CharacterId);_adventureMovement?.Unbind(c.CharacterId,peer.Id);
   _ordinaryCombatFaulted=true;ObserveUnpublishedRecovery();return false;
  }
  InvalidateStarterSessions(peer);
  var capture=peer.Capture;peer.Capture=null;
  try{State(peer,"");PublishAdventureWorlds();PublishActiveSkillMutations();PublishLethalChanged(peer,c);}
  finally{peer.Capture=capture;}
  return true;
 }
 private void PublishLethalChanged(Peer peer,LethalCaller c)
 {
  var view=_ordinaryLethalTraining?.View(c);
  if(view is not null)Send(peer,OrdinaryLethalTrainingOp.Changed,new OrdinaryLethalTrainingChanged{State=view});
 }
 private void TickOrdinaryLethalTraining()
 {
  if(_ordinaryLethalTraining is null||ObserveUnpublishedRecovery())return;
  foreach(var peer in _peers.Values.ToArray())
  {
   var c=LethalCallerFor(peer);if(c is null){_ordinaryLethalTraining.Retire(peer.Id);continue;}
   var p=_store.State.AdventurePlayers[c.CharacterId];long before=p.Revision;int hp=p.Hp;
   var result=_ordinaryLethalTraining.Tick(peer.Id,RetaliationMonotonicMs);
   if(ObserveUnpublishedRecovery())return;
   if(result is null)continue;
   if(result.Accepted){if(!PublishLethalMutation(peer,c,before,hp))return;}
   else{var capture=peer.Capture;peer.Capture=null;try{PublishLethalChanged(peer,c);}finally{peer.Capture=capture;}}
  }
 }
}
