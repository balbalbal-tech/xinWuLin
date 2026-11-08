using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Original GS 5988037 item source column 20. Text only, not eligibility or stats.
internal static class CombatTestSourceArmorDescription
{
    internal static string Get(CombatTestItemSnapshot? item)
    {
        if (item is not { Genre: 0, Quantity: 1, WeaponType: -1 }) return string.Empty;
        (string Name, int Slot, string Sha, string Text) row = (item.Detail, item.Particular) switch
        {
            (100, 13) => ("蓝鲸皮甲", 1, "250634074a3038d672782c4a73cacfa8c9276a2018e63a82203a3bbc001c48e6", "猎杀海中蓝鲸，用其皮制成的皮衣，异常腻滑，可卸解外力伤害"), // cloth.txt:14
            (101, 2219) => ("伏魔金刚之战意装", 3, "f1bd4d219cf326435500f25c9c7a113adab293912f73457dc9dbd9b1cf75baea", "少林俗家弟子，经历重重试炼，方可称为伏魔金刚，着法裤一条，名曰战意"), // shoe.txt:196
            (103, 2219) => ("伏魔金刚之战意头盔", 4, "d9269305cd623071ce0852f6140d8c703a05f1a49e1c582278a80dfbec8de439", "少林俗家弟子，经历重重试炼，方可称为伏魔金刚，着法帽一顶，名曰战意"), // cap.txt:196
            (102, 10) => ("墨玉玉佩", 5, "a20dd1585d628da9c5a3eb7ac571a4231221d71338df3e8c821790bba33fd448", "墨玉石制作的玉佩，隐隐传来一股暖意"), // ring.txt:11
            _ => (string.Empty, 0, string.Empty, string.Empty)
        };
        if (item.Name != row.Name || item.AllowedEquipmentSlot != row.Slot ||
            item.SourceCatalogSha256 != row.Sha || row.Text.Length == 0) return string.Empty;
        return "原GS装备说明：" + row.Text + "\n";
    }
}
