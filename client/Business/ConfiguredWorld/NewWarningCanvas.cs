using Godot;
namespace Jianxia2.Client.Business;

/// <summary>NEW noninteractive warning. Never plays source attack act274 and owns no damage timer.</summary>
internal partial class NewWarningCanvas : CanvasLayer
{
    private readonly NewWarningRenderTicket _ticket = new();
    private Label? _label;
    private Func<bool>? _identityCurrent;
    private Action? _admit, _cancel;
    private bool _retired = true;
    internal void Begin(Func<bool> identityCurrent, Action admit, Action cancel)
    {
        Retire();
        _identityCurrent = identityCurrent; _admit = admit; _cancel = cancel; _retired = false;
        Layer = 120; FollowViewportEnabled = false; Visible = true;
        _label = new Label { Text = "NEW 攻击预警：无赖", Position = new Vector2(24, 90),
            Size = new Vector2(380, 52), MouseFilter = Control.MouseFilterEnum.Ignore,
            HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
            ClipText = false, Modulate = Colors.White, SelfModulate = Colors.White };
        _label.AddThemeFontOverride("font", Jianxia2.Client.UI.SourceFonts.Load("res://assets/fonts/simhei.ttf"));
        _label.AddThemeFontSizeOverride("font_size", 24);
        _label.AddThemeColorOverride("font_color", new Color("ffcf66"));
        AddChild(_label); _ticket.Invalidate(Engine.GetProcessFrames());
    }
    public override void _Ready()
    { RenderingServer.FramePreDraw += PreDraw; RenderingServer.FramePostDraw += PostDraw; }
    public override void _ExitTree()
    { RenderingServer.FramePreDraw -= PreDraw; RenderingServer.FramePostDraw -= PostDraw; Retire(); }
    internal void Retire()
    {
        bool notify = !_retired; _retired = true; _ticket.Invalidate(Engine.GetProcessFrames());
        if (_label is { } label && GodotObject.IsInstanceValid(label))
        { label.Hide(); label.QueueFree(); }
        _label = null; Visible = false;
        var cancel = _cancel; _cancel = null; _admit = null; _identityCurrent = null;
        if (notify) cancel?.Invoke();
    }
    internal void RefreshEligibility() { if (!_retired && !Eligible()) Retire(); }
    private bool Eligible()
    {
        if (_retired || DisplayServer.GetName() == "headless" || !IsInsideTree() || IsQueuedForDeletion() ||
            !Visible || FollowViewportEnabled || _identityCurrent?.Invoke() != true || _label is not {} label ||
            !GodotObject.IsInstanceValid(label) || label.IsQueuedForDeletion() || !label.IsVisibleInTree() ||
            label.Modulate.A < .99f || label.SelfModulate.A < .99f || label.GetThemeColor("font_color").A < .99f || label.ClipText ||
            label.Text != "NEW 攻击预警：无赖" || label.GetParent() != this) return false;
        var window = GetWindow();
        if (window is null || !window.Visible || !window.HasFocus() ||
            DisplayServer.WindowGetMode() == DisplayServer.WindowMode.Minimized) return false;
        var rect = label.GetGlobalRect(); var viewport = GetViewport().GetVisibleRect();
        return rect.Size.X > 0 && rect.Size.Y > 0 && viewport.Encloses(rect);
    }
    private void PreDraw()
    {
        if (_retired) return;
        bool eligible = Eligible();
        if (!eligible) { Retire(); return; }
        _ticket.PreDraw(true, Engine.GetProcessFrames());
    }
    private void PostDraw()
    {
        if (_retired) return;
        bool eligible = Eligible();
        if (!eligible) { Retire(); return; }
        if (_ticket.PostDraw(true, Engine.GetProcessFrames())) _admit?.Invoke();
    }
}
