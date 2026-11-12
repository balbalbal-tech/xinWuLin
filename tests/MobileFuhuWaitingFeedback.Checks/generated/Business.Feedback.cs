using Jianxia2.Client.Networking.MobileBootstrap;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    private static string MobileFuhuWaitingFeedback(MobileCombatFuhuCastbarSnapshot snapshot,
        bool presentationReady, bool rootChantActive) =>
        presentationReady && !rootChantActive && snapshot.AwaitingStage
            ? "\n伏虎气功：读条计时结束，等待服务器阶段确认。" : "";

    public static string Explain(MobileCombatFuhuCastbarSnapshot s, bool ready=true, bool root=false) => MobileFuhuWaitingFeedback(s,ready,root);
}
