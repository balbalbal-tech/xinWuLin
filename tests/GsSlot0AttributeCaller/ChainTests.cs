using System.Buffers.Binary;
using System.Text.Json;
using Jianxia2.Server.GS.CacheReset;

internal static partial class Program
{
    private static List<object> RunChains(string directory)
    {
        using JsonDocument fixture = LoadFrozen(directory, "oracle-chains.json.gz", 25007,
            "0d30fa4e3a6ad71b30356b2fc35899698a6bb27d1f15d2e372d7eab5c92b5f8f", 1285490,
            "538eb52d6f41458a16f62ed320826807cb826ea280085b227f233db54d686350");
        Assert(Str(fixture.RootElement, "schema") == "gs-slot0-raw-read-chains-v1", "chain schema");
        JsonElement chains = fixture.RootElement.GetProperty("chains"); Assert(chains.GetArrayLength() == 7, "exact seven frozen chains");
        int steps = 0, runs = 0, fullResets = 0, partialResets = 0; List<object> rows = new();
        foreach (JsonElement chain in chains.EnumerateArray())
        {
            string name = Str(chain, "name"); byte[] checker = Convert.FromHexString(Str(chain, "checker_hex_initial"));
            Assert(checker.Length == 448, name + ": complete chain initial state"); List<object> actualSteps = new();
            foreach (JsonElement step in chain.GetProperty("steps").EnumerateArray())
            {
                steps++; string stepName = Str(step, "name"); string op = Str(step, "op");
                byte[] before = Convert.FromHexString(Str(step, "checker_hex_before"));
                Assert(checker.AsSpan().SequenceEqual(before), name + "/" + stepName + ": actual carried state before step");
                if (op == "run") { actualSteps.Add(RunFixture(step, checker)); runs++; }
                else
                {
                    Assert(op == "external_state_writes", name + ": known setup op");
                    if (stepName == "partial_reset_recovered_state_writes")
                    { Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(checker); partialResets++; }
                    else if (stepName == "full_reset_recovered_state_writes")
                    {
                        JsonElement ownerWrite = step.GetProperty("writes").EnumerateArray().Single(x => x.GetProperty("offset").GetInt32() == 0x1a0);
                        Recovered_CheckerDataReset.Recovered_ResetDataState(checker, ownerWrite.GetProperty("value").GetUInt64()); fullResets++;
                    }
                    else
                    {
                        Assert(stepName == "drain_count_only", name + ": expected explicit drain-only setup");
                        checker[0x1bc] = 0; // Test driver operation, no scheduler/send claim.
                    }
                    byte[] expected = Convert.FromHexString(Str(step, "expected_checker_hex_after"));
                    Assert(checker.AsSpan().SequenceEqual(expected), name + "/" + stepName + ": complete reset/drain result");
                    actualSteps.Add(new { name = stepName, operation = op, checker_after_sha256 = Sha(checker), count = checker[0x1bc], physical_pending_hex = Hex(checker.AsSpan(0x1a8, 20)) });
                }
            }
            rows.Add(new { name, steps = actualSteps, checker_after_sha256 = Sha(checker) });
        }
        Assert(steps == 40 && runs == 22 && fullResets == 1 && partialResets == 1, "exact independent chain/reset coverage");
        return rows;
    }
}
