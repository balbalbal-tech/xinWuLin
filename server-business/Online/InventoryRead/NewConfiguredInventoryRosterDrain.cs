using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost;
// NEW readonly transition drain. This only authenticates an already queued old read;
// it never calls a reader, resurrects an old lease, or grants a write capability.
internal static class NewConfiguredInventoryRosterDrain
{
 internal static long RequireRetired(NewInventoryReadRequest request,string character,long connection,
     NewConfiguredWorldPosition? retired,NewConfiguredWorldPosition current)
 {
  if(retired is null||current.MapEpoch!=checked(retired.MapEpoch+1)||current.Revision!=checked(retired.Revision+1))
   throw new InvalidDataException("inventory_roster_retired_transition");
  var owner=request.Owner;
  if(owner.CharacterId!=character||owner.ConnectionGeneration!=connection||owner.MapId!=retired.ClientMapId||owner.MapEpoch!=retired.MapEpoch||owner.WorldRevision<1||owner.WorldRevision>retired.Revision)
   throw new InvalidDataException("inventory_roster_retired_owner_scope");
  return owner.MapEpoch;
 }
}
