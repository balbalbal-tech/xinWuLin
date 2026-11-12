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
    private void InitializeMobileCombat()
    { _ui.MobileCombatCastRequested += CastMobileCombat; _ui.MobileTargetCycleRequested += RequestMobileTargetCycle; }

    private bool MobileCombatOwnerCurrent(MobileBootstrapClient? owner) => _mobileCombatPracticeEnabled &&
        !_mobileExiting && !_leaving && !_logoutPending && !_worldProfileRejected && _ui.Page == "adventure" &&
        owner is { Phase: MobileBootstrapPhase.InMap } && ReferenceEquals(owner, _mobile) &&
        owner.CanUseCombatPractice && owner.Connection.Connected && _adventure.HeroReady;

    private static bool MobileCombatLearned(OrdinaryCombatState? lesson, int skillId = 35) =>
        lesson is { Enabled: true, Saved: true, PolicyId: "new-mobile-l2-practice-gs35-v1", ContactKey: "yesou" } &&
        skillId is 35 or 36 or 38 or 39 or 41 or 46 && lesson.Learned.Count(skill => skill.Id == skillId && skill.BaseLevel == 1 && skill.EffectiveLevel == 1) == 1;

    // NEW non-interrupting explanation in the existing skill status/tooltip surface.
    // An error/loading/unknown state or active RootChant keeps its existing priority.
    private static string MobileFuhuWaitingFeedback(MobileCombatFuhuCastbarSnapshot snapshot,
        bool presentationReady, bool rootChantActive) =>
        presentationReady && !rootChantActive && snapshot.AwaitingStage
            ? "\n伏虎气功：读条计时结束，等待服务器阶段确认。" : "";

    private void ResetMobileCombat(bool endShortcutSession = false)
    {
        ResetMobileTargetCycle(); ClearMobileCombatTarget(); CloseMobileCombatLesson(); CloseMobileCombatRebuild();
        _mobileCombatOwner = null; _mobileCombatHero = null; _mobileCombatNoticeError = "";
        _mobileCombatUiIdentity = new(); _ui?.ResetMobileCombatHud(clearShortcutSession: endShortcutSession); _ui?.ResetMobileFuhuCastbar(); _adventure?.ClearMobileCombatVisual(); _adventure?.ClearMobileCombatRetaliation();
    }

    private void ProcessMobileCombat()
    {
        if (!_mobileCombatPracticeEnabled) return;
        PrepareMobileRetaliationReceipts(_mobile, unavailable: !MobileCombatOwnerCurrent(_mobile));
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
        int? fuhuLearned = owner.CanUseCombatFuhu && snapshot.State == MobileCombatPracticeLoadState.Ready &&
            MobileCombatLearned(snapshot.Lesson, 46) ? 1 : null;
        int? wenshuLearned = owner.CanUseCombatWenshu && snapshot.State == MobileCombatPracticeLoadState.Ready &&
            MobileCombatLearned(snapshot.Lesson, 39) ? 1 : null;
        int? weituoLearned = owner.CanUseCombatWeituo && snapshot.State == MobileCombatPracticeLoadState.Ready &&
            MobileCombatLearned(snapshot.Lesson, 38) ? 1 : null;
        int? daxumiLearned = owner.CanUseCombatDaxumi && snapshot.State == MobileCombatPracticeLoadState.Ready &&
            MobileCombatLearned(snapshot.Lesson, 41) ? 1 : null;
        var target = _mobileCombatSelected;
        bool current = target is not null && MobileCombatTargetCurrent(target);
        bool canCast = current && learned == 1 && owner.CanCastCombatPractice(target!.Entry);
        bool canCastSecond = current && secondLearned == 1 && owner.CanCastCombatPractice(target!.Entry, 36);
        bool canCastFuhu = current && fuhuLearned == 1 && owner.CanCastCombatPractice(target!.Entry, 46);
        bool canCastWenshu = current && wenshuLearned == 1 && owner.CanCastCombatPractice(target!.Entry, 39);
        bool canCastWeituo = current && weituoLearned == 1 && owner.CanCastCombatPractice(target!.Entry, 38);
        bool canCastDaxumi = current && daxumiLearned == 1 && owner.CanCastCombatPractice(target!.Entry, 41);
        var daxumiWindow = owner.CombatDaxumiWindow;
        var cooldown = owner.CombatPracticeCooldown;
        var fuhuCastbar = owner.CombatFuhuCastbar;
        // Shared context is not permission for any individual skill slot.
        string commonStatus = snapshot.State == MobileCombatPracticeLoadState.Error ? snapshot.Error :
            cooldown is { Known: true, RemainingMs: > 0 } ? $"服务器冷却：{Math.Ceiling(cooldown.RemainingMs / 100d) / 10:0.0}秒。" :
            !current ? "点击场景中的真实无赖选中目标，再靠近施放。" :
            "当前目标：" + target!.Scope.Project(target.Entry).Name + "。";
        commonStatus += MobileFuhuWaitingFeedback(fuhuCastbar,
            snapshot.State == MobileCombatPracticeLoadState.Ready, owner.RootChantProgress.Active);
        if (snapshot.Lesson?.Combat is { } resources)
            commonStatus += $"\nNEW练习资源 Gas：{resources.Gas}/{resources.MaxGas}（服务器记录）";
        if (owner.CanUseCombatBasicAttack)
            commonStatus += current ? "\n" + (owner.CanCastCombatBasicAttack(target!.Entry) ?
                "再次点击当前目标：提交一次空手普通攻击，不会自动连击。" : owner.CombatBasicAttackUnavailableReason(target!.Entry)) :
                "\n空手普通攻击：第一次点击选中，第二次点击同一目标提交一次；无需学习技能。";
        if (owner.CanUseCombatDaxumi)
            commonStatus += daxumiWindow is { Known: true, RemainingMs: > 0 } ?
                $"\nNEW大须弥窗口：服务器允许一次，约剩{Math.Ceiling(daxumiWindow.RemainingMs / 100d) / 10:0.0}秒；仍需Gas2与合法目标。" :
                "\n大须弥掌：先由服务器正常结算韦陀拳，再在NEW4秒窗口内提交一次；窗口未确认或已关闭。";
        // Preference identity survives map/death creation changes; button identity does not.
        _ui.ObserveMobileCombatShortcutSession(owner, owner.ConnectionGeneration, owner.AuthenticationGeneration, owner.HeroGuid.Uid);
        _ui.ObserveMobileCombatHud(_mobileCombatUiIdentity, learned, canCast, secondLearned, canCastSecond, fuhuLearned, canCastFuhu, wenshuLearned, canCastWenshu, commonStatus, cooldown, weituoLearned, canCastWeituo, daxumiLearned, canCastDaxumi, owner.Presentation.CurrentMp);
        _ui.ObserveMobileFuhuCastbar(_mobileCombatUiIdentity, fuhuCastbar);
        ObserveOrderedMobileCombatEvents(owner);
    }

    private void CastMobileCombat(int skillId)
    {
        if (skillId is not (35 or 36 or 38 or 39 or 41 or 46) || !MobileCombatInputReady || _mobileCombatSelected is not { } target ||
            !MobileCombatTargetCurrent(target) || !MobileCombatLearned(target.Owner.CombatPractice.Lesson, skillId) ||
            skillId == 36 && !target.Owner.CanUseCombatSecond || skillId == 46 && !target.Owner.CanUseCombatFuhu ||
            skillId == 39 && !target.Owner.CanUseCombatWenshu || skillId == 38 && !target.Owner.CanUseCombatWeituo || skillId == 41 && !target.Owner.CanUseCombatDaxumi) return;
        bool queued = target.Owner.TryCastCombatPractice(target.Entry, skillId);
        string name = skillId switch { 36 => "迦叶腿", 38 => "韦陀拳", 41 => "大须弥掌", 39 => "文殊出云腿", 46 => "伏虎气功", _ => "罗汉拳" };
        _ui.SetMobileBootstrapNotice(queued ? "已提交一次" + name + "请求，动作与伤害等待服务器消息。" :
            name + "请求未发出，请停稳并核对距离、目标和服务器技能状态。");
        ProcessMobileCombat();
    }

    private bool MobileCombatInput(InputEvent input)
    {
        if (MobileCombatShortcutInput(input)) return true;
        if (input is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape } && _ui.MobileCombatRebuildOpen)
        { CloseMobileCombatRebuild(); GetViewport().SetInputAsHandled(); return true; }
        if (input is InputEventKey { Pressed: true, Echo: false, Keycode: Key.Escape } && _ui.MobileCombatLessonOpen)
        { CloseMobileCombatLesson(); GetViewport().SetInputAsHandled(); return true; }
        return false;
    }
}
