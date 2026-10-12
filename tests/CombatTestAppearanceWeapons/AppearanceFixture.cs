using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;

internal sealed class AppearanceClock : TimeProvider
{
    private DateTimeOffset now = new(2026, 10, 10, 8, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => now;
    internal void Advance(int milliseconds = 1000) => now = now.AddMilliseconds(milliseconds);
}
internal sealed class AppearanceFixture : IDisposable
{
    internal BusinessStore Store { get; }
    internal CombatTestService Service { get; }
    internal AppearanceClock Clock { get; } = new();
    internal bool Authenticated = true, Contact = true;
    internal CombatTestCaller Caller { get; } = new(1, 1, "testowner", 1);
    internal string File { get; }
    internal CombatTestCombatRules Rules { get; }
    private static int sequence = 100;
    internal AppearanceFixture(string path, bool create = true, CombatTestCombatRules? rules = null)
    {
        Rules = rules ?? CombatTestCombatRules.Load(null);
        if (!create) Clock.Advance(100000);
        Store = QaEnvironment.OpenStore(path, true, Rules); File = Path.Combine(path, "business-world.json");
        Service = new(Store, true, (_, _) => Authenticated ? null : "revoked", _ => Contact ? null : "combat_test_npc_out_of_range", () => true, Clock);
        QaEnvironment.HookService(Service, Rules, Clock);
        if (!create) return;
        var credential = PasswordCredentials.Create("NEW local appearance test fixture password");
        Store.State.Accounts.Add("testowner", new() { Username = "testowner", Salt = credential.Salt, PasswordHash = credential.Hash }); Store.Save();
        string nonce = AdventureInitialPolicy.Digest("creation");
        Store.CreateAdventurePlayer("testowner", AdventureInitialPolicy.CreationKey("testowner", nonce), nonce,
            AdventureInitialPolicy.RequestDigest("测试角色", 1011, "male"), "测试角色", 1011, "male", Clock.GetUtcNow(), (_, _) => () => { });
    }
    internal CombatTestActionRequest Request(string action)
    {
        var view = Service.View(Caller) ?? throw new InvalidOperationException("appearance_owner_view_unavailable");
        int nonce = sequence++;
        return new() { RequestId = nonce.ToString(), OperationId = nonce.ToString("x32"), Action = action, Generation = 1,
            ExpectedActorRevision = view.ActorRevision, ExpectedPlayerRevision = view.PlayerRevision, ExpectedTestRevision = view.Revision,
            MenuToken = view.MenuToken, TargetMap = action == "travel-out" ? 105 : action == "travel-return" ? 100 : 0 };
    }
    public void Dispose() => Store.Dispose();
}
