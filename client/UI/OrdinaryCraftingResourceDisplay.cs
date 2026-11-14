using Jianxia2.Shared;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

// NEW presentation only: cached resources are not current while a request/save is unresolved.
internal sealed record OrdinaryCraftingResourceDisplay(bool Confirmed,string Stamina,string CostAndAvailable,
    string Experience,string KnownLevel,double Fill)
{
    internal static OrdinaryCraftingResourceDisplay From(OrdinaryCraftingState? state,bool busy,bool fresh,int selectedRecipe)
    {
        var recipe=OrdinaryCraftingDefinitions.Recipe(selectedRecipe);
        if(busy || !fresh || !OrdinaryCraftingQueue.Known(state) || state!.Recipe.Id!=selectedRecipe)
            return new(false,"—/—",$"{recipe.StaminaCost} / —","经验 待确认","—",0);
        return new(true,$"{state.AvailableStamina}/{state.MaximumStamina}",
            $"{recipe.StaminaCost} / {state.AvailableStamina}",$"经验 +{state.Recipe.ExperienceGain}",
            $"{state.Recipe.KnownLevel}级",state.AvailableStamina/(double)state.MaximumStamina);
    }
}
