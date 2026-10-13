using System.Collections.ObjectModel;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

namespace Jianxia2.Client.SkillVisual;

// Copies of actual server results, not fabricated single-target receipts.
internal sealed record CombatTestAreaTargetReceipt(long TargetId, int Generation, long Revision,
    string ModelPath, CombatTestCombatEvent Result)
{
    internal bool Died => Result.Kind == "AreaDamage" && Result.HpAfter == 0;
}

internal sealed partial class CombatTestVisualReceipts
{
    private bool TryConsumeArea(CombatTestViewBinding captured, CombatTestState state,
        CombatTestActionRequest command, CombatTestLearnedExecutionContext learned,
        CombatTestMonsterFrame before, CombatTestCombatEvent[] events, out CombatTestVisualBatch batch)
    {
        batch = null!;
        var combat = state.Combat!;
        if (command.SkillId != 2439 || learned.Skill.SourceClientSkillId != 11392 ||
            combat.Epoch != before.CombatEpoch || events[0].Kind != "Cast" || events[^1].Kind != "Completed")
            return Reject("invalid_area_visual_header");
        var cast = events[0];
        var main = before.Monsters.Single(m => m.EntityId == command.TargetId);
        if (cast.TargetId != main.EntityId || cast.TargetGeneration != main.Generation ||
            !Stationary(cast, "Cast", main.Hp, learned.BeforeHp) || learned.BeforeHp <= 0 ||
            cast.ManaBefore != learned.BeforeMana)
            return Reject("invalid_area_visual_cast");
        for (int i = 0; i < events.Length; i++)
        {
            var e = events[i];
            if (e.SkillId != command.SkillId || e.SkillLevel != command.SkillLevel ||
                e.EventId != cast.EventId + i || e.ServerTimeMs != cast.ServerTimeMs ||
                e.ServerTimeMs < 0 || e.ServerTimeMs > combat.ServerTimeMs ||
                e.ManaBefore != cast.ManaBefore || e.ManaAfter != state.Mana || e.ManaBefore < e.ManaAfter ||
                e.Damage < 0 || e.HpBefore < 0 || e.HpAfter < 0 || e.PlayerHpBefore < 0 || e.PlayerHpAfter < 0)
                return Reject("inconsistent_area_event_identity");
        }
        int next = 1;
        var results = new List<CombatTestAreaTargetReceipt>();
        var ids = new HashSet<long>();
        double priorDistance = -1; long priorId = -1;
        while (next < events.Length && events[next].Kind is "AreaDamage" or "AreaMiss")
        {
            var e = events[next++];
            var old = before.Monsters.SingleOrDefault(m => m.EntityId == e.TargetId);
            var after = combat.Monsters.SingleOrDefault(m => m.EntityId == e.TargetId);
            if (results.Count >= 3 || !ids.Add(e.TargetId) || old is not { Alive: true } || after is null ||
                old.Generation != e.TargetGeneration || after.Generation != old.Generation ||
                after.Revision != old.Revision + 1 || after.ModelResource != old.ModelResource ||
                after.Position != old.Position || after.MaxHp != old.MaxHp || after.Level != old.Level ||
                e.HpBefore != old.Hp || e.HpAfter != after.Hp ||
                e.PlayerHpBefore != cast.PlayerHpBefore || e.PlayerHpAfter != cast.PlayerHpBefore ||
                (e.Kind == "AreaDamage" ? e.Damage <= 0 || (long)e.HpBefore - e.HpAfter != e.Damage :
                    e.Damage != 0 || e.HpBefore != e.HpAfter))
                return Reject("invalid_area_target_life_or_result");
            var admitted = _projection.Frame!.Monsters.Single(m => m.EntityId == e.TargetId);
            if (admitted != (old with {Revision=old.Revision+1, Hp=e.HpAfter, Lifecycle=e.HpAfter==0?"dead":"alive"}))
                return Reject("area_target_metadata_changed");
            double dx = (double)old.Position.X-main.Position.X, dz = (double)old.Position.Z-main.Position.Z;
            double distance = dx*dx+dz*dz;
            if (results.Count == 0 ? e.TargetId != command.TargetId :
                distance > 36 || distance < priorDistance || distance == priorDistance && e.TargetId <= priorId)
                return Reject("invalid_area_main_radius_or_order");
            if (results.Count > 0) { priorDistance = distance; priorId = e.TargetId; }
            results.Add(new(e.TargetId, e.TargetGeneration, after.Revision, old.ModelPath, e));
        }
        if (results.Count == 0) return Reject("missing_area_results");
        // The complete atomic snapshot is the target-set witness. Any changed
        // life/revision/HP without a corresponding result is a missing receipt.
        // We deliberately do not invent client LOS or independently select NPCs.
        foreach (var old in before.Monsters)
        {
            if (ids.Contains(old.EntityId)) continue;
            var after = _projection.Frame!.Monsters.SingleOrDefault(m => m.EntityId == old.EntityId);
            if (after != old) return Reject("area_snapshot_has_unreceipted_target_change");
        }
        if (before.Monsters.Count != combat.Monsters.Count) return Reject("area_population_changed");
        int mainHp = results[0].Result.HpAfter, playerHp = cast.PlayerHpBefore;
        bool IsMain(CombatTestCombatEvent e) => e.TargetId == command.TargetId && e.TargetGeneration == command.TargetGeneration;
        if (next < events.Length && events[next].Kind is "Retaliation" or "PlayerDeath")
        {
            var e = events[next++];
            if (!IsMain(e) || mainHp <= 0 || e.HpBefore != mainHp || e.HpAfter != mainHp ||
                e.PlayerHpBefore != playerHp || e.Damage <= 0 || (long)playerHp-e.PlayerHpAfter != e.Damage ||
                (e.PlayerHpAfter == 0 ? e.Kind != "PlayerDeath" : e.Kind != "Retaliation"))
                return Reject("invalid_area_retaliation");
            playerHp = e.PlayerHpAfter;
        }
        if (next != events.Length-1 || !IsMain(events[next]) || state.Hp != playerHp ||
            !Stationary(events[next], "Completed", mainHp, playerHp))
            return Reject("incomplete_area_visual_sequence");
        batch = new(captured, combat.Epoch, command.OperationId, command.SkillId, command.SkillLevel,
            main.EntityId, main.Generation, results[0].Revision, main.ModelPath,
            new ReadOnlyCollection<CombatTestCombatEvent>(events))
        { SourceClientSkillId = learned.Skill.SourceClientSkillId, ExecutionKind = learned.Skill.ExecutionKind,
            AreaTargets = results.AsReadOnly() };
        Diagnostic = "current_saved_area_pulse_visual_batch";
        return true;
    }
}
