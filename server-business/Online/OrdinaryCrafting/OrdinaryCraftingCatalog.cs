using System.Text;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryCrafting;

internal sealed class OrdinaryCraftingCatalog
{
    internal static OrdinaryCraftingRecipe Recipe(int known) => OrdinaryCraftingDefinitions.Recipe(1) with { KnownLevel = known };
    internal static OrdinaryCraftingRecipe RecipeFor(int id, int known) => OrdinaryCraftingDefinitions.Recipe(id) with { KnownLevel = known };
    internal OrdinaryCraftingCatalog(string root)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var recipe = Row(root, "recipe.txt", 2);
        var family = Row(root, "skills_compose.txt", 2);
        var item = Row(root, "usable.txt", 40);
        Require(recipe, ("ID", "1"), ("Name", "窝头"), ("Belong", "1"), ("ProduceGenre", "1"), ("ProduceSub", "1"), ("ProduceDetail", "1"),
            ("Level", "1"), ("StaminaCost", "2"), ("ExpGain", "0"), ("RecipeDetail", "1"), ("MakeTime", "54"), ("NeedMore", "0"),
            ("Stuff1Num", ""), ("Stuff2Num", ""), ("Stuff3Num", ""), ("Stuff4Num", ""), ("ToolNum", ""), ("SecProduceRate", ""));
        var bandage = Row(root, "recipe.txt", 3);
        var bandageItem = Row(root, "usable.txt", 53);
        Require(bandage, ("ID", "2"), ("Name", "绷带"), ("Belong", "1"), ("ProduceGenre", "1"), ("ProduceSub", "0"), ("ProduceDetail", "1"),
            ("Level", "1"), ("StaminaCost", "10"), ("ExpGain", "0"), ("RecipeDetail", "1"), ("MakeTime", "54"), ("NeedMore", "0"),
            ("Stuff1Num", ""), ("Stuff2Num", ""), ("Stuff3Num", ""), ("Stuff4Num", ""), ("ToolNum", ""), ("SecProduceRate", ""));
        Require(bandageItem, ("", "绷带"), ("大类型", "1"), ("副类型", "0"), ("详细类别", "1"), ("重量", "0"), ("最大叠加数量", "999"), ("等级", "1"));
        Require(family, ("ID", "1"), ("Name", "家传技艺"));
        Require(item, ("", "窝头"), ("大类型", "1"), ("副类型", "1"), ("详细类别", "1"), ("重量", "0"), ("最大叠加数量", "999"), ("等级", "1"));
    }
    private static Dictionary<string, string> Row(string root, string name, int line)
    {
        byte[] bytes = ResourceAssetBytes.ReadFile(Path.Combine(root, name), 2*1024*1024);
        string[] rows = ResourceAssetBytes.Text(bytes, Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback)).Split('\n');
        var keys = rows[0].Split('\t'); var values = rows[line - 1].Split('\t');
        return keys.Select((key, index) => (key, value: index < values.Length ? values[index] : "")).ToDictionary(x => x.key, x => x.value);
    }
    private static void Require(Dictionary<string, string> row, params (string Key, string Value)[] fields)
    {
        foreach (var (key, value) in fields) if (row.GetValueOrDefault(key) != value) throw new InvalidDataException("crafting_source_row:" + key);
    }
}
