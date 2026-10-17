namespace Jianxia2.Client.World;

public partial class ActorView
{
    // Called only by the mobile movement consumer. A server-confirmed original
    // skill sampler owns facing until it ends; real movement retires that hold.
    // This never moves the actor or changes any server combat resource.
    internal void SetMobileMotionHeading(float degrees, bool moving)
    {
        if (moving) { _sourceSkillAnimation?.Stop(); _fuhuSkillAnimation?.Stop(); _wenshuSkillAnimation?.Stop(); _weituoSkillAnimation?.Stop(); _zhanmoSkillAnimation?.Stop(); }
        if (!Dead && SourceSkillHoldsAnimation) return;
        SetSourceHeading(degrees);
    }
}
