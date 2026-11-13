using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal enum CombatTestAttackClick { SelectOnly, AttackRequested }
internal enum CombatTestAttackPoll { None, Waiting, Ready, Retired }
internal sealed record CombatTestAttackDispatch(CombatTestTargetRef Target, CombatTestAttackChoice Choice);

/// <summary>One explicit second-click intention, never Attack2Die automation.
/// The owner must consume target mouse events before ground navigation, supply
/// accepted owner-bound snapshots, and re-run its complete cast gate before
/// setting canCastNow. This object sends no packet and changes no world state.</summary>
internal sealed class CombatTestClickAttackIntent
{
    internal const long MaximumWaitMs = 30_000;
    private sealed record Pending(CombatTestTargetRef Target, Vec3 TargetPosition, Vec3 Destination,
        CombatTestAttackChoice Choice, int WeaponType, long Sequence, long MinimumPositionRevision, bool RequestedMove, long StartedAt, double? Reach);
    private Pending? _pending;
    internal CombatTestTargetRef? Selected { get; private set; }
    internal bool PendingAttack => _pending is not null;
    internal string RetirementReason { get; private set; } = "";

    internal CombatTestAttackClick Click(CombatTestTargetRef target)
    {
        bool same = Selected == target;
        _pending = null; RetirementReason = ""; Selected = target;
        return same ? CombatTestAttackClick.AttackRequested : CombatTestAttackClick.SelectOnly;
    }
    internal void Cancel(string reason = "cancelled")
    { _pending = null; Selected = null; RetirementReason = reason; }

    internal bool Begin(CombatTestTargetRef target, Vec3 targetPosition, Vec3 destination,
        CombatTestAttackChoice choice, int weaponType, long expectedMovementSequence,
        long minimumPositionRevision, bool requestedMove, long nowMs,double? reach=null)
    {
        if (target is null || choice is null || _pending is not null || Selected != target || target.CharacterId == 0 || target.CharacterGeneration < 1 ||
            target.EntityId <= 0 || target.TargetGeneration < 1 || target.TargetRevision < 1 || target.AuthenticationEpoch < 1 || target.ViewEpoch < 1 ||
            string.IsNullOrWhiteSpace(target.MovementSession) || string.IsNullOrWhiteSpace(target.MapEpoch) || string.IsNullOrWhiteSpace(target.CombatEpoch) ||
            !CombatTestAttackPlanner.InRange(destination, targetPosition,reach) || choice.SkillId <= 0 || choice.Level < 1 ||
            weaponType is < -1 or > 14 || expectedMovementSequence < 0 || minimumPositionRevision < 0 || nowMs < 0)
            return false;
        _pending = new(target, targetPosition, destination, choice, weaponType, expectedMovementSequence,
            minimumPositionRevision, requestedMove, nowMs,reach); RetirementReason = ""; return true;
    }
    // Separate explicit instances need no synthetic mouse Click calls.
    internal bool BeginExplicit(CombatTestTargetRef target, Vec3 targetPosition, Vec3 destination,
        CombatTestAttackChoice choice, int weaponType, long expectedMovementSequence,
        long minimumPositionRevision, bool requestedMove, long nowMs, double? reach = null)
    {
        if (_pending is not null) return false;
        var before = Selected;
        Selected = target;
        if (Begin(target, targetPosition, destination, choice, weaponType, expectedMovementSequence,
            minimumPositionRevision, requestedMove, nowMs, reach)) return true;
        Selected = before;
        return false;
    }

    internal CombatTestAttackPoll Poll(CombatTestTargetRef? currentTarget, Vec3 targetPosition,
        AdventureMovementState? movement, int weaponType, bool contextActive, bool modalOpen,
        bool foreignMutation, bool canCastNow, long nowMs, out CombatTestAttackDispatch? dispatch,double? currentReach=null)
    {
        dispatch = null;
        if (_pending is not { } p) return CombatTestAttackPoll.None;
        CombatTestAttackPoll Retire(string why) { Cancel(why); return CombatTestAttackPoll.Retired; }
        if (nowMs < p.StartedAt || nowMs - p.StartedAt >= MaximumWaitMs) return Retire("attack_intent_timeout");
        if (!contextActive || modalOpen || foreignMutation) return Retire("attack_context_retired");
        if (currentTarget is null || currentTarget != p.Target || Selected != p.Target || targetPosition != p.TargetPosition)
            return Retire("attack_target_changed_or_lost");
        if(currentReach!=p.Reach||!CombatTestApproachReachContract.Valid(currentReach))return Retire("attack_reach_changed");
        if (weaponType != p.WeaponType) return Retire("attack_weapon_changed");
        if (movement is null || movement.CharacterId != p.Target.CharacterId || movement.CharacterGeneration != p.Target.CharacterGeneration ||
            movement.Session != p.Target.MovementSession || movement.GsMap != 105 || movement.ClientMap != 10008)
            return Retire("attack_movement_owner_changed");
        if (movement.LastSequence > p.Sequence) return Retire("attack_superseded_by_new_movement");
        if (movement.LastSequence < p.Sequence) return CombatTestAttackPoll.Waiting;
        if (movement.Code is null || movement.Code.Length != 0) return Retire("attack_movement_rejected");
        if (!movement.Destination.IsFinite || movement.Destination.Y != 0) return Retire("attack_invalid_movement_endpoint");
        if (!movement.Saved || movement.Moving || movement.PositionRevision < p.MinimumPositionRevision) return CombatTestAttackPoll.Waiting;
        if (!CombatTestAttackPlanner.InRange(movement.Position, p.TargetPosition,p.Reach)) return Retire("attack_arrival_out_of_range");
        if (p.RequestedMove && (CombatTestAttackPlanner.DistanceSquared(movement.Destination, p.Destination) > .0004 ||
            CombatTestAttackPlanner.DistanceSquared(movement.Position, p.Destination) > .0004)) return Retire("attack_arrival_not_owned_endpoint");
        // Busy read-only polling/freshness must wait, not erase the user's click.
        // Full server-current position/nav/weapon/skill/cost gates remain external.
        if (!canCastNow) return CombatTestAttackPoll.Waiting;
        _pending = null; // retire before caller dispatch: no retry on unknown outcome
        dispatch = new(p.Target, p.Choice); return CombatTestAttackPoll.Ready;
    }
}
