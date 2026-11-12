using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business.Inventory;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewInventoryClientOwner? InventoryOwner
 {
  get
  {
   if(!OrdinaryPlayerLifeAllowsAction||!inventoryNegotiated||options?.InventoryReadEnabled!=true||!connection.Connected||!ready||!combatJoined||guideServerGeneration<=0||position is not{} p||mountedEpoch!=p.MapEpoch||travelSent||!all31Client.HasPublished||manualLevel.DisplayState?.Scope.CharacterId is not{} character)return null;
   if(options.Default1267 is not null&&(!LobbyCurrent||lobbyWire?.EnteredWorld!=true||character!=lobbyAdmittedCharacter?.CharacterId))return null;
   var lease=connection.CaptureReceiveLease();if(!lease.CanDrain)return null;
   // Character comes from same-owner validated Manual state, not this read reply.
   return new(connection,generation,lease.Generation,new(character,guideServerGeneration,p.ClientMapId,p.MapEpoch,p.Revision));
  }
 }
}
