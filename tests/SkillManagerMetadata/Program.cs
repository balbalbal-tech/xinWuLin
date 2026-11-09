using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Server.GS.NativeSkill701;
using Jianxia2.Server.GS.SkillLookupAdmission;
using Recovered.GS.Configuration;

if (args.Length != 1) throw new ArgumentException("Usage: repository-root");
int checks = 0;
void Check(bool condition, string name)
{
    checks++;
    if (!condition) throw new InvalidDataException(name);
}
const Recovered_TableInputForm plain = Recovered_TableInputForm.ConfirmedPlainBytes;
const string sourcePath = "config/runtime-skill-sources/native/skills.txt";
byte[] source = File.ReadAllBytes(Path.Combine(args[0], sourcePath));
string sourceHash = Convert.ToHexString(SHA256.HashData(source)).ToLowerInvariant();
Check(sourceHash == "6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5", "exact original skill bytes");
var snapshot = Recovered_Mode0ManagerMetadata.Read(source, plain);
Check(snapshot.TableRows == 2896 && snapshot.AcceptedRows.Count == 2895 && snapshot.DistinctIds == 2895,
    "actual source manager rows and IDs");
Check(!snapshot.GrantsRuntimeAuthority && snapshot.EvaluateUnchangedSnapshot(701, 2).Disposition ==
    Mode0SkillLookupDisposition.Mode0EntryUnavailable, "snapshot does not observe mode0 implicitly");
Check(snapshot.TryResolve(701, out var real701), "actual701 exists");
using var cache = NewOwnedSkill701Cache.NewCreateUnpublished701Only();
var known = cache.NewInspectInputs();
Check(real701.PhysicalRow == known.PhysicalRow && real701.AcceptedIndex == known.OriginalIndex &&
    real701.StoredTypeAt24 == known.Type && real701.MaxLevelAt2C == known.MaxLevel &&
    real701.MaxExpandAt30 == known.MaxExpandLevel && real701.MaxExpandCellStatus == known.MaxExpandCellStatus,
    "independent existing701 owner agrees on real metadata");
Check(snapshot.AcceptedRows.All(r => r.MaxExpandCellStatus == 0 && r.MaxExpandAt30 == r.MaxLevelAt2C),
    "missing expansion header defaults each actual row to its own maximum");
Check(!snapshot.TryResolve(0, out _) && !snapshot.TryResolve(3034, out _), "actual missing IDs remain missing");
Check(snapshot.AcceptedRows.Select(r => r.AcceptedIndex).SequenceEqual(Enumerable.Range(1, 2895)), "dense accepted indices");

byte[] npcBytes = File.ReadAllBytes(Path.Combine(args[0], "server-business/Online/CombatTestMap/Resources/npcs.original.txt"));
string npcHash = Convert.ToHexString(SHA256.HashData(npcBytes)).ToLowerInvariant();
Check(npcHash == "914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47", "exact original NPC bytes");
var npcs = new KTabFile(npcBytes, plain);
var dispositions = new Dictionary<Mode0SkillLookupDisposition, int>();
var overMaximum = new List<object>();
int slots = 0;
for (int row = 2; row <= npcs.Recovered_RowCount; row++)
for (int slot = 0; slot < 4; slot++)
{
    int id = npcs.Recovered_GetInteger(row, 26 + slot*3, 0).Value;
    int level = npcs.Recovered_GetInteger(row, 27 + slot*3, 0).Value;
    Check(id == unchecked((ushort)id) && level == unchecked((ushort)level), "actual corpus WORD narrowing unchanged");
    // This is a separate conditional selected-pair lookup, NOT proof that native
    // AI selected a zero/empty slot or reached this function for any source row.
    var result = snapshot.EvaluateUnchangedSnapshot(id, level, mode0EntryObserved: true);
    Check(!result.GrantsRuntimeAuthority, "conditional corpus result is never cast authority");
    dispositions[result.Disposition] = dispositions.GetValueOrDefault(result.Disposition) + 1;
    if (result.Disposition == Mode0SkillLookupDisposition.ReturnNullAboveManagerMaximum)
    {
        Check(snapshot.TryResolve(id, out var record) && level > record.MaxExpandAt30, "real loaded maximum rejects pair");
        overMaximum.Add(new { physicalNpcRow = row, slot = slot+1, id, level, record.MaxLevelAt2C, record.MaxExpandAt30 });
    }
    slots++;
}
Check(slots == 19808 && dispositions.GetValueOrDefault(Mode0SkillLookupDisposition.ReturnNullNonPositiveIndex) == 13723 &&
    dispositions.GetValueOrDefault(Mode0SkillLookupDisposition.ReturnNullNonPositiveLevel) == 4 &&
    dispositions.GetValueOrDefault(Mode0SkillLookupDisposition.ReturnNullAboveManagerMaximum) == 108 &&
    dispositions.GetValueOrDefault(Mode0SkillLookupDisposition.CacheLookupBoundary) == 5973,
    "actual source pairs composed with unchanged manager snapshot");

byte[] synthetic = Encoding.ASCII.GetBytes("ID\tType\tMaxLevel\tMaxExpandLevel\r\n" +
    "1\t0\t5\t\r\n2\t-1\t\t\r\n3\t101\t2\t8\r\n4\t-101\t1\t1\r\n" +
    "5\t51\t10\t10\r\n0\t0\t1\t1\r\n65536\t0\t1\t1\r\n-1\t0\t1\t1\r\n" +
    "7\t\t1\t1\r\n1\t0\t7\t9\r\n65535\t150\t10\t30\r\n6\t-100\t1\t2\r\n8\t0\t-1\t-1\r\n9\t0\t0\t0");
var varied = Recovered_Mode0ManagerMetadata.Read(synthetic, plain);
Check(varied.AcceptedRows.Count == 9 && varied.DistinctIds == 8, "filtering and duplicate record retention");
Check(varied.TryResolve(1, out var duplicate) && duplicate.AcceptedIndex == 5 && duplicate.MaxExpandAt30 == 9 &&
    varied.AcceptedRows[0].MaxExpandAt30 == 5, "later duplicate wins without losing first record");
Check(varied.TryResolve(2, out var defaults) && defaults.StoredTypeAt24 == 0 && defaults.MaxLevelAt2C == 20 &&
    defaults.MaxExpandAt30 == 20 && defaults.MaxLevelCellStatus == -1 && defaults.MaxExpandCellStatus == -1,
    "blank values retain default values and empty-cell statuses");
Check(varied.TryResolve(3, out var expanded) && expanded.StoredTypeAt24 == 1 && expanded.MaxLevelAt2C == 2 && expanded.MaxExpandAt30 == 8 &&
    varied.EvaluateUnchangedSnapshot(3,8,true).Disposition == Mode0SkillLookupDisposition.CacheLookupBoundary &&
    varied.EvaluateUnchangedSnapshot(3,9,true).Disposition == Mode0SkillLookupDisposition.ReturnNullAboveManagerMaximum,
    "actual explicit MaxExpand column controls lookup rather than MaxLevel");
Check(varied.TryResolve(4, out var negativeType) && negativeType.StoredTypeAt24 == 0 &&
    varied.TryResolve(6,out var modulo) && modulo.StoredTypeAt24 == 0, "signed remainder then minus-one normalization");
Check(varied.TryResolve(65535,out var largestId) && largestId.StoredTypeAt24 == 50 && !varied.TryResolve(65536,out _) &&
    !varied.TryResolve(5,out _) && !varied.TryResolve(7,out _), "ID and type boundaries, missing type default rejected");
Check(varied.EvaluateUnchangedSnapshot(8,1,true).Disposition == Mode0SkillLookupDisposition.ReturnNullAboveManagerMaximum &&
    varied.EvaluateUnchangedSnapshot(9,1,true).Disposition == Mode0SkillLookupDisposition.ReturnNullAboveManagerMaximum,
    "negative and zero maximum are not repaired");
Array.Fill(synthetic, (byte)0);
Check(varied.TryResolve(3,out var stable) && stable == expanded, "input byte mutation cannot change detached snapshot");
Check(((IList<Mode0ManagerMetadataRow>)varied.AcceptedRows).IsReadOnly, "accepted record view is immutable");
var absentColumns = Recovered_Mode0ManagerMetadata.Read("ID\tType\n1\t0"u8.ToArray(), plain);
Check(absentColumns.TryResolve(1,out var absent) && absent.MaxLevelAt2C == 20 && absent.MaxExpandAt30 == 20 &&
    absent.MaxLevelCellStatus == 0 && absent.MaxExpandCellStatus == 0, "absent columns differ from empty cells");
foreach (var unsupported in new[] { Recovered_TableInputForm.Unknown, Recovered_TableInputForm.RequiresOriginalPreTransformation })
{
    bool rejected = false;
    try { _ = Recovered_Mode0ManagerMetadata.Read(source, unsupported); }
    catch (NotSupportedException) { rejected = true; }
    Check(rejected, "unknown or transformed bytes are never guessed plaintext");
}
Check(cache.NewInspectLifetime() == new NewSkill701CacheLifetime(true,0,0,0), "reference701 cache never allocated a skill");
Console.WriteLine(JsonSerializer.Serialize(new { status="PASS", checks, originalTableRows=snapshot.TableRows,
    acceptedRecords=snapshot.AcceptedRows.Count, slots, dispositions, overMaximum,
    sourceHash, npcHash, scope="Real KTabFile plus recovered metadata snapshot and conditional admission. No original manager lifetime, cache initialization, Lua, AI selection, Host, client or gameplay." },
    new JsonSerializerOptions { WriteIndented=true }));
