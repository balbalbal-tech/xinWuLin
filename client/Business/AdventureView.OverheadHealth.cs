namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private (CombatTestViewBinding Binding, long Revision, int Hp, int MaxHp)? _combatOverheadSelf;

    private void SyncOverheadSelfHealth()
    {
        if (_player is not { } actor || _binding is not { } binding) return;
        if (_self is { } self && self.CharacterId == binding.Character && self.CharacterGeneration == binding.Generation)
            actor.SetOverheadHealth(binding.Generation, self.Revision, self.Hp, self.MaxHp);
        // CombatTest and World share canonical PlayerRevision. A later saved
        // combat receipt cannot be overwritten by an older movement/World poll.
        if (_combatOverheadSelf is { } combat && combat.Binding == CurrentCombatViewBinding())
            actor.SetOverheadHealth(binding.Generation, combat.Revision, combat.Hp, combat.MaxHp);
    }
}
