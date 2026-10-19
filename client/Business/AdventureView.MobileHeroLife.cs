using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private MobileBootstrapClient? _mobileHeroLifeOwner;
    internal string MobileHeroLifeVisualDiagnostic { get; private set; } = "inactive";
    internal void ClearMobileHeroLife()
    { _mobileHeroLifeOwner = null; MobileHeroLifeVisualDiagnostic = "retired"; }

    private bool MobileHeroRenderedDead(MobileHeroPresentation hero)
    {
        if (_mobileHeroLifeOwner is not { HeroLifeEnabled: true } owner ||
            !ReferenceEquals(owner.Presentation.Hero, hero) || !ReferenceEquals(owner.Presentation.Map, _mobileMap)) return hero.IsDead;
        var life = owner.HeroLife;
        if (!ReferenceEquals(life.HeroCreation, hero)) return hero.IsDead;
        return life.State switch
        {
            MobileHeroLifeState.Dead or MobileHeroLifeState.Reviving or MobileHeroLifeState.AwaitingHealth => true,
            MobileHeroLifeState.Alive => false,
            _ => hero.IsDead
        };
    }

    internal void ApplyMobileHeroLife(MobileBootstrapClient owner)
    {
        if (!owner.HeroLifeEnabled || !ReferenceEquals(owner.Presentation.Map, _mobileMap) ||
            _mobileBinding is not { } binding || !MobileCurrent(binding))
        { ClearMobileHeroLife(); return; }
        _mobileHeroLifeOwner = owner;
        if (!HeroReady || _player is null || _mobileSnapshot?.Hero is not { } hero ||
            !ReferenceEquals(owner.Presentation.Hero, hero) || !ReferenceEquals(owner.HeroLife.HeroCreation, hero) ||
            !_mobileActorCreations.TryGetValue(hero.Guid, out var creation) || !ReferenceEquals(creation, hero)) return;
        bool dead = MobileHeroRenderedDead(hero);
        if (dead) { ClearMobileCombatVisual(); ClearMobileTumoOwnerVisual(); }
        // The only revive pose is the original standing/idle track.172 alone is
        // insufficient: the facade remains dead until current-request positive85.
        _player.ApplyMobileHeroLifePose(dead);
        MobileHeroLifeVisualDiagnostic = dead ? "actual_hero_death_original_track" : "actual_hero_alive_original_idle";
    }
}
