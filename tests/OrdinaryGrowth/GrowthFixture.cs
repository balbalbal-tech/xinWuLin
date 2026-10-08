using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

internal sealed class GrowthClock : TimeProvider
{
    internal DateTimeOffset Now = new(2026, 10, 7, 0, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => Now;
    internal void Advance(int milliseconds) => Now = Now.AddMilliseconds(milliseconds);
}
// Explicit domain/fault fixture, NEVER evidence of earned normal story progress.
internal sealed class GrowthFixture : IDisposable
{
    internal BusinessStore Store { get; }
    internal OrdinaryGrowthService Service { get; }
    internal GrowthClock Clock { get; }
    internal StoredAdventurePlayer Player => Store.State.AdventurePlayers[1];
    internal LearningActor Actor => Store.State.Gameplay.Actors[1];
    internal string FilePath { get; }
    internal string? Denied;
    internal bool Saved = true, SkipPublish;
    internal long Owner = 100;
    internal Action? OnAuthorize;
    internal Action<OnlineState>? BeforeCommit;
    internal OrdinaryGrowthCaller Caller => new(1, 1, "growthtest", Owner);
    internal GrowthFixture(string root, string directory, long fixtureExperience = 0, string gender = "male", GrowthClock? clock = null)
    {
        Clock = clock ?? new(); Store = new(directory); FilePath = Path.Combine(directory, "business-world.json");
        if (Store.State.Characters.Count == 0)
        {
            var credentials = PasswordCredentials.Create(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)));
            Store.State.Accounts.Add("growthtest", new() { Username = "growthtest", Salt = credentials.Salt, PasswordHash = credentials.Hash });
            uint appearance = gender == "female" ? AdventureInitialPolicy.FemaleAppearanceId : AdventureInitialPolicy.AppearanceId;
            var p = AdventureInitialPolicy.NewPlayer(1, Clock.Now, appearance, gender); p.Experience = fixtureExperience;
            Store.State.Characters.Add(1, new(1, "growthtest", "升级边界测试", AdventureInitialPolicy.ProvenanceKind, AdventureInitialPolicy.ProvenanceFor(gender), []));
            Store.State.Gameplay.Actors.Add(1, new() { Id = 1, Generation = 1, Level = 1, Potential = 0, Map = 100,
                X = p.Position.ScriptX, Y = p.Position.ScriptY, Economy = new() { Cash = 850, ForgetTask1941 = 0, Skill3Recipes = [] },
                Travel = new() { FightState = 0, InteractionDomain = "owned-npc-only" } });
            Store.State.AdventurePlayers.Add(1, p); Store.State.NextCharacterId = 2;
            string nonce = AdventureInitialPolicy.Digest("ordinary-growth-domain-fixture");
            Store.State.AdventureCreations.Add(AdventureInitialPolicy.CreationKey("growthtest", nonce), new() { Account = "growthtest", NonceSha256 = nonce,
                RequestSha256 = AdventureInitialPolicy.RequestDigest("升级边界测试", appearance, gender), CharacterId = 1, CharacterGeneration = 1,
                Name = "升级边界测试", AppearanceId = appearance, Gender = gender, PolicyId = p.PolicyId, PolicySha256 = p.PolicySha256, CreatedUtc = Clock.Now });
            Store.Save();
        }
        Service = new(Store.State, Path.Combine(root, "server-business/ModernLua/data/player-growth"),
            Path.Combine(root, "server-business/Online/WantedCombat/ExperienceSources"), (caller, mutation) =>
            {
                if (caller.OwnerToken != Owner) return "ordinary_growth_owner_replaced";
                if (mutation) { OnAuthorize?.Invoke(); return Denied; } return null;
            }, () => Saved, (next, publish) => { BeforeCommit?.Invoke(next); Store.CommitStarterStory(next, () => { if (!SkipPublish) publish(); }); }, Clock);
        Store.HasUnpublishedDurableSnapshot = () => Service.Faulted;
    }
    internal OrdinaryGrowthRequest Intent(string? id = null) => new() { RequestId = id ?? Guid.NewGuid().ToString("N"), Generation = 1,
        ExpectedActorRevision = Actor.Revision, ExpectedPlayerRevision = Player.Revision };
    internal OrdinaryGrowthResult Upgrade() => Service.Upgrade(Caller, Intent());
    internal OrdinaryGrowthResult Fire() { Clock.Advance(1000); return Service.Tick(Caller); }
    internal byte[] Bytes() => JsonSerializer.SerializeToUtf8Bytes(Store.State, BusinessStore.Json);
    public void Dispose() => Store.Dispose();
}
