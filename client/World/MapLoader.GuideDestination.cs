using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.World;
public partial class MapLoader
{
 internal bool TryConfiguredGuideDestination(NewGuide1206BindingInput binding,uint questId,string sourceSha,NewConfiguredWorldPosition position,out NewConfiguredGuideDestinationPlan? plan)
 {plan=null;return !UsesExperimentalPointRoad&&NewConfiguredGuideDestinationPlan.TryCreate(_navigation,binding,questId,sourceSha,position,out plan);}
}
