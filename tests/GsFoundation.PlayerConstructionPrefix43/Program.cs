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
using M = Jianxia2.Server.GS.Actors.Recovered_Player90ec8Member;
using LeafKind = Jianxia2.Server.GS.Actors.Recovered_Player90ec8ByteKind;
using LeafStage = Jianxia2.Server.GS.Actors.New_Player90ec8Stage;
using W = Jianxia2.Server.GS.Actors.Recovered_Player90ec8Write;
using Read = Jianxia2.Server.GS.Actors.Recovered_Player90ec8Read;

static class Program
{
    static int checks, faults, constructionBoundaries, releaseBoundaries;
    static readonly long[] allocations = new long[5];
    static readonly int[] Counts = [33, 34, 37, 40, 43];
    static readonly New_PlayerPrefixStage[] Stages = [New_PlayerPrefixStage.PendingMemberAt4d9290, New_PlayerPrefixStage.PendingMemberAt4d92a2, New_PlayerPrefixStage.PendingMemberAt4d92d8, New_PlayerPrefixStage.PendingMemberAt4d930e, New_PlayerPrefixStage.PendingMemberAt4d9344];
    static readonly int[] Stops = [0x4d9290, 0x4d92a2, 0x4d92d8, 0x4d930e, 0x4d9344];
    static readonly int[] Offsets = [0x90ec8, 0x90fc8, 0x91008];
    static readonly int[] Entries = [0x92dba8, 0x4f2b8a, 0x93c30c];
    static readonly int[] Extents = [244, 16, 56];
    static readonly int[] Gaps = [12, 48, 8];
    static readonly int[] CleanupEntries = [0x92dbf6, 0x4f2ba6, 0x93c32e];
    // Independent literals from accepted prefix40 and cohort90ec8 evidence, not production facts.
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
    ];
    static readonly W[][] Writes =
    [
        [new(0x92dbc5, 0, 160, LeafKind.Scalar, 0), new(0x92dbe1, 160, 80, LeafKind.Scalar, 0), new(0x92dbea, 240, 4, LeafKind.Scalar, 0)],
        [new(0x4f2ba1, 0, 8, LeafKind.SymbolicVtable, 0x1c20d50)],
        [new(0x93c318, 40, 8, LeafKind.Scalar, 0), new(0x93c324, 48, 8, LeafKind.Scalar, 0)]
    ];
    static readonly W[][] CleanupWrites =
    [
        [new(0x92dc2d, 0, 160, LeafKind.Scalar, 0), new(0x92dcb5, 240, 4, LeafKind.Scalar, 0)],
        [new(0x4f2bc1, 0, 8, LeafKind.SymbolicVtable, 0x1c20d50), new(0x4f2bc8, 8, 8, LeafKind.Scalar, 0)],
        []
    ];
    static readonly Read[][] CleanupReads = [[new(0x92dca1, 240, 4, 0)], [], []];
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
    static New_ClosedGsVfs Vfs(byte[]? bytes) => New_ClosedGsVfs.New_Construct([], bytes is null ? [] : new[] { new New_LooseNamespaceFile(New_OwnedMomentumGeneralRule.OriginalPath.ToArray(), bytes, "43-prefix-fixture") });
    static P Construct(int path, New_PlayerMomentumGlobals globals) => path switch
    {
        0 => P.New_ConstructPrefixAt4d9010(globals), 1 => P.New_Construct34CallPrefixAt4d9010(globals),
        2 => P.New_Construct37CallPrefixAt4d9010(globals), 3 => P.New_Construct40CallPrefixAt4d9010(globals),
        4 => P.New_Construct43CallPrefixAt4d9010(globals), _ => throw new ArgumentOutOfRangeException(nameof(path))
    };
    static void Self(P owner) => C(ReferenceEquals(((Recovered_PlayerChild268<P>)owner.HeldForTest(4)!).OwnerAt08.Value, owner) && owner.BorrowView().Child268ReferencesThisOwner, "+268 holds this exact actual prefix owner");
    static M[] Members(P owner) => Enumerable.Range(40, 3).Select(index => (M)owner.HeldForTest(index)!).ToArray();
    static New_PlayerPrefixByte Scalar(ulong value, int index = 0) => new(Kind.Scalar, unchecked((byte)(value >> (8 * index))), null, null, null);
    static New_PlayerPrefixByte Vtable(int address = 0x1c20d50) => new(Kind.SymbolicVtable, null, address, null, "_ZTV11KAntiBotMan+16");
    static New_PlayerPrefixByte Convert(Recovered_Player90ec8Byte value) => value.Kind switch
    {
        LeafKind.SymbolicVtable => new(Kind.SymbolicVtable, null, value.Address, null, value.Symbol),
        LeafKind.Scalar => new(Kind.Scalar, value.Value, null, null, null), _ => default
    };
    static New_PlayerPrefixByte ExpectedByte(int profile, int offset)
    {
        if (offset >= Extents[profile]) return default;
        return profile switch { 0 => Scalar(0), 1 => offset < 8 ? Vtable() : default, 2 => offset < 40 ? default : Scalar(0), _ => throw new ArgumentOutOfRangeException(nameof(profile)) };
    }
    static void Released(P owner, int count)
    {
        C(owner.Observe().Stage == New_PlayerPrefixStage.Disposed && owner.Observe().LiveHeldObjects == 0, "all returned actual references drained");
        var releases = owner.CopyExecutedReleases(); C(releases.Length == count, "one successful release per returned object");
        for (int i = 0; i < count; i++) C(releases[i].Ordinal == count - 1 - i && releases[i].PlayerOffset == Calls[count - 1 - i].PlayerOffset, "independent reverse source release order");
        foreach (var release in releases.Where(release => release.Ordinal >= 40)) C(release.Kind == New_PlayerPrefixReleaseKind.ExistingComponentDispose, "new actual leaf runs its existing cleanup");
        owner.Dispose(); C(owner.CopyExecutedReleases().SequenceEqual(releases), "repeat prefix disposal is idempotent");
    }
    static void ReleasedMember(M member, int profile, int attempts = 1, byte[]? raw = null)
    {
        C(member.ObserveLifetime() == new New_Player90ec8Lifetime(LeafStage.Disposed, false, attempts), "actual leaf lifetime and cleanup attempts");
        C(member.CopyCleanupSummary() == new New_Player90ec8Cleanup(CleanupReads[profile].Length, CleanupWrites[profile].Length, profile == 0 ? 240 : 0, profile == 0 ? 1 : 0, false), "source effects separate from NEW physical clear/drop");
        C(member.CopyLatestSourceCleanupWrites().SequenceEqual(CleanupWrites[profile]) && member.CopyLatestSourceCleanupReads().SequenceEqual(CleanupReads[profile]), "exact independent final source cleanup traces");
        C(Field(member, "raw") is null && Field(member, "vptr") is null && Value<ulong>(member, "word08") == 0 && Value<ulong>(member, "word28") == 0 && Value<ulong>(member, "word30") == 0, "actual storage cleared and dropped");
        C(Value<int>(member, "knownSegments") == 0 && !Value<bool>(member, "countKnown") && !Value<bool>(member, "word08Known") && !Value<bool>(member, "word28Known") && !Value<bool>(member, "word30Known"), "released leaf retains no fabricated knownness");
        if (raw is not null) C(raw.Length == 240 && raw.All(value => value == 0), "actual retained 240-byte allocation physically cleared");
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
        C(Enum.GetValues<New_PlayerPrefixStage>().Take(8).Select(stage => (int)stage).SequenceEqual(Enumerable.Range(0, 8)) && (int)New_PlayerPrefixStage.Constructing == 0 && (int)New_PlayerPrefixStage.PendingMemberAt4d9290 == 1 && (int)New_PlayerPrefixStage.Disposed == 2 && (int)New_PlayerPrefixStage.CleanupIncomplete == 3 && (int)New_PlayerPrefixStage.PendingMemberAt4d92a2 == 4 && (int)New_PlayerPrefixStage.PendingMemberAt4d92d8 == 5 && (int)New_PlayerPrefixStage.PendingMemberAt4d930e == 6 && (int)New_PlayerPrefixStage.PendingMemberAt4d9344 == 7, "old stages0-6 preserved; pending43 appended at7");
        C(PlayerPrefixSourceFacts.Calls.Take(43).SequenceEqual(Calls), "all43 exact source calls match independent evidence");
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
                C(Enumerable.Range(0, Counts[path]).All(index => owner.HeldForTest(index) is not P && owner.HeldForTest(index) is not New_OwnedPlayer90ec8Members), "same owner holds members directly, never an old root or cohort wrapper");
                C(views[path].StringByteLength == 0 && views[path].ReadGeneralDword(0) == 11 && views[path].ReadRuleDword(0, 24) == 22 && views[path].TryGetWorldRuleIndex(3, out int worldIndex) && worldIndex == 1, "all fixed paths borrow the actual shared globals");
                if (path < 4) C(Offsets.All(offset => views[path].ObserveByte(offset).Kind == Kind.Unknown), "all old fixed stops leave the new suffix unknown");
            }
            C(g.Observe().LoaderCalls == 1 && g.Observe().AttemptByte == 1 && pool.Observe().InUse == 0 && pool.Observe().LiveArenaBytes == 0 && v.Observe().ActiveFiles == 0, "each fixed factory can load cold without duplicate warm loads or leaked providers");
            // Prior suites retain the exhaustive old byte oracles. Probe each old call's endpoints here.
            foreach (var call in Calls.Take(40).Where(call => call.RepresentedExtent > 0))
                foreach (int offset in new[] { call.PlayerOffset, call.PlayerOffset + call.RepresentedExtent - 1 })
                    C(views[3].ObserveByte(offset) == views[4].ObserveByte(offset), "fixed43 preserves representative accepted first40 byte boundaries");
            owners[4].Dispose(); Released(owners[4], 43); C(!g.Observe().Disposed, "local prefix disposal must preserve actual shared globals owner"); R<ObjectDisposedException>(() => views[4].ObserveByte(0), "disposed43 view closes");
            for (int path = 0; path < 4; path++) { C(views[path].ReadGeneralDword(0) == 11, "older owner remains live after43 disposal"); owners[path].Dispose(); Released(owners[path], Counts[path]); }
            C(g.TryGetWorldRuleIndex(1, out _), "shared globals survive all local owners");
            v.Dispose(); pool.Dispose();
            for (int path = 0; path < Counts.Length; path++) using (var warm = Construct(path, g)) { Self(warm); C(g.Observe().LoaderCalls == 1, "warm fixed path never reopens disposed providers"); }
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
        var owner = P.New_Construct43CallPrefixAt4d9010(g); var root = owner.BorrowView(); Self(owner);
        var members = Members(owner); var views = members.Select(member => member.BorrowView()).ToArray();
        for (int profile = 0; profile < 3; profile++)
        {
            var member = members[profile];
            C(ReferenceEquals(owner.HeldForTest(40 + profile), member) && member.GetType() == typeof(M) && member.SourceEntry == Entries[profile] && member.SourcePlayerOffset == Offsets[profile] && member.RepresentedExtent == Extents[profile] && member.SourceCleanupEntry == CleanupEntries[profile] && member.NativeSize is null && member.ProvedClassName == (profile == 1 ? "KAntiBotMan" : null), "actual accepted leaf identity, extent and bounded naming in exact owner slot");
            C(member.SourceConstructionCompleted && member.ObserveLifetime() == new New_Player90ec8Lifetime(LeafStage.Live, true, 0) && member.CopyConstructionWrites().SequenceEqual(Writes[profile]), "actual complete source writes precede returned member publication");
            for (int offset = 0; offset < Extents[profile] + Gaps[profile]; offset++)
                C(root.ObserveByte(Offsets[profile] + offset) == Convert(views[profile].ObserveRelativeByte(offset)) && root.ObserveByte(Offsets[profile] + offset) == ExpectedByte(profile, offset), "every new byte and12/48/8-byte placement gap matches independent knownness and actual leaf");
        }
        C(root.ObserveByte(0x91048) == default && root.ObserveByte(0x92e90) == default && root.ObserveByte(int.MaxValue) == default && owner.CopyReturnedCalls().All(call => call.Entry != 0x982888), "next4d9344 to982888/+91048 remains unexecuted and unknown");
        R<ArgumentOutOfRangeException>(() => root.ObserveByte(-1), "negative observation rejected");
        var raw = Value<byte[]>(members[0], "raw"); C(raw.Length == 240 && Field(members[1], "raw") is null && Field(members[2], "raw") is null, "only first new member owns exactly240 actual raw bytes");
        foreach (int offset in new[] { 0, 159, 160, 239 }) { raw[offset] = 0x6d; C(root.ObserveByte(Offsets[0] + offset) == Scalar(0x6d) && views[0].ObserveRelativeByte(offset).Value == 0x6d, "existing root and leaf views read the same mutable buffer"); }
        Set(members[0], "countAtF0", 0x12345678);
        for (int i = 0; i < 4; i++) C(root.ObserveByte(Offsets[0] + 240 + i) == Scalar(0x12345678, i), "existing root view reads actual signed-count bytes");
        Set(members[0], "countAtF0", 0);
        Set(members[1], "vptr", 0x12345678); Set(members[1], "word08", 0x8877665544332211UL);
        for (int i = 0; i < 16; i++) C(root.ObserveByte(Offsets[1] + i) == (i < 8 ? Vtable(0x12345678) : default), "actual symbolic identity routed; unwritten +08 stays unknown despite CLR poison");
        Set(members[2], "word28", 0x1020304050607080UL); Set(members[2], "word30", 0x8877665544332211UL);
        for (int i = 0; i < 56; i++) C(root.ObserveByte(Offsets[2] + i) == (i < 40 ? default : i < 48 ? Scalar(0x1020304050607080UL, i - 40) : Scalar(0x8877665544332211UL, i - 48)), "third member's40-byte unknown prefix stays unknown while real inline words change");
        Array.Fill(raw, (byte)0xa7); int firstClear = 0, antiSource = 0, emptySource = 0;
        Hook(members[0], (point, index) => { if (point == "CleanupWrite" && index == 0) { firstClear++; C(raw.Take(160).All(value => value == 0) && raw.Skip(160).All(value => value == 0xa7) && members[0].CopyLatestSourceCleanupReads().Length == 0, "actual first160-byte source clear precedes count read"); } });
        Hook(members[1], (point, _) => { if (point == "BeforeDrop") { antiSource++; C(Value<int>(members[1], "vptr") == 0x1c20d50 && Value<ulong>(members[1], "word08") == 0 && Value<bool>(members[1], "word08Known"), "source anti cleanup restores vptr and clears inline word before NEW drop"); } });
        Hook(members[2], (point, _) => { if (point == "BeforeDrop") { emptySource++; C(members[2].CopyLatestSourceCleanupWrites().Length == 0 && Value<ulong>(members[2], "word28") == 0x1020304050607080UL && Value<ulong>(members[2], "word30") == 0x8877665544332211UL, "proved empty source cleanup preserves inline words until separate NEW drop"); } });
        owner.Dispose(); Released(owner, 43); C(firstClear == 1 && antiSource == 1 && emptySource == 1, "actual existing leaf cleanup dispatch exactly once");
        for (int profile = 0; profile < 3; profile++) { ReleasedMember(members[profile], profile, raw: profile == 0 ? raw : null); Hook(members[profile], null); int p = profile; R<ObjectDisposedException>(() => views[p].ObserveRelativeByte(0), "retained actual member view closes after root cleanup"); }
        R<ObjectDisposedException>(() => root.ObserveByte(Offsets[0]), "retained43 root view closes");
    }
    static void Boundaries()
    {
        var points = new List<(Point, int)>();
        for (int i = 0; i < 43; i++) { points.Add((Point.BeforeCall, i)); points.Add((Point.AfterCall, i)); }
        points.Add((Point.AfterPlayerVptr, 0)); points.Add((Point.BeforePublish, 43));
        C(points.Count == 2 * 43 + 2, "43 before +43 after +vptr +publication gives88 boundaries");
        foreach (var (point, index) in points)
        {
            using var v = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
            var error = new Exception("43-boundary"); P? captured = null; New_PlayerPrefixView? view = null; M[] members = []; byte[]? raw = null; int completed = -1;
            var actual = R<Exception>(() => P.New_TestConstruct43(g, (owner, at, i) =>
            {
                if (at == Point.BeforeCall && i == 1) C(owner.Observe().PlayerVptrWritten, "derived vptr already written before second actual call");
                if (at == Point.AfterCall && i == 0) C(!owner.Observe().PlayerVptrWritten, "actual base returns before derived vptr write");
                if (at != point || i != index) return;
                captured = owner; view = owner.BorrowView(); completed = owner.Observe().ReturnedCalls;
                C(owner.Observe().Stage == (point == Point.BeforePublish ? New_PlayerPrefixStage.PendingMemberAt4d9344 : New_PlayerPrefixStage.Constructing), "constructing until fixed43 publication boundary");
                C(owner.CopyReturnedCalls().SequenceEqual(Calls.Take(completed)), "fault exposes exactly returned source prefix");
                if (completed >= 5) Self(owner);
                C(Enumerable.Range(completed, 43 - completed).All(j => owner.HeldForTest(j) is null), "later actual factories have no returned state");
                members = Enumerable.Range(40, 3).Select(j => owner.HeldForTest(j)).OfType<M>().ToArray();
                if (members.Length > 0) { raw = Value<byte[]>(members[0], "raw"); Array.Fill(raw, (byte)0x6b); }
                throw error;
            }), "fixed43 operation boundary failure"); faults++; constructionBoundaries++;
            C(ReferenceEquals(actual, error) && completed == (point == Point.BeforeCall ? index : point == Point.AfterCall ? index + 1 : point == Point.AfterPlayerVptr ? 1 : 43), "same operation error after cleanup of exactly returned actual calls");
            Released(captured!, completed); R<ObjectDisposedException>(() => view!.ObserveByte(0), "failed operation closes retained root view");
            for (int profile = 0; profile < members.Length; profile++) ReleasedMember(members[profile], profile, raw: profile == 0 ? raw : null);
            C(g.Observe().AttemptByte == (completed >= 30 ? 1 : 0) && g.Observe().LoaderCalls == (completed >= 30 ? 1 : 0) && pool.Observe().InUse == 0 && pool.Observe().LiveArenaBytes == 0 && v.Observe().ActiveFiles == 0, "real shared gate occurs at call29 and providers drain at every boundary");
        }
        C(constructionBoundaries == 88, "all88 exposed fixed43 operation boundaries faulted");
    }
    static void Retained(P owner, M[] members, int[] failed)
    {
        C(owner.Observe().Stage == New_PlayerPrefixStage.CleanupIncomplete && owner.Observe().LiveHeldObjects == failed.Length, "root retains only actual failed member owners");
        C(owner.CopyExecutedReleases().Select(release => release.Ordinal).SequenceEqual(Enumerable.Range(0, 43).Reverse().Except(failed)), "all other members really drain in source reverse order around failures");
        for (int index = 0; index < 43; index++) C(failed.Contains(index) ? ReferenceEquals(owner.HeldForTest(index), members[index - 40]) : owner.HeldForTest(index) is null, "same retained owner in exact failed slot; every other slot dropped");
        foreach (int index in failed) C(members[index - 40].ObserveLifetime().Stage == LeafStage.CleanupIncomplete, "actual retained leaf closes access after failure");
        R<ObjectDisposedException>(() => owner.BorrowView(), "failed root cannot create new views");
    }
    static void CountRefused(M member, byte[] raw, int count, int attempts)
    {
        C(ReferenceEquals(Field(member, "raw"), raw) && raw.Take(160).All(value => value == 0) && raw.Skip(160).All(value => value == 0x9e) && Value<int>(member, "countAtF0") == count, "nonzero refusal retains same raw buffer, real160-byte clear, untouched80-byte suffix, and actual count");
        C(member.ObserveLifetime() == new New_Player90ec8Lifetime(LeafStage.CleanupIncomplete, true, attempts) && member.CopyCleanupSummary() == new New_Player90ec8Cleanup(1, 1, 0, 0, false), "nonzero refusal retains owner with no NEW clear/drop");
        C(member.CopyLatestSourceCleanupWrites().SequenceEqual(CleanupWrites[0].Take(1)) && member.CopyLatestSourceCleanupReads().SequenceEqual(new[] { new Read(0x92dca1, 240, 4, count) }), "refusal records actual signed count after first source clear; no pointer reads");
    }
    static void CompletedRetry(P owner, IEnumerable<int> expected)
    {
        C(owner.Observe().Stage == New_PlayerPrefixStage.Disposed && owner.Observe().LiveHeldObjects == 0 && owner.CopyExecutedReleases().Select(release => release.Ordinal).SequenceEqual(expected), "explicit retry drains only retained actual owners in reverse order");
        var releases = owner.CopyExecutedReleases();
        C(releases.Length == 43 && releases.Select(release => release.Ordinal).Distinct().Count() == 43 && releases.All(release => release.PlayerOffset == Calls[release.Ordinal].PlayerOffset), "retry never repeats or invents any successful release");
        owner.Dispose(); C(owner.CopyExecutedReleases().SequenceEqual(releases), "final successful disposal is idempotent");
    }
    static void CountRetention()
    {
        using var v = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
        // Positive enters an unclosed native loop; negative also remains outside this NEW fresh scope.
        foreach (int count in new[] { 1, -1 })
        {
            var owner = P.New_Construct43CallPrefixAt4d9010(g); var view = owner.BorrowView(); var members = Members(owner); var views = members.Select(member => member.BorrowView()).ToArray();
            var older = Enumerable.Range(37, 3).Select(index => (Recovered_Player875a8Member)owner.HeldForTest(index)!).ToArray();
            var raw = Value<byte[]>(members[0], "raw"); Array.Fill(raw, (byte)0x9e); Set(members[0], "countAtF0", count);
            var keeper = R<New_PlayerPrefixCleanupException>(owner.Dispose, "actual positive or negative count cleanup refusal"); faults++;
            C(ReferenceEquals(Field(keeper, "owner"), owner) && keeper.InnerException is InvalidOperationException error && error.Message.Contains("NEW", StringComparison.Ordinal), "cleanup keeper retains same failed prefix and explicit NEW fresh-scope refusal");
            Retained(owner, members, [40]); CountRefused(members[0], raw, count, 1);
            ReleasedMember(members[1], 1); ReleasedMember(members[2], 2);
            C(older.All(member => member.ObserveLifetime().Stage == New_Player875a8Stage.Disposed), "earlier accepted real leaf owners drain despite suffix count refusal");
            R<ObjectDisposedException>(() => view.ObserveByte(Offsets[0]), "retained root view closes on incomplete cleanup");
            foreach (var memberView in views) R<ObjectDisposedException>(() => memberView.ObserveRelativeByte(0), "all released or failed leaf views close");
            C(g.TryGetWorldRuleIndex(1, out _), "actual shared globals survive root cleanup refusal");
            var beforeRetry = owner.CopyExecutedReleases(); raw[0] = 0xe1;
            var retry = R<New_PlayerPrefixCleanupException>(keeper.New_RetryCleanup, "unrepaired retained count refuses explicit retry"); faults++;
            C(ReferenceEquals(Field(retry, "owner"), owner) && retry.InnerException is InvalidOperationException && owner.CopyExecutedReleases().SequenceEqual(beforeRetry), "retry retains same prefix without auto-repair or repeated other releases");
            CountRefused(members[0], raw, count, 2);
            C(members[1].ObserveLifetime().CleanupAttempts == 1 && members[2].ObserveLifetime().CleanupAttempts == 1, "already disposed siblings are never cleaned again");
            Set(members[0], "countAtF0", 0); // Restore only this test's poison; production cleanup repairs nothing.
            keeper.New_RetryCleanup(); keeper.New_RetryCleanup();
            CompletedRetry(owner, beforeRetry.Select(release => release.Ordinal).Concat(new[] { 40 })); ReleasedMember(members[0], 0, 3, raw);
        }
    }
    static void ReleaseCallbacks()
    {
        using var v = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
        foreach (int target in new[] { 40, 41, 42 })
        {
            var owner = P.New_Construct43CallPrefixAt4d9010(g); var members = Members(owner); var view = owner.BorrowView(); var marker = new Exception("after actual suffix release " + target);
            owner.Fault = (_, point, index) => { if (point == Point.AfterRelease && index == target) throw marker; };
            C(ReferenceEquals(R<Exception>(owner.Dispose, "suffix after-release callback failure"), marker), "released callback preserves exact original error"); faults++; releaseBoundaries++;
            Released(owner, 43);
            for (int profile = 0; profile < 3; profile++) ReleasedMember(members[profile], profile);
            R<ObjectDisposedException>(() => view.ObserveByte(0), "post-release callback failure closes view after full drain");
            C(g.TryGetWorldRuleIndex(1, out _), "shared owner survives actual release callback failure");
        }
        C(releaseBoundaries == 3, "all three added suffix after-release callbacks faulted");
    }
    static void OperationAndCleanupFailures()
    {
        using var v = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
        var operation = new Exception("43 before publication"); var afterRelease = new Exception("42 after actual release"); var beforeDrop = new Exception("41 before actual drop");
        P? captured = null; M[] members = []; byte[]? raw = null; New_PlayerPrefixView? view = null; Recovered_Player90ec8View[] views = []; bool dropFailed = false;
        var aggregate = R<AggregateException>(() => P.New_TestConstruct43(g, (owner, point, index) =>
        {
            if (point == Point.AfterRelease && index == 42) throw afterRelease;
            if (point != Point.BeforePublish) return;
            captured = owner; members = Members(owner); view = owner.BorrowView(); views = members.Select(member => member.BorrowView()).ToArray();
            raw = Value<byte[]>(members[0], "raw"); Array.Fill(raw, (byte)0x9e); Set(members[0], "countAtF0", -1);
            Set(members[1], "vptr", 0x11223344); Set(members[1], "word08", 0xabcdefUL);
            Hook(members[1], (at, _) => { if (at == "BeforeDrop" && !dropFailed) { dropFailed = true; throw beforeDrop; } });
            throw operation;
        }), "operation plus root callback, real leaf callback, and signed-count cleanup refusal"); faults++;
        C(aggregate.InnerExceptions.Count == 2 && ReferenceEquals(aggregate.InnerExceptions[0], operation) && aggregate.InnerExceptions[1] is New_PlayerPrefixCleanupException, "operation first then actual retained-prefix cleanup keeper");
        var keeper = (New_PlayerPrefixCleanupException)aggregate.InnerExceptions[1]; var failed = captured!;
        C(ReferenceEquals(Field(keeper, "owner"), failed) && keeper.InnerException is AggregateException errors && errors.InnerExceptions.Count == 3 && ReferenceEquals(errors.InnerExceptions[0], afterRelease) && ReferenceEquals(errors.InnerExceptions[1], beforeDrop) && errors.InnerExceptions[2] is InvalidOperationException, "nested cleanup errors preserve source reverse order and exception identity");
        Retained(failed, members, [40, 41]); CountRefused(members[0], raw!, -1, 1); ReleasedMember(members[2], 2);
        C(members[1].CopyLatestSourceCleanupWrites().SequenceEqual(CleanupWrites[1]) && members[1].CopyLatestSourceCleanupReads().Length == 0 && members[1].CopyCleanupSummary() == new New_Player90ec8Cleanup(0, 2, 0, 0, false) && Value<int>(members[1], "vptr") == 0x1c20d50 && Value<ulong>(members[1], "word08") == 0 && Value<bool>(members[1], "word08Known"), "retained second actual owner preserves completed source writes before failed NEW drop");
        R<ObjectDisposedException>(() => view!.ObserveByte(0), "operation and cleanup failure closes retained root view");
        foreach (var memberView in views) R<ObjectDisposedException>(() => memberView.ObserveRelativeByte(0), "both released and retained actual leaf views close");
        var prior = failed.CopyExecutedReleases();
        var retry = R<New_PlayerPrefixCleanupException>(keeper.New_RetryCleanup, "retry drains second retained owner but refuses unrepaired count"); faults++;
        C(ReferenceEquals(Field(retry, "owner"), failed) && retry.InnerException is InvalidOperationException && failed.Observe().LiveHeldObjects == 1 && ReferenceEquals(failed.HeldForTest(40), members[0]) && failed.HeldForTest(41) is null && failed.CopyExecutedReleases().Select(release => release.Ordinal).SequenceEqual(prior.Select(release => release.Ordinal).Concat(new[] { 41 })), "retry continues around remaining failure and releases successful retained owner exactly once");
        CountRefused(members[0], raw!, -1, 2); ReleasedMember(members[1], 1, 2); Hook(members[1], null);
        Set(members[0], "countAtF0", 0); // Explicit restoration of this test's poison, never production repair.
        keeper.New_RetryCleanup(); keeper.New_RetryCleanup();
        CompletedRetry(failed, prior.Select(release => release.Ordinal).Concat(new[] { 41, 40 }));
        ReleasedMember(members[0], 0, 3, raw); C(g.TryGetWorldRuleIndex(1, out _), "shared globals survive operation and nested cleanup failures");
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
        using (var v = Vfs(null)) using (var pool = new Recovered_KIniRecycle()) using (var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool))
        {
            using var first = P.New_Construct43CallPrefixAt4d9010(g);
            foreach (int path in Enumerable.Range(0, Counts.Length))
            {
                using var owner = Construct(path, g);
                C(owner.Observe().ReturnedCalls == Counts[path] && g.Observe().AttemptByte == 1 && g.Observe().LoaderCalls == 1 && g.Observe().LastFileLoadReturnedNull == true, "Missing normal return preserves all fixed stops and one shared load attempt");
            }
            C(pool.Observe().InUse == 0 && pool.Observe().LiveArenaBytes == 0 && v.Observe().ActiveFiles == 0, "Missing providers drain before43 returns");
        }
        using var provider = Vfs(Sample()); using var recycle = new Recovered_KIniRecycle(); using var globals = New_PlayerMomentumGlobals.New_ConstructFresh(provider, recycle);
        bool armed = false, fired = false; var error = new Exception("actual INI Release"); P? ownerAtFailure = null;
        Hook(recycle, at => { if (at == "after-parse") armed = true; if (armed && !fired && at == "after-count-zero") { fired = true; throw error; } });
        var actual = R<Exception>(() => P.New_TestConstruct43(globals, (owner, _, _) => ownerAtFailure = owner), "real shared INI Release failure before new suffix"); faults++; Hook(recycle, null);
        C(ReferenceEquals(error, actual) && ownerAtFailure!.Observe().ReturnedCalls == 29 && ownerAtFailure.Observe().LiveHeldObjects == 0 && globals.Observe().AttemptByte == 0 && globals.ObserveRules().Rules == 2 && recycle.Observe().InUse == 0 && recycle.Observe().LiveArenaBytes == 0 && provider.Observe().ActiveFiles == 0, "real Release failure drains local prefix/providers and retains actual partial shared rules");
        Released(ownerAtFailure!, 29);
        using var retry = P.New_Construct43CallPrefixAt4d9010(globals); Self(retry);
        C(globals.ObserveRules().Rules == 4 && globals.TryGetWorldRuleIndex(1, out int index) && index == 2 && retry.Observe().ReturnedCalls == 43, "same-globals retry appends source rules before completing fixed43 suffix");
        using var old = P.New_Construct40CallPrefixAt4d9010(globals); var view = retry.BorrowView(); var oldView = old.BorrowView(); globals.Dispose();
        C(view.ObserveByte(0x871b4).Value == 10 && view.ObserveByte(Offsets[0]) == Scalar(0) && view.ObserveByte(Offsets[1]) == Vtable() && view.ObserveByte(Offsets[2]) == default && view.ObserveByte(Offsets[2] + 40) == Scalar(0) && oldView.ObserveByte(0x871b4).Value == 10, "shared owner disposal leaves actual local old/new prefix storage intact");
        R<ObjectDisposedException>(() => view.ReadGeneralDword(0), "new prefix borrowed globals lifetime guard"); R<ObjectDisposedException>(() => oldView.ReadRuleDword(0, 0), "old prefix borrowed globals lifetime guard");
    }
    static void Real(string settings, string oracle, string output)
    {
        var bytes = File.ReadAllBytes(settings); C(System.Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() == "3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0", "original settings input identity");
        var pak = new Recovered_KapkArchive(bytes); using var v = New_ClosedGsVfs.New_Construct(new[] { new Recovered_PakMount(0, "settings_s.pak", pak) }, []); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
        using var owner = P.New_Construct43CallPrefixAt4d9010(g); Self(owner); var view = owner.BorrowView(); using var json = JsonDocument.Parse(File.ReadAllBytes(oracle));
        C(json.RootElement.GetProperty("RuleDwords").GetArrayLength() == 16 && json.RootElement.GetProperty("Bindings").GetArrayLength() == 464, "independent original oracle has16 rules and464 bindings");
        for (int i = 0; i < 16; i++) for (int k = 0; k < 14; k++) C(view.ReadRuleDword(i, k * 4) == json.RootElement.GetProperty("RuleDwords")[i][k].GetInt32(), "original settings all sixteen rule values");
        foreach (var binding in json.RootElement.GetProperty("Bindings").EnumerateArray()) C(view.TryGetWorldRuleIndex(binding.GetProperty("Id").GetInt32(), out int found) && found == binding.GetProperty("ActualIndex").GetInt32(), "original settings all464 world bindings");
        C(owner.Observe().ReturnedCalls == 43 && owner.Observe().Stage == New_PlayerPrefixStage.PendingMemberAt4d9344 && owner.Observe().NextCallSite == 0x4d9344 && g.ObserveRules().Rules == 16 && g.ObserveRules().MappedWorldIds == 464 && pool.Observe().InUse == 0 && pool.Observe().LiveArenaBytes == 0 && v.Observe().ActiveFiles == 0, "real provider cleanup precedes fixed43 publication");
        var report = new { Profile = "NEW same owner fixed first43 calls", Calls = 43, LastCall = "4d9332", PendingCall = "4d9344", PendingEntry = "982888", PendingOffset = "91048", Attempt = g.Observe().AttemptByte, LoaderCalls = g.Observe().LoaderCalls, Rules = g.ObserveRules().Rules, Bindings = 464, Assertions = checks, ManagedFailures = faults, OperationBoundaries = constructionBoundaries, NewReleaseCallbacks = releaseBoundaries, WarmClrAllocations = allocations, InventoryReductionFromComposition = 0, PlayerMaterialized = false, OriginalElfExecuted = false };
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!); File.WriteAllText(output, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }) + "\n");
    }
    static void Main(string[] args)
    {
        if (args.Length != 3) throw new ArgumentException("settings, oracle, output");
        FixedEntries(); NormalSuffix(); Boundaries(); CountRetention(); ReleaseCallbacks(); OperationAndCleanupFailures(); SharedState(); Real(args[0], args[1], args[2]);
        Console.WriteLine($"PASS: {checks} assertions; {faults} managed failures; {constructionBoundaries} fixed43 operation boundaries; fixed33/34/37/40/43 same owner; warm CLR allocations={string.Join(",", allocations)}");
    }
}
