using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// QA-only NEW overlay. It reads accepted production replies and never changes
// game state. It deliberately does not use or stand in for the missing source UI.
internal partial class WantedCombatLiveHud : CanvasLayer
{
    private Label _stage = null!, _player = null!, _targets = null!, _quest = null!, _events = null!;
    private ProgressBar _hp = null!;
    private WantedCombatSnapshot? _lastSnapshot;
    private WantedLifecycleStateView? _lastLifecycle;
    private readonly Queue<string> _lines = new();
    private long _lastSequence;
    internal const string Contract = "NEW-QA-live-server-HUD-default-Godot-font-v1";

    public override void _Ready()
    {
        Layer = 100;
        var root = new Control { MouseFilter = Control.MouseFilterEnum.Ignore }; AddChild(root);
        root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        var title = Panel(root, new(24, 20), new(1392, 120));
        Text(title, "WANTED ENCOUNTER  /  LIVE SERVER", 29, new Color("efd08a"));
        _stage = Text(title, "Connecting to authenticated local server", 20, Colors.White);
        Text(title, "NEW combat stats / HUD / anchored player1011 targets | Original UI, NPC appearance and GS placement unverified", 17, new Color("a6bec4"));
        var left = Panel(root, new(24, 158), new(680, 180));
        Text(left, "NEW ACCEPTANCE PLAYER", 19, new Color("84d7c1"));
        _player = Text(left, "Awaiting actual player profile", 18, Colors.White);
        _hp = new ProgressBar { CustomMinimumSize = new(290, 19), ShowPercentage = false }; left.AddChild(_hp);
        var right = Panel(root, new(722, 158), new(694, 140));
        Text(right, "OWNED WORLD TARGETS", 19, new Color("efd08a"));
        _targets = Text(right, "No server entity yet", 18, Colors.White);
        var bottom = Panel(root, new(24, 752), new(1392, 128));
        _quest = Text(bottom, "Source quest state: awaiting server", 19, new Color("84d7c1"));
        _events = Text(bottom, "Combat events will appear after the server confirms them", 18, Colors.White);
    }
    private static VBoxContainer Panel(Control root, Vector2 position, Vector2 size)
    {
        var panel = new PanelContainer { Position = position, Size = size, MouseFilter = Control.MouseFilterEnum.Ignore };
        var style = new StyleBoxFlat { BgColor = new Color(.025f, .05f, .065f, .91f),
            BorderColor = new Color("385963"), BorderWidthLeft = 1, BorderWidthTop = 1, BorderWidthRight = 1, BorderWidthBottom = 1,
            ContentMarginLeft = 18, ContentMarginRight = 18, ContentMarginTop = 12, ContentMarginBottom = 12 };
        panel.AddThemeStyleboxOverride("panel", style); root.AddChild(panel);
        var column = new VBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore }; column.AddThemeConstantOverride("separation", 8); panel.AddChild(column); return column;
    }
    private static Label Text(Node parent, string text, int size, Color color)
    {
        var label = new Label { Text = text, AutowrapMode = TextServer.AutowrapMode.WordSmart, MouseFilter = Control.MouseFilterEnum.Ignore };
        label.AddThemeFontSizeOverride("font_size", size); label.AddThemeColorOverride("font_color", color); parent.AddChild(label); return label;
    }
    internal void Update(string stage, WantedCombatReply? reply, WantedLifecycleStateView? lifecycle)
    {
        _stage.Text = stage.Replace('-', ' ');
        if (reply?.Snapshot is { } snapshot) _lastSnapshot = snapshot;
        if (lifecycle is not null) _lastLifecycle = lifecycle;
        if (_lastSnapshot?.Player is { } player)
        {
            _player.Text = $"HP {player.Hp} / {player.MaxHp}\n" + ExperienceText(player);
            _hp.MaxValue = player.MaxHp; _hp.Value = player.Hp;
        }
        _targets.Text = _lastSnapshot?.Entities.Count > 0 ? string.Join("   |   ", _lastSnapshot.Entities.OrderBy(entity => entity.Kind == "main" ? 0 : 1).Select(entity =>
            $"{entity.Kind.ToUpperInvariant()} #{entity.EntityId}: HP {entity.Hp}/{entity.MaxHp} {entity.Status}")) : "No server entity yet";
        if (_lastLifecycle is { } quest)
            _quest.Text = $"LAST SOURCE REPLY: {quest.Stage}   task1100={quest.Tasks.GetValueOrDefault(1100)}   cash={quest.Cash}   reputation={quest.Reputation}";
        foreach (var entry in reply?.Events ?? [])
        {
            if (entry.Sequence <= _lastSequence) continue;
            _lastSequence = entry.Sequence;
            if (entry.Kind is not ("attack" or "miss" or "death")) continue;
            _lines.Enqueue($"#{entry.Sequence} {entry.Actor} > {entry.Target} #{entry.EntityId}: {entry.Kind} / damage {entry.Damage} / HP {entry.HpBefore} > {entry.HpAfter}");
            while (_lines.Count > 3) _lines.Dequeue();
        }
        if (_lines.Count > 0) _events.Text = string.Join("\n", _lines);
    }
    internal static string ExperienceText(WantedCombatPlayerView player)
    {
        string actual = $"Actual level {player.Level}   Stored EXP {player.Experience}";
        if (player.ExperiencePolicy != "source-ordinary-exp-v1") return actual;
        if (player.Level == 99)
            return actual + $"\nStorage cap {player.NextLevelExperience}; row 100 does not unlock level 100\nManual growth requires server eligibility; no automatic level change";
        string readiness = player.Experience >= player.NextLevelExperience ? "EXP threshold reached" : $"{player.NextLevelExperience - player.Experience} remaining";
        return actual + $"\nNext threshold {player.NextLevelExperience}: {readiness}\nManual growth requires server eligibility; no automatic level change";
    }
}
