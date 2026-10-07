using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

internal sealed partial class AdventureHostSuite
{
    private async Task CreationWire()
    {
        await using var fixture = Fixture("creation-wire"); await fixture.Host.StartAsync();
        await using var guest = await AdventureWire.Connect(fixture.Host.Port);
        Check(Code(await guest.Call(AdventureOp.CreationCatalogRequest, new EmptyRequest())) == "authentication_required", "catalog requires authentication");
        Check(Code(await guest.Call(AdventureOp.Create, AdventureFixture.Intent())) == "authentication_required", "create requires authentication");
        await using var client = await fixture.Register(AdventureFixture.Credentials());
        var catalog = (await client.Call(AdventureOp.CreationCatalogRequest, new EmptyRequest())).Json<AdventureCreationCatalog>();
        Check(catalog is { Enabled: true, CanCreate: true, OwnedCharacters: 0, MaximumCharacters: 4 } &&
            catalog.PolicyId == AdventureInitialPolicy.Id && catalog.PolicySha256 == AdventureInitialPolicy.Sha256 &&
            catalog.Choices.Single() is { AppearanceId: 1011, Gender: "male" }, "authenticated explicit policy catalog");
        string before = fixture.StateJson();
        foreach (string json in new[] { "null", "[]", "true", "\"bad\"", "123" })
        {
            Check(Denied(await client.Raw(AdventureOp.Create, json)), "nonobject create refused");
            Check(fixture.StateJson() == before, "nonobject create atomic");
        }
        foreach ((string member, JsonNode? value) in new (string, JsonNode?)[]
        {
            ("name", null), ("name", JsonValue.Create(5)), ("creationId", null), ("creationId", JsonValue.Create(false)),
            ("appearanceId", null), ("appearanceId", JsonValue.Create("1011")), ("gender", null), ("gender", new JsonObject()),
            ("policyId", null), ("policyVersion", JsonValue.Create("1")), ("characterId", JsonValue.Create(1)),
            ("cash", JsonValue.Create(999)), ("position", new JsonObject()), ("tasks", new JsonObject())
        })
        {
            var raw = JsonSerializer.SerializeToNode(AdventureFixture.Intent() with { RequestId = Guid.NewGuid().ToString("N") }, WireJson.Options)!.AsObject();
            raw[member] = value;
            Check(Denied(await client.Raw(AdventureOp.Create, raw.ToJsonString())), "invalid create member refused:" + member);
            Check(fixture.StateJson() == before, "invalid create member atomic:" + member);
        }
        foreach (string member in new[] { "creationId", "name", "appearanceId", "gender", "policyId", "policyVersion" })
        {
            var raw = JsonSerializer.SerializeToNode(AdventureFixture.Intent() with { RequestId = Guid.NewGuid().ToString("N") }, WireJson.Options)!.AsObject();
            raw.Remove(member); Check(Denied(await client.Raw(AdventureOp.Create, raw.ToJsonString())), "missing creation member refused:" + member);
        }
        var intent = AdventureFixture.Intent();
        foreach (var invalid in new[]
        {
            intent with { PolicyId = "unknown" }, intent with { PolicyVersion = 2 }, intent with { Name = "x" },
            intent with { Name = " 前置空格" }, intent with { Name = new string('长', 40) }, intent with { CreationId = "bad" },
            intent with { AppearanceId = 1012 }, intent with { Gender = "female" }
        }) Check(!(await AdventureFixture.Create(client, invalid)).Accepted && fixture.StateJson() == before, "creation policy or name refused atomically");
        string valid = JsonSerializer.Serialize(intent with { RequestId = Guid.NewGuid().ToString("N") }, WireJson.Options);
        Check(Code(await client.Raw(AdventureOp.Create, valid[..^1] + ",\"name\":\"重复字段\"}")) == "duplicate_json_key", "duplicate creation property refused");
        fixture.Clock.Advance(TimeSpan.FromSeconds(1));
        var created = await AdventureFixture.Create(client, intent);
        Check(created is { Accepted: true, Saved: true, WasReplay: false, CharacterId: 1 }, "valid registration leads to real first actor");
        var movement = await AdventureFixture.Select(client, created.CharacterId);
        var actor = (await client.Call(BusinessOp.StateRequest, new EmptyRequest())).Json<BusinessActorState>();
        Check(actor.Adventure is { Hp: 100, MaxHp: 100, Experience: 0, Sect: 0, Route: 0 } && actor.Level == 1 && actor.Cash == 0 &&
            actor.InitializationProvenance == AdventureInitialPolicy.ProvenanceKind && actor.Adventure.PolicySha256 == AdventureInitialPolicy.Sha256,
            "typed NEW actor marker and real initial business state");
        Check(Position(movement) == AdventureInitialPolicy.Spawn && movement.Saved && !movement.Moving, "real selected fresh actor at declared spawn");
        var world = await AdventureFixture.World(client);
        Check(world.Saved && world.Players.Single().CharacterId == created.CharacterId && world.Npcs.Count == 5 &&
            world.Npcs.All(n => !n.InteractionImplemented) && world.NavigationSha256 == AdventureNavigation.NavigationSha256,
            "world exposes original map navigation and five explicit NPC presentations");
        Check(Code(await client.Call(AdventureOp.Create, AdventureFixture.Intent("已选中后"))) == "leave_character_first", "cannot create while actor selected");
        var state = fixture.Host.Store.State;
        Check(state.Gameplay.Actors[created.CharacterId].Potential == 0 && state.AdventurePlayers[created.CharacterId].Tasks.Count == 44 &&
            state.AdventurePlayers[created.CharacterId].Tasks.Values.All(v => v == 0) && state.AdventurePlayers[created.CharacterId].Inventory.Items.Count == 0 &&
            state.WantedLifecycles.Count == 0 && state.WantedCombat is null && state.PlayerGrowth.Count == 0 && state.WantedMapEntries.Count == 0,
            "real store has no fabricated imported growth task or combat authority");
    }

    private async Task CreationOwnership()
    {
        await using var fixture = Fixture("creation-ownership"); await fixture.Host.StartAsync();
        var credentials = AdventureFixture.Credentials();
        await using var client = await fixture.Register(credentials);
        await using var other = await fixture.Register(AdventureFixture.Credentials());
        var intent = AdventureFixture.Intent("同名新客") with { RequestId = "original-intent" };
        var firstPacket = await client.Call(AdventureOp.Create, intent); var first = firstPacket.Json<AdventureCreateResult>();
        Check(first is { Accepted: true, Saved: true, WasReplay: false }, "first owned actor created");
        string before = fixture.StateJson(); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
        var duplicatePacket = await client.Call(AdventureOp.Create, intent);
        Check(firstPacket.Payload.SequenceEqual(duplicatePacket.Payload) && fixture.StateJson() == before && disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)), "identical transport retry is byte-identical without mutation");
        Check(Code(await client.Call(AdventureOp.Create, intent with { Name = "换名冲突" })) == "request_id_payload_conflict", "transport request ID binds payload");
        var durable = await AdventureFixture.Create(client, intent with { RequestId = "new-transport-id", CreationId = intent.CreationId.ToUpperInvariant() });
        Check(durable is { Accepted: true, Saved: true, WasReplay: true } && durable.CharacterId == first.CharacterId && fixture.StateJson() == before, "creation ID survives new request ID and case normalization");
        Check((await AdventureFixture.Create(client, intent with { RequestId = "conflicting-intent", Name = "不同意图" })).Code == "adventure_creation_nonce_conflict", "creation ID binds original intent");
        Check((await AdventureFixture.Create(other, AdventureFixture.Intent("同名新客"))).Code == "adventure_character_name_taken", "global character name unique across accounts");
        Check(Code(await other.Call(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = first.CharacterId })) == "character_not_owned", "wrong owner cannot select");
        Check(Code(await other.Call(AdventureMovementOp.StateRequest, new EmptyRequest())) == "character_required", "unselected other account has no movement view");
        var second = await AdventureFixture.Create(other, intent with { RequestId = "other-account", Name = "第二位新客" });
        Check(second.Accepted && !second.WasReplay && second.CharacterId != first.CharacterId, "creation ID scoped to actual authenticated account");
        for (int n = 2; n <= 4; n++) Check((await AdventureFixture.Create(client, AdventureFixture.Intent("名额新客" + n))).Accepted, "remaining owned slot creates actual actor");
        Check((await AdventureFixture.Create(client, AdventureFixture.Intent("第五位新客"))).Code == "adventure_character_slots_full", "fifth owned actor refused");
        var catalog = (await client.Call(AdventureOp.CreationCatalogRequest, new EmptyRequest())).Json<AdventureCreationCatalog>();
        Check(!catalog.CanCreate && catalog.OwnedCharacters == 4 && catalog.Code == "adventure_character_slots_full", "full slot catalog consistent");
        Check((await AdventureFixture.Create(client, intent with { RequestId = "full-replay" })) is { Accepted: true, WasReplay: true }, "full account still replays prior creation");
        await client.Call(Op.Logout, new EmptyRequest());
        Check((await client.Call(Op.AuthLogin, credentials)).Json<AuthResult>().Success, "actual login after logout");
        var replay = await AdventureFixture.Create(client, intent with { RequestId = "logout-replay" });
        Check(replay.Accepted && replay.WasReplay && replay.CharacterId == first.CharacterId && replay.Characters.Count == 4, "durable creation replay across logout and login");
        Check(fixture.Host.Store.State.Characters.Count == 5 && fixture.Host.Store.State.AdventurePlayers.Count == 5 &&
            fixture.Host.Store.State.AdventureCreations.Count == 5, "one actor and receipt per committed intent only");
    }

    private async Task CreationFailure()
    {
        await using var fixture = Fixture("creation-fault"); await fixture.Host.StartAsync();
        await using var client = await fixture.Register(AdventureFixture.Credentials());
        var intent = AdventureFixture.Intent("持久化新客");
        string before = fixture.StateJson(); byte[] disk = File.ReadAllBytes(fixture.StoreFile);
        await fixture.Fault(client, true);
        var failed = await AdventureFixture.Create(client, intent);
        Check(failed is { Accepted: false, Saved: false, CharacterId: 0, Code: "adventure_creation_save_failed" }, "real wire creation exposes save failure");
        Check(fixture.StateJson() == before && disk.SequenceEqual(File.ReadAllBytes(fixture.StoreFile)) &&
            fixture.Host.Npc.WorldMemberships().All(w => w.Actors.Count == 0), "failed creation has no half actor receipt ownership membership or disk change");
        Check((await client.Call(Op.CharacterList, new EmptyRequest())).Json<CharacterListResult>().Characters.Count == 0, "failed actor absent from actual character list");
        await fixture.Fault(client, false);
        var retried = await AdventureFixture.Create(client, intent);
        Check(retried is { Accepted: true, Saved: true, WasReplay: false, CharacterId: 1 }, "same intent retries to first actor after failure cleared");
        Check(fixture.Host.Npc.WorldMemberships().Single(w => w.Map == 100).Actors.Contains(1), "successful retry establishes held source world membership");
        Check(JsonNode.DeepEquals(JsonNode.Parse(fixture.StateJson()), JsonNode.Parse(File.ReadAllBytes(fixture.StoreFile))), "successful retry leaves live and disk authority identical");
    }

    private async Task DisabledProfile()
    {
        await using var fixture = Fixture("disabled", enabled: false); await fixture.Host.StartAsync();
        await using var client = await fixture.Register(AdventureFixture.Credentials());
        string before = fixture.StateJson();
        var catalog = (await client.Call(AdventureOp.CreationCatalogRequest, new EmptyRequest())).Json<AdventureCreationCatalog>();
        Check(!catalog.Enabled && !catalog.CanCreate && catalog.Code == "adventure_not_enabled" && catalog.Choices.Count == 0, "existing business profile does not silently enable new policy");
        Check(Code(await client.Call(Op.CharacterCreate, new CharacterCreateRequest { Name = "旧档创建" })) == "trusted_character_import_required", "existing opcode and profile retains explicit-import requirement");
        Check((await AdventureFixture.Create(client, AdventureFixture.Intent())).Code == "adventure_not_enabled" && before == fixture.StateJson(), "disabled new creation cannot backfill profile");
    }
}
