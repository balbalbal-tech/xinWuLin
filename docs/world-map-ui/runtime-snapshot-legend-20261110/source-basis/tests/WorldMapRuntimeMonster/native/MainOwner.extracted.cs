using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewOrdinaryMonsterPoseOwner? CurrentOrdinaryPoseOwner
 {
  get
  {
   if(!ordinaryPoseNegotiated||!OrdinaryLifeOwnerCurrent||!ReferenceEquals(ordinaryPoseTransport,connection)||
    ordinaryPoseLocalGeneration!=generation||!connection.IsReceiveGeneration(ordinaryPoseReceiveGeneration)||
    !ready||!combatJoined||travelSent||position is not{} p||mountedEpoch!=p.MapEpoch||
    all31Scope?.ConnectionGeneration!=generation||all31Scope.MapEpoch!=p.MapEpoch||!all31Client.HasPublished||
    all31MapRegistry is null||all31MapRegistry.MapId!=p.ClientMapId)return null;
   return new(connection,generation,ordinaryPoseReceiveGeneration,ordinaryLifeCharacter,ordinaryLifeServerGeneration,
    p.ClientMapId,checked((uint)p.RuntimeMapId),p.MapEpoch,all31Client.InstanceId);
  }
 }
}
