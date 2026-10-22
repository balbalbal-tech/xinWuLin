using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.StarterStory;

internal static class Inputs
{
    internal static string SourceRoot = "", OutputRoot = "";
    internal static AdventureNavigation Navigation = null!;
    internal static void Initialize(string sourceRoot, string outputRoot, bool baseline)
    {
        // Parent must separately bind the build to this exact isolated source tree.
        SourceRoot = Path.GetFullPath(sourceRoot); OutputRoot = Path.GetFullPath(outputRoot);
        RequireNoLinks(sourceRoot); RequireNoLinks(outputRoot);
        if (Directory.Exists(OutputRoot) || File.Exists(OutputRoot)) throw new InvalidDataException("fresh_output_required");
        string service = Path.Combine(SourceRoot, "server-business/Online/StarterStory/StarterStoryService.cs");
        string expected = baseline ? "b7e8840d5bc19b0dcc448d528bc78edfe9be9b73502e859f94d7d941bb0fe8db" :
            "c82f94184887e56b9b41fbe7d80167a1a0bd970683538f1626f9c361b6a5657b";
        if (Digest(File.ReadAllBytes(service)) != expected)
            throw new InvalidDataException("reviewed_candidate_source_required");
        Navigation = AdventureNavigation.Load(Path.Combine(SourceRoot, "server-business/Online", AdventureNavigation.ResourceRelativePath));
        Directory.CreateDirectory(OutputRoot);
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }
    internal static string Digest(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    internal static void RequireNoLinks(string path)
    {
        // Check the lexical path before normalization, including link/../ segments.
        string current = Path.IsPathRooted(path) ? Path.GetPathRoot(path)! : Directory.GetCurrentDirectory();
        foreach (string part in path.Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries))
        {
            current = Path.Combine(current, part);
            var info = new FileInfo(current);
            if (info.LinkTarget is not null || new DirectoryInfo(current).LinkTarget is not null)
                throw new InvalidDataException("test_input_output_link_forbidden");
        }
    }
    internal static void WriteNew(string path, byte[] bytes)
    {
        RequireNoLinks(path);
        using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        stream.Write(bytes);
    }
    internal static StarterStoryCatalog Catalog(string name, string acceptReserve, string finishReserve,
        string? acceptActions = null, string? finishActions = null, bool secondItem = false, int taskId = 261, string? acceptConditions = null, string? finishConditions = null)
    {
        string originalRoot = Path.Combine(SourceRoot, "server-business/Online/StarterStory/Resources");
        string root = Path.Combine(OutputRoot, "configuration-" + name);
        if (Directory.Exists(root)) throw new InvalidDataException("fresh_configuration_required");
        var files = Directory.GetFiles(originalRoot, "*", SearchOption.AllDirectories);
        foreach (string file in files) RequireNoLinks(file);
        Directory.CreateDirectory(root);
        foreach (string file in files)
        {
            string destination = Path.Combine(root, Path.GetRelativePath(originalRoot, file));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            WriteNew(destination, File.ReadAllBytes(file));
        }
        string[] Row(string table, int id, int column) => Encoding.GetEncoding(936)
            .GetString(File.ReadAllBytes(Path.Combine(root, "original/settings/gtask", table)))
            .Split('\n').Select(x => x.TrimEnd('\r').Split('\t'))
            .Single(x => x.Length > column && x[column] == id.ToString(System.Globalization.CultureInfo.InvariantCulture));
        string[] main = Row("gtask_main.txt", taskId, 1);
        main[9] = acceptReserve; main[10] = finishReserve;
        if (acceptConditions is not null) main[5] = acceptConditions;
        if (finishConditions is not null) main[6] = finishConditions;
        if (acceptActions is not null) main[7] = acceptActions;
        if (finishActions is not null) main[8] = finishActions;
        var tables = new Dictionary<string, string[][]> { ["main"] = [main] };
        if (secondItem)
        {
            string[] item = Row("gtask_prize.txt", 244, 0); item[0] = "1900001";
            tables["prize"] = [item];
        }
        WriteNew(Path.Combine(root, "task-content-overrides.json"), JsonSerializer.SerializeToUtf8Bytes(new
        {
            schemaVersion = 1, classification = "NEW-reconstruction-content-not-original-GS", tables
        }));
        return StarterStoryCatalog.Load(root);
    }
}

internal sealed class Fixture : IDisposable
{
    internal BusinessStore Store { get; }
    internal StarterStoryService Service { get; }
    internal StarterStoryCaller Caller { get; } = new(1, 1, "reserveqa", 1);
    internal StoredAdventurePlayer Player => Store.State.AdventurePlayers[1];
    internal string SaveRoot { get; }
    internal string SaveFile => Path.Combine(SaveRoot, "business-world.json");
    internal int Commits, CommitAttempts, Writes, ExperienceCalls, Authorizations;
    internal bool Authenticated = true, Saved = true, FailBeforeReplace;
    internal Action<int>? BeforeAuthorize;
    internal Fixture(string name, StarterStoryCatalog catalog)
    {
        SaveRoot = Path.Combine(Inputs.OutputRoot, "save-" + name);
        if (Directory.Exists(SaveRoot)) throw new InvalidDataException("fresh_fixture_required");
        Store = new(SaveRoot);
        // Synthetic, unusable authentication material for a private fixture only.
        // No login endpoint or authentication equivalence is exercised by this test.
        Store.State.Accounts.Add("reserveqa", new() { Username = "reserveqa",
            Salt = Convert.ToBase64String(new byte[16]), PasswordHash = Convert.ToBase64String(new byte[32]) });
        Store.Save();
        string nonce = AdventureInitialPolicy.Digest("ordinary-reserve-private-fixture");
        Store.CreateAdventurePlayer("reserveqa", AdventureInitialPolicy.CreationKey("reserveqa", nonce), nonce,
            AdventureInitialPolicy.RequestDigest("预留测试", 1011, "male"), "预留测试", 1011, "male",
            new DateTimeOffset(2026, 10, 22, 0, 0, 0, TimeSpan.Zero), (_, _) => () => { });
        Service = new(Store.State, catalog, Inputs.Navigation,
            c => { Authorizations++; BeforeAuthorize?.Invoke(Authorizations); return Authenticated && c == Caller ? null : "fixture_owner_revoked"; },
            (proposal, publish) => { CommitAttempts++; Store.CommitStarterStory(proposal, publish); Commits++; }, () => Saved,
            (prior, amount) => { ExperienceCalls++; return StarterStoryPolicy.AwardExperience(prior, amount); });
        MoveTo("yesou");
        Store.BeforeReplace = () => { Writes++; if (FailBeforeReplace) throw new IOException("fixture_expected_before_replace_failure"); };
    }
    internal void PersistFixture()
    {
        BusinessStore.Validate(Store.State); StarterStoryService.Validate(Store.State); Store.Save();
    }
    internal void MoveTo(string npc)
    {
        var point = AdventureNavigation.Npcs.Single(n => n.Key == npc).Position;
        if (!AdventureNavigation.TryQuantize(point.X, point.Z, out var position) || !Inputs.Navigation.Contains(position))
            throw new InvalidDataException("actual_navigation_contact_fixture_invalid");
        Player.Position = position; var actor = Store.State.Gameplay.Actors[1];
        actor.Map = position.Map; actor.X = position.ScriptX; actor.Y = position.ScriptY;
        PersistFixture();
        if (!Service.CanContact(position, npc)) throw new InvalidDataException("actual_navigation_contact_unreachable");
    }
    internal void Capacity(int freeCells, int remainingWeight, long? nextId = null)
    {
        if (freeCells is < 0 or > 64 || remainingWeight is < 0 or > 1000 || (freeCells == 64 && remainingWeight != 1000))
            throw new ArgumentOutOfRangeException(nameof(freeCells));
        if (Player.Inventory.Items.Values.Any(i => i.SourceCatalogSha256 == StarterStoryCatalog.SourceSha256))
            throw new InvalidOperationException("fixture_cannot_discard_actual_grants");
        var inventory = Player.Inventory;
        inventory.Items.Clear(); inventory.Equipment.Clear(); inventory.BagSlots = Enumerable.Repeat(0L, 64).ToList();
        for (int n = 0; n < 64 - freeCells; n++)
        {
            long id = n + 1;
            inventory.Items.Add(id, new() { InstanceId = id, Generation = 1, Genre = 999999, Detail = 999999,
                Particular = 999999, Name = "NEW capacity sentinel", Quantity = 1, Weight = n == 0 ? 1000 - remainingWeight : 0,
                RequiredLevel = 1, EquipmentSlot = 0, SourceCatalogSha256 = new string('e', 64) });
            inventory.BagSlots[n] = id;
        }
        inventory.NextInstanceId = nextId ?? Math.Max(1, 65 - freeCells);
        PersistFixture();
    }
    internal StarterStoryReply Accept(int id = 261, string npc = "yesou", long? revision = null) =>
        Service.Accept(Caller, npc, id, revision ?? Player.Revision);
    internal StarterStoryReply Finish(int id = 261, string npc = "yesou", long? revision = null) =>
        Service.Finish(Caller, npc, id, revision ?? Player.Revision);
    internal string Snapshot() => JsonSerializer.Serialize(Store.State, BusinessStore.Json);
    internal string Disk() => Inputs.Digest(File.ReadAllBytes(SaveFile));
    public void Dispose() => Store.Dispose();
}
