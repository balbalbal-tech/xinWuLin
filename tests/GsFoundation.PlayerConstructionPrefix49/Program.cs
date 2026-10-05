using System.Buffers.Binary;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.GS;
using Recovered.GS.Configuration;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.VfsPackOpen;
using Jianxia2.Server.GS.MomentumGeneral;
using Jianxia2.Server.GS.PlayerMomentum;
using Jianxia2.Server.GS.PlayerConstructionPrefix;
using P = Jianxia2.Server.GS.PlayerConstructionPrefix.New_PlayerConstructionPrefix;
using Point = Jianxia2.Server.GS.PlayerConstructionPrefix.New_PlayerPrefixTestPoint;
using Kind = Jianxia2.Server.GS.PlayerConstructionPrefix.New_PlayerPrefixByteKind;
using A = Jianxia2.Server.GS.Actors.Recovered_PlayerChild910d0;
using B = Jianxia2.Server.GS.Actors.Recovered_PlayerChild91130;
using D = Jianxia2.Server.GS.Actors.Recovered_PlayerChild91158<Jianxia2.Server.GS.PlayerConstructionPrefix.New_PlayerConstructionPrefix>;

internal static class Program
{
    static int assertions, groups, constructionBoundaries, releaseBoundaries, leafCleanupBoundaries, guardCases, combinedCases, sharedFailureCases;
    static string group = "arguments";
    static readonly int[] Counts = [33, 34, 37, 40, 43, 46, 49];
    static readonly int[] Stops = [0x4d9290, 0x4d92a2, 0x4d92d8, 0x4d930e, 0x4d9344, 0x4d937a, 0x4d93c0];
    static readonly New_PlayerPrefixStage[] Stages = [New_PlayerPrefixStage.PendingMemberAt4d9290, New_PlayerPrefixStage.PendingMemberAt4d92a2, New_PlayerPrefixStage.PendingMemberAt4d92d8, New_PlayerPrefixStage.PendingMemberAt4d930e, New_PlayerPrefixStage.PendingMemberAt4d9344, New_PlayerPrefixStage.PendingMemberAt4d937a, New_PlayerPrefixStage.PendingMemberAt4d93c0];
    // Independent literal first46 accepted rows and three accepted leaf call witnesses.
    static readonly New_PlayerPrefixCall[] Calls =
    [
        new(0, 0x4d9026, 0x4f3376, 0x0, 112),
        new(1, 0x4d9048, 0x4f3ebe, 0x70, 48),
        new(2, 0x4d905a, 0x63016c, 0xc0, 108),
        new(3, 0x4d906c, 0x828760, 0x1a0, 188),
        new(4, 0x4d9086, 0xadd244, 0x268, 16),
        new(5, 0x4d9098, 0x4f4032, 0x2e0, 24),
        new(6, 0x4d90aa, 0x44af68, 0x350, 0),
        new(7, 0x4d90bc, 0x4f2ce2, 0x35c, 32),
        new(8, 0x4d90ce, 0x761718, 0x3a8, 19788),
        new(9, 0x4d90e0, 0x4f3438, 0x50f8, 72),
        new(10, 0x4d90f2, 0x54180c, 0x5148, 120),
        new(11, 0x4d9104, 0x80133c, 0x51c8, 256),
        new(12, 0x4d9116, 0x868254, 0x52d8, 24),
        new(13, 0x4d9128, 0x5100ac, 0x5b20, 32),
        new(14, 0x4d913a, 0xa6396c, 0x5cd8, 20),
        new(15, 0x4d914c, 0x52f1e4, 0x5cf0, 445),
        new(16, 0x4d915e, 0xdb8ddc, 0x5eb0, 76),
        new(17, 0x4d9170, 0x4ffd78, 0x5f00, 32),
        new(18, 0x4d9182, 0x4f247e, 0x5f28, 28),
        new(19, 0x4d9194, 0x4f24a4, 0x5f48, 32),
        new(20, 0x4d91a6, 0x4b9cfa, 0x5f70, 48),
        new(21, 0x4d91b8, 0x4f3598, 0x5fa0, 32),
        new(22, 0x4d91ca, 0x517060, 0x5fd0, 76),
        new(23, 0x4d91dc, 0x4b9cfa, 0x6028, 48),
        new(24, 0x4d91ee, 0x4f283c, 0x6058, 1960),
        new(25, 0x4d9200, 0xaaa044, 0x6838, 0),
        new(26, 0x4d9212, 0x4f41c0, 0x68c8, 24),
        new(27, 0x4d9224, 0x7e6104, 0x68f8, 264208),
        new(28, 0x4d9236, 0x51eba8, 0x47120, 262168),
        new(29, 0x4d9248, 0xa8d350, 0x871a8, 52),
        new(30, 0x4d925a, 0x4e8970, 0x87220, 56),
        new(31, 0x4d926c, 0x4f4248, 0x87260, 48),
        new(32, 0x4d927e, 0x4f2db6, 0x872b0, 52),
        new(33, 0x4d9290, 0x4f42e0, 0x872e8, 48),
        new(34, 0x4d92a2, 0x4f2a98, 0x87328, 16),
        new(35, 0x4d92b4, 0xa2491c, 0x874f8, 92),
        new(36, 0x4d92c6, 0xa3cfa4, 0x87558, 72),
        new(37, 0x4d92d8, 0x4f367a, 0x875a8, 38436),
        new(38, 0x4d92ea, 0xa83328, 0x90be8, 668),
        new(39, 0x4d92fc, 0x4f2e1e, 0x90e88, 64),
        new(40, 0x4d930e, 0x92dba8, 0x90ec8, 244),
        new(41, 0x4d9320, 0x4f2b8a, 0x90fc8, 16),
        new(42, 0x4d9332, 0x93c30c, 0x91008, 56),
        new(43, 0x4d9344, 0x982888, 0x91048, 24),
        new(44, 0x4d9356, 0xab66de, 0x91060, 84),
        new(45, 0x4d9368, 0x79d8e4, 0x910b8, 8),
        new(46, 0x4d937a, 0xbcd1fc, 0x910d0, 92),
        new(47, 0x4d938c, 0x4f44a4, 0x91130, 24),
        new(48, 0x4d93a6, 0xb8b8ac, 0x91158, 13),
    ];
    static readonly Recovered_Player910d0Write[] WritesA = [new(0xbcd20c, 0, 8, 0), new(0xbcd217, 12, 4, 0), new(0xbcd222, 16, 8, 0), new(0xbcd22e, 8, 4, 0), new(0xbcd24a, 24, 68, 0)];
    static readonly Recovered_Player91130Write[] WritesB = [new(0x4fa220, 0, 8, 0), new(0x4fa22b, 8, 8, 0), new(0x4fa237, 16, 8, 0)];
    static readonly Recovered_Player91158Write[] WritesD = [new(0xb8b8c0, 0, 8, Recovered_Player91158ByteKind.OwnerReference, null), new(0xb8b8c7, 12, 1, Recovered_Player91158ByteKind.Scalar, 0), new(0xb8b8cf, 8, 4, Recovered_Player91158ByteKind.Scalar, 0)];
    static readonly Recovered_Player91130Read[] ReadsB = [new(0x4f44e0, 8, 8, Recovered_Player91130ReadKind.Null, 0), new(0x4f44e8, 0, 8, Recovered_Player91130ReadKind.Null, 0), new(0x4f6b1b, 16, 8, Recovered_Player91130ReadKind.Null, 0), new(0x4f6b26, 0, 8, Recovered_Player91130ReadKind.Null, 0), new(0x4f6b3d, 0, 8, Recovered_Player91130ReadKind.Null, 0)];

    static Exception Fail(string detail) => new("FAIL: " + group + ": " + detail);
    static void C(bool condition, string detail) { assertions++; if (!condition) throw Fail(detail); }
    static bool IsAssertion(Exception error) => error.Message.StartsWith("FAIL: ", StringComparison.Ordinal) || (error is AggregateException errors && errors.InnerExceptions.Any(IsAssertion)) || (error.InnerException is { } inner && IsAssertion(inner));
    static bool IsEnvironment(Exception error) => error is OutOfMemoryException or IOException or BadImageFormatException or TypeLoadException or ReflectionTypeLoadException or DllNotFoundException or AccessViolationException or StackOverflowException or TimeoutException or OperationCanceledException or System.ComponentModel.Win32Exception or System.Runtime.InteropServices.SEHException || (error is AggregateException errors && errors.InnerExceptions.Any(IsEnvironment)) || (error.InnerException is { } inner && IsEnvironment(inner));
    static T R<T>(Action action, string detail) where T : Exception
    {
        try { action(); }
        catch (Exception error) when (!IsAssertion(error) && !IsEnvironment(error) && error is T)
        { assertions++; return (T)error; }
        throw Fail(detail + " did not raise " + typeof(T).Name);
    }
    static Exception Exact(Action action, Exception marker, string detail)
    {
        try { action(); }
        catch (Exception error) when (ReferenceEquals(error, marker)) { assertions++; return error; }
        throw Fail(detail + " did not raise the intentional marker");
    }
    static Exception CleanupMarker(Action action, Exception marker, string detail)
    {
        try { action(); }
        catch (Exception error) when (ReferenceEquals(error, marker) || error is New_PlayerPrefixCleanupException keeper && ReferenceEquals(keeper.InnerException, marker))
        { assertions++; return error; }
        throw Fail(detail + " did not preserve the intentional leaf marker");
    }
    static void Run(string name, Action action) { group = name; action(); groups++; }
    static FieldInfo PrivateField(object owner, string name) => owner.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic) ?? throw Fail("missing actual-state field " + name);
    static object? Field(object owner, string name) => PrivateField(owner, name).GetValue(owner);
    static T Value<T>(object owner, string name) => (T)Field(owner, name)!;
    static void Set(object owner, string name, object? value) => PrivateField(owner, name).SetValue(owner, value);
    static string Backing(string name) => "<" + name + ">k__BackingField";
    static byte[] Sample() => Encoding.ASCII.GetBytes("[General]\nChangeWhenKillPlayerTimes=11,22\n[Specified_0]\nWorldID=1,2-3\n[Specified_1]\nWorldID=3,4\n");
    static New_ClosedGsVfs Vfs(byte[]? bytes) => New_ClosedGsVfs.New_Construct([], bytes is null ? [] : new[] { new New_LooseNamespaceFile(New_OwnedMomentumGeneralRule.OriginalPath.ToArray(), bytes, "49-prefix-fixture") });
    static string Hash(byte[] data) => Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
    static JsonDocument Fixture(string name, string hash)
    {
        var bytes = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "fixtures", name));
        C(Hash(bytes) == hash, "accepted fixture identity " + name);
        return JsonDocument.Parse(bytes);
    }
    static P Construct(int path, New_PlayerMomentumGlobals globals) => path switch
    {
        0 => P.New_ConstructPrefixAt4d9010(globals), 1 => P.New_Construct34CallPrefixAt4d9010(globals),
        2 => P.New_Construct37CallPrefixAt4d9010(globals), 3 => P.New_Construct40CallPrefixAt4d9010(globals),
        4 => P.New_Construct43CallPrefixAt4d9010(globals), 5 => P.New_Construct46CallPrefixAt4d9010(globals),
        6 => P.New_Construct49CallManagedCleanupPrefixAt4d9010(globals), _ => throw new ArgumentOutOfRangeException(nameof(path))
    };
    static P ConstructTest(int path, New_PlayerMomentumGlobals globals, Action<P, Point, int> hook) => path switch
    {
        0 => P.New_TestConstruct(globals, hook), 1 => P.New_TestConstruct34(globals, hook),
        2 => P.New_TestConstruct37(globals, hook), 3 => P.New_TestConstruct40(globals, hook),
        4 => P.New_TestConstruct43(globals, hook), 5 => P.New_TestConstruct46(globals, hook),
        6 => P.New_TestConstruct49(globals, hook), _ => throw new ArgumentOutOfRangeException(nameof(path))
    };
    static P Full(New_PlayerMomentumGlobals globals) => Construct(6, globals);
    static New_PlayerPrefixByte Scalar(byte value) => new(Kind.Scalar, value, null, null, null);
    static New_PlayerPrefixByte OwnerByte => new(Kind.OwnerReference, null, null, 0, null);
    static object[] Suffix(P owner) => Enumerable.Range(46, 3).Select(index => owner.HeldForTest(index)!).ToArray();
    static void Self(P owner, bool withSuffix)
    {
        C(ReferenceEquals(((Recovered_PlayerChild268<P>)owner.HeldForTest(4)!).OwnerAt08.Value, owner) && owner.BorrowView().Child268ReferencesThisOwner, "actual +268 references same root");
        if (withSuffix) C(ReferenceEquals(((D)owner.HeldForTest(48)!).CopyFields().OwnerAt00.Value, owner) && owner.BorrowView().Child91158ReferencesThisOwner, "actual +91158 and +268 reference the same root");
    }
    static void Diagnostic(P owner, bool selected)
    {
        var value = owner.ObserveManagedCleanup();
        C(value.Prefix == owner.Observe() && value.CleanupPolicy == "NEW managed component cleanup" && value.UsesNewManagedCleanup && value.Child910d0Selected == selected && value.Child910d0SourceCleanupEntry is null && value.Child910d0SourceCleanupBehavior == Recovered_Player910d0CleanupKnowledge.Unknown && !value.Child910d0SourceCleanupExecuted, "NEW policy diagnostic preserves unknown original cleanup in every root state");
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(value)); var e = json.RootElement;
        C(e.GetProperty("Child910d0SourceCleanupBehavior").GetString() == "Unknown" && e.GetProperty("Child910d0SourceCleanupEntry").ValueKind == JsonValueKind.Null && !e.GetProperty("Child910d0SourceCleanupExecuted").GetBoolean() && e.GetProperty("UsesNewManagedCleanup").GetBoolean(), "serialized diagnostic uses literal Unknown/null/false and explicit NEW policy");
    }
    static void Released(P owner, int count)
    {
        C(owner.Observe().Stage == New_PlayerPrefixStage.Disposed && owner.Observe().LiveHeldObjects == 0, "root drained all returned actual objects");
        var releases = owner.CopyExecutedReleases();
        C(releases.Select(x => x.Ordinal).SequenceEqual(Enumerable.Range(0, count).Reverse()) && releases.All(x => x.PlayerOffset == Calls[x.Ordinal].PlayerOffset), "one real successful release per returned call in reverse source order");
        C(releases.Where(x => x.Ordinal >= 46).All(x => x.Kind == New_PlayerPrefixReleaseKind.ExistingComponentDispose), "actual suffix dispatches existing IDisposable components");
        owner.Dispose(); C(owner.CopyExecutedReleases().SequenceEqual(releases), "repeat root disposal does not repeat releases"); Diagnostic(owner, Value<object?[]>(owner, "held").Length == 49);
    }
    static int Attempts(object child) => child switch { A a => a.ObserveLifetime().CleanupAttempts, B b => b.ObserveLifetime().CleanupAttempts, D d => d.ObserveLifetime().CleanupAttempts, _ => throw Fail("unexpected suffix type") };
    static void ReleasedLeaf(object child, int expectedAttempts = 1)
    {
        C(Attempts(child) == expectedAttempts, "actual leaf has expected cleanup attempt count");
        switch (child)
        {
            case A a:
                C(a.ObserveLifetime() == new New_Player910d0Lifetime(New_Player910d0Stage.Disposed, false, 5, expectedAttempts) && a.CopyConstructionWrites().SequenceEqual(WritesA), "910d0 completed provenance survives managed storage release");
                C(a.SourceCleanupEntry is null && a.CopyCleanupSummary() == new New_Player910d0Cleanup(Recovered_Player910d0CleanupKnowledge.Unknown, false, 92, 92, 1, false), "910d0 clear/drop is NEW and original cleanup remains Unknown");
                R<ObjectDisposedException>(() => a.ObserveRelativeByte(0), "released910d0 view"); break;
            case B b:
                C(b.ObserveLifetime() == new New_Player91130Lifetime(New_Player91130Stage.Disposed, false, 3, expectedAttempts) && b.CopyConstructionWrites().SequenceEqual(WritesB), "91130 actual header released with provenance retained");
                C(b.CopyLatestSourceCleanupReads().SequenceEqual(ReadsB) && b.CopyCleanupSummary() == new New_Player91130Cleanup(5, new(0x4f6e63, true), 0, true, New_Player91130Refusal.None, null, null, 3, 1, false), "91130 five fresh reads and null branch precede separate NEW drop");
                R<ObjectDisposedException>(() => b.ObserveRelativeByte(0), "released91130 view"); break;
            case D d:
                C(d.ObserveLifetime() == new New_Player91158Lifetime(New_Player91158Stage.Disposed, false, 3, expectedAttempts) && d.CopyConstructionWrites().SequenceEqual(WritesD), "91158 provenance survives exact borrowed-root release");
                C(d.CopyCleanupSummary() == new New_Player91158Cleanup(true, 0, 0, 0, 1, 1, 1, false), "91158 empty source cleanup has zero object effects before NEW reference drop");
                R<ObjectDisposedException>(() => d.ObserveRelativeByte(0), "released91158 view"); break;
            default: throw Fail("unexpected suffix type");
        }
        ((IDisposable)child).Dispose(); C(Attempts(child) == expectedAttempts, "leaf disposal remains idempotent");
    }
    // Test hooks attach to already returned actual objects; they never replace constructors.
    static readonly Dictionary<object, Action<string, int>> LeafHooks = new();
    static void LeafHook<TOwner, TPoint>(TOwner owner, TPoint point, int index) where TOwner : class
    { if (LeafHooks.TryGetValue(owner, out var hook)) hook(point!.ToString()!, index); }
    static void Hook(object child, Action<string, int>? hook)
    {
        var field = PrivateField(child, "Fault");
        if (hook is null) { LeafHooks.Remove(child); field.SetValue(child, null); return; }
        LeafHooks[child] = hook;
        var types = field.FieldType.GenericTypeArguments;
        var method = typeof(Program).GetMethod(nameof(LeafHook), BindingFlags.Static | BindingFlags.NonPublic)!.MakeGenericMethod(types[0], types[1]);
        field.SetValue(child, Delegate.CreateDelegate(field.FieldType, method));
    }
    static void FixedContract()
    {
        string[] names = [nameof(P.New_ConstructPrefixAt4d9010), nameof(P.New_Construct34CallPrefixAt4d9010), nameof(P.New_Construct37CallPrefixAt4d9010), nameof(P.New_Construct40CallPrefixAt4d9010), nameof(P.New_Construct43CallPrefixAt4d9010), nameof(P.New_Construct46CallPrefixAt4d9010), nameof(P.New_Construct49CallManagedCleanupPrefixAt4d9010)];
        var methods = typeof(P).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        C(methods.Select(x => x.Name).Order().SequenceEqual(names.Order()) && methods.All(x => x.ReturnType == typeof(P) && x.GetParameters().Length == 1 && x.GetParameters()[0].ParameterType == typeof(New_PlayerMomentumGlobals)), "exact seven public factories take actual globals, with default33 and no dynamic count");
        C(typeof(P).GetConstructors().Length == 0 && !typeof(P).Assembly.GetExportedTypes().SelectMany(x => x.GetMembers()).Any(x => x.Name.Contains("Ready", StringComparison.OrdinalIgnoreCase)), "no public root constructor or invented readiness");
        string[] stages = ["Constructing", "PendingMemberAt4d9290", "Disposed", "CleanupIncomplete", "PendingMemberAt4d92a2", "PendingMemberAt4d92d8", "PendingMemberAt4d930e", "PendingMemberAt4d9344", "PendingMemberAt4d937a", "PendingMemberAt4d93c0"];
        C(Enum.GetNames<New_PlayerPrefixStage>().SequenceEqual(stages) && Enum.GetValues<New_PlayerPrefixStage>().Select(x => (int)x).SequenceEqual(Enumerable.Range(0, 10)), "all ten stage names and exact numeric values");
        C(typeof(New_PlayerPrefixObservation).GetProperties().Select(x => x.Name).Order().SequenceEqual(new[] { "Stage", "ReturnedCalls", "LastReturnedSite", "NextCallSite", "LiveHeldObjects", "PlayerVptrWritten" }.Order()), "old Observe record keeps exact six fields");
        C(typeof(P).GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly).Select(x => x.Name).Order().SequenceEqual(new[] { "held", "releases", "globals", "completed", "released", "playerVptr", "closing", "stage", "Fault" }.Order()), "root adds no per-instance fields to accepted allocation layout");
        C(PlayerPrefixSourceFacts.Calls.SequenceEqual(Calls) && Calls.Length == 49, "all49 exact independent source rows");
        for (int path = 0; path < Counts.Length; path++) { int p = path; R<ArgumentNullException>(() => Construct(p, null!), "fixed factory rejects absent actual globals"); }
    }
    static void SourceProof()
    {
        using var prior = Fixture("prefix46-contract.json", "91780a22507bd3a8c66b24bc769dfa9902ea5700d08d1747d55fa4d21edae430");
        using var second = Fixture("child91130-contract.json", "01fe4769194101dacf255607c97dff476dfc2e1ad3ff950676449c37bc9c71d2");
        using var third = Fixture("child91158-contract.json", "8decdbc8e7bbfdc85155a9b059a146d374280486c7ad6d74110bc021d0987ca5");
        JsonElement[] spans = [prior.RootElement.GetProperty("spans")[0], prior.RootElement.GetProperty("spans")[2], second.RootElement.GetProperty("constructorCaller"), third.RootElement.GetProperty("constructorCaller")];
        int end = 0x4d9010; var bytes = new List<byte>();
        foreach (var span in spans)
        {
            var data = Convert.FromHexString(span.GetProperty("hex").GetString()!);
            C(span.GetProperty("start").GetInt32() == end && span.GetProperty("endExclusive").GetInt32() == end + data.Length && Hash(data) == span.GetProperty("sha256").GetString(), "accepted byte spans are contiguous and unchanged");
            bytes.AddRange(data); end += data.Length;
        }
        var image = bytes.ToArray();
        C(image.Length == 923 && end == 0x4d93ab && Hash(image) == "a8f689ab54ac462c3cd3c373cf35e9a4657ccfc7434fc6b759e45cfda1e25b8d", "exact923-byte first49 call prefix assembled from accepted data only");
        foreach (var row in Calls)
        {
            int offset = row.Site - 0x4d9010;
            C(image[offset] == 0xe8 && row.Site + 5 + BinaryPrimitives.ReadInt32LittleEndian(image.AsSpan(offset + 1, 4)) == row.Entry, "each literal call site decodes to its original direct target");
            if (row.Ordinal < 46)
            {
                var accepted = prior.RootElement.GetProperty("calls")[row.Ordinal];
                C(accepted.GetProperty("site").GetInt32() == row.Site && accepted.GetProperty("target").GetInt32() == row.Entry && accepted.GetProperty("thisOffset").GetInt32() == row.PlayerOffset && prior.RootElement.GetProperty("representedExtents")[row.Ordinal].GetInt32() == row.RepresentedExtent, "first46 literal rows agree with frozen accepted evidence");
            }
        }
        C(Convert.ToHexString(image.AsSpan(861, 18)).ToLowerInvariant() == "488b45e84805d01009004889c7e87d3e6f00" && Convert.ToHexString(image.AsSpan(879, 18)).ToLowerInvariant() == "488b45e84805301109004889c7e813b10100" && Convert.ToHexString(image.AsSpan(897, 26)).ToLowerInvariant() == "488b45e8488d9058110900488b45e84889c64889d7e801256b00", "three exact added receiver sequences, including actual same-root second argument");
    }
    static void FixedBoundaries()
    {
        // Each fixed factory is the first cold constructor once; all seven then coexist.
        for (int first = 0; first < Counts.Length; first++)
        {
            using var vfs = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var globals = New_PlayerMomentumGlobals.New_ConstructFresh(vfs, pool);
            var owners = new P[Counts.Length];
            for (int n = 0; n < Counts.Length; n++) { int path = (first + n) % Counts.Length; owners[path] = Construct(path, globals); }
            var views = owners.Select(x => x.BorrowView()).ToArray();
            for (int path = 0; path < Counts.Length; path++)
            {
                var owner = owners[path];
                C(owner.Observe() == new New_PlayerPrefixObservation(Stages[path], Counts[path], Calls[Counts[path] - 1].Site, Stops[path], Counts[path], true), "each old and NEW factory stops at its exact actual source boundary");
                C(Value<object?[]>(owner, "held").Length == Counts[path] && owner.CopyReturnedCalls().SequenceEqual(Calls.Take(Counts[path])), "fixed actual storage capacity and returned history");
                if (path == 6) C(owner.HeldForTest(46)?.GetType() == typeof(A) && owner.HeldForTest(47)?.GetType() == typeof(B) && owner.HeldForTest(48)?.GetType() == typeof(D), "exact actual suffix leaf types occupy direct owner slots46/47/48");
                Self(owner, path == 6); Diagnostic(owner, path == 6);
                C(Enumerable.Range(0, Counts[path]).All(i => owner.HeldForTest(i) is not P) && ReferenceEquals(Field(owner, "globals"), globals) && ReferenceEquals(Field(owner.HeldForTest(29)!, "globals"), globals), "direct same-root composition borrows exact supplied globals");
                C(views[path].StringByteLength == 0 && views[path].ReadGeneralDword(0) == 11 && views[path].ReadRuleDword(0, 24) == 22 && views[path].TryGetWorldRuleIndex(3, out int index) && index == 1, "minimal accepted first46 semantic observations");
                if (path < 6)
                {
                    C(new[] { 0x910d0, 0x91130, 0x91158 }.All(offset => views[path].ObserveByte(offset) == default), "every old fixed boundary leaves the entire added suffix unknown");
                    int p = path; R<InvalidOperationException>(() => { _ = views[p].Child91158ReferencesThisOwner; }, "old prefix has no returned91158 owner");
                }
                foreach (var call in Calls.Take(Counts[path]).Where(x => x.RepresentedExtent > 0))
                    foreach (int offset in new[] { call.PlayerOffset, call.PlayerOffset + call.RepresentedExtent - 1 })
                        C(views[path].ObserveByte(offset) == views[6].ObserveByte(offset), "representative accepted old byte boundaries match NEW49");
            }
            C(globals.Observe().LoaderCalls == 1 && globals.Observe().AttemptByte == 1 && pool.Observe().InUse == 0 && pool.Observe().LiveArenaBytes == 0 && vfs.Observe().ActiveFiles == 0, "cold gate executes once and providers drain before publication");
            var history = owners[6].CopyReturnedCalls(); history[48] = default;
            C(owners[6].CopyReturnedCalls().SequenceEqual(Calls), "returned49 journal is an isolated copy");
            var suffix = Suffix(owners[6]); owners[6].Dispose(); Released(owners[6], 49); foreach (var child in suffix) ReleasedLeaf(child);
            C(!globals.Observe().Disposed && globals.TryGetWorldRuleIndex(1, out _), "NEW49 root cleanup preserves borrowed globals");
            R<ObjectDisposedException>(() => views[6].ObserveByte(0), "disposed49 retained root view");
            for (int path = 0; path < 6; path++) { C(views[path].ReadGeneralDword(0) == 11, "old owner survives NEW49 disposal"); owners[path].Dispose(); Released(owners[path], Counts[path]); }
        }
    }
    static void NormalSuffix()
    {
        using var vfs = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var globals = New_PlayerMomentumGlobals.New_ConstructFresh(vfs, pool);
        var owner = Full(globals); var root = owner.BorrowView(); Self(owner, true);
        C(owner.HeldForTest(46)?.GetType() == typeof(A) && owner.HeldForTest(47)?.GetType() == typeof(B) && owner.HeldForTest(48)?.GetType() == typeof(D), "exact actual suffix leaf types occupy direct owner slots46/47/48");
        var a = (A)owner.HeldForTest(46)!; var b = (B)owner.HeldForTest(47)!; var d = (D)owner.HeldForTest(48)!;
        var av = a.BorrowView(); var bv = b.BorrowView(); var dv = d.BorrowView();
        C(a.SourceEntry == 0xbcd1fc && a.SourcePlayerOffset == 0x910d0 && a.RepresentedExtent == 92 && a.NativeSize is null && a.ProvedClassName is null && a.SourceCleanupEntry is null && a.SourceConstructionCompleted && a.CopyConstructionWrites().SequenceEqual(WritesA), "actual910d0 constructor identity and five ordered writes");
        C(b.SourceEntry == 0x4f44a4 && b.SourceHeaderConstructorEntry == 0x4f6aee && b.SourcePlayerOffset == 0x91130 && b.RepresentedExtent == 24 && b.NativeSize is null && b.ProvedClassName is null && b.ProvedElementType is null && b.SourceConstructionCompleted && b.CopyConstructionWrites().SequenceEqual(WritesB), "actual91130 constructor/header identity and three ordered writes");
        C(d.SourceEntry == 0xb8b8ac && d.SourcePlayerOffset == 0x91158 && d.RepresentedExtent == 13 && d.NativeSize is null && d.ProvedClassName is null && d.SourceConstructionCompleted && d.CopyConstructionWrites().SequenceEqual(WritesD), "actual91158 constructor identity and owner/byte/dword source order");
        var storage = Value<byte[]>(a, "storage"); var header = Value<Recovered_FreshVectorHeader>(b, "header");
        C(header.SourceConstructorEntry == 0x4f6aee && header.PointerAt00 is null && header.PointerAt08 is null && header.PointerAt10 is null, "same accepted null header from its exact factory");
        for (int offset = 0; offset < 92; offset++)
        {
            C(av.ObserveRelativeByte(offset) == new Recovered_Player910d0Byte(Recovered_Player910d0ByteKind.Scalar, 0) && root.ObserveByte(0x910d0 + offset) == Scalar(0), "all92 original known bytes route actual910d0 storage");
            storage[offset] = 0xa5; C(av.ObserveRelativeByte(offset).Value == 0xa5 && root.ObserveByte(0x910d0 + offset) == Scalar(0xa5), "root and retained child views see every actual changed910d0 byte"); storage[offset] = 0;
        }
        for (int offset = 0; offset < 24; offset++) C(bv.ObserveRelativeByte(offset) == new Recovered_Player91130Byte(Recovered_Player91130ByteKind.Scalar, 0) && root.ObserveByte(0x91130 + offset) == Scalar(0), "all24 original known91130 bytes route actual header");
        for (int offset = 0; offset < 13; offset++)
        {
            var observed = dv.ObserveRelativeByte(offset);
            C(root.ObserveByte(0x91158 + offset) == (offset < 8 ? OwnerByte : Scalar(0)) && (offset < 8 ? observed.Kind == Recovered_Player91158ByteKind.OwnerReference && ReferenceEquals(observed.Owner.Value, owner) && observed.OwnerByteIndex == offset : observed.Kind == Recovered_Player91158ByteKind.Scalar && observed.Value == 0), "all13 actual91158 bytes preserve same-root identity without invented native address");
        }
        foreach (var (start, length) in new[] { (0x9112c, 4), (0x91148, 16), (0x91165, 3) })
            for (int i = 0; i < length; i++) C(root.ObserveByte(start + i) == default, "4/16/3-byte placement gaps remain Unknown");
        C(root.ObserveByte(0x91168) == default && root.ObserveByte(0x92e90) == default && root.ObserveByte(int.MaxValue) == default, "unexecuted suffix remains unknown");
        R<ArgumentOutOfRangeException>(() => root.ObserveByte(-1), "negative byte offset");
        Set(d, "dwordAt08", 0x78563412U); Set(d, "byteAt0c", (byte)0xa5);
        for (int i = 0; i < 4; i++) C(root.ObserveByte(0x91160 + i) == Scalar(unchecked((byte)(0x78563412U >> (8 * i)))) && dv.ObserveRelativeByte(8 + i).Value == unchecked((byte)(0x78563412U >> (8 * i))), "same actual91158 scalar storage appears in retained views");
        C(root.ObserveByte(0x91164) == Scalar(0xa5), "actual91158 byte observed");
        int drops = 0;
        // A leaf becomes CleanupIncomplete before its hook, so inspect actual retained storage.
        Hook(d, (point, _) =>
        {
            if (point != "BeforeManagedDrop") return; drops++;
            C(Value<Recovered_OwnerObservation<P>>(d, "ownerAt00").Value == owner && Value<uint>(d, "dwordAt08") == 0x78563412U && Value<byte>(d, "byteAt0c") == 0xa5 && d.CopyCleanupSummary().SourceEmptyPathCompleted, "empty source cleanup preserves actual fields until NEW drop");
        });
        owner.Dispose(); Released(owner, 49); C(drops == 1 && storage.All(x => x == 0) && header.PointerAt00 is null && header.PointerAt08 is null && header.PointerAt10 is null, "actual NEW storage clear and zero-write fresh header cleanup");
        foreach (var child in new object[] { a, b, d }) { ReleasedLeaf(child); Hook(child, null); }
        R<ObjectDisposedException>(() => av.ObserveRelativeByte(0), "retained910d0 view closes"); R<ObjectDisposedException>(() => bv.ObserveRelativeByte(0), "retained91130 view closes"); R<ObjectDisposedException>(() => dv.CopyFields(), "retained91158 view closes"); R<ObjectDisposedException>(() => { _ = root.Child91158ReferencesThisOwner; }, "retained root owner-reference view closes");
    }
    static void ConstructionBoundaries()
    {
        var targets = Enumerable.Range(0, 49).SelectMany(i => new[] { (Point.BeforeCall, i), (Point.AfterCall, i) }).Append((Point.AfterPlayerVptr, 0)).Append((Point.BeforePublish, 49)).ToArray();
        C(targets.Length == 100, "49before+49after+vptr+publication gives100 exact root boundaries");
        foreach (var (point, index) in targets)
        {
            using var vfs = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var globals = New_PlayerMomentumGlobals.New_ConstructFresh(vfs, pool);
            var marker = new Exception("intentional root construction boundary"); P? captured = null; New_PlayerPrefixView? retained = null; object[] suffix = []; int completed = -1;
            var error = Exact(() => P.New_TestConstruct49(globals, (owner, at, ordinal) =>
            {
                if (at == Point.AfterCall && ordinal == 0) C(!owner.Observe().PlayerVptrWritten, "base returns before player vptr");
                if (at == Point.BeforeCall && ordinal == 1) C(owner.Observe().PlayerVptrWritten, "player vptr precedes second source call");
                if (at != point || ordinal != index) return;
                captured = owner; retained = owner.BorrowView(); completed = owner.Observe().ReturnedCalls;
                C(owner.Observe().Stage == (point == Point.BeforePublish ? Stages[6] : New_PlayerPrefixStage.Constructing) && owner.Observe().NextCallSite == (completed == 49 ? 0x4d93c0 : Calls[completed].Site), "fault has exact stage and next actual call");
                C(owner.CopyReturnedCalls().SequenceEqual(Calls.Take(completed)) && Enumerable.Range(completed, 49 - completed).All(i => owner.HeldForTest(i) is null), "only actually returned source prefix is held before failure");
                Diagnostic(owner, true); if (completed >= 5) Self(owner, completed == 49);
                suffix = Enumerable.Range(46, 3).Select(owner.HeldForTest).Where(x => x is not null).Cast<object>().ToArray();
                throw marker;
            }), marker, "intentional root construction failure");
            C(ReferenceEquals(error, marker) && captured is not null && completed == (point == Point.BeforeCall ? index : point == Point.AfterCall ? index + 1 : point == Point.AfterPlayerVptr ? 1 : 49), "original operation exception after actual returned-prefix rollback");
            Released(captured!, completed); foreach (var child in suffix) ReleasedLeaf(child);
            R<ObjectDisposedException>(() => retained!.ObserveByte(0), "construction failure closes retained root view");
            C(globals.Observe().AttemptByte == (completed >= 30 ? 1 : 0) && globals.Observe().LoaderCalls == (completed >= 30 ? 1 : 0) && pool.Observe().InUse == 0 && pool.Observe().LiveArenaBytes == 0 && vfs.Observe().ActiveFiles == 0, "actual global loading remains at source call29 with drained providers");
            constructionBoundaries++;
        }
        C(constructionBoundaries == 100, "all100 root construction boundaries completed");
    }
    static void ReleaseCallbacks()
    {
        using var vfs = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var globals = New_PlayerMomentumGlobals.New_ConstructFresh(vfs, pool);
        for (int target = 0; target < 49; target++)
        {
            int selected = target; var owner = Full(globals); var suffix = Suffix(owner); var view = owner.BorrowView(); var marker = new Exception("intentional after-release boundary"); int hit = 0;
            owner.Fault = (_, point, index) => { if (point == Point.AfterRelease && index == selected) { hit++; throw marker; } };
            C(ReferenceEquals(Exact(owner.Dispose, marker, "intentional after-release failure"), marker) && hit == 1, "after-release preserves exact callback failure once");
            Released(owner, 49); foreach (var child in suffix) ReleasedLeaf(child);
            R<ObjectDisposedException>(() => view.ObserveByte(0), "after-release failure closes retained root view");
            C(globals.TryGetWorldRuleIndex(1, out _), "after-release failure preserves globals"); releaseBoundaries++;
        }
        C(releaseBoundaries == 49, "all49 root AfterRelease hook failures drained");
    }
    static Action LeafRead(object child) => child switch
    {
        A a => () => a.ObserveRelativeByte(0), B b => () => b.ObserveRelativeByte(0), D d => () => d.ObserveRelativeByte(0), _ => throw Fail("unexpected suffix type")
    };
    static void Retained(P owner, object[] suffix, params int[] failed)
    {
        C(owner.Observe().Stage == New_PlayerPrefixStage.CleanupIncomplete && owner.Observe().LiveHeldObjects == failed.Length, "root retains exactly actual failed members");
        C(owner.CopyExecutedReleases().Select(x => x.Ordinal).SequenceEqual(Enumerable.Range(0, 49).Reverse().Except(failed)), "all other members drain in reverse order around actual failures");
        for (int index = 0; index < 49; index++) C(failed.Contains(index) ? ReferenceEquals(owner.HeldForTest(index), suffix[index - 46]) : owner.HeldForTest(index) is null, "failed slot retains identical actual child and every successful slot is dropped");
        foreach (int index in failed) R<ObjectDisposedException>(LeafRead(suffix[index - 46]), "failed actual leaf closes live observation");
        R<ObjectDisposedException>(() => owner.BorrowView(), "partial root cleanup closes new views"); Diagnostic(owner, true);
    }
    static void Retried(P owner, IEnumerable<int> expected)
    {
        var releases = owner.CopyExecutedReleases();
        C(owner.Observe().Stage == New_PlayerPrefixStage.Disposed && owner.Observe().LiveHeldObjects == 0 && releases.Select(x => x.Ordinal).SequenceEqual(expected) && releases.Length == 49 && releases.Select(x => x.Ordinal).Distinct().Count() == 49 && releases.All(x => x.PlayerOffset == Calls[x.Ordinal].PlayerOffset), "NEW retry releases only retained actual children, exactly once each");
        owner.Dispose(); C(owner.CopyExecutedReleases().SequenceEqual(releases), "completed retry does not dispose previous successful children again"); Diagnostic(owner, true);
    }
    static void LeafCleanupBoundaries()
    {
        using var vfs = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var globals = New_PlayerMomentumGlobals.New_ConstructFresh(vfs, pool);
        (string Point, int Index)[][] targets = [[("BeforeManagedDrop", 0)], Enumerable.Range(0, 5).Select(i => ("SourceCleanupRead", i)).Append(("SourceNullBranch", 0)).Append(("BeforeManagedDrop", 0)).ToArray(), [("BeforeSourceCleanup", 0), ("AfterSourceCleanup", 0), ("BeforeManagedDrop", 0)]];
        for (int profile = 0; profile < 3; profile++) foreach (var target in targets[profile])
        {
            var owner = Full(globals); var root = owner.BorrowView(); var suffix = Suffix(owner); var child = suffix[profile]; var marker = new Exception("intentional actual leaf cleanup boundary"); bool hit = false;
            object? backing = Field(child, profile == 0 ? "storage" : profile == 1 ? "header" : "ownerAt00");
            Hook(child, (point, index) => { if ((point, index) == target && !hit) { hit = true; throw marker; } });
            var observed = CleanupMarker(owner.Dispose, marker, "intentional actual suffix cleanup failure");
            C(observed is New_PlayerPrefixCleanupException, "actual failed leaf cleanup retains root keeper");
            var keeper = (New_PlayerPrefixCleanupException)observed;
            C(hit && ReferenceEquals(keeper.InnerException, marker) && ReferenceEquals(Field(keeper, "owner"), owner), "cleanup keeper retains same root and exact original leaf error"); Retained(owner, suffix, 46 + profile);
            C(profile == 2 ? Equals(Field(child, "ownerAt00"), backing) : ReferenceEquals(Field(child, profile == 0 ? "storage" : "header"), backing), "failed NEW release retains original storage/header/borrowed owner");
            if (child is A a) C(a.CopyCleanupSummary() == new New_Player910d0Cleanup(Recovered_Player910d0CleanupKnowledge.Unknown, false, 92, 0, 0, false), "910d0 pre-drop failure never claims original cleanup");
            if (child is B b) C(b.CopyLatestSourceCleanupReads().SequenceEqual(ReadsB.Take(target.Point == "SourceCleanupRead" ? target.Index + 1 : 5)) && b.CopyCleanupSummary().NewDroppedReferences == 0, "91130 exact ordered source-read prefix before injected failure");
            if (child is D d) C(d.CopyCleanupSummary().SourceEmptyPathCompleted == (target.Point != "BeforeSourceCleanup") && d.CopyCleanupSummary().SourceObjectReads == 0 && d.CopyCleanupSummary().SourceObjectWrites == 0 && d.CopyCleanupSummary().SourceCalls == 0 && d.CopyCleanupSummary().NewDroppedOwnerReferences == 0, "91158 empty source path and failed NEW drop stay distinct");
            R<ObjectDisposedException>(() => root.ObserveByte(0), "actual cleanup failure closes retained root view");
            var prior = owner.CopyExecutedReleases(); Hook(child, null); keeper.New_RetryCleanup();
            Retried(owner, prior.Select(x => x.Ordinal).Append(46 + profile));
            for (int i = 0; i < 3; i++) ReleasedLeaf(suffix[i], i == profile ? 2 : 1);
            C(!globals.Observe().Disposed && globals.TryGetWorldRuleIndex(1, out _), "actual suffix cleanup failure/retry keeps borrowed globals"); leafCleanupBoundaries++;
        }
        C(leafCleanupBoundaries == 11, "one910d0, seven91130 and three91158 actual cleanup hooks");
    }
    static void ActualGuardRefusals()
    {
        using var vfs = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var globals = New_PlayerMomentumGlobals.New_ConstructFresh(vfs, pool);
        foreach (int position in new[] { 0, 12, 16, 8, 24, 91 })
        {
            var owner = Full(globals); var suffix = Suffix(owner); var child = (A)suffix[0]; var storage = Value<byte[]>(child, "storage"); var root = owner.BorrowView(); var view = child.BorrowView(); storage[position] = 0xa5;
            C(root.ObserveByte(0x910d0 + position) == Scalar(0xa5) && view.ObserveRelativeByte(position).Value == 0xa5, "actual910d0 poison observed through existing root and child views");
            var keeper = R<New_PlayerPrefixCleanupException>(owner.Dispose, "actual910d0 nonfresh byte guard"); Retained(owner, suffix, 46);
            int readCount = 0; foreach (var write in WritesA) { if (position >= write.Offset && position < write.Offset + write.Width) { readCount += position - write.Offset + 1; break; } readCount += write.Width; }
            C(keeper.InnerException is InvalidOperationException && ReferenceEquals(Field(keeper, "owner"), owner) && ReferenceEquals(Field(child, "storage"), storage) && storage[position] == 0xa5 && child.CopyCleanupSummary() == new New_Player910d0Cleanup(Recovered_Player910d0CleanupKnowledge.Unknown, false, readCount, 0, 0, false), "NEW guard checks actual source-known bytes in source order and retains poison");
            var before = owner.CopyExecutedReleases(); var retry = R<New_PlayerPrefixCleanupException>(keeper.New_RetryCleanup, "unrepaired910d0 guard retry");
            C(ReferenceEquals(Field(retry, "owner"), owner) && owner.CopyExecutedReleases().SequenceEqual(before) && storage[position] == 0xa5 && child.ObserveLifetime().CleanupAttempts == 2, "retry preserves same failed storage without repeating successful children");
            R<ObjectDisposedException>(() => root.ObserveByte(0), "guard failure root view"); R<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "guard failure leaf view");
            storage[position] = 0; // Restore only this test's deliberate mutation; production never repairs it.
            keeper.New_RetryCleanup(); Retried(owner, before.Select(x => x.Ordinal).Append(46)); ReleasedLeaf(child, 3); ReleasedLeaf(suffix[1]); ReleasedLeaf(suffix[2]); guardCases++;
        }
        foreach (int position in new[] { 0, 8, 16 })
        {
            var owner = Full(globals); var suffix = Suffix(owner); var child = (B)suffix[1]; var header = Value<Recovered_FreshVectorHeader>(child, "header"); var root = owner.BorrowView(); var view = child.BorrowView(); var marker = new object();
            string field = Backing(position == 0 ? "PointerAt00" : position == 8 ? "PointerAt08" : "PointerAt10"); Set(header, field, marker);
            for (int i = 0; i < 8; i++) C(root.ObserveByte(0x91130 + position + i) == default && view.ObserveRelativeByte(position + i) == default, "actual non-null header word stays Unknown without fabricated native bytes");
            var keeper = R<New_PlayerPrefixCleanupException>(owner.Dispose, "actual91130 header refusal"); Retained(owner, suffix, 47);
            var reads = ReadsB.Select(x => x.Offset == position ? x with { Kind = Recovered_Player91130ReadKind.Other, Value = null } : x).ToArray(); var summary = child.CopyCleanupSummary();
            C(child.CopyLatestSourceCleanupReads().SequenceEqual(reads) && summary.SourceReadCount == 5 && summary.SourceNullBranch == new Recovered_Player91130Branch(0x4f6e63, position != 0) && summary.SourceCapacityCount == (position == 8 ? 0L : (long?)null) && !summary.SourceFreshPathCompleted && summary.NewDroppedReferences == 0, "actual five reads and original null branch distinguish nonfresh words");
            C(keeper.InnerException is InvalidOperationException && ReferenceEquals(Field(child, "header"), header) && ReferenceEquals(Field(header, field), marker) && summary.Refusal == (position == 0 ? New_Player91130Refusal.UnrecoveredNonNullRelease : New_Player91130Refusal.NewFreshDomain) && summary.UnrecoveredCallSite == (position == 0 ? 0x4f6e77 : (int?)null) && summary.UnrecoveredCallTarget == (position == 0 ? 0x4fa3ec : (int?)null) && summary.NewGuardReadCount == (position == 0 ? 0 : 3), "unclosed original non-null release differs from NEW fresh-domain guard");
            var before = owner.CopyExecutedReleases(); R<New_PlayerPrefixCleanupException>(keeper.New_RetryCleanup, "unrepaired91130 header retry");
            C(owner.CopyExecutedReleases().SequenceEqual(before) && child.ObserveLifetime().CleanupAttempts == 2 && ReferenceEquals(Field(header, field), marker), "unrepaired actual header remains retained after retry");
            Set(header, field, null); // Restore only the test's own poison.
            keeper.New_RetryCleanup(); Retried(owner, before.Select(x => x.Ordinal).Append(47)); ReleasedLeaf(suffix[0]); ReleasedLeaf(child, 3); ReleasedLeaf(suffix[2]); guardCases++;
        }
        for (int after = 0; after < 5; after++)
        {
            int selected = after; var owner = Full(globals); var suffix = Suffix(owner); var child = (B)suffix[1]; var header = Value<Recovered_FreshVectorHeader>(child, "header"); var marker = new object();
            Hook(child, (point, index) => { if (point == "SourceCleanupRead" && index == selected) Set(header, Backing("PointerAt00"), marker); });
            var keeper = R<New_PlayerPrefixCleanupException>(owner.Dispose, "actual91130 mutation between source reads"); Retained(owner, suffix, 47);
            var reads = ReadsB.Select((x, i) => i > selected && x.Offset == 0 ? x with { Kind = Recovered_Player91130ReadKind.Other, Value = null } : x).ToArray();
            C(child.CopyLatestSourceCleanupReads().SequenceEqual(reads) && child.CopyCleanupSummary().Refusal == (selected == 4 ? New_Player91130Refusal.NewFreshDomain : New_Player91130Refusal.UnrecoveredNonNullRelease) && child.CopyCleanupSummary().SourceNullBranch == new Recovered_Player91130Branch(0x4f6e63, selected == 4), "later actual reads and final NEW guard preserve source observation order");
            var before = owner.CopyExecutedReleases(); Hook(child, null); Set(header, Backing("PointerAt00"), null);
            keeper.New_RetryCleanup(); Retried(owner, before.Select(x => x.Ordinal).Append(47)); ReleasedLeaf(suffix[0]); ReleasedLeaf(child, 2); ReleasedLeaf(suffix[2]); guardCases++;
        }
        C(guardCases == 14 && globals.TryGetWorldRuleIndex(1, out _), "six910d0 byte, three91130 header and five ordered-read guard cases preserve globals");
    }
    static void CombinedFailures()
    {
        using var vfs = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var globals = New_PlayerMomentumGlobals.New_ConstructFresh(vfs, pool);
        foreach (bool failConstruction in new[] { false, true })
        {
            P? captured = null; object[] suffix = []; Recovered_Player91048Member[] older = []; byte[]? storage = null; New_PlayerPrefixView? view = null;
            var operation = new Exception("intentional publication failure"); var dError = new Exception("intentional91158 cleanup failure"); var bError = new Exception("intentional91130 cleanup failure"); var releaseError = new Exception("intentional older after-release failure"); bool dHit = false, bHit = false;
            void Arm(P owner)
            {
                captured = owner; suffix = Suffix(owner); view = owner.BorrowView(); Self(owner, true);
                older = Enumerable.Range(43, 3).Select(i => (Recovered_Player91048Member)owner.HeldForTest(i)!).ToArray(); storage = Value<byte[]>(suffix[0], "storage"); storage[91] = 0xa5;
                Hook(suffix[2], (point, _) => { if (point == "BeforeManagedDrop" && !dHit) { dHit = true; throw dError; } });
                Hook(suffix[1], (point, index) => { if (point == "SourceCleanupRead" && index == 2 && !bHit) { bHit = true; throw bError; } });
            }
            New_PlayerPrefixCleanupException keeper;
            if (failConstruction)
            {
                var aggregate = R<AggregateException>(() => P.New_TestConstruct49(globals, (owner, point, index) =>
                {
                    if (point == Point.AfterRelease && index == 45) throw releaseError;
                    if (point != Point.BeforePublish) return; Arm(owner); throw operation;
                }), "operation plus three actual child cleanup failures");
                C(aggregate.InnerExceptions.Count == 2 && ReferenceEquals(aggregate.InnerExceptions[0], operation) && aggregate.InnerExceptions[1] is New_PlayerPrefixCleanupException, "construction error precedes same-root cleanup keeper"); keeper = (New_PlayerPrefixCleanupException)aggregate.InnerExceptions[1];
            }
            else
            {
                var owner = Full(globals); Arm(owner); owner.Fault = (_, point, index) => { if (point == Point.AfterRelease && index == 45) throw releaseError; };
                keeper = R<New_PlayerPrefixCleanupException>(owner.Dispose, "three actual retained children and older release callback");
            }
            var failed = captured!;
            C(ReferenceEquals(Field(keeper, "owner"), failed) && keeper.InnerException is AggregateException errors && errors.InnerExceptions.Count == 4 && ReferenceEquals(errors.InnerExceptions[0], dError) && ReferenceEquals(errors.InnerExceptions[1], bError) && errors.InnerExceptions[2] is InvalidOperationException && ReferenceEquals(errors.InnerExceptions[3], releaseError), "cleanup errors keep reverse48/47/46/45 order and exact identities");
            Retained(failed, suffix, 46, 47, 48);
            C(ReferenceEquals(Value<Recovered_OwnerObservation<P>>(suffix[2], "ownerAt00").Value, failed) && ReferenceEquals(Field(suffix[0], "storage"), storage) && storage![91] == 0xa5 && older.All(x => x.ObserveLifetime().Stage == New_Player91048Stage.Disposed && x.ObserveLifetime().CleanupAttempts == 1), "multiple retained actual children preserve original root while older members really drain");
            R<ObjectDisposedException>(() => view!.ObserveByte(0), "nested failure closes original root view"); var before = failed.CopyExecutedReleases();
            Hook(suffix[2], null); Hook(suffix[1], null);
            var again = R<New_PlayerPrefixCleanupException>(keeper.New_RetryCleanup, "retry drains retained48/47 and retains unrepaired46");
            C(ReferenceEquals(Field(again, "owner"), failed) && again.InnerException is InvalidOperationException && failed.Observe().LiveHeldObjects == 1 && ReferenceEquals(failed.HeldForTest(46), suffix[0]) && failed.HeldForTest(47) is null && failed.HeldForTest(48) is null && failed.CopyExecutedReleases().Select(x => x.Ordinal).SequenceEqual(before.Select(x => x.Ordinal).Concat(new[] { 48, 47 })), "NEW retry continues around remaining actual refusal without repeating successful releases");
            Diagnostic(failed, true); storage![91] = 0; keeper.New_RetryCleanup(); keeper.New_RetryCleanup();
            Retried(failed, before.Select(x => x.Ordinal).Concat(new[] { 48, 47, 46 })); ReleasedLeaf(suffix[0], 3); ReleasedLeaf(suffix[1], 2); ReleasedLeaf(suffix[2], 2);
            C(older.All(x => x.ObserveLifetime().CleanupAttempts == 1) && globals.TryGetWorldRuleIndex(1, out _), "already released old children never dispose again and borrowed globals remain live"); combinedCases++;
        }
        C(combinedCases == 2, "published and failed-publication multiple-retained-member cases");
    }
    static void ReleasedChildBeforeRoot()
    {
        using var vfs = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var globals = New_PlayerMomentumGlobals.New_ConstructFresh(vfs, pool);
        for (int selected = 0; selected < 3; selected++)
        {
            var owner = Full(globals); var suffix = Suffix(owner); var view = owner.BorrowView(); ((IDisposable)suffix[selected]).Dispose(); ReleasedLeaf(suffix[selected]);
            C(owner.Observe().Stage == Stages[6] && owner.Observe().LiveHeldObjects == 49 && view.Child268ReferencesThisOwner && view.ReadGeneralDword(0) == 11 && !globals.Observe().Disposed, "direct leaf disposal never disposes its borrowed root or globals");
            R<ObjectDisposedException>(() => view.ObserveByte(Calls[46 + selected].PlayerOffset), "root routes disposed actual leaf rather than replaying journal");
            owner.Dispose(); Released(owner, 49); foreach (var child in suffix) ReleasedLeaf(child);
        }
    }
    static Action<string>? poolHook;
    static void PoolHook<T>(string point, T _) => poolHook?.Invoke(point);
    static void Hook(Recovered_KIniRecycle pool, Action<string>? hook)
    {
        poolHook = hook; var field = PrivateField(pool, "Fault");
        var method = typeof(Program).GetMethod(nameof(PoolHook), BindingFlags.Static | BindingFlags.NonPublic)!.MakeGenericMethod(field.FieldType.GenericTypeArguments[1]);
        field.SetValue(pool, hook is null ? null : Delegate.CreateDelegate(field.FieldType, method));
    }
    static void SharedState()
    {
        for (int first = 0; first < Counts.Length; first++)
        {
            using var vfs = Vfs(null); using var pool = new Recovered_KIniRecycle(); using var globals = New_PlayerMomentumGlobals.New_ConstructFresh(vfs, pool);
            using var cold = Construct(first, globals);
            for (int path = 0; path < Counts.Length; path++)
            {
                using var owner = Construct(path, globals); Self(owner, path == 6);
                C(owner.Observe().ReturnedCalls == Counts[path] && owner.Observe().Stage == Stages[path] && globals.Observe().AttemptByte == 1 && globals.Observe().LoaderCalls == 1 && globals.Observe().LastFileLoadReturnedNull == true && ReferenceEquals(Field(owner.HeldForTest(29)!, "globals"), globals), "Missing is normal return once and warm sharing preserves every fixed stop");
            }
            C(pool.Observe().InUse == 0 && pool.Observe().LiveArenaBytes == 0 && vfs.Observe().ActiveFiles == 0, "Missing provider lifetime drained");
        }
        for (int path = 0; path < Counts.Length; path++)
        {
            using var vfs = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var globals = New_PlayerMomentumGlobals.New_ConstructFresh(vfs, pool);
            bool armed = false, fired = false; var marker = new Exception("intentional real INI Release failure"); P? captured = null; New_PlayerPrefixView? retained = null;
            Hook(pool, point => { if (point == "after-parse") armed = true; if (armed && !fired && point == "after-count-zero") { fired = true; throw marker; } });
            var error = Exact(() => ConstructTest(path, globals, (owner, point, index) => { captured = owner; if (point == Point.BeforeCall && index == 29) retained = owner.BorrowView(); }), marker, "real shared provider failure at source call29"); Hook(pool, null);
            C(fired && ReferenceEquals(error, marker) && captured is not null && captured.Observe().ReturnedCalls == 29 && captured.Observe().LiveHeldObjects == 0 && globals.Observe().AttemptByte == 0 && globals.Observe().LoaderCalls == 1 && globals.ObserveRules().Rules == 2 && pool.Observe().InUse == 0 && pool.Observe().LiveArenaBytes == 0 && vfs.Observe().ActiveFiles == 0, "real provider Release failure precedes every suffix and preserves exact partial shared state");
            Released(captured!, 29); R<ObjectDisposedException>(() => retained!.ObserveByte(0), "provider failure closes retained root view");
            using var retry = Construct(path, globals); Self(retry, path == 6);
            C(globals.ObserveRules().Rules == 4 && globals.Observe().LoaderCalls == 2 && globals.Observe().AttemptByte == 1 && globals.TryGetWorldRuleIndex(1, out int index) && index == 2 && retry.Observe().ReturnedCalls == Counts[path] && retry.Observe().Stage == Stages[path], "explicit same-globals retry appends actual rules and reaches each exact selected boundary");
            using var full = Full(globals); var root = full.BorrowView(); var retried = retry.BorrowView(); globals.Dispose();
            C(root.ObserveByte(0x871b4).Value == 10 && root.ObserveByte(0x910d0) == Scalar(0) && root.ObserveByte(0x91130) == Scalar(0) && root.ObserveByte(0x91158) == OwnerByte && root.Child91158ReferencesThisOwner && retried.ObserveByte(0x871b4).Value == 10, "disposing shared globals leaves actual local root and suffix storage intact");
            R<ObjectDisposedException>(() => root.ReadGeneralDword(0), "NEW49 borrowed globals lifetime guard"); R<ObjectDisposedException>(() => retried.ReadRuleDword(0, 0), "old fixed path borrowed globals lifetime guard"); sharedFailureCases++;
        }
        C(sharedFailureCases == 7, "real source-ordered shared provider fault and explicit retry for all seven fixed factories");
    }
    static New_PlayerManagedCleanupObservation[] Real(string settings)
    {
        var bytes = File.ReadAllBytes(settings);
        C(Hash(bytes) == "3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0", "actual original settings_s.pak identity");
        using var oracle = Fixture("momentum-oracle.json", "8d933aec92cad05ef71db478769d264107f020436d04deda8f919255c972234a");
        var pak = new Recovered_KapkArchive(bytes); using var vfs = New_ClosedGsVfs.New_Construct(new[] { new Recovered_PakMount(0, "settings_s.pak", pak) }, []); using var pool = new Recovered_KIniRecycle(); using var globals = New_PlayerMomentumGlobals.New_ConstructFresh(vfs, pool);
        var owner = Full(globals); var view = owner.BorrowView(); var suffix = Suffix(owner); Self(owner, true); Diagnostic(owner, true);
        var expected = oracle.RootElement;
        C(expected.GetProperty("RuleDwords").GetArrayLength() == 16 && expected.GetProperty("Bindings").GetArrayLength() == 464, "frozen real-settings oracle holds16 rules and464 bindings");
        for (int rule = 0; rule < 16; rule++) for (int word = 0; word < 14; word++) C(view.ReadRuleDword(rule, word * 4) == expected.GetProperty("RuleDwords")[rule][word].GetInt32(), "all224 real rule dwords match independent oracle");
        foreach (var binding in expected.GetProperty("Bindings").EnumerateArray()) C(view.TryGetWorldRuleIndex(binding.GetProperty("Id").GetInt32(), out int index) && index == binding.GetProperty("ActualIndex").GetInt32(), "all464 real world bindings match independent oracle");
        C(owner.Observe() == new New_PlayerPrefixObservation(Stages[6], 49, 0x4d93a6, 0x4d93c0, 49, true) && globals.Observe().AttemptByte == 1 && globals.Observe().LoaderCalls == 1 && globals.ObserveRules().Rules == 16 && globals.ObserveRules().MappedWorldIds == 464 && pool.Observe().InUse == 0 && pool.Observe().LiveArenaBytes == 0 && vfs.Observe().ActiveFiles == 0, "cold real PAK fully drains providers before exact NEW49 publication");
        vfs.Dispose(); pool.Dispose();
        for (int path = 0; path < Counts.Length; path++)
        {
            using var warm = Construct(path, globals); var borrowed = warm.BorrowView(); Self(warm, path == 6);
            C(warm.Observe().ReturnedCalls == Counts[path] && warm.Observe().NextCallSite == Stops[path] && globals.Observe().LoaderCalls == 1 && globals.ObserveRules().Rules == 16 && globals.ObserveRules().MappedWorldIds == 464 && ReferenceEquals(Field(warm.HeldForTest(29)!, "globals"), globals), "all seven warm factories borrow same actual globals after both providers are disposed");
            C(borrowed.ReadRuleDword(0, 24) == expected.GetProperty("RuleDwords")[0][6].GetInt32(), "warm root reads actual retained rule data after provider disposal");
        }
        var before = owner.ObserveManagedCleanup(); owner.Dispose(); Released(owner, 49); foreach (var child in suffix) ReleasedLeaf(child);
        C(!globals.Observe().Disposed && globals.Observe().LoaderCalls == 1 && globals.ObserveRules().Rules == 16, "root49 never owns or disposes borrowed real globals");
        R<ObjectDisposedException>(() => view.ReadGeneralDword(0), "real-settings retained root view closes on root disposal");
        return [before, owner.ObserveManagedCleanup()];
    }
    static int Main(string[] args)
    {
        try
        {
            C(args.Length == 2, "expected settings PAK path and result JSON path");
            Run("fixed-contract", FixedContract); Run("frozen-source-proof", SourceProof); Run("fixed-boundaries", FixedBoundaries);
            Run("actual-suffix", NormalSuffix); Run("construction-boundaries", ConstructionBoundaries); Run("release-callbacks", ReleaseCallbacks);
            Run("leaf-cleanup-boundaries", LeafCleanupBoundaries); Run("actual-guard-refusals", ActualGuardRefusals); Run("combined-failures", CombinedFailures);
            Run("released-child-before-root", ReleasedChildBeforeRoot); Run("shared-state", SharedState);
            New_PlayerManagedCleanupObservation[] observations = []; Run("real-settings-and-warm-providers", () => observations = Real(args[0]));
            group = "scenario-counts";
            C(groups == 12 && constructionBoundaries == 100 && releaseBoundaries == 49 && leafCleanupBoundaries == 11 && guardCases == 14 && combinedCases == 2 && sharedFailureCases == 7 && LeafHooks.Count == 0 && poolHook is null, "finite scenario counts completed and all test hooks detached");
            var report = new
            {
                Profile = "NEW same owner fixed first49 calls with managed component cleanup",
                Calls = 49, LastCall = "4d93a6", PendingCall = "4d93c0", PendingEntry = "b9789c", PendingOffset = "91168", SourcePrefixBytes = 923,
                FixedFactories = Counts, Stages = 10, Assertions = assertions, Groups = groups,
                OperationBoundaries = constructionBoundaries, AfterReleaseBoundaries = releaseBoundaries,
                ActualLeafCleanupBoundaries = leafCleanupBoundaries, ActualGuardRefusals = guardCases,
                MultipleRetainedMemberCases = combinedCases, SharedProviderFailureCases = sharedFailureCases,
                DirectLeafBeforeRootCases = 3, IntentionalFaultScenarios = constructionBoundaries + releaseBoundaries + leafCleanupBoundaries + guardCases + combinedCases + sharedFailureCases,
                RealSettingsRules = 16, RealSettingsBindings = 464, WarmFactoriesAfterProviderDisposal = 7,
                ManagedCleanupBefore = observations[0], ManagedCleanupAfter = observations[1],
                Child910d0SourceCleanupBehavior = Recovered_Player910d0CleanupKnowledge.Unknown,
                Child910d0SourceCleanupEntry = (int?)null, Child910d0SourceCleanupExecuted = false,
                AllocationMeasurement = "Not measured by this suite; old before/current allocation checks remain separate",
                NewRootInstanceFields = 0, IndependentlyUnresolvedMembers = 13, InventoryReductionFromComposition = 0,
                PlayerMaterialized = false, OriginalElfExecuted = false
            };
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(args[1]))!);
            File.WriteAllText(args[1], JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            Console.WriteLine($"PASS: {assertions} assertions; {groups} groups; 100 root construction boundaries; 49 AfterRelease boundaries; 11 leaf cleanup boundaries; 14 actual guard refusals; fixed33/34/37/40/43/46/NEW49 same owner");
            return 0;
        }
        catch (Exception error) when (IsAssertion(error) && !IsEnvironment(error))
        {
            // Fail once, immediately. Never continue into the next fault injection.
            // Keep nested causes; unexpected/environment exceptions propagate unchanged.
            Console.Error.WriteLine(error);
            return 1;
        }
    }
}
