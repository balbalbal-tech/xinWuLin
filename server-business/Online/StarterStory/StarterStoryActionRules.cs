using System.Globalization;
using Jianxia2.BusinessHost.SourceItems;
using System.Text.Json;
namespace Jianxia2.BusinessHost.StarterStory;

internal enum StarterStoryActionKind { Experience, Cash, AddTaskVariable, SetTaskVariable, Statistic, SourceItem }
internal sealed record StarterStoryAction(int SourceId, StarterStoryActionKind Kind, int Key, int Amount, string Text, string SourceName="");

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
    internal static StarterStoryActionRules Compile(string acceptIds, string finishIds, JsonElement rows, SourceItemCatalog? itemCatalog=null)
    {
        if (rows.ValueKind != JsonValueKind.Array || rows.GetArrayLength() > 4096)
            throw new InvalidDataException("starter_action_rows");
        var definitions = new Dictionary<int, StarterStoryAction>();
        foreach (var row in rows.EnumerateArray())
        {
            if (!row.TryGetProperty("cells", out var values) || values.ValueKind != JsonValueKind.Array || values.GetArrayLength() != 10)
                throw new InvalidDataException("starter_action_cells");
            var cells = values.EnumerateArray().Select(x => x.ValueKind == JsonValueKind.String ? x.GetString()! : throw new InvalidDataException("starter_action_cell_type")).ToArray();
            int id = Positive(cells[0]);
            if (!SourceHandlers.TryGetValue(cells[1], out var handler))
                throw new InvalidDataException("starter_action_kind_unsupported");
            StarterStoryAction action = handler(id, cells, itemCatalog);
            if (!definitions.TryAdd(id, action)) throw new InvalidDataException("starter_action_duplicate_definition");
        }
        var accept = Resolve(acceptIds, definitions); var finish = Resolve(finishIds, definitions);
        return new(accept, finish);
    }
    // Source type names are configuration keys, not executable method names.
    // Registration is closed and ordinal; a new GS row type remains unsupported
    // until its bounded host adapter and durable transaction contract are proven.
    private static readonly IReadOnlyDictionary<string, Func<int, string[], SourceItemCatalog?, StarterStoryAction>> SourceHandlers =
        new System.Collections.ObjectModel.ReadOnlyDictionary<string, Func<int, string[], SourceItemCatalog?, StarterStoryAction>>(
            new Dictionary<string, Func<int, string[], SourceItemCatalog?, StarterStoryAction>>(StringComparer.Ordinal)
            {
                ["Exp"] = static (id, cells, _) => CompileAmount(id, cells, StarterStoryActionKind.Experience),
                ["Money"] = static (id, cells, _) => CompileAmount(id, cells, StarterStoryActionKind.Cash),
                ["Tv"] = static (id, cells, _) => CompileVariable(id, cells),
                ["Stat"] = static (id, cells, _) => CompileStatistic(id, cells),
                ["Item"] = CompileItem
            });

    private static StarterStoryAction CompileAmount(int id, string[] cells, StarterStoryActionKind kind)
    {
        EmptyAfter(cells, 3);
        return new(id, kind, 0, Positive(cells[2]), "");
    }
    private static StarterStoryAction CompileVariable(int id, string[] cells)
    {
        EmptyAfter(cells, 5); int key = Positive(cells[2]);
        // Preserve the existing persistence-owned capability and assignment flag
        // interpretation. No arbitrary variable or additional source mode admitted.
        if(!StarterStoryAdmissionPolicy.Shipping.AllowsVariable(key)||!int.TryParse(cells[3],NumberStyles.None,CultureInfo.InvariantCulture,out int amount)||amount<0)
            throw new InvalidDataException("starter_action_variable_capability");
        if(cells[4].Length!=0&&!int.TryParse(cells[4],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out _))
            throw new InvalidDataException("starter_action_variable_assignment_flag");
        return new(id,cells[4].Length==0?StarterStoryActionKind.AddTaskVariable:StarterStoryActionKind.SetTaskVariable,key,amount,"");
    }
    private static StarterStoryAction CompileStatistic(int id, string[] cells)
    {
        EmptyAfter(cells, 4);
        if (!StarterStoryAdmissionPolicy.Shipping.AllowsStatisticText(cells[2],cells[3])) throw new InvalidDataException("starter_action_statistic_capability");
        return new(id, StarterStoryActionKind.Statistic, 0, Positive(cells[3]), cells[2]);
    }
    private static StarterStoryAction CompileItem(int id, string[] cells, SourceItemCatalog? itemCatalog)
    {
        EmptyAfter(cells, 4);
        try { _=(itemCatalog??SourceItemCatalog.Shipping).ResolveGrantArguments(cells[2],cells[3]); }
        catch(InvalidOperationException e) { throw new InvalidDataException("starter_action_item_capability:"+e.Message,e); }
        return new(id, StarterStoryActionKind.SourceItem, 0, 1, cells[2],cells[3]);
    }

    private static StarterStoryAction[] Resolve(string references, Dictionary<int, StarterStoryAction> definitions)
    {
        if (references.Length == 0) return [];
        if (references.Length > 512) throw new InvalidDataException("starter_action_references");
        var ids = references.Split('&').Select(Positive).ToArray();
        if (ids.Length > 32 || ids.Distinct().Count() != ids.Length) throw new InvalidDataException("starter_action_reference_domain");
        return ids.Select(id => definitions.TryGetValue(id, out var action) ? action : throw new InvalidDataException("starter_action_reference_missing")).ToArray();
    }
    private static int Positive(string value) => int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int number) && number > 0 ? number : throw new InvalidDataException("starter_action_positive_integer");
    private static void EmptyAfter(string[] cells, int start)
    {
        // Original gtask_data reads only columns3..8. Columns9..10 are comments.
        if (cells.Skip(start).Take(8-start).Any(x => x.Length != 0)) throw new InvalidDataException("starter_action_extra_parameters");
    }
}

