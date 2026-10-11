using Jianxia2.BusinessScripts;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.CombatTestPassive;
using Jianxia2.BusinessHost.CombatTestPassive.CapacityV3;

internal static class LegacyCursorCases
{
    // Read-only regression against the exact historical R10 real-clock save.
    // Its successful v2 events remain v2 evidence; no v3 migration is attempted.
    internal const string ActualSha256="80254d41eeae7f0cebe86a47faa7083217ea88a3b38b9e9841ab20fd480ebfee";
    internal static void Run(HostFixture f,string path,string report,Action<bool,string> check)
    {
        byte[] raw=BoundedFile.Read(path,4*1024*1024);
        check(CapacityMeasuredTicket.Digest(raw)==ActualSha256,"legacy_v2_actual_r10_saved_input_identity");
        using(var doc=JsonDocument.Parse(raw))Passive1228StoredWorld.ValidateRawSnapshot(doc.RootElement);
        var snapshot=JsonSerializer.Deserialize<OnlineState>(raw,BusinessStore.Json)??throw new InvalidDataException("legacy_v2_empty");
        BusinessStore.Validate(snapshot);
        check(snapshot.Version==2&&snapshot.Passive1228World is{Owners.Count:1}&&snapshot.Capacity1228World is null,"legacy_v2_original_envelope_not_migrated");
        check(raw.AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(snapshot,BusinessStore.Json))&&
            raw.AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(snapshot,BusinessStore.LegacyJson)),"legacy_v2_actual_raw_roundtrip_byte_identical");
        string directory=Path.Combine(report,"legacy-v2-copy");Directory.CreateDirectory(directory);
        string copy=Path.Combine(directory,"business-world.json");File.WriteAllBytes(copy,raw);
        using var store=new BusinessStore(directory,f.Worlds.Snapshot().Select(x=>x.Map).ToHashSet(),f.Maps,
            combatTestEnabled:true,passive1228Enabled:true);
        foreach(var (id,owner) in store.State.Passive1228World!.Owners)
        {
            check(owner.Source.Records.Any(x=>x.Kind==Passive1228HostSourceKind.AcceptedClock&&x.After.Context.Hp>x.Before.Context.Hp),
                "legacy_v2_actual_saved_positive_heal_source_retained");
            var cursor=f.CombatExecutor.Validate(store.State,id)??throw new InvalidDataException("legacy_v2_adapter_missing_original_cursor");
            var projection=cursor.ReadVerifiedProjection();
            var authority=new Passive1228WindowReplayAuthority(owner.Window,new Passive1228HostIndependentSource(store,store.State,f.CombatExecutor,f.Maps),Passive1228SourceView.Committed);
            var result=CombatTestPassive1228Journal.Replay(owner.Journal,authority);
            check(Capacity1228Continuation.Same(result,projection.State)&&Capacity1228Continuation.Same(projection.Window,owner.Window)&&
                result.Context.Hp==store.State.AdventurePlayers[id].Hp,"legacy_v2_adapter_original_source_hp_and_full_journal_replay");
        }
        check(raw.AsSpan().SequenceEqual(File.ReadAllBytes(path))&&raw.AsSpan().SequenceEqual(File.ReadAllBytes(copy)),"legacy_v2_actual_and_copy_files_not_rewritten");
    }
}
