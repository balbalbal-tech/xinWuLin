namespace Jianxia2.Shared;

// NEW isolated-test ordering, not the original game's sorting or stack rules.
public static class CombatTestBagOrder
{
    public const string Action = "sort-bag";
    public const int Capacity = 64;

    public static long[] Cells(IEnumerable<(long Id, int Genre, int Detail, int Particular)> entries)
    {
        var items = entries.Take(Capacity + 1).ToArray();
        if (items.Length > Capacity || items.Any(i => i.Id <= 0 || i.Genre < 0 || i.Detail < 0 || i.Particular < 0) ||
            items.Select(i => i.Id).Distinct().Count() != items.Length)
            throw new ArgumentException("combat_test_bag_order_invalid");
        var cells = new long[Capacity];
        var ordered = items.OrderBy(i => i.Genre).ThenBy(i => i.Detail).ThenBy(i => i.Particular).ThenBy(i => i.Id).ToArray();
        for (int index = 0; index < ordered.Length; index++) cells[index] = ordered[index].Id;
        return cells;
    }
}
