namespace Jianxia2.Client.Business;
// Fixed presentation only. The actual state still owns all permission and unknown-result gates.
public static class NewTrainingRejectionGuidance
{
 public static string Describe(string code,bool outcomeUnknown)
 {
  if(outcomeUnknown)return "装备操作结果仍未确认，本会话保持锁定。请重新连接后读取最终存档，不要重复领取或装备。";
  return code switch
  {
   "Rejected:owner_scope"=>"角色或场景身份已变化。入口可用后请手动重新打开并读取核对。",
   "Rejected:request_replay"=>"这条请求已被拒绝重复处理。请手动重新读取核对，不会自动重试操作。",
   "Rejected:player_dead"=>"当前生命状态不允许此操作。恢复可操作状态后，请手动重新读取核对。",
   "Rejected:root_or_pose_stale"=>"持有或位置状态已变化。请手动重新读取，再按当前结果选择是否重新核验。",
   "Rejected:prepare_changed"=>"核验期间状态已变化。请手动重新读取核对，原核验不能继续。",
   "Rejected:pose_stale"=>"位置状态尚未与存档一致。位置确认后，请手动重新读取并重新核验。",
   "Rejected:ticket_stale_or_expired"=>"本次核验已失效或过期。请手动重新读取，再选择是否重新核验。",
   "Rejected:confirm_changed"=>"确认前状态已变化或核验已过期。请手动重新读取核对，不能继续使用原确认。",
   "Rejected:root_conflict"=>"存档状态发生冲突。请手动重新读取核对，不会自动重试操作。",
   "Rejected:not_ready_or_ineligible"=>"当前入口或操作条件不满足。请手动重新读取核对；不保证能够领取或装备。",
   _=>"服务端未接受这次操作。入口可用后请手动重新读取核对，不会自动重试。"
  };
 }
}
