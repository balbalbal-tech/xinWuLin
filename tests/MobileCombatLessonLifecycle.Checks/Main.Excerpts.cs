using Jianxia2.Shared;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private bool MobileCombatOwnerCurrent(MobileBootstrapClient? owner) => _mobileCombatPracticeEnabled &&
        !_mobileExiting && !_leaving && !_logoutPending && !_worldProfileRejected && _ui.Page == "adventure" &&
        owner is { Phase: MobileBootstrapPhase.InMap } && ReferenceEquals(owner, _mobile) &&
        owner.CanUseCombatPractice && owner.Connection.Connected && _adventure.HeroReady;

    private static bool MobileCombatLearned(OrdinaryCombatState? lesson, int skillId = 35) =>
        lesson is { Enabled: true, Saved: true, PolicyId: "new-mobile-l2-practice-gs35-v1", ContactKey: "yesou" } &&
        skillId is 35 or 36 or 38 or 39 or 41 or 46 && lesson.Learned.Count(skill => skill.Id == skillId && skill.BaseLevel == 1 && skill.EffectiveLevel == 1) == 1;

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
        string reason = snapshot.State == MobileCombatPracticeLoadState.Error ? snapshot.Error :
            cooldown is { Known: true, RemainingMs: > 0 } ? $"服务器冷却：{Math.Ceiling(cooldown.RemainingMs / 100d) / 10:0.0}秒。" :
            !current ? "点击场景中的真实无赖选中目标，再靠近施放。" :
            canCast || canCastSecond || canCastFuhu || canCastWenshu || canCastWeituo || canCastDaxumi ? "当前目标：" + target!.Scope.Project(target.Entry).Name + "。点击提交一次施放。" :
            "当前操作尚不可提交；请停稳、靠近目标并等待服务器状态。";
        if (snapshot.Lesson?.Combat is { } resources)
            reason += $"\nNEW练习资源 Gas：{resources.Gas}/{resources.MaxGas}（服务器记录）";
        if (owner.CanUseCombatBasicAttack)
            reason += current ? "\n" + (owner.CanCastCombatBasicAttack(target!.Entry) ?
                "再次点击当前目标：提交一次空手普通攻击，不会自动连击。" : owner.CombatBasicAttackUnavailableReason(target!.Entry)) :
                "\n空手普通攻击：第一次点击选中，第二次点击同一目标提交一次；无需学习技能。";
        if (owner.CanUseCombatDaxumi)
            reason += daxumiWindow is { Known: true, RemainingMs: > 0 } ?
                $"\nNEW大须弥窗口：服务器允许一次，约剩{Math.Ceiling(daxumiWindow.RemainingMs / 100d) / 10:0.0}秒；仍需Gas2与合法目标。" :
                "\n大须弥掌：先由服务器正常结算韦陀拳，再在NEW4秒窗口内提交一次；窗口未确认或已关闭。";
        // Preference identity survives map/death creation changes; button identity does not.
        _ui.ObserveMobileCombatShortcutSession(owner, owner.ConnectionGeneration, owner.AuthenticationGeneration, owner.HeroGuid.Uid);
        _ui.ObserveMobileCombatHud(_mobileCombatUiIdentity, learned, canCast, secondLearned, canCastSecond, fuhuLearned, canCastFuhu, wenshuLearned, canCastWenshu, reason, cooldown, weituoLearned, canCastWeituo, daxumiLearned, canCastDaxumi, owner.Presentation.CurrentMp);
        _ui.ObserveMobileFuhuCastbar(_mobileCombatUiIdentity, owner.CombatFuhuCastbar);
        ObserveOrderedMobileCombatEvents(owner);
    }

    private bool MobileCombatLessonOwnerCurrent(MobileNpcSelection selected) =>
        MobileCombatOwnerCurrent(selected.Owner) && selected.Entry.Guid == ObjGuid.Create(24849, 10) &&
        ReferenceEquals(selected.Owner.OrdinaryScope, selected.Scope) && selected.Scope.Current(selected.Entry) &&
        ReferenceEquals(selected.Entry.CreationIdentity, selected.Creation) &&
        ReferenceEquals(selected.Entry.DeathIdentity, _mobileCombatLessonDeath) && !selected.Entry.Snapshot().Body.Unit.IsDead &&
        selected.Owner.RepeatedPath is { ActiveOperation: null } path && selected.Owner.MovementWritesCompleted &&
        !selected.Owner.MovementWritesFailed && MobileNpcDistance(path.Motion.Position, selected.Entry.Snapshot().Body.Locatable.Position) <= 2d;

    private void OpenMobileCombatLesson(MobileNpcSelection selected, int skillId = 35, bool inspectOnly = false)
    {
        if(selected.Owner.EnableEquipmentCombat&&skillId!=35)
        { _ui.SetStatus("NEW装备属性测试仅开放罗汉拳；其他技能尚未接入原属性算子。");return; }
        if (skillId is not (35 or 36 or 38 or 39 or 41 or 46) || skillId == 36 && !selected.Owner.CanUseCombatSecond || skillId == 46 && !selected.Owner.CanUseCombatFuhu || skillId == 39 && !selected.Owner.CanUseCombatWenshu || skillId == 38 && !selected.Owner.CanUseCombatWeituo || skillId == 41 && !selected.Owner.CanUseCombatDaxumi) return;
        _mobileCombatLessonSkillId = skillId; _mobileCombatInspectOnly = inspectOnly; _mobileCombatLessonOpenQueued = false;
        _mobileCombatLessonDeath = selected.Entry.DeathIdentity;
        if (!MobileCombatLessonOwnerCurrent(selected)) return;
        CloseMobileStarter261();
        _mobileCombatLessonSelection = selected;
        _mobileCombatLessonPriorState = selected.Owner.CombatPractice.Lesson;
        _mobileCombatLessonSignature = "";
        bool queued = inspectOnly ? selected.Owner.TryRequestEquipmentInspection() : selected.Owner.TryRequestCombatPracticeState();
        _mobileCombatLessonOpenAfterState = !inspectOnly && queued;
        RenderMobileCombatLesson(selected);
        if (!queued) _ui.ShowMobileCombatLessonError("练习状态查询未发出，请关闭后重新交谈。");
    }
    private void CloseMobileCombatLesson()
    {
        _mobileCombatLessonSelection?.Owner.DismissEquipmentInspection(); _mobileCombatInspectOnly = false;
        _mobileCombatLessonSelection = null; _mobileCombatLessonDeath = _mobileCombatLessonToken = null;
        _mobileCombatLessonOpenAfterState = _mobileCombatLessonOpenQueued = false;
        _mobileCombatLessonPriorState = null; _mobileCombatLessonSkillId = 35; _mobileCombatLessonSignature = "";
        _ui?.CloseMobileCombatLesson();
    }
    private void ProcessMobileCombatLesson()
    {
        if (_mobileCombatLessonSelection is not { } selected) return;
        if (!MobileCombatLessonOwnerCurrent(selected) || !_ui.MobileCombatLessonOpen)
        { CloseMobileCombatLesson(); return; }
        var snapshot = selected.Owner.CombatPractice;
        if (_mobileCombatLessonOpenAfterState && snapshot.State == MobileCombatPracticeLoadState.Ready && snapshot.Lesson is not null &&
            !ReferenceEquals(snapshot.Lesson, _mobileCombatLessonPriorState))
        {
            _mobileCombatLessonOpenAfterState = false;
            _mobileCombatLessonOpenQueued = selected.Owner.TryOpenCombatPractice(_mobileCombatLessonSkillId);
            if (!_mobileCombatLessonOpenQueued)
            { RenderMobileCombatLesson(selected); _ui.ShowMobileCombatLessonError("练习教学请求未发出，请关闭后重新交谈。"); return; }
        }
        RenderMobileCombatLesson(selected);
    }
    private void RenderMobileCombatLesson(MobileNpcSelection selected)
    {
        var snapshot = selected.Owner.CombatPractice; var lesson = snapshot.Lesson;
        int skillId = _mobileCombatLessonSkillId;
        string inspectionText = MobileEquipmentInspectionText.Format(selected.Owner.EquipmentInspection);
        string signature = $"{_mobileCombatInspectOnly}:{inspectionText}:{skillId}:{_mobileCombatLessonOpenQueued}:{lesson?.OfferedSkillId}:{snapshot.State}:{snapshot.Error}:{lesson?.RequestId}:{lesson?.ActorRevision}:{lesson?.PlayerRevision}:{lesson?.LearningToken}:{lesson?.CanLearn}:{lesson?.CanSupply}:{lesson?.Learned.Count}:{lesson?.Combat?.Gas}:{lesson?.Combat?.MaxGas}:{lesson?.Combat?.PendingCastId}";
        if (_mobileCombatLessonSignature == signature) return;
        _mobileCombatLessonSignature = signature;
        var token = new object(); _mobileCombatLessonToken = token;
        string actor = selected.Owner.Presentation.Hero is { } hero ? selected.Owner.Presentation.CurrentName(hero.Guid) : "";
        _ui.ShowMobileCombatLesson(snapshot, token, actor, skillId, _mobileCombatLessonOpenQueued, () =>
        {
            if (_mobileCombatInspectOnly)
                return ReferenceEquals(_mobileCombatLessonToken, token) && ReferenceEquals(_mobileCombatLessonSelection, selected) &&
                    MobileCombatLessonOwnerCurrent(selected) && _ui.MobileCombatLessonCurrent(token) && selected.Owner.TryRequestEquipmentInspection();
            if (!ReferenceEquals(_mobileCombatLessonToken, token) || !ReferenceEquals(_mobileCombatLessonSelection, selected) ||
                !MobileCombatLessonOwnerCurrent(selected) || !_ui.MobileCombatLessonCurrent(token) ||
                !ReferenceEquals(lesson, selected.Owner.CombatPractice.Lesson) || !_mobileCombatLessonOpenQueued ||
                skillId != _mobileCombatLessonSkillId || skillId == 36 && !selected.Owner.CanUseCombatSecond || skillId == 46 && !selected.Owner.CanUseCombatFuhu || skillId == 39 && !selected.Owner.CanUseCombatWenshu || skillId == 38 && !selected.Owner.CanUseCombatWeituo || skillId == 41 && !selected.Owner.CanUseCombatDaxumi) return false;
            bool queued = selected.Owner.TryLearnCombatPractice(skillId);
            if (!queued) _ui.ShowMobileCombatLessonError("学习请求未发出，请关闭后重新交谈。");
            return queued;
        }, () =>
        {
            if (!ReferenceEquals(_mobileCombatLessonToken, token) || !ReferenceEquals(_mobileCombatLessonSelection, selected) ||
                !MobileCombatLessonOwnerCurrent(selected) || !_ui.MobileCombatLessonCurrent(token) ||
                !ReferenceEquals(lesson, selected.Owner.CombatPractice.Lesson) || !_mobileCombatLessonOpenQueued ||
                skillId != 35 || _mobileCombatLessonSkillId != 35 || lesson is not { CanSupply: true }) return false;
            // NEW practice supply: the real contact receipt alone permits2436.
            // A submitted request never changes the displayed resource locally.
            bool queued = selected.Owner.TrySupplyCombatPractice();
            if (!queued) _ui.ShowMobileCombatLessonError("补给请求未发出，请关闭后重新交谈。");
            return queued;
        }, CloseMobileCombatLesson, _mobileCombatInspectOnly, inspectionText);
    }    private sealed record MobileCombatSelection(MobileBootstrapClient Owner, New_OrdinaryRenderScope Scope,
        New_OrdinaryObject Entry, object Creation, object Death);
    private static bool MobileCombatPracticeTarget(MobileBootstrapClient owner, New_OrdinaryRenderScope scope,
        New_OrdinaryObject entry) => ReferenceEquals(owner.OrdinaryScope, scope) && scope.Current(entry) &&
        entry.Guid == ObjGuid.Create(entry.Guid.Uid, 10) && scope.AllowsCreature(entry.Guid) &&
        (owner.EnableGsNpcHealthV2?owner.IsConfiguredBasicTarget(entry.Guid):MobileOrdinaryDefinitions.IsCombatPracticeTarget(scope.Instance.MapId, entry.Guid.Uid, owner.EnableCombatDensity, owner.EnableCombatField)) &&
        scope.Project(entry).Asset == OrdinaryAssetContract.Creature1183;

    private bool MobileCombatTargetCurrent(MobileCombatSelection selected) => MobileCombatOwnerCurrent(selected.Owner) &&
        MobileCombatPracticeTarget(selected.Owner, selected.Scope, selected.Entry) &&
        ReferenceEquals(selected.Entry.CreationIdentity, selected.Creation) &&
        ReferenceEquals(selected.Entry.DeathIdentity, selected.Death) && !selected.Entry.Snapshot().Body.Unit.IsDead &&
        selected.Scope.Project(selected.Entry).Asset == OrdinaryAssetContract.Creature1183;

    private sealed record MobileNpcSelection(MobileBootstrapClient Owner, New_OrdinaryRenderScope Scope,
        New_OrdinaryObject Entry, object Creation);
    private static double MobileNpcDistance(Vector3f a, Vector3f b)
    {
        double x = (double)a.X - b.X, z = (double)a.Z - b.Z;
        return Math.Sqrt(x * x + z * z);
    }
}
