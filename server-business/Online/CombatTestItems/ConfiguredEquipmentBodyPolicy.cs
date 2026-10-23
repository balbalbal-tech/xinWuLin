using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost.CombatTestItems;

// NEW alias applicability, not a GS gender or class restriction. Body identity
// follows the exact client AdventureAvatarAssets -> model -> Body mapping.
internal static class ConfiguredEquipmentBodyPolicy
{
    internal const string Unsupported = "combat_test_item_alias_body_unsupported";
    internal static string? Unavailable(StoredAdventurePlayer player,CombatTestItemDefinition definition)=>
        Unavailable(player,definition,ConfiguredCombatTestItemCatalog.Registry);
    internal static string? Unavailable(StoredAdventurePlayer player,CombatTestItemDefinition definition,ConfiguredItemRegistry registry)
    {
        if(!registry.Definitions.Any(d=>d.Key==definition.Key))return null;
        var alias=registry.AppearanceAlias(definition.Key);
        if(alias is null)return null;
        if(!AdventureInitialPolicy.ProfileValid(player))return Unsupported;
        int body=(player.AppearanceId,player.Gender) switch
        {
            (AdventureInitialPolicy.AppearanceId,"male")=>1,
            (AdventureInitialPolicy.FemaleAppearanceId,"female")=>2,
            _=>0
        };
        return body!=0&&alias.SupportedBodies.Contains(body)?null:Unsupported;
    }
    internal static void RequireCompatible(StoredAdventurePlayer player,CombatTestItemDefinition definition,ConfiguredItemRegistry? registry=null)
    {
        if(Unavailable(player,definition,registry??ConfiguredCombatTestItemCatalog.Registry) is{} error)throw new InvalidDataException(error);
    }
}
