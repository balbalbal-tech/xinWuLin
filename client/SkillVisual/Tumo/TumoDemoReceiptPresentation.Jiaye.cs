using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Tumo;

internal partial class TumoDemoReceiptPresentation
{
    private JiayeUnityVisuals? _jiaye;
    private long _jiayeEpoch, _jiayeChant;
    private readonly Dictionary<long, Func<bool>> _jiayeTargets = new();
    internal int JiayeImpactCount { get; private set; }
    internal int JiayeHitSoundCount => _jiaye?.HitSoundCount ?? 0;
    internal int JiayeActiveCount => _jiaye?.ActiveCount ?? 0;
    private JiayeUnityVisuals RequireJiaye()
    {
        if (_jiaye is { } existing && Valid(existing)) return existing;
        var value = new JiayeUnityVisuals { AutomaticAdvance = false,
            ApplyWorldOrderCompatibility = true, ImpactPlacement = JiayeImpactPlacement.Humanoid };
        AddChild(value);
        if (!value.Activate(new(_casterId, checked(++_jiayeEpoch), 0)))
            throw new InvalidOperationException("root_jiaye_visual_context");
        return _jiaye = value;
    }
    private void StartJiayeChant(long owner, long receipt)
    {
        var value = RequireJiaye(); _jiayeChant = owner;
        if (!value.PlayChant(value.CurrentFence, owner, receipt, _caster!))
            throw new InvalidDataException("root_jiaye_chant:" + value.Diagnostic);
    }
    private bool PlayJiayeImpact(long owner, long receipt, ActorView target, Func<bool> current)
    {
        // Caller already consumed one exact current-root176, including zero/miss.
        // The source module cannot infer a hit from animation or stage195.
        var value = RequireJiaye();
        if (!value.PlayImpact(value.CurrentFence, owner, receipt, _caster!, target))
            throw new InvalidDataException("root_jiaye_hit:" + value.Diagnostic);
        _jiayeTargets[owner] = current; JiayeImpactCount++; return true;
    }
    private void RetireJiayeChant()
    {
        if (_jiayeChant > 0 && _jiaye is { } value && GodotObject.IsInstanceValid(value))
            value.RetireChant(_jiayeChant);
        _jiayeChant = 0; // Normal197 leaves already confirmed sourceHit/audio tails.
    }
    private void AdvanceJiaye(double delta)
    {
        if (_jiaye is not { } value || !Valid(value)) return;
        foreach (var entry in _jiayeTargets.ToArray())
            if (!entry.Value()) { value.CancelCast(entry.Key); _jiayeTargets.Remove(entry.Key); }
        value.Advance(delta);
        // Context has a bounded source event budget; expired target closures need
        // not outlive their actual1.5s visual. Clear all once no visual is alive.
        if (value.ActiveCount == 0) _jiayeTargets.Clear();
    }
    private void ClearJiaye()
    {
        _jiayeTargets.Clear(); _jiayeChant = 0;
        var value = _jiaye; _jiaye = null;
        if (value is null || !GodotObject.IsInstanceValid(value)) return;
        value.Invalidate(); if (!value.IsQueuedForDeletion()) value.QueueFree();
    }
}
