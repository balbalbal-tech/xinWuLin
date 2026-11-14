using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private readonly CombatTestClickAttackIntent _combatTestClickAttack = new();
    private CombatTestAttackChoice? _combatTestClickAttackChoice;
    // Local submitted input can lead LastSequence after an authoritative rejection.
    // Keep this separate from the accepted sequence held inside the pure intent.
    private long _combatTestClickAttackLocalSequence;

    private void CancelCombatTestClickAttack(string reason = "cancelled")
    {
        CancelCombatTestSkillApproach(reason);
        _combatTestClickAttack.Cancel(reason);
        _combatTestClickAttackChoice = null; _combatTestClickAttackLocalSequence = 0;
    }
    private void SelectOrAttackCombatTestTarget(CombatTestTargetRef target)
    {
        if (!CombatTestTargetCurrent(target, out var monster) || !_adventure.SelectCombatTestTarget(target)) return;
        var click = _combatTestClickAttack.Click(target);
        _combatTestClickAttackChoice = null; _combatTestClickAttackLocalSequence = 0;
        if (click == CombatTestAttackClick.SelectOnly)
        {
            _ui.SetAdventureNotice("已选中" + monster.Name + "；再点一次进行单次攻击。");
            return;
        }
        if (!CombatTestSnapshotCurrent(out string reason) || _adventureMovement is not { Saved: true } movement ||
            !AdventureGameplayReady || CombatTestForeignMutation || CombatTestMutationPending)
        { _ui.SetAdventureNotice(reason.Length > 0 ? reason : "请等待位置与服务器操作确认，再点击目标。", true); return; }
        var state = _combatTestState!;
        // Independent skill sync does not populate the legacy page buffer. Use
        // the same current-owner admitted book as the cast/visual paths; no new
        // skill cache, fallback capability or authority is created here.
        IReadOnlyList<CombatTestSkillView>? complete = _combatTestSkillSaved && _combatTestSkillAcceptedSession == movement.Session
            ? CombatTestLegacySkillSync ? _combatTestSkillPages.Complete
                : IndependentSkillSyncReady ? _combatTestLearnedById.Values.ToArray() : null
            : null;
        if (!CombatTestDefaultAttack.TryChoose(complete, _ui.CombatTestSkillBindings, state.EquippedWeaponType, out var choice, out reason, _ui.CombatTestClickPreference))
        { _ui.SetAdventureNotice(reason, true); return; }
        if (!CombatTestSkillResourcesReady(state, out reason))
        { _ui.SetAdventureNotice(reason, true); return; }
        if(!CombatTestAttackPlanner.CanPlan(state.CombatApproachReach))
        { _ui.SetAdventureNotice("当前测试攻击距离过窄，无法在安全避让范围内自动靠近；请手动调整位置后施放。",true); return; }
        if (_adventure.Map is not { } map || !map.TryCombatTestAttackDestination(movement.Position, monster.Position, out var destination,state.CombatApproachReach))
        { _ui.SetAdventureNotice("无法安全靠近这个目标，请换一个位置或目标。", true); return; }
        bool move = movement.Moving || !CombatTestAttackPlanner.InRange(movement.Position, monster.Position,state.CombatApproachReach);
        long sequence = movement.LastSequence;
        if (move)
        {
            long before = _adventureSequence;
            MoveAdventure(destination);
            // Begin only after the real controller accepted and sent this move.
            if (_adventureSequence != before + 1 || _pendingAdventureMovement is not { Opcode: AdventureMovementOp.Move })
            { _ui.SetAdventureNotice("接近请求尚未发出，请等待位置同步。", true); return; }
            sequence = _adventureSequence;
        }
        if (!_combatTestClickAttack.Begin(target, monster.Position, destination, choice!, state.EquippedWeaponType,
            sequence, movement.PositionRevision, move, checked((long)Time.GetTicksMsec()),state.CombatApproachReach))
        { CancelCombatTestClickAttack("attack_begin_rejected"); _ui.SetAdventureNotice("目标已变化，请重新选择。", true); return; }
        _combatTestClickAttackChoice = choice; _combatTestClickAttackLocalSequence = _adventureSequence;
        _ui.SetAdventureNotice((move ? "正在靠近，停稳后使用" : "准备使用") + choice!.Name + "进行一次攻击。");
        ProcessCombatTestClickAttack();
    }
    private void ProcessCombatTestClickAttack()
    {
        ProcessCombatTestSkillApproach();
        if (!_combatTestClickAttack.PendingAttack || _combatTestClickAttackChoice is not { } choice) return;
        var target = _adventure?.SelectedCombatTestTarget;
        bool targetCurrent = target is not null && CombatTestTargetCurrent(target, out _);
        CombatTestMonsterSnapshot? monster = targetCurrent && target is not null && CombatTestTargetCurrent(target, out var current) ? current : null;
        bool ownedMovePending = _pendingAdventureMovement is { Opcode: AdventureMovementOp.Move } &&
            _adventureSequence == _combatTestClickAttackLocalSequence;
        bool foreign = NpcApproachMutationBusy || _pendingAdventureMovement is not null && !ownedMovePending ||
            _adventureSequence > _combatTestClickAttackLocalSequence ||
            _pendingTravel is { Opcode: FactionTravelOp.Commit } ||
            _pathClient is { } path && PathOwnsInput && (path.Phase != PathClientPhase.Active || path.LastInputSequence != path.AuthorityInputSequence);
        bool context = CombatTestOwner && AdventureGameplayReady && CombatTestUiAlive && _combatTestState is { Map: 105, Hp: > 0 };
        bool canCast = targetCurrent && CanCastCombatTestSkill(choice.SkillId, choice.Level, out _) &&
            _adventureMovement is { } movement && _adventure?.Map is { } map && monster is not null &&
            map.IsWalkableSegment(new((float)movement.Position.X, (float)movement.Position.Z), new((float)monster.Position.X, (float)monster.Position.Z));
        var result = _combatTestClickAttack.Poll(targetCurrent ? target : null, monster?.Position ?? default,
            _adventureMovement, _combatTestState?.EquippedWeaponType ?? -1, context, !CombatTestUiAlive || _ui.ModalOpen,
            foreign, canCast, checked((long)Time.GetTicksMsec()), out var dispatch,_combatTestState?.CombatApproachReach);
        if (result == CombatTestAttackPoll.Retired)
        {
            _combatTestClickAttackChoice = null; _combatTestClickAttackLocalSequence = 0;
            if (CombatTestUiAlive && _inAdventure) _ui.SetAdventureNotice("单次攻击已取消：目标、位置或操作状态发生变化，请重新选择。", true);
        }
        else if (result == CombatTestAttackPoll.Ready && dispatch is not null)
        {
            _combatTestClickAttackChoice = null; _combatTestClickAttackLocalSequence = 0;
            // Intent was retired before dispatch. The existing sender rechecks
            // every canonical fence and never repeats an unknown command.
            CastCombatTestSkill(dispatch.Choice.SkillId, dispatch.Choice.Level);
        }
    }
}
