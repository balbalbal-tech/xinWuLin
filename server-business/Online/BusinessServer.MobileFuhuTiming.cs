using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private bool MobileCombatFuhuTimingEnabled=>MobileCombatFuhuEnabled&&_mobileOptions?.EnableCombatFuhuTiming==true;
    private bool MobileFuhuTimingFor(Peer peer)=>MobileCombatFuhuTimingEnabled&&peer.CombatFuhuTimingAccepted;
    private sealed record MobileFuhuPresentation(PracticeCastContext Context,MobileSpellStage Stage,long AcceptedMs)
    {public bool CastPublished{get;init;}}
    private readonly Dictionary<uint,MobileFuhuPresentation> _mobileFuhuPresentations=[];

    private void BeginMobileFuhuTiming(Peer peer,PracticeCastContext context,MobilePracticeRootReceipt root,MobileSpellStage stage)
    {
        if(!MobileFuhuTimingFor(peer)||MobilePracticeSkillPolicy.RootSkill(root)!=46||
            stage.SpellId!=MobileFuhuTiming.DisplaySkillId||stage.SpellSerial==0||stage.InstanceId==0||
            root.Sequence!=context.Sequence||!ReferenceEquals(peer.MobileWorld,context.Scope)||
            !ReferenceEquals(peer.MobileWorld?.PlayerConnection,context.Lease)||context.Lease.Retired)
            throw new InvalidOperationException("mobile_fuhu_timing_start_owner");
        var timing=MobileFuhuTiming.Stage(193,root.AcceptedMs);
        // Actual188 success has already been sent. Error0 is not a duration.
        _mobileFuhuPresentations[context.Lease.Character]=new(context,stage,root.AcceptedMs);
        SendMobile(peer,MobileWorldCodec.EncodeSpellStage(193,stage with{AnimationTime=timing.AnimationTimeMs}));
        BeginMobileRemoteCombat(peer,context,root,stage);
    }
    private MobileFuhuPresentation ValidateMobileFuhuTiming(Peer peer,PracticeCastContext context,MobilePracticeRootReceipt root)
    {
        if(!MobileFuhuTimingFor(peer)||!_mobileFuhuPresentations.TryGetValue(context.Lease.Character,out var held)||
            !ReferenceEquals(held.Context,context)||!ReferenceEquals(peer.MobileWorld,context.Scope)||
            !ReferenceEquals(peer.MobileWorld?.PlayerConnection,context.Lease)||context.Lease.Retired||
            context.Sequence!=root.Sequence||held.AcceptedMs!=root.AcceptedMs||MobilePracticeSkillPolicy.RootSkill(root)!=46||
            Now<MobileFuhuTiming.Stage(195,held.AcceptedMs).DueUnixMs)
            throw new InvalidOperationException("mobile_fuhu_timing_scope_or_deadline");
        return held;
    }
    private void PublishMobileFuhuTiming(Peer peer,PracticeCastContext context,MobilePracticeRootReceipt root)
    {
        var held=ValidateMobileFuhuTiming(peer,context,root);
        // Preserve existing NEW633ms damage settlement. After its successful
        // commit/apply, send both original zero-Channel transitions before176
        // and before any terminal Changed. Neither packet restarts Chant.
        foreach(ushort opcode in new ushort[]{194,195})
        {
            var timing=MobileFuhuTiming.Stage(opcode,held.AcceptedMs);
            SendMobile(peer,MobileWorldCodec.EncodeSpellStage(opcode,held.Stage with{AnimationTime=timing.AnimationTimeMs}));
        }
        PublishMobileRemoteCombatCast(peer,context);
        // Only opted-in owners retain the accepted presentation until the actual
        //176 is enqueued and PracticeChanged observes its committed terminal root.
        // Old-capability owners preserve the original removal point exactly.
        if(MobileFuhuStopFor(peer))_mobileFuhuPresentations[context.Lease.Character]=held with{CastPublished=true};
        else _mobileFuhuPresentations.Remove(context.Lease.Character);
    }
    private void RetireTerminalMobileFuhuTiming(Peer peer)
    {
        if(peer.Character is not uint id||!_mobileFuhuPresentations.TryGetValue(id,out var held))return;
        var root=_store.State.MobileMetricRecords.GetValueOrDefault(id)?.PracticeSkill?.Casts.LastOrDefault();
        if(root is {Status:"pending"})return;
        _mobileFuhuPresentations.Remove(id); // Consumed before any enqueue; never replay on write failure.
        PublishMobilePracticeStop(peer,46,held.Context,held.Stage,held.AcceptedMs,held.CastPublished,root);
    }
    private void RetireMobileFuhuTiming(Peer peer)
    {
        foreach(var item in _mobileFuhuPresentations.Where(x=>ReferenceEquals(x.Value.Context.Scope,peer.MobileWorld)).ToArray())
            _mobileFuhuPresentations.Remove(item.Key);
    }
}
