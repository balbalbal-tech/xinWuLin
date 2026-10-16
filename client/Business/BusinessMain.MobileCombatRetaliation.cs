using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileBootstrapClient? _mobileRetaliationReceiptOwner;
    private long _mobileRetaliationEventCursor;

    private void PrepareMobileRetaliationReceipts(MobileBootstrapClient? owner, bool unavailable)
    {
        if (!ReferenceEquals(_mobileRetaliationReceiptOwner, owner))
        { _mobileRetaliationReceiptOwner = owner; _mobileRetaliationEventCursor = 0; }
        if (owner is null || !unavailable) return;
        foreach (var receipt in owner.CombatRetaliationEvents)
            _mobileRetaliationEventCursor = Math.Max(_mobileRetaliationEventCursor, receipt.Sequence);
    }

    private void ObserveOrderedMobileCombatEvents(MobileBootstrapClient owner)
    {
        // Both streams use the facade's one monotonically increasing receive
        // sequence. A later hurt cannot be overwritten by an older cast merely
        // because they were delivered in separate lists during the same Pump.
        var events = owner.CombatPracticeEvents.Where(e => e.Sequence > _mobileCombatEventCursor)
            .Select(e => (e.Sequence, Cast: (MobileCombatPracticeEvent?)e, Retaliation: (MobileCombatRetaliationEvent?)null))
            .Concat(owner.CombatRetaliationEvents.Where(e => e.Sequence > _mobileRetaliationEventCursor)
                .Select(e => (e.Sequence, Cast: (MobileCombatPracticeEvent?)null, Retaliation: (MobileCombatRetaliationEvent?)e)))
            .OrderBy(e => e.Sequence).ToArray();
        foreach (var item in events)
        {
            // Consume before loaded/current actor checks. A missed visual never
            // replays later against a replacement attacker or newly loaded Hero.
            if (item.Cast is { } cast)
            {
                _mobileCombatEventCursor = cast.Sequence;
                _adventure.ObserveMobileCombatEvent(owner, cast);
                string diagnostic = _adventure.MobileCombatVisualDiagnostic;
                if (diagnostic.StartsWith("original_combat_visual_failed:", StringComparison.Ordinal) ||
                    diagnostic.StartsWith("source_", StringComparison.Ordinal) || diagnostic.StartsWith("unsupported_", StringComparison.Ordinal))
                    _ui.SetMobileBootstrapNotice("服务器战斗消息已收到，原表现资源未完成：" + BoundedMobileReason(diagnostic));
                continue;
            }
            if (item.Retaliation is not { } receipt) continue;
            _mobileRetaliationEventCursor = receipt.Sequence;
            if (!owner.CanUseCombatRetaliation || !MobileCombatOwnerCurrent(owner) ||
                !_adventure.ObserveMobileCombatRetaliation(owner, receipt)) continue;
            string error = _adventure.MobileRetaliationVisualDiagnostic;
            string notice = receipt.Damage > 0 ? $"服务器反击命中：{receipt.Damage}。" : "服务器反击已结算，本次伤害为0。";
            notice += owner.EnableCombatRevive ? "NEW死亡/原地复活练习；生命以服务器状态为准。怪物动作是命中后的完成提示。" :
                "NEW非致死练习；生命以服务器状态为准。怪物动作是命中后的完成提示。";
            if (error.StartsWith("original_retaliation_visual_failed:", StringComparison.Ordinal))
                notice += "原表现资源未完成：" + BoundedMobileReason(error);
            _ui.SetMobileBootstrapNotice(notice);
        }
    }
}
