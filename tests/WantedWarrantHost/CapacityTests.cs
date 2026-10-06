using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

internal sealed partial class WarrantHostSuite
{
    private async Task CapacityDenial()
    {
        var fixture = Fixture("capacity"); await fixture.Seed(); var clock = new WarrantClock();
        int passiveOwners = 0, warrantBytes;
        // Deliberately generated, validated canonical capacity fixture, isolated from
        // playable success fixtures. Passive NEW idle owners hold only explicit VIP
        // metadata, no item/task/receipt/entity. No original progression is invented.
        using (var stopped = new BusinessStore(fixture.SavePath, WantedLifecycleWorlds.All))
        {
            var state = stopped.State; var templateProfile = state.WantedLifecycles[2]; var templateActor = state.Gameplay.Actors[2];
            var templateVip = state.WantedWarrants[1].Vip!; var templateAccount = state.Accounts[fixture.Second];
            T Clone<T>(T value) => JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(value, BusinessStore.Json), BusinessStore.Json)!;
            while (JsonSerializer.SerializeToUtf8Bytes(state.WantedWarrants, BusinessStore.Json).Length < WantedWarrantService.MaximumBytes - WantedWarrantService.InvocationReserveBytes / 2)
            {
                if (++passiveOwners > 200) throw new InvalidOperationException("fixture_capacity_generation_bound");
                uint id = state.NextCharacterId++; string account = "capacity" + id;
                var credentials = Clone(templateAccount); credentials.Username = account; state.Accounts.Add(account, credentials);
                state.Characters.Add(id, state.Characters[2] with { Id = id, Account = account, Name = "容量观察" + id,
                    ProvenanceDescription = "NEW isolated passive capacity-only owner, no gameplay progression imported" });
                var actor = Clone(templateActor); actor.Id = id; state.Gameplay.Actors.Add(id, actor);
                var profile = Clone(templateProfile); profile.CharacterId = id; profile.ProfileGeneration = id; state.WantedLifecycles.Add(id, profile);
                var vip = Clone(templateVip); vip.ProvenanceDescription = "NEW容量边界独立观察" + new string('测', 490);
                state.WantedWarrants.Add(id, new() { CharacterId = id, CharacterGeneration = 1, ProfileGeneration = profile.ProfileGeneration, Vip = vip });
            }
            warrantBytes = JsonSerializer.SerializeToUtf8Bytes(state.WantedWarrants, BusinessStore.Json).Length;
            BusinessStore.Validate(state); stopped.Save();
            Check(warrantBytes <= WantedWarrantService.MaximumBytes && state.WantedWarrants.Values.All(p => p.Receipt is null),
                "near-capacity fixture is canonical valid and contains no fabricated operation receipts");
        }
        await using var server = fixture.Server(clock); WarrantFixture.SourceDraws(server); await server.StartAsync();
        await using var client = await fixture.Login(server); await using var other = await fixture.Login(server, 2);
        await Accept(server, client); await Accept(server, other);
        Check(OnlineSnapshotCapacity.LifecycleReserveBytes(server.Store.State, WantedLifecycleService.SnapshotGrowthReserveBytes) == 2L * WantedLifecycleService.SnapshotGrowthReserveBytes,
            "two actual accepted owners independently retain terminal source reserves");
        var stateReply = await Warrant(client); var request = UseRequest(stateReply); int calls = 0;
        server.WantedWarrant!.ObserveHostForTest = _ => calls++;
        string before = Bytes(server.Store.State), members = Bytes(server.Npc.WorldMemberships());
        byte[] disk = File.ReadAllBytes(Path.Combine(fixture.SavePath, "business-world.json"));
        var denied = (await client.Call(WantedWarrantOp.Use, request)).Json<WantedWarrantReply>();
        Check(!denied.Accepted && !denied.ScriptSucceeded && denied.Saved && denied.Code == "wanted_warrant_store_budget" && calls == 0,
            "actual authenticated Use rejects over-capacity before any source or reservation");
        Check(before == Bytes(server.Store.State) && members == Bytes(server.Npc.WorldMemberships()) && disk.SequenceEqual(File.ReadAllBytes(Path.Combine(fixture.SavePath, "business-world.json"))),
            "capacity denial is byte-identical actor/member/journal/receipt/whole-save state");
        var officer = await Officer(other);
        var confirm = (await other.Call(WantedLifecycleOp.Choose, OfficerChoice(officer, officer.Dialogue!.Options.Single(o => o.Text.Contains("我不杀了", StringComparison.Ordinal))))).Json<WantedLifecycleReply>();
        var cancelled = (await other.Call(WantedLifecycleOp.Choose, OfficerChoice(confirm, confirm.Dialogue!.Options.Single(o => o.Text.Contains("我就不杀", StringComparison.Ordinal))))).Json<WantedLifecycleReply>();
        Check(cancelled.ScriptSucceeded && cancelled.Saved && cancelled.State is { Stage: "cancelled" } && server.Store.State.WantedLifecycles[1].Tasks[1100] == 1,
            "other owner can spend own actual cancellation reserve after rejected warrant admission");
        _outcomes.Add(new { mode = "capacity", passiveOwners, warrantBytes, warrantSectionLimit = WantedWarrantService.MaximumBytes,
            sourceCalls = calls, actualUseDenied = true, wholeSaveByteStable = true, otherOwnerCancellationSucceeded = true });
    }
}
