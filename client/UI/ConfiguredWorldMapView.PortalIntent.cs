using Godot;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    private Func<WorldMapPortalIntentSnapshot?>? _portalIntentRead;
    private Label? _portalIntentNotice;

    public void ConfigurePortalIntent(Func<WorldMapPortalIntentSnapshot?> read)
    {
        _portalIntentRead = read;
        RefreshPortalIntentNotice();
    }
    private void CreatePortalIntentNotice(Container column)
    {
        var notice = Ui.Wrap("", 16, Ui.Jade);
        notice.Name = "WorldMapPortalIntent";
        notice.MouseFilter = MouseFilterEnum.Ignore;
        notice.Visible = false;
        column.AddChild(notice);
        _portalIntentNotice = notice;
        RefreshPortalIntentNotice();
    }
    // Use the existing Main refresh and window rebuild lifecycle, not a new timer.
    // Read at refresh time: closing/reopening never replays a captured old target.
    public void RefreshPortalIntentNotice()
    {
        if (_portalIntentNotice is not { } label || !GodotObject.IsInstanceValid(label)) return;
        string text = IsOpen ? WorldMapPortalIntentFeedback.Read(_state, _portalIntentRead?.Invoke()) : "";
        if (label.Text != text) label.Text = text;
        label.Visible = text.Length != 0;
    }
}
