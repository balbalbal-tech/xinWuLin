using System.Text.Json;
using Jianxia2.Shared;

var path = Path.Combine(AppContext.BaseDirectory, "vectors.json");
using var document = JsonDocument.Parse(File.ReadAllBytes(path));
if (document.RootElement.GetProperty("schema").GetString() != "source-recovery-raw-delta-v1")
    throw new InvalidDataException("vector_schema");
int count = 0;
foreach (var row in document.RootElement.GetProperty("vectors").EnumerateArray())
{
    var a = row.GetProperty("attributes").EnumerateArray().Select(x => x.GetInt32()).ToArray();
    if (a.Length != 6) throw new InvalidDataException("vector_shape");
    var actual = SourceRecoveryRawDelta.Calculate(new(a[0], a[1], a[2], a[3], a[4], a[5]));
    var expected = row.GetProperty("rawDeltas");
    if (actual.LifeRawDelta != expected[0].GetInt32() || actual.NeiliRawDelta != expected[1].GetInt32())
        throw new InvalidOperationException($"raw_delta_mismatch:{row.GetProperty("name").GetString()}");
    count++;
}
if (count == 0) throw new InvalidDataException("empty_vectors");
Console.WriteLine($"PASS {count} pre-attribute raw-delta vectors; no runtime or item activation tested.");
