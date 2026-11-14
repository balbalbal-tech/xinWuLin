using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;
public partial class ActorView
{
 internal bool TryConfirmedSampleCommand(NewConfiguredMotionOwner owner,long revision,out long command)
 {
  command=0;var s=_authoritativeMotion;
  if(Dead||s is null||s.Invalidated||s.Owner!=owner||s.WorldRevision!=revision||s.CommandSequence<1||!(s.RouteActive||s.Terminal))return false;
  command=s.CommandSequence;return true;
 }
}
