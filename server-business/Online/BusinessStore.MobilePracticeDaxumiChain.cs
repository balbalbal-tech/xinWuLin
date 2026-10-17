namespace Jianxia2.BusinessHost;
internal static partial class MobilePracticeSkillPolicy
{
    internal const int DaxumiWindowMs = 4000;
    // Explicit NEW practice value for external percentage slot9e. The existing
    // Profile.PercentDefense is inner slot9d and must never stand in for this slot.
    internal const int DaxumiExternalPercentDefense = 3;
    internal const string DaxumiChainPolicy = "NEW-resolved38-four-second-one41-same-live-scope-v1;not-restored-mobile-limit232";

    internal static long DaxumiResolvedAt(MobilePracticeRootReceipt source)
    {
        if(RootSkill(source)!=38||source.Status!="resolved"||source.MissileLedger is not {} ledger||
            ledger.Events.LastOrDefault() is not {Kind:"retire"} terminal)
            throw new InvalidDataException("mobile_daxumi_requires_resolved_weituo");
        return terminal.AcceptedMs;
    }

    // Stored proof is replay evidence only. Host separately holds the current
    // scope/lease and consumes a transient window after successful wholecommit.
    // Cold loading historical casts never recreates that runtime authority.
    internal static void ValidateDaxumiChain(StoredMobilePracticeSkill owner,MobilePracticeRootReceipt root)
    {
        if(RootSkill(root)!=41)
        {
            if(root.DaxumiSourceSequence is not null)throw new InvalidDataException("mobile_daxumi_chain_on_other_root");
            return;
        }
        if(root.DaxumiSourceSequence is not long sourceSequence||sourceSequence<1||sourceSequence>=root.Sequence)
            throw new InvalidDataException("mobile_daxumi_chain_source");
        var source=owner.Casts.SingleOrDefault(c=>c.Sequence==sourceSequence)
            ??throw new InvalidDataException("mobile_daxumi_chain_missing");
        long completed=DaxumiResolvedAt(source);
        if(source.Target.SessionEpoch!=root.Target.SessionEpoch||root.AcceptedMs<completed||
            root.AcceptedMs>=checked(completed+DaxumiWindowMs)||
            owner.Casts.Any(c=>c.Sequence<root.Sequence&&c.DaxumiSourceSequence==sourceSequence))
            throw new InvalidDataException("mobile_daxumi_chain_expired_or_consumed");
    }
}
