using Godot;
using Jianxia2.Client.World;
namespace Jianxia2.Client.UI;

// NEW protocol adapter for the original BattleTip presentation, independent of
// animation playback and model availability. It never changes gameplay state.
internal sealed partial class NewConfiguredCombatNumbers : Node
{
    private readonly NewConfiguredCombatNumberQueue queue = new();
    private readonly Dictionary<NewConfiguredCombatNumberQueue.Entry, Label> labels = [];
    private CanvasLayer? layer;
    private Font? font;
    private bool fontAttempted;
    private ulong lastTick;
    internal int VisibleCount => labels.Values.Count(l => l.Visible);
    public override void _Ready() { ProcessPriority = 110; lastTick = Time.GetTicksMsec(); }
    internal bool Show(ActorView target, int damage, bool incoming, Func<bool> current, bool confirmedDefeat = false) =>
        queue.Add(target, damage, incoming, () => Valid(target) && current(), confirmedDefeat);
    internal bool ShowMiss(ActorView target, Func<bool> current) =>
        queue.AddMiss(target, () => Valid(target) && current());
    public override void _Process(double delta)
    {
        ulong now = Time.GetTicksMsec(); queue.Advance((now - lastTick) / 1000d); lastTick = now;
        foreach (var entry in labels.Keys.Where(e => !queue.Entries.Contains(e)).ToArray())
        { labels[entry].QueueFree(); labels.Remove(entry); }
        foreach (var entry in queue.Entries)
        {
            if (!entry.Visible) continue;
            if (!labels.TryGetValue(entry, out var label))
            {
                if (!fontAttempted)
                {
                    fontAttempted = true;
                    try { font = SourceFonts.Load("res://assets/ui/source/UTM CAFETA_66_04d2424978.ttf"); }
                    catch (Exception error) when (error is InvalidDataException or InvalidOperationException or IOException)
                    { SetMeta("font_fallback", error.GetType().Name); }
                }
                if (layer is null) { layer = new CanvasLayer { Name = "ConfiguredBattleTips", Layer = 2 }; AddChild(layer); }
                label = new Label { Name = entry.Style.Miss ? "MissedAttack" : entry.Style.Incoming ? "ReceivedDamage" : "DealtDamage", Text = entry.Style.Text,
                    MouseFilter = Control.MouseFilterEnum.Ignore, FocusMode = Control.FocusModeEnum.None,
                    HorizontalAlignment = HorizontalAlignment.Center };
                if (font is not null) label.AddThemeFontOverride("font", font);
                label.AddThemeFontSizeOverride("font_size", NewConfiguredCombatNumberStyle.FontSize);
                label.AddThemeColorOverride("font_color", new Color(entry.Style.Color));
                label.AddThemeColorOverride("font_outline_color", Colors.Black);
                label.AddThemeConstantOverride("outline_size", NewConfiguredCombatNumberStyle.OutlineSize);
                layer.AddChild(label); label.Size = label.GetCombinedMinimumSize(); labels.Add(entry, label);
            }
            var target = (ActorView)entry.Target;
            var camera = GetViewport().GetCamera3D();
            if (camera is null || camera.IsPositionBehind(target.GlobalPosition)) { label.Visible = false; continue; }
            // Original target-root +150 UI units, ±30 batching, +100 rising motion.
            // Godot screen Y points down. A corpse can keep its last admitted hit.
            Vector2 point = camera.UnprojectPosition(target.GlobalPosition) + new Vector2(entry.X, -150 - entry.Y - entry.Style.Rise(entry.Age));
            label.Position = point - label.Size * .5f;
            label.Visible = point.IsFinite() && GetViewport().GetVisibleRect().Intersects(new Rect2(label.Position, label.Size));
        }
    }
    internal void Clear()
    {
        queue.Clear();
        foreach (var label in labels.Values) if (GodotObject.IsInstanceValid(label)) label.QueueFree();
        labels.Clear();
    }
    public override void _ExitTree() { queue.Clear(); labels.Clear(); layer = null; }
    private static bool Valid(ActorView actor) => GodotObject.IsInstanceValid(actor) && actor.IsInsideTree() && !actor.IsQueuedForDeletion();
}
