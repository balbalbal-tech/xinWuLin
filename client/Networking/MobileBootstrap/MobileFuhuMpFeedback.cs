using System.Globalization;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// The existing finite client requirement, extracted unchanged from the cast gate.
// Presentation and admission share this value; it is not a prediction or a grant.
internal static class MobileFuhuMpRequirement
{
    internal const int RequiredMp = 8;
    internal static bool IsSatisfied(long? currentMp) => currentMp is >= RequiredMp;
}

internal enum MobileFuhuMpState { Unknown, Insufficient, Satisfied }
internal readonly record struct MobileFuhuMpFeedback(MobileFuhuMpState State, long? CurrentMp)
{
    internal static MobileFuhuMpFeedback Observe(long? currentMp) => currentMp is null or < 0
        ? new(MobileFuhuMpState.Unknown, null)
        : new(MobileFuhuMpRequirement.IsSatisfied(currentMp) ? MobileFuhuMpState.Satisfied : MobileFuhuMpState.Insufficient, currentMp);
    internal string Summary => State switch
    {
        MobileFuhuMpState.Insufficient => "MP不足",
        MobileFuhuMpState.Satisfied => "MP满足",
        _ => "MP未同步"
    };
    internal string Detail => State switch
    {
        MobileFuhuMpState.Insufficient => $"伏虎气功：MP不足（服务器记录{Number}，需要{MobileFuhuMpRequirement.RequiredMp}）。暂不可提交。",
        MobileFuhuMpState.Satisfied => $"伏虎气功：MP条件满足（服务器记录{Number}，需要{MobileFuhuMpRequirement.RequiredMp}）。仍需满足目标、冷却等其他条件。",
        _ => $"伏虎气功：MP未同步，需要{MobileFuhuMpRequirement.RequiredMp}。等待服务器记录，当前不能确认资源条件。"
    };
    private string Number => CurrentMp?.ToString(CultureInfo.InvariantCulture) ?? "";
}
