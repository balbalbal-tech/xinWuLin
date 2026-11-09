namespace Jianxia2.Client.World;
public partial class MapLoader
{
    // Bind only the currently loaded, source-identity-validated sampler. Reference
    // identity rejects unload/reload even when the new map has the same numeric ID.
    // ownerCurrent must check the caller's existing selected connection/map epoch.
    internal SourceActorGroundPlacement BindActorGroundPlacement(Godot.Node3D actorParent, System.Func<bool> ownerCurrent)
    {
        System.ArgumentNullException.ThrowIfNull(ownerCurrent);
        var ground=_sourceGround??throw new System.InvalidOperationException("actor_ground_not_loaded");
        int mapId=MapId;
        return new(this,actorParent,ground,()=>MapId==mapId&&System.Object.ReferenceEquals(_sourceGround,ground)&&ownerCurrent());
    }
}
