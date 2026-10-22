using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Original field evidence: docs/EquipmentItemIcons/source-contract.json.
// Presentation witnesses do not replace GS item identities or server authority.
internal sealed record CombatTestItemIconIdentity(int Genre,int Detail,int Particular,string Name,int Slot,
    string SourceSha256,int IconId,string IconKey,string TexturePath,int X,int Y,int Width,int Height,
    int Left,int Top,int Right,int Bottom);

internal static class CombatTestItemIconCatalog
{
    internal static readonly IReadOnlyList<CombatTestItemIconIdentity> Items=Array.AsReadOnly(new CombatTestItemIconIdentity[]
    {
        new(0,0,4219,"护法罗汉之斗气手",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",32808,"UI_Item_5:wea_han_014a0","res://assets/ui/source/UI_Item_5_original.png",1425,579,107,118,0,0,0,0),
        new(0,1,6219,"秘毒刺客之隐秘针",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",32802,"UI_Item_5:wea_dar_014a0","res://assets/ui/source/UI_Item_5_original.png",482,978,91,113,0,0,0,0),
        new(0,2,14219,"无我道人之四象法剑",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",32595,"UI_Item_4:wea_swd_023a0","res://assets/ui/source/UI_Item_4_cf87ba3a63.png",1080,246,120,118,0,2,0,0),
        new(0,3,2219,"伏魔金刚之战意刀",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",32578,"UI_Item_4:wea_bla_014a0","res://assets/ui/source/UI_Item_4_cf87ba3a63.png",834,950,120,108,0,6,0,6),
        new(0,4,18219,"奋威将军之穿甲弓",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",32697,"UI_Item_4:wea_gon_012a0","res://assets/ui/source/UI_Item_4_cf87ba3a63.png",490,827,98,118,14,0,8,2),
        new(0,5,2219,"伏魔金刚之战意棍",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",32700,"UI_Item_4:wea_sta_014a0","res://assets/ui/source/UI_Item_4_cf87ba3a63.png",1541,1250,112,116,5,4,3,0),
        new(0,6,17219,"奋武将军之透甲枪",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",32698,"UI_Item_4:wea_qan_012a0","res://assets/ui/source/UI_Item_4_cf87ba3a63.png",1417,1378,110,112,10,8,0,0),
        new(0,7,20219,"黑无常之猛毒刀",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",32696,"UI_Item_4:wea_ddao_012a0","res://assets/ui/source/UI_Item_4_cf87ba3a63.png",1761,1420,106,102,4,7,10,11),
        new(0,8,3219,"传经法师之禅静杖",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",32694,"UI_Item_4:wea_can_014a0","res://assets/ui/source/UI_Item_4_cf87ba3a63.png",706,1384,114,114,0,6,6,0),
        new(0,9,15219,"闲云侠道之灵风刺",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",32692,"UI_Item_4:wea_bru_014a0","res://assets/ui/source/UI_Item_4_cf87ba3a63.png",1414,1492,108,110,5,5,7,5),
        new(0,10,9219,"海月使之法音琴",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",32699,"UI_Item_4:wea_qin_014a0","res://assets/ui/source/UI_Item_4_cf87ba3a63.png",348,1950,118,96,1,16,1,8),
        new(0,11,21219,"白无常之诡毒爪",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",32598,"UI_Item_4:wea_zhua_012a0","res://assets/ui/source/UI_Item_4_cf87ba3a63.png",1150,1702,102,116,8,4,10,0),
        new(0,100,13,"蓝鲸皮甲",1,"250634074a3038d672782c4a73cacfa8c9276a2018e63a82203a3bbc001c48e6",32872,"UI_Item_5:man1_arm_013a0","res://assets/ui/source/UI_Item_5_original.png",457,1816,94,112,10,4,16,4),
        new(0,101,2219,"伏魔金刚之战意装",3,"f1bd4d219cf326435500f25c9c7a113adab293912f73457dc9dbd9b1cf75baea",32686,"UI_Item_4:man1_tro_017a0","res://assets/ui/source/UI_Item_4_cf87ba3a63.png",1934,488,112,118,7,2,1,0),
        new(0,103,2219,"伏魔金刚之战意头盔",4,"d9269305cd623071ce0852f6140d8c703a05f1a49e1c582278a80dfbec8de439",32576,"UI_Item_4:man1_cap_017a0","res://assets/ui/source/UI_Item_4_cf87ba3a63.png",1686,720,118,114,1,2,1,4),
        new(0,4,108,"竹木弓",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",30619,"UI_Item:wea_gon_001a0","res://assets/ui/source/UI_Item_d6c2b728b1.png",1494,980,88,94,14,14,18,12),
        new(0,11,1,"黑铁爪",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",30663,"UI_Item_1:wea_zhua_001a0","res://assets/ui/source/UI_Item_1_48766e6738.png",309,1619,80,86,18,19,22,15),
        new(0,14,10016,"新手匕首",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",30672,"UI_Item:wea_dagger_01aa0","res://assets/ui/source/UI_Item_d6c2b728b1.png",124,124,120,118,0,0,0,2),
        new(0,0,3,"飞鱼手",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",10005,"UI_Item:wea_han_003a0","res://assets/ui/source/UI_Item_d6c2b728b1.png",1931,2,90,94,17,17,13,9),
        new(0,1,42,"柳叶刀",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",10007,"UI_Item:wea_dar_003a0","res://assets/ui/source/UI_Item_d6c2b728b1.png",2,856,120,120,0,0,0,0),
        new(0,7,1,"柳叶双刀",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",10002,"UI_Item:wea_ddao_001a0","res://assets/ui/source/UI_Item_d6c2b728b1.png",2,612,120,120,0,0,0,0),
        new(0,9,75,"判官笔",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",30591,"UI_Item:wea_bru_003a0","res://assets/ui/source/UI_Item_d6c2b728b1.png",246,485,116,120,0,0,4,0),
        new(0,5,29,"水火棍",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",30649,"UI_Item_1:wea_sta_003a0","res://assets/ui/source/UI_Item_1_48766e6738.png",1425,354,110,116,7,1,3,3),
        new(0,10,64,"玉韵琴",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",30641,"UI_Item_1:wea_qin_003a0","res://assets/ui/source/UI_Item_1_48766e6738.png",541,844,120,108,0,0,0,12),
        new(0,12,10013,"短笛",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",30617,"UI_Item:Wea_di_001a0","res://assets/ui/source/UI_Item_d6c2b728b1.png",1629,226,98,88,14,20,8,12),
        new(0,13,1,"白羽",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",10004,"UI_Item_1:Wea_lingzhi_001a0","res://assets/ui/source/UI_Item_1_48766e6738.png",246,734,118,120,1,0,1,0),
        new(0,6,97,"铁枪",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",10006,"UI_Item_1:wea_qan_001a0","res://assets/ui/source/UI_Item_1_48766e6738.png",766,1182,112,108,8,12,0,0),
        new(0,3,53,"戒刀",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",10001,"UI_Item:wea_bla_003a0","res://assets/ui/source/UI_Item_d6c2b728b1.png",1523,2,104,112,9,4,7,4),
        new(0,8,86,"锡杖",2,"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",30597,"UI_Item:wea_can_003a0","res://assets/ui/source/UI_Item_d6c2b728b1.png",364,363,118,118,0,0,2,2),
    });
    // Pure original itemTypeID lookup; does not admit inventory or issue equipment.
    internal static CombatTestItemIconIdentity? FindMobile(uint itemTypeId)
    {
        // NEW configured identities explicitly reuse an original icon; no original item identity is claimed.
        if(ConfiguredWeaponDefinitions.FindType(itemTypeId) is{} configured)return FindMobile(configured.VisualAlias);
        // Clothing remains its established independent presentation witness.
        if(itemTypeId==7595)return Items.SingleOrDefault(x=>x.IconId==32872);
        var weapon=CombatTestEquipmentAppearance.FindByUnity(itemTypeId);
        if(weapon is null)return null;
        return Items.SingleOrDefault(x=>x.Genre==weapon.Genre&&x.Detail==weapon.Detail&&
            x.Particular==weapon.Particular&&x.Name==weapon.Name&&x.Slot==2&&
            x.SourceSha256==CombatTestEquipmentAppearance.WeaponSourceSha256);
    }
    internal static CombatTestItemIconIdentity? Find(CombatTestItemSnapshot? item)
    {
        if(item is not {Genre:0,Quantity:1})return null;
        if(ConfiguredWeaponDefinitions.FindSource(item.Genre,item.Detail,item.Particular) is{} configured&&item.Name==configured.Name&&item.SourceCatalogSha256==CombatTestEquipmentAppearance.WeaponSourceSha256&&item.AllowedEquipmentSlot==2)return FindMobile(configured.VisualAlias);
        return Items.FirstOrDefault(x=>x.Genre==item.Genre&&x.Detail==item.Detail&&x.Particular==item.Particular&&
            x.Name==item.Name&&x.SourceSha256==item.SourceCatalogSha256&&x.Slot==item.AllowedEquipmentSlot&&
            (x.Slot!=2||item.WeaponType==item.Detail));
    }
}
