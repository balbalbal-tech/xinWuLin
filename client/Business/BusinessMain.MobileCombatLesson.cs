using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileNpcSelection? _mobileCombatLessonSelection;
    private object? _mobileCombatLessonDeath, _mobileCombatLessonToken;
    private bool _mobileCombatLessonOpenAfterState, _mobileCombatLessonOpenQueued;
    private object? _mobileCombatLessonPriorState, _mobileCombatLessonRenderedState;
    private int _mobileCombatLessonSkillId = 35;
    private bool _mobileCombatInspectOnly;
    private bool _mobileCombatLessonReopenBlocked;
    private string _mobileCombatLessonSignature = "";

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
        _mobileCombatLessonReopenBlocked = !inspectOnly && !queued && selected.Owner.HasPendingCombatPracticeRequest;
        RenderMobileCombatLesson(selected);
        if (!queued && !_mobileCombatLessonReopenBlocked) _ui.ShowMobileCombatLessonError("练习状态查询未发出，请关闭后重新交谈。");
    }
    private void CloseMobileCombatLesson()
    {
        _mobileCombatLessonSelection?.Owner.DismissEquipmentInspection(); _mobileCombatInspectOnly = false;
        _mobileCombatLessonSelection = null; _mobileCombatLessonDeath = _mobileCombatLessonToken = null;
        _mobileCombatLessonOpenAfterState = _mobileCombatLessonOpenQueued = _mobileCombatLessonReopenBlocked = false;
        _mobileCombatLessonPriorState = _mobileCombatLessonRenderedState = null; _mobileCombatLessonSkillId = 35; _mobileCombatLessonSignature = "";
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
        string reopenNotice = MobileCombatLessonReopenFeedback.Message(_mobileCombatLessonReopenBlocked, selected.Owner.HasPendingCombatPracticeRequest);
        string signature = $"{reopenNotice}:{_mobileCombatInspectOnly}:{inspectionText}:{skillId}:{_mobileCombatLessonOpenQueued}:{lesson?.OfferedSkillId}:{snapshot.State}:{snapshot.Error}:{lesson?.RequestId}:{lesson?.ActorRevision}:{lesson?.PlayerRevision}:{lesson?.LearningToken}:{lesson?.CanLearn}:{lesson?.CanSupply}:{lesson?.Learned.Count}:{lesson?.Combat?.Gas}:{lesson?.Combat?.MaxGas}:{lesson?.Combat?.PendingCastId}";
        if (_mobileCombatLessonSignature == signature && ReferenceEquals(_mobileCombatLessonRenderedState, lesson)) return;
        _mobileCombatLessonSignature = signature; _mobileCombatLessonRenderedState = lesson;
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
        if (!string.IsNullOrEmpty(reopenNotice)) _ui.ShowMobileCombatLessonError(reopenNotice);
    }
}
