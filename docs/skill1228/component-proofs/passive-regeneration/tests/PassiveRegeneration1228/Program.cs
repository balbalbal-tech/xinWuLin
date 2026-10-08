using System.Text.Json;
using Jianxia2.Server.GS.PassiveRegeneration1228;

static class Program
{
    private static int _checks;
    private static readonly ExecutionPurpose Fixture = ExecutionPurpose.OracleFixture;
    private static Known<T> K<T>(T value) => new(value, InputOrigin.OracleFixture, "explicit reviewed finite oracle fixture");
    private static Known<T> Source<T>(T value) => new(value, InputOrigin.OriginalSourceEstablished, "test-only source-gate validator exercise; not production evidence");
    private static Known<T> Host<T>(T value) => new(value, InputOrigin.ExistingHostInvariant, "test host's observed state or exclusive-owner invariant");
    private static OwnerInputs Owner() => new(K(true), K(true), K(true), K(true));
    private static ActivationInputs Activation(int effective) => new(K(true), K(true), K(true), K(effective), K(8));
    private static New_Passive1228Owner Empty(Contributions? aggregate = null) =>
        New_Passive1228Owner.CreateEmpty(K(aggregate ?? new(11, 2)), K(true), Owner(), Fixture);

    private static HpInputs Hp(int hp = 500, int max = 1000, int point = 25, int percent = 1,
        int frame = 180, int cantRestore = 0, bool dead = false) =>
        new(K(hp), K(max), K(point), K(percent), K(cantRestore), K(0), K(0), K(dead), K(frame),
            K(true), K(true), K(true), K(true));

    // Synthetic labels test the non-fixture admission path; they do NOT supply
    // the missing original production gates or turn this into real-host QA.
    private static HpInputs HostAdmissionInput() =>
        new(Host(500), Host(1000), Host(25), Host(1), Source(0), Source(0), Source(0), Source(false), Host(180),
            Source(true), Source(true), Host(true), Host(true));

    private static void Equal<T>(T expected, T actual, string label)
    {
        _checks++;
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new Exception($"{label}: expected {expected}, got {actual}");
    }
    private static void Denied(string code, Action action)
    {
        try { action(); }
        catch (Unsupported1228Input e) { Equal(code, e.Code, "admission"); return; }
        throw new Exception("Expected rejection " + code);
    }
    private static int Number(JsonElement e, string key) => e.GetProperty(key).GetInt32();
    private static Contributions Values(JsonElement e) => new(Number(e, "point"), Number(e, "percent"));
    private static JsonDocument Evidence(string name) =>
        JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "evidence", name)));

    public static void Main()
    {
        HpGoldens(); OwnershipGoldens(); AdmissionAndStateChecks(); HostWritesAndRestart();
        Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", checks = _checks,
            hp_golden_cases = 42, ownership_sequences = 13, ownership_transitions = 48,
            original_gs_executed = false, production_host_integrated = false,
            complete_skills = 0, scope = "finite source-derived module and host write boundary" }));
    }

    private static void HpGoldens()
    {
        using var document = Evidence("golden-vectors.json");
        foreach (var c in document.RootElement.GetProperty("cases").EnumerateArray())
        {
            string name = c.GetProperty("name").GetString()!;
            var actual = Recovered_RegenerationMath.Consume(Hp(Number(c, "hp_before"), Number(c, "max_hp"),
                Number(c, "point_slot_0x62"), Number(c, "percent_slot_0x64"), Number(c, "global_frame"),
                Number(c, "cant_restore_life_slot_0xc6"), c.GetProperty("dead_flag_0x80").GetBoolean()), Fixture);
            Equal(Number(c, "hp_after"), actual.After, name);
            Equal(Number(c, "point_delta"), actual.PointDelta, name + " point");
            Equal(Number(c, "percent_delta"), actual.PercentDelta, name + " percent");
        }
        foreach (var c in document.RootElement.GetProperty("finite_input_admission_diagnostics").EnumerateArray())
        {
            int maximum = Number(c, "max_hp"), percent = Number(c, "percent_slot_0x64");
            Equal(Number(c, "raw_signed32_percent_delta"), Recovered_RegenerationMath.SourcePercentDelta(maximum, percent), "raw wrapped delta");
            if (c.GetProperty("finite_model_admitted").GetBoolean())
                Equal(Number(c, "hp_after"), Recovered_RegenerationMath.Consume(Hp(max: maximum, percent: percent), Fixture).After, "admitted overflow edge");
            else Denied("unclosed_negative_percent_writer", () => Recovered_RegenerationMath.Consume(Hp(max: maximum, percent: percent), Fixture));
        }
        foreach (var c in document.RootElement.GetProperty("raw_handler_transitions").EnumerateArray())
        {
            var aggregate = Values(c.GetProperty("start"));
            foreach (var step in c.GetProperty("events").EnumerateArray())
            {
                aggregate = Recovered_RegenerationMath.SourceApply(aggregate,
                    Recovered_RegenerationMath.SourceValues(Number(step, "level")), step.GetProperty("remove").GetBoolean());
                Equal(Values(step), aggregate, "raw handler sequence");
            }
        }
        Equal(int.MinValue, Recovered_RegenerationMath.SourceSaturatingAdd(int.MinValue + 1, -25), "negative saturation");
        Equal(int.MaxValue, Recovered_RegenerationMath.SourceSaturatingAdd(int.MaxValue - 1, 25), "positive saturation");
        // Reviewed HP0 diagnostic is deliberately NOT a supported alive call.
        Denied("unclosed_hp_zero_death_lifecycle", () => Recovered_RegenerationMath.Consume(Hp(hp: 0), Fixture));
    }

    private static void OwnershipGoldens()
    {
        using var document = Evidence("ownership-vectors.json");
        foreach (var c in document.RootElement.GetProperty("cases").EnumerateArray())
        {
            var owner = Empty(Values(c.GetProperty("initial").GetProperty("aggregate")));
            foreach (var step in c.GetProperty("steps").EnumerateArray())
            {
                var request = step.GetProperty("request");
                string op = request[0].GetString()!;
                OwnerResult result = op switch
                {
                    "learn" => owner.Learn(Owner(), Activation(1)),
                    "level_up" => owner.LevelUp(Owner(), Activation(owner.State.Learned!.BaseLevel + 1)),
                    "set_level" => owner.SetBaseLevel(request[1].GetInt32(), Owner(), Activation(request[1].GetInt32())),
                    "forget" => owner.Forget(Owner()),
                    "suspend" => owner.Suspend(Owner()),
                    "resume" => owner.Resume(Owner()),
                    "rebuild" => owner.Rebuild(Owner(), Activation(owner.State.Learned!.EffectiveLevel), K(true)),
                    "refresh_record" => owner.RefreshRecord(request[1].GetInt32(), Owner(), Activation(request[1].GetInt32())),
                    _ => throw new Exception("Unknown operation " + op)
                };
                var learned = step.GetProperty("learned_level");
                Equal(learned.ValueKind == JsonValueKind.Null ? null : (int?)learned.GetInt32(), owner.State.Learned?.BaseLevel, op + " learned");
                Equal(step.GetProperty("enabled").GetBoolean(), owner.State.EffectsEnabled, op + " enabled");
                Equal(Values(step.GetProperty("aggregate")), owner.State.Aggregate, op + " aggregate");
                var record = step.GetProperty("record");
                if (record.ValueKind == JsonValueKind.Null) Equal<Persistent1228?>(null, owner.State.Record, op + " record removed");
                else
                {
                    Equal(Number(record, "level"), owner.State.Record!.Level, op + " record level");
                    Equal(record.GetProperty("active").GetBoolean(), owner.State.Record.Active, op + " active");
                    Equal(Values(record.GetProperty("values")), owner.State.Record.Values, op + " snapshot");
                }
                if (step.TryGetProperty("success", out var success) && op is "learn" or "level_up" or "set_level" or "forget")
                    Equal((bool?)success.GetBoolean(), result.NativeApiSuccess, op + " native success");
                if (step.TryGetProperty("record_refresh_disposition", out var disposition))
                    Equal(disposition.GetString(), result.Disposition, op + " disposition");
                var events = step.GetProperty("raw_operations");
                Equal(events.GetArrayLength(), result.RawOperations.Count, op + " operation count");
                for (int n = 0; n < events.GetArrayLength(); n++)
                {
                    Equal(events[n].GetProperty("operation").GetString(), result.RawOperations[n].Operation, op + " order");
                    Equal(Values(events[n].GetProperty("snapshot")), result.RawOperations[n].Snapshot, op + " stored remove values");
                }
            }
        }
    }

    private static void AdmissionAndStateChecks()
    {
        Denied("unknown_cant_restore_life_c6", () => Recovered_RegenerationMath.Consume(Hp() with { CantRestoreLifeSlotC6 = null }, Fixture));
        Denied("unknown_slot188", () => Recovered_RegenerationMath.Consume(Hp() with { Slot188 = null }, Fixture));
        Denied("unclosed_hp_writer_modifier", () => Recovered_RegenerationMath.Consume(Hp() with { Slot189 = K(1) }, Fixture));
        Denied("not_admitted_single_actor_invocation_for_frame", () => Recovered_RegenerationMath.Consume(Hp() with { SingleActorInvocationForFrame = K(false) }, Fixture));
        Denied("fixture_is_not_host_evidence_hp", () => Recovered_RegenerationMath.Consume(Hp(), ExecutionPurpose.SourceFaithfulHost));
        var nativeGates = new (string Name, HpInputs Input)[]
        {
            ("cant_restore_life_c6", HostAdmissionInput() with { CantRestoreLifeSlotC6 = Host(0) }),
            ("slot188", HostAdmissionInput() with { Slot188 = Host(0) }),
            ("slot189", HostAdmissionInput() with { Slot189 = Host(0) }),
            ("dead_flag80", HostAdmissionInput() with { DeadFlag80 = Host(false) }),
            ("death_queue_resolved", HostAdmissionInput() with { DeathQueueResolved = Host(true) }),
            ("earlier_heartbeat_effects_resolved", HostAdmissionInput() with { EarlierHeartbeatEffectsResolved = Host(true) })
        };
        foreach (var gate in nativeGates)
        {
            var host = new TestHpHost(gate.Input);
            Denied("original_source_gate_unresolved_" + gate.Name,
                () => New_HpHostBoundary.Apply(host, ExecutionPurpose.SourceFaithfulHost));
            Equal(0, host.Writes.Count, gate.Name + " NEW host claim cannot admit native branch");
            Equal(500, host.Hp, gate.Name + " rejected before actual HP mutation");
        }
        var admittedHost = new TestHpHost(HostAdmissionInput());
        New_HpHostBoundary.Apply(admittedHost, ExecutionPurpose.SourceFaithfulHost);
        Equal(535, admittedHost.Hp, "real HP/max/frame/lock may use host provenance when native gates have separate source provenance");
        Denied("frame_outside_normal_incremented_clock_domain", () => Recovered_RegenerationMath.Consume(
            HostAdmissionInput() with { SharedFrame = Host(0) }, ExecutionPurpose.SourceFaithfulHost));
        var owner = Empty(); var before = owner.State;
        Denied("unknown_equipment_weapon_limit", () => owner.Learn(Owner(), Activation(1) with { EquipmentAndWeaponLimitAdmitted = null }));
        Equal(before, owner.State, "unknown gate does not mutate learned or aggregate");
        Denied("original_source_gate_unresolved_equipment_weapon_limit", () => owner.Learn(Owner(), Activation(1) with {
            EquipmentAndWeaponLimitAdmitted = new(true, InputOrigin.ExistingHostInvariant, "inventory contains weapon; native gate NOT established") }));
        Equal(before, owner.State, "host inventory is not source weapon admission");
        owner.SetBaseLevel(1, Owner(), Activation(4));
        Equal(new Learned1228(1, 4), owner.State.Learned, "initial separate base/effective");
        Equal(1, owner.State.Record!.Level, "initial new entry applies requested level");
        owner.SetBaseLevel(2, Owner(), Activation(5));
        Equal(new Learned1228(2, 5), owner.State.Learned, "setter separate base/effective");
        Equal(5, owner.State.Record!.Level, "later setter applies effective level");
        var unchanged = owner.State;
        owner.SetBaseLevel(2, Owner(), new(null, null, null, null, null));
        Equal(unchanged, owner.State, "unchanged setter does not recalculate or reapply");
        owner.RefreshRecord(8, Owner(), Activation(8));
        owner.Rebuild(Owner(), Activation(5), K(true));
        Equal(8, owner.State.Record!.Level, "lower effective rebuild retains higher record");
        Equal(5, owner.State.Learned!.EffectiveLevel, "record refresh does not edit learned registry");
        owner.SetBaseLevel(1, Owner(), Activation(1));
        Equal(1, owner.State.Record!.Level, "learned setter downgrade removes old before apply");
        owner.SetBaseLevel(0, Owner(), Activation(1));
        Equal<Learned1228?>(null, owner.State.Learned, "nonpositive setter removes");
        Equal(false, owner.LevelUp(Owner(), Activation(1)).NativeApiSuccess, "levelup absent returns false");
        owner.RefreshRecord(8, Owner(), Activation(8));
        owner.Learn(Owner(), Activation(1));
        Equal(1, owner.State.Learned!.BaseLevel, "new learned entry created alongside prior persistent record");
        Equal(8, owner.State.Record!.Level, "initial learn still uses lower-refresh rejection");
        owner.Forget(Owner());
        var saturated = Empty(new(int.MaxValue - 10, 2));
        saturated.Learn(Owner(), Activation(1)); saturated.Forget(Owner());
        Equal(int.MaxValue - 25, saturated.State.Aggregate.Point, "saturation removal is not base recomputation");
        // Original positive levels are bounded; failed new finite admission is atomic.
        before = owner.State;
        Denied("requested_base_level_exceeds_known_maximum", () => owner.SetBaseLevel(8, Owner(), Activation(8) with { MaximumBaseLevel = K(7) }));
        Equal(before, owner.State, "invalid maximum preserves state");
        Denied("not_admitted_source_dirty_rebuild_requested", () => owner.Rebuild(Owner(), Activation(1), K(false)));
    }

    private static void HostWritesAndRestart()
    {
        var host = new TestHpHost(Hp(hp: 990));
        New_HpHostBoundary.Apply(host, Fixture);
        Equal(1000, host.Hp, "actual owned host HP changes");
        Equal("point_slot62,percent_slot64,shared_late_max_clamp", string.Join(',', host.Writes.Select(x => x.Operation)), "host write order");
        Equal(1015, host.Writes[0].After, "no early fixed clamp");
        Equal(1025, host.Writes[1].After, "percent before late clamp");
        var rejecting = new TestHpHost(Hp(max: 1000, percent: int.MaxValue));
        Denied("unclosed_negative_percent_writer", () => New_HpHostBoundary.Apply(rejecting, Fixture));
        Equal(500, rejecting.Hp, "rejected wrap before any host mutation");
        Equal(0, rejecting.Writes.Count, "rejected wrap no write prefix");
        var failing = new TestHpHost(Hp()) { FailAtWrite = 2 };
        try { New_HpHostBoundary.Apply(failing, Fixture); throw new Exception("Expected host failure"); }
        catch (IOException) { Equal(525, failing.Hp, "host exception preserves preceding source write"); }
        var owner = Empty(new(0, 0)); owner.SetBaseLevel(8, Owner(), Activation(8));
        string serialized = JsonSerializer.Serialize(owner.Capture());
        var loaded = JsonSerializer.Deserialize<OwnerCheckpoint>(serialized)!;
        try
        {
            JsonSerializer.Deserialize<OwnerCheckpoint>(serialized.Replace("\"Active\":true,", "").Replace(",\"Active\":true", ""));
            throw new Exception("Missing Active must not become false");
        }
        catch (JsonException) { _checks++; }
        var restored = New_Passive1228Owner.Restore(loaded, Owner(), K(true), Fixture);
        Equal(owner.State, restored.State, "serialized owner roundtrip no implicit reapply");
        restored.Rebuild(Owner(), Activation(8), K(true));
        Equal(new Contributions(200, 3), restored.State.Aggregate, "explicit rebuild stays one record after load");
        restored.Suspend(Owner());
        loaded = JsonSerializer.Deserialize<OwnerCheckpoint>(JsonSerializer.Serialize(restored.Capture()))!;
        restored = New_Passive1228Owner.Restore(loaded, Owner(), K(true), Fixture);
        restored.Resume(Owner()); restored.Resume(Owner());
        Equal(new Contributions(200, 3), restored.State.Aggregate, "suspended record load resumes exactly once");
        Denied("unknown_saved_aggregate_snapshot_ownership", () => New_Passive1228Owner.Restore(loaded, Owner(), null, Fixture));
        Denied("invalid_saved_record_snapshot", () => New_Passive1228Owner.Restore(loaded with {
            State = loaded.State with { Record = loaded.State.Record! with { Values = new(999, 3) } } }, Owner(), K(true), Fixture));
        restored.Forget(Owner());
        host = new TestHpHost(Hp(point: restored.State.Aggregate.Point, percent: restored.State.Aggregate.Percent));
        New_HpHostBoundary.Apply(host, Fixture);
        Equal(500, host.Hp, "forget really stops HP contribution");
        // Prove source-required validator accepts only separately sourced claims;
        // these test witnesses are not exported as a playable profile.
        var productionOwner = new OwnerInputs(Source(true), Source(true), Source(true), Source(true));
        var production = New_Passive1228Owner.CreateEmpty(Source(new Contributions(0, 0)), Source(true), productionOwner, ExecutionPurpose.SourceFaithfulHost);
        production.Learn(productionOwner, new(Source(true), Source(true), Source(true), Source(1), Source(8)));
        Equal(1, production.State.Learned!.BaseLevel, "explicit provenance path");
    }

    private sealed class TestHpHost(HpInputs input) : IRegenerationHpHost
    {
        public int Hp { get; private set; } = input.Hp!.Value;
        public int FailAtWrite { get; init; }
        public List<HpWrite> Writes { get; } = [];
        public HpInputs ObserveRegenerationInputs() => input with { Hp = input.Hp! with { Value = Hp } };
        public void WriteHp(HpWrite write)
        {
            if (FailAtWrite != 0 && Writes.Count + 1 == FailAtWrite) throw new IOException("injected persistence boundary failure");
            Equal(Hp, write.Before, "host reads same authoritative HP");
            Hp = write.After; Writes.Add(write);
        }
    }
}
