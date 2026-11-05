using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.UI;
namespace Jianxia2.Client.SkillVisual;

internal sealed partial class MobileCombatNumbers : Node
{
    private readonly MobileCombatNumberQueue _queue = new();
    private readonly Dictionary<MobileCombatNumberQueue.Entry, Label> _labels = [];
    private readonly HashSet<MobileCombatNumberQueue.Entry> _failed = [];
    private CanvasLayer? _layer;
    private Font? _font;
    private ulong _lastTick;
    internal string Diagnostic { get; private set; } = "inactive";
    public override void _Ready() { ProcessPriority = 110; _lastTick = Time.GetTicksMsec(); }
    internal void Observe(int stream, object owner, object scope, long sequence, ActorView target, int result, long damage, Func<bool> current)
    {
        _queue.Observe(stream, owner, scope, sequence, target, result, damage, () => Valid(target) && current());
    }
    // Only the already-admitted local Hero receipt selects source BeAttack/PlayerDodge.
    internal void ObserveIncoming(int stream, object owner, object scope, long sequence, ActorView target, int result, long damage, Func<bool> current)
    {
        _queue.Observe(stream, owner, scope, sequence, target, result, damage, () => Valid(target) && current(), incoming: true);
    }
    public override void _Process(double delta)
    {
        ulong now = Time.GetTicksMsec();
        _queue.Advance((now - _lastTick) / 1000d); _lastTick = now;
        foreach (var entry in _labels.Keys.Where(e => !_queue.Entries.Contains(e)).ToArray())
        { _labels[entry].QueueFree(); _labels.Remove(entry); }
        _failed.RemoveWhere(e => !_queue.Entries.Contains(e));
        foreach (var entry in _queue.Entries)
        {
            if (!entry.Visible || _failed.Contains(entry)) continue;
            if (!_labels.TryGetValue(entry, out var label))
            {
                try
                {
                    _font ??= SourceFonts.Load("res://assets/ui/source/UTM CAFETA_66_04d2424978.ttf");
                    if (_layer is null) { _layer = new CanvasLayer { Name = "Actual176Numbers", Layer = 2 }; AddChild(_layer); }
                    label = new Label { Name = "Actual176Number", Text = entry.Style.Text,
                        MouseFilter = Control.MouseFilterEnum.Ignore, FocusMode = Control.FocusModeEnum.None,
                        HorizontalAlignment = HorizontalAlignment.Center };
                    label.AddThemeFontOverride("font", _font);
                    label.AddThemeFontSizeOverride("font_size", entry.Style.FontSize);
                    label.AddThemeColorOverride("font_color", new Color(entry.Style.Color));
                    label.AddThemeColorOverride("font_outline_color", new Color(entry.Style.Outline));
                    label.AddThemeConstantOverride("outline_size", MobileCombatNumberStyle.OutlineSize);
                    _layer.AddChild(label); label.Size = label.GetCombinedMinimumSize(); _labels.Add(entry, label);
                    Diagnostic = "actual176_number";
                }
                catch (Exception error) when (error is InvalidDataException or InvalidOperationException or IOException)
                { _failed.Add(entry); Diagnostic = "original_font_unavailable:" + error.GetType().Name; continue; }
            }
            var target = (ActorView)entry.Target;
            var camera = GetViewport().GetCamera3D();
            if (camera is null || camera.IsPositionBehind(target.GlobalPosition)) { label.Visible = false; continue; }
            // Source root→viewport→UI root +150Y. Godot has downward screen Y;
            // source UI units are compatibility pixels, without invented model offsets.
            Vector2 point = camera.UnprojectPosition(target.GlobalPosition) + new Vector2(
                entry.X + (entry.Style.Miss ? -20 : 0), -150 - entry.Y - entry.Style.Rise(entry.Age));
            label.Position = point - label.Size * .5f;
            label.Visible = point.IsFinite() && GetViewport().GetVisibleRect().Intersects(new Rect2(label.Position, label.Size));
        }
    }
    public override void _ExitTree() { _queue.Clear(); _labels.Clear(); _failed.Clear(); _layer = null; }
    private static bool Valid(ActorView actor) => GodotObject.IsInstanceValid(actor) && actor.IsInsideTree() &&
        !actor.IsQueuedForDeletion() && actor.NativePresentation && actor.SourceMeshCount > 0;
}
