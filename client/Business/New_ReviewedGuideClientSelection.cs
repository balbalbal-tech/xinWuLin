using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// Only source facts from an admitted row/Inspect may choose a guide. This grants no task action.
internal static class NewReviewedGuideClientSelection
{
 internal static NewGuide1206DisplayDefinition? Resolve(NewGuide1206BindingInput? binding,uint questId,string sourceSha)
 {
  if(binding is null||!NewReviewedGuideTaskPolicy.IsGuide(questId)||sourceSha!=NewReviewedGuideTaskPolicy.Require(questId).SourceSha256)return null;
  var matches=binding.GuideDefinitions.Where(x=>x.QuestId==questId&&x.SourceSha256==sourceSha).ToArray();return matches.Length==1?matches[0]:null;
 }
}
