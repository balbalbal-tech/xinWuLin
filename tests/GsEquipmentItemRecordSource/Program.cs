using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using GsFoundation.EquipmentAttackSource;
using GsFoundation.EquipmentItemRecordSource;
using AttackSource = GsFoundation.EquipmentAttackSource.EquipmentAttackSource;

int checks = 0;
void Check(bool ok, string name) { if (!ok) throw new InvalidOperationException("FAIL " + name); checks++; }
void Reject(Action action, string name)
{
    try { action(); } catch (ArgumentException) { checks++; return; }
    throw new InvalidOperationException("FAIL reject " + name);
}
AttackPair Pair(JsonElement a) => new(a[0].GetInt32(), a[1].GetInt32());
OriginalItemRecord63? first = null;
IdentifiedWeaponTemplate firstTemplate = default;
using (var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "record-fixtures.json"))))
foreach (JsonElement row in document.RootElement.GetProperty("records").EnumerateArray())
{
    string name = row.GetProperty("name").GetString()!;
    byte[] source = Convert.FromHexString(row.GetProperty("hex").GetString()!);
    var record = OriginalItemRecord63.Decode(source);
    var expectedIdentity = new OriginalItemIdentity((sbyte)row.GetProperty("genre").GetInt32(),
        (sbyte)row.GetProperty("detail").GetInt32(), (short)row.GetProperty("particular").GetInt32());
    var expectedInstance = new OriginalItemInstanceFields(row.GetProperty("creationTime").GetUInt32(),
        row.GetProperty("seed").GetUInt32(), row.GetProperty("maximumDurability").GetUInt16(), row.GetProperty("currentDurability").GetUInt16());
    Check(record.Identity == expectedIdentity, name + " signed identity fields");
    Check(record.Instance == expectedInstance, name + " exact native instance offsets");
    Check(record.Encode().SequenceEqual(source), name + " all63 byte roundtrip");
    source[10] ^= 0xff;
    Check(record.Encode()[10] != source[10], name + " input detached");
    byte[] encoded = record.Encode(); encoded[11] ^= 0xff;
    Check(record.Encode()[11] != encoded[11], name + " output detached");
    var template = new IdentifiedWeaponTemplate(expectedIdentity,
        new WeaponTemplate(expectedIdentity.Genre, expectedIdentity.Detail, row.GetProperty("templateSeries").GetInt32(),
            row.GetProperty("templateDurability").GetInt32(), AttackSource.PackPair(Pair(row.GetProperty("templatePhysical"))),
            AttackSource.PackPair(Pair(row.GetProperty("templateMagic")))));
    RestoredOrdinaryWeapon restored = record.Reconstruct(template);
    Check(restored.Identity == expectedIdentity && restored.Instance == expectedInstance, name + " saved fields retained after rebuild");
    Check(AttackSource.DecodePair(restored.PhysicalPacked) == Pair(row.GetProperty("physical")), name + " physical from saved seed/time");
    Check(AttackSource.DecodePair(restored.MagicPacked) == Pair(row.GetProperty("magic")), name + " magic from saved seed/time");
    Check(restored.Series == row.GetProperty("series").GetInt32(), name + " series rebuild");
    Check(restored.TemporaryLcgFinalSeed == row.GetProperty("finalSeed").GetUInt32() && restored.TemporaryLcgDraws == row.GetProperty("draws").GetInt32(), name + " exact local RNG sequence");
    Check(record.Reconstruct(template) == restored, name + " no clock or global random side effect");
    Check(OriginalItemRecord63.Decode(record.Encode()).Reconstruct(template) == restored, name + " cold record reconstruction");
    if (first is null) { first = record; firstTemplate = template; }
}
if (first is null) throw new InvalidDataException("fixtures_empty");
byte[] original = first.Encode();
var replacement = new OriginalItemInstanceFields(0xfedcba98, 0x76543210, 0x0123, 0xabcd);
var changed = first.WithInstanceFields(replacement);
Check(changed.Instance == replacement && changed.Identity == first.Identity, "rewrite known values only");
Check(first.Encode().SequenceEqual(original), "rewrite does not mutate original snapshot");
byte[] next = changed.Encode();
for (int i = 0; i < OriginalItemRecord63.Size; i++)
{
    bool known = (i >= 0x16 && i < 0x1e) || (i >= 0x26 && i < 0x2a);
    if (!known) Check(next[i] == original[i], "opaque byte preserved " + i);
}
Check(next.AsSpan(0x16, 8).SequenceEqual(new byte[] { 0x23, 0x01, 0xcd, 0xab, 0x98, 0xba, 0xdc, 0xfe }), "durability and time little endian exact");
Check(next.AsSpan(0x26, 4).SequenceEqual(new byte[] { 0x10, 0x32, 0x54, 0x76 }), "seed little endian exact");
Check(OriginalItemRecord63.Decode(next).Instance == replacement, "rewrite cold decode");
var old = first.WithInstanceFields(new(AttackSource.QualityTimeBoundary, 0, 53, 17)).Reconstruct(firstTemplate);
var recent = first.WithInstanceFields(new(AttackSource.QualityTimeBoundary + 1, 0, 53, 17)).Reconstruct(firstTemplate);
Check(AttackSource.DecodePair(old.PhysicalPacked) == new AttackPair(11, 31), "old saved time uses original old branch");
Check(AttackSource.DecodePair(recent.PhysicalPacked) == new AttackPair(9, 31), "saved later time switches branch");
Check(old.TemporaryLcgDraws == 3 && recent.TemporaryLcgDraws == 5, "rebuild applies saved time before quality");
Check(old.Instance.MaximumDurability == 53 && firstTemplate.Fields.MaximumDurability == 70, "saved max durability is restored after template rebuild");
Check(first.WithInstanceFields(new(0, 0, 3, 9)).Reconstruct(firstTemplate).Instance.CurrentDurability == 9, "no invented current durability clamp");
Check(first.WithInstanceFields(new(0, 0, 0, 0)).Reconstruct(firstTemplate).Instance == new OriginalItemInstanceFields(0, 0, 0, 0), "zero instance inputs are explicit values without fallback");
Reject(() => OriginalItemRecord63.Decode(new byte[0]), "empty");
Reject(() => OriginalItemRecord63.Decode(original.AsSpan(0, 41)), "legacy41 not silently accepted");
Reject(() => OriginalItemRecord63.Decode(original.Concat(new byte[] { 0 }).ToArray()), "trailing bytes");
foreach (var edit in new (int offset, byte value)[] { (0, 0), (1, 1), (1, 255), (6, 255), (6, 15) })
{
    byte[] bad = (byte[])original.Clone(); bad[edit.offset] = edit.value;
    Reject(() => OriginalItemRecord63.Decode(bad), "wrong marker or unsupported signed identity");
}
foreach (short particular in new short[] { 0, -1, short.MinValue })
{
    byte[] bad = (byte[])original.Clone(); BinaryPrimitives.WriteInt16LittleEndian(bad.AsSpan(8, 2), particular);
    Reject(() => OriginalItemRecord63.Decode(bad), "particular bounded admission");
}
Reject(() => first.Reconstruct(firstTemplate with { Identity = first.Identity with { Particular = 108 } }), "template particular mismatch");
Reject(() => first.Reconstruct(firstTemplate with { Fields = firstTemplate.Fields with { Detail = 4 } }), "template field detail mismatch");
Reject(() => first.Reconstruct(firstTemplate with { Fields = firstTemplate.Fields with { Genre = 1 } }), "template field genre mismatch");
Reject(() => first.Reconstruct(firstTemplate with { Fields = firstTemplate.Fields with { PhysicalPacked = AttackSource.PackPair(new(30000, 30000)) } }), "dependency bounded domain preserved");

if (args.Length != 1) throw new ArgumentException("Supply the full integrated repository root.");
string root = Path.GetFullPath(args[0]);
using (var evidence = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "docs/gs-foundation/equipment-item-record-source/NATIVE_EVIDENCE.json"))))
{
    Check(!evidence.RootElement.GetProperty("nativeExecuted").GetBoolean(), "native static only");
    foreach (JsonElement f in evidence.RootElement.GetProperty("functions").EnumerateArray())
    {
        byte[] bytes = Convert.FromHexString(f.GetProperty("hex").GetString()!);
        Check(bytes.Length == f.GetProperty("bytes").GetInt32() && Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() == f.GetProperty("sha256").GetString(), "pinned native range " + f.GetProperty("start").GetString());
    }
}
Console.WriteLine($"PASS GsEquipmentItemRecordSource checks={checks}; nativeExecuted=false; dbCommitAckRecovered=false; onlineIntegration=false");
