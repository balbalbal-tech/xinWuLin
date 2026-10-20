using Godot;
using Jianxia2.Client.World;

namespace Jianxia2.Client.SkillVisual.Tumo;

internal partial class TumoDemoReceiptPresentation
{
    private SourceSpellEffects? _bladeBasicImpacts;
    private sealed record BladeImpactLease(long Handle, ActorView Target, Func<bool> Current);
    private readonly Dictionary<long, BladeImpactLease> _bladeBasicImpactOwners = new();
    internal int BladeBasicImpactCount { get; private set; }
    internal int BladeBasicActiveImpactCount => _bladeBasicImpacts?.ActiveEffectCount ?? 0;
    internal int BladeBasicVisibleParticleCount => _bladeBasicImpacts?.VisibleParticleCount ?? 0;
    internal string BladeBasicImpactDiagnostic { get; private set; } = "waiting_for_actual176";

    // Only the admitted, nonzero actual176 caller enters here. Source11017's
    // sfx_d_hit|1 is not a Cast195 effect, an inferred hit or a missile proxy.
    private bool PlayBladeBasicImpact(long owner, ActorView target, Func<bool> current)
    {
        try
        {
            if (_bladeBasicImpacts is not { } effects || !Valid(effects))
            {
                effects = new SourceSpellEffects { AutomaticAdvance = false };
                AddChild(effects); _bladeBasicImpacts = effects;
                effects.Released += (handle, _) =>
                {
                    foreach (var pair in _bladeBasicImpactOwners.Where(p => p.Value.Handle == handle).ToArray())
                        _bladeBasicImpactOwners.Remove(pair.Key);
                };
            }
            var socket = target.ResolveSourceSocket("$hit/1");
            long handle = effects.PlayImpact(11017, owner, _casterId, target.EntityId, socket);
            if (handle <= 0)
                throw new InvalidDataException(effects.LastDiagnostic);
            _bladeBasicImpactOwners.Add(owner, new(handle, target, current));
            BladeBasicImpactCount++;
            BladeBasicImpactDiagnostic = "actual176_original_sfx_d_hit_five_layers";
            return true;
        }
        catch (Exception error)
        {
            // Optional original VFX failure must not suppress the damage sound,
            // numbers, hurt or authoritative life transition.
            BladeBasicImpactDiagnostic = "blade_basic_hit_unavailable_once:" + error.GetType().Name + ":" + error.Message;
            GD.PushWarning(BladeBasicImpactDiagnostic);
            return false;
        }
    }
    private void AdvanceBladeBasicImpacts(double delta)
    {
        if (_bladeBasicImpacts is not { } effects || !Valid(effects)) return;
        foreach (var pair in _bladeBasicImpactOwners.ToArray())
            if (!Valid(pair.Value.Target) || !pair.Value.Current())
                effects.Stop(pair.Value.Handle);
        effects.Advance(delta);
    }
    private void CancelBladeBasicImpact(long owner)
    {
        if (_bladeBasicImpacts is { } effects && Valid(effects) &&
            _bladeBasicImpactOwners.TryGetValue(owner, out var lease))
            effects.Stop(lease.Handle);
    }
    private void ClearBladeBasicImpacts()
    {
        var effects = _bladeBasicImpacts; _bladeBasicImpacts = null;
        _bladeBasicImpactOwners.Clear();
        if (effects is null || !GodotObject.IsInstanceValid(effects)) return;
        effects.Clear();
        if (!effects.IsQueuedForDeletion()) effects.QueueFree();
    }
}
