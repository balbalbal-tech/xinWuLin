using System.Text.Json;
using Jianxia2.Client.Business;
using Store = Jianxia2.Client.Business.MobileRootSkillHotbarPreferences;

int checks = 0;
void Check(bool value, string name)
{
    if (!value) throw new Exception(name);
    checks++;
}
Store.Scope Scope(string account = "local_test_account", uint character = 7, int generation = 1,
    int port = 19025, string profile = "mobile-decompressed-bootstrap-v1",
    string policy = "new-blade-root-endurance1440-v1", string endpoint = "127.0.0.1") =>
    Store.Scope.Create(endpoint, port, profile, policy, account, character, generation)
    ?? throw new Exception("Test scope invalid");

string root = Path.Combine(Path.GetTempPath(), "new-hotbar-preferences-" + Guid.NewGuid().ToString("N"));
try
{
    var scope = Scope();
    var store = new Store(Path.Combine(root, "preferences"));
    Check(store.Read(scope, out var absent) == Store.ReadResult.Missing && absent is null, "first run is empty");
    Check(!Directory.Exists(Path.Combine(root, "preferences")), "read never creates or writes preferences");
    int[] catalog = [1038, 11027, 11036, 11037, 11040, 11046];
    var bar = new MobileRootSkillHotbar();
    for (int i = 0; i < 6; i++)
        Check(bar.SelectSlot(i) && bar.Bind(catalog[i], true, catalog), "explicit six-slot bind " + i);
    Check(store.Write(scope, bar.Snapshot()), "save six explicit choices");
    string path = store.PathFor(scope);
    string payload = File.ReadAllText(path);
    Check(!payload.Contains("local_test_account") && !payload.Contains("127.0.0.1") &&
        !payload.Contains("password", StringComparison.OrdinalIgnoreCase) &&
        !payload.Contains("token", StringComparison.OrdinalIgnoreCase), "only opaque scope and slot data on disk");
    using (var document = JsonDocument.Parse(payload))
        Check(document.RootElement.EnumerateObject().Select(p => p.Name).Order().SequenceEqual(
            new[] { "ScopeKey", "Slots", "Version" }.Order()), "exact non-authoritative preference fields");
    Check(Path.GetFileName(path) == scope.Key + ".json" && scope.Key.Length == 64 &&
        scope.Key.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f'), "opaque safe file name");
    Check(store.Read(scope, out var saved) == Store.ReadResult.Loaded && saved!.SequenceEqual(catalog), "round trip");
    saved![0] = 0;
    Check(store.Read(scope, out saved) == Store.ReadResult.Loaded && saved![0] == catalog[0], "reads are independent");

    // Simulate the UI's lifecycle reset, then a fresh confirmed catalog. This is
    // focused pure C# testing, not a claim of a graphical or real-socket reconnect.
    bar.Reset();
    Check(!bar.Restore(saved, false, catalog) && bar.Snapshot().All(id => id == 0),
        "unknown catalog cannot restore pending preferences");
    Check(bar.Restore(saved, true, catalog) && bar.Snapshot().SequenceEqual(catalog) && bar.EditingSlot == 0,
        "fresh confirmed role restores six choices, not editing or input state");
    var restarted = new Store(Path.Combine(root, "preferences"));
    var restartedBar = new MobileRootSkillHotbar();
    Check(restarted.Read(Scope(), out var restartedSaved) == Store.ReadResult.Loaded &&
        restartedBar.Restore(restartedSaved, true, catalog) && restartedBar.Snapshot().SequenceEqual(catalog),
        "new store and bar instances restore local restart");
    foreach (var other in new[]
    {
        Scope(account: "other_account"), Scope(character: 8), Scope(generation: 2), Scope(port: 19026),
        Scope(profile: "legacy"), Scope(policy: "new-blade-root-field-v1"), Scope(endpoint: "localhost")
    })
    {
        Check(other.Key != scope.Key, "identity dimension changes owner key");
        Check(store.Read(other, out var unrelated) == Store.ReadResult.Missing && unrelated is null,
            "other identity never restores this role");
    }
    Check(Scope(account: "ab", profile: "c").Key != Scope(account: "a", profile: "bc").Key,
        "scope components cannot collide through concatenation");
    Check(Store.Scope.Create("127.0.0.1", 0, "p", "q", "a", 1, 1) is null &&
        Store.Scope.Create("127.0.0.1", 9001, "p", "q", "", 1, 1) is null &&
        Store.Scope.Create("127.0.0.1", 9001, "p", "q", "a", 0, 1) is null &&
        Store.Scope.Create("127.0.0.1", 9001, "p", "q", "a", 1, 0) is null &&
        Store.Scope.Create("127.0.0.1", 9001, "p", "q", "a\nb", 1, 1) is null,
        "incomplete or unsafe identity fails closed");

    int captured = restartedBar[0];
    int[] reducedCatalog = catalog.Skip(1).ToArray();
    Check(restartedBar.Restore(restartedSaved, true, reducedCatalog) && restartedBar[0] == 0 &&
        restartedBar[1] == catalog[1], "confirmed catalog retires missing IDs only");
    Check(captured == catalog[0], "restoring cannot mutate an already captured next-cast value");
    restartedBar.Reconcile(false, []);
    Check(restartedBar[1] == catalog[1], "unknown read does not revoke existing binding");
    Check(store.Write(scope, restartedBar.Snapshot()) && restarted.Read(scope, out var reduced) == Store.ReadResult.Loaded &&
        reduced![0] == 0, "sanitized catalog choice persists without fallback skill");
    int[] before = restartedBar.Snapshot();
    Check(!restartedBar.Restore([1038], true, catalog) &&
        !restartedBar.Restore([1038, 0, 0, -1, 0, 0], true, catalog) &&
        !restartedBar.Restore(null, true, catalog) && restartedBar.Snapshot().SequenceEqual(before),
        "invalid restoration never partially mutates bar");
    Check(restartedBar.Restore([1038, 1038, 0, int.MaxValue, 0, 0], true, catalog) &&
        restartedBar[0] == restartedBar[1] && restartedBar[2] == 0 && restartedBar[3] == 0,
        "explicit duplicate and empty slots survive, unknown IDs never become usable");

    string stable = File.ReadAllText(path);
    Check(!store.Write(scope, [1038]) && !store.Write(scope, [0, 0, 0, 0, -1, 0]) &&
        !store.Write(scope, null) && File.ReadAllText(path) == stable, "rejected write preserves prior bytes");
    Check(store.Write(scope, catalog) && store.Write(scope, [0, 0, 0, 0, 0, 0]) &&
        store.Read(scope, out var empty) == Store.ReadResult.Loaded && empty!.All(id => id == 0),
        "atomic replacement supports deliberate empty bindings");
    Check(!Directory.EnumerateFiles(Path.GetDirectoryName(path)!, "*.tmp").Any(), "successful writes leave no temporary files");

    string ValidJson(string slots, int version = 1, string? key = null) =>
        JsonSerializer.Serialize(new { Version = version, ScopeKey = key ?? scope.Key })[..^1] + ",\"Slots\":" + slots + "}";
    foreach (string corrupt in new[]
    {
        "{", "null", "{}", ValidJson("[1,2,3]"), ValidJson("[0,0,0,0,0,0]", 2),
        ValidJson("[0,0,0,0,0,0]", key: Scope(character: 8).Key), ValidJson("null"),
        ValidJson("[0,0,0,0,-1,0]"), ValidJson("[0,0,0,0,2147483648,0]"),
        ValidJson("[0,0,0,0,0,0]")[..^1] + ",\"Unexpected\":true}",
        new string('x', Store.MaximumFileBytes + 1), ""
    })
    {
        File.WriteAllText(path, corrupt);
        Check(store.Read(scope, out var malformed) == Store.ReadResult.Invalid && malformed is null,
            "malformed or foreign preferences ignored");
    }
    Check(store.Write(scope, catalog) && store.Read(scope, out var repaired) == Store.ReadResult.Loaded &&
        repaired!.SequenceEqual(catalog), "explicit fresh bind repairs corrupt preferences");
    string blocked = Path.Combine(root, "not-a-directory");
    File.WriteAllText(blocked, "reserved test file");
    var unavailable = new Store(blocked);
    Check(!unavailable.Write(scope, catalog) && File.ReadAllText(blocked) == "reserved test file",
        "storage failure does not alter unrelated files or throw");
    Check(unavailable.Read(scope, out var failed) is Store.ReadResult.Missing or Store.ReadResult.Unavailable &&
        failed is null, "unavailable storage read fails safely");
    var replacementBlocked = Scope(character: 99);
    Directory.CreateDirectory(store.PathFor(replacementBlocked));
    Check(!store.Write(replacementBlocked, catalog) && Directory.Exists(store.PathFor(replacementBlocked)),
        "failed final replacement leaves destination untouched");
    Check(!Directory.EnumerateFiles(Path.GetDirectoryName(path)!, "*.tmp").Any(),
        "failed final replacement cleans only its private temporary file");
    var interrupted = Scope(character: 100);
    File.WriteAllText(Path.Combine(Path.GetDirectoryName(path)!, interrupted.Key + ".interrupted.tmp"), "{");
    Check(store.Read(interrupted, out var incomplete) == Store.ReadResult.Missing && incomplete is null,
        "an interrupted temporary file never becomes a layout");
    Console.WriteLine($"PASS {checks} NEW hotbar persistence checks");
}
finally
{
    if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
}
