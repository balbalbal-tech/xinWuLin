using System.Buffers.Binary;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;

int checks = 0;
void Check(bool value, string message) { checks++; if (!value) throw new Exception(message); }
void Throws(Action operation, string message)
{
    checks++;
    try { operation(); } catch (ArgumentOutOfRangeException) { return; }
    throw new Exception(message);
}
using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "player-construction-contract.json")));
var evidence = json.RootElement;
var leaf = evidence.GetProperty("leaf");
Check(leaf.GetProperty("entry").GetInt32() == Recovered_PlayerChild35c.SourceEntry, "source entry");
Check(leaf.GetProperty("callSite").GetInt32() == Recovered_PlayerChild35c.SourceCallSite, "source call site");
Check(leaf.GetProperty("playerOffset").GetInt32() == Recovered_PlayerChild35c.SourcePlayerOffset, "placement");
Check(leaf.GetProperty("writeExtent").GetInt32() == Recovered_PlayerChild35c.ProvenWriteExtent, "extent");
Check(leaf.GetProperty("callCount").GetInt32() == 0 && leaf.GetProperty("branchCount").GetInt32() == 0, "finite closure");
var nativeWrites = leaf.GetProperty("stores").EnumerateArray().ToArray();
var state = Recovered_PlayerChild35c.Recovered_ConstructAt4f2ce2();
var writes = state.Recovered_CopySourceWrites();
Check(writes.Length == 8 && nativeWrites.Length == 8, "exact eight stores");
var oracle = new byte[32];
for (int i = 0; i < 8; i++)
{
    var w = nativeWrites[i];
    Check(writes[i].SourceSite == w.GetProperty("site").GetInt32(), "source store site");
    Check(writes[i].Offset == w.GetProperty("offset").GetInt32(), "source offset");
    Check(writes[i].Width == w.GetProperty("width").GetInt32(), "source width");
    Check(writes[i].RawValue == w.GetProperty("value").GetUInt32(), "source bits");
    BinaryPrimitives.WriteUInt32LittleEndian(oracle.AsSpan(i * 4, 4), w.GetProperty("value").GetUInt32());
}
Check(state.Recovered_CopyWrittenBytes().SequenceEqual(oracle), "real owned bytes");
uint[] expected = [uint.MaxValue, uint.MaxValue, 0, 0, 100, 0, 0, 0];
for (int i = 0; i < 8; i++) Check(state.Recovered_ReadDword(i * 4) == expected[i], "independent DWORD values");
for (int i = 0; i < 32; i++)
{
    Check(state.Recovered_ObserveRelativeByte(i) == oracle[i], "known relative byte");
    Check(state.Recovered_ObservePlayerRelativeByte(0x35c + i) == oracle[i], "known placed byte");
}
Check(unchecked((int)state.Recovered_ReadDword(0)) == -1, "signed -1 interpretation, not zero");
Check(unchecked((int)state.Recovered_ReadDword(4)) == -1, "second signed -1");
foreach (int x in new[] { 32, 33, 0x4c, 0x1000, int.MaxValue })
    Check(state.Recovered_ObserveRelativeByte(x) is null, "unknown outside leaf");
foreach (int x in new[] { 0, 8, 12, 0x178, 0x180, 0x35b, 0x37c, 0x380, 0x3a8, 0x68f8, 0x92e8f, int.MaxValue })
    Check(state.Recovered_ObservePlayerRelativeByte(x) is null, "no invented Player identity/task/inventory/adjacent state");
foreach (int x in new[] { -1, int.MinValue })
{
    Throws(() => state.Recovered_ObserveRelativeByte(x), "negative relative guard");
    Throws(() => state.Recovered_ObservePlayerRelativeByte(x), "negative placement guard");
}
foreach (int x in new[] { -1, int.MinValue, 1, 2, 3, 29, 30, 31, 32, int.MaxValue })
    Throws(() => state.Recovered_ReadDword(x), "DWORD alignment/bounds guard");
var second = Recovered_PlayerChild35c.Recovered_ConstructAt4f2ce2();
var byteCopy = state.Recovered_CopyWrittenBytes();
Array.Fill(byteCopy, (byte)0x5a);
writes[0] = new(0, 0, 4, 0);
Check(state.Recovered_CopyWrittenBytes().SequenceEqual(oracle), "byte copy mutation isolation");
Check(second.Recovered_CopyWrittenBytes().SequenceEqual(oracle), "instance isolation");
Check(state.Recovered_CopySourceWrites()[0].SourceSite == 0x4f2cee, "metadata copy mutation isolation");
Check(!ReferenceEquals(state.Recovered_CopyWrittenBytes(), state.Recovered_CopyWrittenBytes()), "owned snapshot copies");
// Every byte outside the leaf is unknown to the slice, even where the full constructor has direct stores.
// The stride only bounds this exhaustive observation test; no Player or native-size byte array is constructed.
for (int offset = 0; offset < 0x92e90; offset++)
    Check(state.Recovered_ObservePlayerRelativeByte(offset).HasValue == (offset >= 0x35c && offset < 0x37c), "exhaustive placed knownness");
Check(evidence.GetProperty("normal").GetProperty("directCallCount").GetInt32() == 90, "full normal direct inventory");
Check(evidence.GetProperty("normal").GetProperty("directStoreCount").GetInt32() == 100, "full direct store inventory");
Check(evidence.GetProperty("unwind").GetProperty("calls").GetArrayLength() == 53, "unwind separated");
Check(!evidence.GetProperty("boundaries").GetProperty("playerConstructed").GetBoolean(), "not a complete Player");
Console.WriteLine($"PASS: {checks} assertions; exact 8 stores/32 owned bytes, independent sentinels, copy mutation isolation, bounds/alignment, exhaustive placement knownness, no Player materialization");
