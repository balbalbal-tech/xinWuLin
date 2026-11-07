namespace Jianxia2.Shared.ConfiguredWorld;
// Explicit NEW explorer stop. No client position, destination or combat authority.
public static class NewConfiguredWorldStopProtocol
{
    public const ushort Request=63069,Result=63070;
}
public sealed record NewConfiguredWorldStopRequest(long RequestId,long MapEpoch,long Revision);
public sealed record NewConfiguredWorldStopResult(long RequestId,bool Accepted,string Code,NewConfiguredWorldPosition Position);
