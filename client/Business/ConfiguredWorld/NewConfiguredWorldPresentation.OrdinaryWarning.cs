using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.ConfiguredWorld;
public partial class NewConfiguredWorldPresentation
{
 internal ActorView? ResolveOrdinaryWarningActor(long epoch, NewConfiguredAll31HealthRow hp)
 {
  if (!Current || Epoch != epoch || !_actors.TryGetValue(hp.EntityId, out var mounted) ||
      !mounted.Actor.MatchesOrdinaryWarningBody(mounted.Row, mounted.Mesh, hp)) return null;
  return mounted.Actor;
 }
}
