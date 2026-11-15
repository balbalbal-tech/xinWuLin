using Jianxia2.BusinessHost.OrdinaryRetaliation;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
 private bool PublishRetaliationMutation(Peer peer,RetaliationCaller c,long before)
 {
  if(_ordinaryRetaliation is null||RetaliationCallerFor(peer)!=c)return false;
  var p=_store.State.AdventurePlayers[c.CharacterId];
  if(p.Revision!=before+1||_adventureMovement?.ObserveStoppedRevision(c.CharacterId,peer.Id,c.Generation,before,p.Revision,p.Position)!=true)
  {
   _ordinaryRetaliation.Retire(peer.Id,c.CharacterId);_adventureMovement?.Unbind(c.CharacterId,peer.Id);
   _ordinaryCombatFaulted=true;ObserveUnpublishedRecovery();return false;
  }
  InvalidateStarterSessions(peer);
  var capture=peer.Capture;peer.Capture=null;
  try
  {
   State(peer,"");PublishAdventureWorlds();PublishActiveSkillMutations();
   PublishRetaliationChanged(peer,c);
  }
  finally{peer.Capture=capture;}
  return true;
 }
 private void PublishRetaliationChanged(Peer peer,RetaliationCaller c)
 {
  var view=_ordinaryRetaliation?.View(c,"",null);
  if(view is not null)Send(peer,OrdinaryRetaliationOp.Changed,new OrdinaryRetaliationChanged{State=view});
 }
 private void TickOrdinaryRetaliation()
 {
  if(_ordinaryRetaliation is null||ObserveUnpublishedRecovery())return;
  foreach(var peer in _peers.Values.ToArray())
  {
   var c=RetaliationCallerFor(peer);if(c is null){_ordinaryRetaliation.Retire(peer.Id);continue;}
   long before=_store.State.AdventurePlayers[c.CharacterId].Revision;
   var result=_ordinaryRetaliation.Tick(peer.Id,RetaliationMonotonicMs);
   if(ObserveUnpublishedRecovery())return;
   if(result is null)continue;
   if(result.Accepted){if(!PublishRetaliationMutation(peer,c,before))return;}
   else{var capture=peer.Capture;peer.Capture=null;try{PublishRetaliationChanged(peer,c);}finally{peer.Capture=capture;}}
  }
 }
}
