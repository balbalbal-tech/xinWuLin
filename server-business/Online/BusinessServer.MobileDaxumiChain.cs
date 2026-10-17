namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Explicit NEW replacement for unavailable mobile limitScript232. The raw
    // original arguments "11072,4,11075,3" do not establish these units/rules.
    // Historical receipt replay never creates this live scope/lease authority.
    private sealed record MobileDaxumiWindow(object Scope,MobilePlayerSenderLease Lease,long SourceSequence,long ResolvedMs,long Deadline);
    private readonly Dictionary<long,MobileDaxumiWindow> _mobileDaxumiWindows=[];

    private bool MobileDaxumiWindowLive(Peer peer,MobileDaxumiWindow window)
    {
        if(!MobileCombatDaxumiEnabled||!peer.CombatDaxumiAccepted||peer.IsClosing||
            peer.MobileWorld is not {Ready:true,PlayerConnection:{} lease} scope||
            !ReferenceEquals(scope,window.Scope)||!ReferenceEquals(lease,window.Lease)||lease.Retired||
            MobilePlayerIsDead(peer)||Now<window.ResolvedMs||Now>=window.Deadline||
            !_store.State.MobileMetricRecords.TryGetValue(scope.Character,out var metric)||
            metric.PracticeSkill is not {DaxumiLearning:not null} skill)return false;
        var source=skill.Casts.SingleOrDefault(c=>c.Sequence==window.SourceSequence);
        return source is {Status:"resolved"}&&MobilePracticeSkillPolicy.RootSkill(source)==38&&
            MobilePracticeSkillPolicy.DaxumiResolvedAt(source)==window.ResolvedMs&&
            !skill.Casts.Any(c=>c.DaxumiSourceSequence==window.SourceSequence);
    }
    private long MobileDaxumiDeadline(Peer peer)=>
        _mobileDaxumiWindows.TryGetValue(peer.Id,out var window)&&MobileDaxumiWindowLive(peer,window)?window.Deadline:0;
    private MobileDaxumiWindow RequireMobileDaxumiWindow(Peer peer)
    {
        if(!_mobileDaxumiWindows.TryGetValue(peer.Id,out var window)||!MobileDaxumiWindowLive(peer,window))
            throw new InvalidOperationException("mobile_daxumi_requires_resolved_weituo_window");
        return window;
    }
    private void ValidateMobileDaxumiWindow(Peer peer,MobileDaxumiWindow held)
    {
        if(!_mobileDaxumiWindows.TryGetValue(peer.Id,out var current)||!ReferenceEquals(current,held)||!MobileDaxumiWindowLive(peer,held))
            throw new InvalidOperationException("mobile_daxumi_chain_scope_expired");
    }
    private void OpenMobileDaxumiWindow(Peer peer,PracticeCastContext context,MobilePracticeRootReceipt source)
    {
        if(!MobileCombatDaxumiEnabled||!peer.CombatDaxumiAccepted||
            !ReferenceEquals(peer.MobileWorld,context.Scope)||!ReferenceEquals(peer.MobileWorld?.PlayerConnection,context.Lease)||
            context.Lease.Retired||MobilePlayerIsDead(peer)||
            _store.State.MobileMetricRecords[context.Lease.Character].PracticeSkill?.DaxumiLearning is null)return;
        long completed=MobilePracticeSkillPolicy.DaxumiResolvedAt(source);
        _mobileDaxumiWindows[peer.Id]=new(context.Scope,context.Lease,source.Sequence,completed,
            checked(completed+MobilePracticeSkillPolicy.DaxumiWindowMs));
    }
    private void ExpireMobileDaxumiWindows()
    {
        foreach(var item in _mobileDaxumiWindows.ToArray())
        {
            if(!_peers.TryGetValue(item.Key,out var peer)){_mobileDaxumiWindows.Remove(item.Key);continue;}
            if(MobileDaxumiWindowLive(peer,item.Value))continue;
            _mobileDaxumiWindows.Remove(item.Key);
            // No invented durable revision for transient expiry. The full state
            // carries current ServerTimeMs and deadline0, even at equal revision.
            if(!peer.IsClosing&&peer.MobileWorld is {Ready:true}&&peer.CombatDaxumiAccepted)PracticeChanged(peer);
        }
    }
}
