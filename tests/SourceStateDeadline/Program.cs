using System.Text.Json;
using Jianxia2.Shared;
var vectors = JsonSerializer.Deserialize<Vector[]>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "vectors.json")))!;
int checks = 0;
foreach (var v in vectors)
{
    Check(SourceStateDeadline.CreateTimedDeadline(v.Start, v.Duration) == v.Deadline, "deadline");
    Check(SourceStateDeadline.IsPastDeadline(v.Deadline, v.Now) == v.Expired, "unsigned strict expiration");
    Check(SourceStateDeadline.RemainingRaw(v.Deadline, v.Now) == v.Remaining, "remaining raw bits");
}
foreach (int duration in new[] { 0, -1, int.MinValue })
{
    bool rejected = false;
    try { SourceStateDeadline.CreateTimedDeadline(uint.MaxValue, duration); }
    catch (ArgumentOutOfRangeException) { rejected = true; }
    Check(rejected, "non-positive mode excluded");
}
Console.WriteLine($"PASS {checks} instruction-arithmetic checks; no scheduler, GS execution, or item activation");
void Check(bool ok, string name) { if (!ok) throw new InvalidDataException(name); checks++; }
record Vector(uint Start, int Duration, uint Now, uint Deadline, bool Expired, int Remaining);
