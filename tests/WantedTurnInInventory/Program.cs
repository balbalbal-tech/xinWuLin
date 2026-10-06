using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.WantedQuest;

int checks = 0;
void Check(bool condition, string name)
{
    ++checks;
    if (!condition) throw new Exception("FAILED: " + name);
}
void Reject(Action action, string name)
{
    try { action(); }
    catch (Exception ex) when (ex is InvalidDataException or ArgumentException or JsonException)
    { ++checks; return; }
    throw new Exception("FAILED: expected rejection: " + name);
}
string Snapshot(StoredTurnInInventory state) => JsonSerializer.Serialize(state);
StoredTurnInInventory Clone(StoredTurnInInventory state) => JsonSerializer.Deserialize<StoredTurnInInventory>(Snapshot(state))!;
StoredTurnInItem Item(int id, int g, int d, int p, int count = 1, int status = 0) =>
    new() { ItemIndex = id, Genre = g, Detail = d, Particular = p, Quantity = count, RawStatus = status };
StoredTurnInInventory Empty(int width = 4, int height = 3) =>
    new() { Version = 1, CompleteSnapshot = true, Width = width, Height = height,
        Grid = Enumerable.Repeat(0, width * height).ToList(), MaximumWeight = 100, NextItemIndex = 1, Items = [] };
double?[] Call(TurnInItemTemplate template) => template.RewardLuaArity == 4 ?
    [template.Genre, template.Detail, template.Particular, 1] :
    [template.Genre, template.Detail, template.Particular, 1, 1, null, null, null, null, null, null, null, null];

string source = Path.Combine(AppContext.BaseDirectory, "ItemSources");
TurnInItemCatalog catalog = TurnInItemCatalog.LoadVerified(source);
Check(catalog.Templates.Count == 6, "all six exact templates");
Check(TurnInItemCatalog.SourceCommit == "5988037fa7f800370581c30c23d3b12a37655a9c", "source commit");
Reject(() => catalog.Get(2, 1, 338), "particular alone is not identity");
Reject(() => catalog.Get(99, 99, 99), "unknown template has no fallback");
using (JsonDocument document = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(source, "reward-item-records.json"))))
{
    foreach (JsonElement row in document.RootElement.GetProperty("rows").EnumerateArray())
    {
        int[] gdp = row.GetProperty("gdp").EnumerateArray().Select(value => value.GetInt32()).ToArray();
        TurnInItemTemplate template = catalog.Get(gdp[0], gdp[1], gdp[2]);
        Check(template.Name == row.GetProperty("name").GetString(), "reward original name");
        Check(template.SourcePath == row.GetProperty("sourcePath").GetString() &&
            template.SourceLine == row.GetProperty("sourceLine").GetInt32(), "reward original source location");
        Check(template.SourceRowSha256 == row.GetProperty("lineSha256").GetString(), "reward original row hash");
        Check(template.Weight == 0 && template.MaximumStack == 9999, "reward original zero weight and stack cap");
        Check(template.RawFields.SequenceEqual(row.GetProperty("allRawCells").EnumerateArray().Select(value => value.GetString()!)), "every original raw reward field");
        Check(Call(template).SequenceEqual(row.GetProperty("luaArguments").EnumerateArray().Select(value => value.ValueKind == JsonValueKind.Null ? (double?)null : value.GetDouble())), "actual reward vector including nils");
        Check(TurnInInventory.NormalizeAddItem(Call(template)).SequenceEqual(row.GetProperty("nativeNormalized15Integers").EnumerateArray().Select(value => value.GetInt32())), "original normalization");
    }
}
using (JsonDocument document = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(source, "warrant-record.json"))))
{
    TurnInItemTemplate warrant = catalog.Get(2, 0, 338);
    Check(warrant.Name == "通缉令" && warrant.Weight == 1 && warrant.MaximumStack == 1 && warrant.RewardLuaArity == 0, "warrant exact metadata");
    Check(warrant.RawFields.SequenceEqual(document.RootElement.GetProperty("rawFields").EnumerateArray().Select(value => value.GetString()!)), "every original raw warrant field");
    Check(warrant.RawFields[25] == "2", "uninterpreted original trade-column value preserved");
}

string temporary = Path.Combine(Path.GetTempPath(), "wanted-inventory-tests-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temporary);
try
{
    foreach (string file in Directory.GetFiles(source)) File.Copy(file, Path.Combine(temporary, Path.GetFileName(file)));
    foreach (string row in Directory.GetFiles(temporary, "*.row"))
    {
        byte[] bytes = File.ReadAllBytes(row);
        byte[] changed = (byte[])bytes.Clone(); changed[0] ^= 1;
        File.WriteAllBytes(row, changed);
        Reject(() => TurnInItemCatalog.LoadVerified(temporary), "same-length source row corruption");
        File.WriteAllBytes(row, bytes[..^1]);
        Reject(() => TurnInItemCatalog.LoadVerified(temporary), "source row truncation");
        File.WriteAllBytes(row, [.. bytes, 0]);
        Reject(() => TurnInItemCatalog.LoadVerified(temporary), "source row one-byte excess");
        File.WriteAllBytes(row, bytes);
    }
    Check(TurnInItemCatalog.LoadVerified(temporary).Templates.Count == 6, "repaired exact bytes load");
    string oversized = Path.Combine(temporary, "reward-2-2-8.row");
    File.WriteAllBytes(oversized, new byte[2 * 1024 * 1024]);
    Reject(() => TurnInItemCatalog.LoadVerified(temporary), "oversized row bounded rejection");
}
finally { Directory.Delete(temporary, true); }

StoredTurnInInventory state = Empty();
state.Grid[1] = 4; state.Grid[2] = 4; state.Grid[7] = 2; state.Grid[10] = -10;
state.Items = [Item(2, 2, 0, 338), Item(4, 2, 2, 8, 9998, 17)]; state.NextItemIndex = 5;
var inventory = new TurnInInventory(state, catalog);
Check(inventory.FreeCells == 9, "actual nonpositive grid cells counted");
Check(inventory.CurrentWeight == 1 && inventory.MaximumWeight == 100, "weight from complete instances counted once per footprint");
Check(inventory.Count(2, 2, 8) == 9998 && inventory.Count(2, 0, 338) == 1, "actual count quantities");
Check(inventory.MaximumWeight - inventory.CurrentWeight == 99, "99 remaining despite zero-weight prize");
state.MaximumWeight = 101;
Check(inventory.MaximumWeight - inventory.CurrentWeight == 100, "100 remaining despite zero-weight prize");
TurnInItemResult result = inventory.AddItem(Call(catalog.Get(2, 2, 8)));
Check(result == new TurnInItemResult(1, 5) && state.Grid[0] == 5 && state.NextItemIndex == 6, "lowest cell actual creation stable id");
Check(state.Items.Single(item => item.ItemIndex == 5).Quantity == 1 && state.Items.Single(item => item.ItemIndex == 4).Quantity == 9998, "new host no-merge policy");
Check(state.Items.Single(item => item.ItemIndex == 5).RawStatus == 1 && state.Items.Single(item => item.ItemIndex == 4).RawStatus == 17, "raw status retained without semantics");
Check(inventory.CurrentWeight == 1 && inventory.FreeCells == 8 && inventory.Count(2, 2, 8) == 9999, "creation observed through authoritative queries");
state.Items.Add(Item(8, 2, 0, 338)); state.Grid[3] = 8; state.Grid[4] = 8; state.NextItemIndex = 9;
Check(inventory.Count(2, 0, 338) == 2, "handler-time change visible to count");
Check(inventory.Remove(2, 0, 338, 1, 1) == 1 && state.Items.All(item => item.ItemIndex != 8) && state.Items.Any(item => item.ItemIndex == 2), "delete lowest occupied slot rather than lowest id");
Check(state.Grid[3] == 0 && state.Grid[4] == 0 && inventory.CurrentWeight == 1 && state.NextItemIndex == 9, "delete whole footprint without recycling identity");
Check(inventory.Remove(2, 0, 338, 1) == 1 && inventory.CurrentWeight == 0 && inventory.Count(2, 0, 338) == 0, "last warrant deleted actual weight/count");
string before = Snapshot(state);
Check(inventory.Remove(2, 0, 338, 1) == 0 && Snapshot(state) == before, "absent warrant no mutation");
Check(new TurnInInventory(Clone(state), catalog).Count(2, 2, 8) == 9999, "round trip preserves actual inventory");

foreach (TurnInItemTemplate template in catalog.Templates.Where(value => value.RewardLuaArity > 0))
{
    var one = Empty(1, 1); var held = new TurnInInventory(one, catalog);
    TurnInItemResult added = held.AddItem(Call(template));
    Check(added.ItemIndex == 1 && added.ReturnCode == 1 && one.Items.Count == 1 && held.Count(template.Genre, template.Detail, template.Particular) == 1, "each prize creates real owned instance");
    before = Snapshot(one);
    Check(held.AddItem(Call(template)) == new TurnInItemResult(0, 0) && Snapshot(one) == before, "full grid real refusal nonmutation");
}

Check(TurnInInventory.NormalizeAddItem([2, 1, 195, 1])[4] == 1, "omitted fifth retains one");
Check(TurnInInventory.NormalizeAddItem([2, 1, 195, 1, null])[4] == 0, "explicit nil fifth becomes zero");
Check(TurnInInventory.NormalizeAddItem([2, 1, 195, 1, null, null]).Skip(4).All(value => value == 0), "supplied nils and missing tail normalize zero");
foreach (double?[] invalid in new double?[][]
{
    [2, 1, 195], [2, 1, 195, 1, 1, null, null, null, null, null, null, null, null, null, null, null],
    [2, 1, 195, double.NaN], [2, 1, 195, double.PositiveInfinity], [2, 1, 195, double.NegativeInfinity],
    [2, 1, 195, (double)int.MaxValue + 1], [2, 1, 195, (double)int.MinValue - 1], [2, 1, 195, 1.5]
}) Reject(() => TurnInInventory.NormalizeAddItem(invalid), "invalid numeric normalization");

foreach (double?[] invalid in new double?[][]
{
    [2, 0, 338, 1, 1], [2, 1, 338, 1], [2, 1, 195, 2], [2, 1, 195, 1, null],
    [2, 2, 8, 1], [2, 2, 8, 1, null, null, null, null, null, null, null, null, null],
    [2, 2, 8, 1, 1, 0, null, null, null, null, null, null, null],
    [2, 2, 8, null, 1, null, null, null, null, null, null, null, null]
})
{
    before = Snapshot(state); Reject(() => inventory.AddItem(invalid), "malformed effectful source vector");
    Check(Snapshot(state) == before, "malformed vector preserves inventory");
}
foreach (Action invalid in new Action[]
{
    () => inventory.Remove(2, 0, 338, 0), () => inventory.Remove(2, 0, 338, 2),
    () => inventory.Remove(2, 0, 338, 1, 0), () => inventory.Remove(2, 1, 195, 1)
})
{
    before = Snapshot(state); Reject(invalid, "invalid original deletion vector");
    Check(Snapshot(state) == before, "malformed deletion preserves inventory");
}

var mutations = new Action<StoredTurnInInventory>[]
{
    value => value.Version = 0, value => value.CompleteSnapshot = false,
    value => value.Width = int.MaxValue, value => value.Height = int.MaxValue,
    value => value.Width = 0, value => value.Height = 0,
    value => value.Grid = null!, value => value.Items = null!, value => value.Grid.Add(0),
    value => value.Grid[0] = 200, value => value.Items.Clear(),
    value => value.Items[0].ItemIndex = 0, value => value.Items[0].ItemIndex = -1,
    value => value.Items.Add(value.Items[0]), value => value.Items[0].Particular = 999,
    value => value.Items[0].Quantity = 0, value => value.Items[0].Quantity = 10000,
    value => value.Items[0].Quantity = int.MaxValue, value => value.Items[0] = null!,
    value => value.MaximumWeight = -1, value => value.NextItemIndex = 0,
    value => value.NextItemIndex = 1, value => value.NextItemIndex = (long)int.MaxValue + 2,
    value => value.Items.Add(Item(8, 2, 0, 338))
};
foreach (Action<StoredTurnInInventory> mutate in mutations)
{
    StoredTurnInInventory invalid = Clone(state); mutate(invalid); before = Snapshot(invalid);
    Reject(() => new TurnInInventory(invalid, catalog), "invalid import rejected");
    Check(Snapshot(invalid) == before, "invalid import not repaired or mutated");
}
var badWarrant = Empty(); badWarrant.Items = [Item(1, 2, 0, 338, 2)]; badWarrant.Grid[0] = 1; badWarrant.NextItemIndex = 2;
Reject(() => new TurnInInventory(badWarrant, catalog), "warrant original maxstack enforced");
var noFootprint = Empty(); noFootprint.Items = [Item(1, 2, 0, 338)]; noFootprint.NextItemIndex = 2;
Reject(() => new TurnInInventory(noFootprint, catalog), "held instance without grid cells rejected");
var maxGrid = Empty(TurnInInventory.MaximumDimension, TurnInInventory.MaximumDimension);
Check(new TurnInInventory(maxGrid, catalog).FreeCells == TurnInInventory.MaximumCells, "exact grid resource limit");
maxGrid.Width++;
Reject(() => new TurnInInventory(maxGrid, catalog), "grid resource limit plus one");

var exhausted = Empty(); exhausted.NextItemIndex = (long)int.MaxValue + 1;
var exhaustedInventory = new TurnInInventory(exhausted, catalog); before = Snapshot(exhausted);
Reject(() => exhaustedInventory.AddItem(Call(catalog.Get(2, 1, 195))), "exhausted identity rejected");
Check(Snapshot(exhausted) == before, "exhausted identity no mutation");
var last = Empty(); last.NextItemIndex = int.MaxValue;
var lastInventory = new TurnInInventory(last, catalog);
Check(lastInventory.AddItem(Call(catalog.Get(2, 1, 195))).ItemIndex == int.MaxValue && last.NextItemIndex == (long)int.MaxValue + 1, "last signed-int index allocated without overflow");
before = Snapshot(last); Reject(() => lastInventory.AddItem(Call(catalog.Get(2, 1, 195))), "exhaustion after final allocation");
Check(Snapshot(last) == before, "post-allocation exhaustion no mutation");

// Mutating an admitted DTO does not evade operation-time validation.
state.Items[0].Quantity = int.MaxValue; before = Snapshot(state);
Reject(() => inventory.AddItem(Call(catalog.Get(2, 1, 195))), "overflow-prone tampering revalidated");
Reject(() => _ = inventory.FreeCells, "query revalidates held records");
Reject(() => inventory.Remove(2, 0, 338, 1), "deletion revalidates held records");
Check(Snapshot(state) == before, "overflow-prone tampering never partially mutated");

var overWeight = Empty(); overWeight.MaximumWeight = 0; overWeight.Items = [Item(1, 2, 0, 338)]; overWeight.Grid[0] = 1; overWeight.NextItemIndex = 2;
var overWeightInventory = new TurnInInventory(overWeight, catalog); before = Snapshot(overWeight);
Check(overWeightInventory.CurrentWeight == 1 && overWeightInventory.MaximumWeight == 0, "real overweight snapshot not hidden");
Check(overWeightInventory.AddItem(Call(catalog.Get(2, 1, 195))) == new TurnInItemResult(0, 0) && Snapshot(overWeight) == before, "new host weight admission refuses without mutation");

string completeJson = Snapshot(Empty());
foreach (string property in new[] { "Version", "CompleteSnapshot", "Width", "Height", "Grid", "MaximumWeight", "NextItemIndex", "Items" })
{
    var json = System.Text.Json.Nodes.JsonNode.Parse(completeJson)!.AsObject(); json.Remove(property);
    Reject(() => JsonSerializer.Deserialize<StoredTurnInInventory>(json.ToJsonString()), "missing required imported field " + property);
}
Console.WriteLine(JsonSerializer.Serialize(new { suite = "WantedTurnInInventory", assertions = checks, status = "passed", originalGsExecuted = false }));
