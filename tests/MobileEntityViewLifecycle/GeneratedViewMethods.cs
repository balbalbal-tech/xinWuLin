using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;
internal partial class AdventureView
{
    private void ReconcileMobileActors()
    {
        if (!GeometryReady || _mobileBinding is not { } binding || _mobileSnapshot is not { } snapshot) return;
        var live = new HashSet<ObjGuid>();
        // Entered is committed only by42. The Hero projection is committed only
        // by82 for that exact full HeroGuid and instance.44 never creates it.
        if (snapshot.Entered)
        {
            if (snapshot.Hero is { } hero) live.Add(hero.Guid);
            foreach (var npc in snapshot.Npcs.Values) live.Add(npc.Guid);
        }
        foreach (var guid in _mobileActorLoads.Keys.Where(guid => !live.Contains(guid) || !snapshot.ContainsCreation(guid, _mobileActorLoads[guid].Projection)).ToArray())
        { var old = _mobileActorLoads[guid]; _mobileActorLoads.Remove(guid); old.Cancellation.Cancel(); }
        foreach (var guid in _mobileActors.Keys.Where(guid => !live.Contains(guid) || !_mobileActorCreations.TryGetValue(guid, out var creation) || !snapshot.ContainsCreation(guid, creation)).ToArray())
        {
            var actor = _mobileActors[guid]; _mobileActors.Remove(guid); _mobileActorCreations.Remove(guid);
            if (ReferenceEquals(actor, _player)) _player = null;
            ReleaseScene(actor);
        }
        if (!snapshot.Entered) return;
        if (snapshot.Hero is { } player) EnsureMobileActor(binding, player.Guid, player);
        foreach (var npc in snapshot.Npcs.Values)
        { _mobileNpcSeen = true; EnsureMobileActor(binding, npc.Guid, npc); }
    }

    private void EnsureMobileActor(MobileBootstrapViewBinding binding, ObjGuid guid, object projection)
    {
        if (_mobileActors.ContainsKey(guid) || _mobileActorLoads.ContainsKey(guid)) return;
        var pending = new MobileActorLoad(new CancellationTokenSource(), projection);
        _mobileActorLoads.Add(guid, pending); _activeLoads++;
        _ = LoadMobileActor(binding, guid, pending, ProjectSettings.GlobalizePath("res://"));
    }

    private bool MobileActorCurrent(MobileBootstrapViewBinding binding, ObjGuid guid, MobileActorLoad pending) =>
        MobileCurrent(binding) && GeometryReady && _mobileActorLoads.TryGetValue(guid, out var current) &&
        ReferenceEquals(current, pending) && _mobileSnapshot is { Entered: true } snapshot &&
        (pending.Projection is not MobileHeroPresentation || guid == binding.HeroGuid) &&
        snapshot.ContainsCreation(guid, pending.Projection);

    private void HandleActorFailureForTest(MobileBootstrapViewBinding binding, ObjGuid guid, MobileActorLoad pending, Exception error) {

            // An obsolete asset task may fail without observing cancellation.
            // Only the still-current creation may fail this map presentation.
            if (MobileActorCurrent(binding, guid, pending))
                FailMobilePresentation(binding, "mobile_actor_failed", error);
        
}
}
