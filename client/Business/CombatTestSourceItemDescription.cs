using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Read-only original GS item column 20 (说明文字), not Unity TextMgr.
// Fixed GS 5988037fa7f800370581c30c23d3b12a37655a9c. No eligibility or action rules.
internal static class CombatTestSourceItemDescription
{
    private const string WeaponSourceSha256 = "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e";
    internal static string Get(CombatTestItemSnapshot? item)
    {
        if (item is { AllowedEquipmentSlot: not 2 }) return CombatTestSourceArmorDescription.Get(item);
        if (item is not { Genre: 0, AllowedEquipmentSlot: 2, Quantity: 1 } ||
            item.SourceCatalogSha256 != WeaponSourceSha256 || item.WeaponType != item.Detail) return string.Empty;
        (string Name, string Text) row = (item.Detail, item.Particular) switch
        {
            (0, 4219) => ("护法罗汉之斗气手", "少林武僧弟子，须勤练少林秘传绝技，遍胜诸僧，方可称为护法罗汉，佩以镶金拳护手一对，名曰斗气"), // source line 379
            (1, 6219) => ("秘毒刺客之隐秘针", "唐门弟子武功小成之日，可能委以秘密任务，若得成功，可获秘毒刺客之号，佩以祖传暗器秘隐针"), // source line 393
            (2, 14219) => ("无我道人之四象法剑", "武当道家弟子通晓五行，熟知玄门之术，已至无我之境，佩剑名曰四象"), // source line 457
            (3, 2219) => ("伏魔金刚之战意刀", "少林俗家弟子，经历重重试炼，方可称为伏魔金刚，佩以宝刀一把，名曰战意"), // source line 355
            (4, 18219) => ("奋威将军之穿甲弓", "杨门弓骑弟子立赫赫战功者，升至将军衔，号奋威将军，持千年古藤所制穿甲弓"), // source line 505
            (5, 2219) => ("伏魔金刚之战意棍", "少林俗家弟子，经历重重试炼，方可称为伏魔金刚，佩以法棍一根，名曰战意"), // source line 363
            (6, 17219) => ("奋武将军之透甲枪", "杨门枪骑弟子立赫赫战功者，升至将军衔，号奋武将军，持玄铁铸就之透骨枪"), // source line 489
            (7, 20219) => ("黑无常之猛毒刀", "五毒邪侠弟子修炼百种使毒之术，无一不精者，由教主亲赐名号为黑无常，其刀无甚机巧，唯毒性甚猛"), // source line 521
            (8, 3219) => ("传经法师之禅静杖", "少林禅僧弟子，须遍历人世疾苦，佛法大成，方可称为传经法师，佩以佛杖一根，名曰禅静杖"), // source line 371
            (9, 15219) => ("闲云侠道之灵风刺", "武当俗家弟子需下山游历，行侠仗义，世人尊称为闲云侠道，其笔招清灵如风，故号灵风"), // source line 473
            (10, 9219) => ("海月使之法音琴", "峨嵋俗家弟子于月圆之夜，峨嵋金顶之颠，静意而奏，偶得浮云尽起，便可悟得无比玄妙，号海月使，持法音琴"), // source line 411
            (11, 21219) => ("白无常之诡毒爪", "五毒蛊师弟子修炼万蛊之术，可驭蠶蛊而不伤己者，由教主亲赐名号为白无常，其爪看似平常，实含蛊毒无数，甚为诡异"), // source line 537
            (12, 9) => ("悬虹", "据说是西域传入中原的笛子，两端略大，其音浑厚，较为罕见"), // source line 218
            (13, 9) => ("销魂", "此物只应天上有，人间难得几度寻。不知是何材料制成，扇上巨大宝石蓝光闪过，见扇者皆不醒人事。"), // source line 232
            (14, 10011) => ("匕首11", "内网测试专用"), // source line 1079
            (3, 53) => ("戒刀", "佛门僧人云游时随身十八法器之一，只得割切三衣，不得杀生，故名曰“戒”"), // source line 98
            (8, 86) => ("锡杖", "僧人云游时随身携带十八法器之一，可驱赶蛇虫振锡化缘，亦可卫道降魔"), // source line 140
            (9, 75) => ("判官笔", "江湖奇门兵器，武林高手以之封穴截脉，犹如阴界判官，赦生断死，随心所欲"), // source line 126
            (4, 108) => ("竹木弓", "为弓中最普遍的一种，射距较近，杀伤力小"), // source line 168
            (7, 1) => ("柳叶双刀", "刀形如柳叶般的双刀"), // source line 196
            _ => (string.Empty, string.Empty)
        };
        // Exact tuple, source and name only. Unknown/configured items keep existing details.
        return item.Name == row.Name && row.Text.Length > 0
            ? "原GS武器说明：" + row.Text.Replace("\\n", "\n", StringComparison.Ordinal) + "\n"
            : string.Empty;
    }
}
