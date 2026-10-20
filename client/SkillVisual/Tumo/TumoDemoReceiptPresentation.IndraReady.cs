using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Indra;

namespace Jianxia2.Client.SkillVisual.Tumo;

// Group-exclusive partial. Common hooks are deliberately delivered separately,
// not patched into the current batch's frozen/test-running controller.
internal partial class TumoDemoReceiptPresentation
{
    private IndraReadySourceData? _indraReadySource;
    private readonly Dictionary<long, IndraReadyEffect> _indraReady = new();
    internal int IndraReadyStartCount { get; private set; }
    internal int IndraReadyActiveCount => _indraReady.Count(x => Valid(x.Value) && !x.Value.Finished);
    internal int IndraReadyVisibleParticleCount => _indraReady.Values.Sum(x => Valid(x) ? x.VisibleParticleCount : 0);
    internal string IndraReadyDiagnostic { get; private set; } = "waiting_for_actual193";
    private void StartIndraReady(long owner)
    {
        IndraReadyEffect? effect = null;
        try
        {
            if (!CurrentCaster || _indraReady.Count >= 8 || _indraReady.ContainsKey(owner))
                throw new InvalidDataException("indra_ready_owner_capacity");
            _indraReadySource ??= IndraReadySourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                IndraReadySourceData.Root + IndraReadySourceData.Profile, default, 100_000));
            effect = new IndraReadyEffect(); AddChild(effect);
            // Explicit NEW reproducible presentation seed. Never a combat PRNG
            // draw, source Unity autoRandomSeed reconstruction or damage trigger.
            effect.Initialize(_caster!, _indraReadySource, owner, 51002008u);
            _indraReady.Add(owner, effect); IndraReadyStartCount++;
            IndraReadyDiagnostic = effect.Diagnostic;
        }
        catch (Exception e)
        {
            if (effect is not null && GodotObject.IsInstanceValid(effect)) effect.Retire(owner);
            IndraReadyDiagnostic = "indra_ready_unavailable_once:" + e.GetType().Name + ":" + e.Message;
            GD.PushWarning(IndraReadyDiagnostic); // Optional VFX never stops admitted action/audio/damage.
        }
    }
    private void AdvanceIndraReady(double delta)
    {
        foreach (var pair in _indraReady.ToArray())
        {
            if (Valid(pair.Value) && !pair.Value.Finished) pair.Value.Advance(pair.Key, delta);
            if (!Valid(pair.Value) || pair.Value.Finished) _indraReady.Remove(pair.Key);
        }
    }
    private void CancelIndraReady(long owner)
    {
        if (_indraReady.Remove(owner, out var effect) && GodotObject.IsInstanceValid(effect)) effect.Retire(owner);
    }
    private void ClearIndraReady()
    {
        foreach (var pair in _indraReady.ToArray()) if (GodotObject.IsInstanceValid(pair.Value)) pair.Value.Retire(pair.Key);
        _indraReady.Clear();
    }
}
