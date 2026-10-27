using Godot;
namespace Jianxia2.Client.World;

// NEW configured-world display budget. This owns no gameplay or actor processing.
internal sealed class ConfiguredIdleAnimationBudget
{
    private readonly Plane[] _planes = new Plane[6];
    private ulong _frame;
    private bool _valid;
    internal void Invalidate() => _valid = false;
    internal void Refresh(bool current, Camera3D? camera)
    {
        _valid = false;
        if (!current || camera is null || !GodotObject.IsInstanceValid(camera) ||
            !camera.IsInsideTree() || !camera.Current) return;
        var planes = camera.GetFrustum();
        if (planes.Count != 6) return;
        for (int i = 0; i < 6; i++)
        {
            var p = planes[i];
            if (!p.Normal.IsFinite() || !float.IsFinite(p.D) || Mathf.Abs(p.Normal.LengthSquared() - 1) > .001f) return;
            _planes[i] = p;
        }
        _frame = Engine.GetProcessFrames(); _valid = true;
    }
    internal bool Outside(Vector3 center, float radius, bool alreadyPaused)
    {
        if (!_valid || _frame != Engine.GetProcessFrames() || !center.IsFinite() ||
            !float.IsFinite(radius) || radius <= 0) return false;
        // Larger exit margin and a timed dwell prevent edge chatter. Resume uses
        // the smaller, still conservative margin, before any body enters view.
        float margin = alreadyPaused ? .35f : .75f;
        foreach (var plane in _planes)
            if (plane.DistanceTo(center) > radius + margin) return true;
        return false;
    }
}
