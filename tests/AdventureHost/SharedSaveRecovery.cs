using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.Shared;

internal sealed partial class AdventureHostSuite
{
    private async Task RegistrationRecovery()
    {
        foreach (bool npcBeforeSave in new[] { true, false })
        {
            await using var fixture = Fixture(npcBeforeSave ? "registration-npc-fault" : "registration-replace-fault");
            await fixture.Host.StartAsync(); var owner = AdventureFixture.Credentials();
            await using var client = await fixture.Register(owner);
            uint id = (await AdventureFixture.Create(client, AdventureFixture.Intent())).CharacterId;
            var binding = await AdventureFixture.Select(client, id);
            await using var catalogClient = await fixture.Login(owner);
            await using var rejectedClient = await AdventureWire.Connect(fixture.Host.Port);
            var rejectedCredentials = AdventureFixture.Credentials();
            string before = fixture.StateJson(); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
            await fixture.Fault(client, true, npcBeforeSave);
            try
            {
                var registration = (await rejectedClient.Call(Op.AuthRegister, rejectedCredentials)).Json<AuthResult>();
                Check(!registration.Success && registration.Error == "registration_save_failed", "actual failed registration reports save failure");
                Check(!fixture.Host.Npc.IsSaved && fixture.StateJson() == before && disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)),
                    "failed registration retains dirty NPC owner but rolls back staged account without actor or disk mutation");
                Check(!fixture.Host.Store.State.Accounts.ContainsKey(rejectedCredentials.Username), "failed registration account never becomes authority");
                var catalog = (await catalogClient.Call(AdventureOp.CreationCatalogRequest, new EmptyRequest())).Json<AdventureCreationCatalog>();
                Check(!catalog.CanCreate && catalog.Code == "world_save_pending", "shared dirty NPC owner blocks creation catalog");
                Check(Denied(await client.Call(AdventureMovementOp.Move, AdventureFixture.Move(binding, AdventureFixture.Target("weapons")))),
                    "shared dirty NPC owner blocks existing normal movement");
            }
            finally { await fixture.Fault(client, false, npcBeforeSave); }
            fixture.Clock.Advance(TimeSpan.FromMilliseconds(100));
            using (var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(4)))
                while (!fixture.Host.Npc.IsSaved) await Task.Delay(25, timeout.Token);
            Check(fixture.StateJson() == before && disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)),
                "background retry alone clears NPC dirty flag and saves unchanged rollback state");
            var recoveredCatalog = (await catalogClient.Call(AdventureOp.CreationCatalogRequest, new EmptyRequest())).Json<AdventureCreationCatalog>();
            Check(recoveredCatalog.CanCreate && recoveredCatalog.Code.Length == 0 && recoveredCatalog.OwnedCharacters == 1,
                "creation catalog recovers without reissuing failed registration");
            var moving = (await client.Call(AdventureMovementOp.Move, AdventureFixture.Move(binding, AdventureFixture.Target("weapons")))).Json<AdventureMovementReply>();
            Check(moving.Accepted && moving.State!.Saved && Position(moving.State) == Position(binding), "existing normal actor accepts intent after shared save recovery");
            var advanced = await fixture.Step(client, moving.State!);
            Check(advanced.Saved && Position(advanced) != Position(binding), "existing normal actor really moves under scheduler after failed registration clears");
            await client.Call(AdventureMovementOp.Stop, AdventureFixture.Stop(advanced));
            var retried = (await rejectedClient.Call(Op.AuthRegister, rejectedCredentials)).Json<AuthResult>();
            Check(retried.Success && retried.Characters.Count == 0 && fixture.Host.Store.State.Characters.Count == 1,
                "same credentials can register fresh after rollback with no half actor");
            _evidence.Add(new { scenario = "failed-registration-shared-save", fault = npcBeforeSave ? "Npc.BeforeSave" : "Store.BeforeReplace",
                automaticRecovery = true, retainedActorMoved = true, stagedAccountRolledBack = true });
        }
    }

    private async Task MixedLegacyRecovery()
    {
        string save = Path.Combine(_private, "mixed-legacy-checkpoints");
        var first = AdventureFixture.Credentials(); var second = AdventureFixture.Credentials();
        await using (var registration = new AdventureFixture(_root, _maps, save))
        {
            await registration.Host.StartAsync();
            await using var a = await registration.Register(first); await using var b = await registration.Register(second);
        }
        // Explicit legacy-only initial profiles, kept separate from normal creation.
        // No assignment, NPC entity, arrival, death, or reward is imported.
        using (var store = new BusinessStore(save))
        {
            store.Import(FixtureData.Characters(first.Username, second.Username));
            store.ImportWantedLifecycle(FixtureData.Profiles(), Path.Combine(_root, "server-business/Online/WantedQuest"));
            var config = WantedCombatProfiles.Load(Path.Combine(_root, "config/wanted-combat-v1.json"));
            store.ImportWantedCombat(FixtureData.Combat(config), config);
        }
        await using var fixture = new AdventureFixture(_root, _maps, save, legacyServices: true);
        fixture.Clock.Advance(new DateTimeOffset(2026, 10, 6, 12, 0, 0, TimeSpan.Zero) - DateTimeOffset.UnixEpoch);
        await fixture.Host.StartAsync(); var normal = AdventureFixture.Credentials();
        await using var client = await fixture.Register(normal);
        uint id = (await AdventureFixture.Create(client, AdventureFixture.Intent("混合档新客"))).CharacterId;
        var binding = await AdventureFixture.Select(client, id);
        await using var catalogClient = await fixture.Login(normal);
        await using var legacy = await fixture.Login(first);
        Check((await legacy.Call(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 1 })).Json<ActionResult>().Success,
            "actual authenticated selection of explicit legacy fixture");
        var initial = (await legacy.Call(WantedLifecycleOp.StateRequest, new WantedLifecycleStateRequest())).Json<WantedLifecycleReply>().State!;
        string normalBefore = JsonSerializer.Serialize(fixture.Host.Store.State.AdventurePlayers[id], BusinessStore.Json);
        int sourceCalls = 0; fixture.Host.WantedLifecycle!.ObserveHostForTest = _ => sourceCalls++;
        await fixture.Fault(client, true);
        try
        {
            var failed = (await legacy.Call(WantedLifecycleOp.Open, new WantedLifecycleOpenRequest
                { ProfileGeneration = initial.ProfileGeneration, Revision = initial.Revision })).Json<WantedLifecycleReply>();
            Check(!failed.Saved && !fixture.Host.WantedLifecycle.IsSaved && failed.Code == "wanted_lifecycle_save_failed",
                "actual legacy wire open reservation becomes dirty on failed write");
            Check(sourceCalls == 0, "failed dispatch reservation executes no source effects");
            Check(!(await catalogClient.Call(AdventureOp.CreationCatalogRequest, new EmptyRequest())).Json<AdventureCreationCatalog>().CanCreate,
                "dirty lifecycle blocks normal creation admission");
        }
        finally { await fixture.Fault(client, false); }
        string retainedPrefix = fixture.StateJson();
        fixture.Clock.Advance(TimeSpan.FromMilliseconds(100));
        using (var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(4)))
            while (!fixture.Host.WantedLifecycle.IsSaved) await Task.Delay(25, timeout.Token);
        Check(sourceCalls == 0 && retainedPrefix == fixture.StateJson(), "background lifecycle checkpoint persists exact reserved prefix without source replay");
        Check((await catalogClient.Call(AdventureOp.CreationCatalogRequest, new EmptyRequest())).Json<AdventureCreationCatalog>().CanCreate,
            "normal catalog recovers from mixed lifecycle dirty flag");
        var moved = (await client.Call(AdventureMovementOp.Move, AdventureFixture.Move(binding, AdventureFixture.Target("weapons")))).Json<AdventureMovementReply>();
        Check(moved.Accepted && moved.State!.Saved, "normal actor can move after mixed lifecycle checkpoint");
        await client.Call(AdventureMovementOp.Stop, AdventureFixture.Stop(moved.State!));
        Check(normalBefore == JsonSerializer.Serialize(fixture.Host.Store.State.AdventurePlayers[id], BusinessStore.Json),
            "legacy recovery does not rewrite normal profile or position");

        // Fault-only host seam: an actual shared world checkpoint is attempted
        // under the real Ping gate. No dirty flag, entity, combat hit, or reply is
        // synthesized, and no gameplay service effect is invoked by the probe.
        string probeId = Guid.NewGuid().ToString("N");
        fixture.Host.BeforeHandle = packet =>
        {
            if (packet.Opcode != Op.Ping || packet.Json<EmptyRequest>().RequestId != probeId) return;
            fixture.Host.Store.BeforeReplace = () => throw new IOException("adventure_test_mixed_world_checkpoint");
            if (fixture.Host.WantedWorld!.RetrySave()) throw new InvalidOperationException("adventure_test_world_fault_not_reached");
            fixture.Host.BeforeHandle = null;
        };
        await client.Call(Op.Ping, new EmptyRequest { RequestId = probeId });
        Check(!fixture.Host.WantedWorld!.IsSaved, "actual shared combat checkpoint failure owns its dirty flag");
        string beforeCombatRecovery = fixture.StateJson();
        try
        {
            Check(!(await catalogClient.Call(AdventureOp.CreationCatalogRequest, new EmptyRequest())).Json<AdventureCreationCatalog>().CanCreate,
                "dirty legacy combat checkpoint blocks normal catalog");
            Check(Denied(await client.Call(AdventureMovementOp.Move, AdventureFixture.Move(moved.State!, AdventureFixture.Target("weapons"), 3))),
                "dirty legacy combat checkpoint blocks normal movement");
        }
        finally { await fixture.Fault(client, false); }
        fixture.Clock.Advance(TimeSpan.FromMilliseconds(100));
        using (var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(4)))
            while (!fixture.Host.WantedWorld.IsSaved) await Task.Delay(25, timeout.Token);
        Check(sourceCalls == 0 && beforeCombatRecovery == fixture.StateJson(), "background combat retry saves unchanged shared state without effects");
        Check((await catalogClient.Call(AdventureOp.CreationCatalogRequest, new EmptyRequest())).Json<AdventureCreationCatalog>().CanCreate,
            "normal creation catalog recovers from mixed combat dirty flag");
        var recovered = (await client.Call(AdventureMovementOp.Move, AdventureFixture.Move(moved.State!, AdventureFixture.Target("weapons"), 3))).Json<AdventureMovementReply>();
        Check(recovered.Accepted && recovered.State!.Saved, "normal movement accepts new intent after combat save recovery");
        var advanced = await fixture.Step(client, recovered.State!);
        Check(advanced.Saved && Position(advanced) != Position(binding), "normal actor really moves after mixed dirty owners recover");
        Check(fixture.Host.Store.State.WantedCombat!.Entities.Count == 0 && fixture.Host.Store.State.WantedMapEntries.Count == 0 && sourceCalls == 0,
            "compatibility probe creates no target reward arrival or source replay");
        _evidence.Add(new { scenario = "mixed-legacy-shared-checkpoints", legacyInitialProfiles = 2, normalActorsCreatedByWire = 1,
            lifecycleFaultThroughRealOpen = true, combatFaultThroughRealCheckpointProbe = true, sourceCallsReplayed = sourceCalls,
            automaticRecovery = true, retainedNormalActorMoved = true });
    }
}
