using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private sealed record LieyangTwoScheduleFence(string Definition,string Digest,string Operation,long Sequence,uint Serial,
        uint Character,long CasterCreation,string MovementSession,uint Map,uint Target,long TargetCreation,string WorldEpoch);
    private long LieyangElapsed(TumoCast cast)
    {
        double ms=_time.GetElapsedTime(cast.Timestamp,_time.GetTimestamp()).TotalMilliseconds;
        if(!double.IsFinite(ms)||ms<0||ms>long.MaxValue)throw new InvalidOperationException("lieyang_monotonic_clock");
        return checked((long)Math.Floor(ms));
    }
    private LieyangTwoScheduleFence LieyangScheduleFence(Peer peer,MobileSelection scope,TumoCast cast,StoredMobileTumoCast receipt)=>
        new(cast.Definition.DefinitionId,cast.Definition.ConfigurationDigest,receipt.OperationId,receipt.Sequence,receipt.Serial,
            scope.Character,BladeObserverCreation(scope),TumoSessionFor(peer).Token,scope.Map.MobileMapId,
            cast.Target.Subject.SourceNpcId,PracticeCreation(cast.Target.Creature.Capture().CreationIdentity),_mobilePracticeWorldEpoch);
    // No UTC reconstruction after cold load. The first fence and monotonic origin
    // exist only for this accepted live cast. A late pump never invents a third hit.
    private bool LieyangDue(Peer peer,MobileSelection scope,TumoCast cast,StoredMobileTumoCast root,int ordinal)=>
        MobileAggregatedQiExtensionContract.IsLieyangFamily(cast.Definition.DefinitionId)&&ordinal is 1 or 2&&
        cast.LieyangAcceptedFence is{} accepted&&accepted==LieyangScheduleFence(peer,scope,cast,root)&&
        root.LieyangTwo is{} plan&&plan.Impacts.Length+1==ordinal&&!MobileLieyangTwoPolicy.Complete(plan)&&
        root.Status=="pending"&&root.DefinitionId==cast.Definition.DefinitionId&&root.ConfigurationDigest==cast.Definition.ConfigurationDigest&&
        _store.State.MobileMetricRecords[scope.Character].Resources.Hp>0&&!MobilePlayerIsDead(peer)&&
        LieyangElapsed(cast)>=LieyangSource.CandidateImpact(ordinal).OffsetMilliseconds;
}
