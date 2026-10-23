namespace Jianxia2.Shared;
// A separate command namespace sharing only the canonical integer-tuple syntax.
// No quantity, source capability or purchase authority is accepted from the client.
public static class ConfiguredConsumableGrantAction
{
    public const string Prefix="grant-configured-consumable:";
    public const int MaximumSelections=32;
    public static string ForSource(int genre,int detail,int particular)=>Prefix+ConfiguredEquipmentGrantAction.ForSource(genre,detail,particular)[ConfiguredEquipmentGrantAction.Prefix.Length..];
    public static bool TryParse(string? action,out int genre,out int detail,out int particular)
    {
        genre=detail=particular=0;
        return action is not null&&action.Length<=64&&action.StartsWith(Prefix,StringComparison.Ordinal)&&
            ConfiguredEquipmentGrantAction.TryParse(ConfiguredEquipmentGrantAction.Prefix+action[Prefix.Length..],out genre,out detail,out particular);
    }
}
