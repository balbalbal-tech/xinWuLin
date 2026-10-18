using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private MobileBootstrapClient? _mobileRetaliationOwner;
    private long _mobileRetaliationLastSequence;
    internal string MobileRetaliationVisualDiagnostic { get; private set; } = "inactive";

    internal void ClearMobileCombatRetaliation()
    {
        _mobileRetaliationOwner = null; _mobileRetaliationLastSequence = 0;
        MobileRetaliationVisualDiagnostic = "retired";
    }

    internal bool ObserveMobileCombatRetaliation(MobileBootstrapClient owner, MobileCombatRetaliationEvent receipt)
    {
        if (!ReferenceEquals(_mobileRetaliationOwner, owner))
        { _mobileRetaliationOwner = owner; _mobileRetaliationLastSequence = 0; }
        if (receipt.Sequence <= _mobileRetaliationLastSequence) return false;
        _mobileRetaliationLastSequence = receipt.Sequence;
        if (!HeroReady || _player is null || _held is null ||
            _mobileBinding is not { } binding || !MobileCurrent(binding) || !owner.CanUseCombatRetaliation ||
            receipt.ScopeEpoch != binding.ScopeEpoch || receipt.SkillId != 0 || receipt.Damage < 0 || receipt.FinalHp < 0 ||
            (receipt.FinalHp == 0 && (!owner.EnableCombatRevive || !_player.Dead ||
                receipt.HeroDeathIdentity is null || !ReferenceEquals(receipt.HeroDeathIdentity, owner.HeroLife.DeathIdentity) ||
                owner.HeroLife.State is not (MobileHeroLifeState.Dead or MobileHeroLifeState.Reviving or MobileHeroLifeState.AwaitingHealth))) || (_player.Dead && receipt.FinalHp != 0) ||
            owner.Presentation.Hero is not { } hero || hero.Guid != receipt.HeroGuid ||
            !ReferenceEquals(hero, receipt.HeroCreation) || _player.EntityId != hero.Guid.Uid ||
            owner.OrdinaryScope is not { } scope || scope.Instance.MapId != 8 || ordinaryObjects is null ||
            !ReferenceEquals(ordinaryObjects.Scope, scope) || !scope.Current(receipt.Attacker) ||
            !scope.AllowsCreature(receipt.Attacker.Guid) ||
            scope.Project(receipt.Attacker).Asset != OrdinaryAssetContract.Creature1183 ||
            !ReferenceEquals(receipt.Attacker.CreationIdentity, receipt.AttackerCreation) ||
            !ReferenceEquals(receipt.Attacker.DeathIdentity, receipt.AttackerDeath) ||
            receipt.Attacker.Snapshot().Body.Unit.IsDead ||
            ordinaryObjects.CurrentCombatActor(receipt.Attacker, receipt.AttackerCreation) is not { Dead: false } attacker)
        { MobileRetaliationVisualDiagnostic = "retaliation_source_actor_unavailable"; return false; }

        var errors = new List<string>();
        // NEW completion-time feedback from an actual176, not a fabricated195
        // or an assertion about original701 cast timing. Preserve received facing:
        // this message contains no direction and cannot authorize a new heading.
        try { attacker.PlayMobileRetaliationAction(attacker: true); }
        catch (Exception error) { errors.Add("attack:" + error.GetType().Name + ":" + error.Message); }
        if (receipt.Damage > 0 && receipt.FinalHp > 0 && !_player.Dead)
        {
            try { _player.PlayMobileRetaliationAction(attacker: false); }
            catch (Exception error) { errors.Add("hurt:" + error.GetType().Name + ":" + error.Message); }
        }
        // No HP assignment, damage prediction, impact FX, sound or player death.
        MobileRetaliationVisualDiagnostic = errors.Count == 0 ? (receipt.FinalHp == 0 ?
            "actual176_NEW_completion_attack_hero_death_preserved" : "actual176_NEW_completion_attack_and_positive_damage_hurt") :
            "original_retaliation_visual_failed:" + string.Join(";", errors);
        if (errors.Count > 0) GD.PushWarning(MobileRetaliationVisualDiagnostic);
        return true;
    }
}
