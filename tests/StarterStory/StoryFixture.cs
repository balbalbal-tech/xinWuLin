using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
using StarterStoryReply = Jianxia2.BusinessHost.StarterStory.StarterStoryReply;

internal sealed class StoryFixture : IDisposable
{
    internal BusinessStore Store { get; }
    internal StarterStoryService Service { get; }
    internal AdventureNavigation Navigation { get; }
    internal string FilePath { get; }
    internal StoredAdventurePlayer Player => Store.State.AdventurePlayers[1];
    internal LearningActor Actor => Store.State.Gameplay.Actors[1];
    internal StarterStoryCaller Caller = new(1, 1, "storytest", 100);
    internal string? Denied;
    internal long Owner = 100;
    internal int Writes;
    internal Action<OnlineState>? BeforeWrite;
    internal bool SkipPublish;
    internal bool DoublePublish, ThrowAfterDurable;
    internal Action? OnAuthorize;
    internal StoryFixture(string root, string directory, Func<long, int, long>? award = null)
    {
        Store = new BusinessStore(directory, WantedLifecycleWorlds.All);
        FilePath = Path.Combine(directory, "business-world.json");
        if (Store.State.Characters.Count == 0)
        {
            var credential = PasswordCredentials.Create(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));
            Store.State.Accounts.Add("storytest", new() { Username = "storytest", Salt = credential.Salt, PasswordHash = credential.Hash });
            var now = new DateTimeOffset(2026, 10, 6, 0, 0, 0, TimeSpan.Zero);
            Store.State.Characters.Add(1, new(1, "storytest", "剧情测试", AdventureInitialPolicy.ProvenanceKind, AdventureInitialPolicy.Provenance, []));
            Store.State.Gameplay.Actors.Add(1, new() { Id = 1, Generation = 1, Level = 1, Potential = 0,
                Map = 100, X = AdventureInitialPolicy.Spawn.ScriptX, Y = AdventureInitialPolicy.Spawn.ScriptY,
                Economy = new() { Cash = 0, ForgetTask1941 = 0, Skill3Recipes = [] },
                Travel = new() { FightState = 0, PartyId = null, InteractionDomain = "owned-npc-only" } });
            var p = AdventureInitialPolicy.NewPlayer(1, now, 1011, "male"); Store.State.AdventurePlayers.Add(1, p);
            string nonce = AdventureInitialPolicy.Digest("fixture-story-creation");
            Store.State.AdventureCreations.Add(AdventureInitialPolicy.CreationKey("storytest", nonce), new() { Account = "storytest", NonceSha256 = nonce,
                RequestSha256 = AdventureInitialPolicy.RequestDigest("剧情测试", 1011, "male"), CharacterId = 1, CharacterGeneration = 1,
                Name = "剧情测试", AppearanceId = 1011, Gender = "male", PolicyId = p.PolicyId, PolicySha256 = p.PolicySha256, CreatedUtc = now });
            Store.State.NextCharacterId = 2; Store.Save();
        }
        Navigation = AdventureNavigation.Load(Path.Combine(root, "server-business/Online", AdventureNavigation.ResourceRelativePath));
        var catalog = StarterStoryCatalog.Load(Path.Combine(root, "server-business/Online", StarterStoryCatalog.ResourceRelativePath));
        Service = new(Store.State, catalog, Navigation, caller =>
        {
            OnAuthorize?.Invoke();
            return caller.OwnerToken != Owner ? "starter_owner_replaced" : Denied;
        }, (next, publish) =>
        {
            BeforeWrite?.Invoke(next); StarterStoryService.Validate(next);
            // Exercise the real production helper, including its preparation and
            // live synchronization of resolved receipts belonging to other actors.
            Store.CommitStarterStory(next, () => { if (ThrowAfterDurable) throw new InvalidOperationException("injected_after_durable"); if (!SkipPublish) {publish();if(DoublePublish)publish();} });
            Writes++;
        }, () => Denied is null, award);
        Store.HasUnpublishedDurableSnapshot=()=>Service.Faulted;
    }
    internal StarterStoryReply Accept(int id, string npc) => Service.Accept(Caller, npc, id, Player.Revision);
    internal StarterStoryReply Finish(int id, string npc) => Service.Finish(Caller, npc, id, Player.Revision);
    internal StarterStoryReply Equip(long id = 1, int generation = 1, int slot = 2) => Service.Equip(Caller, id, generation, slot, Player.Revision);
    internal StarterStoryReply Unequip(long id = 1, int generation = 1, int slot = 2) => Service.Unequip(Caller, id, generation, slot, Player.Revision);
    internal void At(string key)
    {
        var npc = AdventureNavigation.Npcs.Single(n => n.Key == key);
        if (!AdventureNavigation.TryQuantize(npc.Position.X, npc.Position.Z, out var p)) throw new InvalidOperationException("fixture_quantize");
        Move(p);
        if (!Navigation.CanContact(Player.Position, key)) throw new InvalidOperationException("fixture_npc_contact");
    }
    internal void Move(AdventurePosition position)
    {
        Player.Position = position; Player.Revision++; Actor.Map = position.Map; Actor.X = position.ScriptX; Actor.Y = position.ScriptY; Actor.Revision++;
        Store.Save();
    }
    internal void Through261()
    {
        At("yesou"); if (!Accept(261, "yesou").Accepted || !Finish(261, "yesou").Accepted) throw new InvalidOperationException("fixture261");
    }
    internal void Through262()
    {
        Through261(); if (!Accept(262, "yesou").Accepted) throw new InvalidOperationException("fixtureaccept262");
        At("weapons"); if (!Finish(262, "weapons").Accepted) throw new InvalidOperationException("fixture262");
    }
    internal long Filler(int weight = 0)
    {
        int cell = Player.Inventory.BagSlots.IndexOf(0); if (cell < 0) throw new InvalidOperationException("fixture_bag_full");
        long id = Player.Inventory.NextInstanceId++;
        Player.Inventory.Items.Add(id, new() { InstanceId = id, Generation = 1, Genre = 9, Detail = 1, Particular = 7,
            Name = "NEW capacity test item", Quantity = 1, Weight = weight, RequiredLevel = 1, EquipmentSlot = 1,
            SourceCatalogSha256 = new string('a', 64) });
        Player.Inventory.BagSlots[cell] = id; return id;
    }
    internal byte[] Bytes() => JsonSerializer.SerializeToUtf8Bytes(Store.State, BusinessStore.Json);
    internal void Persist() => Store.Save();
    internal void SeedArrivalSnapshots()
    {
        // NEW isolated whole-snapshot fixture only, not source execution or an
        // import/gameplay API. Both records have valid complete owner/registration
        // schema. One is already resolved; the other still awaits its callback.
        foreach (uint id in new uint[] { 2, 3 })
        {
            bool resolved = id == 2;
            Store.State.Characters.Add(id, new(id, "storytest", "到达测试" + id, "new-test-fixture",
                "NEW isolated resolved-arrival synchronization fixture; no source callback executed", []));
            Store.State.Gameplay.Actors.Add(id, new() { Id = id, Generation = 1, Revision = 2, Level = 86, Map = 204, X = 100, Y = 100,
                Economy = new() { Cash = 0, ForgetTask1941 = 0, Skill3Recipes = [] },
                Travel = new() { FightState = 0, PartyId = null, InteractionDomain = "owned-npc-only" } });
            var tasks = WantedTaskAccess.LifecycleIds.ToDictionary(task => task, _ => 0L);
            tasks[1100] = resolved ? 0 : 1; tasks[1110] = 86;
            string token = id.ToString("x64", System.Globalization.CultureInfo.InvariantCulture);
            var profile = new StoredWantedLifecycle
            {
                CharacterId = id, CharacterGeneration = 1, ProfileGeneration = id, Revision = 2,
                ProvenanceKind = "new-test-fixture", ProvenanceDescription = "NEW isolated arrival receipt fixture for whole-snapshot commit",
                OfficerAuthorized = true, Reputation = 7, PlayerSex = "少侠", Tasks = tasks,
                VerificationBinding = new() { Kind = "known-nil", Observation = "Explicit test fixture observation; original binding not inferred" },
                Calendar = new() { OffsetMinutes = 0, TimeZoneObservation = "Explicit NEW UTC test fixture" },
                MissionSlots = Enumerable.Repeat(0, 36).ToList(), TaskAccessCodes = WantedTaskAccess.LifecycleIds.ToDictionary(task => task, _ => 0),
                TaskObserverMode = "new-host-no-external-listeners",
                Inventory = new() { Version = 1, CompleteSnapshot = true, Width = 2, Height = 2, Grid = [0, 0, 0, 0], MaximumWeight = 1000, NextItemIndex = 1, Items = [] },
                Stage = resolved ? "cancelled" : "waiting-arrival", NextTriggerHandle = 2,
                OperationId = token, AcceptedRevision = 1, AcceptedOpcode = WantedLifecycleOp.Changed, ScriptSucceeded = true,
                Region600 = new() { Handle = 1, CustomId = 600, TriggerId = 1600, TargetMap = 204,
                    State = resolved ? "cancelled" : "registered", Callback = "CreateKiller", RegistrationId = token }
            };
            Store.State.WantedLifecycles.Add(id, profile);
            Store.State.WantedMapEntries.Add(id, new() { CharacterId = id, CharacterGeneration = 1, ProfileGeneration = id,
                ProfileRevision = 2, RegionHandle = 1, RegionRegistrationId = token, PreviousMap = 100, EnteredMap = 204, ActorRevision = 2 });
        }
        Store.State.NextCharacterId = 4;
        BusinessStore.Validate(Store.State);
        // A normal Save intentionally retires resolved receipts. Seed these
        // validated starting bytes explicitly so the production Story helper is
        // the next and only operation that can retire and synchronize this one.
        File.WriteAllBytes(FilePath, Bytes());
    }
    public void Dispose() => Store.Dispose();
}
