using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private bool MobileCombatJiayeTimingEnabled=>MobileCombatSecondEnabled&&_mobileOptions?.EnableCombatJiayeTiming==true;
    private bool MobileJiayeTimingFor(Peer peer)=>MobileCombatJiayeTimingEnabled&&peer.CombatJiayeTimingAccepted;
    private sealed record MobileJiayePresentation(PracticeCastContext Context,MobileSpellStage Stage,long AcceptedMs,bool CastPublished);
    private readonly Dictionary<uint,MobileJiayePresentation> _mobileJiayePresentations=[];

    private void BeginMobileJiayeTiming(Peer peer,PracticeCastContext context,MobilePracticeRootReceipt root,MobileSpellStage stage)
    {
        if(!MobileJiayeTimingFor(peer)||MobilePracticeSkillPolicy.RootSkill(root)!=36||
            stage.SpellId!=MobileJiayeTiming.DisplaySkillId||stage.SpellSerial==0||stage.InstanceId==0||
            root.Sequence!=context.Sequence||!ReferenceEquals(peer.MobileWorld,context.Scope)||
            !ReferenceEquals(peer.MobileWorld?.PlayerConnection,context.Lease)||context.Lease.Retired)
            throw new InvalidOperationException("mobile_jiaye_timing_start_owner");
        _mobileJiayePresentations[context.Lease.Character]=new(context,stage,root.AcceptedMs,false);
        // Original Chant0: both transitions follow actual188 immediately. No bar,
        // soundGo or damage is invented by either presentation packet.
        foreach(ushort opcode in new ushort[]{193,194})
            SendMobile(peer,MobileWorldCodec.EncodeSpellStage(opcode,stage with{AnimationTime=MobileJiayeTiming.Stage(opcode,root.AcceptedMs).AnimationTimeMs}));
        BeginMobileRemoteCombat(peer,context,root,stage);
    }
    private void AdvanceMobileJiayeTiming(Peer peer,PracticeCastContext context,MobilePracticeRootReceipt root)
    {
        if(!MobileJiayeTimingFor(peer)||!_mobileJiayePresentations.TryGetValue(context.Lease.Character,out var held)||
            !ReferenceEquals(held.Context,context)||peer.MobileWorld is not {} scope||!ReferenceEquals(scope,context.Scope)||
            !ReferenceEquals(scope.PlayerConnection,context.Lease)||context.Lease.Retired||
            context.Sequence!=root.Sequence||held.AcceptedMs!=root.AcceptedMs||MobilePracticeSkillPolicy.RootSkill(root)!=36)
            throw new InvalidOperationException("mobile_jiaye_timing_scope");
        if(held.CastPublished||Now<MobileJiayeTiming.Stage(195,held.AcceptedMs).DueUnixMs)return;
        var target=_mobileOrdinaryMaps?.FindSource(root.Target.TargetUid);
        if(target is null||!ReferenceEquals(target.CreationIdentity,context.Creation)||
            !scope.OrdinaryEntries.Contains(target)||!scope.Knows(root.Target.TargetUid,context.Creation))
            throw new InvalidOperationException("mobile_jiaye_timing_target_retired");
        // Presentation only. The unchanged300/600 branch below still owns all
        // range, fresh health, source formula, durable commit and176 authority.
        SendMobile(peer,MobileWorldCodec.EncodeSpellStage(195,held.Stage with{AnimationTime=MobileJiayeTiming.CastMilliseconds}));
        _mobileJiayePresentations[context.Lease.Character]=held with{CastPublished=true};
        PublishMobileRemoteCombatCast(peer,context);
    }
    private void RetireTerminalMobileJiayeTiming(Peer peer)
    {
        if(peer.Character is not uint id||!_mobileJiayePresentations.TryGetValue(id,out var held))return;
        var root=_store.State.MobileMetricRecords.GetValueOrDefault(id)?.PracticeSkill?.Casts.LastOrDefault();
        if(root is {Status:"pending"})return;
        _mobileJiayePresentations.Remove(id); // Consumed before any enqueue; never replay on write failure.
        PublishMobilePracticeStop(peer,36,held.Context,held.Stage,held.AcceptedMs,held.CastPublished,root);
    }
    private void RetireMobileJiayeTiming(Peer peer)
    {
        foreach(var item in _mobileJiayePresentations.Where(x=>ReferenceEquals(x.Value.Context.Scope,peer.MobileWorld)).ToArray())
            _mobileJiayePresentations.Remove(item.Key);
    }
}
