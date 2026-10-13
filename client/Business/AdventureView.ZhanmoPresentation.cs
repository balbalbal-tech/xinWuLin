using Godot;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.World;

namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    // The canonical projection, HP label, death flag and selection update now.
    // Only this exact actor's terminal pose may wait for the source-table Cast
    // point. No hold survives a different epoch, generation, instance or owner.
    private bool TryHoldCombatTargetLife(CombatTestMonsterPresentation monster, ActorView actor)
    {
        return _combatProjection.Frame is { } frame && frame.Binding == CurrentCombatViewBinding() &&
            _combatTestVisual is { } adapter && GodotObject.IsInstanceValid(adapter) &&
            !adapter.IsQueuedForDeletion() && adapter.GetParent() == _combatRoot &&
            (adapter.HoldsSourceSingleLife(frame, monster, actor) || adapter.HoldsZhanmoLife(frame, monster, actor) || adapter.HoldsWeituoLife(frame, monster, actor) || adapter.HoldsAreaLife(frame, monster, actor));
    }
    private void AttachZhanmoPresentationCallbacks(CombatTestVisualAdapter adapter)
    {
        adapter.DeferredPresentationCompleted += result =>
        {
            if (!ReferenceEquals(_combatTestVisual, adapter) || _combatProjection.Frame is not { } frame ||
                frame.Binding != CurrentCombatViewBinding() || result.Receipt.Binding != frame.Binding ||
                result.Receipt.CombatEpoch != frame.CombatEpoch) return;
            LastCombatTestVisualResult = result;
            CombatTestVisualDiagnostic = result.Diagnostic;
            LastCombatCastVisualDiagnostic = result.Diagnostic;
        };
        adapter.PresentationHoldChanged += () =>
        {
            if (!ReferenceEquals(_combatTestVisual, adapter) || _exiting ||
                _combatRoot is null || !GodotObject.IsInstanceValid(_combatRoot) || _combatRoot.IsQueuedForDeletion()) return;
            SyncCombatTestActors();
        };
    }
}
