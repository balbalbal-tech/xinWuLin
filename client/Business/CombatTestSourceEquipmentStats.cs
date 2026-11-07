using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Original GS 5988037 item source values, not current actor damage or upgraded instance stats.
// Exact admitted source rows only. Empty cells remain absent, never invented zero values.
internal static class CombatTestSourceEquipmentStats
{
    internal static string Describe(CombatTestItemSnapshot? item)
    {
        if (item is not { Genre: 0, Quantity: 1 } || item.AllowedEquipmentSlot is <1 or >5) return string.Empty;
        (string Name, int Slot, string Sha, string Text) row = (item.Detail, item.Particular) switch
        {
            (0, 4219) => ("护法罗汉之斗气手", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 245～490；内功 210～420"), // weapon.txt:379
            (1, 6219) => ("秘毒刺客之隐秘针", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 145～290"), // weapon.txt:393
            (2, 14219) => ("无我道人之四象法剑", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 160～320；内功 280～560"), // weapon.txt:457
            (3, 2219) => ("伏魔金刚之战意刀", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 240～480"), // weapon.txt:355
            (4, 18219) => ("奋威将军之穿甲弓", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 160～320"), // weapon.txt:505
            (5, 2219) => ("伏魔金刚之战意棍", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 200～400"), // weapon.txt:363
            (6, 17219) => ("奋武将军之透甲枪", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 125～375"), // weapon.txt:489
            (7, 20219) => ("黑无常之猛毒刀", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 180～360；内功 250～500"), // weapon.txt:521
            (8, 3219) => ("传经法师之禅静杖", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 180～360；内功 245～490"), // weapon.txt:371
            (9, 15219) => ("闲云侠道之灵风刺", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 160～320"), // weapon.txt:473
            (10, 9219) => ("海月使之法音琴", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 190～380；内功 210～420"), // weapon.txt:411
            (11, 21219) => ("白无常之诡毒爪", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 180～360；内功 210～420"), // weapon.txt:537
            (12, 9) => ("悬虹", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 113～225；内功 59～99"), // weapon.txt:218
            (13, 9) => ("销魂", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 147～294；内功 123～247"), // weapon.txt:232
            (14, 10011) => ("匕首11", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 252～504"), // weapon.txt:1079
            (100, 13) => ("蓝鲸皮甲", 1, "250634074a3038d672782c4a73cacfa8c9276a2018e63a82203a3bbc001c48e6", "外防 35；内防 10"), // cloth.txt:14
            (101, 2219) => ("伏魔金刚之战意装", 3, "f1bd4d219cf326435500f25c9c7a113adab293912f73457dc9dbd9b1cf75baea", "外防 24；内防 12"), // shoe.txt:196
            (103, 2219) => ("伏魔金刚之战意头盔", 4, "d9269305cd623071ce0852f6140d8c703a05f1a49e1c582278a80dfbec8de439", "外防 20；内防 12"), // cap.txt:196
            (102, 10) => ("墨玉玉佩", 5, "a20dd1585d628da9c5a3eb7ac571a4231221d71338df3e8c821790bba33fd448", "原表未列基础攻防"), // ring.txt:11
            (3, 53) => ("戒刀", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 20～40"), // weapon.txt:98
            (8, 86) => ("锡杖", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 13～27；内功 22～44"), // weapon.txt:140
            (9, 75) => ("判官笔", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 14～28"), // weapon.txt:126
            (4, 108) => ("竹木弓", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 10～24"), // weapon.txt:168
            (7, 1) => ("柳叶双刀", 2, "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "外功 13～27；内功 22～44"), // weapon.txt:196
            _ => (string.Empty, 0, string.Empty, string.Empty)
        };
        if (item.Name != row.Name || item.AllowedEquipmentSlot != row.Slot || item.SourceCatalogSha256 != row.Sha ||
            item.WeaponType != (row.Slot == 2 ? item.Detail : -1) || row.Text.Length == 0) return string.Empty;
        return "原表基础属性（非角色最终值/强化值）：\n" + row.Text + "\n";
    }
}
