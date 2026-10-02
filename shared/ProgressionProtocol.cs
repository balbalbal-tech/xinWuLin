namespace Jianxia2.Shared;
public sealed record ShopRequest : Versioned { public uint NpcId {get;init;}=900001; }
public sealed record ShopBuyRequest : Versioned { public uint NpcId {get;init;}=900001; public string DefinitionId {get;init;}=""; public int Quantity {get;init;}=1; }
public sealed record ShopSellRequest : Versioned { public uint NpcId {get;init;}=900001; public uint InstanceId {get;init;} public int Quantity {get;init;}=1; }
public sealed record ForgeRequest : Versioned { public uint NpcId {get;init;}=900002; public uint InstanceId {get;init;} }
public sealed record SkillUpgradeRequest : Versioned { public string SkillId {get;init;}="strike"; }
public sealed record ShopOffer
{
    public string DefinitionId {get;init;}=""; public string Name {get;init;}=""; public string Kind {get;init;}=""; public string Slot {get;init;}="";
    public int RequiredLevel {get;init;}=1; public int Price {get;init;} public int SellPrice {get;init;} public int AttackBonus {get;init;} public int DefenseBonus {get;init;} public int MaxHpBonus {get;init;} public int HealHp {get;init;} public string ModelPath {get;init;}="";
}
public sealed record ForgeOption { public uint InstanceId {get;init;} public int NextUpgradeLevel {get;init;} public int GoldCost {get;init;} public string MaterialDefinitionId {get;init;}="iron_ore"; public int MaterialCount {get;init;} public bool Allowed {get;init;} public string Reason {get;init;}=""; }
public sealed record ShopCatalogResult : Versioned { public uint NpcId {get;init;} public int Gold {get;init;} public List<ShopOffer> Offers {get;init;}=[]; public List<ForgeOption> ForgeOptions {get;init;}=[]; }
public sealed record DungeonEnterRequest : Versioned { public string DungeonId {get;init;}="bandit_trial"; }
public sealed record DungeonStatus { public string InstanceId {get;init;}=""; public string DungeonId {get;init;}="bandit_trial"; public string Name {get;init;}="府南剿匪"; public int Wave {get;init;} public int TotalWaves {get;init;}=3; public bool Completed {get;init;} public bool RewardClaimed {get;init;} public int RewardGold {get;init;} public int RewardExperience {get;init;} public uint ReturnMapId {get;init;} }
