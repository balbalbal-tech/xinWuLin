using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private long JingangElapsed(TumoCast cast)
    {
        double elapsed=_time.GetElapsedTime(cast.Timestamp,_time.GetTimestamp()).TotalMilliseconds;
        if(!double.IsFinite(elapsed)||elapsed<0||elapsed>long.MaxValue)throw new InvalidOperationException("jingang_monotonic_clock");
        return checked((long)Math.Floor(elapsed));
    }
    private bool JingangDue(MobileSelection scope,TumoCast cast,StoredMobileTumoCast root)=>
        MobileAggregatedQiRecoveryContract.IsJingang(cast.Definition.DefinitionId)&&(MobileAggregatedQiRecoveryContract.MatchesDefinition(cast.Definition)||MobileAggregatedQiExtensionContract.MatchesDefinition(cast.Definition))&&
        MobileJingangRootPolicy.Is(root)&&root.Status=="pending"&&root.RootImpact is null&&root.JingangCleanup is null&&cast.CastSent&&
        root.DefinitionId==cast.Definition.DefinitionId&&root.ConfigurationDigest==cast.Definition.ConfigurationDigest&&
        root.Sequence==cast.Receipt.Sequence&&root.OperationId==cast.Receipt.OperationId&&root.RequestHash==cast.Receipt.RequestHash&&
        root.Serial==cast.Stage.SpellSerial&&root.Serial==cast.Receipt.Serial&&root.AcceptedMs==cast.Receipt.AcceptedMs&&
        root.WeaponGuid==cast.Receipt.WeaponGuid&&root.WeaponSerial==cast.Receipt.WeaponSerial&&root.JingangSnapshot==cast.Receipt.JingangSnapshot&&
        root.AggregatedQiExtension==cast.Receipt.AggregatedQiExtension&&root.AggregatedQiRecovery==cast.Receipt.AggregatedQiRecovery&&root.TargetCreation==PracticeCreation(cast.TargetCreation)&&root.TargetSessionEpoch==_mobilePracticeWorldEpoch&&
        TumoHeldImpactTargetCurrent(scope,cast)&&JingangElapsed(cast)>=MobileAggregatedQiExtensionContract.JingangCleanupMilliseconds;
}
