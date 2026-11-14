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
  if(ResolveRecordedTaskNavigationTarget(row,out _) is{} npc)
   return FormattableString.Invariant($"来源目的地：{npc.Name} · 地图 {npc.MapId} · X {npc.X:0.##} / Z {npc.Z:0.##}。固定来源位置，非实时位置或已确认路线；不表示当前任务操作资格。");
  if(IsRecordedGuideLandmark(row)&&NewReviewedGuideClientSelection.Resolve(binding,row.QuestId,row.DefinitionSourceSha256) is{} guide)
  {
   var target=guide.Target;
   return FormattableString.Invariant($"NEW绑定任务地点：地图 {target.MapId} · 地标 {target.LandmarkId} · X {target.X:0.##} / Z {target.Z:0.##}。仅当前已核绑定的固定地点，不等于原版剧情位置、已确认路线或到达进度；任务资格仍由服务端核验。");
  }
  if(IsRecordedKillTarget(row))
  {
   var matches=binding.FourTaskPresentation.KillDefinitions.Where(d=>d.QuestId==row.QuestId&&d.SourceSha256==row.DefinitionSourceSha256).Take(2).ToArray();
   if(matches.Length!=1)return "";
   var definition=matches[0];
   return FormattableString.Invariant($"来源任务怪物模板：{definition.TargetPrototypeId}。尚未选择实时目标；地图内存活候选及路线仅在显式导航时按现有规则核验，不显示假坐标，不表示当前可达或可提交。");
  }
  return "";
 }
}
