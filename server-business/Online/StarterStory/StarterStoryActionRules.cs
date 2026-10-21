using System.Globalization;
using System.Text.Json;
namespace Jianxia2.BusinessHost.StarterStory;

internal enum StarterStoryActionKind { Experience, Cash, AddTaskVariable, SetTaskVariable, Statistic, SourceItem }
internal sealed record StarterStoryAction(int SourceId, StarterStoryActionKind Kind, int Key, int Amount, string Text);

// Compile verified original references, not task-ID branches. This is a bounded
// host action vocabulary, not arbitrary original Lua/native equivalence.
internal sealed class StarterStoryActionRules
{
    internal IReadOnlyList<StarterStoryAction> Accept { get; }
    internal IReadOnlyList<StarterStoryAction> Finish { get; }
    internal long FinishCash { get; }
    internal int FinishItemCount { get; }
    private StarterStoryActionRules(StarterStoryAction[] accept, StarterStoryAction[] finish)
    {
        Accept = Array.AsReadOnly(accept); Finish = Array.AsReadOnly(finish);
        FinishCash = finish.Where(x => x.Kind == StarterStoryActionKind.Cash).Sum(x => (long)x.Amount);
        FinishItemCount = finish.Count(x => x.Kind == StarterStoryActionKind.SourceItem);
    }
    internal static StarterStoryActionRules Compile(string acceptIds, string finishIds, JsonElement rows)
    {
        if (rows.ValueKind != JsonValueKind.Array || rows.GetArrayLength() is < 1 or > 256)
            throw new InvalidDataException("starter_action_rows");
        var definitions = new Dictionary<int, StarterStoryAction>();
        foreach (var row in rows.EnumerateArray())
        {
            if (!row.TryGetProperty("cells", out var values) || values.ValueKind != JsonValueKind.Array || values.GetArrayLength() != 10)
                throw new InvalidDataException("starter_action_cells");
            var cells = values.EnumerateArray().Select(x => x.ValueKind == JsonValueKind.String ? x.GetString()! : throw new InvalidDataException("starter_action_cell_type")).ToArray();
            int id = Positive(cells[0]); StarterStoryAction action;
            switch (cells[1])
            {
                case "Exp": case "Money":
                    EmptyAfter(cells, 3);
                    action = new(id, cells[1] == "Exp" ? StarterStoryActionKind.Experience : StarterStoryActionKind.Cash, 0, Positive(cells[2]), "");
                    break;
                case "Tv":
                    EmptyAfter(cells, 5); int key = Positive(cells[2]);
                    // Persistence owns the canonical acceptance counter and the
                    // recovered reset; arbitrary writable variables stay closed.
                    if (key == 3359 && cells[3] == "1" && cells[4] == "") action = new(id, StarterStoryActionKind.AddTaskVariable, key, 1, "");
                    else if (key == 3378 && cells[3] == "0" && cells[4] == "1") action = new(id, StarterStoryActionKind.SetTaskVariable, key, 0, "");
                    else throw new InvalidDataException("starter_action_variable_capability");
                    break;
                case "Stat":
                    EmptyAfter(cells, 4);
                    if (cells[2] != "MainTask_New1B" || cells[3] != "1") throw new InvalidDataException("starter_action_statistic_capability");
                    action = new(id, StarterStoryActionKind.Statistic, 0, 1, cells[2]); break;
                case "Item":
                    EmptyAfter(cells, 4);
                    if (cells[2] != "0,0,10015,1,1,-1,-1,-1,-1,-1,-1" || cells[3] != "侠少护腕") throw new InvalidDataException("starter_action_item_capability");
                    action = new(id, StarterStoryActionKind.SourceItem, 0, 1, cells[2]); break;
                default: throw new InvalidDataException("starter_action_kind_unsupported");
            }
            if (!definitions.TryAdd(id, action)) throw new InvalidDataException("starter_action_duplicate_definition");
        }
        var accept = Resolve(acceptIds, definitions); var finish = Resolve(finishIds, definitions);
        if (accept.Count(x => x.Kind == StarterStoryActionKind.AddTaskVariable) != 1 ||
            accept.Any(x => x.Kind is not (StarterStoryActionKind.AddTaskVariable or StarterStoryActionKind.SetTaskVariable)) ||
            finish.Any(x => x.Kind == StarterStoryActionKind.AddTaskVariable) || finish.Count(x => x.Kind == StarterStoryActionKind.SourceItem) > 1)
            throw new InvalidDataException("starter_action_phase_capability");
        return new(accept, finish);
    }
    private static StarterStoryAction[] Resolve(string references, Dictionary<int, StarterStoryAction> definitions)
    {
        if (string.IsNullOrEmpty(references) || references.Length > 512) throw new InvalidDataException("starter_action_references");
        var ids = references.Split('&').Select(Positive).ToArray();
        if (ids.Length > 32 || ids.Distinct().Count() != ids.Length) throw new InvalidDataException("starter_action_reference_domain");
        return ids.Select(id => definitions.TryGetValue(id, out var action) ? action : throw new InvalidDataException("starter_action_reference_missing")).ToArray();
    }
    private static int Positive(string value) => int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int number) && number > 0 ? number : throw new InvalidDataException("starter_action_positive_integer");
    private static void EmptyAfter(string[] cells, int start)
    {
        if (cells.Skip(start).Any(x => x.Length != 0)) throw new InvalidDataException("starter_action_extra_parameters");
    }
}
