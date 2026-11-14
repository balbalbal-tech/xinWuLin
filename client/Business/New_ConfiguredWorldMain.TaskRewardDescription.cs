using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 // Bound source display only, not a reward quote, balance or execution capability.
 string RecordedTaskRewardDescription(NewRecordedQuestLogReply reply,NewRecordedQuestLogRow row)
 {
  if(RecordedQuestJournalContext is not{} owner||!ReferenceEquals(recordedQuestLog.Display(owner),reply)||
   recordedQuestLog.Pending||!reply.Rows.Contains(row)||defaultGuide1206Binding is not{} binding||
   reply.Scope?.DeploymentSha256!=binding.DeploymentIdentity)return "";
  // Restrict each source family to its admitted tasks. Do not infer rewards for other IDs.
  var amounts=row.Primitive switch
  {
   "Talk" when row.QuestId is 1204 or 1207=>binding.FourTaskPresentation.TalkInput.Definitions
    .Where(x=>x.QuestId==row.QuestId&&x.SourceSha256==row.DefinitionSourceSha256).Select(x=>x.SourceExperience),
   "Kill" when row.QuestId is 1205 or 1208=>binding.FourTaskPresentation.KillDefinitions
    .Where(x=>x.QuestId==row.QuestId&&x.SourceSha256==row.DefinitionSourceSha256).Select(x=>x.SourceExperience),
   "Guide" when row.QuestId is 1206 or 1209=>binding.GuideDefinitions
    .Where(x=>x.QuestId==row.QuestId&&x.SourceSha256==row.DefinitionSourceSha256).Select(x=>x.Experience),
   _=>Enumerable.Empty<long>()
  };
  var matches=amounts.Take(2).ToArray();
  if(matches.Length!=1||matches[0]<0)return "";
  return FormattableString.Invariant($"来源配置经验奖励：{matches[0]}。仅已核绑定来源值，不是当前余额、可领取金额或奖励到账证明；实际接取/提交资格与发奖仍由服务端确认。");
 }
}
