using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.SkillVisual;

// Read-only dispatch of already-admitted remote receipts. The two original
// resources have separate owners; changing skill never relabels a live hit tail.
public partial class RemoteCombatUnityVisuals : Node
{
    private LuohanUnityVisuals? _luohan;
    private JiayeUnityVisuals? _jiaye;
    private SkillVisualFence _fence;
    private bool _enabled;
    public int ActiveCount => (_luohan?.ActiveCount ?? 0) + (_jiaye?.ActiveCount ?? 0);
    public string Diagnostic { get; private set; } = "inactive";
    public bool Activate(SkillVisualFence fence)
    {
        _luohan ??= new LuohanUnityVisuals { ApplyWorldOrderCompatibility = true, ImpactPlacement = LuohanImpactPlacement.Humanoid };
        _jiaye ??= new JiayeUnityVisuals { ApplyWorldOrderCompatibility = true, ImpactPlacement = JiayeImpactPlacement.Humanoid };
        if (_luohan.GetParent() is null) AddChild(_luohan);
        if (_jiaye.GetParent() is null) AddChild(_jiaye);
        _enabled = _luohan.Activate(fence) && _jiaye.Activate(fence);
        if (!_enabled) { Invalidate(); return false; }
        _fence = fence; Diagnostic = "ready"; return true;
    }
    private bool Admit(uint display, SkillVisualFence fence, int nodes)
    {
        if (!_enabled || fence != _fence || display is not (11069 or 11070))
        { Diagnostic = "stale_or_unsupported_remote_visual"; return false; }
        // Preserve the pre-extension total live-node bound across both renderers.
        if (ActiveCount + nodes > LuohanUnityVisuals.MaximumActiveVisuals)
        { Diagnostic = "visual_capacity"; return false; }
        return true;
    }
    public bool PlayChant(uint display, SkillVisualFence fence, long cast, long sequence, ActorView caster)
    {
        if (!Admit(display, fence, 1)) return false;
        bool accepted = display == 11070 ? _jiaye!.PlayChant(fence, cast, sequence, caster) : _luohan!.PlayChant(fence, cast, sequence, caster);
        Diagnostic = display == 11070 ? _jiaye!.Diagnostic : _luohan!.Diagnostic; return accepted;
    }
    public bool PlayImpact(uint display, SkillVisualFence fence, long cast, long sequence, ActorView caster, ActorView target)
    {
        if (!Admit(display, fence, 2)) return false;
        bool accepted = display == 11070 ? _jiaye!.PlayImpact(fence, cast, sequence, caster, target) : _luohan!.PlayImpact(fence, cast, sequence, caster, target);
        Diagnostic = display == 11070 ? _jiaye!.Diagnostic : _luohan!.Diagnostic; return accepted;
    }
    public void CancelCast(uint display, long cast)
    { if (display == 11070) _jiaye?.CancelCast(cast); else if (display == 11069) _luohan?.CancelCast(cast); }
    internal void RetireChant(uint display, long cast)
    { if (display == 11070) _jiaye?.RetireChant(cast); else if (display == 11069) _luohan?.RetireChant(cast); }
    public void Invalidate()
    { _luohan?.Invalidate(); _jiaye?.Invalidate(); _enabled = false; Diagnostic = "retired_context"; }
    public override void _ExitTree() => Invalidate();
}
