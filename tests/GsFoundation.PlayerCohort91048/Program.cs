using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using M = Jianxia2.Server.GS.Actors.Recovered_Player91048Member;
using G = Jianxia2.Server.GS.Actors.New_OwnedPlayer91048Members;
using B = Jianxia2.Server.GS.Actors.Recovered_Player91048Byte;
using K = Jianxia2.Server.GS.Actors.Recovered_Player91048ByteKind;
using P = Jianxia2.Server.GS.Actors.New_Player91048Point;
using GP = Jianxia2.Server.GS.Actors.New_Player91048CohortPoint;
using S = Jianxia2.Server.GS.Actors.New_Player91048Stage;
using W = Jianxia2.Server.GS.Actors.Recovered_Player91048Write;
using R = Jianxia2.Server.GS.Actors.Recovered_Player91048Read;
using RK = Jianxia2.Server.GS.Actors.Recovered_Player91048ReadKind;

static class Program
{
    static int assertions, boundedFailureCases, constructionBoundaries, cleanupBoundaries;
    static int cohortConstructionBoundaries, cohortReleaseBoundaries, actualHeaderPoisonCases;
    // Independent transcription of pinned source bytes and accepted tree proof, never Player91048Facts.
    static readonly int[] Entries = [0x982888, 0xab66de, 0x79d8e4];
    static readonly int[] Offsets = [0x91048, 0x91060, 0x910b8];
    static readonly int[] Extents = [24, 84, 8];
    static readonly int[] Gaps = [0, 4, 16];
    static readonly int[] CleanupEntries = [0x4f2c18, 0xab67d0, 0x79d8fe];
    static readonly (int Site, int Entry)[] EmptyBaseCalls = [(0xab66f4, 0xabeb8a), (0xab6700, 0xabe99a), (0xab670c, 0xabecda)];
    static readonly W[][] Writes =
    [
        [new(0x98931c, 0, 8, K.Scalar, 0), new(0x989327, 8, 8, K.Scalar, 0), new(0x989333, 16, 8, K.Scalar, 0)],
        [
            new(0xab6715, 0, 8, K.Scalar, 0),
            new(0x4f99a3, 0x10, 4, K.Scalar, 0), new(0x4f99ae, 0x18, 8, K.Scalar, 0),
            new(0x4f99ba, 0x20, 8, K.Scalar, 0), new(0x4f99c6, 0x28, 8, K.Scalar, 0), new(0x4f99d2, 0x30, 8, K.Scalar, 0),
            new(0x4fcc84, 0x10, 4, K.Scalar, 0), new(0x4fcc8f, 0x18, 8, K.Scalar, 0),
            new(0x4fcca3, 0x20, 8, K.SelfReference, 0, 0x10), new(0x4fccb3, 0x28, 8, K.SelfReference, 0, 0x10),
            new(0xab6730, 0x38, 4, K.Scalar, 0), new(0xab673b, 0x3c, 4, K.Scalar, 0),
            new(0xabfd66, 0x40, 8, K.Scalar, 0), new(0xabfd71, 0x48, 8, K.Scalar, 0),
            new(0xabf8b8, 0x40, 8, K.SelfReference, 0, 0x40), new(0xabf8c3, 0x48, 8, K.SelfReference, 0, 0x40),
            new(0xab6756, 0x50, 4, K.Scalar, 0)
        ],
        [new(0x79d964, 0, 8, K.Scalar, 0)]
    ];
    static readonly R[][] CleanupReads =
    [
        [new(0x4f39b8, 8, 8, RK.Null), new(0x4f39c0, 0, 8, RK.Null), new(0x4f5bd3, 16, 8, RK.Null),
         new(0x4f5bde, 0, 8, RK.Null), new(0x4f5c06, 0, 8, RK.Null)],
        [new(0xabf803, 0x40, 8, RK.Self), new(0x4f62b8, 0x18, 8, RK.Null)],
        []
    ];
    static readonly (P Point, int Index)[][] ConstructionPoints =
    [
        [(P.Construction, 0), (P.Construction, 1), (P.BeforePublication, 0)],
        [(P.Construction, 0), (P.Construction, 1), (P.Construction, 2), (P.Construction, 3), (P.Construction, 4),
         (P.Construction, 5), (P.Construction, 6), (P.Construction, 7), (P.Construction, 8), (P.Construction, 9), (P.BeforePublication, 0)],
        [(P.Construction, 0), (P.Construction, 1), (P.BeforePublication, 0)]
    ];
    static readonly (P Point, int Index)[][] CleanupPoints =
    [
        [(P.CleanupRead, 0), (P.CleanupRead, 1), (P.CleanupRead, 2), (P.CleanupRead, 3), (P.CleanupRead, 4), (P.BeforeDrop, 0)],
        [(P.CleanupRead, 0), (P.CleanupRead, 1), (P.BeforeDrop, 0)],
        [(P.BeforeDrop, 0)]
    ];

    static void Check([DoesNotReturnIf(false)] bool condition, string message)
    { assertions++; if (!condition) throw new Exception("FAIL: " + message); }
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
    static FieldInfo PrivateField(object owner, string name) => owner.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)
        ?? throw new Exception("Missing actual-state inspection field: " + name);
    static object? Field(object owner, string name) => PrivateField(owner, name).GetValue(owner);
    static T Value<T>(object owner, string name) => (T)Field(owner, name)!;
    static void Set(object owner, string name, object? value) => PrivateField(owner, name).SetValue(owner, value);
    static string Backing(string property) => "<" + property + ">k__BackingField";
    static B Scalar(ulong value, int index) => new(K.Scalar, unchecked((byte)(value >> (8 * index))), null);
    static B Self(int offset) => new(K.SelfReference, null, offset);
    static M Create(int profile) => profile switch
    {
        0 => M.Recovered_ConstructAt982888(), 1 => M.Recovered_ConstructAtAb66de(), 2 => M.Recovered_ConstructAt79d8e4(),
        _ => throw new ArgumentOutOfRangeException(nameof(profile))
    };
    static B[] Oracle(int profile, int count = int.MaxValue)
    {
        var bytes = new B[Extents[profile]];
        foreach (var write in Writes[profile].Take(count))
            for (int i = 0; i < write.Width; i++)
                bytes[write.Offset + i] = write.Kind == K.SelfReference ? Self(write.ReferenceOffset!.Value) : Scalar(unchecked((ulong)write.Value), i);
        return bytes;
    }
    static void BytesEqual(M member, B[] expected, string context)
    {
        Check(member.CopyByteObservations().SequenceEqual(expected), context + ": complete independent byte oracle");
        for (int i = 0; i < expected.Length; i++) Check(member.ObserveRelativeByte(i) == expected[i], context + ": byte " + i);
    }
    static int CompletedWrites(int profile, P point, int index) => point == P.BeforePublication ? Writes[profile].Length : profile switch
    {
        0 => index == 0 ? 0 : 3,
        1 => new[] { 0, 0, 0, 0, 1, 10, 11, 12, 16, 17 }[index],
        _ => index
    };
    static int CompletedBases(int profile, P point, int index) => profile != 1 ? 0 : point == P.BeforePublication ? 3 : Math.Min(index, 3);
    static int DroppedHeaders(int profile, int writes) => profile == 0 ? (writes == 3 ? 1 : 0) : profile == 1 ? (writes >= 10 ? 1 : 0) + (writes >= 16 ? 1 : 0) : 0;
    static R[] PartialReads(int profile, int writes) => profile == 0 ? (writes == 3 ? CleanupReads[0] : []) : profile == 1
        ? (writes >= 16 ? CleanupReads[1] : writes >= 10 ? [CleanupReads[1][1]] : []) : [];
    static void TracesEqual(M member, IEnumerable<R> reads, string context)
    {
        Check(member.CopyLatestSourceCleanupReads().SequenceEqual(reads), context + ": exact source read order and actual values");
        Check(member.CopyCleanupSummary().SourceWrites == 0, context + ": no invented source writes");
    }
    static void AssertReleased(M member, int profile, int attempts, bool partial, int? writeCount = null)
    {
        int completed = writeCount ?? Writes[profile].Length; var reads = PartialReads(profile, completed);
        Check(member.ObserveLifetime() == new New_Player91048Lifetime(S.Disposed, false, attempts), "released member lifetime");
        Check(member.CopyCleanupSummary() == new New_Player91048Cleanup(reads.Length, 0, DroppedHeaders(profile, completed), partial), "source reads and NEW reference drops remain separate");
        TracesEqual(member, reads, "released member");
        Check(Field(member, "vector") is null && Field(member, "tree") is null && Field(member, "circular") is null, "actual held header references are dropped");
        Check(Value<ulong>(member, "qword00") == 0 && Value<uint>(member, "dword38") == 0 && Value<uint>(member, "dword3c") == 0 && Value<uint>(member, "dword50") == 0,
            "NEW inline-value disposal clears actual scalar storage");
        Check(Value<int>(member, "knownScalars") == 0, "NEW disposal drops scalar knownness");
        Throws<ObjectDisposedException>(() => member.ObserveRelativeByte(0), "released direct observation");
        Throws<ObjectDisposedException>(() => member.CopyByteObservations(), "released bulk observation");
        Throws<ObjectDisposedException>(() => member.BorrowView(), "released new borrow");
        var before = member.CopyCleanupSummary(); var trace = member.CopyLatestSourceCleanupReads();
        member.Dispose(); member.Dispose();
        Check(member.ObserveLifetime().CleanupAttempts == attempts && member.CopyCleanupSummary() == before && member.CopyLatestSourceCleanupReads().SequenceEqual(trace), "repeat cleanup is idempotent");
    }

    static JsonDocument Audit(string name) => JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, name + ".json")));
    static JsonElement Function(JsonElement audit, int entry) => audit.GetProperty("functions").EnumerateArray().Single(f => f.GetProperty("start").GetInt32() == entry);
    static void EvidenceAndPublicSurface()
    {
        using var constructors = Audit("constructor-audit"); using var cleanups = Audit("cleanup-audit"); using var receivers = Audit("normal-receivers");
        var c = constructors.RootElement; var d = cleanups.RootElement;
        const string elfHash = "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf";
        Check(c.GetProperty("authority").GetString() == "STATIC_ORIGINAL_ELF_ONLY" && d.GetProperty("authority").GetString() == "STATIC_ORIGINAL_ELF_ONLY" &&
            c.GetProperty("elfSha256").GetString() == elfHash && d.GetProperty("elfSha256").GetString() == elfHash, "both independent artifacts pin the original static ELF");
        foreach (var f in c.GetProperty("functions").EnumerateArray())
        {
            byte[] bytes = Convert.FromHexString(f.GetProperty("hex").GetString()!);
            Check(bytes.Length == f.GetProperty("bytes").GetInt32() && bytes.Length == f.GetProperty("endExclusive").GetInt32() - f.GetProperty("start").GetInt32() &&
                Convert.ToHexString(SHA256.HashData(bytes)).Equals(f.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase), "constructor evidence length and digest");
        }
        foreach (int entry in new[] { 0xabeb8a, 0xabe99a, 0xabecda, 0x98971c, 0xac0314 })
            Check(Function(c, entry).GetProperty("hex").GetString() == "554889e548897df8c9c3", "complete ten-byte constructor empty leaf");
        foreach (int entry in new[] { 0x79d8fe, 0xabece4, 0xabe9a4, 0xabeb94 })
        {
            var f = Function(d, entry); var ins = f.GetProperty("instructions").EnumerateArray().ToArray();
            Check(f.GetProperty("endExclusive").GetInt32() - entry == 10 && string.Concat(ins.Select(i => i.GetProperty("hex").GetString())) == "554889e548897df8c9c3" &&
                f.GetProperty("directCalls").GetArrayLength() == 0, "complete ten-byte cleanup leaf has no object effects/calls");
        }
        for (int p = 0; p < 3; p++)
        {
            Check(Function(c, Entries[p]).GetProperty("exactSymbols").GetArrayLength() == 0 && Function(d, CleanupEntries[p]).GetProperty("exactSymbols").GetArrayLength() == 0,
                "nearest objdump label does not prove outer class names");
            var receiver = receivers.RootElement.EnumerateArray().Single(r => r.GetProperty("playerOffset").GetInt32() == Offsets[p]);
            Check(receiver.GetProperty("target").GetInt32() == CleanupEntries[p] && receiver.GetProperty("site").GetInt32() == new[] { 0x4da5c7, 0x4da594, 0x4da561 }[p], "independent normal cleanup has same Player receiver");
            var fresh = d.GetProperty("freshCleanup").GetProperty(new[] { "member91048", "member91060", "member910b8" }[p]);
            var reads = fresh.GetProperty("reads").EnumerateArray().Select(r => (r.GetProperty("site").GetInt32(), r.GetProperty("memberOffset").GetInt32(), r.GetProperty("width").GetInt32()));
            Check(reads.SequenceEqual(CleanupReads[p].Select(r => (r.Site, r.Offset, r.Width))) && fresh.GetProperty("objectWrites").GetArrayLength() == 0, "literal source read oracle agrees with independent cleanup artifact");
        }
        Check(d.GetProperty("freshCleanup").GetProperty("totalObjectReadCount").GetInt32() == 7 && d.GetProperty("freshCleanup").GetProperty("totalObjectWriteCount").GetInt32() == 0,
            "fresh cleanup has seven object reads and zero writes");
        foreach (string name in new[] { "member91048", "member91060" })
            Check(d.GetProperty("freshCleanup").GetProperty(name).GetProperty("freshNativeAllocatorCalls").GetArrayLength() == 0, "fresh paths make no native allocator calls");
        var parent = d.GetProperty("normalParent");
        Check(parent.GetProperty("instructionCount").GetInt32() == 264 && parent.GetProperty("calls").GetArrayLength() == 52 && parent.GetProperty("conditionalBranchCount").GetInt32() == 0 &&
            parent.GetProperty("returnSite").GetInt32() == 0x4dacd5 && parent.GetProperty("acceptedAuditMatches").GetBoolean(), "normal parent proof is complete and distinct from native EH");
        using var acceptedTree = Audit("character-construction-contract"); var tree = acceptedTree.RootElement.GetProperty("freshTreeConstruction");
        var treeShapes = tree.GetProperty("orderedWritesBeforeFinalizer").EnumerateArray().Concat(tree.GetProperty("orderedFinalizerWrites").EnumerateArray())
            .Select(w => (w.GetProperty("offset").GetInt32() + 8, w.GetProperty("width").GetInt32()));
        Check(treeShapes.SequenceEqual(Writes[1].Skip(1).Take(9).Select(w => (w.Offset, w.Width))), "nine nested tree writes use proven +8 receiver");
        string[] factories = ["Recovered_ConstructAt982888", "Recovered_ConstructAtAb66de", "Recovered_ConstructAt79d8e4"];
        var methods = typeof(M).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        Check(methods.Select(m => m.Name).Order().SequenceEqual(factories.Order()) && methods.All(m => m.ReturnType == typeof(M) && m.GetParameters().Length == 0), "only three fixed public member factories");
        Check(typeof(M).GetConstructors().Length == 0 && typeof(G).GetConstructors().Length == 0, "no generic public owner construction");
        Check(!typeof(M).Assembly.GetExportedTypes().SelectMany(t => t.GetMembers()).Any(m => m.Name.Contains("Ready", StringComparison.OrdinalIgnoreCase)), "no fabricated Player-ready surface");
        Check(Enum.GetNames<K>().SequenceEqual(new[] { "Unknown", "Scalar", "SelfReference" }), "pointer bytes remain symbolic and names stay bounded");
        Throws<ArgumentOutOfRangeException>(() => M.New_TestConstruct(-1, (_, _, _) => { }), "negative internal profile");
        Throws<ArgumentOutOfRangeException>(() => M.New_TestConstruct(3, (_, _, _) => { }), "unsupported internal profile");
    }

    static void NormalMembersAndCopies()
    {
        for (int p = 0; p < 3; p++)
        {
            var m = Create(p); var view = m.BorrowView(); var expected = Oracle(p);
            Check(m.SourceEntry == Entries[p] && m.SourcePlayerOffset == Offsets[p] && m.RepresentedExtent == Extents[p] && m.SourceCleanupEntry == CleanupEntries[p] &&
                m.NativeSize is null && m.ProvedClassName is null, "fixed evidence identity does not claim sizeof or unproved class name");
            Check(m.SourceConstructionCompleted && m.ObserveLifetime() == new New_Player91048Lifetime(S.Live, true, 0), "returned source construction is live and holds actual state");
            Check(m.CopyConstructionWrites().SequenceEqual(Writes[p]), "all exact source construction sites, widths, values, self receivers and order");
            Check(m.CopyCompletedEmptyBaseCalls().Select(x => (x.Site, x.Entry)).SequenceEqual(p == 1 ? EmptyBaseCalls : []), "three real empty base calls precede scalar initialization");
            BytesEqual(m, expected, "normal member " + p);
            for (int i = 0; i < Extents[p] + Gaps[p]; i++) Check(view.ObserveRelativeByte(i) == (i < Extents[p] ? expected[i] : default), "borrowed bytes and placement holes");
            for (int i = Extents[p]; i < Extents[p] + Gaps[p]; i++) Check(m.ObserveRelativeByte(i) == default, "placement gaps are unknown");
            Check(m.ObserveRelativeByte(int.MaxValue) == default, "unrepresented offset stays unknown");
            Throws<ArgumentOutOfRangeException>(() => m.ObserveRelativeByte(-1), "negative observation offset");
            var byteCopy = m.CopyByteObservations(); byteCopy[0] = Scalar(0xee, 0); Check(m.ObserveRelativeByte(0) == expected[0], "bytes are copied snapshots");
            var writeCopy = m.CopyConstructionWrites(); writeCopy[0] = default; Check(m.CopyConstructionWrites().SequenceEqual(Writes[p]), "writes are copied snapshots");
            var baseCopy = m.CopyCompletedEmptyBaseCalls();
            if (baseCopy.Length > 0) { baseCopy[0] = default; Check(m.CopyCompletedEmptyBaseCalls().Select(x => (x.Site, x.Entry)).SequenceEqual(EmptyBaseCalls), "empty-base call journal is a copied snapshot"); }
            var heldHeaders = new[] { Field(m, "vector"), Field(m, "tree"), Field(m, "circular") };
            Check(heldHeaders.Count(h => h is not null) == new[] { 1, 2, 0 }[p], "owner holds only actual admitted header objects");
            m.Dispose(); AssertReleased(m, p, 1, false);
            Throws<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "retained direct view closes after disposal");
            Check(m.CopyConstructionWrites().SequenceEqual(Writes[p]), "immutable construction provenance survives managed disposal");
            var readCopy = m.CopyLatestSourceCleanupReads();
            if (readCopy.Length > 0) { readCopy[0] = default; TracesEqual(m, CleanupReads[p], "cleanup read journal is a copied snapshot"); }
            if (heldHeaders[0] is Recovered_FreshVectorHeader vector) Check(vector.PointerAt00 is null && vector.PointerAt08 is null && vector.PointerAt10 is null, "dropping owner does not fabricate vector destructor writes");
            if (heldHeaders[1] is Recovered_FreshTreeHeader tree) Check(tree.RootAt10 is null && ReferenceEquals(tree.LeftAt18, tree.HeaderAt08) && ReferenceEquals(tree.RightAt20, tree.HeaderAt08), "external reference sees untouched source tree");
            if (heldHeaders[2] is Recovered_FreshCircularHeader circular) Check(ReferenceEquals(circular.LinkAt00, circular.Sentinel) && ReferenceEquals(circular.LinkAt08, circular.Sentinel), "external reference sees untouched source circular header");
        }
    }

    static void ConstructionPrefixesAndActualStorage()
    {
        for (int p = 0; p < 3; p++)
        {
            int profile = p; var seen = new List<(P, int)>();
            using var member = M.New_TestConstruct(p, (m, point, index) =>
            {
                if (point is P.CleanupRead or P.BeforeDrop) return;
                seen.Add((point, index)); int count = CompletedWrites(profile, point, index);
                Check(m.CopyConstructionWrites().SequenceEqual(Writes[profile].Take(count)), "source writes recorded only after actual completed step");
                Check(m.CopyCompletedEmptyBaseCalls().Select(x => (x.Site, x.Entry)).SequenceEqual(EmptyBaseCalls.Take(CompletedBases(profile, point, index))), "stepwise completed empty-base provenance");
                BytesEqual(m, Oracle(profile, count), "partial constructor " + profile + "/" + index);
                Check(m.SourceConstructionCompleted == (point == P.BeforePublication), "source completion set only after last constructor boundary");
                Check((Field(m, "vector") is not null) == (profile == 0 && count == 3) &&
                    (Field(m, "tree") is not null) == (profile == 1 && count >= 10) && (Field(m, "circular") is not null) == (profile == 1 && count >= 16), "actual returned headers follow completed source prefix");
            });
            Check(seen.SequenceEqual(ConstructionPoints[p]), "all and only finite member construction callbacks occur in source order");
        }
        // Poison real inline storage before its source assignment. Managed allocation defaults are not source evidence.
        var second = M.New_TestConstruct(1, (m, point, index) =>
        {
            if (point != P.Construction) return;
            if (index == 0)
            {
                Set(m, "qword00", 0xfedcba9876543210UL); Set(m, "dword38", 0x12345678U); Set(m, "dword3c", 0xa1b2c3d4U); Set(m, "dword50", 0xefcdab89U);
            }
            int count = CompletedWrites(1, point, index); BytesEqual(m, Oracle(1, count), "real poison remains unknown until corresponding source assignment");
            Check(Value<ulong>(m, "qword00") == (index < 4 ? 0xfedcba9876543210UL : 0), "qword source assignment occurs after three empty bases");
            Check(Value<uint>(m, "dword38") == (index < 6 ? 0x12345678U : 0) && Value<uint>(m, "dword3c") == (index < 7 ? 0xa1b2c3d4U : 0) &&
                Value<uint>(m, "dword50") == (index < 9 ? 0xefcdab89U : 0), "each actual inline dword has independent assignment timing");
        });
        second.Dispose(); AssertReleased(second, 1, 1, false);
        var third = M.New_TestConstruct(2, (m, point, index) =>
        {
            if (point == P.Construction && index == 0) { Set(m, "qword00", ulong.MaxValue); BytesEqual(m, Oracle(2, 0), "unwritten actual third qword remains unknown"); }
            if (point == P.Construction && index == 1) Check(Value<ulong>(m, "qword00") == 0, "79d964 overwrites actual poisoned qword");
        });
        third.Dispose(); AssertReleased(third, 2, 1, false);
        using var a = Create(1); using var b = Create(1); using var vectorOwner = Create(0);
        var treeA = Value<Recovered_FreshTreeHeader>(a, "tree"); var treeB = Value<Recovered_FreshTreeHeader>(b, "tree");
        var listA = Value<Recovered_FreshCircularHeader>(a, "circular"); var listB = Value<Recovered_FreshCircularHeader>(b, "circular");
        Check(ReferenceEquals(treeA.LeftAt18, treeA.HeaderAt08) && ReferenceEquals(treeA.RightAt20, treeA.HeaderAt08) && !ReferenceEquals(treeA.HeaderAt08, treeB.HeaderAt08), "tree self words refer to same owner's actual +10 header");
        Check(ReferenceEquals(listA.LinkAt00, listA.Sentinel) && ReferenceEquals(listA.LinkAt08, listA.Sentinel) && !ReferenceEquals(listA.Sentinel, listB.Sentinel), "list self words refer to same owner's actual +40 header");
        Check(listA.SourceConstructorEntry == 0xabf088 && Value<Recovered_FreshVectorHeader>(vectorOwner, "vector").SourceConstructorEntry == 0x988a88, "shared fixed factories retain actual admitted source entries");
        foreach (var scalar in new[] { ("qword00", 0, 8, 0xfedcba9876543210UL), ("dword38", 0x38, 4, 0x89abcdefUL), ("dword3c", 0x3c, 4, 0x76543210UL), ("dword50", 0x50, 4, 0xa1b2c3d4UL) })
        {
            Set(a, scalar.Item1, scalar.Item3 == 8 ? (object)scalar.Item4 : unchecked((uint)scalar.Item4));
            for (int i = 0; i < scalar.Item3; i++) Check(a.ObserveRelativeByte(scalar.Item2 + i) == Scalar(scalar.Item4, i), "byte observations read actual inline scalar storage");
        }
        a.Fault = (m, point, _) =>
        {
            if (point != P.BeforeDrop) return;
            Check(Value<ulong>(m, "qword00") == 0xfedcba9876543210UL && Value<uint>(m, "dword38") == 0x89abcdefU && Value<uint>(m, "dword3c") == 0x76543210U &&
                Value<uint>(m, "dword50") == 0xa1b2c3d4U, "source list/tree cleanup does not reset actual inline scalars before NEW drop");
            TracesEqual(m, CleanupReads[1], "source reads finish before NEW scalar drop");
        };
        a.Dispose(); AssertReleased(a, 1, 1, false); // Source cleanup never reads these scalars; NEW drop resets them.
        var empty = Create(2); Set(empty, "qword00", 0x1020304050607080UL);
        for (int i = 0; i < 8; i++) Check(empty.ObserveRelativeByte(i) == Scalar(0x1020304050607080UL, i), "third observation uses actual inline qword");
        empty.Fault = (m, point, _) =>
        {
            if (point != P.BeforeDrop) return;
            Check(Value<ulong>(m, "qword00") == 0x1020304050607080UL && m.CopyLatestSourceCleanupReads().Length == 0 && m.CopyCleanupSummary().SourceWrites == 0,
                "complete empty native cleanup has no inline qword effect before NEW value drop");
        };
        empty.Dispose(); AssertReleased(empty, 2, 1, false);
    }

    static void AllConstructionFailures()
    {
        for (int p = 0; p < 3; p++) foreach (var target in ConstructionPoints[p])
        {
            int profile = p; M? captured = null; Recovered_Player91048View? view = null; var marker = new Exception("construction " + p + "/" + target);
            var actual = Throws<Exception>(() => M.New_TestConstruct(profile, (m, point, index) =>
            {
                if ((point, index) != target) return;
                captured = m; view = m.BorrowView(); int count = CompletedWrites(profile, point, index);
                BytesEqual(m, Oracle(profile, count), "failed construction prefix"); throw marker;
            }), "every finite member construction fault");
            boundedFailureCases++; constructionBoundaries++;
            Check(ReferenceEquals(actual, marker) && captured is not null, "exact construction error is rethrown after NEW rollback");
            int completed = CompletedWrites(profile, target.Point, target.Index);
            AssertReleased(captured, profile, 1, true, completed);
            Check(captured.CopyConstructionWrites().SequenceEqual(Writes[profile].Take(completed)), "partial rollback does not fabricate remaining constructor writes");
            Check(captured.SourceConstructionCompleted == (target.Point == P.BeforePublication), "failed publication retains source completion provenance");
            Throws<ObjectDisposedException>(() => view!.ObserveRelativeByte(0), "unpublished retained view closes after rollback");
        }
        Check(constructionBoundaries == 17, "all seventeen finite construction boundaries faulted");
    }

    static void AllCleanupFailures()
    {
        for (int p = 0; p < 3; p++) foreach (var target in CleanupPoints[p])
        {
            var m = Create(p); var view = m.BorrowView(); var marker = new Exception("cleanup " + p + "/" + target); bool fired = false;
            var references = new[] { Field(m, "vector"), Field(m, "tree"), Field(m, "circular") };
            m.Fault = (owner, point, index) =>
            {
                if ((point, index) != target || fired) return;
                fired = true; int count = point == P.BeforeDrop ? CleanupReads[p].Length : index + 1;
                TracesEqual(owner, CleanupReads[p].Take(count), "fault follows actual source read"); throw marker;
            };
            Check(ReferenceEquals(Throws<Exception>(m.Dispose, "every finite cleanup fault"), marker), "exact cleanup exception");
            boundedFailureCases++; cleanupBoundaries++;
            Check(fired && m.ObserveLifetime() == new New_Player91048Lifetime(S.CleanupIncomplete, true, 1), "cleanup fault retains actual owner");
            Check(new[] { Field(m, "vector"), Field(m, "tree"), Field(m, "circular") }.Zip(references).All(x => ReferenceEquals(x.First, x.Second)), "failed cleanup never drops actual header objects");
            Check(m.CopyCleanupSummary().NewDroppedReferences == 0, "failed NEW drop is not counted as release");
            Throws<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "retained view closes as soon as cleanup starts");
            Throws<ObjectDisposedException>(() => m.BorrowView(), "failed owner cannot lend another view");
            m.Dispose(); AssertReleased(m, p, 2, false);
        }
        Check(cleanupBoundaries == 10, "all ten finite source-read/NEW-drop callback boundaries faulted");
    }

    static void RefusePoison(int profile, string headerField, string actualField, Func<object, object?> poison, R[] expectedReads)
    {
        var m = Create(profile); var header = Field(m, headerField)!; var original = Field(header, actualField); var replacement = poison(header); var view = m.BorrowView();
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
            B expected = changed.Item3 ? Scalar(1, i) : default;
            Check(m.ObserveRelativeByte(changed.Item1 + i) == expected && view.ObserveRelativeByte(changed.Item1 + i) == expected,
                "member and retained live view observe actual poisoned header storage, not a journal replay");
        }
        Throws<InvalidOperationException>(m.Dispose, "actual fresh-header violation"); boundedFailureCases++; actualHeaderPoisonCases++;
        Check(ReferenceEquals(Field(m, headerField), header) && Equals(Field(header, actualField), replacement) && m.ObserveLifetime() == new New_Player91048Lifetime(S.CleanupIncomplete, true, 1), "real poisoned object is retained without repair");
        TracesEqual(m, expectedReads, "refusal observes actual source fields before NEW guard");
        Check(m.CopyCleanupSummary().NewDroppedReferences == 0 && !m.CopyCleanupSummary().NewPartialFailureCleanup, "normal failed cleanup is not partial-constructor rollback");
        Throws<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "poisoned retained view closes");
        Throws<InvalidOperationException>(m.Dispose, "unchanged poison refuses again"); boundedFailureCases++;
        Check(Equals(Field(header, actualField), replacement) && m.ObserveLifetime().CleanupAttempts == 2, "retry does not implicitly repair source state");
        TracesEqual(m, expectedReads, "retry replaces its source-read trace");
        Set(header, actualField, original); // Explicit restoration of this test's poison only.
        m.Dispose(); AssertReleased(m, profile, 3, false);
    }

    static void ActualHeadersAndOrderedGuards()
    {
        RefusePoison(0, "vector", Backing("PointerAt08"), _ => new object(), [CleanupReads[0][0] with { Value = RK.Other }, CleanupReads[0][1]]);
        RefusePoison(0, "vector", Backing("PointerAt00"), _ => new object(), [CleanupReads[0][0], CleanupReads[0][1] with { Value = RK.Other }]);
        RefusePoison(0, "vector", Backing("PointerAt10"), _ => new object(), [CleanupReads[0][0], CleanupReads[0][1], CleanupReads[0][2] with { Value = RK.Other }, CleanupReads[0][3], CleanupReads[0][4]]);
        RefusePoison(1, "circular", "linkAt00", _ => null, [CleanupReads[1][0] with { Value = RK.Null }]);
        using var foreign = Create(1); var foreignList = Value<Recovered_FreshCircularHeader>(foreign, "circular"); var foreignTree = Value<Recovered_FreshTreeHeader>(foreign, "tree");
        RefusePoison(1, "circular", "linkAt00", _ => foreignList.Sentinel, [CleanupReads[1][0] with { Value = RK.Other }]);
        RefusePoison(1, "circular", "linkAt08", _ => null, [CleanupReads[1][0]]);
        RefusePoison(1, "circular", "linkAt08", _ => foreignList.Sentinel, [CleanupReads[1][0]]);
        RefusePoison(1, "tree", Backing("RootAt10"), _ => foreignTree.HeaderAt08, [CleanupReads[1][0], CleanupReads[1][1] with { Value = RK.Other }]);
        RefusePoison(1, "tree", "leftAt18", _ => null, CleanupReads[1]);
        RefusePoison(1, "tree", "rightAt20", _ => foreignTree.HeaderAt08, CleanupReads[1]);
        RefusePoison(1, "tree", Backing("CountAt28"), _ => 1UL, CleanupReads[1]);
        RefusePoison(1, "tree", Backing("DwordAt08"), _ => 1, CleanupReads[1]);
        Check(actualHeaderPoisonCases == 12, "twelve actual header poisons cover source predicates and separate NEW guards");

        // Equal non-null vector iterators are outside the admitted null-vector scope even when a native empty range would skip its loop.
        var equal = Create(0); var vector = Value<Recovered_FreshVectorHeader>(equal, "vector"); var shared = new object();
        Set(vector, Backing("PointerAt00"), shared); Set(vector, Backing("PointerAt08"), shared);
        Throws<InvalidOperationException>(equal.Dispose, "equal non-null iterator pair remains outside NEW fresh scope"); boundedFailureCases++;
        TracesEqual(equal, [CleanupReads[0][0] with { Value = RK.Other }, CleanupReads[0][1] with { Value = RK.Other }], "both actual iterators observed before refusal");
        Set(vector, Backing("PointerAt00"), null); Set(vector, Backing("PointerAt08"), null); equal.Dispose(); AssertReleased(equal, 0, 2, false);

        // Subsequent reads must load the actual field again, not reuse a constant or an earlier snapshot.
        for (int mutateAfter = 1; mutateAfter <= 3; mutateAfter++)
        {
            int after = mutateAfter; var m = Create(0); var held = Value<Recovered_FreshVectorHeader>(m, "vector"); var marker = new object();
            m.Fault = (_, point, index) => { if (point == P.CleanupRead && index == after) Set(held, Backing("PointerAt00"), marker); };
            Throws<InvalidOperationException>(m.Dispose, "later actual vector begin read sees intervening poison"); boundedFailureCases++;
            var expected = CleanupReads[0].ToArray(); for (int i = Math.Max(3, after + 1); i < expected.Length; i++) expected[i] = expected[i] with { Value = RK.Other };
            TracesEqual(m, expected, "each repeated begin source load is independent");
            m.Fault = null; Set(held, Backing("PointerAt00"), null); m.Dispose(); AssertReleased(m, 0, 2, false);
        }
    }

    static void MemberOperationAndRetainedCleanup()
    {
        for (int p = 0; p < 3; p++) foreach (var target in ConstructionPoints[p])
        {
            int profile = p; M? captured = null; Recovered_Player91048View? view = null; bool cleanupFailed = false;
            var operation = new Exception("operation " + p + "/" + target); var cleanup = new Exception("before drop " + p);
            var errors = Throws<AggregateException>(() => M.New_TestConstruct(profile, (m, point, index) =>
            {
                if ((point, index) == target) { captured = m; view = m.BorrowView(); throw operation; }
                if (point == P.BeforeDrop && !cleanupFailed) { cleanupFailed = true; throw cleanup; }
            }), "operation and rollback refusal"); boundedFailureCases++;
            Check(errors.InnerExceptions.Count == 2 && ReferenceEquals(errors.InnerExceptions[0], operation) &&
                errors.InnerExceptions[1] is New_Player91048MemberCleanupException && ReferenceEquals(errors.InnerExceptions[1].InnerException, cleanup), "operation stays first and cleanup keeper retains original error");
            var keeper = (New_Player91048MemberCleanupException)errors.InnerExceptions[1]; var retainedMember = captured!; int completedWrites = CompletedWrites(profile, target.Point, target.Index);
            Check(retainedMember.ObserveLifetime().Stage == S.CleanupIncomplete && retainedMember.ObserveLifetime().CleanupAttempts == 1 && retainedMember.CopyCleanupSummary().NewPartialFailureCleanup, "failed construction owner retained with NEW partial classification");
            TracesEqual(retainedMember, PartialReads(profile, completedWrites), "partial rollback reads only actual returned headers");
            Throws<ObjectDisposedException>(() => view!.ObserveRelativeByte(0), "failed construction retained view closes");
            keeper.New_RetryCleanup(); keeper.New_RetryCleanup(); AssertReleased(retainedMember, profile, 2, true, completedWrites);
        }
        var op = new Exception("unpublished poisoned tree"); M? failed = null; object? heldTree = null;
        var both = Throws<AggregateException>(() => M.New_TestConstruct(1, (m, point, _) =>
        {
            if (point != P.BeforePublication) return;
            failed = m; heldTree = Field(m, "tree")!; Set(heldTree, Backing("CountAt28"), 7UL); throw op;
        }), "operation plus actual tree guard"); boundedFailureCases++;
        Check(both.InnerExceptions.Count == 2 && ReferenceEquals(both.InnerExceptions[0], op) && both.InnerExceptions[1] is New_Player91048MemberCleanupException { InnerException: InvalidOperationException }, "real source-state refusal is second in operation aggregate");
        var retained = (New_Player91048MemberCleanupException)both.InnerExceptions[1];
        TracesEqual(failed!, CleanupReads[1], "real NEW tree guard follows source list/root reads");
        Throws<InvalidOperationException>(retained.New_RetryCleanup, "keeper cannot repair poisoned tree"); boundedFailureCases++;
        Set(heldTree!, Backing("CountAt28"), 0UL); retained.New_RetryCleanup(); AssertReleased(failed!, 1, 3, true);
    }

    static M[] Members(G owner) => Enumerable.Range(0, owner.ConstructedMembers).Select(i => owner.HeldForTest(i)!).ToArray();
    static IEnumerable<(GP Point, int Index)> CohortConstructionPoints()
    {
        for (int i = 0; i < 3; i++) { yield return (GP.BeforeMember, i); yield return (GP.AfterMember, i); }
        yield return (GP.BeforePublication, 3);
    }
    static int CohortCompleted(GP point, int index) => point == GP.BeforePublication ? 3 : point == GP.BeforeMember ? index : index + 1;
    static void CohortNormalAndConstructionFailures()
    {
        var owner = G.New_ConstructSourceOrder(); var members = Members(owner); var views = Enumerable.Range(0, 3).Select(owner.BorrowView).ToArray();
        Check(owner.Stage == S.Live && owner.ConstructedMembers == 3 && owner.LiveHeldMembers == 3, "cohort owns exactly three source-ordered real members");
        for (int p = 0; p < 3; p++)
        {
            Check(members[p].SourceEntry == Entries[p] && members[p].SourcePlayerOffset == Offsets[p], "cohort uses proper fixed member factories");
            var bytes = Oracle(p); for (int i = 0; i < Extents[p] + Gaps[p]; i++) Check(views[p].ObserveRelativeByte(i) == (i < Extents[p] ? bytes[i] : default), "cohort views preserve exact source knownness");
        }
        Throws<ArgumentOutOfRangeException>(() => owner.BorrowView(-1), "negative cohort slot"); Throws<ArgumentOutOfRangeException>(() => owner.BorrowView(3), "upper cohort slot bound");
        var releases = new List<int>();
        owner.Fault = (g, point, index) =>
        {
            Check(point == GP.AfterRelease && g.HeldForTest(index) is null && members[index].ObserveLifetime().Stage == S.Disposed && g.LiveHeldMembers == index, "release callback follows real member removal");
            releases.Add(index);
        };
        owner.Dispose(); owner.Dispose();
        Check(releases.SequenceEqual(new[] { 2, 1, 0 }) && owner.CopyCleanupOffsets().SequenceEqual(Offsets.Reverse()) && owner.Stage == S.Disposed && owner.LiveHeldMembers == 0 && owner.ConstructedMembers == 3,
            "normal source-reverse cleanup drops every actual member exactly once");
        var copy = owner.CopyCleanupOffsets(); copy[0] = 0; Check(owner.CopyCleanupOffsets()[0] == Offsets[2], "cohort release journal is defensive");
        for (int p = 0; p < 3; p++) { AssertReleased(members[p], p, 1, false); Throws<ObjectDisposedException>(() => views[p].ObserveRelativeByte(0), "retained cohort view closes"); }
        Throws<ObjectDisposedException>(() => owner.BorrowView(0), "disposed cohort cannot lend views");
        foreach (var target in CohortConstructionPoints())
        {
            G? captured = null; M[] held = []; Recovered_Player91048View[] retainedViews = []; var marker = new Exception("cohort construction " + target);
            var actual = Throws<Exception>(() => G.New_TestConstruct((g, point, index) =>
            {
                if ((point, index) != target) return;
                captured = g; int count = CohortCompleted(point, index); held = Members(g); retainedViews = Enumerable.Range(0, count).Select(g.BorrowView).ToArray();
                Check(g.ConstructedMembers == count && g.LiveHeldMembers == count && Enumerable.Range(count, 3 - count).All(i => g.HeldForTest(i) is null), "cohort fault exposes only completed source prefix"); throw marker;
            }), "all cohort constructor boundaries"); boundedFailureCases++; cohortConstructionBoundaries++;
            Check(ReferenceEquals(actual, marker) && captured is not null && captured.Stage == S.Disposed && captured.LiveHeldMembers == 0 &&
                captured.CopyCleanupOffsets().SequenceEqual(Offsets.Take(held.Length).Reverse()), "cohort error survives completed-prefix reverse rollback");
            for (int p = 0; p < held.Length; p++) AssertReleased(held[p], p, 1, false);
            foreach (var view in retainedViews) Throws<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "failed cohort construction view closes");
        }
        Check(cohortConstructionBoundaries == 7, "all seven cohort construction callbacks faulted");
    }

    static void CohortCallbackFailures()
    {
        for (int target = 0; target < 3; target++)
        {
            var owner = G.New_ConstructSourceOrder(); var members = Members(owner); var marker = new Exception("after release " + target);
            owner.Fault = (_, point, index) => { if (point == GP.AfterRelease && index == target) throw marker; };
            Check(ReferenceEquals(Throws<Exception>(owner.Dispose, "release callback refusal"), marker), "exact release callback error"); boundedFailureCases++; cohortReleaseBoundaries++;
            Check(owner.Stage == S.Disposed && owner.LiveHeldMembers == 0 && owner.CopyCleanupOffsets().SequenceEqual(Offsets.Reverse()), "callback refusal does not stop other members draining");
            for (int p = 0; p < 3; p++) AssertReleased(members[p], p, 1, false);
            owner.Dispose(); Check(owner.CopyCleanupOffsets().Length == 3, "callback-failed fully drained cohort is idempotent");
        }
        Check(cohortReleaseBoundaries == 3, "all three cohort after-release boundaries faulted");
        var all = G.New_ConstructSourceOrder(); Exception[] markers = [new("zero"), new("one"), new("two")];
        all.Fault = (_, point, index) => { if (point == GP.AfterRelease) throw markers[index]; };
        var errors = Throws<AggregateException>(all.Dispose, "three reverse release errors"); boundedFailureCases++;
        Check(errors.InnerExceptions.SequenceEqual(markers.Reverse()) && all.Stage == S.Disposed && all.LiveHeldMembers == 0, "release errors keep reverse order after complete drain");
        all.Dispose();
        G? failed = null; var operation = new Exception("unpublished cohort"); var cleanup = new Exception("release error");
        var both = Throws<AggregateException>(() => G.New_TestConstruct((g, point, index) =>
        {
            if (point == GP.BeforePublication) { failed = g; throw operation; }
            if (point == GP.AfterRelease && index == 1) throw cleanup;
        }), "cohort operation and callback error"); boundedFailureCases++;
        Check(both.InnerExceptions.Count == 2 && ReferenceEquals(both.InnerExceptions[0], operation) && ReferenceEquals(both.InnerExceptions[1], cleanup) &&
            failed is not null && failed.Stage == S.Disposed && failed.CopyCleanupOffsets().SequenceEqual(Offsets.Reverse()), "cohort operation stays first while callback failure cannot stop drain");
    }

    static void CohortActualRetainedOwnerAndRetry()
    {
        G? captured = null; M[] members = []; Recovered_Player91048View[] views = []; Recovered_Player91048View[] direct = []; object? held = null; var operation = new Exception("cohort publication");
        var both = Throws<AggregateException>(() => G.New_TestConstruct((g, point, _) =>
        {
            if (point != GP.BeforePublication) return;
            captured = g; members = Members(g); views = Enumerable.Range(0, 3).Select(g.BorrowView).ToArray(); direct = members.Select(m => m.BorrowView()).ToArray();
            held = Field(members[1], "circular")!; Set(held, "linkAt08", null); throw operation;
        }), "cohort construction operation plus real owner refusal"); boundedFailureCases++;
        Check(both.InnerExceptions.Count == 2 && ReferenceEquals(both.InnerExceptions[0], operation) && both.InnerExceptions[1] is New_Player91048CohortCleanupException { InnerException: InvalidOperationException }, "operation-first aggregate retains actual failed cohort");
        var keeper = (New_Player91048CohortCleanupException)both.InnerExceptions[1]; var owner = captured!;
        Check(owner.Stage == S.CleanupIncomplete && owner.LiveHeldMembers == 1 && owner.HeldForTest(0) is null && ReferenceEquals(owner.HeldForTest(1), members[1]) && owner.HeldForTest(2) is null &&
            owner.CopyCleanupOffsets().SequenceEqual(new[] { Offsets[2], Offsets[0] }), "failed middle member stays held while both other members drain");
        TracesEqual(members[1], [CleanupReads[1][0]], "NEW other-list-link refusal occurs after actual source next read");
        foreach (var view in views.Concat(direct)) Throws<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "cohort and standalone views both close");
        Throws<ObjectDisposedException>(() => owner.BorrowView(1), "retained cohort cannot lend views");
        var again = Throws<New_Player91048CohortCleanupException>(keeper.New_RetryCleanup, "unrestored actual middle owner refuses again"); boundedFailureCases++;
        Check(again.InnerException is InvalidOperationException && owner.LiveHeldMembers == 1 && owner.CopyCleanupOffsets().Length == 2 && members[1].ObserveLifetime().CleanupAttempts == 2 &&
            members[0].ObserveLifetime().CleanupAttempts == 1 && members[2].ObserveLifetime().CleanupAttempts == 1, "retry touches only actual retained middle owner");
        Set(held!, "linkAt08", ((Recovered_FreshCircularHeader)held!).Sentinel); // Restore only this test's poison.
        keeper.New_RetryCleanup(); keeper.New_RetryCleanup();
        Check(owner.Stage == S.Disposed && owner.LiveHeldMembers == 0 && owner.CopyCleanupOffsets().SequenceEqual(new[] { Offsets[2], Offsets[0], Offsets[1] }), "release history records actual successful order across retry");
        AssertReleased(members[0], 0, 1, false); AssertReleased(members[1], 1, 3, false); AssertReleased(members[2], 2, 1, false);
    }

    static void CohortMixedCleanupFailures()
    {
        var owner = G.New_ConstructSourceOrder(); var members = Members(owner); var vector = Value<Recovered_FreshVectorHeader>(members[0], "vector");
        Set(vector, Backing("PointerAt10"), new object()); bool beforeDropFailed = false; var beforeDrop = new Exception("middle before drop"); var afterRelease = new Exception("last after release");
        members[1].Fault = (_, point, _) => { if (point == P.BeforeDrop && !beforeDropFailed) { beforeDropFailed = true; throw beforeDrop; } };
        owner.Fault = (_, point, index) => { if (point == GP.AfterRelease && index == 2) throw afterRelease; };
        var keeper = Throws<New_Player91048CohortCleanupException>(owner.Dispose, "mixed reverse cleanup errors"); boundedFailureCases++;
        Check(keeper.InnerException is AggregateException errors && errors.InnerExceptions.Count == 3 && ReferenceEquals(errors.InnerExceptions[0], afterRelease) &&
            ReferenceEquals(errors.InnerExceptions[1], beforeDrop) && errors.InnerExceptions[2] is InvalidOperationException, "source-reverse error order keeps release, NEW drop and actual vector refusal");
        Check(owner.Stage == S.CleanupIncomplete && owner.LiveHeldMembers == 2 && ReferenceEquals(owner.HeldForTest(0), members[0]) && ReferenceEquals(owner.HeldForTest(1), members[1]) &&
            owner.HeldForTest(2) is null && owner.CopyCleanupOffsets().SequenceEqual(new[] { Offsets[2] }), "mixed errors retain exactly the two failed actual owners");
        TracesEqual(members[1], CleanupReads[1], "middle source cleanup fully read before failed NEW drop");
        Throws<New_Player91048CohortCleanupException>(keeper.New_RetryCleanup, "vector still poisoned after middle retry succeeds"); boundedFailureCases++;
        Check(owner.LiveHeldMembers == 1 && owner.HeldForTest(1) is null && owner.CopyCleanupOffsets().SequenceEqual(new[] { Offsets[2], Offsets[1] }) && members[1].ObserveLifetime().CleanupAttempts == 2 &&
            members[2].ObserveLifetime().CleanupAttempts == 1, "retry continues drain and never repeats already dropped members");
        Set(vector, Backing("PointerAt10"), null); keeper.New_RetryCleanup(); keeper.New_RetryCleanup();
        Check(owner.Stage == S.Disposed && owner.LiveHeldMembers == 0 && owner.CopyCleanupOffsets().SequenceEqual(Offsets.Reverse()), "mixed errors eventually release same retained vector exactly once");
        AssertReleased(members[0], 0, 3, false); AssertReleased(members[1], 1, 2, false); AssertReleased(members[2], 2, 1, false);
    }

    static int Main(string[] args)
    {
        (string Name, Action Run)[] tests =
        [
            ("independent static evidence, source receivers and fixed public surface", EvidenceAndPublicSurface),
            ("all known bytes, unknown holes, placement gaps and defensive journals", NormalMembersAndCopies),
            ("stepwise source knownness, three empty bases and actual shared-header/inline storage", ConstructionPrefixesAndActualStorage),
            ("all seventeen constructor boundaries and partial NEW rollback", AllConstructionFailures),
            ("all ten cleanup callbacks preserve real owners and permit retry", AllCleanupFailures),
            ("actual vector/list/tree poison, original read order and separate NEW guards", ActualHeadersAndOrderedGuards),
            ("operation-first retained member failures and real-state restoration", MemberOperationAndRetainedCleanup),
            ("source-ordered cohort, reverse drain and seven construction faults", CohortNormalAndConstructionFailures),
            ("three cohort release faults continue draining in original order", CohortCallbackFailures),
            ("actual failed middle owner, both retained view kinds and retry", CohortActualRetainedOwnerAndRetry),
            ("mixed cleanup errors preserve order and retain only failed owners", CohortMixedCleanupFailures)
        ];
        int failedTests = 0; var outcomes = new List<object>();
        foreach (var test in tests)
        {
            try { test.Run(); outcomes.Add(new { name = test.Name, passed = true, error = (string?)null }); }
            catch (Exception error) { failedTests++; outcomes.Add(new { name = test.Name, passed = false, error = error.ToString() }); Console.Error.WriteLine(test.Name + ": " + error); }
        }
        string output = args.Length == 0 ? Path.Combine("runtime", "managed-result.json") : args[0];
        string fullPath = Path.GetFullPath(output); Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        var result = new
        {
            schema = "gs-player-cohort-91048-managed-result-v1", passed = failedTests == 0, assertions, boundedFailureCases,
            memberConstructionBoundaries = constructionBoundaries, memberCleanupCallbacks = cleanupBoundaries,
            cohortConstructionBoundaries, cohortReleaseCallbacks = cohortReleaseBoundaries, actualHeaderPoisonCases,
            sourceWriteCounts = new[] { 3, 17, 1 }, sourceCleanupReadCounts = new[] { 5, 2, 0 }, sourceCleanupWriteCounts = new[] { 0, 0, 0 },
            actualMembers = 3, actualOwnedHeaders = new[] { 1, 2, 0 }, representedExtents = Extents, placementGaps = Gaps, secondTreeUnknownBytes = 12,
            completeEmptyConstructorBases = 3, completeEmptyThirdCleanup = true, nonfreshGuardsAreNewScope = true,
            sourceExecution = false, nativeExecution = false, nativeAllocatorCallsOnFreshPath = 0,
            nativeEhClosed = false, sourceClassNamesProved = false, nativeSizeProved = false, prefixModified = false,
            tests = outcomes
        };
        File.WriteAllText(fullPath, JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine);
        Console.WriteLine(JsonSerializer.Serialize(new { passed = failedTests == 0, assertions, boundedFailureCases, output = fullPath }));
        return failedTests == 0 ? 0 : 1;
    }
}
