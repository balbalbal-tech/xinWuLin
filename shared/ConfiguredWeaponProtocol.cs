namespace Jianxia2.Shared;
// Separate equipment schema; no skill catalog/policy number is consumed.
public sealed record ConfiguredWeaponViewV2(int Version,string CapabilitySha256,uint Character,int Generation,long Revision,
    IReadOnlyList<ConfiguredWeaponItemV2> Items);
public sealed record ConfiguredWeaponItemV2(string TemplateKey,string DefinitionSha256,uint Type,uint Guid,uint Serial,
    long Instance,int Generation,int BagSlot,string Name,int Detail,int Particular,int Weight,int RequiredLevel,
    int Durability,int PhysicalPacked,int MagicPacked,int Series,uint VisualAlias,bool CombatEnabled);
