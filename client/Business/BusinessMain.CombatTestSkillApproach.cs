using Godot;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // NEW explicit HUD request, independent of mouse first/second-click memory.
    private readonly CombatTestClickAttackIntent _combatTestSkillApproach = new();
    private object? _combatTestSkillApproachOwner;
    private CombatTestAttackChoice? _combatTestSkillApproachChoice;
    private long _combatTestSkillApproachLocalSequence;
    private object? _combatTestSkillApproachNotice;
    private long _combatTestSkillApproachRecord;

    private void CancelCombatTestSkillApproach(string reason)
    {
        var notice = _combatTestSkillApproachNotice; _combatTestSkillApproachNotice = null;
        string detail = reason == "skill_approach_retired" ? _combatTestSkillApproach.RetirementReason : reason;
        if(reason is not("skill_approach_dispatch" or "explicit_skill_dispatch"))
            LocalCombatTestSkillRecord(_combatTestSkillApproachRecord,"not-sent",CombatTestSkillApproachFeedback(detail));
        _combatTestSkillApproachRecord=0;
        _combatTestSkillApproach.Cancel(reason);
        _combatTestSkillApproachOwner = null; _combatTestSkillApproachChoice = null;
        _combatTestSkillApproachLocalSequence = 0;
        if (notice is not null && CombatTestUiAlive)
            _ui.ReplaceOwnedAdventureNotice(notice, CombatTestSkillApproachFeedback(detail));
    }
    private static string CombatTestSkillApproachFeedback(string reason) => reason switch
    {
        "skill_approach_dispatch" => "接近已完成，正在尝试施放所选技能；结果以服务器回执为准。",
        "attack_intent_timeout" => "等待超时，已放弃本次尚未发出的技能；需要时请重新点击。",
        "attack_target_changed_or_lost" => "目标已改变或失效，本次技能未发出。",
        "attack_weapon_changed" or "attack_reach_changed" => "武器或接近条件已改变，本次技能未发出。",
        "attack_movement_rejected" or "attack_arrival_out_of_range" or "attack_arrival_not_owned_endpoint"
            => "未完成本次安全接近，所选技能未发出；请调整位置后重新点击。",
        _ => "已放弃上一项尚未发出的技能（新操作或当前状态已变化）。"
    };
    private bool CombatTestSkillApproachUiCurrent => CombatTestUiAlive && _ui.Page == "adventure" &&
        !_ui.ModalOpen && GetWindow().HasFocus();

    // Only the existing admitted HUD event calls this. No new key or cast right.
    private void RequestCombatTestSkillApproach(int skillId, int level)
    {
        CancelCombatTestClickAttack("explicit_skill_request");
        if (!CombatTestSkillApproachUiCurrent) return;
        long record=BeginCombatTestSkillRecord(skillId,level);
        if (!CanCastCombatTestSkill(skillId, level, out string reason))
        { LocalCombatTestSkillRecord(record,"not-sent",reason+"；本次施放未发出");_ui.SetAdventureNotice(reason, true); return; }
        var target = _adventure.SelectedCombatTestTarget;
        if (target is null || !CombatTestTargetCurrent(target, out var monster) ||
            _adventureMovement is not { Saved: true, Moving: false } movement)
        {LocalCombatTestSkillRecord(record,"not-sent","目标或位置已变化，本次施放未发出");return;}
        var state = _combatTestState!;
        if (CombatTestAttackPlanner.InRange(movement.Position, monster.Position, state.CombatApproachReach))
        { CastCombatTestSkill(skillId, level,record); return; }
        var skill = FindCombatTestLearnedSkill(skillId);
        if (skill is null){LocalCombatTestSkillRecord(record,"not-sent","技能资料已变化，本次施放未发出");return;}
        var choice = new CombatTestAttackChoice(skillId, level, skill.Name, "explicit_player_skill_request");
        var owner = new object(); _combatTestSkillApproachOwner = owner;_combatTestSkillApproachRecord=record;
        bool Current() => ReferenceEquals(_combatTestSkillApproachOwner, owner) && CombatTestSkillApproachUiCurrent &&
            CombatTestTargetCurrent(target, out var current) && current.Position == monster.Position &&
            _adventure.SelectedCombatTestTarget == target;
        void Abandon()
        {
            if (ReferenceEquals(_combatTestSkillApproachOwner, owner))
                CancelCombatTestSkillApproach("skill_approach_retired_before_begin");
        }
        void Decline(string text)
        {
            if (!ReferenceEquals(_combatTestSkillApproachOwner, owner)) return;
            CancelCombatTestSkillApproach("skill_approach_not_started");
            LocalCombatTestSkillRecord(record,"not-sent",text+"；本次施放未发出");
            if (CombatTestSkillApproachUiCurrent) _ui.SetAdventureNotice(text, true);
        }
        if (!CombatTestAttackPlanner.CanPlan(state.CombatApproachReach) || _adventure.Map is not { } map ||
            !map.TryCombatTestAttackDestination(movement.Position, monster.Position, out var destination, state.CombatApproachReach))
        { Decline("无法安全靠近这个目标，请手动调整位置后施放所选技能。"); return; }
        if (!Current()) { Abandon(); return; }
        long before = _adventureSequence;
        MoveAdventure(destination);
        if (!Current()) { Abandon(); return; }
        if (_adventureSequence != before + 1 || _pendingAdventureMovement is not { Opcode: AdventureMovementOp.Move })
        { Decline("接近请求尚未发出，请等待位置同步。"); return; }
        if (!_combatTestSkillApproach.BeginExplicit(target, monster.Position, destination, choice, state.EquippedWeaponType,
            _adventureSequence, movement.PositionRevision, true, checked((long)Time.GetTicksMsec()), state.CombatApproachReach))
        { Decline("目标或所选技能已变化，请重新操作。"); return; }
        LocalCombatTestSkillRecord(record,"approaching","已请求靠近；等待位置停止确认，施放尚未发出");
        _combatTestSkillApproachChoice = choice; _combatTestSkillApproachLocalSequence = _adventureSequence;
        var notice = _ui.WriteOwnedAdventureNotice("已请求靠近以施放" + choice.Name + " " + choice.Level + "级一次；等待停止及位置确认，改换操作会放弃尚未发出的施放。");
        if (ReferenceEquals(_combatTestSkillApproachOwner, owner))
        {
            _combatTestSkillApproachNotice = notice;
            ProcessCombatTestSkillApproach();
        }
    }

    private void ProcessCombatTestSkillApproach()
    {
        if (_combatTestSkillApproachOwner is not { } owner ||
            !_combatTestSkillApproach.PendingAttack || _combatTestSkillApproachChoice is not { } choice) return;
        var target = _adventure?.SelectedCombatTestTarget;
        CombatTestMonsterSnapshot? monster = target is not null && CombatTestTargetCurrent(target, out var current) ? current : null;
        var skill = FindCombatTestLearnedSkill(choice.SkillId);
        bool skillCurrent = skill is { Supported: true } && choice.Level >= 1 &&
            choice.Level <= skill.Level && choice.Level <= skill.MaximumExecutableLevel;
        bool ownedMovePending = _pendingAdventureMovement is { Opcode: AdventureMovementOp.Move } &&
            _adventureSequence == _combatTestSkillApproachLocalSequence;
        bool foreign = CombatTestMutationPending || NpcApproachMutationBusy ||
            _pendingAdventureMovement is not null && !ownedMovePending ||
            _adventureSequence > _combatTestSkillApproachLocalSequence ||
            _pendingTravel is { Opcode: FactionTravelOp.Commit } ||
            _pathClient is { } path && PathOwnsInput && (path.Phase != PathClientPhase.Active || path.LastInputSequence != path.AuthorityInputSequence);
        bool context = CombatTestOwner && AdventureGameplayReady && CombatTestSkillApproachUiCurrent &&
            skillCurrent && _combatTestState is { Map: 105, Hp: > 0 };
        bool canCast = monster is not null && CanCastCombatTestSkill(choice.SkillId, choice.Level, out _) &&
            _adventureMovement is { } movement && _adventure?.Map is { } map &&
            map.IsWalkableSegment(new((float)movement.Position.X, (float)movement.Position.Z), new((float)monster.Position.X, (float)monster.Position.Z));
        if (!ReferenceEquals(_combatTestSkillApproachOwner, owner)) return;
        var result = _combatTestSkillApproach.Poll(monster is null ? null : target, monster?.Position ?? default,
            _adventureMovement, _combatTestState?.EquippedWeaponType ?? -1, context, !CombatTestSkillApproachUiCurrent,
            foreign, canCast, checked((long)Time.GetTicksMsec()), out var dispatch, _combatTestState?.CombatApproachReach);
        if (result == CombatTestAttackPoll.Retired)
            CancelCombatTestSkillApproach("skill_approach_retired");
        else if (result == CombatTestAttackPoll.Ready && dispatch is not null)
        {
            // Retire locally before the unchanged sender rechecks. Never re-arm
            // on an unknown outcome; never cancel an accepted server action.
            long record=_combatTestSkillApproachRecord;
            CancelCombatTestSkillApproach("skill_approach_dispatch");
            CastCombatTestSkill(dispatch.Choice.SkillId, dispatch.Choice.Level,record);
        }
    }
}
