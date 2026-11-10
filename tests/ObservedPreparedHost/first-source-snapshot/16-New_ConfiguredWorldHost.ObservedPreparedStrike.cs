using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
public static partial class NewConfiguredWorldHost
{
 public const string ObservedPreparedStrikeOption="--configured-world-observed-prepared-strike";
 internal static bool TryNegotiateObservedPreparedStrike(bool enabled,bool v1Enabled,string? requested,out bool negotiated)
 {
  negotiated=false;
  if(enabled&&v1Enabled)return false;
  if(requested is null)return true;
  if(!enabled||requested!=NewConfiguredObservedPreparedStrikeProtocol.Mode)return false;
  negotiated=true;return true;
 }
 // Select exactly one mode adapter per tick: never execute ordinary AI twice.
 internal static async Task<NewObservedPreparedStrikeRouteEvent?> AdvanceObservedPreparedAfterOrdinaryAsync(Func<Task> ordinaryAi,Func<NewObservedPreparedStrikeRouteEvent?> prepared)
 {await ordinaryAi();return prepared();}
}
