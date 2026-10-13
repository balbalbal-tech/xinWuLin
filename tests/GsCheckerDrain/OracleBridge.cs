using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.CheckerDrain;

internal static partial class Program
{
    private static partial void RunIndependentOracle()
    {
        int total = 0;
        foreach (string file in new[] { "scenarios.json", "new_exception_boundary_cases.json" })
        {
            using JsonDocument document = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, file)));
            JsonElement root = document.RootElement;
            Equal(1, root.GetProperty("schema_version").GetInt32(), "independent oracle schema");
            byte[] template = Convert.FromHexString(root.GetProperty("storage_template_hex").GetString()!);
            foreach (JsonElement scenario in root.GetProperty("scenarios").EnumerateArray())
            {
                Cases++; total++;
                if (file == "scenarios.json") OracleCases++; else NewPolicyCases++;
                RunOracleScenario(scenario, template);
            }
        }
        Equal(232, OracleCases, "independent source scenario count");
        Equal(10, NewPolicyCases, "NEW policy scenario count");
        Equal(242, total, "232 independent source scenarios plus 10 separate NEW boundary cases");
        Console.WriteLine("Independent oracle: 232 source-control-flow scenarios + 10 NEW exception/guard scenarios PASS.");
    }

    private static void RunOracleScenario(JsonElement scenario, byte[] template)
    {
        string id = scenario.GetProperty("id").GetString()!;
        JsonElement before = scenario.GetProperty("state_before");
        JsonElement input = scenario.GetProperty("boundary_input");
        JsonElement effects = input.GetProperty("injected_slot_effects");
        JsonElement expected = scenario.GetProperty("expected");
        byte[] state = template.ToArray();
        PutSlot(state, before.GetProperty("slot").GetInt32());
        state[Count] = (byte)before.GetProperty("count_raw").GetInt32();
        Convert.FromHexString(before.GetProperty("pairs_hex").GetString()!).CopyTo(state, Pairs);
        Convert.FromHexString(before.GetProperty("cache_marker").GetString()!).CopyTo(state, Cache);
        string? failure = scenario.TryGetProperty("new_failure_injection", out JsonElement f) ? f.GetString() : null;

        // Compare actual callback observations, not invented production hooks.
        // AdvanceSlot/ClearPending/Return labels are oracle-internal transitions:
        // next slot and uncleared count are observed at builder/logger entry;
        // final whole-buffer hash verifies the clear and unmodified gaps/tails.
        string[] unobservableLabels = ["AdvanceSlot", "ClearPending", "ReturnCompleted", "ReturnSkipped"];
        JsonElement[] observable = expected.GetProperty("events").EnumerateArray()
            .Where(e => !unobservableLabels.Contains(e.GetProperty("event").GetString()!)).ToArray();
        int eventIndex = 0;
        JsonElement Observe(string name)
        {
            Assert(eventIndex < observable.Length, id + ": unexpected callback " + name);
            JsonElement e = observable[eventIndex++];
            Equal(e.GetProperty("event").GetString(), name, id + ": callback order");
            if (e.TryGetProperty("state", out JsonElement snapshot)) CheckOracleSnapshot(snapshot, state, id + "/" + name);
            return e;
        }
        void FailAt(string stage)
        {
            JsonElement e = Observe("InjectedNewException");
            Equal(stage, e.GetProperty("boundary").GetString(), id + ": injected exception stage");
            throw new InjectedFailure();
        }
        var npc = new TestNpc();
        var scheduler = Scheduler(
            link: _ => {
                if (failure == "ReadOwnerLink") { Observe("ReadOwnerLinkEntered"); FailAt(failure); }
                JsonElement e = Observe("ReadOwnerLink");
                int link = input.GetProperty("owner_link").GetInt32();
                Equal(link, e.GetProperty("value").GetInt32(), id + ": link witness"); return link;
            },
            resolve: _ => {
                if (failure == "ResolveNpc") { Observe("ResolveNpcEntered"); FailAt(failure); }
                JsonElement e = Observe("ResolveNpc");
                bool resolves = input.GetProperty("npc_resolves").GetBoolean();
                Equal(resolves, e.GetProperty("resolves").GetBoolean(), id + ": resolve witness");
                return resolves ? npc : null;
            },
            execute: (selected, actualNpc, view) => {
                JsonElement e = Observe("ExecuteSlot");
                Equal(e.GetProperty("selected_slot").GetInt32(), selected, id + ": selected slot");
                Assert(ReferenceEquals(npc, actualNpc), id + ": execute same NPC reference");
                if (failure == "ExecuteSlotBeforeWrites") FailAt(failure);
                if (effects.TryGetProperty("slot_after_return", out JsonElement slot)) PutSlot(view, slot.GetInt32());
                if (effects.TryGetProperty("count_raw_after_return", out JsonElement count)) view[Count] = (byte)count.GetInt32();
                if (effects.TryGetProperty("pairs_hex_after_return", out JsonElement pairs)) Convert.FromHexString(pairs.GetString()!).CopyTo(view[Pairs..]);
                if (effects.TryGetProperty("cache_marker_after_return", out JsonElement cache)) Convert.FromHexString(cache.GetString()!).CopyTo(view[Cache..]);
                if (effects.TryGetProperty("direct_send88", out JsonElement direct) && direct.GetBoolean()) Observe("InjectedDirectSend88");
                if (failure == "ExecuteSlotAfterWrites") FailAt(failure);
                e = Observe("SlotReturned");
                int ignored = effects.TryGetProperty("raw_slot_return_code", out JsonElement raw) ? raw.GetInt32() : 1;
                Equal(ignored, e.GetProperty("ignored_raw_return_code").GetInt32(), id + ": test-only slot return witness");
            },
            dispatch: (actualNpc, count, route, active) => {
                JsonElement e = Observe("Dispatch34");
                Assert(ReferenceEquals(npc, actualNpc), id + ": dispatch same NPC reference");
                Equal(e.GetProperty("count").GetInt32(), count, id + ": drain count");
                Equal(e.GetProperty("route").GetString(), route == CheckerDrainRoute.Aoi ? "AOI" : "self", id + ": drain route");
                Equal(e.GetProperty("active_pairs_hex").GetString(), Convert.ToHexString(active).ToLowerInvariant(), id + ": active prefix");
                if (failure == "Dispatch34") FailAt(failure);
                e = Observe("DispatchReturned");
                Equal(input.GetProperty("dispatch_raw_return_code").GetInt32(), e.GetProperty("ignored_raw_return_code").GetInt32(), id + ": test-only dispatch result witness");
            },
            report: count => {
                JsonElement e = Observe("ReportExcessPending");
                Equal(e.GetProperty("signed_count").GetInt32(), count, id + ": signed diagnostic");
                if (failure == "ReportExcessPending") FailAt(failure);
                Observe("ReportReturned");
            });
        bool threw = false;
        CheckerTickOutcome outcome = default;
        try { outcome = scheduler.Recovered_RunOnce(state); }
        catch (InjectedFailure) { threw = true; }
        catch (InvalidOperationException) when (failure is "EntrySlotValidation" or "ReturnedSlotValidation")
        {
            threw = true;
            JsonElement e = Observe("InjectedNewException");
            Equal(failure, e.GetProperty("boundary").GetString(), id + ": NEW guard exception");
        }
        Equal(failure is not null, threw, id + ": exception expectation");
        Equal(observable.Length, eventIndex, id + ": all callback observations consumed");
        CheckOracleSnapshot(expected.GetProperty("state_after"), state, id + "/final");
        if (failure is null)
        {
            string completion = outcome switch {
                CheckerTickOutcome.NegativeLink => "skipped_negative_link",
                CheckerTickOutcome.MissingNpc => "skipped_missing_npc", _ => "completed"
            };
            Equal(expected.GetProperty("completion").GetString(), completion, id + ": completion");
        }
    }

    private static void CheckOracleSnapshot(JsonElement expected, ReadOnlySpan<byte> state, string context)
    {
        Equal(expected.GetProperty("slot").GetInt32(), GetSlot(state), context + ": slot");
        Equal(expected.GetProperty("count_raw").GetInt32(), (int)state[Count], context + ": raw count");
        Equal(expected.GetProperty("signed_count").GetInt32(), (int)unchecked((sbyte)state[Count]), context + ": signed count");
        Equal(expected.GetProperty("pairs_hex").GetString(), Convert.ToHexString(state.Slice(Pairs, 20)).ToLowerInvariant(), context + ": all physical pairs");
        Equal(expected.GetProperty("cache_marker").GetString(), Convert.ToHexString(state.Slice(Cache, 8)).ToLowerInvariant(), context + ": cache marker");
        Equal(expected.GetProperty("storage_sha256").GetString(), Convert.ToHexString(SHA256.HashData(state)).ToLowerInvariant(), context + ": ALL 448 bytes");
    }
}
