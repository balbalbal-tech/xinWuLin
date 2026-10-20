using Jianxia2.BusinessHost.ActiveSkills;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Runtime-only monotonic anchor. It is deliberately not reconstructed from
    // wall-clock receipt times after reconnect or cold load: those paths cancel.
    private long WuyingElapsed(TumoCast cast)
    {
        if(cast.WuyingFirstImpactTimestamp is not long start)
            throw new InvalidOperationException("wuying_three_first_clock_missing");
        double elapsed=_time.GetElapsedTime(start,_time.GetTimestamp()).TotalMilliseconds;
        if(!double.IsFinite(elapsed)||elapsed<0||elapsed>long.MaxValue)
            throw new InvalidOperationException("wuying_three_monotonic_clock");
        return checked((long)Math.Floor(elapsed));
    }
    private WuyingThreeScheduleFence WuyingScheduleFence(Peer peer,MobileSelection scope,TumoCast cast,StoredMobileTumoCast receipt)
    {
        var live=cast.Target.Creature.Capture();
        return new(cast.Definition.DefinitionId,cast.Definition.ConfigurationDigest,receipt.OperationId,
            receipt.Sequence,receipt.Serial,scope.Character,BladeObserverCreation(scope),TumoSessionFor(peer).Token,
            scope.Map.MobileMapId,cast.Target.Subject.SourceNpcId,PracticeCreation(live.CreationIdentity),_mobilePracticeWorldEpoch);
    }
    private WuyingThreeScheduleCurrent WuyingCurrent(Peer peer,MobileSelection scope,TumoCast cast,StoredMobileTumoCast receipt)
    {
        var live=cast.Target.Creature.Capture();
        return new(WuyingScheduleFence(peer,scope,cast,receipt),
            _store.State.MobileMetricRecords[scope.Character].Resources.Hp>0&&!MobilePlayerIsDead(peer),
            live.Live&&!live.IsDead,checked((int)live.ResourceState.Hp));
    }
}
