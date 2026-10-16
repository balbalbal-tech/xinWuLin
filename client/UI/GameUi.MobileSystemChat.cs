using Godot;
using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private string _mobileSystemChatText = "";
    internal static string MobileSystemChatText(MobileSystemAnnouncementSnapshot? snapshot)
    {
        if (snapshot is null) return "";
        // Source ShowChat expires at 60 seconds and inserts new messages first.
        // Keep duplicate texts: distinct receive events have distinct local sequence IDs.
        return string.Join("\n", snapshot.Entries
            .Where(entry => snapshot.NowMilliseconds >= entry.ReceivedMilliseconds &&
                snapshot.NowMilliseconds - entry.ReceivedMilliseconds < 60_000)
            .Reverse().Select(entry => entry.Text));
    }
    public void UpdateMobileSystemChat(MobileSystemAnnouncementSnapshot? snapshot)
    {
        _mobileSystemChatText = MobileSystemChatText(snapshot);
        ApplyMobileSystemChat();
    }
    private void ApplyMobileSystemChat()
    {
        if (Page != "adventure" || _mobileHudMap is null ||
            _adventureHud?.Component<Label>("$chatLabel") is not { } label) return;
        // Plain Label: no BBCode, links, color markup or escaped text execution.
        // Existing HUD bounds/MaxLinesVisible do actual font wrapping and clipping.
        label.Text = _mobileSystemChatText.Length == 0 ? AdventureNotice : _mobileSystemChatText;
        label.TooltipText = AdventureNotice;
    }
}
