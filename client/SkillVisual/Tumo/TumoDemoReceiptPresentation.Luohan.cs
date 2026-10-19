using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Tumo;

internal partial class TumoDemoReceiptPresentation
{
    private LuohanUnityVisuals? _luohan;
    private long _luohanEpoch, _luohanChant;
    private readonly Dictionary<long, Func<bool>> _luohanTargets = new();
    internal int LuohanImpactCount { get; private set; }
    internal int LuohanHitSoundCount => _luohan?.HitSoundCount ?? 0;
    internal int LuohanActiveCount => _luohan?.ActiveCount ?? 0;
    private LuohanUnityVisuals RequireLuohan()
    {
        if (_luohan is { } existing && Valid(existing)) return existing;
        var value = new LuohanUnityVisuals { AutomaticAdvance = false,
            ApplyWorldOrderCompatibility = true, ImpactPlacement = LuohanImpactPlacement.Humanoid };
        AddChild(value);
        if (!value.Activate(new(_casterId, checked(++_luohanEpoch), 0)))
            throw new InvalidOperationException("root_luohan_visual_context");
        return _luohan = value;
    }
    private void StartLuohanChant(long owner, long receipt)
    {
        var value = RequireLuohan(); _luohanChant = owner;
        if (!value.PlayChant(value.CurrentFence, owner, receipt, _caster!))
            throw new InvalidDataException("root_luohan_chant:" + value.Diagnostic);
    }
    private bool PlayLuohanImpact(long owner, long receipt, ActorView target, Func<bool> current)
    {
        // Caller already consumed one exact current-root176, including zero/miss.
        // The source module cannot infer a hit from animation or stage195.
        var value = RequireLuohan();
        if (!value.PlayImpact(value.CurrentFence, owner, receipt, _caster!, target))
            throw new InvalidDataException("root_luohan_hit:" + value.Diagnostic);
        _luohanTargets[owner] = current; LuohanImpactCount++; return true;
    }
    private void RetireLuohanChant()
    {
        if (_luohanChant > 0 && _luohan is { } value && GodotObject.IsInstanceValid(value))
            value.RetireChant(_luohanChant);
        _luohanChant = 0; // Normal197 leaves already confirmed sourceHit/audio tails.
    }
    private void AdvanceLuohan(double delta)
    {
        if (_luohan is not { } value || !Valid(value)) return;
        foreach (var entry in _luohanTargets.ToArray())
            if (!entry.Value()) { value.CancelCast(entry.Key); _luohanTargets.Remove(entry.Key); }
        value.Advance(delta);
        // Context has a bounded source event budget; expired target closures need
        // not outlive their actual1.5s visual. Clear all once no visual is alive.
        if (value.ActiveCount == 0) _luohanTargets.Clear();
    }
    private void ClearLuohan()
    {
        _luohanTargets.Clear(); _luohanChant = 0;
        var value = _luohan; _luohan = null;
        if (value is null || !GodotObject.IsInstanceValid(value)) return;
        value.Invalidate(); if (!value.IsQueuedForDeletion()) value.QueueFree();
    }
}
