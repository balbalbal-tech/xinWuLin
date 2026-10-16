using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileBootstrapClient? _mobileCombatOwner;
    private MobileHeroPresentation? _mobileCombatHero;
    private object _mobileCombatUiIdentity = new();
    private long _mobileCombatEventCursor;
    private MobileBootstrapClient? _mobileCombatReceiptOwner;
    private string _mobileCombatNoticeError = "";
    private void InitializeMobileCombat() => _ui.MobileCombatCastRequested += CastMobileCombat;

    private bool MobileCombatOwnerCurrent(MobileBootstrapClient? owner) => _mobileCombatPracticeEnabled &&
        !_mobileExiting && !_leaving && !_logoutPending && !_worldProfileRejected && _ui.Page == "adventure" &&
        owner is { Phase: MobileBootstrapPhase.InMap } && ReferenceEquals(owner, _mobile) &&
        owner.CanUseCombatPractice && owner.Connection.Connected && _adventure.HeroReady;

    private static bool MobileCombatLearned(OrdinaryCombatState? lesson, int skillId = 35) =>
        lesson is { Enabled: true, Saved: true, PolicyId: "new-mobile-l2-practice-gs35-v1", ContactKey: "yesou" } &&
        skillId is 35 or 36 && lesson.Learned.Count(skill => skill.Id == skillId && skill.BaseLevel == 1 && skill.EffectiveLevel == 1) == 1;

    private void ResetMobileCombat()
    {
        ClearMobileCombatTarget(); CloseMobileCombatLesson(); CloseMobileCombatRebuild();
        _mobileCombatOwner = null; _mobileCombatHero = null; _mobileCombatNoticeError = "";
        _mobileCombatUiIdentity = new(); _ui?.ResetMobileCombatHud(); _adventure?.ClearMobileCombatVisual();
    }

    private void ProcessMobileCombat()
    {
        if (!_mobileCombatPracticeEnabled) return;
        if (!ReferenceEquals(_mobileCombatReceiptOwner, _mobile))
        { _mobileCombatReceiptOwner = _mobile; _mobileCombatEventCursor = 0; }
        if (!MobileCombatOwnerCurrent(_mobile) || _mobile is not { } owner || owner.Presentation.Hero is not { } hero)
        {
            if (_mobile is { } loadingOwner)
                foreach (var receipt in loadingOwner.CombatPracticeEvents)
                    _mobileCombatEventCursor = Math.Max(_mobileCombatEventCursor, receipt.Sequence);
            ResetMobileCombat(); return;
        }
        if (!ReferenceEquals(_mobileCombatOwner, owner) || !ReferenceEquals(_mobileCombatHero, hero))
        {
            ResetMobileCombat(); _mobileCombatOwner = owner; _mobileCombatHero = hero;
        }
        // A real read establishes learned ownership after cold login/map entry.
        // Unknown is not silently converted to an empty book or a learned skill.
        if (owner.CombatPractice.State == MobileCombatPracticeLoadState.Unknown)
            owner.TryRequestCombatPracticeState();
        ProcessMobileCombatLesson();
        ProcessMobileCombatRebuild();
        var snapshot = owner.CombatPractice;
        string error = snapshot.State == MobileCombatPracticeLoadState.Error ? snapshot.Error : "";
        if (error != _mobileCombatNoticeError)
        {
            _mobileCombatNoticeError = error;
            if (!string.IsNullOrEmpty(error))
                _ui.SetMobileBootstrapNotice(error == "combat_response_waiting_for_completion" ?
                    "仍在等待服务器确认。若长时间未恢复，可离开角色后重新进入；未确认前不能再次施放。" :
                    "服务器战斗状态：" + BoundedMobileReason(error));
        }
        int? learned = snapshot.State == MobileCombatPracticeLoadState.Ready && MobileCombatLearned(snapshot.Lesson) ? 1 : null;
        int? secondLearned = owner.CanUseCombatSecond && snapshot.State == MobileCombatPracticeLoadState.Ready &&
            MobileCombatLearned(snapshot.Lesson, 36) ? 1 : null;
        var target = _mobileCombatSelected;
        bool current = target is not null && MobileCombatTargetCurrent(target);
        bool canCast = current && learned == 1 && owner.CanCastCombatPractice(target!.Entry);
        bool canCastSecond = current && secondLearned == 1 && owner.CanCastCombatPractice(target!.Entry, 36);
        string reason = snapshot.State == MobileCombatPracticeLoadState.Error ? snapshot.Error :
            !current ? "点击场景中的真实无赖选中目标，再靠近施放。" :
            canCast ? "当前目标：" + target!.Scope.Project(target.Entry).Name + "。点击提交一次施放。" :
            "当前操作尚不可提交；请停稳、靠近目标并等待服务器状态。";
        if (snapshot.Lesson?.Combat is { } resources)
            reason += $"\nNEW练习资源 Gas：{resources.Gas}/{resources.MaxGas}（服务器记录）";
        _ui.ObserveMobileCombatHud(_mobileCombatUiIdentity, learned, canCast, secondLearned, canCastSecond, reason);
        foreach (var receipt in owner.CombatPracticeEvents)
        {
            if (receipt.Sequence <= _mobileCombatEventCursor) continue;
            // Consume before engine work. Missing/loading actors cannot defer a
            // past event and replay it on another rendered creation later.
            _mobileCombatEventCursor = receipt.Sequence;
            _adventure.ObserveMobileCombatEvent(owner, receipt);
            string diagnostic = _adventure.MobileCombatVisualDiagnostic;
            if (diagnostic.StartsWith("original_combat_visual_failed:", StringComparison.Ordinal) ||
                diagnostic.StartsWith("source_", StringComparison.Ordinal) || diagnostic.StartsWith("unsupported_", StringComparison.Ordinal))
                _ui.SetMobileBootstrapNotice("服务器战斗消息已收到，原表现资源未完成：" + BoundedMobileReason(diagnostic));
        }
    }

    private void CastMobileCombat(int skillId)
    {
        if (skillId is not (35 or 36) || !MobileCombatInputReady || _mobileCombatSelected is not { } target ||
            !MobileCombatTargetCurrent(target) || !MobileCombatLearned(target.Owner.CombatPractice.Lesson, skillId) ||
            skillId == 36 && !target.Owner.CanUseCombatSecond) return;
        bool queued = target.Owner.TryCastCombatPractice(target.Entry, skillId);
        string name = skillId == 36 ? "迦叶腿" : "罗汉拳";
        _ui.SetMobileBootstrapNotice(queued ? "已提交一次" + name + "请求，动作与伤害等待服务器消息。" :
            name + "请求未发出，请停稳并核对距离、目标和服务器技能状态。");
        ProcessMobileCombat();
    }

    private bool MobileCombatInput(InputEvent input)
    {
        if (input is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape } && _ui.MobileCombatRebuildOpen)
        { CloseMobileCombatRebuild(); GetViewport().SetInputAsHandled(); return true; }
        if (input is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape } && _ui.MobileCombatLessonOpen)
        { CloseMobileCombatLesson(); GetViewport().SetInputAsHandled(); return true; }
        return false;
    }
}
