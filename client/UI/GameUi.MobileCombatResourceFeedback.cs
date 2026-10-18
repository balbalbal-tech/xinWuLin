using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    private MobileFuhuMpFeedback _mobileCombatFuhuMp = MobileFuhuMpFeedback.Observe(null);
    private void ResetMobileCombatResourceFeedback() => _mobileCombatFuhuMp = MobileFuhuMpFeedback.Observe(null);
    private bool ObserveMobileCombatResourceFeedback(long? currentMp)
    {
        var next = MobileFuhuMpFeedback.Observe(currentMp);
        if (next == _mobileCombatFuhuMp) return false;
        _mobileCombatFuhuMp = next; return true;
    }
    private string MobileCombatResourceSummary(int skill) => skill == 46 ? " · " + _mobileCombatFuhuMp.Summary : "";
    private string MobileCombatResourceDetail(int skill) => skill == 46 ? "\n" + _mobileCombatFuhuMp.Detail : "";
}
