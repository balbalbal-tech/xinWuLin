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
using M = Jianxia2.Server.GS.Actors.Recovered_Player91048Member;
using LeafKind = Jianxia2.Server.GS.Actors.Recovered_Player91048ByteKind;
using LeafStage = Jianxia2.Server.GS.Actors.New_Player91048Stage;
using W = Jianxia2.Server.GS.Actors.Recovered_Player91048Write;
using Read = Jianxia2.Server.GS.Actors.Recovered_Player91048Read;
using RK = Jianxia2.Server.GS.Actors.Recovered_Player91048ReadKind;

static class Program
{
    static int checks, faults, constructionBoundaries, releaseBoundaries, cleanupBoundaries, actualHeaderPoisonCases;
    static readonly long[] allocations = new long[6];
    static readonly int[] Counts = [33, 34, 37, 40, 43, 46];
    static readonly New_PlayerPrefixStage[] Stages = [New_PlayerPrefixStage.PendingMemberAt4d9290, New_PlayerPrefixStage.PendingMemberAt4d92a2, New_PlayerPrefixStage.PendingMemberAt4d92d8, New_PlayerPrefixStage.PendingMemberAt4d930e, New_PlayerPrefixStage.PendingMemberAt4d9344, New_PlayerPrefixStage.PendingMemberAt4d937a];
    static readonly int[] Stops = [0x4d9290, 0x4d92a2, 0x4d92d8, 0x4d930e, 0x4d9344, 0x4d937a];
    static readonly int[] Offsets = [0x91048, 0x91060, 0x910b8];
    static readonly int[] Entries = [0x982888, 0xab66de, 0x79d8e4];
    static readonly int[] Extents = [24, 84, 8];
    static readonly int[] Gaps = [0, 4, 16];
    static readonly int[] CleanupEntries = [0x4f2c18, 0xab67d0, 0x79d8fe];
    // Independent literals from accepted prefix43 and cohort91048 evidence, not production facts.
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
    ];
    static readonly (int Site, int Entry)[] EmptyBaseCalls = [(0xab66f4, 0xabeb8a), (0xab6700, 0xabe99a), (0xab670c, 0xabecda)];
    static readonly W[][] Writes =
    [
        [new(0x98931c, 0, 8, LeafKind.Scalar, 0), new(0x989327, 8, 8, LeafKind.Scalar, 0), new(0x989333, 16, 8, LeafKind.Scalar, 0)],
        [
            new(0xab6715, 0, 8, LeafKind.Scalar, 0),
            new(0x4f99a3, 0x10, 4, LeafKind.Scalar, 0), new(0x4f99ae, 0x18, 8, LeafKind.Scalar, 0),
            new(0x4f99ba, 0x20, 8, LeafKind.Scalar, 0), new(0x4f99c6, 0x28, 8, LeafKind.Scalar, 0), new(0x4f99d2, 0x30, 8, LeafKind.Scalar, 0),
            new(0x4fcc84, 0x10, 4, LeafKind.Scalar, 0), new(0x4fcc8f, 0x18, 8, LeafKind.Scalar, 0),
            new(0x4fcca3, 0x20, 8, LeafKind.SelfReference, 0, 0x10), new(0x4fccb3, 0x28, 8, LeafKind.SelfReference, 0, 0x10),
            new(0xab6730, 0x38, 4, LeafKind.Scalar, 0), new(0xab673b, 0x3c, 4, LeafKind.Scalar, 0),
            new(0xabfd66, 0x40, 8, LeafKind.Scalar, 0), new(0xabfd71, 0x48, 8, LeafKind.Scalar, 0),
            new(0xabf8b8, 0x40, 8, LeafKind.SelfReference, 0, 0x40), new(0xabf8c3, 0x48, 8, LeafKind.SelfReference, 0, 0x40),
            new(0xab6756, 0x50, 4, LeafKind.Scalar, 0)
        ],
        [new(0x79d964, 0, 8, LeafKind.Scalar, 0)]
    ];
    static readonly Read[][] CleanupReads =
    [
        [new(0x4f39b8, 8, 8, RK.Null), new(0x4f39c0, 0, 8, RK.Null), new(0x4f5bd3, 16, 8, RK.Null),
         new(0x4f5bde, 0, 8, RK.Null), new(0x4f5c06, 0, 8, RK.Null)],
        [new(0xabf803, 0x40, 8, RK.Self), new(0x4f62b8, 0x18, 8, RK.Null)],
        []
    ];
    static void C(bool condition, string message) { checks++; if (!condition) throw new Exception("FAIL: " + message); }
    static T R<T>(Action action, string message) where T : Exception
    {
        try { action(); }
        catch (Exception error) { if (error is T expected) { checks++; return expected; } throw new Exception("FAIL wrong error: " + message, error); }
        throw new Exception("FAIL missing error: " + message);
    }
    static FieldInfo PrivateField(object value, string name) => value.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic) ?? throw new Exception("Missing actual-state inspection field: " + name);
    static object? Field(object value, string name) => PrivateField(value, name).GetValue(value);
    static T Value<T>(object value, string name) => (T)Field(value, name)!;
    static void Set(object value, string name, object? replacement) => PrivateField(value, name).SetValue(value, replacement);
    static byte[] Sample() => Encoding.ASCII.GetBytes("[General]\nChangeWhenKillPlayerTimes=11,22\n[Specified_0]\nWorldID=1,2-3\n[Specified_1]\nWorldID=3,4\n");
    static New_ClosedGsVfs Vfs(byte[]? bytes) => New_ClosedGsVfs.New_Construct([], bytes is null ? [] : new[] { new New_LooseNamespaceFile(New_OwnedMomentumGeneralRule.OriginalPath.ToArray(), bytes, "46-prefix-fixture") });
    static string Backing(string property) => "<" + property + ">k__BackingField";
    static P Construct(int path, New_PlayerMomentumGlobals globals) => path switch
    {
        0 => P.New_ConstructPrefixAt4d9010(globals), 1 => P.New_Construct34CallPrefixAt4d9010(globals),
        2 => P.New_Construct37CallPrefixAt4d9010(globals), 3 => P.New_Construct40CallPrefixAt4d9010(globals),
        4 => P.New_Construct43CallPrefixAt4d9010(globals), 5 => P.New_Construct46CallPrefixAt4d9010(globals),
        _ => throw new ArgumentOutOfRangeException(nameof(path))
    };
    static P ConstructTest(int path, New_PlayerMomentumGlobals globals, Action<P, Point, int> hook) => path switch
    {
        0 => P.New_TestConstruct(globals, hook), 1 => P.New_TestConstruct34(globals, hook),
        2 => P.New_TestConstruct37(globals, hook), 3 => P.New_TestConstruct40(globals, hook),
        4 => P.New_TestConstruct43(globals, hook), 5 => P.New_TestConstruct46(globals, hook),
        _ => throw new ArgumentOutOfRangeException(nameof(path))
    };
    static void Self(P owner)
    {
        C(ReferenceEquals(((Recovered_PlayerChild268<P>)owner.HeldForTest(4)!).OwnerAt08.Value, owner) && owner.BorrowView().Child268ReferencesThisOwner, "+268 holds this exact actual prefix owner");
    }
    static M[] Members(P owner) => Enumerable.Range(43, 3).Select(index => (M)owner.HeldForTest(index)!).ToArray();
    static New_PlayerPrefixByte Scalar(ulong value, int index = 0) => new(Kind.Scalar, unchecked((byte)(value >> (8 * index))), null, null, null);
    static New_PlayerPrefixByte SelfByte(int target) => new(Kind.SelfReference, null, null, target, null);
    static New_PlayerPrefixByte Convert(Recovered_Player91048Byte value, int origin) => value.Kind switch
    {
        LeafKind.SelfReference => SelfByte(origin + value.ReferenceOffset!.Value),
        LeafKind.Scalar => new(Kind.Scalar, value.Value, null, null, null), _ => default
    };
    static New_PlayerPrefixByte ExpectedByte(int profile, int offset)
    {
        if (offset >= Extents[profile]) return default;
        New_PlayerPrefixByte result = default;
        foreach (var write in Writes[profile])
            if (offset >= write.Offset && offset < write.Offset + write.Width)
                result = write.Kind == LeafKind.SelfReference ? SelfByte(Offsets[profile] + write.ReferenceOffset!.Value) : Scalar(unchecked((ulong)write.Value), offset - write.Offset);
        return result;
    }
    static object?[] Headers(M member) => [Field(member, "vector"), Field(member, "tree"), Field(member, "circular")];
    static void Released(P owner, int count)
    {
        C(owner.Observe().Stage == New_PlayerPrefixStage.Disposed && owner.Observe().LiveHeldObjects == 0, "all returned actual references drained");
        var releases = owner.CopyExecutedReleases(); C(releases.Length == count, "one successful release per returned object");
        for (int i = 0; i < count; i++) C(releases[i].Ordinal == count - 1 - i && releases[i].PlayerOffset == Calls[count - 1 - i].PlayerOffset, "independent reverse source release order");
        foreach (var release in releases.Where(release => release.Ordinal >= 43)) C(release.Kind == New_PlayerPrefixReleaseKind.ExistingComponentDispose, "new actual leaf runs its existing cleanup");
        owner.Dispose(); C(owner.CopyExecutedReleases().SequenceEqual(releases), "repeat prefix disposal is idempotent");
    }
    static void SourceReads(M member, IEnumerable<Read> expected)
    {
        var reads = expected.ToArray();
        C(member.CopyLatestSourceCleanupReads().SequenceEqual(reads) && member.CopyCleanupSummary().SourceReads == reads.Length && member.CopyCleanupSummary().SourceWrites == 0, "actual source cleanup read prefix with zero native object writes");
    }
    static void ReleasedMember(M member, int profile, int attempts = 1)
    {
        C(member.ObserveLifetime() == new New_Player91048Lifetime(LeafStage.Disposed, false, attempts), "actual leaf lifetime and cleanup attempts");
        C(member.CopyCleanupSummary() == new New_Player91048Cleanup(CleanupReads[profile].Length, 0, new[] { 1, 2, 0 }[profile], false), "five/two/zero source reads and zero writes separate from NEW reference drops");
        SourceReads(member, CleanupReads[profile]);
        C(Headers(member).All(header => header is null) && Value<ulong>(member, "qword00") == 0 && Value<uint>(member, "dword38") == 0 && Value<uint>(member, "dword3c") == 0 && Value<uint>(member, "dword50") == 0 && Value<int>(member, "knownScalars") == 0, "actual headers and inline knownness dropped");
        C(member.SourceConstructionCompleted && member.CopyConstructionWrites().SequenceEqual(Writes[profile]), "completed member provenance survives root disposal");
        R<ObjectDisposedException>(() => member.ObserveRelativeByte(0), "released leaf direct access closes");
        var summary = member.CopyCleanupSummary(); member.Dispose(); C(member.CopyCleanupSummary() == summary && member.ObserveLifetime().CleanupAttempts == attempts, "leaf cleanup is idempotent");
    }
    // The accepted leaf assembly is unchanged and grants no IVT to this suite.
    static readonly Dictionary<M, Action<string, int>> LeafHooks = new();
    static void LeafHook<T>(M member, T point, int index) { if (LeafHooks.TryGetValue(member, out var hook)) hook(point!.ToString()!, index); }
    static void Hook(M member, Action<string, int>? hook)
    {
        var field = PrivateField(member, "Fault");
        if (hook is null) { LeafHooks.Remove(member); field.SetValue(member, null); return; }
        LeafHooks[member] = hook;
        var method = typeof(Program).GetMethod(nameof(LeafHook), BindingFlags.Static | BindingFlags.NonPublic)!.MakeGenericMethod(field.FieldType.GenericTypeArguments[1]);
        field.SetValue(member, Delegate.CreateDelegate(field.FieldType, method));
    }
    static void FixedEntries()
    {
        string[] names = [nameof(P.New_ConstructPrefixAt4d9010), nameof(P.New_Construct34CallPrefixAt4d9010), nameof(P.New_Construct37CallPrefixAt4d9010), nameof(P.New_Construct40CallPrefixAt4d9010), nameof(P.New_Construct43CallPrefixAt4d9010), nameof(P.New_Construct46CallPrefixAt4d9010), nameof(P.New_Construct49CallManagedCleanupPrefixAt4d9010)];
        var factories = typeof(P).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        C(factories.Select(method => method.Name).Order().SequenceEqual(names.Order()) && factories.All(method => method.ReturnType == typeof(P) && method.GetParameters().Length == 1 && method.GetParameters()[0].ParameterType == typeof(New_PlayerMomentumGlobals)), "exact seven fixed factories require one actual globals argument; no public dynamic count");
        C(typeof(P).GetConstructors().Length == 0 && !typeof(P).Assembly.GetExportedTypes().SelectMany(type => type.GetMembers()).Any(member => member.Name.Contains("Ready", StringComparison.OrdinalIgnoreCase)), "no public constructor or invented Ready surface");
        string[] stages = ["Constructing", "PendingMemberAt4d9290", "Disposed", "CleanupIncomplete", "PendingMemberAt4d92a2", "PendingMemberAt4d92d8", "PendingMemberAt4d930e", "PendingMemberAt4d9344", "PendingMemberAt4d937a"];
        C(Enum.GetNames<New_PlayerPrefixStage>().Take(9).SequenceEqual(stages) && Enum.GetValues<New_PlayerPrefixStage>().Take(9).Select(stage => (int)stage).SequenceEqual(Enumerable.Range(0, 9)) && (int)New_PlayerPrefixStage.PendingMemberAt4d937a == 8, "all old stage names and values0-7 preserved; fixed46 pending appended at8");
        C(PlayerPrefixSourceFacts.Calls.Take(46).SequenceEqual(Calls) && Calls.Length == 46, "all46 exact source calls match independent literal evidence");
        for (int path = 0; path < Counts.Length; path++) { int current = path; R<ArgumentNullException>(() => Construct(current, null!), "each fixed factory rejects missing actual globals"); }
        for (int first = 0; first < Counts.Length; first++)
        {
            using var v = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
            var owners = new P[Counts.Length];
            for (int n = 0; n < Counts.Length; n++) { int path = (first + n) % Counts.Length; owners[path] = Construct(path, g); }
            var views = owners.Select(owner => owner.BorrowView()).ToArray();
            for (int path = 0; path < Counts.Length; path++)
            {
                var owner = owners[path]; Self(owner);
                C(owner.Observe() == new New_PlayerPrefixObservation(Stages[path], Counts[path], Calls[Counts[path] - 1].Site, Stops[path], Counts[path], true), "each factory retains its exact fixed stop and pending stage");
                C(Value<object?[]>(owner, "held").Length == Counts[path] && owner.CopyReturnedCalls().SequenceEqual(Calls.Take(Counts[path])), "exact fixed capacity and returned source history");
                C(Enumerable.Range(0, Counts[path]).All(index => owner.HeldForTest(index) is not P && owner.HeldForTest(index) is not New_OwnedPlayer91048Members), "same owner holds members directly, never an old root or cohort wrapper");
                C(ReferenceEquals(Field(owner, "globals"), g) && ReferenceEquals(Field(owner.HeldForTest(29)!, "globals"), g), "root and actual momentum child borrow the exact supplied globals instance");
                C(views[path].StringByteLength == 0 && views[path].ReadGeneralDword(0) == 11 && views[path].ReadRuleDword(0, 24) == 22 && views[path].TryGetWorldRuleIndex(3, out int worldIndex) && worldIndex == 1, "all fixed paths borrow the actual shared globals");
                if (path < 5) C(Offsets.All(offset => views[path].ObserveByte(offset).Kind == Kind.Unknown), "all old fixed stops leave the new suffix unknown");
                foreach (var call in Calls.Take(Counts[path]).Where(call => call.RepresentedExtent > 0))
                    foreach (int offset in new[] { call.PlayerOffset, call.PlayerOffset + call.RepresentedExtent - 1 })
                        C(views[path].ObserveByte(offset) == views[5].ObserveByte(offset), "fixed46 preserves representative accepted first43 byte boundaries for every old path");
            }
            C(g.Observe().LoaderCalls == 1 && g.Observe().AttemptByte == 1 && pool.Observe().InUse == 0 && pool.Observe().LiveArenaBytes == 0 && v.Observe().ActiveFiles == 0, "each fixed factory loads cold once without duplicate warm loads or leaked providers");
            var history = owners[5].CopyReturnedCalls(); history[45] = default;
            C(owners[5].CopyReturnedCalls().SequenceEqual(Calls), "returned source journal is an isolated copy");
            owners[5].Dispose(); Released(owners[5], 46); C(!g.Observe().Disposed, "local prefix disposal preserves actual shared globals owner"); R<ObjectDisposedException>(() => views[5].ObserveByte(0), "disposed46 view closes");
            for (int path = 0; path < 5; path++) { C(views[path].ReadGeneralDword(0) == 11, "older owner remains live after46 disposal"); owners[path].Dispose(); Released(owners[path], Counts[path]); }
            C(g.TryGetWorldRuleIndex(1, out _), "shared globals survive all local owners");
            v.Dispose(); pool.Dispose();
            for (int path = 0; path < Counts.Length; path++) using (var warm = Construct(path, g)) { Self(warm); C(g.Observe().LoaderCalls == 1 && ReferenceEquals(Field(warm.HeldForTest(29)!, "globals"), g), "warm fixed path never reopens disposed providers and retains same globals"); }
            if (first == 0)
                for (int path = 0; path < Counts.Length; path++)
                {
                    long start = GC.GetAllocatedBytesForCurrentThread(); using (var measured = Construct(path, g)) { }
                    allocations[path] = GC.GetAllocatedBytesForCurrentThread() - start;
                    C(allocations[path] < 2_000_000, "diagnostic warm CLR allocation ceiling, not native memory or before/current equality");
                }
        }
    }
    static void NormalSuffix()
    {
        using var v = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
        var owner = P.New_Construct46CallPrefixAt4d9010(g); var root = owner.BorrowView(); Self(owner);
        var members = Members(owner); var views = members.Select(member => member.BorrowView()).ToArray();
        C(Writes.Select(writes => writes.Length).SequenceEqual(new[] { 3, 17, 1 }), "three/seventeen/one independently witnessed constructor writes");
        for (int profile = 0; profile < 3; profile++)
        {
            var member = members[profile];
            C(ReferenceEquals(owner.HeldForTest(43 + profile), member) && member.GetType() == typeof(M) && member.SourceEntry == Entries[profile] && member.SourcePlayerOffset == Offsets[profile] && member.RepresentedExtent == Extents[profile] && member.SourceCleanupEntry == CleanupEntries[profile] && member.NativeSize is null && member.ProvedClassName is null, "actual accepted leaf identity and extent in exact owner slot without inferred class or native size");
            C(member.SourceConstructionCompleted && member.ObserveLifetime() == new New_Player91048Lifetime(LeafStage.Live, true, 0) && member.CopyConstructionWrites().SequenceEqual(Writes[profile]), "actual complete source writes precede returned member publication");
            C(member.CopyCompletedEmptyBaseCalls().Select(call => (call.Site, call.Entry)).SequenceEqual(profile == 1 ? EmptyBaseCalls : []), "actual three empty-base completion identities belong only to second held member");
            for (int offset = 0; offset < Extents[profile] + Gaps[profile]; offset++)
                C(root.ObserveByte(Offsets[profile] + offset) == Convert(views[profile].ObserveRelativeByte(offset), Offsets[profile]) && root.ObserveByte(Offsets[profile] + offset) == ExpectedByte(profile, offset), "every new byte, tree hole and0/4/16-byte placement gap matches independent knownness and same actual leaf");
        }
        C(root.ObserveByte(0x910d0) == default && root.ObserveByte(0x92e90) == default && root.ObserveByte(int.MaxValue) == default && owner.CopyReturnedCalls().All(call => call.Entry != 0xbcd1fc), "next4d937a to bcd1fc/+910d0 remains unexecuted and unknown");
        R<ArgumentOutOfRangeException>(() => root.ObserveByte(-1), "negative observation rejected");
        var vector = Value<Recovered_FreshVectorHeader>(members[0], "vector");
        var tree = Value<Recovered_FreshTreeHeader>(members[1], "tree"); var list = Value<Recovered_FreshCircularHeader>(members[1], "circular");
        C(Headers(members[0]).Count(header => header is not null) == 1 && Headers(members[1]).Count(header => header is not null) == 2 && Headers(members[2]).All(header => header is null), "same direct leaves hold exactly the three actual admitted headers");
        C(vector.SourceConstructorEntry == 0x988a88 && list.SourceConstructorEntry == 0xabf088 && vector.PointerAt00 is null && vector.PointerAt08 is null && vector.PointerAt10 is null && tree.RootAt10 is null && ReferenceEquals(tree.LeftAt18, tree.HeaderAt08) && ReferenceEquals(tree.RightAt20, tree.HeaderAt08) && ReferenceEquals(list.LinkAt00, list.Sentinel) && ReferenceEquals(list.LinkAt08, list.Sentinel), "actual header entries and same-header self references are retained");
        for (int offset = 0x20; offset < 0x30; offset++) C(root.ObserveByte(Offsets[1] + offset) == SelfByte(0x91070), "tree self references map member+10 to player+91070");
        for (int offset = 0x40; offset < 0x50; offset++) C(root.ObserveByte(Offsets[1] + offset) == SelfByte(0x910a0), "circular self references map member+40 to player+910a0");
        var poisoned = new[] { ("qword00", 0, 8, 0xfedcba9876543210UL), ("dword38", 0x38, 4, 0x89abcdefUL), ("dword3c", 0x3c, 4, 0x76543210UL), ("dword50", 0x50, 4, 0xa1b2c3d4UL) };
        foreach (var scalar in poisoned)
        {
            Set(members[1], scalar.Item1, scalar.Item3 == 8 ? (object)scalar.Item4 : unchecked((uint)scalar.Item4));
            for (int i = 0; i < scalar.Item3; i++) C(root.ObserveByte(Offsets[1] + scalar.Item2 + i) == Scalar(scalar.Item4, i) && Convert(views[1].ObserveRelativeByte(scalar.Item2 + i), Offsets[1]) == Scalar(scalar.Item4, i), "existing root and leaf views read same actual scalar storage");
        }
        Set(members[2], "qword00", 0x1020304050607080UL);
        for (int i = 0; i < 8; i++) C(root.ObserveByte(Offsets[2] + i) == Scalar(0x1020304050607080UL, i), "third member routes each actual inline qword byte");
        C(Enumerable.Range(8, 8).Concat(Enumerable.Range(20, 4)).All(offset => root.ObserveByte(Offsets[1] + offset) == default), "tree unwritten holes stay unknown after neighboring scalar poison");
        int[] beforeDrop = new int[3];
        for (int profile = 0; profile < 3; profile++)
        {
            int p = profile; var retained = Headers(members[p]);
            Hook(members[p], (point, _) =>
            {
                if (point != "BeforeDrop") return; beforeDrop[p]++;
                SourceReads(members[p], CleanupReads[p]);
                C(Headers(members[p]).Zip(retained).All(pair => ReferenceEquals(pair.First, pair.Second)), "native cleanup preserves exact actual headers until separate NEW drop");
                if (p == 1) C(Value<ulong>(members[p], "qword00") == 0xfedcba9876543210UL && Value<uint>(members[p], "dword38") == 0x89abcdefU && Value<uint>(members[p], "dword3c") == 0x76543210U && Value<uint>(members[p], "dword50") == 0xa1b2c3d4U, "zero-write source cleanup preserves actual poisoned inline scalars");
                if (p == 2) C(Value<ulong>(members[p], "qword00") == 0x1020304050607080UL, "proved empty source cleanup preserves qword until NEW value drop");
            });
        }
        owner.Dispose(); Released(owner, 46); C(beforeDrop.SequenceEqual(new[] { 1, 1, 1 }), "all three actual accepted member cleanup paths dispatched once");
        C(vector.PointerAt00 is null && vector.PointerAt08 is null && vector.PointerAt10 is null && tree.RootAt10 is null && ReferenceEquals(tree.LeftAt18, tree.HeaderAt08) && ReferenceEquals(tree.RightAt20, tree.HeaderAt08) && ReferenceEquals(list.LinkAt00, list.Sentinel) && ReferenceEquals(list.LinkAt08, list.Sentinel), "external header references expose zero source destructor writes");
        for (int profile = 0; profile < 3; profile++) { ReleasedMember(members[profile], profile); Hook(members[profile], null); int p = profile; R<ObjectDisposedException>(() => views[p].ObserveRelativeByte(0), "retained actual member view closes after root cleanup"); }
        R<ObjectDisposedException>(() => root.ObserveByte(Offsets[0]), "retained46 root view closes");
    }
    static void Boundaries()
    {
        var points = new List<(Point, int)>();
        for (int i = 0; i < 46; i++) { points.Add((Point.BeforeCall, i)); points.Add((Point.AfterCall, i)); }
        points.Add((Point.AfterPlayerVptr, 0)); points.Add((Point.BeforePublish, 46));
        C(points.Count == 2 * 46 + 2, "46 before +46 after +vptr +publication gives94 boundaries");
        foreach (var (point, index) in points)
        {
            using var v = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
            var error = new Exception("46-boundary"); P? captured = null; New_PlayerPrefixView? view = null; M[] members = []; int completed = -1;
            var actual = R<Exception>(() => P.New_TestConstruct46(g, (owner, at, i) =>
            {
                if (at == Point.BeforeCall && i == 1) C(owner.Observe().PlayerVptrWritten, "derived vptr already written before second actual call");
                if (at == Point.AfterCall && i == 0) C(!owner.Observe().PlayerVptrWritten, "actual base returns before derived vptr write");
                if (at != point || i != index) return;
                captured = owner; view = owner.BorrowView(); completed = owner.Observe().ReturnedCalls;
                C(owner.Observe().Stage == (point == Point.BeforePublish ? New_PlayerPrefixStage.PendingMemberAt4d937a : New_PlayerPrefixStage.Constructing), "constructing until fixed46 publication boundary");
                C(owner.CopyReturnedCalls().SequenceEqual(Calls.Take(completed)), "fault exposes exactly returned source prefix");
                if (completed >= 5) Self(owner);
                C(Enumerable.Range(completed, 46 - completed).All(j => owner.HeldForTest(j) is null), "later actual factories have no returned state");
                members = Enumerable.Range(43, 3).Select(j => owner.HeldForTest(j)).OfType<M>().ToArray();
                throw error;
            }), "fixed46 operation boundary failure"); faults++; constructionBoundaries++;
            C(ReferenceEquals(actual, error) && completed == (point == Point.BeforeCall ? index : point == Point.AfterCall ? index + 1 : point == Point.AfterPlayerVptr ? 1 : 46), "same operation error after cleanup of exactly returned actual calls");
            Released(captured!, completed); R<ObjectDisposedException>(() => view!.ObserveByte(0), "failed operation closes retained root view");
            for (int profile = 0; profile < members.Length; profile++) ReleasedMember(members[profile], profile);
            C(g.Observe().AttemptByte == (completed >= 30 ? 1 : 0) && g.Observe().LoaderCalls == (completed >= 30 ? 1 : 0) && pool.Observe().InUse == 0 && pool.Observe().LiveArenaBytes == 0 && v.Observe().ActiveFiles == 0, "real shared gate occurs at call29 and providers drain at every boundary");
        }
        C(constructionBoundaries == 94, "all94 exposed fixed46 operation boundaries faulted");
    }
    static void Retained(P owner, M[] members, int[] failed)
    {
        C(owner.Observe().Stage == New_PlayerPrefixStage.CleanupIncomplete && owner.Observe().LiveHeldObjects == failed.Length, "root retains only actual failed member owners");
        C(owner.CopyExecutedReleases().Select(release => release.Ordinal).SequenceEqual(Enumerable.Range(0, 46).Reverse().Except(failed)), "all other members really drain in source reverse order around failures");
        for (int index = 0; index < 46; index++) C(failed.Contains(index) ? ReferenceEquals(owner.HeldForTest(index), members[index - 43]) : owner.HeldForTest(index) is null, "same retained owner in exact failed slot; every other slot dropped");
        foreach (int index in failed) C(members[index - 43].ObserveLifetime().Stage == LeafStage.CleanupIncomplete, "actual retained leaf closes access after failure");
        R<ObjectDisposedException>(() => owner.BorrowView(), "failed root cannot create new views");
    }
    static void CompletedRetry(P owner, IEnumerable<int> expected)
    {
        C(owner.Observe().Stage == New_PlayerPrefixStage.Disposed && owner.Observe().LiveHeldObjects == 0 && owner.CopyExecutedReleases().Select(release => release.Ordinal).SequenceEqual(expected), "explicit retry drains only retained actual owners in reverse order");
        var releases = owner.CopyExecutedReleases();
        C(releases.Length == 46 && releases.Select(release => release.Ordinal).Distinct().Count() == 46 && releases.All(release => release.PlayerOffset == Calls[release.Ordinal].PlayerOffset), "retry never repeats or invents any successful release");
        owner.Dispose(); C(owner.CopyExecutedReleases().SequenceEqual(releases), "final successful disposal is idempotent");
    }
    static void RefusePoison(New_PlayerMomentumGlobals globals, int profile, string headerField, string actualField, Func<object, object?> poison, Read[] expectedReads)
    {
        var owner = P.New_Construct46CallPrefixAt4d9010(globals); var root = owner.BorrowView(); var members = Members(owner);
        var member = members[profile]; var view = member.BorrowView(); var header = Field(member, headerField)!;
        var references = Headers(member); var original = Field(header, actualField); var replacement = poison(header);
        var older = Enumerable.Range(40, 3).Select(index => (Recovered_Player90ec8Member)owner.HeldForTest(index)!).ToArray();
        Set(header, actualField, replacement);
        var changed = headerField switch
        {
            "vector" => (actualField == Backing("PointerAt00") ? 0 : actualField == Backing("PointerAt08") ? 8 : 16, 8, false),
            "circular" => (actualField == "linkAt00" ? 64 : 72, 8, false),
            _ => (actualField == Backing("RootAt10") ? 24 : actualField == "leftAt18" ? 32 : actualField == "rightAt20" ? 40 : actualField == Backing("CountAt28") ? 48 : 16,
                actualField == Backing("DwordAt08") ? 4 : 8, actualField == Backing("CountAt28") || actualField == Backing("DwordAt08"))
        };
        for (int i = 0; i < changed.Item2; i++)
        {
            New_PlayerPrefixByte expected = changed.Item3 ? Scalar(1, i) : default;
            C(root.ObserveByte(Offsets[profile] + changed.Item1 + i) == expected && Convert(view.ObserveRelativeByte(changed.Item1 + i), Offsets[profile]) == expected, "retained live root and leaf views route actual poisoned header storage instead of journal replay");
        }
        var keeper = R<New_PlayerPrefixCleanupException>(owner.Dispose, "actual nonfresh header cleanup refusal"); faults++; actualHeaderPoisonCases++;
        C(ReferenceEquals(Field(keeper, "owner"), owner) && keeper.InnerException is InvalidOperationException error && error.Message.Contains("NEW", StringComparison.Ordinal), "cleanup keeper retains same root and explicit bounded fresh-scope refusal");
        Retained(owner, members, [43 + profile]);
        C(Headers(member).Zip(references).All(pair => ReferenceEquals(pair.First, pair.Second)) && Equals(Field(header, actualField), replacement), "guard refusal retains same poisoned actual headers without repair");
        C(member.ObserveLifetime() == new New_Player91048Lifetime(LeafStage.CleanupIncomplete, true, 1) && member.CopyCleanupSummary().NewDroppedReferences == 0 && !member.CopyCleanupSummary().NewPartialFailureCleanup, "root cleanup refusal retains completed member without invented partial construction or NEW drops");
        SourceReads(member, expectedReads);
        foreach (int other in Enumerable.Range(0, 3).Where(index => index != profile)) ReleasedMember(members[other], other);
        C(older.All(m => m.ObserveLifetime().Stage == New_Player90ec8Stage.Disposed), "older accepted direct owners really drain despite new vector/list/tree guard");
        R<ObjectDisposedException>(() => root.ObserveByte(Offsets[profile]), "retained root view closes on refusal");
        R<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "retained failed leaf view closes on refusal");
        var before = owner.CopyExecutedReleases(); var retry = R<New_PlayerPrefixCleanupException>(keeper.New_RetryCleanup, "unrepaired same actual header refuses explicit retry"); faults++;
        C(ReferenceEquals(Field(retry, "owner"), owner) && retry.InnerException is InvalidOperationException && owner.CopyExecutedReleases().SequenceEqual(before) && Equals(Field(header, actualField), replacement) && member.ObserveLifetime().CleanupAttempts == 2, "explicit retry retains actual poison and never repeats prior successful releases");
        SourceReads(member, expectedReads);
        Set(header, actualField, original); // Restore only this test's deliberate poison; production repairs nothing.
        keeper.New_RetryCleanup(); keeper.New_RetryCleanup();
        CompletedRetry(owner, before.Select(release => release.Ordinal).Concat(new[] { 43 + profile })); ReleasedMember(member, profile, 3);
        C(globals.TryGetWorldRuleIndex(1, out _), "same actual shared globals survive each fresh-scope refusal and retry");
    }
    static void ActualHeadersAndOrderedGuards()
    {
        using var v = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var globals = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
        using var foreignOwner = P.New_Construct46CallPrefixAt4d9010(globals); var foreign = Members(foreignOwner)[1];
        var foreignList = Value<Recovered_FreshCircularHeader>(foreign, "circular"); var foreignTree = Value<Recovered_FreshTreeHeader>(foreign, "tree");
        RefusePoison(globals, 0, "vector", Backing("PointerAt08"), _ => new object(), [CleanupReads[0][0] with { Value = RK.Other }, CleanupReads[0][1]]);
        RefusePoison(globals, 0, "vector", Backing("PointerAt00"), _ => new object(), [CleanupReads[0][0], CleanupReads[0][1] with { Value = RK.Other }]);
        RefusePoison(globals, 0, "vector", Backing("PointerAt10"), _ => new object(), [CleanupReads[0][0], CleanupReads[0][1], CleanupReads[0][2] with { Value = RK.Other }, CleanupReads[0][3], CleanupReads[0][4]]);
        RefusePoison(globals, 1, "circular", "linkAt00", _ => null, [CleanupReads[1][0] with { Value = RK.Null }]);
        RefusePoison(globals, 1, "circular", "linkAt00", _ => foreignList.Sentinel, [CleanupReads[1][0] with { Value = RK.Other }]);
        RefusePoison(globals, 1, "circular", "linkAt08", _ => null, [CleanupReads[1][0]]);
        RefusePoison(globals, 1, "circular", "linkAt08", _ => foreignList.Sentinel, [CleanupReads[1][0]]);
        RefusePoison(globals, 1, "tree", Backing("RootAt10"), _ => foreignTree.HeaderAt08, [CleanupReads[1][0], CleanupReads[1][1] with { Value = RK.Other }]);
        RefusePoison(globals, 1, "tree", "leftAt18", _ => null, CleanupReads[1]);
        RefusePoison(globals, 1, "tree", "rightAt20", _ => foreignTree.HeaderAt08, CleanupReads[1]);
        RefusePoison(globals, 1, "tree", Backing("CountAt28"), _ => 1UL, CleanupReads[1]);
        RefusePoison(globals, 1, "tree", Backing("DwordAt08"), _ => 1, CleanupReads[1]);
        C(actualHeaderPoisonCases == 12, "twelve actual header poison integrations cover source predicates and NEW guards");
        for (int mutateAfter = 1; mutateAfter <= 3; mutateAfter++)
        {
            int after = mutateAfter; var owner = P.New_Construct46CallPrefixAt4d9010(globals); var members = Members(owner);
            var held = Value<Recovered_FreshVectorHeader>(members[0], "vector"); var marker = new object();
            Hook(members[0], (point, index) => { if (point == "CleanupRead" && index == after) Set(held, Backing("PointerAt00"), marker); });
            var keeper = R<New_PlayerPrefixCleanupException>(owner.Dispose, "later actual vector begin read sees intervening poison through root cleanup"); faults++;
            C(keeper.InnerException is InvalidOperationException, "actual repeated source-read guard retains root owner"); Retained(owner, members, [43]);
            var expected = CleanupReads[0].ToArray(); for (int i = Math.Max(3, after + 1); i < expected.Length; i++) expected[i] = expected[i] with { Value = RK.Other };
            SourceReads(members[0], expected); var before = owner.CopyExecutedReleases();
            Hook(members[0], null); Set(held, Backing("PointerAt00"), null); // Restore only this test's poison.
            keeper.New_RetryCleanup(); CompletedRetry(owner, before.Select(release => release.Ordinal).Concat(new[] { 43 })); ReleasedMember(members[0], 0, 2);
        }
    }
    static void LeafCleanupBoundaries()
    {
        using var v = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var globals = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
        for (int profile = 0; profile < 3; profile++)
        {
            var points = Enumerable.Range(0, CleanupReads[profile].Length).Select(index => (Point: "CleanupRead", Index: index)).Append(("BeforeDrop", 0));
            foreach (var target in points)
            {
                int p = profile; var owner = P.New_Construct46CallPrefixAt4d9010(globals); var root = owner.BorrowView(); var members = Members(owner);
                var retained = Headers(members[p]); var view = members[p].BorrowView(); var marker = new Exception("actual leaf cleanup boundary " + profile + "/" + target); bool fired = false;
                Hook(members[p], (point, index) => { if ((point, index) == target && !fired) { fired = true; throw marker; } });
                var keeper = R<New_PlayerPrefixCleanupException>(owner.Dispose, "accepted leaf callback failure through actual root cleanup"); faults++; cleanupBoundaries++;
                C(fired && ReferenceEquals(keeper.InnerException, marker) && ReferenceEquals(Field(keeper, "owner"), owner), "root keeper preserves exact existing member cleanup failure");
                Retained(owner, members, [43 + p]);
                C(Headers(members[p]).Zip(retained).All(pair => ReferenceEquals(pair.First, pair.Second)), "failure retains actual returned headers before NEW drop");
                SourceReads(members[p], CleanupReads[p].Take(target.Item1 == "BeforeDrop" ? CleanupReads[p].Length : target.Item2 + 1));
                R<ObjectDisposedException>(() => root.ObserveByte(0), "failed root cleanup closes existing root view"); R<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "failed member cleanup closes existing direct view");
                var before = owner.CopyExecutedReleases(); keeper.New_RetryCleanup();
                CompletedRetry(owner, before.Select(release => release.Ordinal).Concat(new[] { 43 + p })); ReleasedMember(members[p], p, 2); Hook(members[p], null);
                foreach (int other in Enumerable.Range(0, 3).Where(index => index != p)) ReleasedMember(members[other], other);
            }
        }
        C(cleanupBoundaries == 10, "all ten existing source-read and before-drop member cleanup boundaries exercised through root");
    }
    static void ReleaseCallbacks()
    {
        using var v = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
        foreach (int target in new[] { 43, 44, 45 })
        {
            var owner = P.New_Construct46CallPrefixAt4d9010(g); var members = Members(owner); var view = owner.BorrowView(); var marker = new Exception("after actual suffix release " + target);
            owner.Fault = (_, point, index) => { if (point == Point.AfterRelease && index == target) throw marker; };
            C(ReferenceEquals(R<Exception>(owner.Dispose, "suffix after-release callback failure"), marker), "released callback preserves exact original error"); faults++; releaseBoundaries++;
            Released(owner, 46);
            for (int profile = 0; profile < 3; profile++) ReleasedMember(members[profile], profile);
            R<ObjectDisposedException>(() => view.ObserveByte(0), "post-release callback failure closes view after full drain");
            C(g.TryGetWorldRuleIndex(1, out _), "shared owner survives actual release callback failure");
        }
        C(releaseBoundaries == 3, "all three added suffix after-release callbacks faulted");
    }
    static void OperationAndCleanupFailures()
    {
        using var v = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
        var operation = new Exception("46 before publication"); var afterRelease = new Exception("45 after actual release"); var beforeDrop = new Exception("44 before actual drop");
        P? captured = null; M[] members = []; Recovered_FreshVectorHeader? vector = null; object?[] retainedHeaders = [];
        New_PlayerPrefixView? root = null; Recovered_Player91048View[] views = []; bool dropFailed = false;
        var aggregate = R<AggregateException>(() => P.New_TestConstruct46(g, (owner, point, index) =>
        {
            if (point == Point.AfterRelease && index == 45) throw afterRelease;
            if (point != Point.BeforePublish) return;
            captured = owner; members = Members(owner); root = owner.BorrowView(); views = members.Select(member => member.BorrowView()).ToArray();
            vector = Value<Recovered_FreshVectorHeader>(members[0], "vector"); Set(vector, Backing("PointerAt10"), new object());
            retainedHeaders = Headers(members[1]); Set(members[1], "qword00", 0x123456789abcdef0UL);
            Hook(members[1], (at, _) => { if (at == "BeforeDrop" && !dropFailed) { dropFailed = true; throw beforeDrop; } });
            throw operation;
        }), "operation plus root callback, existing leaf callback and actual vector cleanup refusal"); faults++;
        C(aggregate.InnerExceptions.Count == 2 && ReferenceEquals(aggregate.InnerExceptions[0], operation) && aggregate.InnerExceptions[1] is New_PlayerPrefixCleanupException, "failed constructor retains operation first followed by actual root cleanup keeper");
        var keeper = (New_PlayerPrefixCleanupException)aggregate.InnerExceptions[1]; var failed = captured!;
        C(ReferenceEquals(Field(keeper, "owner"), failed) && keeper.InnerException is AggregateException errors && errors.InnerExceptions.Count == 3 && ReferenceEquals(errors.InnerExceptions[0], afterRelease) && ReferenceEquals(errors.InnerExceptions[1], beforeDrop) && errors.InnerExceptions[2] is InvalidOperationException, "nested cleanup errors preserve reverse45/44/43 order and exception identities");
        Retained(failed, members, [43, 44]); ReleasedMember(members[2], 2);
        var vectorReads = CleanupReads[0].ToArray(); vectorReads[2] = vectorReads[2] with { Value = RK.Other };
        SourceReads(members[0], vectorReads); SourceReads(members[1], CleanupReads[1]);
        C(ReferenceEquals(Field(members[0], "vector"), vector) && vector!.PointerAt10 is not null && Headers(members[1]).Zip(retainedHeaders).All(pair => ReferenceEquals(pair.First, pair.Second)) && Value<ulong>(members[1], "qword00") == 0x123456789abcdef0UL && members[1].CopyCleanupSummary().NewDroppedReferences == 0, "retained same actual owners preserve zero-write source cleanup and failed NEW drop");
        R<ObjectDisposedException>(() => root!.ObserveByte(0), "operation and cleanup failure closes retained root view");
        foreach (var view in views) R<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "released and retained actual leaf views all close");
        var prior = failed.CopyExecutedReleases();
        var retry = R<New_PlayerPrefixCleanupException>(keeper.New_RetryCleanup, "retry drains retained44 but refuses unrepaired vector43"); faults++;
        C(ReferenceEquals(Field(retry, "owner"), failed) && retry.InnerException is InvalidOperationException && failed.Observe().LiveHeldObjects == 1 && ReferenceEquals(failed.HeldForTest(43), members[0]) && failed.HeldForTest(44) is null && failed.CopyExecutedReleases().Select(release => release.Ordinal).SequenceEqual(prior.Select(release => release.Ordinal).Concat(new[] { 44 })), "explicit retry continues around remaining failure and releases successful retained member once");
        SourceReads(members[0], vectorReads); C(members[0].ObserveLifetime().CleanupAttempts == 2 && vector!.PointerAt10 is not null, "unrepaired actual vector remains retained after second attempt");
        ReleasedMember(members[1], 1, 2); Hook(members[1], null);
        Set(vector!, Backing("PointerAt10"), null); // Explicit restoration of this test's poison only.
        keeper.New_RetryCleanup(); keeper.New_RetryCleanup();
        CompletedRetry(failed, prior.Select(release => release.Ordinal).Concat(new[] { 44, 43 })); ReleasedMember(members[0], 0, 3);
        C(g.TryGetWorldRuleIndex(1, out _), "same actual shared globals survive constructor and nested cleanup errors");
    }
    static Action<string>? poolHook;
    static void PoolHook<T>(string at, T unused) => poolHook?.Invoke(at);
    static void Hook(Recovered_KIniRecycle pool, Action<string>? hook)
    {
        poolHook = hook; var field = PrivateField(pool, "Fault"); var method = typeof(Program).GetMethod(nameof(PoolHook), BindingFlags.Static | BindingFlags.NonPublic)!.MakeGenericMethod(field.FieldType.GenericTypeArguments[1]);
        field.SetValue(pool, hook is null ? null : Delegate.CreateDelegate(field.FieldType, method));
    }
    static void SharedState()
    {
        // Each fixed public path is also the cold Missing path once, then every other path borrows it warm.
        for (int firstPath = 0; firstPath < Counts.Length; firstPath++)
        {
            using var v = Vfs(null); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
            using var first = Construct(firstPath, g);
            for (int path = 0; path < Counts.Length; path++)
            {
                using var owner = Construct(path, g); Self(owner);
                C(owner.Observe().ReturnedCalls == Counts[path] && owner.Observe().Stage == Stages[path] && g.Observe().AttemptByte == 1 && g.Observe().LoaderCalls == 1 && g.Observe().LastFileLoadReturnedNull == true && ReferenceEquals(Field(owner.HeldForTest(29)!, "globals"), g), "Missing normal return preserves all six fixed stops and one actual shared load attempt");
            }
            C(pool.Observe().InUse == 0 && pool.Observe().LiveArenaBytes == 0 && v.Observe().ActiveFiles == 0, "Missing providers drain before each fixed prefix returns");
        }
        for (int path = 0; path < Counts.Length; path++)
        {
            using var provider = Vfs(Sample()); using var recycle = new Recovered_KIniRecycle(); using var globals = New_PlayerMomentumGlobals.New_ConstructFresh(provider, recycle);
            bool armed = false, fired = false; var error = new Exception("actual INI Release for fixed" + Counts[path]); P? ownerAtFailure = null;
            Hook(recycle, at => { if (at == "after-parse") armed = true; if (armed && !fired && at == "after-count-zero") { fired = true; throw error; } });
            var actual = R<Exception>(() => ConstructTest(path, globals, (owner, _, _) => ownerAtFailure = owner), "real shared INI Release failure before new suffix for every fixed path"); faults++; Hook(recycle, null);
            C(fired && ReferenceEquals(error, actual) && ownerAtFailure!.Observe().ReturnedCalls == 29 && ownerAtFailure.Observe().LiveHeldObjects == 0 && globals.Observe().AttemptByte == 0 && globals.Observe().LoaderCalls == 1 && globals.ObserveRules().Rules == 2 && recycle.Observe().InUse == 0 && recycle.Observe().LiveArenaBytes == 0 && provider.Observe().ActiveFiles == 0, "real Release failure drains local prefix/providers and retains actual partial shared rules");
            Released(ownerAtFailure!, 29);
            using var retry = Construct(path, globals); Self(retry);
            C(globals.ObserveRules().Rules == 4 && globals.Observe().LoaderCalls == 2 && globals.Observe().AttemptByte == 1 && globals.TryGetWorldRuleIndex(1, out int index) && index == 2 && retry.Observe().ReturnedCalls == Counts[path] && retry.Observe().Stage == Stages[path] && ReferenceEquals(Field(retry.HeldForTest(29)!, "globals"), globals), "same-globals explicit retry appends rules and completes each exact fixed stop");
            using var full = P.New_Construct46CallPrefixAt4d9010(globals); var view = full.BorrowView(); var retriedView = retry.BorrowView(); globals.Dispose();
            C(view.ObserveByte(0x871b4).Value == 10 && view.ObserveByte(Offsets[0]) == Scalar(0) && view.ObserveByte(Offsets[1]) == Scalar(0) && view.ObserveByte(Offsets[1] + 8) == default && view.ObserveByte(Offsets[1] + 32) == SelfByte(0x91070) && view.ObserveByte(Offsets[2]) == Scalar(0) && retriedView.ObserveByte(0x871b4).Value == 10, "shared owner disposal preserves actual local storage of every fixed prefix");
            R<ObjectDisposedException>(() => view.ReadGeneralDword(0), "fixed46 borrowed globals lifetime guard"); R<ObjectDisposedException>(() => retriedView.ReadRuleDword(0, 0), "each other retried fixed prefix borrowed globals lifetime guard");
        }
    }
    static void Real(string settings, string oracle, string output)
    {
        var bytes = File.ReadAllBytes(settings); C(System.Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() == "3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0", "original settings input identity");
        var pak = new Recovered_KapkArchive(bytes); using var v = New_ClosedGsVfs.New_Construct(new[] { new Recovered_PakMount(0, "settings_s.pak", pak) }, []); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
        using var owner = P.New_Construct46CallPrefixAt4d9010(g); Self(owner); var view = owner.BorrowView(); using var json = JsonDocument.Parse(File.ReadAllBytes(oracle));
        C(json.RootElement.GetProperty("RuleDwords").GetArrayLength() == 16 && json.RootElement.GetProperty("Bindings").GetArrayLength() == 464, "independent original oracle has16 rules and464 bindings");
        for (int i = 0; i < 16; i++) for (int k = 0; k < 14; k++) C(view.ReadRuleDword(i, k * 4) == json.RootElement.GetProperty("RuleDwords")[i][k].GetInt32(), "original settings all sixteen rule values");
        foreach (var binding in json.RootElement.GetProperty("Bindings").EnumerateArray()) C(view.TryGetWorldRuleIndex(binding.GetProperty("Id").GetInt32(), out int found) && found == binding.GetProperty("ActualIndex").GetInt32(), "original settings all464 world bindings");
        C(owner.Observe().ReturnedCalls == 46 && owner.Observe().Stage == New_PlayerPrefixStage.PendingMemberAt4d937a && owner.Observe().NextCallSite == 0x4d937a && g.ObserveRules().Rules == 16 && g.ObserveRules().MappedWorldIds == 464 && pool.Observe().InUse == 0 && pool.Observe().LiveArenaBytes == 0 && v.Observe().ActiveFiles == 0, "real provider cleanup precedes fixed46 publication");
        var report = new { Profile = "NEW same owner fixed first46 calls", Calls = 46, LastCall = "4d9368", PendingCall = "4d937a", PendingEntry = "bcd1fc", PendingOffset = "910d0", Attempt = g.Observe().AttemptByte, LoaderCalls = g.Observe().LoaderCalls, Rules = g.ObserveRules().Rules, Bindings = 464, Assertions = checks, ManagedFailures = faults, OperationBoundaries = constructionBoundaries, NewReleaseCallbacks = releaseBoundaries, MemberCleanupBoundaries = cleanupBoundaries, ActualHeaderPoisonCases = actualHeaderPoisonCases, WarmClrAllocations = allocations, InventoryReductionFromComposition = 0, PlayerMaterialized = false, OriginalElfExecuted = false };
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!); File.WriteAllText(output, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }) + "\n");
    }
    static void Main(string[] args)
    {
        if (args.Length != 3) throw new ArgumentException("settings, oracle, output");
        FixedEntries(); NormalSuffix(); Boundaries(); ActualHeadersAndOrderedGuards(); LeafCleanupBoundaries(); ReleaseCallbacks(); OperationAndCleanupFailures(); SharedState(); Real(args[0], args[1], args[2]);
        Console.WriteLine($"PASS: {checks} assertions; {faults} managed failures; {constructionBoundaries} fixed46 operation boundaries; fixed33/34/37/40/43/46 same owner; warm CLR allocations={string.Join(",", allocations)}");
    }
}
