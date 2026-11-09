using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using Jianxia2.Client.All31SourceMotionCandidate;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

public partial class NewConfiguredWorldMain
{
    private NewConfiguredCombatNumbers? combatNumbers;
    // Separate receipt correlation: clicking again or cancelling an animation must
    // not erase a genuine server-confirmed hit that is still awaiting full HP.
    private readonly All31MotionState all31NumberReceipts = new();
    private readonly NewWorldCombatMotionState fixedNumberReceipts = new();
    private MotionScope? all31NumberScope;
    private NewWorldCombatMotionScope? fixedNumberScope;
    private int all31NumberBeforeHp, fixedNumberBeforeHp;
    private NewConfiguredCombatNumbers Numbers()
    {
        if (combatNumbers is null)
        { combatNumbers = new() { Name = "ConfiguredCombatNumbers" }; AddChild(combatNumbers); }
        return combatNumbers;
    }
    private bool NumberWorldCurrent(int owner, long epoch, Node3D? capturedWorld) =>
        !gracefulExitStarted && !exiting && ready && combatJoined && connection.Connected && !travelSent &&
        generation == owner && position?.MapEpoch == epoch && mountedEpoch == epoch &&
        capturedWorld is not null && ReferenceEquals(world, capturedWorld) && GodotObject.IsInstanceValid(capturedWorld);
    private void ObserveAll31NumberIssued(NewConfiguredAll31Attack request)
    {
        if (all31Scope is not {} s || all31MapRegistry is null || !all31Client.HasPublished ||
            !all31Client.Published.TryGetValue(request.EntityId, out var before)) return;
        var scope = new MotionScope(generation, s.MapId, s.RuntimeMapId, s.MapEpoch, all31Client.InstanceId);
        if (all31NumberScope != scope) { all31NumberReceipts.Bind(scope, all31MapRegistry); all31NumberScope = scope; }
        if (all31NumberReceipts.Issued(scope, request, before, all31Client.PublishedRevision)) all31NumberBeforeHp = before.Hp;
    }
    private void ObserveAll31NumberResult(NewConfiguredAll31AttackResult result)
    { if (all31NumberScope is {} scope) all31NumberReceipts.AdmittedResult(scope, result); }
    private void ObserveAll31NumberHealth(NewConfiguredAll31HealthPage page)
    {
        if (all31NumberScope is not {} scope || all31Scope is null || presentation is null) return;
        var snapshot = new NewConfiguredAll31HealthSnapshot(page.Version, page.MapId, page.RuntimeMapId, page.MapEpoch,
            page.WorldRevision, page.CombatInstanceId, page.CombatRevision, page.RegistrySha256, page.MapSubsetSha256,
            page.Checkpoint, all31Client.Published.Values.OrderBy(r => r.EntityId).ToArray());
        var cue = all31NumberReceipts.AdmittedSnapshot(scope, snapshot);
        if (cue is null || presentation.ResolveCombatNumberTarget(scope.MapEpoch, cue.EntityId) is not {} target) return;
        int owner = generation; var capturedWorld = world;
        int damage = all31NumberBeforeHp - cue.ServerHp;
        Func<bool> currentOwner = () => NumberWorldCurrent(owner, scope.MapEpoch, capturedWorld) &&
            all31NumberScope == scope && all31Client.InstanceId == scope.InstanceId &&
            all31Client.Published.TryGetValue(cue.EntityId, out var current) && current.Generation == cue.Generation &&
            current.LifeId == cue.LifeId && ReferenceEquals(presentation?.ResolveCombatNumberTarget(scope.MapEpoch, cue.EntityId), target);
        bool shown = cue.Miss ? Numbers().ShowMiss(target, currentOwner) : Numbers().Show(target, damage, false, currentOwner, confirmedDefeat:cue.Death && cue.ServerHp==0 && damage>0);
        if (shown) { SetMeta("combat_number_outcome", cue.Miss ? "miss" : "hit"); SetMeta("combat_number_outgoing", damage); SetMeta("combat_number_request", cue.RequestSequence); }
    }
    private void ObserveFixedNumberIssued(NewConfiguredCombatAttack request)
    {
        if (position is null || !combatClient.Published.TryGetValue(request.EntityId, out var before)) return;
        var scope = new NewWorldCombatMotionScope(generation, position.MapEpoch, combatClient.InstanceId);
        if (fixedNumberScope != scope) { fixedNumberReceipts.Bind(scope); fixedNumberScope = scope; }
        if (fixedNumberReceipts.ObserveIssued(scope, request, before, combatClient.PublishedRevision)) fixedNumberBeforeHp = before.Hp;
    }
    private void ObserveFixedNumberResult(NewConfiguredCombatResult result)
    { if (fixedNumberScope is {} scope) fixedNumberReceipts.ObserveResult(scope, result); }
    private void ObserveFixedNumberHealth(IReadOnlyCollection<NewConfiguredCombatHealthRow> rows)
    {
        if (fixedNumberScope is not {} scope || presentation is null) return;
        var cue = fixedNumberReceipts.ObserveCompleteHealth(scope, combatClient.PublishedRevision, rows);
        if (cue is null || presentation.ResolveCombatNumberTarget(scope.MapEpoch, cue.TargetEntityId) is not {} target) return;
        int owner = generation; var capturedWorld = world;
        Numbers().Show(target, fixedNumberBeforeHp - cue.ServerHp, false, () => NumberWorldCurrent(owner, scope.MapEpoch, capturedWorld) &&
            fixedNumberScope == scope && combatClient.InstanceId == scope.CombatInstanceId &&
            combatClient.Published.TryGetValue(cue.TargetEntityId, out var current) && current.Generation == cue.TargetGeneration &&
            ReferenceEquals(presentation?.ResolveCombatNumberTarget(scope.MapEpoch, cue.TargetEntityId), target));
    }
    private void ObserveOrdinaryReceivedNumber(NewOrdinaryPlayerLifeState state, NewOrdinaryPlayerDamageProof proof)
    {
        if (hero is not {} target || position is not {} p || mountedEpoch != p.MapEpoch || state.Scope.MapEpoch != p.MapEpoch) return;
        int owner = generation; var capturedWorld = world;
        if (Numbers().Show(target, proof.Damage, true, () => NumberWorldCurrent(owner, state.Scope.MapEpoch, capturedWorld) &&
            ReferenceEquals(hero, target) && ordinaryLife.State is {} current && current.Scope == state.Scope && current.LifeSequence == state.LifeSequence))
        { SetMeta("combat_number_incoming", proof.Damage); SetMeta("combat_number_damage_sequence", proof.EventSequence); }
    }
    private void ObserveFieldReceivedNumber(NewPlayerHealthState state)
    {
        if (state.Cause is not {} cause || hero is not {} target || position is not {} p || mountedEpoch != p.MapEpoch ||
            state.Scope.MapEpoch != p.MapEpoch || state.Scope.InstanceId != all31Client.InstanceId) return;
        int owner = generation; var capturedWorld = world;
        Numbers().Show(target, cause.Damage, true, () => NumberWorldCurrent(owner, state.Scope.MapEpoch, capturedWorld) &&
            ReferenceEquals(hero, target) && playerHealth.State is {} current && current.Scope == state.Scope && current.LifeSequence == state.LifeSequence);
    }
    private void ClearCombatNumbers()
    {
        combatNumbers?.Clear(); all31NumberReceipts.Clear(); fixedNumberReceipts.Clear();
        all31NumberScope = null; fixedNumberScope = null; all31NumberBeforeHp = fixedNumberBeforeHp = 0;
    }
}
