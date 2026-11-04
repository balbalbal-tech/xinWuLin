using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private SourcePrefabView? _mobileFuhuCastbar;
    private object? _mobileFuhuCastbarOwner;
    internal void ResetMobileFuhuCastbar()
    {
        _mobileFuhuCastbarOwner = null;
        if (_mobileFuhuCastbar is not { } view) return;
        _mobileFuhuCastbar = null;
        if (!GodotObject.IsInstanceValid(view)) return;
        view.Visible = false; view.GetParent()?.RemoveChild(view); view.QueueFree();
    }
    internal void ObserveMobileFuhuCastbar(object owner, MobileCombatFuhuCastbarSnapshot snapshot)
    {
        if (_mobileRootCastbar is not null || WantedEnvelopeProbeOnly || Page != "adventure" || !snapshot.Active || snapshot.DurationMs == 0)
        { ResetMobileFuhuCastbar(); return; }
        if (!ReferenceEquals(_mobileFuhuCastbarOwner, owner) || _mobileFuhuCastbar is null ||
            !GodotObject.IsInstanceValid(_mobileFuhuCastbar) || _mobileFuhuCastbar.IsQueuedForDeletion())
        {
            ResetMobileFuhuCastbar(); _mobileFuhuCastbarOwner = owner;
            var view = SourcePrefabView.Create(_page, "LegacyCastbar", exclusiveTextureLifetime: true);
            _mobileFuhuCastbar = view;
            if (view.Object("Castbar") is null || view.Object("$bottom") is null ||
                view.Component<SourcePrefabImage>("fg") is null || view.Component<Label>("$progressText") is null)
                throw new InvalidDataException("mobile_fuhu_original_castbar_missing");
            view.ShowRoot(); view.SetVisible("$bottom", true);
        }
        double progress = Math.Clamp(1d - (double)snapshot.RemainingMs / snapshot.DurationMs, 0, 1);
        _mobileFuhuCastbar.SetFill("fg", progress);
        _mobileFuhuCastbar.SetText("$progressText", $"伏虎气功({progress:P0})");
        // Only actual193 starts progress. Reaching100% grants no gameplay event.
    }
}
