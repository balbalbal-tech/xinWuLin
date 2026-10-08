using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // NEW client intent, never a position/quest authority. Original MoveToAction
    // invokes NPC OnClick only after successful arrival; the rebuilt navigation
    // and semantic NPC bindings remain the existing NEW replacement policies.
    private NpcApproachIntent? _npcApproach;
    private sealed record NpcApproachIntent(string Key, uint Character, int Generation,
        long Epoch, long Connection, long Authentication, string Session, int GsMap, int ClientMap, long Sequence, Vec3 Destination);
    private bool NpcApproachForeignBusy => _pendingStarterStory is not null || _pendingStarterTraining is not null ||
        _pendingNoviceHunting is not null || _pendingOrdinaryGrowth is not null || _pendingOrdinaryStorage is not null ||
        _pendingOrdinaryCrafting is not null || _ordinaryCraftingState?.Pending is not null ||
        _pendingOrdinaryCombat is not null || _pendingActiveSkill is not null || _pendingCombatSkill is not null;
    private bool NpcApproachMutationBusy =>
        _pendingStarterStory is { Opcode: not (StarterStoryOp.StateRequest or StarterStoryOp.Open) } ||
        _pendingStarterTraining is { Opcode: not StarterTrainingOp.StateRequest } ||
        _pendingNoviceHunting is { Opcode: not NoviceHuntingOp.StateRequest } ||
        _pendingOrdinaryGrowth is { Opcode: not OrdinaryGrowthOp.StateRequest } ||
        _pendingOrdinaryStorage is { Opcode: not OrdinaryStorageOp.Open } ||
        _pendingOrdinaryCrafting is { Opcode: not OrdinaryCraftingOp.StateRequest } || _ordinaryCraftingState?.Pending is not null ||
        _pendingOrdinaryCombat is { Opcode: not OrdinaryCombatOp.StateRequest } || _pendingActiveSkill is { Opcode: not ActiveSkillOp.StateRequest } || _pendingCombatSkill is { Opcode: not CombatSkillOp.StateRequest };
    private void CancelNpcApproach()
    {
        if (_npcApproach is not null && _ui?.Page == "adventure") _ui.SetAdventureNotice("已取消自动交谈");
        _npcApproach = null;
    }
    private void ApproachStarterNpc(string key)
    {
        if (_npcApproach is { } previous && previous.Key != key) CancelNpcApproach();
        if (!_inAdventure || !_authenticated || _leaving || _ui.Page != "adventure" || _ui.ModalOpen ||
            NpcApproachMutationBusy || _pendingStarterStory is not null || _pendingAdventureMovement is not null ||
            _adventureMovement is not { Saved: true } movement || _cachedBusinessState is not { } actor ||
            actor.CharacterId != _selected || actor.Generation != movement.CharacterGeneration) return;
        var npc = _adventureWorld?.Npcs.SingleOrDefault(n => n.Key == key && n.InteractionImplemented);
        if (npc is null) return;
        if (npc.CanContact && !movement.Moving) { CancelNpcApproach(); OpenStarterNpc(key); return; }
        if (!CanSendAdventureMovement(AdventureMovementOp.Move)) return;
        MoveAdventure(npc.Position);
        if (_pendingAdventureMovement is not { Opcode: AdventureMovementOp.Move }) return;
        _npcApproach = new(key, _selected, actor.Generation, _adventureEpoch, _connectionGeneration,
            _authenticationGeneration, movement.Session, movement.GsMap, movement.ClientMap, _adventureSequence, npc.Position);
        _ui.SetAdventureNotice("正在走向" + npc.Name + "，到达后交谈 · 空格取消");
    }
    private void ProcessNpcApproach()
    {
        if (_npcApproach is not { } intent) return;
        if (!_inAdventure || !_authenticated || _leaving || _ui.Page != "adventure" || _ui.ModalOpen ||
            intent.Character != _selected || intent.Generation != _cachedBusinessState?.Generation ||
            intent.Epoch != _adventureEpoch || intent.Connection != _connectionGeneration ||
            intent.Authentication != _authenticationGeneration || _adventureMovement is not { } movement ||
            intent.Session != movement.Session || intent.GsMap != movement.GsMap || intent.ClientMap != movement.ClientMap || movement.LastSequence > intent.Sequence || NpcApproachMutationBusy)
        { CancelNpcApproach(); return; }
        if (_pendingAdventureMovement is not null || movement.LastSequence < intent.Sequence) return;
        if (movement.Code.Length > 0)
        { CancelNpcApproach(); return; }
        // Background read-only growth/world synchronization is common during walking.
        // Wait for it; it must not revoke the user's destination like a mutation.
        if (movement.Moving || !movement.Saved || NpcApproachForeignBusy) return;
        // Contact flags from an older world poll cannot prove arrival. Wait for
        // the world snapshot at this exact saved movement revision and sequence.
        if (_adventureWorld?.Movement is not { } worldMovement || worldMovement.Session != intent.Session ||
            worldMovement.CharacterId != intent.Character || worldMovement.CharacterGeneration != intent.Generation ||
            worldMovement.GsMap != intent.GsMap || worldMovement.ClientMap != intent.ClientMap ||
            worldMovement.PositionRevision != movement.PositionRevision || worldMovement.LastSequence != intent.Sequence ||
            worldMovement.Position != movement.Position || worldMovement.Moving || !worldMovement.Saved) return;
        var npc = _adventureWorld.Npcs.SingleOrDefault(n => n.Key == intent.Key && n.InteractionImplemented);
        CancelNpcApproach();
        if (npc is null || !npc.CanContact || npc.Position != intent.Destination)
        { _ui.SetAdventureNotice("尚未走到对方身旁，请重新选择路线"); return; }
        // A fresh State→Open still performs server ownership, contact and revision
        // checks. No accept/finish, purchase or other mutation is auto-selected.
        _ui.SetAdventureNotice("已走到" + npc.Name + "身旁");
        OpenStarterNpc(intent.Key);
    }
}
