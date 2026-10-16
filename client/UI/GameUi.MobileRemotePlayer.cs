using Godot;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileRemoteHead;
    public void ClearMobileRemotePlayer()
    {
        if (_mobileRemoteHead is not { } pane) return;
        _mobileRemoteHead = null;
        if (!GodotObject.IsInstanceValid(pane) || pane.IsQueuedForDeletion()) return;
        pane.Visible = false; pane.GetParent()?.RemoveChild(pane); pane.QueueFree();
    }

    public void ObserveMobileRemotePlayer(New_OrdinaryRenderProjection projection)
    {
        if (WantedEnvelopeProbeOnly || Page != "adventure" || projection.Dead)
        { ClearMobileRemotePlayer(); return; }
        if (_mobileRemoteHead is null || !GodotObject.IsInstanceValid(_mobileRemoteHead) || _mobileRemoteHead.IsQueuedForDeletion())
        {
            _mobileRemoteHead = SourcePrefabView.Create(_page, "LegacySecondHeadForm", exclusiveTextureLifetime: true);
            _mobileRemoteHead.ShowRoot();
            _mobileRemoteHead.SetVisible("$OtherPlayerHead?", true);
            _mobileRemoteHead.SetVisible("$SecondHeadIcon", true);
            // Original social popup has no restored network consumer here.
            foreach (var (_, button) in _mobileRemoteHead.Buttons())
            { button.Disabled = true; button.MouseFilter = Control.MouseFilterEnum.Ignore; button.FocusMode = Control.FocusModeEnum.None; }
            _mobileRemoteHead.SetText("Name", "—"); _mobileRemoteHead.SetText("PlayerLevel", "—");
            _mobileRemoteHead.SetText("HPLabel", "—"); _mobileRemoteHead.SetText("mpLbl", "—");
            _mobileRemoteHead.SetVisible("mpLbl", true);
            // Backgrounds reuse full source fill sprites: hide unknown MP,
            // and dim HP's backdrop so a low/unknown value never looks full.
            if (_mobileRemoteHead.At<SourcePrefabImage>("Mp/fg") is { } mp) mp.Visible = false;
            if (_mobileRemoteHead.At<SourcePrefabImage>("Mp/bg1") is { } mpBg) mpBg.Visible = false;
            if (_mobileRemoteHead.At<SourcePrefabImage>("Hp/bg") is { } hpBg) hpBg.Modulate = new Color(.18f, .18f, .18f, 1);
        }
        var pane = _mobileRemoteHead;
        pane.SetText("Name", string.IsNullOrEmpty(projection.Name) ? "—" : projection.Name);
        pane.SetText("PlayerLevel", projection.Level?.ToString() ?? "—");
        pane.SetText("HPLabel", (projection.Health64?.ToString() ?? "—") + "/" + (projection.MaximumHealth64?.ToString() ?? "—"));
        bool healthKnown = projection.Health64 is >= 0 && projection.MaximumHealth64 is > 0;
        pane.SetFill("Hp/fg", healthKnown ? projection.Health64!.Value / (double)projection.MaximumHealth64!.Value : 0);
        if (pane.At<SourcePrefabImage>("Hp/fg") is { } hp) hp.Visible = healthKnown;
        // The existing finite remote appearance contract is Male1011. Do not
        // show the original male placeholder for any future unknown appearance.
        pane.SetVisible("HeadIcon", projection.Asset == OrdinaryAssetContract.Male1011);
    }
}
