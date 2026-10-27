using System.Globalization;
using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;

namespace Jianxia2.BusinessHost.CityTour;

// Finite local source-row interpretation, not original Lua execution. Historical
// source labels preserve existing receipts; actual loaded bytes are diagnostic only.
internal static class FemaleStoryCatalog
{
    internal const string VisualSha256 = "b9a3440a07bde164424718784c1441ea7e74c4af951cfeec99828d7354d876dc";
    internal const string SourceSha256 = "d5db7cc602d0a8b32064a8cc3470ec65b14871fc20d444e177944f54bb776941";
    internal static IReadOnlyList<CityTourDefinition> Load(string root, IReadOnlyDictionary<string, string[]> sources)
        => Load(root,sources,null);
    internal static IReadOnlyList<CityTourDefinition> Load(string root, IReadOnlyDictionary<string, string[]> sources, IDictionary<string,string>? observed)
    {
        byte[] visual = CityTourCatalog.ReadVerified(Path.Combine(root, "female-visual-identity.json"), 4617, VisualSha256);
        byte[] bytes = CityTourCatalog.ReadVerified(Path.Combine(root, "female-source-contract.json"), 7177, SourceSha256);
        observed?.Add("female-visual-identity.json",Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(visual)).ToLowerInvariant());
        observed?.Add("female-source-contract.json",Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant());
        using var parsed = ResourceAssetBytes.ParseJson(bytes);
        var c = parsed.RootElement;
        if (c.GetProperty("sourceCommit").GetString() != StarterStoryCatalog.SourceCommit ||
            !c.GetProperty("taskIds").EnumerateArray().Select(v => v.GetInt32()).SequenceEqual(CityTourPolicy.FemaleCityTaskIds))
            throw new InvalidDataException("female_story_source_scope");
        // base*SourceSha256 declarations are provenance, not fixed artifact admission.
        // Actual selected rows still bind to the same owned source tables below.
        foreach (var (property, path) in new[] { ("tasks", "settings/gtask/gtask_main.txt"),
            ("conditions", "settings/gtask/gtask_condition.txt"), ("actionsAndRewards", "settings/gtask/gtask_prize.txt"),
            ("dialogs", "settings/gtask/gtask_dialog.txt") })
            foreach (var row in c.GetProperty(property).EnumerateArray()) CityTourCatalog.VerifyRow(row, sources[path]);
        foreach (var row in c.GetProperty("navigation").EnumerateArray())
        {
            var values = CityTourCatalog.Cells(row);
            if (!sources["settings/npc_search.ini"].Skip(row.GetProperty("line").GetInt32() - 1).Take(values.Length).SequenceEqual(values))
                throw new InvalidDataException("female_story_navigation_source");
        }
        var result = new List<CityTourDefinition>();
        foreach (var row in c.GetProperty("tasks").EnumerateArray())
        {
            var cells = CityTourCatalog.Cells(row);
            int id = int.Parse(cells[1], CultureInfo.InvariantCulture);
            if (id is not (265 or 267) || cells[2] != "0" || cells[5] != (id == 265 ? "297&804&806" : "299") ||
                cells[6] != "" || cells[7] != "241" || cells[8] != (id == 265 ? "253&246" : "254&246") ||
                cells[9] != "3;50" || cells[10] != "3;50" || cells[11] != "-1" || cells[12] != "-1")
                throw new InvalidDataException("female_story_task_source");
            var accept = CityTourCatalog.Cells(c.GetProperty("dialogs").EnumerateArray().Single(d => CityTourCatalog.Cells(d)[0] == cells[1] && CityTourCatalog.Cells(d)[1] == "get_talk"));
            var finish = CityTourCatalog.Cells(c.GetProperty("dialogs").EnumerateArray().Single(d => CityTourCatalog.Cells(d)[0] == cells[1] && CityTourCatalog.Cells(d)[1] == "finish_talk"));
            var story = new StarterStoryDefinition(id, cells[0], cells[3], cells[4], CityTourCatalog.NpcKey(cells[3]), CityTourCatalog.NpcKey(cells[4]),
                CityTourCatalog.Dialogue(accept), CityTourCatalog.Dialogue(finish), accept[23], finish[23], row.GetProperty("line").GetInt32());
            var item = id == 265 ? CityTourCatalog.Bag : CityTourCatalog.Jade;
            result.Add(new(story, id == 265 ? 263 : 265, Array.AsReadOnly(new[] { new CityTourReward(item.PrizeId, "Item", item.Quantity, item), new CityTourReward(246, "Exp", 20) })));
        }
        if (result.Count != 2) throw new InvalidDataException("female_story_task_count");
        return result.AsReadOnly();
    }
}
