using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private bool MobileCombatLuohanTimingEnabled=>MobileCombatPracticeEnabled&&_mobileOptions?.EnableCombatLuohanTiming==true;
    private bool MobileLuohanTimingFor(Peer peer)=>MobileCombatLuohanTimingEnabled&&peer.CombatLuohanTimingAccepted;
    private sealed record MobileLuohanPresentation(PracticeCastContext Context,MobileSpellStage Stage,long AcceptedMs,bool CastPublished);
    private readonly Dictionary<uint,MobileLuohanPresentation> _mobileLuohanPresentations=[];

    private void BeginMobileLuohanTiming(Peer peer,PracticeCastContext context,MobilePracticeRootReceipt root,MobileSpellStage stage)
    {
        if(!MobileLuohanTimingFor(peer)||MobilePracticeSkillPolicy.RootSkill(root)!=35||
            stage.SpellId!=MobileLuohanTiming.DisplaySkillId||stage.SpellSerial==0||stage.InstanceId==0||
            root.Sequence!=context.Sequence||!ReferenceEquals(peer.MobileWorld,context.Scope)||
            !ReferenceEquals(peer.MobileWorld?.PlayerConnection,context.Lease)||context.Lease.Retired)
            throw new InvalidOperationException("mobile_luohan_timing_start_owner");
        _mobileLuohanPresentations[context.Lease.Character]=new(context,stage,root.AcceptedMs,false);
        // Original Chant0: both transitions follow actual188 immediately. No bar,
        // soundGo or damage is invented by either presentation packet.
        foreach(ushort opcode in new ushort[]{193,194})
            SendMobile(peer,MobileWorldCodec.EncodeSpellStage(opcode,stage with{AnimationTime=MobileLuohanTiming.Stage(opcode,root.AcceptedMs).AnimationTimeMs}));
        BeginMobileRemoteCombat(peer,context,root,stage);
    }
    private void AdvanceMobileLuohanTiming(Peer peer,PracticeCastContext context,MobilePracticeRootReceipt root)
    {
        if(!MobileLuohanTimingFor(peer)||!_mobileLuohanPresentations.TryGetValue(context.Lease.Character,out var held)||
            !ReferenceEquals(held.Context,context)||peer.MobileWorld is not {} scope||!ReferenceEquals(scope,context.Scope)||
            !ReferenceEquals(scope.PlayerConnection,context.Lease)||context.Lease.Retired||
            context.Sequence!=root.Sequence||held.AcceptedMs!=root.AcceptedMs||MobilePracticeSkillPolicy.RootSkill(root)!=35)
            throw new InvalidOperationException("mobile_luohan_timing_scope");
        if(held.CastPublished||Now<MobileLuohanTiming.Stage(195,held.AcceptedMs).DueUnixMs)return;
        var target=_mobileOrdinaryMaps?.FindSource(root.Target.TargetUid);
        if(target is null||!ReferenceEquals(target.CreationIdentity,context.Creation)||
            !scope.OrdinaryEntries.Contains(target)||!scope.Knows(root.Target.TargetUid,context.Creation))
            throw new InvalidOperationException("mobile_luohan_timing_target_retired");
        // Presentation only. The unchanged400/900 branch below still owns all
        // range, fresh health, source formula, durable commit and176 authority.
        SendMobile(peer,MobileWorldCodec.EncodeSpellStage(195,held.Stage with{AnimationTime=MobileLuohanTiming.CastMilliseconds}));
        _mobileLuohanPresentations[context.Lease.Character]=held with{CastPublished=true};
        PublishMobileRemoteCombatCast(peer,context);
    }
    private void RetireTerminalMobileLuohanTiming(Peer peer)
    {
        if(peer.Character is not uint id||!_mobileLuohanPresentations.TryGetValue(id,out var held))return;
        var root=_store.State.MobileMetricRecords.GetValueOrDefault(id)?.PracticeSkill?.Casts.LastOrDefault();
        if(root is {Status:"pending"})return;
        // Consume before publication. A failed owner write never retries damage
        // or creates another stop for this accepted root.
        _mobileLuohanPresentations.Remove(id);
        PublishMobileLuohanStop(peer,held,root);
    }
    private void RetireMobileLuohanTiming(Peer peer)
    {
        foreach(var item in _mobileLuohanPresentations.Where(x=>ReferenceEquals(x.Value.Context.Scope,peer.MobileWorld)).ToArray())
            _mobileLuohanPresentations.Remove(item.Key);
    }
}
