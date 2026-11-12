namespace Jianxia2.Client.Business;

// Presentation only: a blocked reopen never cancels or retries the pending request.
internal static class MobileCombatLessonReopenFeedback
{
    internal static string Message(bool blockedReopen, bool pending) => !blockedReopen ? "" : pending
        ? "仍在等待此前练习请求的服务器确认；请勿重复提交。"
        : "请关闭后重新交谈，刷新服务器教学状态。";
}
