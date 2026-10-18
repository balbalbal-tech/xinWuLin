namespace Jianxia2.Client.World;

public partial class ActorView
{
    // NEW local presentation ownership, admitted only by the blade193 adapter.
    // A route's cached idle tangent cannot undo the already confirmed cast turn.
    private object? _mobileBladeIdleHeadingOwner;
    internal void SetMobileBladeIdleHeading(object owner, float degrees)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if (Dead) return;
        SetSourceHeading(degrees);
        _mobileBladeIdleHeadingOwner = owner;
    }
    internal void ClearMobileBladeIdleHeading(object owner)
    {
        if (ReferenceEquals(_mobileBladeIdleHeadingOwner, owner)) _mobileBladeIdleHeadingOwner = null;
    }

    // Called only by the mobile movement consumer. A server-confirmed original
    // skill sampler owns facing until it ends; real movement retires that hold.
    // This never moves the actor or changes any server combat resource.
    internal void SetMobileMotionHeading(float degrees, bool moving)
    {
        if (moving) { _mobileBladeIdleHeadingOwner = null; _sourceSkillAnimation?.Stop(); _fuhuSkillAnimation?.Stop(); _wenshuSkillAnimation?.Stop(); _weituoSkillAnimation?.Stop(); _zhanmoSkillAnimation?.Stop(); }
        if (!Dead && (SourceSkillHoldsAnimation || _mobileBladeIdleHeadingOwner is not null)) return;
        SetSourceHeading(degrees);
    }
}
