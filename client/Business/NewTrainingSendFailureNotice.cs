namespace Jianxia2.Client.Business;
// Guidance only: actual post-TransportFailed state, never connection inference or a retry.
public static class NewTrainingSendFailureNotice
{
 public static string Describe(bool outcomeUnknown)=>outcomeUnknown
  ? "训练装备操作结果仍未确认，本会话保持锁定。请重新连接后读取最终存档，不要重复领取或装备。"
  : "训练装备请求未完成。入口可用后请手动重新打开核对，不会自动重试。";
}
