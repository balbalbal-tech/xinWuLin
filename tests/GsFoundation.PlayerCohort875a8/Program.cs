using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using M = Jianxia2.Server.GS.Actors.Recovered_Player875a8Member;
using G = Jianxia2.Server.GS.Actors.New_OwnedPlayer875a8Members;
using B = Jianxia2.Server.GS.Actors.Recovered_Player875a8Byte;
using K = Jianxia2.Server.GS.Actors.Recovered_Player875a8ByteKind;
using P = Jianxia2.Server.GS.Actors.New_Player875a8Point;
using GP = Jianxia2.Server.GS.Actors.New_Player875a8CohortPoint;

static class Program
{
    static int assertions, failures, constructionBoundaries, cleanupBoundaries, cohortBoundaries;
    // Independent literals transcribed from parent-cleanup-audit.json and adjacent-audit.json.
    // These expectations never read Player875a8Facts or execute native source.
    static readonly int[] Entries = [0x4f367a, 0xa83328, 0x4f2e1e];
    static readonly int[] Offsets = [0x875a8, 0x90be8, 0x90e88];
    static readonly int[] Extents = [0x9624, 0x29c, 0x40];
    static readonly Recovered_Player875a8Write[][] Writes =
    [
        [
            new(0x4f2b71, 0, 0x2588, K.Scalar, 0),
            new(0x4f2b71, 0x2588, 0x2588, K.Scalar, 0),
            new(0x4f2b71, 0x4b10, 0x2588, K.Scalar, 0),
            new(0x4f2b71, 0x7098, 0x2588, K.Scalar, 0),
            new(0x4f43b7, 0x9620, 4, K.Scalar, 0)
        ],
        [
            new(0xa8333b, 0x160, 0x8, K.Scalar, 0x0),
            new(0x9c10b3, 0x1c0, 0x4, K.Scalar, 0x0),
            new(0x9c10be, 0x1c8, 0x8, K.Scalar, 0x0),
            new(0x9c10ca, 0x1d0, 0x8, K.Scalar, 0x0),
            new(0x9c10d6, 0x1d8, 0x8, K.Scalar, 0x0),
            new(0x9c10e2, 0x1e0, 0x8, K.Scalar, 0x0),
            new(0x9c181e, 0x1c0, 0x4, K.Scalar, 0x0),
            new(0x9c1829, 0x1c8, 0x8, K.Scalar, 0x0),
            new(0x9c183d, 0x1d0, 0x8, K.SelfReference, 0x1c0),
            new(0x9c184d, 0x1d8, 0x8, K.SelfReference, 0x1c0),
            new(0xa8cc48, 0x238, 0x8, K.Scalar, 0x0),
            new(0xa8cc53, 0x240, 0x8, K.Scalar, 0x0),
            new(0xa8cc5f, 0x248, 0x8, K.Scalar, 0x0),
            new(0xa8cc86, 0x250, 0x8, K.Scalar, 0x0),
            new(0xa8cc91, 0x258, 0x8, K.Scalar, 0x0),
            new(0xa8c750, 0x250, 0x8, K.SelfReference, 0x250),
            new(0xa8c75b, 0x258, 0x8, K.SelfReference, 0x250),
            new(0xa83393, 0x260, 0x3c, K.Scalar, 0x0),
            new(0xa833a9, 0x0, 0x160, K.Scalar, 0x0),
            new(0xa833b9, 0x0, 0x8, K.SymbolicFunction, 0xa8390c),
            new(0xa833c0, 0x8, 0x8, K.Scalar, 0x0),
            new(0xa833d3, 0x10, 0x8, K.SymbolicFunction, 0xa83930),
            new(0xa833db, 0x18, 0x8, K.Scalar, 0x0),
            new(0xa833ee, 0x20, 0x8, K.SymbolicFunction, 0xa8398e),
            new(0xa833f6, 0x28, 0x8, K.Scalar, 0x0),
            new(0xa83409, 0x30, 0x8, K.SymbolicFunction, 0xa839ec),
            new(0xa83411, 0x38, 0x8, K.Scalar, 0x0),
            new(0xa83424, 0x40, 0x8, K.SymbolicFunction, 0xa83a4a),
            new(0xa8342c, 0x48, 0x8, K.Scalar, 0x0),
            new(0xa8343f, 0x50, 0x8, K.SymbolicFunction, 0xa83aa8),
            new(0xa83447, 0x58, 0x8, K.Scalar, 0x0),
            new(0xa8345a, 0x60, 0x8, K.SymbolicFunction, 0xa83b06),
            new(0xa83462, 0x68, 0x8, K.Scalar, 0x0),
            new(0xa83475, 0x70, 0x8, K.SymbolicFunction, 0xa83b64),
            new(0xa8347d, 0x78, 0x8, K.Scalar, 0x0),
            new(0xa83490, 0x80, 0x8, K.SymbolicFunction, 0xa83ba0),
            new(0xa8349b, 0x88, 0x8, K.Scalar, 0x0),
            new(0xa834b1, 0x90, 0x8, K.SymbolicFunction, 0xa83bdc),
            new(0xa834bc, 0x98, 0x8, K.Scalar, 0x0),
            new(0xa834d2, 0xa0, 0x8, K.SymbolicFunction, 0xa83c2e),
            new(0xa834dd, 0xa8, 0x8, K.Scalar, 0x0),
            new(0xa834f3, 0xb0, 0x8, K.SymbolicFunction, 0xa83c80),
            new(0xa834fe, 0xb8, 0x8, K.Scalar, 0x0),
            new(0xa83514, 0xc0, 0x8, K.SymbolicFunction, 0xa83d02),
            new(0xa8351f, 0xc8, 0x8, K.Scalar, 0x0),
            new(0xa83535, 0xd0, 0x8, K.SymbolicFunction, 0xa83d84),
            new(0xa83540, 0xd8, 0x8, K.Scalar, 0x0),
            new(0xa83556, 0xe0, 0x8, K.SymbolicFunction, 0xa83e04),
            new(0xa83561, 0xe8, 0x8, K.Scalar, 0x0),
            new(0xa83577, 0xf0, 0x8, K.SymbolicFunction, 0xa83e54),
            new(0xa83582, 0xf8, 0x8, K.Scalar, 0x0),
            new(0xa83598, 0x100, 0x8, K.SymbolicFunction, 0xa83ea4),
            new(0xa835a3, 0x108, 0x8, K.Scalar, 0x0),
            new(0xa835b9, 0x110, 0x8, K.SymbolicFunction, 0xa83ef8),
            new(0xa835c4, 0x118, 0x8, K.Scalar, 0x0),
            new(0xa835da, 0x120, 0x8, K.SymbolicFunction, 0xa83f4c),
            new(0xa835e5, 0x128, 0x8, K.Scalar, 0x0),
            new(0xa835fb, 0x130, 0x8, K.SymbolicFunction, 0xa83fa0),
            new(0xa83606, 0x138, 0x8, K.Scalar, 0x0),
            new(0xa8361c, 0x140, 0x8, K.SymbolicFunction, 0xa83ff4),
            new(0xa83627, 0x148, 0x8, K.Scalar, 0x0),
            new(0xa8363d, 0x150, 0x8, K.SymbolicFunction, 0xa8404a),
            new(0xa83648, 0x158, 0x8, K.Scalar, 0x0),
        ],
        [
            new(0x4f981e, 0x0, 0x8, K.Scalar, 0x0),
            new(0x4f9829, 0x8, 0x8, K.Scalar, 0x0),
            new(0x4f9835, 0x10, 0x8, K.Scalar, 0x0),
            new(0x4f98d0, 0x18, 0x8, K.Scalar, 0x0),
            new(0x4f98db, 0x20, 0x8, K.Scalar, 0x0),
            new(0x4f98e7, 0x28, 0x8, K.Scalar, 0x0),
            new(0x4f2e4d, 0x30, 0x4, K.Scalar, 0x0),
            new(0x4f2e58, 0x38, 0x8, K.Scalar, 0x0),
        ],
    ];
    static readonly Recovered_Player875a8Read[][] Reads =
    [
        [],
        [
            new(0x4f6a2f, 0x250),
            new(0x4f43ec, 0x240),
            new(0x4f43f4, 0x238),
            new(0x4f695f, 0x248),
            new(0x4f696a, 0x238),
            new(0x4f6981, 0x238),
            new(0x9c0f42, 0x1d0),
            new(0x9c0e3e, 0x1c8),
        ],
        [
            new(0x4f3c2a, 0x20),
            new(0x4f3c32, 0x18),
            new(0x4f5fe5, 0x28),
            new(0x4f5ff0, 0x18),
            new(0x4f6018, 0x18),
            new(0x4f3ba2, 0x8),
            new(0x4f3baa, 0x0),
            new(0x4f5efb, 0x10),
            new(0x4f5f06, 0x0),
            new(0x4f5f1d, 0x0),
        ],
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

    static void Check(bool condition, string message)
    {
        assertions++;
        if (!condition) throw new Exception("FAIL: " + message);
    }

    static T Throws<T>(Action action, string message) where T : Exception
    {
        try { action(); }
        catch (Exception error)
        {
            if (error is T expected) { assertions++; return expected; }
            throw new Exception("FAIL wrong exception: " + message, error);
        }
        throw new Exception("FAIL missing exception: " + message);
    }

    static FieldInfo PrivateField(object instance, string name) =>
        instance.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)
        ?? throw new Exception("Missing test inspection field: " + name);
    static object? Field(object instance, string name) => PrivateField(instance, name).GetValue(instance);
    static T Held<T>(object instance, string name) where T : class =>
        Field(instance, name) as T ?? throw new Exception("Missing actual held state: " + name);
    static void Set(object instance, string name, object? value) => PrivateField(instance, name).SetValue(instance, value);
    static void SetProperty(object instance, string name, object? value) => Set(instance, "<" + name + ">k__BackingField", value);
    static M Create(int profile) => profile switch
    {
        0 => M.Recovered_ConstructAt4f367a(),
        1 => M.Recovered_ConstructAtA83328(),
        2 => M.Recovered_ConstructAt4f2e1e(),
        _ => throw new ArgumentOutOfRangeException(nameof(profile))
    };

    static B[] Oracle(int profile, int count = int.MaxValue)
    {
        var bytes = new B[Extents[profile]];
        foreach (var write in Writes[profile].Take(count))
        {
            for (int i = 0; i < write.Width; i++)
            {
                bytes[write.Offset + i] = write.Kind switch
                {
                    K.Scalar => new(K.Scalar, unchecked((byte)((ulong)write.Value >> (8 * Math.Min(i, 7)))), null, null, null),
                    K.SelfReference => new(K.SelfReference, null, null, checked((int)write.Value), null),
                    K.SymbolicFunction => new(K.SymbolicFunction, null, checked((int)write.Value), null,
                        Functions.Single(f => f.SourceAddress == write.Value).SourceSymbol),
                    _ => throw new Exception("Unexpected independent write kind")
                };
            }
        }
        return bytes;
    }

    static void BytesEqual(M member, B[] expected, string context)
    {
        var copy = member.CopyByteObservations();
        Check(copy.Length == expected.Length, context + " observation extent");
        for (int offset = 0; offset < expected.Length; offset++)
            Check(member.ObserveRelativeByte(offset) == expected[offset] && copy[offset] == expected[offset],
                context + " actual known/unknown byte at " + offset);
    }

    static void WritesEqual(M member, int profile, int count = int.MaxValue) =>
        Check(member.CopyConstructionWrites().SequenceEqual(Writes[profile].Take(count)), "independent exact source write order and repetitions");

    static void ReadsEqual(M member, IEnumerable<Recovered_Player875a8Read> expected) =>
        Check(member.CopyLatestSourceCleanupReads().SequenceEqual(expected), "independent exact executed cleanup read order");

    sealed class Resources
    {
        static readonly string[] Names = ["raw", "tail", "functions", "tree", "vector0", "vector1", "circular"];
        readonly Dictionary<string, object?> values;
        readonly Dictionary<string, Array> contents;
        internal int ClearedBytes { get; }
        internal int DroppedReferences => values.Values.Count(v => v is not null);
        internal Resources(M member)
        {
            values = Names.ToDictionary(name => name, name => Field(member, name));
            contents = values.Where(pair => pair.Value is Array).ToDictionary(pair => pair.Key, pair => (Array)((Array)pair.Value!).Clone());
            ClearedBytes = values.Values.OfType<byte[]>().Sum(bytes => bytes.Length);
        }
        internal void AssertRetained(M member)
        {
            foreach (var pair in values)
            {
                Check(ReferenceEquals(Field(member, pair.Key), pair.Value), "same actual resource retained: " + pair.Key);
                if (pair.Value is Array array)
                    Check(array.Cast<object?>().SequenceEqual(contents[pair.Key].Cast<object?>()), "retained array contents unchanged: " + pair.Key);
            }
        }
        internal void AssertReleased(M member)
        {
            foreach (var pair in values)
            {
                Check(Field(member, pair.Key) is null, "actual owner reference dropped: " + pair.Key);
                if (pair.Value is byte[] bytes) Check(bytes.All(value => value == 0), "retained actual byte backing physically cleared");
                if (pair.Value is Recovered_Player875a8FunctionIdentity?[] functions)
                    Check(functions.All(value => value is null), "retained actual identity array physically cleared");
            }
        }
    }

    static void PoisonBuffers(M member)
    {
        if (Field(member, "raw") is byte[] raw) Array.Fill(raw, (byte)0xa5);
        if (Field(member, "tail") is byte[] tail) Array.Fill(tail, (byte)0x6b);
    }

    static IEnumerable<(P Point, int Index)> ConstructionPoints(int profile)
    {
        yield return (P.Construction, 0);
        for (int index = 0; index < (profile == 0 ? 1 : profile == 1 ? 3 : 0); index++)
            yield return (P.Allocation, index);
        for (int index = 1; index <= (profile == 0 ? 5 : profile == 1 ? 50 : 4); index++)
            yield return (P.Construction, index);
        yield return (P.BeforePublication, 0);
    }

    static int WriteCount(int profile, P point, int index)
    {
        if (point == P.BeforePublication) return Writes[profile].Length;
        if (point == P.Allocation || index == 0) return 0;
        if (profile == 0) return index;
        if (profile == 2) return index switch { 1 => 3, 2 => 6, 3 => 7, 4 => 8, _ => throw new Exception("Bad boundary") };
        return index switch { 1 => 1, 2 => 10, 3 => 13, 4 => 17, 5 => 18, 6 => 19, _ => index + 13 };
    }

    static IEnumerable<Recovered_Player875a8Read> AvailableReads(M member, int profile)
    {
        if (profile == 1)
        {
            if (Field(member, "circular") is not null) yield return Reads[1][0];
            if (Field(member, "vector0") is not null) foreach (var read in Reads[1].Skip(1).Take(5)) yield return read;
            if (Field(member, "tree") is not null) foreach (var read in Reads[1].Skip(6)) yield return read;
        }
        if (profile == 2)
        {
            if (Field(member, "vector1") is not null) foreach (var read in Reads[2].Take(5)) yield return read;
            if (Field(member, "vector0") is not null) foreach (var read in Reads[2].Skip(5)) yield return read;
        }
    }

    static void ReleasedSummary(M member, Resources resources, int reads, bool partial, int attempts)
    {
        Check(member.ObserveLifetime() == new New_Player875a8Lifetime(New_Player875a8Stage.Disposed, false, attempts), "actual disposed lifetime and attempts");
        Check(member.CopyCleanupSummary() == new New_Player875a8Cleanup(reads, 0, resources.ClearedBytes, resources.DroppedReferences, partial),
            "source reads/zero writes distinguished from NEW physical clearing and reference release");
        resources.AssertReleased(member);
        var before = member.CopyCleanupSummary();
        var trace = member.CopyLatestSourceCleanupReads();
        member.Dispose();
        Check(member.CopyCleanupSummary() == before && member.CopyLatestSourceCleanupReads().SequenceEqual(trace) && member.ObserveLifetime().CleanupAttempts == attempts,
            "repeat disposal emits no reads, clears, releases, or additional attempt");
    }

    static void NormalMembers()
    {
        for (int profile = 0; profile < 3; profile++)
        {
            using var member = Create(profile);
            using var independent = Create(profile);
            var view = member.BorrowView();
            BytesEqual(member, Oracle(profile), "completed member " + profile);
            WritesEqual(member, profile);
            Check(member.SourceEntry == Entries[profile] && member.SourcePlayerOffset == Offsets[profile] && member.RepresentedExtent == Extents[profile], "fixed entry, placement, and represented extent");
            Check(member.NativeSize is null && member.ProvedClassName is null && member.SourceConstructionCompleted, "no invented native size or enclosing class");
            Check(member.SourceCleanupEntry == (profile == 0 ? (int?)null : profile == 1 ? 0x4f36c0 : 0x4f2e88), "truthful cleanup entry, including no +875a8 destructor claim");
            Check(member.CleanupBasis == (profile == 0 ? Recovered_Player875a8CleanupBasis.NormalFreshParentEmitsNoMemberCall : Recovered_Player875a8CleanupBasis.ProvedFreshMemberCalls), "bounded cleanup proof basis");
            Check(member.ProvedTreeChildClassName == (profile == 1 ? "KAffairData" : null) && member.TreeSourceEntry == (profile == 1 ? 0x9ba724 : (int?)null) && member.TreeReusedRepresentationEntry == (profile == 1 ? 0x4f3ebe : (int?)null), "actual tree proof and representation entries remain distinct");
            Check(member.ObserveLifetime() == new New_Player875a8Lifetime(New_Player875a8Stage.Live, true, 0), "fresh owner holds actual resources");
            for (int offset = Extents[profile]; offset < Extents[profile] + 40; offset++) Check(member.ObserveRelativeByte(offset) == default, "unrepresented placement bytes remain unknown");
            Throws<ArgumentOutOfRangeException>(() => member.ObserveRelativeByte(-1), "negative offset");
            Throws<ArgumentOutOfRangeException>(() => member.GetFunctionIdentity(-1), "negative identity index");
            Throws<ArgumentOutOfRangeException>(() => member.GetFunctionIdentity(22), "identity upper bound");
            if (profile != 1) Throws<ArgumentOutOfRangeException>(() => member.GetFunctionIdentity(0), "no function slots on unrelated member");
            var writes = member.CopyConstructionWrites(); writes[0] = default; WritesEqual(member, profile);
            var observations = member.CopyByteObservations(); observations[0] = default;
            Check(member.ObserveRelativeByte(0) == Oracle(profile)[0], "observation snapshot is defensive");
            if (profile == 0)
            {
                var raw = Held<byte[]>(member, "raw");
                Check(raw.Length == 0x9624 && !ReferenceEquals(raw, Field(independent, "raw")), "actual independent represented raw backing");
                foreach (int offset in new[] { 0, 0x2588, 0x4b10, 0x7098, 0x9620, 0x9623 })
                {
                    raw[offset] = 0x57;
                    Check(view.ObserveRelativeByte(offset).Value == 0x57 && independent.ObserveRelativeByte(offset).Value == 0, "borrowed view reads its actual raw segment/tail");
                }
            }
            if (profile == 1)
            {
                var raw = Held<byte[]>(member, "raw"); var tail = Held<byte[]>(member, "tail");
                Check(raw.Length == 0x168 && tail.Length == 0x3c && !ReferenceEquals(raw, Field(independent, "raw")) && !ReferenceEquals(tail, Field(independent, "tail")), "actual independently owned prefix and tail backing");
                raw[8] = 0x71; raw[0x167] = 0x72; tail[0x3b] = 0x73;
                Check(view.ObserveRelativeByte(8).Value == 0x71 && view.ObserveRelativeByte(0x167).Value == 0x72 && view.ObserveRelativeByte(0x29b).Value == 0x73, "view observes actual prefix, +160 word, and final tail byte");
                var functions = Held<Recovered_Player875a8FunctionIdentity?[]>(member, "functions");
                Check(functions.Length == 22 && !ReferenceEquals(functions, Field(independent, "functions")), "real independent 22-slot identity array");
                for (int index = 0; index < 22; index++)
                {
                    var identity = member.GetFunctionIdentity(index);
                    Check(identity == Functions[index] && !identity.NativeCallable && ReferenceEquals(identity, functions[index]), "exact held noncallable function identity " + index);
                }
                var original = functions[0]; functions[0] = new("test-only-symbol", 123);
                Check(view.ObserveRelativeByte(0).Address == 123 && view.ObserveRelativeByte(7).Symbol == "test-only-symbol", "function observations read actual references");
                functions[0] = null;
                Check(Enumerable.Range(0, 8).All(offset => view.ObserveRelativeByte(offset).Kind == K.Unknown), "missing held identity does not resurrect overwritten scalar zero");
                Throws<InvalidOperationException>(() => member.GetFunctionIdentity(0), "null held identity unavailable");
                functions[0] = original;
                CheckHeaders(member, independent);
                var counts = Oracle(1).GroupBy(value => value.Kind).ToDictionary(group => group.Key, group => group.Count());
                Check(counts[K.Scalar] == 288 && counts[K.SymbolicFunction] == 176 && counts[K.SelfReference] == 32 && counts[K.Unknown] == 172, "complete scalar/symbol/self/unknown byte partition");
            }
            if (profile == 2)
            {
                CheckHeaders(member, independent);
                Set(member, "scalar30", 0x78563412u);
                Check(Enumerable.Range(0, 4).Select(i => view.ObserveRelativeByte(0x30 + i).Value).SequenceEqual(new byte?[] { 0x12, 0x34, 0x56, 0x78 }), "scalar observation reads actual little-endian value");
                Set(member, "scalar30", 0u); Set(member, "pointer38", new object());
                Check(Enumerable.Range(0x38, 8).All(offset => view.ObserveRelativeByte(offset).Kind == K.Unknown), "nonnull actual pointer is not reported as known zero");
                Set(member, "pointer38", null);
                Check(Oracle(2).Count(value => value.Kind == K.Unknown) == 4, "unwritten +34..+37 padding only");
            }
            PoisonBuffers(member);
            var resources = new Resources(member);
            member.Dispose();
            ReadsEqual(member, Reads[profile]);
            ReleasedSummary(member, resources, Reads[profile].Length, false, 1);
            var reads = member.CopyLatestSourceCleanupReads();
            if (reads.Length != 0) { reads[0] = default; ReadsEqual(member, Reads[profile]); }
            Throws<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "retained member view invalidated");
            Throws<ObjectDisposedException>(() => member.BorrowView(), "cannot borrow disposed member");
            Throws<ObjectDisposedException>(() => member.CopyByteObservations(), "disposed snapshot guarded");
            Throws<ObjectDisposedException>(() => member.GetFunctionIdentity(0), "disposed function access guarded");
            Check(independent.ObserveLifetime().Stage == New_Player875a8Stage.Live, "unrelated owner survives cleanup");
        }
    }

    static void CheckHeaders(M member, M independent)
    {
        if (member.SourceEntry == 0xa83328)
        {
            var tree = Held<Recovered_FreshTreeHeader>(member, "tree"); var otherTree = Held<Recovered_FreshTreeHeader>(independent, "tree");
            Check(!ReferenceEquals(tree, otherTree) && !ReferenceEquals(tree.HeaderAt08, otherTree.HeaderAt08), "real independently returned tree and sentinel");
            Check(tree.DwordAt08 == 0 && tree.RootAt10 is null && tree.CountAt28 == 0 && ReferenceEquals(tree.LeftAt18, tree.HeaderAt08) && ReferenceEquals(tree.RightAt20, tree.HeaderAt08), "actual fresh tree scalar/root/self-link state");
            SetProperty(tree, "DwordAt08", 0x12345678); SetProperty(tree, "CountAt28", 0x0807060504030201UL);
            Check(member.ObserveRelativeByte(0x1c0).Value == 0x78 && member.ObserveRelativeByte(0x1c3).Value == 0x12 && member.ObserveRelativeByte(0x1e0).Value == 1 && member.ObserveRelativeByte(0x1e7).Value == 8, "tree scalar observations read actual returned header");
            SetProperty(tree, "DwordAt08", 0); SetProperty(tree, "CountAt28", 0UL);
            var circular = Held<Recovered_FreshCircularHeader>(member, "circular"); var otherCircular = Held<Recovered_FreshCircularHeader>(independent, "circular");
            Check(circular.SourceConstructorEntry == 0xa8c3ee && !ReferenceEquals(circular, otherCircular) && !ReferenceEquals(circular.Sentinel, otherCircular.Sentinel), "actual independently returned fixed circular header");
            Check(ReferenceEquals(circular.LinkAt00, circular.Sentinel) && ReferenceEquals(circular.LinkAt08, circular.Sentinel), "both actual circular links point to own sentinel");
        }
        foreach (string name in member.SourceEntry == 0xa83328 ? new[] { "vector0" } : new[] { "vector0", "vector1" })
        {
            var vector = Held<Recovered_FreshVectorHeader>(member, name); var other = Held<Recovered_FreshVectorHeader>(independent, name);
            int entry = member.SourceEntry == 0xa83328 ? 0xa8c3d4 : name == "vector0" ? 0x4f3b66 : 0x4f3bee;
            Check(vector.SourceConstructorEntry == entry && !ReferenceEquals(vector, other) && vector.PointerAt00 is null && vector.PointerAt08 is null && vector.PointerAt10 is null, "actual independent returned vector with fixed source entry");
        }
    }

    static void PartialConstructionAndRealClears()
    {
        for (int profile = 0; profile < 3; profile++)
        {
            var visited = new List<(P, int)>();
            int currentProfile = profile;
            using var member = M.New_TestConstruct(profile, (actual, point, index) =>
            {
                if (point is P.CleanupRead or P.BeforeDrop) return;
                visited.Add((point, index));
                int count = WriteCount(currentProfile, point, index);
                Check(actual.SourceConstructionCompleted == (point == P.BeforePublication) && actual.ObserveLifetime().Stage == New_Player875a8Stage.Live, "source completion precedes only NEW publication callback");
                WritesEqual(actual, currentProfile, count);
                BytesEqual(actual, Oracle(currentProfile, count), "partial construction " + currentProfile + "/" + point + "/" + index);
                if (currentProfile == 0)
                {
                    int expectedMask = count == 0 ? 0 : (1 << count) - 1;
                    Check((int)Field(actual, "knownRawSegments")! == expectedMask, "exact completed raw segments plus separate tail knownness");
                }
                if (currentProfile == 1 && Field(actual, "functions") is Recovered_Player875a8FunctionIdentity?[] array)
                {
                    int installed = count <= 19 ? 0 : (count - 18) / 2;
                    Check(array.Count(identity => identity is not null) == installed, "only executed identity assignments are present");
                    for (int slot = 0; slot < installed; slot++) Check(actual.GetFunctionIdentity(slot) == Functions[slot], "partial held identity matches source");
                    if (installed < 22) Throws<InvalidOperationException>(() => actual.GetFunctionIdentity(installed), "unexecuted identity assignment is unavailable");
                }
                // CLR allocation zeros do not establish source knownness. Poison the actual arrays
                // before the source clears; following boundaries must show the real cleared bytes.
                if (point == P.Allocation)
                {
                    if (index == 0) Array.Fill(Held<byte[]>(actual, "raw"), (byte)0xb6);
                    if (currentProfile == 1 && index == 1) Array.Fill(Held<byte[]>(actual, "tail"), (byte)0xc7);
                }
                if (currentProfile == 2 && point == P.Construction && index == 0)
                {
                    Set(actual, "scalar30", uint.MaxValue); Set(actual, "pointer38", new object());
                }
                if (currentProfile == 1 && point == P.Construction && index >= 7 && index % 2 == 1)
                {
                    int slot = (index - 7) / 2;
                    Array.Fill(Held<byte[]>(actual, "raw"), (byte)0xd8, slot * 16 + 8, 8);
                    Check(actual.ObserveRelativeByte(slot * 16 + 8).Value == 0xd8, "actual trailing qword poisoned after identity and before repeated clear");
                }
                if (currentProfile == 1 && point == P.Construction && index >= 8 && index % 2 == 0)
                {
                    int slot = (index - 8) / 2;
                    Check(Held<byte[]>(actual, "raw").Skip(slot * 16 + 8).Take(8).All(value => value == 0), "each repeated trailing qword clear really executes");
                }
            });
            Check(visited.SequenceEqual(ConstructionPoints(profile)), "all and only available construction/allocation/publication callbacks executed in order");
            BytesEqual(member, Oracle(profile), "actual poison cleared by completed constructor");
        }
        Throws<ArgumentOutOfRangeException>(() => M.New_TestConstruct(-1, (_, _, _) => { }), "invalid negative profile");
        Throws<ArgumentOutOfRangeException>(() => M.New_TestConstruct(3, (_, _, _) => { }), "invalid high profile");
    }

    static void ConstructionFailures()
    {
        for (int profile = 0; profile < 3; profile++)
        foreach (var target in ConstructionPoints(profile))
        {
            var operation = new Exception("test construction boundary");
            M? captured = null; Resources? resources = null; Recovered_Player875a8View? view = null;
            Recovered_Player875a8Read[] expectedReads = [];
            var actual = Throws<Exception>(() => M.New_TestConstruct(profile, (member, point, index) =>
            {
                if (point != target.Point || index != target.Index) return;
                captured = member; view = member.BorrowView();
                int count = WriteCount(profile, point, index);
                BytesEqual(member, Oracle(profile, count), "throwing partial constructor"); WritesEqual(member, profile, count);
                PoisonBuffers(member); resources = new(member); expectedReads = AvailableReads(member, profile).ToArray();
                throw operation;
            }), "construction boundary failure");
            failures++; constructionBoundaries++;
            Check(ReferenceEquals(actual, operation) && captured is not null && captured.SourceConstructionCompleted == (target.Point == P.BeforePublication), "same operation exception and truthful source-completion state");
            ReleasedSummary(captured!, resources!, expectedReads.Length, true, 1);
            ReadsEqual(captured!, expectedReads); WritesEqual(captured!, profile, WriteCount(profile, target.Point, target.Index));
            Throws<ObjectDisposedException>(() => view!.ObserveRelativeByte(0), "failed-constructor borrowed view cannot outlive owner");
        }
        Check(constructionBoundaries == 69, "finite coverage of 69 available member construction boundaries");
    }

    static void CleanupFailures()
    {
        for (int profile = 0; profile < 3; profile++)
        foreach (var target in Enumerable.Range(0, Reads[profile].Length).Select(index => (P.CleanupRead, index)).Append((P.BeforeDrop, 0)))
        {
            using var member = Create(profile); var view = member.BorrowView(); PoisonBuffers(member);
            var resources = new Resources(member); var error = new Exception("test cleanup callback");
            member.Fault = (_, point, index) => { if (point == target.Item1 && index == target.Item2) throw error; };
            Check(ReferenceEquals(Throws<Exception>(member.Dispose, "cleanup callback failure"), error), "same cleanup callback exception");
            failures++; cleanupBoundaries++;
            int reads = target.Item1 == P.CleanupRead ? target.Item2 + 1 : Reads[profile].Length;
            Check(member.ObserveLifetime() == new New_Player875a8Lifetime(New_Player875a8Stage.CleanupIncomplete, true, 1), "failed cleanup closes access but retains owner");
            Check(member.CopyCleanupSummary() == new New_Player875a8Cleanup(reads, 0, 0, 0, false), "failure reports only actually executed reads and no release");
            ReadsEqual(member, Reads[profile].Take(reads)); resources.AssertRetained(member);
            Throws<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "cleanup-incomplete retained view is guarded");
            Throws<ObjectDisposedException>(() => member.BorrowView(), "cleanup-incomplete new borrow is guarded");
            member.Fault = null; member.Dispose();
            ReadsEqual(member, Reads[profile]); ReleasedSummary(member, resources, Reads[profile].Length, false, 2);
        }
        Check(cleanupBoundaries == 21, "finite coverage of all 18 source-read and three before-drop callbacks");
    }

    static void OperationAndCleanupFailures()
    {
        // Every constructor callback is paired with the available BeforeDrop callback.
        // Read callbacks are also faulted individually after the fully initialized prepublication boundary.
        for (int profile = 0; profile < 3; profile++)
        foreach (var construction in ConstructionPoints(profile))
        {
            var cleanupTargets = new List<(P Point, int Index)> { (P.BeforeDrop, 0) };
            if (construction.Point == P.BeforePublication)
                cleanupTargets.AddRange(Enumerable.Range(0, Reads[profile].Length).Select(index => (P.CleanupRead, index)));
            foreach (var cleanupTarget in cleanupTargets)
            {
                var operation = new Exception("test unpublished operation"); var cleanupError = new Exception("test partial cleanup");
                M? owner = null; Resources? resources = null; Recovered_Player875a8View? view = null;
                Recovered_Player875a8Read[] available = [];
                var aggregate = Throws<AggregateException>(() => M.New_TestConstruct(profile, (member, point, index) =>
                {
                    if (point == construction.Point && index == construction.Index)
                    {
                        owner = member; view = member.BorrowView(); PoisonBuffers(member);
                        resources = new(member); available = AvailableReads(member, profile).ToArray(); throw operation;
                    }
                    if (point == cleanupTarget.Point && index == cleanupTarget.Index) throw cleanupError;
                }), "operation plus retained member cleanup");
                failures++;
                Check(aggregate.InnerExceptions.Count == 2 && ReferenceEquals(aggregate.InnerExceptions[0], operation) && aggregate.InnerExceptions[1] is New_Player875a8MemberCleanupException, "operation-first aggregate retains typed actual owner");
                var keeper = (New_Player875a8MemberCleanupException)aggregate.InnerExceptions[1];
                Check(ReferenceEquals(keeper.InnerException, cleanupError), "member keeper preserves exact cleanup error");
                int reads = cleanupTarget.Point == P.BeforeDrop ? available.Length : cleanupTarget.Index + 1;
                Check(owner!.ObserveLifetime() == new New_Player875a8Lifetime(New_Player875a8Stage.CleanupIncomplete, resources!.DroppedReferences > 0, 1), "failed construction cleanup retains actual partial resources");
                resources.AssertRetained(owner); ReadsEqual(owner, available.Take(reads));
                Check(owner.CopyCleanupSummary() == new New_Player875a8Cleanup(reads, 0, 0, 0, true), "partial-failure summary does not claim a completed drop");
                Throws<ObjectDisposedException>(() => view!.ObserveRelativeByte(0), "aggregate-retained view remains closed");
                owner.Fault = null; keeper.New_RetryCleanup();
                ReadsEqual(owner, available); ReleasedSummary(owner, resources, available.Length, true, 2);
                keeper.New_RetryCleanup(); Check(owner.ObserveLifetime().CleanupAttempts == 2, "keeper retry is idempotent after success");
            }
        }
    }

    sealed class Uncalled : IDisposable
    {
        internal int Calls;
        public void Dispose() { Calls++; }
    }

    static void NonfreshCase(M member, Action restorePoison, int profile, int expectedReads, int observedOffset, Uncalled? uncalled = null)
    {
        var view = member.BorrowView();
        Check(member.ObserveRelativeByte(observedOffset).Kind == K.Unknown || member.ObserveRelativeByte(observedOffset).Value != 0,
            "observations reflect deliberately nonfresh actual header storage");
        PoisonBuffers(member); var resources = new Resources(member);
        Throws<InvalidOperationException>(member.Dispose, "unproved nonfresh member cleanup refused"); failures++;
        Check(member.ObserveLifetime().Stage == New_Player875a8Stage.CleanupIncomplete && member.ObserveLifetime().HoldsState, "nonfresh actual owner remains held");
        resources.AssertRetained(member); ReadsEqual(member, Reads[profile].Take(expectedReads));
        Check(member.CopyCleanupSummary() == new New_Player875a8Cleanup(expectedReads, 0, 0, 0, false), "nonfresh refusal occurs before physical release");
        if (uncalled is not null) Check(uncalled.Calls == 0, "unknown pointed object is never disposed or invoked");
        Throws<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "nonfresh member view closes on refusal");
        // Test-only restoration of deliberate poison. Production retry performs no repair.
        restorePoison(); member.Dispose();
        ReadsEqual(member, Reads[profile]); ReleasedSummary(member, resources, Reads[profile].Length, false, 2);
        if (uncalled is not null) Check(uncalled.Calls == 0, "retry does not invoke unknown nonfresh callbacks");
    }

    static void NonfreshHeaders()
    {
        foreach (string name in new[] { "linkAt00", "linkAt08" })
        {
            using var member = Create(1); var header = Held<Recovered_FreshCircularHeader>(member, "circular");
            var other = Recovered_FreshCircularHeader.Recovered_ConstructAtA8c3ee(); Set(header, name, other.Sentinel);
            NonfreshCase(member, () => Set(header, name, header.Sentinel), 1, 1, name == "linkAt00" ? 0x250 : 0x258);
        }
        foreach (string name in new[] { "leftAt18", "rightAt20", "RootAt10", "DwordAt08", "CountAt28" })
        {
            using var member = Create(1); var header = Held<Recovered_FreshTreeHeader>(member, "tree");
            var other = Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe(); Action restore;
            int offset;
            if (name is "leftAt18" or "rightAt20")
            {
                Set(header, name, other.HeaderAt08); restore = () => Set(header, name, header.HeaderAt08); offset = name == "leftAt18" ? 0x1d0 : 0x1d8;
            }
            else if (name == "RootAt10")
            {
                SetProperty(header, name, other.HeaderAt08); restore = () => SetProperty(header, name, null); offset = 0x1c8;
            }
            else if (name == "DwordAt08")
            {
                SetProperty(header, name, 1); restore = () => SetProperty(header, name, 0); offset = 0x1c0;
            }
            else
            {
                SetProperty(header, name, 1UL); restore = () => SetProperty(header, name, 0UL); offset = 0x1e0;
            }
            NonfreshCase(member, restore, 1, name == "leftAt18" ? 7 : 8, offset);
        }
        for (int profile = 1; profile <= 2; profile++)
        foreach (string name in profile == 1 ? new[] { "vector0" } : new[] { "vector1", "vector0" })
        foreach (string property in new[] { "PointerAt00", "PointerAt08", "PointerAt10" })
        {
            using var member = Create(profile); var header = Held<Recovered_FreshVectorHeader>(member, name); var poison = new Uncalled();
            SetProperty(header, property, poison);
            int baseRead = profile == 1 ? 1 : name == "vector1" ? 0 : 5;
            int baseOffset = profile == 1 ? 0x238 : name == "vector1" ? 0x18 : 0;
            int pointerOffset = property == "PointerAt00" ? 0 : property == "PointerAt08" ? 8 : 16;
            NonfreshCase(member, () => SetProperty(header, property, null), profile, baseRead + (property == "PointerAt10" ? 5 : 2), baseOffset + pointerOffset, poison);
        }
    }

    static IEnumerable<(GP Point, int Index)> CohortConstructionPoints()
    {
        for (int index = 0; index < 3; index++)
        {
            yield return (GP.BeforeMember, index); yield return (GP.AfterMember, index);
        }
        yield return (GP.BeforePublication, 3);
    }

    static int CohortCount(GP point, int index) => point == GP.BeforePublication ? 3 : point == GP.BeforeMember ? index : index + 1;

    static void CohortNormalAndConstructionFailures()
    {
        using (var cohort = G.New_ConstructSourceOrder())
        {
            Check(cohort.ConstructedMembers == 3 && cohort.LiveHeldMembers == 3 && cohort.Stage == New_Player875a8Stage.Live, "exactly three independently owned source-order members");
            var members = Enumerable.Range(0, 3).Select(index => cohort.HeldForTest(index)!).ToArray();
            var views = Enumerable.Range(0, 3).Select(cohort.BorrowView).ToArray();
            var resources = members.Select(member => new Resources(member)).ToArray();
            for (int profile = 0; profile < 3; profile++)
            {
                Check(members[profile].SourceEntry == Entries[profile] && members[profile].SourcePlayerOffset == Offsets[profile], "actual correct source factory held in each cohort slot");
                var expected = Oracle(profile);
                for (int offset = 0; offset < expected.Length; offset++)
                    Check(views[profile].ObserveRelativeByte(offset) == expected[offset], "borrowed cohort view observes actual held member");
            }
            Throws<ArgumentOutOfRangeException>(() => cohort.BorrowView(-1), "negative cohort borrow");
            Throws<ArgumentOutOfRangeException>(() => cohort.BorrowView(3), "cohort borrow upper bound");
            var releases = new List<int>();
            cohort.Fault = (owner, point, index) =>
            {
                Check(point == GP.AfterRelease && owner.HeldForTest(index) is null && members[index].ObserveLifetime().Stage == New_Player875a8Stage.Disposed, "release callback follows actual member release");
                releases.Add(index);
                Check(owner.LiveHeldMembers == index, "reverse drain retains only unreleased predecessors");
            };
            cohort.Dispose(); cohort.Dispose();
            Check(releases.SequenceEqual(new[] { 2, 1, 0 }) && cohort.CopyCleanupOffsets().SequenceEqual(Offsets.Reverse()), "real reverse-order member release, once per member");
            Check(cohort.Stage == New_Player875a8Stage.Disposed && cohort.LiveHeldMembers == 0 && cohort.ConstructedMembers == 3, "disposed cohort remembers source prefix but holds no members");
            var trace = cohort.CopyCleanupOffsets(); trace[0] = 0; Check(cohort.CopyCleanupOffsets()[0] == Offsets[2], "cohort release history is defensive");
            for (int profile = 0; profile < 3; profile++)
            {
                ReadsEqual(members[profile], Reads[profile]); ReleasedSummary(members[profile], resources[profile], Reads[profile].Length, false, 1);
                Throws<ObjectDisposedException>(() => views[profile].ObserveRelativeByte(0), "retained cohort view invalidated");
            }
            Throws<ObjectDisposedException>(() => cohort.BorrowView(0), "disposed cohort cannot lend new view");
        }
        foreach (var target in CohortConstructionPoints())
        {
            var operation = new Exception("test cohort construction boundary"); G? captured = null;
            M[] held = []; Recovered_Player875a8View[] views = [];
            var actual = Throws<Exception>(() => G.New_TestConstruct((cohort, point, index) =>
            {
                if (point != target.Point || index != target.Index) return;
                captured = cohort; int count = CohortCount(point, index);
                Check(cohort.ConstructedMembers == count && cohort.LiveHeldMembers == count, "cohort boundary contains exactly completed source prefix");
                held = Enumerable.Range(0, count).Select(slot => cohort.HeldForTest(slot)!).ToArray();
                views = Enumerable.Range(0, count).Select(cohort.BorrowView).ToArray();
                Check(Enumerable.Range(count, 3 - count).All(slot => cohort.HeldForTest(slot) is null), "later cohort members have not been preexecuted");
                throw operation;
            }), "cohort construction failure");
            failures++; cohortBoundaries++;
            Check(ReferenceEquals(actual, operation) && captured!.Stage == New_Player875a8Stage.Disposed && captured.LiveHeldMembers == 0, "same cohort operation error after real predecessor drain");
            Check(captured!.CopyCleanupOffsets().SequenceEqual(Offsets.Take(held.Length).Reverse()), "partial cohort drains actual completed prefix in reverse");
            foreach (var member in held) Check(member.ObserveLifetime() == new New_Player875a8Lifetime(New_Player875a8Stage.Disposed, false, 1), "actual completed child released once");
            foreach (var view in views) Throws<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "failed cohort construction view closed");
        }
        Check(cohortBoundaries == 7, "all seven exposed cohort construction callbacks faulted");
    }

    static void CohortReleaseFailures()
    {
        for (int target = 0; target < 3; target++)
        {
            using var cohort = G.New_ConstructSourceOrder();
            var members = Enumerable.Range(0, 3).Select(index => cohort.HeldForTest(index)!).ToArray();
            var error = new Exception("test after-release callback");
            cohort.Fault = (_, point, index) => { if (point == GP.AfterRelease && index == target) throw error; };
            Check(ReferenceEquals(Throws<Exception>(cohort.Dispose, "after-release callback failure"), error), "same callback error despite actual successful release");
            failures++;
            Check(cohort.Stage == New_Player875a8Stage.Disposed && cohort.LiveHeldMembers == 0 && cohort.CopyCleanupOffsets().SequenceEqual(Offsets.Reverse()), "after-release error still drains every other member");
            Check(members.All(member => member.ObserveLifetime().CleanupAttempts == 1 && !member.ObserveLifetime().HoldsState), "no already released member retained after callback failure");
            cohort.Dispose(); Check(cohort.CopyCleanupOffsets().Length == 3, "after-release callback failure cannot duplicate disposal");
        }
        using (var cohort = G.New_ConstructSourceOrder())
        {
            Exception[] errors = [new("release zero"), new("release one"), new("release two")];
            cohort.Fault = (_, point, index) => { if (point == GP.AfterRelease) throw errors[index]; };
            var aggregate = Throws<AggregateException>(cohort.Dispose, "all release callbacks fail"); failures++;
            Check(aggregate.InnerExceptions.SequenceEqual(errors.Reverse()) && cohort.Stage == New_Player875a8Stage.Disposed && cohort.LiveHeldMembers == 0, "reverse callback errors aggregate after all real owners drain");
            cohort.Dispose(); Check(cohort.CopyCleanupOffsets().SequenceEqual(Offsets.Reverse()), "aggregate of release callbacks remains idempotent");
        }
        foreach (var construction in CohortConstructionPoints())
        for (int releaseIndex = 0; releaseIndex < CohortCount(construction.Point, construction.Index); releaseIndex++)
        {
            var operation = new Exception("cohort unpublished operation"); var cleanup = new Exception("cohort release callback"); G? owner = null;
            var aggregate = Throws<AggregateException>(() => G.New_TestConstruct((cohort, point, index) =>
            {
                if (point == construction.Point && index == construction.Index) { owner = cohort; throw operation; }
                if (point == GP.AfterRelease && index == releaseIndex) throw cleanup;
            }), "cohort operation plus callback error"); failures++;
            Check(aggregate.InnerExceptions.Count == 2 && ReferenceEquals(aggregate.InnerExceptions[0], operation) && ReferenceEquals(aggregate.InnerExceptions[1], cleanup), "operation remains first when completed child release callback fails");
            Check(owner!.Stage == New_Player875a8Stage.Disposed && owner.LiveHeldMembers == 0 && owner.CopyCleanupOffsets().SequenceEqual(Offsets.Take(CohortCount(construction.Point, construction.Index)).Reverse()), "operation/callback aggregate still drains completed actual prefix");
        }
    }

    static void CohortNonfreshFailures()
    {
        foreach (var failedProfiles in new[] { new[] { 1 }, new[] { 2 }, new[] { 1, 2 } })
        {
            using var cohort = G.New_ConstructSourceOrder();
            var members = Enumerable.Range(0, 3).Select(index => cohort.HeldForTest(index)!).ToArray();
            var views = Enumerable.Range(0, 3).Select(cohort.BorrowView).ToArray();
            var circular = Held<Recovered_FreshCircularHeader>(members[1], "circular");
            var vector = Held<Recovered_FreshVectorHeader>(members[2], "vector1");
            var otherSentinel = Recovered_FreshCircularHeader.Recovered_ConstructAtA8c3ee().Sentinel; var poison = new Uncalled();
            if (failedProfiles.Contains(1)) Set(circular, "linkAt00", otherSentinel);
            if (failedProfiles.Contains(2)) SetProperty(vector, "PointerAt10", poison);
            foreach (var member in members) PoisonBuffers(member);
            var resources = members.Select(member => new Resources(member)).ToArray();
            var keeper = Throws<New_Player875a8CohortCleanupException>(cohort.Dispose, "one/two nonfresh actual cohort owners"); failures++;
            int[] successful = Enumerable.Range(0, 3).Reverse().Where(index => !failedProfiles.Contains(index)).Select(index => Offsets[index]).ToArray();
            Check(cohort.Stage == New_Player875a8Stage.CleanupIncomplete && cohort.LiveHeldMembers == failedProfiles.Length && cohort.CopyCleanupOffsets().SequenceEqual(successful), "only failed real members retained while all others drain");
            Check(poison.Calls == 0, "cohort never invokes nonfresh pointed object");
            if (failedProfiles.Length == 2)
                Check(keeper.InnerException is AggregateException nested && nested.InnerExceptions.Count == 2 && nested.InnerExceptions[0].Message.Contains("vector", StringComparison.Ordinal) && nested.InnerExceptions[1].Message.Contains("list", StringComparison.Ordinal), "two genuine member failures preserve reverse cleanup error order");
            else Check(keeper.InnerException is InvalidOperationException, "single genuine refusal kept as exact inner error type");
            for (int profile = 0; profile < 3; profile++)
            {
                if (failedProfiles.Contains(profile))
                {
                    Check(ReferenceEquals(cohort.HeldForTest(profile), members[profile]), "same failed actual member retained in cohort slot");
                    resources[profile].AssertRetained(members[profile]); ReadsEqual(members[profile], Reads[profile].Take(profile == 1 ? 1 : 5));
                }
                else
                {
                    Check(cohort.HeldForTest(profile) is null, "successful member physically removed from cohort slot");
                    ReleasedSummary(members[profile], resources[profile], Reads[profile].Length, false, 1);
                }
                Throws<ObjectDisposedException>(() => views[profile].ObserveRelativeByte(0), "all old cohort views close after any cleanup attempt");
            }
            Throws<New_Player875a8CohortCleanupException>(keeper.New_RetryCleanup, "unrestored poison still refuses cleanup"); failures++;
            Check(cohort.CopyCleanupOffsets().SequenceEqual(successful) && cohort.LiveHeldMembers == failedProfiles.Length, "failed retry cannot lose owners or repeat successful releases");
            foreach (int profile in failedProfiles) { resources[profile].AssertRetained(members[profile]); Check(members[profile].ObserveLifetime().CleanupAttempts == 2, "retry really reaches each retained member"); }
            // Restore only these explicit test mutations, then use the exception's retained owner.
            Set(circular, "linkAt00", circular.Sentinel); SetProperty(vector, "PointerAt10", null);
            keeper.New_RetryCleanup(); keeper.New_RetryCleanup();
            Check(cohort.Stage == New_Player875a8Stage.Disposed && cohort.LiveHeldMembers == 0 && cohort.CopyCleanupOffsets().SequenceEqual(successful.Concat(failedProfiles.Reverse().Select(index => Offsets[index]))), "retained cohort retry drains the same members in reverse without duplicate releases");
            foreach (int profile in failedProfiles) ReleasedSummary(members[profile], resources[profile], Reads[profile].Length, false, 3);
            Check(poison.Calls == 0, "fresh retry does not invent pointed-object cleanup");
        }
    }

    static void CohortOperationAndNonfreshFailures()
    {
        var operation = new Exception("test before cohort publication"); G? owner = null;
        M[] members = []; Resources[] resources = []; Recovered_Player875a8View[] views = [];
        Recovered_FreshCircularHeader? circular = null; Recovered_FreshVectorHeader? vector = null;
        var poison = new Uncalled();
        var aggregate = Throws<AggregateException>(() => G.New_TestConstruct((cohort, point, _) =>
        {
            if (point != GP.BeforePublication) return;
            owner = cohort; members = Enumerable.Range(0, 3).Select(index => cohort.HeldForTest(index)!).ToArray();
            views = Enumerable.Range(0, 3).Select(cohort.BorrowView).ToArray();
            circular = Held<Recovered_FreshCircularHeader>(members[1], "circular"); vector = Held<Recovered_FreshVectorHeader>(members[2], "vector1");
            Set(circular, "linkAt08", Recovered_FreshCircularHeader.Recovered_ConstructAtA8c3ee().Sentinel); SetProperty(vector, "PointerAt00", poison);
            foreach (var member in members) PoisonBuffers(member); resources = members.Select(member => new Resources(member)).ToArray();
            throw operation;
        }), "operation plus two real nonfresh cleanup failures"); failures++;
        Check(aggregate.InnerExceptions.Count == 2 && ReferenceEquals(aggregate.InnerExceptions[0], operation) && aggregate.InnerExceptions[1] is New_Player875a8CohortCleanupException, "operation-first aggregate holds actual failed cohort");
        var keeper = (New_Player875a8CohortCleanupException)aggregate.InnerExceptions[1];
        Check(keeper.InnerException is AggregateException errors && errors.InnerExceptions.Count == 2 && owner!.LiveHeldMembers == 2 && owner.CopyCleanupOffsets().SequenceEqual(new[] { Offsets[0] }), "both failed actual members retained while first member drains");
        resources[1].AssertRetained(members[1]); resources[2].AssertRetained(members[2]); resources[0].AssertReleased(members[0]);
        foreach (var view in views) Throws<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "operation-cleanup aggregate closes all cohort views");
        Set(circular!, "linkAt08", circular!.Sentinel); SetProperty(vector!, "PointerAt00", null); // test-only restoration
        keeper.New_RetryCleanup(); keeper.New_RetryCleanup();
        Check(owner!.Stage == New_Player875a8Stage.Disposed && owner.LiveHeldMembers == 0 && owner.CopyCleanupOffsets().SequenceEqual(new[] { Offsets[0], Offsets[2], Offsets[1] }) && poison.Calls == 0, "aggregate retry drains actual retained cohort without invented callbacks");
        ReleasedSummary(members[1], resources[1], 8, false, 2); ReleasedSummary(members[2], resources[2], 10, false, 2);
    }

    static void Main(string[] args)
    {
        NormalMembers(); PartialConstructionAndRealClears(); ConstructionFailures(); CleanupFailures();
        OperationAndCleanupFailures(); NonfreshHeaders(); CohortNormalAndConstructionFailures();
        CohortReleaseFailures(); CohortNonfreshFailures(); CohortOperationAndNonfreshFailures();
        string output = args.Length == 0 ? Path.Combine("runtime", "managed-result.json") : args[0];
        string fullPath = Path.GetFullPath(output); Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        var result = new
        {
            schema = "gs-player-cohort-875a8-managed-result-v1", passed = true, assertions, boundedFailureCases = failures,
            memberConstructionBoundaries = constructionBoundaries, memberCleanupCallbacks = cleanupBoundaries,
            cohortConstructionBoundaries = cohortBoundaries, cohortReleaseCallbacks = 3, sourceWriteCounts = new[] { 5, 63, 8 },
            sourceCleanupReadCounts = new[] { 0, 8, 10 }, actualMembers = 3, noncallableFunctionIdentities = 22,
            normalFreshParentEmitsNoMemberCall875a8 = true, sourceExecution = false, nativeExecution = false,
            reusedHeaderInternalFaultInjection = false,
            coverage = new[] { "actual backing and returned headers", "all known and unknown bytes", "every exposed construction callback", "every exposed cleanup callback", "repeated trailing qword clears", "retained member and cohort views", "one and two nonfresh cohort owners", "reverse draining and ordered aggregates", "test-only poison restoration and actual-owner retry", "idempotent release" }
        };
        File.WriteAllText(fullPath, JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine);
        Console.WriteLine($"PASS: {assertions} assertions; {failures} bounded failure/refusal cases; 69 member construction boundaries; 21 cleanup callbacks; 3 actual members; 22 noncallable identities; retained actual-owner retry");
    }
}
