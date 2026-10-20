using Godot;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.World;
using Jianxia2.Client.SkillVisual.Damo;

namespace Jianxia2.Client.SkillVisual.Tumo;

internal partial class TumoDemoReceiptPresentation
{
    private DamoGoSourceData? _damoGoSource;
    private readonly Dictionary<long, DamoGoEffect> _damoGo = new();
    internal int DamoGoStartCount { get; private set; }
    internal int DamoGoActiveCount => _damoGo.Count(p => Valid(p.Value) && !p.Value.Finished);
    internal int DamoGoVisibleParticleCount => _damoGo.Values.Sum(p => Valid(p) ? p.VisibleParticleCount : 0);
    internal string DamoGoDiagnostic { get; private set; } = "waiting_for_actual195";
    private void StartDamoGo(long owner, Vector3f? targetPosition)
    {
        System.Numerics.Vector3? position = targetPosition is { } p ? new(p.X, p.Y, p.Z) : null;
        if (!DamoGoTimeline.SourceAllowsPosition(position))
        { DamoGoDiagnostic = targetPosition is null ? "actual195_target_position_missing" : "original_world_target_suppressed"; return; }
        DamoGoEffect? effect = null;
        try
        {
            if (_damoGo.Count >= 8 || _damoGo.ContainsKey(owner)) throw new InvalidOperationException("damo_go_capacity_or_duplicate");
            _damoGoSource ??= DamoGoSourceData.Parse(AssetFile.Read(ProjectSettings.GlobalizePath("res://"),
                DamoGoSourceData.Root + DamoGoSourceData.Profile, default, 100_000));
            effect = new DamoGoEffect(); AddChild(effect); effect.Initialize(_damoGoSource, owner, position!.Value);
            _damoGo.Add(owner, effect); DamoGoStartCount++;
            DamoGoDiagnostic = "actual195_original_tiaodai_hexin_4_of_6_NEW_mips";
        }
        catch (Exception error)
        {
            if (effect is not null && GodotObject.IsInstanceValid(effect) && !effect.IsQueuedForDeletion()) effect.QueueFree();
            DamoGoDiagnostic = "damo_go_unavailable_once:" + error.GetType().Name + ":" + error.Message;
            GD.PushWarning(DamoGoDiagnostic); // Optional VFX never cancels action, sound or actual176.
        }
    }
    private void AdvanceDamoGo(double delta)
    {
        foreach (var pair in _damoGo.ToArray())
        {
            if (Valid(pair.Value) && !pair.Value.Finished) pair.Value.Advance(pair.Key, delta);
            if (!Valid(pair.Value) || pair.Value.Finished) _damoGo.Remove(pair.Key);
        }
    }
    private void CancelDamoGo(long owner)
    {
        if (_damoGo.Remove(owner, out var effect) && GodotObject.IsInstanceValid(effect)) effect.Retire(owner);
    }
    private void ClearDamoGo()
    {
        foreach (var pair in _damoGo.ToArray()) if (GodotObject.IsInstanceValid(pair.Value)) pair.Value.Retire(pair.Key);
        _damoGo.Clear();
    }
}
