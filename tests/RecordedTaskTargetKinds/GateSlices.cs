using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 bool IsRecordedGuideLandmark(NewRecordedQuestLogRow row)=>row is{Primitive:"Guide",Category:"Accepted",Progress:0,TargetCount:1,RewardReceiptVerified:false,ExecutionEnabled:false}&&NewReviewedGuideClientSelection.Resolve(defaultGuide1206Binding,row.QuestId,row.DefinitionSourceSha256) is not null;
 bool IsRecordedKillTarget(NewRecordedQuestLogRow row)=>row is{QuestId:1205 or 1208,Primitive:"Kill",Category:"Accepted",Progress:>=0 and <3,TargetCount:3,RewardReceiptVerified:false,ExecutionEnabled:false}&&
  defaultGuide1206Binding is{} binding&&binding.FourTaskPresentation.KillDefinitions.Any(d=>d.QuestId==row.QuestId&&d.SourceSha256==row.DefinitionSourceSha256);
}
