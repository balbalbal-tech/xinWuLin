namespace Jianxia2.Server.GS.PassiveRegeneration1228;

/// <summary>Implement against StoredAdventurePlayer.Hp under BusinessServer's
/// actor lock. Observation must include current owner.Aggregate, current MaxHp,
/// the accepted shared frame and actual resolved source slots. This interface
/// grants no client/import authority and creates no timer or missing slots.</summary>
public interface IRegenerationHpHost
{
    HpInputs ObserveRegenerationInputs();
    void WriteHp(HpWrite write);
}

public static class New_HpHostBoundary
{
    /// <summary>Preflight all finite support gates, then perform real host HP
    /// writes in native order. Exceptions propagate: an already-written prefix
    /// is not rolled back or automatically retried. Host save/revision handling
    /// must preserve that prefix before admitting another operation.</summary>
    public static HpResult Apply(IRegenerationHpHost host, ExecutionPurpose purpose)
    {
        ArgumentNullException.ThrowIfNull(host);
        var result = Recovered_RegenerationMath.Consume(host.ObserveRegenerationInputs(), purpose);
        foreach (var write in result.Writes) host.WriteHp(write);
        return result;
    }
}
