using Jianxia2.BusinessHost;
using Jianxia2.Shared;

// Uses the existing real TCP framing/authentication helper, but enables ALL
// cumulative services together in one host/store. Hooks run under the actual
// server gate via Ping; neither callbacks nor scheduler ticks are called here.
internal sealed class CumulativeHostFixture : IAsyncDisposable
{
    private static readonly long TestEpochMs = new DateTimeOffset(2026, 10, 7, 0, 0, 0, TimeSpan.Zero).ToUnixTimeMilliseconds();
    internal ActiveHostClock Clock { get; } = new();
    internal BusinessServer Host { get; }
    internal string StoreFile { get; }
    internal int FailedWrites;
    internal bool ExpectShutdownFailure;
    private int ticks;

    internal CumulativeHostFixture(string root, string maps, string save, long initialMs = 0)
    {
        // Ordinary source2024 requires an actual UTC second >1. Keep a fixed
        // test epoch while all scenario deadlines remain relative milliseconds.
        Clock.Advance(TimeSpan.FromMilliseconds(TestEpochMs + initialMs));
        StoreFile = Path.Combine(save, "business-world.json");
        string Resource(string service) => Path.Combine(root, "server-business/Online", service, "Resources");
        Host = new(new(Path.Combine(root, "server-business/ModernLua/data/npc-learning"), save, maps, 0,
            AdventureNavigationPath: Path.Combine(Resource("Adventure"), "quanzhou-navigation.json.gz"),
            StarterStoryRoot: Resource("StarterStory"), StarterStoryEnabled: true,
            CityTourRoot: Resource("CityTour"), StarterTrainingRoot: Resource("StarterTraining"),
            StarterTownRoot: Resource("StarterTown"), StarterTownTeacherGuardPolicy: "new-local-teacher-anti-enthrallment0-v1",
            OrdinaryGrowthRoot: Path.Combine(root, "server-business/ModernLua/data/player-growth"),
            OrdinaryGrowthExperienceRoot: Path.Combine(root, "server-business/Online/WantedCombat/ExperienceSources"),
            ActiveSkillQaEnabled: true, ActiveSkillQaInitialSeed: 1, OrdinaryCraftingRoot: Resource("OrdinaryCrafting"), NoviceHuntingRoot: Resource("NoviceHunting")), Clock);
    }
    internal async Task Gate(ActiveHostWire wire, Action action)
    {
        string id = Guid.NewGuid().ToString("N");
        System.Runtime.ExceptionServices.ExceptionDispatchInfo? error = null;
        Host.BeforeHandle = packet =>
        {
            if (packet.Opcode != Op.Ping || packet.Json<EmptyRequest>().RequestId != id) return;
            Host.BeforeHandle = null;
            try { action(); }
            catch (Exception exception) { error = System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(exception); }
        };
        await wire.Call(Op.Ping, new EmptyRequest { RequestId = id });
        error?.Throw();
    }
    internal Task Fault(ActiveHostWire wire, bool enabled) => Gate(wire, () =>
    {
        FailedWrites = 0;
        Host.Store.BeforeReplace = enabled ? () =>
        {
            Interlocked.Increment(ref FailedWrites);
            throw new IOException("cumulative_test_controlled_save_failure");
        } : null;
    });
    internal async Task Ticks(ActiveHostWire wire, int count = 2)
    {
        await Gate(wire, () => { ticks = 0; Host.BeforeLifecycleTick = () => Interlocked.Increment(ref ticks); });
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        while (Volatile.Read(ref ticks) < count) await Task.Delay(20, timeout.Token);
        await wire.Call(Op.Ping, new EmptyRequest());
    }
    internal Task Advance(ActiveHostWire wire, long atMs) => Gate(wire, () =>
    {
        long now = Clock.GetUtcNow().ToUnixTimeMilliseconds();
        long target = checked(TestEpochMs + atMs);
        if (target < now) throw new InvalidOperationException("test_clock_must_not_rewind");
        Clock.Advance(TimeSpan.FromMilliseconds(target - now));
    });
    internal async Task<ActiveHostWire> Authenticate(AuthRequest credentials, bool register)
    {
        var wire = await ActiveHostWire.Connect(Host.Port);
        var auth = (await wire.Call(register ? Op.AuthRegister : Op.AuthLogin, credentials)).Json<AuthResult>();
        if (!auth.Success || register && auth.Characters.Count != 0)
            throw new InvalidOperationException("cumulative_real_authentication_failed");
        return wire;
    }
    public async ValueTask DisposeAsync()
    {
        // Dispose still closes the actual host and releases its file lock. Fault
        // cleanup is normally dispatched through Gate in each scenario's finally.
        try { await Host.DisposeAsync(); }
        catch (IOException e) when (ExpectShutdownFailure && e.Message == "shutdown_snapshot_failed") { }
    }
}
