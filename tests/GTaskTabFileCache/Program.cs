using Recovered.GS.Configuration;
int checks = 0;
void Check(bool ok) { if (!ok) throw new Exception($"check {checks + 1}"); checks++; }
using var cache = new New_GTaskTabFileCache(args[0]);
(string Name, int Rows, int Columns)[] expected =
[("main", 1275, 14), ("condition", 1872, 10), ("prize", 1651, 10), ("dialog", 3759, 25), ("tsdl", 308, 8)];
foreach (var table in expected)
{
    string path = $"\\settings\\gtask\\gtask_{table.Name}.txt";
    Check(cache.GetRowCount(path) == 0 && cache.GetData(path, 1, 1, [65]).Length == 0);
    Check(cache.Load(path) == 1 && cache.InspectReferenceCount(path) == 1);
    Check(cache.GetRowCount(path) == table.Rows && cache.GetColumnCount(path) == table.Columns);
    byte[] name = cache.GetData(path, 1, 1);
    Check(name.Length > 0 && cache.GetData(path, 2, name).AsSpan().SequenceEqual(cache.GetData(path, 2, 1)));
    Check(cache.Load(path) == 1 && cache.InspectReferenceCount(path) == 2);
    Check(cache.Unload(path) == 1 && cache.InspectReferenceCount(path) == 1 && cache.GetRowCount(path) == table.Rows);
}
string main = @"\settings\gtask\gtask_main.txt";
byte[] fallback = Enumerable.Repeat((byte)0xe9, 2048).ToArray();
Check(cache.GetData(main, int.MaxValue, 1, fallback).Length == 1023);
Check(cache.GetData(main, 1, "does-not-exist"u8.ToArray(), fallback).All(x => x == 0xe9));
Check(cache.Load(main.ToUpperInvariant()) == 0); // exact cache/resource key; no normalization
Check(cache.Unload(main) == 1 && cache.GetRowCount(main) == 0 && cache.Unload(main) == 0);
Check(cache.GetRowCount(@"\settings\gtask\gtask_dialog.txt") > 0); // unrelated table survives
var absent = new New_GTaskTabFileCache(Path.Combine(args[0], "absent"));
Check(absent.Load(main) == 0 && absent.InspectReferenceCount(main) == 0);
absent.Dispose();
try { _ = absent.Load(main); throw new Exception("dispose did not reject"); }
catch (ObjectDisposedException) { checks++; }
Console.WriteLine($"PASS {checks} actual five-table/cache checks; no Lua handlers executed");
