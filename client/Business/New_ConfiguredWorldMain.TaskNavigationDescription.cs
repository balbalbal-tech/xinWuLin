using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 // Presentation only. Reuse the exact source resolver; never select a live actor or issue a route here.
 string RecordedTaskNavigationDestinationDescription(NewRecordedQuestLogReply reply,NewRecordedQuestLogRow row)
 {
  if(RecordedQuestJournalContext is not{} owner||!ReferenceEquals(recordedQuestLog.Display(owner),reply)||
   recordedQuestLog.Pending||!reply.Rows.Contains(row)||defaultGuide1206Binding is not{} binding||
   reply.Scope?.DeploymentSha256!=binding.DeploymentIdentity)return "";
  if(ResolveRecordedTaskNavigationTarget(row,out _) is not{} npc)return "";
  return FormattableString.Invariant($"来源目的地：{npc.Name} · 地图 {npc.MapId} · X {npc.X:0.##} / Z {npc.Z:0.##}。固定来源位置，非实时位置或已确认路线；不表示当前任务操作资格。");
 }
}
