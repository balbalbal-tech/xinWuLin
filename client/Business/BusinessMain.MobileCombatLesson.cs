using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private MobileNpcSelection? _mobileCombatLessonSelection;
    private object? _mobileCombatLessonDeath, _mobileCombatLessonToken;
    private bool _mobileCombatLessonOpenAfterState;
    private string _mobileCombatLessonSignature = "";

    private bool MobileCombatLessonOwnerCurrent(MobileNpcSelection selected) =>
        MobileCombatOwnerCurrent(selected.Owner) && selected.Entry.Guid == ObjGuid.Create(24849, 10) &&
        ReferenceEquals(selected.Owner.OrdinaryScope, selected.Scope) && selected.Scope.Current(selected.Entry) &&
        ReferenceEquals(selected.Entry.CreationIdentity, selected.Creation) &&
        ReferenceEquals(selected.Entry.DeathIdentity, _mobileCombatLessonDeath) && !selected.Entry.Snapshot().Body.Unit.IsDead &&
        selected.Owner.RepeatedPath is { ActiveOperation: null } path && selected.Owner.MovementWritesCompleted &&
        !selected.Owner.MovementWritesFailed && MobileNpcDistance(path.Motion.Position, selected.Entry.Snapshot().Body.Locatable.Position) <= 2d;

    private void OpenMobileCombatLesson(MobileNpcSelection selected)
    {
        _mobileCombatLessonDeath = selected.Entry.DeathIdentity;
        if (!MobileCombatLessonOwnerCurrent(selected)) return;
        CloseMobileStarter261();
        _mobileCombatLessonSelection = selected; _mobileCombatLessonOpenAfterState = true;
        _mobileCombatLessonSignature = "";
        bool queued = selected.Owner.TryRequestCombatPracticeState();
        RenderMobileCombatLesson(selected);
        if (!queued) _ui.ShowMobileCombatLessonError("练习状态查询未发出，请关闭后重新交谈。");
    }
    private void CloseMobileCombatLesson()
    {
        _mobileCombatLessonSelection = null; _mobileCombatLessonDeath = _mobileCombatLessonToken = null;
        _mobileCombatLessonOpenAfterState = false; _mobileCombatLessonSignature = "";
        _ui?.CloseMobileCombatLesson();
    }
    private void ProcessMobileCombatLesson()
    {
        if (_mobileCombatLessonSelection is not { } selected) return;
        if (!MobileCombatLessonOwnerCurrent(selected) || !_ui.MobileCombatLessonOpen)
        { CloseMobileCombatLesson(); return; }
        var snapshot = selected.Owner.CombatPractice;
        if (_mobileCombatLessonOpenAfterState && snapshot.State == MobileCombatPracticeLoadState.Ready && snapshot.Lesson is not null)
        {
            _mobileCombatLessonOpenAfterState = false;
            if (!selected.Owner.TryOpenCombatPractice())
            { RenderMobileCombatLesson(selected); _ui.ShowMobileCombatLessonError("练习教学请求未发出，请关闭后重新交谈。"); return; }
        }
        RenderMobileCombatLesson(selected);
    }
    private void RenderMobileCombatLesson(MobileNpcSelection selected)
    {
        var snapshot = selected.Owner.CombatPractice; var lesson = snapshot.Lesson;
        string signature = $"{snapshot.State}:{snapshot.Error}:{lesson?.RequestId}:{lesson?.ActorRevision}:{lesson?.PlayerRevision}:{lesson?.LearningToken}:{lesson?.CanLearn}:{lesson?.CanSupply}:{lesson?.Learned.Count}:{lesson?.Combat?.Gas}:{lesson?.Combat?.MaxGas}:{lesson?.Combat?.PendingCastId}";
        if (_mobileCombatLessonSignature == signature) return;
        _mobileCombatLessonSignature = signature;
        var token = new object(); _mobileCombatLessonToken = token;
        string actor = selected.Owner.Presentation.Hero is { } hero ? selected.Owner.Presentation.CurrentName(hero.Guid) : "";
        _ui.ShowMobileCombatLesson(snapshot, token, actor, () =>
        {
            if (!ReferenceEquals(_mobileCombatLessonToken, token) || !ReferenceEquals(_mobileCombatLessonSelection, selected) ||
                !MobileCombatLessonOwnerCurrent(selected) || !_ui.MobileCombatLessonCurrent(token) ||
                !ReferenceEquals(lesson, selected.Owner.CombatPractice.Lesson)) return false;
            bool queued = selected.Owner.TryLearnCombatPractice();
            if (!queued) _ui.ShowMobileCombatLessonError("学习请求未发出，请关闭后重新交谈。");
            return queued;
        }, () =>
        {
            if (!ReferenceEquals(_mobileCombatLessonToken, token) || !ReferenceEquals(_mobileCombatLessonSelection, selected) ||
                !MobileCombatLessonOwnerCurrent(selected) || !_ui.MobileCombatLessonCurrent(token) ||
                !ReferenceEquals(lesson, selected.Owner.CombatPractice.Lesson) || lesson is not { CanSupply: true }) return false;
            // NEW practice supply: the real contact receipt alone permits2436.
            // A submitted request never changes the displayed resource locally.
            bool queued = selected.Owner.TrySupplyCombatPractice();
            if (!queued) _ui.ShowMobileCombatLessonError("补给请求未发出，请关闭后重新交谈。");
            return queued;
        }, CloseMobileCombatLesson);
    }
}
