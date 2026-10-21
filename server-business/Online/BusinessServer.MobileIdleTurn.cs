using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using LegacyPacket=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
 private bool HandleMobileIdleTurn(Peer peer,MobileSelection scope,NewMobileRuntimeHandle runtime,LegacyPacket packet)
 {
  var request=MobileWorldCodec.DecodePlayerTurnRequest(new(51,packet.Payload));
  if(request.SpeedSyncInstance!=scope.SpeedEpoch||scope.PlayerConnection is not{} lease||
     !TryValidateMobilePlayerSender(lease,out var actual)||!ReferenceEquals(actual,peer)||scope.Subject is not{} subject)
  {RefuseMetricInput(peer,"metric_turn_identity");return true;}
  try
  {
  var result=scope.Registry.TurnIdlePlayer(runtime,request.SpeedSyncInstance,request.AngleY);
  if(!result.Accepted){RefuseMetricInput(peer,result.Code);return true;}
  if(!result.Changed)return true;
  var snapshot=result.Snapshot??throw new InvalidOperationException("turn_snapshot");
  // Match the committed metric facing, not a client-supplied GUID or position.
  float yaw=(float)(Math.Atan2(snapshot.State.Facing.X,snapshot.State.Facing.Z)*180/Math.PI);
  var outgoing=MobileWorldCodec.EncodePlayerTurn(new(scope.Hero,0,yaw));
  var pending=new List<RemoteMotionDelivery>();
  scope.Sampler.VisitImmediatePlayerCommandReceivers(subject,snapshot.HeldRootFlagsAt138,receiver=>
  {
   var targetPeer=_peers.Values.SingleOrDefault(p=>p.MobileWorld?.ReceiverIndex==receiver.PlayerIndex&&ReferenceEquals(p.MobileWorld.Sampler,scope.Sampler));
   if(targetPeer is null||ReferenceEquals(targetPeer,peer)||!ReadyRemoteRecipient(targetPeer,out var target)||target.Instance!=scope.Instance||
      !ReferenceEquals(target.Sampler,scope.Sampler)||target.PlayerConnection!.Link!=receiver.Link||
      !target.KnownPlayers.TryGetValue(scope.Character,out var known)||!ReferenceEquals(known,scope))return;
   pending.Add(new(targetPeer,target,outgoing));
  });
  // NEW durability boundary: select recipients at the source point, publish only
  // after the existing metric save succeeds. No new timer, route or ACK.
  _store.SaveMobileMetric(scope.Character,snapshot);
  InterruptMobileChanyuan(peer);
  scope.Direction=MetricWire(snapshot.State.Facing);
  PublishRemotePlayerMotion(scope,pending);
  return true;
  }
  catch(Exception error)
  {
   _mobileLastFailure=error.Message;
   EnterMobileGlobalRecovery();
   try {RetireMobilePlayerConnection(scope);}
   finally {scope.Registry.Retire(runtime);scope.Runtime=null;peer.Close();}
   return true;
  }
 }
}
