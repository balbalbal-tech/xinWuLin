using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;

namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private void ObserveMobileExperience(MobileBootstrapSnapshot snapshot, long? nextCost, bool growthAccepted, Jianxia2.Shared.MobileTaskFlowExperienceDomain? taskFlowDomain = null)
    {
        if (_adventureHud is not { } hud) return;
        var view = MobileExperienceDisplay.Project(snapshot.Entered && snapshot.Hero is not null,
            snapshot.CurrentLevel, snapshot.CurrentExperience, growthAccepted, nextCost, taskFlowDomain);
        hud.SetText("$lblexp", view.Text);
        if (hud.Component<Label>("$lblexp") is { } label) label.TooltipText = view.Detail;
        // Unknown, capped and invalid ranges hide the whole retained bar, including its background.
        hud.SetVisible("$expSlider", view.Fraction is not null);
        if (view.Fraction is { } fraction) hud.SetFill("$expSlider/Foreground", fraction);
    }
}
