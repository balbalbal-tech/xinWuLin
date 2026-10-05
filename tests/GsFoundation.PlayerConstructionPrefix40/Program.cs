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
using M = Jianxia2.Server.GS.Actors.Recovered_Player875a8Member;
using OldM = Jianxia2.Server.GS.Actors.Recovered_Player87328Member;

static class Program
{
    static int checks, faults;
    static readonly long[] allocations = new long[4];
    static readonly int[] Counts = [33, 34, 37, 40];
    static readonly New_PlayerPrefixStage[] Stages = [New_PlayerPrefixStage.PendingMemberAt4d9290, New_PlayerPrefixStage.PendingMemberAt4d92a2, New_PlayerPrefixStage.PendingMemberAt4d92d8, New_PlayerPrefixStage.PendingMemberAt4d930e];
    static readonly int[] Stops = [0x4d9290, 0x4d92a2, 0x4d92d8, 0x4d930e];
    static readonly int[] Offsets = [0x875a8, 0x90be8, 0x90e88];
    static readonly int[] Entries = [0x4f367a, 0xa83328, 0x4f2e1e];
    static readonly int[] Extents = [38436, 668, 64];
    // Independent literals transcribed from the prefix40 evidence contract, never read from production facts.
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
    ];
    static readonly Recovered_Player875a8FunctionIdentity[] Functions =
    [
        new("_ZN22KMasterPrenticeProcess8_defaultERi", 0xa8390c),
        new("_ZN22KMasterPrenticeProcess8_level30ERi", 0xa83930),
        new("_ZN22KMasterPrenticeProcess8_level40ERi", 0xa8398e),
        new("_ZN22KMasterPrenticeProcess8_level50ERi", 0xa839ec),
        new("_ZN22KMasterPrenticeProcess8_level60ERi", 0xa83a4a),
        new("_ZN22KMasterPrenticeProcess8_level70ERi", 0xa83aa8),
        new("_ZN22KMasterPrenticeProcess8_level73ERi", 0xa83b06),
        new("_ZN22KMasterPrenticeProcess12_reputationAERi", 0xa83b64),
        new("_ZN22KMasterPrenticeProcess12_reputationBERi", 0xa83ba0),
        new("_ZN22KMasterPrenticeProcess20_faction_reputationAERi", 0xa83bdc),
        new("_ZN22KMasterPrenticeProcess20_faction_reputationBERi", 0xa83c2e),
        new("_ZN22KMasterPrenticeProcess7_honorAERi", 0xa83c80),
        new("_ZN22KMasterPrenticeProcess7_honorBERi", 0xa83d02),
        new("_ZN22KMasterPrenticeProcess9_task_tmzERi", 0xa83d84),
        new("_ZN22KMasterPrenticeProcess8_task_fdERi", 0xa83e04),
        new("_ZN22KMasterPrenticeProcess8_task_bjERi", 0xa83e54),
        new("_ZN22KMasterPrenticeProcess8_task_cdERi", 0xa83ea4),
        new("_ZN22KMasterPrenticeProcess8_task_qzERi", 0xa83ef8),
        new("_ZN22KMasterPrenticeProcess9_task_xn1ERi", 0xa83f4c),
        new("_ZN22KMasterPrenticeProcess9_task_xn2ERi", 0xa83fa0),
        new("_ZN22KMasterPrenticeProcess11_tu_xiao_yaERi", 0xa83ff4),
        new("_ZN22KMasterPrenticeProcess18_dragon_boat_pointERi", 0xa8404a),
    ];
    static readonly Recovered_Player875a8Read[][] Reads =
    [
        [],
        [new(0x4f6a2f, 0x250), new(0x4f43ec, 0x240), new(0x4f43f4, 0x238), new(0x4f695f, 0x248), new(0x4f696a, 0x238), new(0x4f6981, 0x238), new(0x9c0f42, 0x1d0), new(0x9c0e3e, 0x1c8)],
        [new(0x4f3c2a, 0x20), new(0x4f3c32, 0x18), new(0x4f5fe5, 0x28), new(0x4f5ff0, 0x18), new(0x4f6018, 0x18), new(0x4f3ba2, 8), new(0x4f3baa, 0), new(0x4f5efb, 0x10), new(0x4f5f06, 0), new(0x4f5f1d, 0)]
    ];
    static void C(bool condition, string message) { checks++; if (!condition) throw new Exception("FAIL: " + message); }
    static T R<T>(Action action, string message) where T : Exception
    {
        try { action(); }
        catch (Exception error) { if (error is T expected) { checks++; return expected; } throw new Exception("FAIL wrong error: " + message, error); }
        throw new Exception("FAIL missing error: " + message);
    }
    static FieldInfo PrivateField(object value, string name) => value.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic) ?? throw new Exception("Missing test inspection field: " + name);
    static object? Field(object value, string name) => PrivateField(value, name).GetValue(value);
    static T Held<T>(object value, string name) where T : class => Field(value, name) as T ?? throw new Exception("Missing actual held resource: " + name);
    static void Set(object value, string name, object? replacement) => PrivateField(value, name).SetValue(value, replacement);
    static void SetProperty(object value, string name, object? replacement) => Set(value, "<" + name + ">k__BackingField", replacement);
    static byte[] Sample() => Encoding.ASCII.GetBytes("[General]\nChangeWhenKillPlayerTimes=11,22\n[Specified_0]\nWorldID=1,2-3\n[Specified_1]\nWorldID=3,4\n");
    static New_ClosedGsVfs Vfs(byte[]? bytes) => New_ClosedGsVfs.New_Construct([], bytes is null ? [] : new[] { new New_LooseNamespaceFile(New_OwnedMomentumGeneralRule.OriginalPath.ToArray(), bytes, "40-prefix-fixture") });
    static P Construct(int path, New_PlayerMomentumGlobals globals) => path switch
    {
        0 => P.New_ConstructPrefixAt4d9010(globals), 1 => P.New_Construct34CallPrefixAt4d9010(globals),
        2 => P.New_Construct37CallPrefixAt4d9010(globals), 3 => P.New_Construct40CallPrefixAt4d9010(globals),
        _ => throw new ArgumentOutOfRangeException(nameof(path))
    };
    static void Self(P owner) => C(ReferenceEquals(((Recovered_PlayerChild268<P>)owner.HeldForTest(4)!).OwnerAt08.Value, owner) && owner.BorrowView().Child268ReferencesThisOwner, "+268 holds the exact actual prefix owner");
    static M[] Members(P owner) => Enumerable.Range(37, 3).Select(index => (M)owner.HeldForTest(index)!).ToArray();
    static void Released(P owner, int count)
    {
        C(owner.Observe().Stage == New_PlayerPrefixStage.Disposed && owner.Observe().LiveHeldObjects == 0, "all actual returned references drained");
        var releases = owner.CopyExecutedReleases(); C(releases.Length == count, "one actual cleanup/drop per returned object");
        for (int i = 0; i < count; i++) C(releases[i].Ordinal == count - 1 - i && releases[i].PlayerOffset == Calls[count - 1 - i].PlayerOffset, "independent reverse source release order");
        owner.Dispose(); C(owner.CopyExecutedReleases().SequenceEqual(releases), "repeat prefix disposal is idempotent");
    }
    static New_PlayerPrefixByte Convert(Recovered_Player875a8Byte value, int origin) => value.Kind switch
    {
        Recovered_Player875a8ByteKind.SymbolicFunction => new(Kind.SymbolicFunction, null, value.Address, null, value.Symbol),
        Recovered_Player875a8ByteKind.SelfReference => new(Kind.SelfReference, null, null, origin + value.ReferenceOffset, null),
        Recovered_Player875a8ByteKind.Scalar => new(Kind.Scalar, value.Value, null, null, null), _ => default
    };
    static New_PlayerPrefixByte ExpectedByte(int profile, int offset)
    {
        if (offset >= Extents[profile]) return default;
        if (profile == 0) return new(Kind.Scalar, 0, null, null, null);
        if (profile == 2) return offset is >= 0x34 and < 0x38 ? default : new(Kind.Scalar, 0, null, null, null);
        if (offset < 0x160 && offset % 16 < 8) { var f = Functions[offset / 16]; return new(Kind.SymbolicFunction, null, f.SourceAddress, null, f.SourceSymbol); }
        if (offset is >= 0x1d0 and < 0x1e0) return new(Kind.SelfReference, null, null, Offsets[profile] + 0x1c0, null);
        if (offset is >= 0x250 and < 0x260) return new(Kind.SelfReference, null, null, Offsets[profile] + 0x250, null);
        if (offset is >= 0x168 and < 0x1c0 or >= 0x1c4 and < 0x1c8 or >= 0x1e8 and < 0x238) return default;
        return new(Kind.Scalar, 0, null, null, null);
    }
    sealed class Resources
    {
        static readonly string[] Names = ["raw", "tail", "functions", "tree", "vector0", "vector1", "circular"];
        readonly Dictionary<string, object?> values;
        readonly Dictionary<string, Array> contents;
        internal int ClearedBytes => values.Values.OfType<byte[]>().Sum(bytes => bytes.Length);
        internal int DroppedReferences => values.Values.Count(value => value is not null);
        internal Resources(M member)
        {
            values = Names.ToDictionary(name => name, name => Field(member, name));
            contents = values.Where(pair => pair.Value is Array).ToDictionary(pair => pair.Key, pair => (Array)((Array)pair.Value!).Clone());
        }
        internal void Retained(M member)
        {
            foreach (var pair in values)
            {
                C(ReferenceEquals(Field(member, pair.Key), pair.Value), "same actual member resource retained: " + pair.Key);
                if (pair.Value is Array array) C(array.Cast<object?>().SequenceEqual(contents[pair.Key].Cast<object?>()), "actual retained array unchanged: " + pair.Key);
            }
        }
        internal void Released(M member)
        {
            foreach (var pair in values)
            {
                C(Field(member, pair.Key) is null, "actual member reference dropped: " + pair.Key);
                if (pair.Value is byte[] bytes) C(bytes.All(value => value == 0), "actual held backing physically cleared");
                if (pair.Value is Recovered_Player875a8FunctionIdentity?[] functions) C(functions.All(value => value is null), "actual identity array physically cleared");
            }
        }
    }
    static void PoisonBuffers(M member)
    {
        if (Field(member, "raw") is byte[] raw) Array.Fill(raw, (byte)0xa5);
        if (Field(member, "tail") is byte[] tail) Array.Fill(tail, (byte)0x6b);
    }
    static void ReleasedMember(M member, Resources resources, int profile, int attempts = 1)
    {
        C(member.ObserveLifetime() == new New_Player875a8Lifetime(New_Player875a8Stage.Disposed, false, attempts), "actual member lifetime and cleanup attempts");
        C(member.CopyCleanupSummary() == new New_Player875a8Cleanup(Reads[profile].Length, 0, resources.ClearedBytes, resources.DroppedReferences, false), "source 0/8/10 reads, zero source writes, separate managed clear/drop");
        C(member.CopyLatestSourceCleanupReads().SequenceEqual(Reads[profile]), "exact independent executed source cleanup reads"); resources.Released(member);
        var summary = member.CopyCleanupSummary(); member.Dispose(); C(member.CopyCleanupSummary() == summary && member.ObserveLifetime().CleanupAttempts == attempts, "member disposal is idempotent");
    }
    static void FixedEntries()
    {
        var names = new[] { nameof(P.New_ConstructPrefixAt4d9010), nameof(P.New_Construct34CallPrefixAt4d9010), nameof(P.New_Construct37CallPrefixAt4d9010), nameof(P.New_Construct40CallPrefixAt4d9010), nameof(P.New_Construct43CallPrefixAt4d9010), nameof(P.New_Construct46CallPrefixAt4d9010), nameof(P.New_Construct49CallManagedCleanupPrefixAt4d9010) };
        var factories = typeof(P).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        C(factories.Select(method => method.Name).Order().SequenceEqual(names.Order()) && factories.All(method => method.GetParameters().Length == 1 && method.GetParameters()[0].ParameterType == typeof(New_PlayerMomentumGlobals)), "exact seven fixed public factories, actual globals only");
        C((int)New_PlayerPrefixStage.Constructing == 0 && (int)New_PlayerPrefixStage.PendingMemberAt4d9290 == 1 && (int)New_PlayerPrefixStage.Disposed == 2 && (int)New_PlayerPrefixStage.CleanupIncomplete == 3 && (int)New_PlayerPrefixStage.PendingMemberAt4d92a2 == 4 && (int)New_PlayerPrefixStage.PendingMemberAt4d92d8 == 5 && (int)New_PlayerPrefixStage.PendingMemberAt4d930e == 6, "stages 0 through 5 preserved; pending40 is appended at 6");
        C(PlayerPrefixSourceFacts.Calls.Take(40).SequenceEqual(Calls), "all forty source sites, entries, offsets and extents match independent evidence");
        for (int path = 0; path < 4; path++) { int current = path; R<ArgumentNullException>(() => Construct(current, null!), "each fixed factory requires actual globals"); }
        // Each fixed entry is exercised first on cold globals and later on warm globals.
        for (int first = 0; first < 4; first++)
        {
            using var v = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
            var owners = new P[4];
            for (int n = 0; n < 4; n++) { int path = (first + n) % 4; owners[path] = Construct(path, g); }
            var views = owners.Select(owner => owner.BorrowView()).ToArray(); var newest = owners[3]; var view = views[3];
            for (int path = 0; path < 4; path++)
            {
                var owner = owners[path]; Self(owner);
                C(owner.Observe() == new New_PlayerPrefixObservation(Stages[path], Counts[path], Calls[Counts[path] - 1].Site, Stops[path], Counts[path], true), "fixed factory publishes only its exact original stop");
                C(Held<object?[]>(owner, "held").Length == Counts[path], "exact fixed reference capacity");
                C(owner.CopyReturnedCalls().SequenceEqual(Calls.Take(Counts[path])), "all four fixed source call histories");
                C(Enumerable.Range(0, Counts[path]).All(i => owner.HeldForTest(i) is not P && owner.HeldForTest(i) is not New_OwnedPlayer875a8Members), "direct member slots contain no wrapped older root or cohort");
                C(views[path].StringByteLength == 0 && views[path].ReadGeneralDword(0) == 11 && views[path].ReadRuleDword(0, 24) == 22 && views[path].TryGetWorldRuleIndex(3, out int index) && index == 1, "each path borrows actual same globals rules");
            }
            C(g.Observe().LoaderCalls == 1 && g.Observe().AttemptByte == 1 && pool.Observe().InUse == 0 && v.Observe().ActiveFiles == 0, "entry order does not repeat shared cold load or leak providers");
            if (first == 0)
                for (int path = 0; path < 3; path++)
                    for (int offset = 0; offset < Calls[Counts[path]].PlayerOffset; offset++)
                        C(views[path].ObserveByte(offset) == view.ObserveByte(offset), "complete earlier bounded byte surface preserved");
            var members = Members(newest); var memberViews = members.Select(member => member.BorrowView()).ToArray();
            for (int profile = 0; profile < 3; profile++)
            {
                var member = members[profile]; C(ReferenceEquals(newest.HeldForTest(37 + profile), member) && member.GetType() == typeof(M) && member.SourceEntry == Entries[profile] && member.SourcePlayerOffset == Offsets[profile] && member.RepresentedExtent == Extents[profile] && member.SourceConstructionCompleted && member.ObserveLifetime().Stage == New_Player875a8Stage.Live, "correct direct standalone accepted member in the actual prefix slot");
                int width = (profile == 2 ? 0x90ec8 : Offsets[profile + 1]) - Offsets[profile];
                for (int offset = 0; offset < width; offset++)
                {
                    var actual = view.ObserveByte(Offsets[profile] + offset);
                    C(actual == Convert(member.ObserveRelativeByte(offset), Offsets[profile]) && actual == ExpectedByte(profile, offset), "every suffix byte routes actual member, including internal holes and 28/4-byte external gaps");
                    C(views.Take(3).All(old => old.ObserveByte(Offsets[profile] + offset).Kind == Kind.Unknown), "all old stop views retain unknown suffix bytes");
                }
            }
            C(view.ObserveByte(0x90ec8).Kind == Kind.Unknown && view.ObserveByte(0x92e90).Kind == Kind.Unknown && newest.CopyReturnedCalls().All(call => call.Entry != 0x92dba8), "pending 4d930e to 92dba8/+90ec8 never executes or acquires represented bytes");
            R<ArgumentOutOfRangeException>(() => view.ObserveByte(-1), "negative root observation rejected");
            var raw0 = Held<byte[]>(members[0], "raw"); var raw1 = Held<byte[]>(members[1], "raw"); var tail = Held<byte[]>(members[1], "tail");
            raw0[0x2588 + 7] = 0x6d; raw1[8] = 0x7c; tail[3] = 0x4b;
            C(view.ObserveByte(0x875a8 + 0x2588 + 7).Value == 0x6d && memberViews[0].ObserveRelativeByte(0x2588 + 7).Value == 0x6d && view.ObserveByte(0x90bf0).Value == 0x7c && view.ObserveByte(0x90e4b).Value == 0x4b, "already-held root and member views observe mutations of actual buffers");
            raw0[0x2588 + 7] = raw1[8] = tail[3] = 0;
            var tree = Held<Recovered_FreshTreeHeader>(members[1], "tree"); var circular = Held<Recovered_FreshCircularHeader>(members[1], "circular"); var vector = Held<Recovered_FreshVectorHeader>(members[2], "vector0");
            C(members[1].TreeSourceEntry == 0x9ba724 && members[1].TreeReusedRepresentationEntry == 0x4f3ebe && ReferenceEquals(tree.LeftAt18, tree.HeaderAt08) && ReferenceEquals(circular.LinkAt00, circular.Sentinel) && view.ObserveByte(0x90be8 + 0x1d0).ReferencePlayerOffset == 0x90be8 + 0x1c0 && view.ObserveByte(0x90be8 + 0x250).ReferencePlayerOffset == 0x90be8 + 0x250, "actual reused header state routes relocated self references");
            SetProperty(vector, "PointerAt00", new object()); C(view.ObserveByte(0x90e88).Kind == Kind.Unknown, "actual vector mutation changes existing root view"); SetProperty(vector, "PointerAt00", null);
            Set(tree, "leftAt18", Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe().HeaderAt08); C(view.ObserveByte(0x90be8 + 0x1d0).Kind == Kind.Unknown, "actual tree mutation changes existing root view"); Set(tree, "leftAt18", tree.HeaderAt08);
            var functionSlots = Held<Recovered_Player875a8FunctionIdentity?[]>(members[1], "functions");
            for (int index = 0; index < 22; index++)
            {
                var function = members[1].GetFunctionIdentity(index);
                C(function == Functions[index] && !function.NativeCallable && ReferenceEquals(function, functionSlots[index]), "all 22 exact held noncallable function identities");
                for (int b = 0; b < 8; b++) C(view.ObserveByte(Offsets[1] + index * 16 + b) == new New_PlayerPrefixByte(Kind.SymbolicFunction, null, function.SourceAddress, null, function.SourceSymbol), "root routes every byte of each actual symbolic identity");
            }
            var savedFunction = functionSlots[0]; functionSlots[0] = null; C(view.ObserveByte(0x90be8).Kind == Kind.Unknown, "held identity replacement affects existing view"); functionSlots[0] = savedFunction;
            foreach (var member in members) PoisonBuffers(member); var resources = members.Select(member => new Resources(member)).ToArray();
            newest.Dispose(); Released(newest, 40);
            for (int profile = 0; profile < 3; profile++) { ReleasedMember(members[profile], resources[profile], profile); int current = profile; R<ObjectDisposedException>(() => memberViews[current].ObserveRelativeByte(0), "retained actual member view closes after prefix cleanup"); }
            R<ObjectDisposedException>(() => view.ObserveByte(0x875a8), "retained40 root view closes");
            for (int path = 0; path < 3; path++)
            {
                C(views[path].ReadGeneralDword(0) == 11 && views[path].TryGetWorldRuleIndex(1, out _), "old stopped owners and shared rules remain live after newer owner disposal");
                owners[path].Dispose(); Released(owners[path], Counts[path]); int current = path; R<ObjectDisposedException>(() => views[current].ObserveByte(0), "disposed earlier view closes");
            }
            C(g.TryGetWorldRuleIndex(1, out _), "shared rule owner survives all local owners");
            v.Dispose(); pool.Dispose();
            for (int path = 0; path < 4; path++) using (var warm = Construct(path, g)) { Self(warm); C(g.Observe().LoaderCalls == 1, "warm fixed entry after provider disposal never reopens"); }
            for (int path = 0; path < 4; path++)
            {
                long start = GC.GetAllocatedBytesForCurrentThread(); using (var measured = Construct(path, g)) { }
                allocations[path] = GC.GetAllocatedBytesForCurrentThread() - start;
                C(allocations[path] < 2_000_000, "diagnostic warmed CLR allocation ceiling only; not a before/current equality claim");
            }
        }
    }
    static void Boundaries()
    {
        var points = new List<(Point, int)>(); for (int i = 0; i < 40; i++) { points.Add((Point.BeforeCall, i)); points.Add((Point.AfterCall, i)); }
        points.Add((Point.AfterPlayerVptr, 0)); points.Add((Point.BeforePublish, 40));
        foreach (var (point, index) in points)
        {
            using var v = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
            var error = new Exception("40-boundary"); P? captured = null; New_PlayerPrefixView? view = null; M[] members = []; Resources[] resources = []; int completed = -1;
            var actual = R<Exception>(() => P.New_TestConstruct40(g, (owner, at, i) =>
            {
                if (at == Point.BeforeCall && i == 1) C(owner.Observe().PlayerVptrWritten, "derived vptr before second source call");
                if (at == Point.AfterCall && i == 0) C(!owner.Observe().PlayerVptrWritten, "base returns before derived vptr");
                if (at != point || i != index) return;
                captured = owner; view = owner.BorrowView(); completed = owner.Observe().ReturnedCalls;
                C(owner.Observe().Stage == (point == Point.BeforePublish ? New_PlayerPrefixStage.PendingMemberAt4d930e : New_PlayerPrefixStage.Constructing), "default constructing stage until fixed40 publication boundary");
                C(owner.CopyReturnedCalls().SequenceEqual(Calls.Take(completed)), "failure exposes exact source returned prefix");
                if (completed >= 5) Self(owner);
                C(Enumerable.Range(completed, 40 - completed).All(j => owner.HeldForTest(j) is null), "later actual factories never executed");
                members = Enumerable.Range(37, 3).Select(j => owner.HeldForTest(j)).OfType<M>().ToArray(); foreach (var member in members) PoisonBuffers(member); resources = members.Select(member => new Resources(member)).ToArray();
                throw error;
            }), "each fixed40 source boundary failure"); faults++;
            C(ReferenceEquals(actual, error) && completed == (point == Point.BeforeCall ? index : point == Point.AfterCall ? index + 1 : point == Point.AfterPlayerVptr ? 1 : 40), "same operation error and exact number of returned actual calls");
            Released(captured!, completed); R<ObjectDisposedException>(() => view!.ObserveByte(0), "failed root view closes");
            for (int profile = 0; profile < members.Length; profile++) ReleasedMember(members[profile], resources[profile], profile);
            C(g.Observe().AttemptByte == (completed >= 30 ? 1 : 0) && g.Observe().LoaderCalls == (completed >= 30 ? 1 : 0) && pool.Observe().InUse == 0 && pool.Observe().LiveArenaBytes == 0 && v.Observe().ActiveFiles == 0, "actual shared gate ordering and provider drain at every source boundary");
        }
    }
    sealed class Uncalled : IDisposable { public int Calls; public void Dispose() { Calls++; } }
    static void AssertRetainedOwner(P owner, M[] members, Resources[] resources, int[] failed, Uncalled poison)
    {
        C(owner.Observe().Stage == New_PlayerPrefixStage.CleanupIncomplete && owner.Observe().LiveHeldObjects == failed.Length, "actual failed prefix retains only failed members");
        C(owner.CopyExecutedReleases().Select(release => release.Ordinal).SequenceEqual(Enumerable.Range(0, 40).Reverse().Except(failed)), "every older actual member drains around suffix refusals in source reverse order");
        C(Enumerable.Range(0, 38).All(index => owner.HeldForTest(index) is null) && poison.Calls == 0, "older objects dropped; pointed nonfresh object never called");
        for (int profile = 0; profile < 3; profile++)
        {
            if (failed.Contains(profile + 37))
            {
                C(ReferenceEquals(owner.HeldForTest(profile + 37), members[profile]), "exact same failed standalone member retained in original slot"); resources[profile].Retained(members[profile]);
                C(members[profile].ObserveLifetime() == new New_Player875a8Lifetime(New_Player875a8Stage.CleanupIncomplete, true, 1), "failed actual member closes access and retains resources");
            }
            else ReleasedMember(members[profile], resources[profile], profile);
        }
    }
    static void RetryRestored(P owner, New_PlayerPrefixCleanupException keeper, M[] members, Resources[] resources, int[] failed)
    {
        var earlier = owner.CopyExecutedReleases(); keeper.New_RetryCleanup(); keeper.New_RetryCleanup();
        C(owner.Observe().Stage == New_PlayerPrefixStage.Disposed && owner.Observe().LiveHeldObjects == 0 && owner.CopyExecutedReleases().Select(release => release.Ordinal).SequenceEqual(earlier.Select(release => release.Ordinal).Concat(failed.Reverse())), "explicit retry drains same retained actual owners once in reverse order");
        foreach (int slot in failed) ReleasedMember(members[slot - 37], resources[slot - 37], slot - 37, 2);
    }
    static void CleanupRetention()
    {
        using var v = Vfs(Sample()); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
        foreach (int[] failed in new[] { new[] { 38 }, new[] { 39 }, new[] { 38, 39 } })
        {
            var owner = P.New_Construct40CallPrefixAt4d9010(g); var view = owner.BorrowView(); var members = Members(owner); var views = members.Select(member => member.BorrowView()).ToArray();
            var olderMembers = Enumerable.Range(34, 3).Select(index => (OldM)owner.HeldForTest(index)!).ToArray();
            var circular = Held<Recovered_FreshCircularHeader>(members[1], "circular"); var vector = Held<Recovered_FreshVectorHeader>(members[2], "vector1"); var poison = new Uncalled();
            if (failed.Contains(38)) Set(circular, "linkAt00", Recovered_FreshCircularHeader.Recovered_ConstructAtA8c3ee().Sentinel);
            if (failed.Contains(39)) SetProperty(vector, "PointerAt10", poison);
            foreach (var member in members) PoisonBuffers(member); var resources = members.Select(member => new Resources(member)).ToArray();
            var keeper = R<New_PlayerPrefixCleanupException>(owner.Dispose, "one/two genuine nonfresh new-member cleanup refusals"); faults++;
            C(ReferenceEquals(Field(keeper, "owner"), owner), "cleanup keeper retains the actual failed prefix itself"); AssertRetainedOwner(owner, members, resources, failed, poison);
            C(olderMembers.All(member => member.ObserveLifetime().Stage == New_Player87328Stage.Disposed), "actual earlier accepted members really disposed despite suffix failures");
            if (failed.Length == 2) C(keeper.InnerException is AggregateException errors && errors.InnerExceptions.Count == 2 && errors.InnerExceptions[0].Message.Contains("vector", StringComparison.Ordinal) && errors.InnerExceptions[1].Message.Contains("list", StringComparison.Ordinal), "two actual cleanup errors preserve reverse source order");
            else C(keeper.InnerException is InvalidOperationException, "single actual cleanup refusal preserved");
            foreach (int slot in failed) C(members[slot - 37].CopyLatestSourceCleanupReads().SequenceEqual(Reads[slot - 37].Take(slot == 38 ? 1 : 5)) && members[slot - 37].CopyCleanupSummary().NewClearedBytes == 0, "refusal reports only actual source reads before any physical drop");
            R<ObjectDisposedException>(() => view.ObserveByte(0x875a8), "incomplete prefix guards prior root view"); foreach (var memberView in views) R<ObjectDisposedException>(() => memberView.ObserveRelativeByte(0), "all prior member views guard released or retained members");
            C(g.TryGetWorldRuleIndex(1, out _), "shared rules survive local cleanup refusals");
            // Production retry repairs nothing. Restore only these explicit test poison mutations first.
            Set(circular, "linkAt00", circular.Sentinel); SetProperty(vector, "PointerAt10", null);
            RetryRestored(owner, keeper, members, resources, failed); C(poison.Calls == 0, "restored fresh retry never invokes pointed poison");
        }
        var operation = new Exception("operation after forty actual calls"); P? failedOwner = null; New_PlayerPrefixView? oldView = null; M[] retained = []; Resources[] retainedResources = [];
        Recovered_FreshCircularHeader? heldCircle = null; Recovered_FreshVectorHeader? heldVector = null; var unused = new Uncalled();
        var aggregate = R<AggregateException>(() => P.New_TestConstruct40(g, (owner, at, index) =>
        {
            if (at != Point.AfterCall || index != 39) return;
            failedOwner = owner; oldView = owner.BorrowView(); retained = Members(owner); heldCircle = Held<Recovered_FreshCircularHeader>(retained[1], "circular"); heldVector = Held<Recovered_FreshVectorHeader>(retained[2], "vector1");
            Set(heldCircle, "linkAt08", Recovered_FreshCircularHeader.Recovered_ConstructAtA8c3ee().Sentinel); SetProperty(heldVector, "PointerAt00", unused);
            foreach (var member in retained) PoisonBuffers(member); retainedResources = retained.Select(member => new Resources(member)).ToArray(); throw operation;
        }), "operation plus two genuine actual member cleanup refusals"); faults++;
        C(aggregate.InnerExceptions.Count == 2 && ReferenceEquals(aggregate.InnerExceptions[0], operation) && aggregate.InnerExceptions[1] is New_PlayerPrefixCleanupException, "operation first, then actual retained-prefix cleanup error");
        var cleanup = (New_PlayerPrefixCleanupException)aggregate.InnerExceptions[1];
        C(ReferenceEquals(Field(cleanup, "owner"), failedOwner) && cleanup.InnerException is AggregateException errors2 && errors2.InnerExceptions.Count == 2, "nested aggregate retains original prefix and both errors");
        AssertRetainedOwner(failedOwner!, retained, retainedResources, [38, 39], unused); R<ObjectDisposedException>(() => oldView!.ObserveByte(0), "operation and cleanup failure closes prior view");
        C(retained[1].CopyLatestSourceCleanupReads().SequenceEqual(Reads[1].Take(1)) && retained[2].CopyLatestSourceCleanupReads().SequenceEqual(Reads[2].Take(2)), "nested refusals record their actual stopping reads");
        Set(heldCircle!, "linkAt08", heldCircle!.Sentinel); SetProperty(heldVector!, "PointerAt00", null); // Restore only test poison before retry.
        RetryRestored(failedOwner!, cleanup, retained, retainedResources, [38, 39]); C(unused.Calls == 0, "nested retry never dispatches an unproved cleanup");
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
        for (int first = 0; first < 4; first++)
        {
            using var v = Vfs(null); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
            for (int n = 0; n < 4; n++)
            {
                int path = (first + n) % 4; using var owner = Construct(path, g);
                C(owner.Observe().ReturnedCalls == Counts[path] && g.Observe().AttemptByte == 1 && g.Observe().LoaderCalls == 1 && g.Observe().LastFileLoadReturnedNull == true, "Missing normal return preserves each fixed path and one shared attempt");
            }
            C(pool.Observe().InUse == 0 && v.Observe().ActiveFiles == 0, "Missing resources drained");
        }
        using var provider = Vfs(Sample()); using var recycle = new Recovered_KIniRecycle(); using var globals = New_PlayerMomentumGlobals.New_ConstructFresh(provider, recycle);
        bool armed = false, fired = false; var error = new Exception("actual INI Release"); P? ownerAtFailure = null;
        Hook(recycle, at => { if (at == "after-parse") armed = true; if (armed && !fired && at == "after-count-zero") { fired = true; throw error; } });
        var actual = R<Exception>(() => P.New_TestConstruct40(globals, (owner, _, _) => ownerAtFailure = owner), "actual shared INI Release failure"); faults++; Hook(recycle, null);
        C(ReferenceEquals(error, actual) && ownerAtFailure!.Observe().ReturnedCalls == 29 && ownerAtFailure.Observe().LiveHeldObjects == 0 && globals.Observe().AttemptByte == 0 && globals.ObserveRules().Rules == 2 && recycle.Observe().InUse == 0 && recycle.Observe().LiveArenaBytes == 0 && provider.Observe().ActiveFiles == 0, "Release failure drains actual local prefix/providers and preserves real partial shared rules");
        Released(ownerAtFailure!, 29);
        using var retry = P.New_Construct40CallPrefixAt4d9010(globals); Self(retry);
        C(globals.ObserveRules().Rules == 4 && globals.TryGetWorldRuleIndex(1, out int index) && index == 2 && retry.Observe().ReturnedCalls == 40, "same globals actual retry appends source rules before full suffix");
        using var old = P.New_ConstructPrefixAt4d9010(globals); var view = retry.BorrowView(); var oldView = old.BorrowView(); globals.Dispose();
        C(view.ObserveByte(0x871b4).Value == 10 && view.ObserveByte(0x875a8).Value == 0 && view.ObserveByte(0x90e88).Value == 0 && oldView.ObserveByte(0x871b4).Value == 10, "shared owner disposal preserves actual local state of old and new prefixes");
        R<ObjectDisposedException>(() => view.ReadGeneralDword(0), "new prefix borrowed globals lifetime guard"); R<ObjectDisposedException>(() => oldView.ReadRuleDword(0, 0), "old prefix borrowed globals lifetime guard");
    }
    static void Real(string settings, string oracle, string output)
    {
        var bytes = File.ReadAllBytes(settings); C(System.Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() == "3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0", "original settings input identity");
        var pak = new Recovered_KapkArchive(bytes); using var v = New_ClosedGsVfs.New_Construct(new[] { new Recovered_PakMount(0, "settings_s.pak", pak) }, []); using var pool = new Recovered_KIniRecycle(); using var g = New_PlayerMomentumGlobals.New_ConstructFresh(v, pool);
        using var owner = P.New_Construct40CallPrefixAt4d9010(g); Self(owner); var view = owner.BorrowView(); using var json = JsonDocument.Parse(File.ReadAllBytes(oracle));
        C(json.RootElement.GetProperty("RuleDwords").GetArrayLength() == 16 && json.RootElement.GetProperty("Bindings").GetArrayLength() == 464, "independent original oracle has 16 rules and 464 bindings");
        for (int i = 0; i < 16; i++) for (int k = 0; k < 14; k++) C(view.ReadRuleDword(i, k * 4) == json.RootElement.GetProperty("RuleDwords")[i][k].GetInt32(), "original settings sixteen rule values");
        foreach (var binding in json.RootElement.GetProperty("Bindings").EnumerateArray()) C(view.TryGetWorldRuleIndex(binding.GetProperty("Id").GetInt32(), out int found) && found == binding.GetProperty("ActualIndex").GetInt32(), "original settings all 464 world bindings");
        C(owner.Observe().ReturnedCalls == 40 && owner.Observe().Stage == New_PlayerPrefixStage.PendingMemberAt4d930e && g.ObserveRules().Rules == 16 && g.ObserveRules().MappedWorldIds == 464 && pool.Observe().InUse == 0 && pool.Observe().LiveArenaBytes == 0 && v.Observe().ActiveFiles == 0, "real provider cleanup precedes fixed40 publication");
        var report = new { Profile = "NEW same owner fixed first40 calls", Calls = 40, LastCall = "4d92fc", PendingCall = "4d930e", PendingEntry = "92dba8", PendingOffset = "90ec8", Attempt = g.Observe().AttemptByte, LoaderCalls = g.Observe().LoaderCalls, Rules = g.ObserveRules().Rules, Bindings = 464, UnresolvedIndependentMembers = 21, InventoryReductionFromComposition = 0, PlayerMaterialized = false };
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!); File.WriteAllText(output, JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true }) + "\n");
    }
    static void Main(string[] args)
    {
        if (args.Length != 3) throw new ArgumentException("settings, oracle, output");
        FixedEntries(); Boundaries(); CleanupRetention(); SharedState(); Real(args[0], args[1], args[2]);
        Console.WriteLine($"PASS: {checks} assertions; {faults} managed failures; fixed33/34/37/40 same owner; warm CLR allocation33={allocations[0]}, allocation34={allocations[1]}, allocation37={allocations[2]}, allocation40={allocations[3]}");
    }
}
