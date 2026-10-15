namespace Jianxia2.Client.Business;

internal partial class AdventureView
{
    private void SyncMobileSelfHealth()
    {
        if (_mobileBinding is not { } binding || !MobileCurrent(binding) || !HeroReady ||
            _player is not { } actor || _mobileSnapshot is not { Entered: true, Hero: { } hero } snapshot ||
            hero.Guid != binding.HeroGuid || hero.InstanceGuid != binding.InstanceGuid ||
            !_mobileActors.TryGetValue(binding.HeroGuid, out var current) || !ReferenceEquals(current, actor) ||
            !_mobileActorCreations.TryGetValue(binding.HeroGuid, out var creation) ||
            !snapshot.ContainsCreation(binding.HeroGuid, creation)) return;

        // The committed snapshot already selects this creation's actual82/85
        // values. No legacy combat receipt or remote percentage feeds self HP.
        if (snapshot.CurrentHp is not { } hp || snapshot.CurrentMaxHp is not { } maximum ||
            hp < 0 || hp > int.MaxValue || maximum <= 0 || maximum > int.MaxValue)
        {
            if (actor.OverheadHealth is { } unavailable)
            { unavailable.Visible = false; unavailable.SetProcess(false); }
            return;
        }
        int drawHp = (int)Math.Min(hp, maximum), drawMaximum = (int)maximum;
        var state = actor.OverheadHealth?.State;
        long revision = state?.Revision ?? -1;
        if (state is null || state.Hp != drawHp || state.MaxHp != drawMaximum)
            revision = checked(revision + 1);
        // Receipt1 is local to this Actor, whose actual view/creation identity
        // is checked above. Equal values also resume after a MaxHP0 interval.
        if (actor.SetOverheadHealth(1, revision, drawHp, drawMaximum))
            actor.OverheadHealth!.SetProcess(true);
    }
}
