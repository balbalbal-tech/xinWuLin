using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;
// Existing b761 actual BusinessStore/CombatTestService fixture pattern; no mock production types.
internal sealed class TestClock : TimeProvider
{
    private DateTimeOffset now = new(2026, 10, 10, 8, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => now;
    public override long GetTimestamp() => now.ToUnixTimeMilliseconds();
    public override long TimestampFrequency => 1000;
    internal void Advance(int milliseconds = 1000) => now = now.AddMilliseconds(milliseconds);
}
internal sealed class Fixture : IDisposable
{
    internal BusinessStore Store { get; }
    internal CombatTestService Service { get; }
    internal TestClock Clock { get; } = new();
    internal bool Authenticated = true, Contact = true, RoleAllowed = true;
    internal long AuthorizedUntilUnixMs = long.MaxValue;
    internal CombatTestCaller Caller { get; } = new(1, 1, "testowner", 1);
    internal string File { get; }
    internal CombatTestCombatRules Rules { get; }
    internal Fixture(string path, bool enabled, Jianxia2.BusinessHost.CombatTest.CombatTestCombatRules? rules = null)
    {
        Rules = rules ?? CombatTestCombatRules.Load(null);
        Store = QaEnvironment.OpenStore(path, enabled, Rules); File = Path.Combine(path, "business-world.json");
        Service = new(Store, enabled, (_, mutation) => !Authenticated || Clock.GetUtcNow().ToUnixTimeMilliseconds() >= AuthorizedUntilUnixMs ? "revoked" : mutation && !RoleAllowed ? "test_role_denied" : null, _ => Contact ? null : "combat_test_npc_out_of_range", () => true, Clock);
        QaEnvironment.HookService(Service, Rules, Clock);
        var credential = PasswordCredentials.Create("NEW local test fixture password");
        Store.State.Accounts.Add("testowner", new() { Username = "testowner", Salt = credential.Salt, PasswordHash = credential.Hash }); Store.Save();
        string nonce = AdventureInitialPolicy.Digest("creation");
        Store.CreateAdventurePlayer("testowner", AdventureInitialPolicy.CreationKey("testowner", nonce), nonce,
            AdventureInitialPolicy.RequestDigest("测试角色", 1011, "male"), "测试角色", 1011, "male", Clock.GetUtcNow(), (_, _) => () => { });
    }
    internal CombatTestActionRequest Request(string action, int nonce)
    {
        var view = Service.View(Caller)!;
        return new() { RequestId = nonce.ToString(), OperationId = nonce.ToString("x32"), Action = action, Generation = 1,
            ExpectedActorRevision = view.ActorRevision, ExpectedPlayerRevision = view.PlayerRevision, ExpectedTestRevision = view.Revision, MenuToken = view.MenuToken };
    }
    public void Dispose() => Store.Dispose();
}
