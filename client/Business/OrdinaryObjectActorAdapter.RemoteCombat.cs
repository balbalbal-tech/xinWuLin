using Godot;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;
internal partial class OrdinaryObjectActorAdapter
{
    private MobileRemoteCombatEvent? _remotePreviewHeading;
    private Func<bool>? _remotePreviewHeadingCurrent;
    internal void BindRemoteCombatHeading(MobileRemoteCombatEvent receipt, Func<bool> current)
    { _remotePreviewHeading = receipt; _remotePreviewHeadingCurrent = current; }
    internal void ClearRemoteCombatHeading(long castId = 0)
    {
        if (castId != 0 && _remotePreviewHeading?.CastId != castId) return;
        _remotePreviewHeading = null; _remotePreviewHeadingCurrent = null;
    }
    private float? RemoteCombatHeading(New_OrdinaryRenderProjection value)
    {
        if (_remotePreviewHeading is not { } receipt || receipt.Caster.Guid != value.Guid) return null;
        if (_remotePreviewHeadingCurrent?.Invoke() != true || !scope.Current(receipt.Caster) ||
            !ReferenceEquals(receipt.Caster.CreationIdentity, receipt.CasterCreation) || value.Dead)
        { ClearRemoteCombatHeading(); return null; }
        // Adapter reconciliation runs every frame too. Apply the actual193
        // direction here so it cannot overwrite that action with old82 heading.
        return Mathf.RadToDeg(Mathf.Atan2(receipt.Direction.X, receipt.Direction.Z));
    }
    // Separate remote-player entry. Never broaden the Creature1183/Hero gates.
    internal ActorView? CurrentRemoteCombatActor(New_OrdinaryObject entry, object creation)
    {
        if (!Current() || scope.AdmissionPolicy != OrdinaryAdmissionPolicy.RemotePlayerV1 || !scope.Current(entry) ||
            !ReferenceEquals(entry.CreationIdentity, creation) || !shown.TryGetValue(entry.Guid, out var value) ||
            !ReferenceEquals(value.Entry, entry) || !ReferenceEquals(value.Creation, creation) ||
            value.Asset != OrdinaryAssetContract.Male1011 || !GodotObject.IsInstanceValid(value.Actor) ||
            value.Actor.IsQueuedForDeletion() || !value.Actor.IsVisibleInTree() || value.Actor.Dead) return null;
        return value.Actor;
    }
}
