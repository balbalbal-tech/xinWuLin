using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using M = Jianxia2.Server.GS.Actors.Recovered_Player90ec8Member;
using G = Jianxia2.Server.GS.Actors.New_OwnedPlayer90ec8Members;
using B = Jianxia2.Server.GS.Actors.Recovered_Player90ec8Byte;
using K = Jianxia2.Server.GS.Actors.Recovered_Player90ec8ByteKind;
using P = Jianxia2.Server.GS.Actors.New_Player90ec8Point;
using GP = Jianxia2.Server.GS.Actors.New_Player90ec8CohortPoint;
using S = Jianxia2.Server.GS.Actors.New_Player90ec8Stage;
using W = Jianxia2.Server.GS.Actors.Recovered_Player90ec8Write;
using R = Jianxia2.Server.GS.Actors.Recovered_Player90ec8Read;

static class Program
{
    static int assertions, boundedFailureCases, constructionBoundaries, cleanupBoundaries;
    static int cohortConstructionBoundaries, cohortReleaseBoundaries;
    // Independent literals from contract.json. Never consult Player90ec8Facts for an oracle.
    static readonly int[] Entries = [0x92dba8, 0x4f2b8a, 0x93c30c];
    static readonly int[] Offsets = [0x90ec8, 0x90fc8, 0x91008];
    static readonly int[] Extents = [244, 16, 56];
    static readonly int[] Gaps = [12, 48, 8];
    static readonly int[] CleanupEntries = [0x92dbf6, 0x4f2ba6, 0x93c32e];
    static readonly string?[] ClassNames = [null, "KAntiBotMan", null];
    static readonly W[][] Writes =
    [
        [new(0x92dbc5, 0, 160, K.Scalar, 0), new(0x92dbe1, 160, 80, K.Scalar, 0), new(0x92dbea, 240, 4, K.Scalar, 0)],
        [new(0x4f2ba1, 0, 8, K.SymbolicVtable, 0x1c20d50)],
        [new(0x93c318, 40, 8, K.Scalar, 0), new(0x93c324, 48, 8, K.Scalar, 0)]
    ];
    static readonly W[][] CleanupWrites =
    [
        [new(0x92dc2d, 0, 160, K.Scalar, 0), new(0x92dcb5, 240, 4, K.Scalar, 0)],
        [new(0x4f2bc1, 0, 8, K.SymbolicVtable, 0x1c20d50), new(0x4f2bc8, 8, 8, K.Scalar, 0)],
        []
    ];
    static readonly R[][] CleanupReads = [[new(0x92dca1, 240, 4, 0)], [], []];
    static readonly (P Point, int Index)[][] ConstructionPoints =
    [
        [(P.Construction, 0), (P.Allocation, 0), (P.Construction, 1), (P.Construction, 2), (P.Construction, 3), (P.BeforePublication, 0)],
        [(P.Construction, 0), (P.Construction, 1), (P.BeforePublication, 0)],
        [(P.Construction, 0), (P.Construction, 1), (P.Construction, 2), (P.BeforePublication, 0)]
    ];
    static readonly (P Point, int Index)[][] CleanupPoints =
    [
        [(P.CleanupWrite, 0), (P.CleanupRead, 0), (P.CleanupWrite, 1), (P.BeforeDrop, 0)],
        [(P.CleanupWrite, 0), (P.CleanupWrite, 1), (P.BeforeDrop, 0)],
        [(P.BeforeDrop, 0)]
    ];

    static void Check([DoesNotReturnIf(false)] bool condition, string message)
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

    static FieldInfo PrivateField(object owner, string name) =>
        owner.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)
        ?? throw new Exception("Missing actual-state inspection field: " + name);
    static object? Field(object owner, string name) => PrivateField(owner, name).GetValue(owner);
    static T Value<T>(object owner, string name) => (T)Field(owner, name)!;
    static void Set(object owner, string name, object? value) => PrivateField(owner, name).SetValue(owner, value);
    static M Create(int profile) => profile switch
    {
        0 => M.Recovered_ConstructAt92dba8(),
        1 => M.Recovered_ConstructAt4f2b8a(),
        2 => M.Recovered_ConstructAt93c30c(),
        _ => throw new ArgumentOutOfRangeException(nameof(profile))
    };
    static B Scalar(ulong value, int index) => new(K.Scalar, unchecked((byte)(value >> (8 * index))), null, null);
    static B Vtable(int address = 0x1c20d50) => new(K.SymbolicVtable, null, address, "_ZTV11KAntiBotMan+16");

    static B[] Oracle(int profile, int writeCount = int.MaxValue)
    {
        var result = new B[Extents[profile]];
        foreach (var write in Writes[profile].Take(writeCount))
            for (int i = 0; i < write.Width; i++)
                result[write.Offset + i] = write.Kind == K.SymbolicVtable ? Vtable() : Scalar(0, 0);
        return result;
    }

    static void BytesEqual(M member, B[] expected, string context)
    {
        Check(member.CopyByteObservations().SequenceEqual(expected), context + ": complete independent byte oracle");
        for (int offset = 0; offset < expected.Length; offset++)
            Check(member.ObserveRelativeByte(offset) == expected[offset], context + ": byte " + offset);
    }

    static void TracesEqual(M member, IEnumerable<W> writes, IEnumerable<R> reads, string context)
    {
        Check(member.CopyLatestSourceCleanupWrites().SequenceEqual(writes), context + ": exact source writes");
        Check(member.CopyLatestSourceCleanupReads().SequenceEqual(reads), context + ": exact count reads; no pointer reads");
    }

    static void AssertReleased(M member, int profile, int attempts, bool partial, byte[]? retainedRaw = null,
        int? writes = null, int? reads = null, bool allocated = true)
    {
        Check(member.ObserveLifetime() == new New_Player90ec8Lifetime(S.Disposed, false, attempts), "released actual member lifetime");
        Check(member.CopyCleanupSummary() == new New_Player90ec8Cleanup(
            reads ?? CleanupReads[profile].Length, writes ?? CleanupWrites[profile].Length,
            profile == 0 && allocated ? 240 : 0, profile == 0 && allocated ? 1 : 0, partial), "source effects separate from NEW drop accounting");
        Check(Field(member, "raw") is null && Field(member, "vptr") is null, "actual owned storage and vptr dropped");
        Check(Value<ulong>(member, "word08") == 0 && Value<ulong>(member, "word28") == 0 && Value<ulong>(member, "word30") == 0, "NEW disposal clears actual inline words");
        Check(Value<int>(member, "knownSegments") == 0 && !Value<bool>(member, "countKnown") &&
            !Value<bool>(member, "word08Known") && !Value<bool>(member, "word28Known") && !Value<bool>(member, "word30Known"), "disposal does not retain fabricated knownness");
        if (retainedRaw is not null) Check(retainedRaw.Length == 240 && retainedRaw.All(value => value == 0), "retained actual raw buffer fully NEW-cleared before drop");
        Throws<ObjectDisposedException>(() => member.ObserveRelativeByte(0), "released direct observation");
        Throws<ObjectDisposedException>(() => member.CopyByteObservations(), "released bulk observation");
        Throws<ObjectDisposedException>(() => member.BorrowView(), "released new borrow");
        var summary = member.CopyCleanupSummary(); var sourceWrites = member.CopyLatestSourceCleanupWrites(); var sourceReads = member.CopyLatestSourceCleanupReads();
        member.Dispose(); member.Dispose();
        Check(member.ObserveLifetime().CleanupAttempts == attempts && member.CopyCleanupSummary() == summary &&
            member.CopyLatestSourceCleanupWrites().SequenceEqual(sourceWrites) && member.CopyLatestSourceCleanupReads().SequenceEqual(sourceReads), "repeat dispose is truly idempotent");
    }

    static void ContractAndPublicSurface()
    {
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "contract.json")));
        var root = document.RootElement; var members = root.GetProperty("members").EnumerateArray().ToArray();
        Check(members.Length == 3 && root.GetProperty("authority").GetString() == "STATIC_ORIGINAL_ELF_AND_FRESH_PATHS_ONLY", "independent bounded contract authority");
        for (int p = 0; p < 3; p++)
        {
            var m = members[p];
            Check(m.GetProperty("entry").GetInt32() == Entries[p] && m.GetProperty("playerOffset").GetInt32() == Offsets[p] &&
                m.GetProperty("representedExtent").GetInt32() == Extents[p] && m.GetProperty("cleanupEntry").GetInt32() == CleanupEntries[p] &&
                m.GetProperty("placementGap").GetInt32() == Gaps[p] && m.GetProperty("provedClassName").GetString() == ClassNames[p], "contract agrees with separately transcribed identities");
            foreach (var pair in new[] { ("writes", Writes[p]), ("cleanupWrites", CleanupWrites[p]) })
            {
                var actual = m.GetProperty(pair.Item1).EnumerateArray().Select(w => new W(w.GetProperty("site").GetInt32(),
                    w.GetProperty("offset").GetInt32(), w.GetProperty("width").GetInt32(), Enum.Parse<K>(w.GetProperty("kind").GetString()!), w.GetProperty("value").GetInt64()));
                Check(actual.SequenceEqual(pair.Item2), "independent contract write literals: " + pair.Item1);
            }
            var reads = m.GetProperty("cleanupReads").EnumerateArray().Select(r => (r.GetProperty("site").GetInt32(), r.GetProperty("offset").GetInt32(), r.GetProperty("width").GetInt32()));
            Check(reads.SequenceEqual(CleanupReads[p].Select(r => (r.Site, r.Offset, r.Width))), "independent contract read literals");
        }
        var conditions = root.GetProperty("freshCleanupConditions");
        Check(conditions.GetProperty("countReadAfterFirst160ByteClear").GetBoolean() && conditions.GetProperty("freshCount").GetInt32() == 0 &&
            conditions.GetProperty("freshLoopIterations").GetInt32() == 0 && conditions.GetProperty("freshPointerReads").GetInt32() == 0 &&
            conditions.GetProperty("freshDeleteCalls").GetInt32() == 0, "fresh source count path has no pointer reads or delete calls");
        Check(conditions.GetProperty("nonzeroCountsRefusedAsNewFreshScopeGuard").GetBoolean() &&
            conditions.GetProperty("negativeWouldAlsoSkipNativeLoopButRemainsOutsideManagedFreshScope").GetBoolean(), "negative-count refusal is explicitly NEW scope, not a native predicate");
        Check(conditions.GetProperty("lastCleanupIsCompleteEmptyFde").GetBoolean() &&
            root.GetProperty("functions").EnumerateArray().Single(f => f.GetProperty("start").GetInt32() == 0x93c32e).GetProperty("hex").GetString() == "554889e548897df8c9c3", "exact complete empty third cleanup");
        Check(root.GetProperty("antiBotManProof").GetProperty("addressPoint").GetInt32() == 0x1c20d50 &&
            conditions.GetProperty("antiLiteralZeroSkip").GetProperty("hex").GetString() == "b80000000084c0740c", "vtable identity and literal-zero skip proof");
        Check(!root.GetProperty("nativeEhClosed").GetBoolean() && !root.GetProperty("nonfreshCleanupImplemented").GetBoolean() &&
            !root.GetProperty("unknownCheckMethodsImplemented").GetBoolean() && !root.GetProperty("prefixModified").GetBoolean() &&
            !root.GetProperty("stopBefore").GetProperty("implemented").GetBoolean(), "bounded scope excludes native EH, nonfresh loops, unknown checks and next member");
        string[] factories = ["Recovered_ConstructAt92dba8", "Recovered_ConstructAt4f2b8a", "Recovered_ConstructAt93c30c"];
        var methods = typeof(M).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        Check(methods.Select(m => m.Name).Order().SequenceEqual(factories.Order()) && methods.All(m => m.ReturnType == typeof(M) && m.GetParameters().Length == 0), "only the three fixed public member factories");
        Check(typeof(M).GetConstructors().Length == 0 && typeof(G).GetConstructors().Length == 0, "no generic public owner constructor");
        Check(!typeof(M).Assembly.GetExportedTypes().SelectMany(t => t.GetMembers()).Any(m =>
            m.Name.Contains("Ready", StringComparison.OrdinalIgnoreCase) || m.Name.Contains("Detect", StringComparison.OrdinalIgnoreCase) || m.Name.Contains("Check", StringComparison.OrdinalIgnoreCase)), "no ready surface or invented anti-bot checking behavior");
    }

    static void NormalMembersAndUnknownBytes()
    {
        for (int profile = 0; profile < 3; profile++)
        {
            var member = Create(profile); var view = member.BorrowView(); var expected = Oracle(profile);
            Check(member.SourceEntry == Entries[profile] && member.SourcePlayerOffset == Offsets[profile] && member.RepresentedExtent == Extents[profile] &&
                member.SourceCleanupEntry == CleanupEntries[profile] && member.NativeSize is null && member.ProvedClassName == ClassNames[profile], "fixed identity; only KAntiBotMan class name proved");
            Check(member.SourceConstructionCompleted && member.ObserveLifetime() == new New_Player90ec8Lifetime(S.Live, true, 0), "fresh member owns actual live state");
            Check(member.CopyConstructionWrites().SequenceEqual(Writes[profile]), "exact ordered constructor source writes");
            BytesEqual(member, expected, "fresh profile " + profile);
            for (int offset = 0; offset < expected.Length; offset++) Check(view.ObserveRelativeByte(offset) == expected[offset], "borrowed view matches all known and unknown bytes");
            for (int offset = Extents[profile]; offset < Extents[profile] + Gaps[profile]; offset++)
                Check(member.ObserveRelativeByte(offset) == default && view.ObserveRelativeByte(offset) == default, "unwritten placement gap stays fully unknown");
            Check(member.ObserveRelativeByte(int.MaxValue) == default, "out-of-extent observation cannot fabricate storage");
            Throws<ArgumentOutOfRangeException>(() => member.ObserveRelativeByte(-1), "negative byte offset");
            var copiedBytes = member.CopyByteObservations(); copiedBytes[0] = Scalar(0xee, 0);
            Check(member.ObserveRelativeByte(0) == expected[0], "byte snapshot cannot mutate actual state");
            var copiedWrites = member.CopyConstructionWrites(); copiedWrites[0] = default;
            Check(member.CopyConstructionWrites().SequenceEqual(Writes[profile]), "constructor trace is a defensive copy");
            var raw = Field(member, "raw") as byte[];
            Check(profile == 0 ? raw is { Length: 240 } : raw is null, "only first member owns exactly 240 actual raw bytes");
            member.Dispose(); TracesEqual(member, CleanupWrites[profile], CleanupReads[profile], "normal fresh cleanup");
            AssertReleased(member, profile, 1, false, raw);
            Throws<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "retained standalone view closes after cleanup");
            var writesCopy = member.CopyLatestSourceCleanupWrites();
            if (writesCopy.Length > 0) { writesCopy[0] = default; Check(member.CopyLatestSourceCleanupWrites().SequenceEqual(CleanupWrites[profile]), "cleanup write trace is defensive"); }
            var readsCopy = member.CopyLatestSourceCleanupReads();
            if (readsCopy.Length > 0) { readsCopy[0] = default; Check(member.CopyLatestSourceCleanupReads().SequenceEqual(CleanupReads[profile]), "cleanup read trace is defensive"); }
        }
    }

    static int CompletedWrites(int profile, P point, int index) => point == P.BeforePublication ? Writes[profile].Length : point == P.Construction ? index : 0;

    static void StepwiseKnownnessAndActualClears()
    {
        for (int profile = 0; profile < 3; profile++)
        {
            int p = profile; var observed = new List<(P, int)>();
            using var member = M.New_TestConstruct(p, (owner, point, index) =>
            {
                if (point is P.CleanupWrite or P.CleanupRead or P.BeforeDrop) return;
                observed.Add((point, index)); int completed = CompletedWrites(p, point, index);
                Check(owner.CopyConstructionWrites().SequenceEqual(Writes[p].Take(completed)), "constructor trace grows only after executed writes");
                BytesEqual(owner, Oracle(p, completed), "construction prefix " + p + "/" + point + "/" + index);
                Check(owner.SourceConstructionCompleted == (point == P.BeforePublication), "completion flag follows final source write");
            });
            Check(observed.SequenceEqual(ConstructionPoints[p]), "all and only exposed construction callbacks in source order");
        }
        byte[]? buffer = null;
        var first = M.New_TestConstruct(0, (owner, point, index) =>
        {
            if (point == P.Allocation)
            {
                buffer = Value<byte[]>(owner, "raw"); Check(buffer.Length == 240, "real allocation extent"); Array.Fill(buffer, (byte)0xa7);
                BytesEqual(owner, Oracle(0, 0), "nonzero allocated bytes remain unknown until written");
                Set(owner, "countAtF0", -123); Check(owner.ObserveRelativeByte(240) == default, "unwritten poisoned tail is unknown");
            }
            if (point == P.Construction && index == 1)
            {
                var actual = buffer ?? throw new Exception("Missing actual construction allocation");
                Check(actual.Take(160).All(b => b == 0) && actual.Skip(160).All(b => b == 0xa7), "first actual clear stops exactly at 160");
                Array.Fill(actual, (byte)0x19, 0, 160); Array.Fill(actual, (byte)0x29, 160, 80);
                for (int i = 0; i < 240; i++) Check(owner.ObserveRelativeByte(i) == (i < 160 ? Scalar(0x19, 0) : default), "actual poisoned known segment and unknown second segment");
            }
            if (point == P.Construction && index == 2)
            {
                Check(buffer!.Take(160).All(b => b == 0x19) && buffer!.Skip(160).All(b => b == 0), "second actual clear covers exactly 80 bytes and preserves first segment");
                Check(Value<int>(owner, "countAtF0") == -123 && owner.ObserveRelativeByte(240) == default, "raw clear neither writes nor declares tail count known");
            }
            if (point == P.Construction && index == 3)
            {
                Check(Value<int>(owner, "countAtF0") == 0 && Value<bool>(owner, "countKnown"), "actual final signed count is overwritten with zero");
                Check(buffer!.Take(160).All(b => b == 0x19) && buffer!.Skip(160).All(b => b == 0), "tail write does not repeat either raw clear");
            }
        });
        Check(ReferenceEquals(Field(first, "raw"), buffer), "source writes use the one actual owner buffer");
        var backing = buffer ?? throw new Exception("Missing actual live allocation");
        backing[0] = 0x42; backing[159] = 0x43; backing[160] = 0x44; backing[239] = 0x45;
        var firstView = first.BorrowView();
        foreach (int i in new[] { 0, 159, 160, 239 }) Check(firstView.ObserveRelativeByte(i) == Scalar(backing[i], 0), "view reads actual mutable raw storage");
        first.Dispose(); AssertReleased(first, 0, 1, false, buffer);
    }

    static void InlineStorageAndEmptyCleanup()
    {
        var anti = Create(1); var view = anti.BorrowView();
        Set(anti, "vptr", 0x12345678); Set(anti, "word08", 0x8877665544332211UL);
        for (int i = 0; i < 8; i++) Check(view.ObserveRelativeByte(i) == Vtable(0x12345678), "symbolic vptr observation reads actual address");
        for (int i = 8; i < 16; i++) Check(view.ObserveRelativeByte(i) == default, "unknown +08 stays unknown despite poisoned CLR storage");
        var callbacks = new List<(P, int)>();
        anti.Fault = (owner, point, index) =>
        {
            callbacks.Add((point, index)); Check(owner.CopyLatestSourceCleanupReads().Length == 0, "literal-zero cleanup performs no object or pointer reads");
            if (point == P.CleanupWrite && index == 0)
                Check(Value<int>(owner, "vptr") == 0x1c20d50 && Value<ulong>(owner, "word08") == 0x8877665544332211UL && !Value<bool>(owner, "word08Known"), "cleanup vptr rewrite precedes +08 clear");
            if (point == P.CleanupWrite && index == 1)
                Check(Value<ulong>(owner, "word08") == 0 && Value<bool>(owner, "word08Known"), "actual +08 write is zero before literal-zero skip");
        };
        anti.Dispose(); Check(callbacks.SequenceEqual(CleanupPoints[1]), "exact anti-bot cleanup source writes then NEW drop");
        TracesEqual(anti, CleanupWrites[1], [], "anti-bot literal-zero skip"); AssertReleased(anti, 1, 1, false);
        Throws<ObjectDisposedException>(() => view.ObserveRelativeByte(8), "anti-bot retained view invalidated");

        var last = Create(2); var lastView = last.BorrowView();
        const ulong left = 0xfedcba9876543210UL, right = 0x123456789abcdef0UL;
        Set(last, "word28", left); Set(last, "word30", right);
        for (int i = 0; i < 40; i++) Check(lastView.ObserveRelativeByte(i) == default, "third unwritten 40-byte prefix remains unknown");
        for (int i = 0; i < 8; i++)
        {
            Check(lastView.ObserveRelativeByte(40 + i) == Scalar(left, i), "third +28 reads actual inline ulong");
            Check(lastView.ObserveRelativeByte(48 + i) == Scalar(right, i), "third +30 reads actual inline ulong");
        }
        int calls = 0;
        last.Fault = (owner, point, index) =>
        {
            calls++; Check(point == P.BeforeDrop && index == 0, "complete 93c32e has only NEW before-drop callback");
            TracesEqual(owner, [], [], "complete empty source cleanup");
            Check(Value<ulong>(owner, "word28") == left && Value<ulong>(owner, "word30") == right, "empty source cleanup does not manufacture inline clears");
        };
        last.Dispose(); Check(calls == 1, "exactly one NEW drop for third member"); AssertReleased(last, 2, 1, false);
        Throws<ObjectDisposedException>(() => lastView.ObserveRelativeByte(40), "third retained view invalidated");
    }

    static void AllConstructionFailures()
    {
        for (int profile = 0; profile < 3; profile++)
        foreach (var target in ConstructionPoints[profile])
        {
            int p = profile; var operation = new Exception("injected construction " + p + "/" + target);
            M? captured = null; Recovered_Player90ec8View? view = null; byte[]? raw = null;
            int completed = CompletedWrites(p, target.Point, target.Index);
            var actual = Throws<Exception>(() => M.New_TestConstruct(p, (owner, point, index) =>
            {
                if ((point, index) != target) return;
                captured = owner; view = owner.BorrowView(); raw = Field(owner, "raw") as byte[];
                BytesEqual(owner, Oracle(p, completed), "fault at exact construction boundary");
                throw operation;
            }), "member construction callback failure");
            boundedFailureCases++; constructionBoundaries++;
            Check(ReferenceEquals(actual, operation) && captured is not null, "same operation object rethrown after successful partial cleanup");
            Check(captured!.CopyConstructionWrites().SequenceEqual(Writes[p].Take(completed)) && captured.SourceConstructionCompleted == (target.Point == P.BeforePublication), "fault never executes future constructor writes");
            bool sourceCleanup = p == 0 ? completed == 3 : p == 1 && completed == 1;
            var expectedWrites = sourceCleanup ? CleanupWrites[p] : [];
            var expectedReads = sourceCleanup ? CleanupReads[p] : [];
            TracesEqual(captured, expectedWrites, expectedReads, "partial construction cleanup");
            AssertReleased(captured, p, 1, true, raw, expectedWrites.Length, expectedReads.Length, raw is not null);
            Throws<ObjectDisposedException>(() => view!.ObserveRelativeByte(0), "partial construction retained view closes");
        }
        Check(constructionBoundaries == 13, "all thirteen exposed member construction callbacks faulted");

        foreach (int completed in new[] { 1, 2 })
        {
            M? captured = null; byte[]? raw = null; var operation = new Exception("unknown count must not be read"); int drops = 0;
            var actual = Throws<Exception>(() => M.New_TestConstruct(0, (owner, point, index) =>
            {
                if (point == P.Construction && index == completed)
                {
                    captured = owner; raw = Value<byte[]>(owner, "raw"); Array.Fill(raw, (byte)0x6d);
                    Set(owner, "countAtF0", int.MinValue); Check(!Value<bool>(owner, "countKnown"), "pre-count knownness remains false"); throw operation;
                }
                if (point == P.BeforeDrop)
                {
                    drops++; TracesEqual(owner, [], [], "NEW-only pre-count cleanup");
                    Check(Value<int>(owner, "countAtF0") == int.MinValue && raw!.All(b => b == 0x6d), "no invented signed read or source clear before known count");
                }
            }), "partial pre-count constructor failure");
            boundedFailureCases++;
            Check(ReferenceEquals(actual, operation) && drops == 1, "unknown-count cleanup does not turn into nonfresh refusal");
            AssertReleased(captured!, 0, 1, true, raw, 0, 0);
        }
    }

    static void AllCleanupFailures()
    {
        for (int profile = 0; profile < 3; profile++)
        foreach (var target in CleanupPoints[profile])
        {
            var member = Create(profile); var view = member.BorrowView(); var operation = new Exception("injected cleanup " + profile + "/" + target);
            var raw = Field(member, "raw") as byte[]; if (raw is not null) Array.Fill(raw, (byte)0xa5);
            Set(member, "word08", 0x87654321UL); Set(member, "word28", 0x1020304050607080UL); Set(member, "word30", 0x8877665544332211UL);
            if (profile == 1) Set(member, "vptr", 0x11223344);
            bool fired = false;
            member.Fault = (_, point, index) => { if ((point, index) == target && !fired) { fired = true; throw operation; } };
            Check(ReferenceEquals(Throws<Exception>(member.Dispose, "cleanup callback failure"), operation), "cleanup preserves callback exception identity");
            boundedFailureCases++; cleanupBoundaries++;
            int writeCount = profile == 0 ? (target.Point == P.BeforeDrop || target == (P.CleanupWrite, 1) ? 2 : 1) :
                profile == 1 ? (target == (P.CleanupWrite, 0) ? 1 : 2) : 0;
            int readCount = profile == 0 && target != (P.CleanupWrite, 0) ? 1 : 0;
            TracesEqual(member, CleanupWrites[profile].Take(writeCount), CleanupReads[profile].Take(readCount), "failed cleanup keeps already executed source effects");
            Check(member.ObserveLifetime() == new New_Player90ec8Lifetime(S.CleanupIncomplete, true, 1) &&
                member.CopyCleanupSummary() == new New_Player90ec8Cleanup(readCount, writeCount, 0, 0, false), "before-drop fault retains actual owner without NEW drop accounting");
            if (profile == 0)
                Check(ReferenceEquals(Field(member, "raw"), raw) && raw!.Take(160).All(b => b == 0) && raw!.Skip(160).All(b => b == 0xa5), "failed cleanup retains exact 160-byte source clear and untouched 80-byte suffix");
            if (profile == 1)
                Check(Value<int>(member, "vptr") == 0x1c20d50 && Value<ulong>(member, "word08") == (writeCount == 1 ? 0x87654321UL : 0UL) &&
                    Value<bool>(member, "word08Known") == (writeCount == 2), "anti-bot cleanup source prefix is not rolled back or advanced");
            if (profile == 2)
                Check(Value<ulong>(member, "word28") == 0x1020304050607080UL && Value<ulong>(member, "word30") == 0x8877665544332211UL, "empty source cleanup preserves actual inline storage before NEW drop");
            Throws<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "retained view closes immediately on failed cleanup");
            Throws<ObjectDisposedException>(() => member.BorrowView(), "failed owner cannot lend a new view");
            member.Dispose(); TracesEqual(member, CleanupWrites[profile], CleanupReads[profile], "retry trace is latest attempt, not accumulated history");
            AssertReleased(member, profile, 2, false, raw);
        }
        Check(cleanupBoundaries == 8, "all eight exposed member cleanup callbacks faulted");
    }

    static void ActualSignedCountAndNewGuard()
    {
        foreach (int poison in new[] { 1, -1, int.MaxValue, int.MinValue })
        {
            var member = Create(0); var view = member.BorrowView(); var raw = Value<byte[]>(member, "raw");
            Array.Fill(raw, (byte)0xdb); Set(member, "countAtF0", poison);
            for (int i = 0; i < 4; i++) Check(view.ObserveRelativeByte(240 + i) == Scalar(unchecked((uint)poison), i), "tail observations read actual signed-count bytes");
            var events = new List<(P, int)>();
            member.Fault = (owner, point, index) =>
            {
                events.Add((point, index));
                if (point == P.CleanupWrite && index == 0)
                {
                    Check(raw.Take(160).All(b => b == 0) && raw.Skip(160).All(b => b == 0xdb), "source clear actually precedes signed count read");
                    TracesEqual(owner, CleanupWrites[0].Take(1), [], "count not read during first clear callback");
                }
            };
            var refusal = Throws<InvalidOperationException>(member.Dispose, "NEW nonzero-count scope refusal"); boundedFailureCases++;
            Check(refusal.Message.Contains("NEW", StringComparison.Ordinal) && events.SequenceEqual(new[] { (P.CleanupWrite, 0), (P.CleanupRead, 0) }), "positive and negative counts stop only at explicit NEW scope guard");
            Check(Value<int>(member, "countAtF0") == poison && ReferenceEquals(Field(member, "raw"), raw) &&
                member.ObserveLifetime() == new New_Player90ec8Lifetime(S.CleanupIncomplete, true, 1), "nonzero count and actual owner retained without automatic repair");
            TracesEqual(member, CleanupWrites[0].Take(1), [new R(0x92dca1, 240, 4, poison)], "one actual signed count read, no pointer read or delete loop");
            Check(member.CopyCleanupSummary() == new New_Player90ec8Cleanup(1, 1, 0, 0, false), "refusal preserves source write/read but no NEW clear/drop");
            Throws<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "count-refused retained view closes");
            raw[0] = 0xe1; events.Clear(); Throws<InvalidOperationException>(member.Dispose, "unchanged poison remains refused on retry"); boundedFailureCases++;
            Check(raw[0] == 0 && raw.Skip(160).All(b => b == 0xdb) && Value<int>(member, "countAtF0") == poison && member.ObserveLifetime().CleanupAttempts == 2,
                "retry repeats actual source clear and still cannot repair poisoned count");
            // Restore only this explicit test mutation. Production cleanup never repairs it.
            Set(member, "countAtF0", 0); raw[159] = 0x77; events.Clear(); member.Dispose();
            Check(events.SequenceEqual(CleanupPoints[0]), "fresh retry executes exact write/read/write/drop order");
            TracesEqual(member, CleanupWrites[0], CleanupReads[0], "test-only restored count retry"); AssertReleased(member, 0, 3, false, raw);
        }

        var actualRead = Create(0); var storage = Value<byte[]>(actualRead, "raw"); Array.Fill(storage, (byte)0x58);
        actualRead.Fault = (owner, point, index) => { if (point == P.CleanupWrite && index == 0) Set(owner, "countAtF0", -17); };
        Throws<InvalidOperationException>(actualRead.Dispose, "read must occur after source-clear callback mutation"); boundedFailureCases++;
        TracesEqual(actualRead, CleanupWrites[0].Take(1), [new R(0x92dca1, 240, 4, -17)], "actual post-clear signed read, not cached initial value");
        actualRead.Fault = null; Set(actualRead, "countAtF0", 0); actualRead.Dispose(); AssertReleased(actualRead, 0, 2, false, storage);

        var sampled = Create(0);
        sampled.Fault = (owner, point, index) =>
        {
            if (point == P.CleanupRead)
            {
                Check(Value<int>(owner, "countAtF0") == 0, "CleanupRead callback follows the actual zero-count sample");
                Set(owner, "countAtF0", 33);
            }
            if ((point == P.CleanupWrite && index == 1) || point == P.BeforeDrop)
                Check(Value<int>(owner, "countAtF0") == 0, "final source count write is an actual zero before NEW drop");
        };
        sampled.Dispose();
        Check(Value<int>(sampled, "countAtF0") == 0, "final actual source count write follows the sampled zero read");
        TracesEqual(sampled, CleanupWrites[0], CleanupReads[0], "guard uses actual recorded sampled count"); AssertReleased(sampled, 0, 1, false);
    }

    static void MemberOperationThenRetainedCleanup()
    {
        foreach (var selection in new[] { (Profile: 0, Point: P.Allocation), (Profile: 0, Point: P.BeforePublication), (Profile: 1, Point: P.BeforePublication), (Profile: 2, Point: P.BeforePublication) })
        {
            var operation = new Exception("construction operation"); var cleanup = new Exception("before-drop cleanup");
            M? owner = null; Recovered_Player90ec8View? view = null; byte[]? raw = null; bool failedDrop = false;
            var aggregate = Throws<AggregateException>(() => M.New_TestConstruct(selection.Profile, (member, point, _) =>
            {
                if (point == selection.Point)
                {
                    owner = member; view = member.BorrowView(); raw = Field(member, "raw") as byte[];
                    if (raw is not null) Array.Fill(raw, (byte)0xbc);
                    throw operation;
                }
                if (point == P.BeforeDrop && !failedDrop) { failedDrop = true; throw cleanup; }
            }), "operation plus retained member cleanup failure"); boundedFailureCases++;
            Check(aggregate.InnerExceptions.Count == 2 && ReferenceEquals(aggregate.InnerExceptions[0], operation) &&
                aggregate.InnerExceptions[1] is New_Player90ec8MemberCleanupException && ReferenceEquals(aggregate.InnerExceptions[1].InnerException, cleanup), "operation-first aggregate retains exact cleanup error and actual owner");
            var keeper = (New_Player90ec8MemberCleanupException)aggregate.InnerExceptions[1];
            Check(owner is not null && owner.ObserveLifetime() == new New_Player90ec8Lifetime(S.CleanupIncomplete, true, 1) && owner.CopyCleanupSummary().NewPartialFailureCleanup,
                "construction cleanup failure retains actual state and partial classification");
            Throws<ObjectDisposedException>(() => view!.ObserveRelativeByte(0), "unpublished retained standalone view closed");
            bool partialRaw = selection.Point == P.Allocation;
            if (partialRaw)
            {
                TracesEqual(owner, [], [], "pre-count aggregate retains unknown raw state");
                Check(raw!.All(b => b == 0xbc) && !Value<bool>(owner, "countKnown"), "partial pre-count cleanup has no source effects before drop");
            }
            keeper.New_RetryCleanup(); keeper.New_RetryCleanup();
            AssertReleased(owner, selection.Profile, 2, true, raw, partialRaw ? 0 : null, partialRaw ? 0 : null);
        }

        var op = new Exception("unpublished poisoned count"); M? failed = null; byte[]? retained = null;
        var both = Throws<AggregateException>(() => M.New_TestConstruct(0, (member, point, _) =>
        {
            if (point != P.BeforePublication) return;
            failed = member; retained = Value<byte[]>(member, "raw"); Array.Fill(retained, (byte)0xa8); Set(member, "countAtF0", -5); throw op;
        }), "operation followed by real NEW count refusal"); boundedFailureCases++;
        Check(both.InnerExceptions.Count == 2 && ReferenceEquals(both.InnerExceptions[0], op) && both.InnerExceptions[1] is New_Player90ec8MemberCleanupException { InnerException: InvalidOperationException }, "real cleanup refusal remains second in operation aggregate");
        var countKeeper = (New_Player90ec8MemberCleanupException)both.InnerExceptions[1];
        Check(retained!.Take(160).All(b => b == 0) && retained!.Skip(160).All(b => b == 0xa8) && Value<int>(failed!, "countAtF0") == -5, "original source clear survives failed construction cleanup");
        Throws<InvalidOperationException>(countKeeper.New_RetryCleanup, "member keeper cannot repair count"); boundedFailureCases++;
        Set(failed!, "countAtF0", 0); // Explicit test-only restoration of the preceding poison.
        countKeeper.New_RetryCleanup(); AssertReleased(failed!, 0, 3, true, retained);
    }

    static IEnumerable<(GP Point, int Index)> CohortConstructionPoints()
    {
        for (int i = 0; i < 3; i++) { yield return (GP.BeforeMember, i); yield return (GP.AfterMember, i); }
        yield return (GP.BeforePublication, 3);
    }

    static int CohortCompleted(GP point, int index) => point == GP.BeforePublication ? 3 : point == GP.BeforeMember ? index : index + 1;
    static M[] Members(G owner) => Enumerable.Range(0, owner.ConstructedMembers).Select(i => owner.HeldForTest(i)!).ToArray();

    static void CohortNormalAndConstructionFailures()
    {
        var owner = G.New_ConstructSourceOrder(); var members = Members(owner); var views = Enumerable.Range(0, 3).Select(owner.BorrowView).ToArray();
        Check(owner.Stage == S.Live && owner.ConstructedMembers == 3 && owner.LiveHeldMembers == 3, "cohort owns exactly three independently constructed members");
        for (int p = 0; p < 3; p++)
        {
            Check(members[p].SourceEntry == Entries[p] && members[p].SourcePlayerOffset == Offsets[p], "cohort holds correct actual factory in source order");
            var bytes = Oracle(p);
            for (int i = 0; i < bytes.Length + Gaps[p]; i++) Check(views[p].ObserveRelativeByte(i) == (i < bytes.Length ? bytes[i] : default), "cohort view preserves complete knownness and gaps");
        }
        Throws<ArgumentOutOfRangeException>(() => owner.BorrowView(-1), "negative cohort slot");
        Throws<ArgumentOutOfRangeException>(() => owner.BorrowView(3), "cohort slot upper bound");
        var released = new List<int>(); var raw = Value<byte[]>(members[0], "raw");
        owner.Fault = (cohort, point, index) =>
        {
            Check(point == GP.AfterRelease && cohort.HeldForTest(index) is null && members[index].ObserveLifetime().Stage == S.Disposed, "release callback follows actual successful removal");
            Check(cohort.LiveHeldMembers == index, "reverse drain holds exactly unreleased predecessors"); released.Add(index);
        };
        owner.Dispose(); owner.Dispose();
        Check(released.SequenceEqual(new[] { 2, 1, 0 }) && owner.CopyCleanupOffsets().SequenceEqual(Offsets.Reverse()) &&
            owner.Stage == S.Disposed && owner.LiveHeldMembers == 0 && owner.ConstructedMembers == 3, "cohort releases real members exactly once in reverse order");
        var copy = owner.CopyCleanupOffsets(); copy[0] = 0; Check(owner.CopyCleanupOffsets()[0] == Offsets[2], "cohort release history is a defensive copy");
        for (int p = 0; p < 3; p++)
        {
            AssertReleased(members[p], p, 1, false, p == 0 ? raw : null);
            Throws<ObjectDisposedException>(() => views[p].ObserveRelativeByte(0), "retained cohort view closes");
        }
        Throws<ObjectDisposedException>(() => owner.BorrowView(0), "disposed cohort cannot lend views");

        foreach (var target in CohortConstructionPoints())
        {
            var operation = new Exception("cohort construction callback " + target); G? captured = null; M[] held = []; Recovered_Player90ec8View[] retainedViews = [];
            var actual = Throws<Exception>(() => G.New_TestConstruct((cohort, point, index) =>
            {
                if ((point, index) != target) return;
                captured = cohort; int count = CohortCompleted(point, index); held = Members(cohort);
                retainedViews = Enumerable.Range(0, count).Select(cohort.BorrowView).ToArray();
                Check(cohort.ConstructedMembers == count && cohort.LiveHeldMembers == count && Enumerable.Range(count, 3 - count).All(i => cohort.HeldForTest(i) is null), "only completed source prefix exists at cohort fault");
                throw operation;
            }), "cohort construction failure"); boundedFailureCases++; cohortConstructionBoundaries++;
            Check(ReferenceEquals(actual, operation) && captured is not null && captured.Stage == S.Disposed && captured.LiveHeldMembers == 0 &&
                captured.CopyCleanupOffsets().SequenceEqual(Offsets.Take(held.Length).Reverse()), "same cohort operation rethrown after completed-prefix drain");
            for (int p = 0; p < held.Length; p++) AssertReleased(held[p], p, 1, false);
            foreach (var retainedView in retainedViews) Throws<ObjectDisposedException>(() => retainedView.ObserveRelativeByte(0), "failed cohort-construction retained view closes");
        }
        Check(cohortConstructionBoundaries == 7, "all seven cohort construction callbacks faulted");
    }

    static void CohortCallbackFailures()
    {
        for (int target = 0; target < 3; target++)
        {
            var owner = G.New_ConstructSourceOrder(); var members = Members(owner); var marker = new Exception("after release " + target);
            var views = Enumerable.Range(0, 3).Select(owner.BorrowView).ToArray();
            owner.Fault = (_, point, index) => { if (point == GP.AfterRelease && index == target) throw marker; };
            Check(ReferenceEquals(Throws<Exception>(owner.Dispose, "after-release callback failure"), marker), "exact callback error follows actual release");
            boundedFailureCases++; cohortReleaseBoundaries++;
            Check(owner.Stage == S.Disposed && owner.LiveHeldMembers == 0 && owner.CopyCleanupOffsets().SequenceEqual(Offsets.Reverse()), "callback failure does not prevent any other member draining");
            foreach (var member in members) Check(member.ObserveLifetime() == new New_Player90ec8Lifetime(S.Disposed, false, 1), "callback fault cannot retain or repeat already dropped member");
            foreach (var view in views) Throws<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "cohort callback failure closes retained views");
            owner.Dispose(); Check(owner.CopyCleanupOffsets().Length == 3, "callback-failed disposal remains idempotent");
        }
        Check(cohortReleaseBoundaries == 3, "all three cohort release callbacks faulted");
        var all = G.New_ConstructSourceOrder(); Exception[] markers = [new("release zero"), new("release one"), new("release two")];
        all.Fault = (_, point, index) => { if (point == GP.AfterRelease) throw markers[index]; };
        var aggregate = Throws<AggregateException>(all.Dispose, "three release callback failures"); boundedFailureCases++;
        Check(aggregate.InnerExceptions.SequenceEqual(markers.Reverse()) && all.Stage == S.Disposed && all.LiveHeldMembers == 0 && all.CopyCleanupOffsets().SequenceEqual(Offsets.Reverse()), "multiple callback errors preserve reverse order after complete drain");
        all.Dispose();

        var operation = new Exception("cohort unpublished operation"); var cleanup = new Exception("cohort after-release error"); G? failed = null;
        var both = Throws<AggregateException>(() => G.New_TestConstruct((owner, point, index) =>
        {
            if (point == GP.BeforePublication) { failed = owner; throw operation; }
            if (point == GP.AfterRelease && index == 1) throw cleanup;
        }), "cohort operation plus release callback error"); boundedFailureCases++;
        Check(both.InnerExceptions.Count == 2 && ReferenceEquals(both.InnerExceptions[0], operation) && ReferenceEquals(both.InnerExceptions[1], cleanup) &&
            failed is not null && failed.Stage == S.Disposed && failed.LiveHeldMembers == 0 && failed.CopyCleanupOffsets().SequenceEqual(Offsets.Reverse()), "cohort operation remains first while all members drain despite callback error");
    }

    static void CohortRetainedCountAndOperationOrder()
    {
        var operation = new Exception("cohort before publication"); G? captured = null; M[] members = []; Recovered_Player90ec8View[] views = []; Recovered_Player90ec8View[] directViews = []; byte[]? raw = null;
        var aggregate = Throws<AggregateException>(() => G.New_TestConstruct((candidate, point, _) =>
        {
            if (point != GP.BeforePublication) return;
            captured = candidate; members = Members(candidate); views = Enumerable.Range(0, 3).Select(candidate.BorrowView).ToArray(); directViews = members.Select(m => m.BorrowView()).ToArray();
            raw = Value<byte[]>(members[0], "raw"); Array.Fill(raw, (byte)0x9e); Set(members[0], "countAtF0", -1); throw operation;
        }), "cohort operation plus actual count refusal"); boundedFailureCases++;
        Check(aggregate.InnerExceptions.Count == 2 && ReferenceEquals(aggregate.InnerExceptions[0], operation) && aggregate.InnerExceptions[1] is New_Player90ec8CohortCleanupException { InnerException: InvalidOperationException }, "operation-first aggregate keeps actual failed-count cohort owner");
        var keeper = (New_Player90ec8CohortCleanupException)aggregate.InnerExceptions[1]; var owner = captured!;
        Check(owner.Stage == S.CleanupIncomplete && owner.LiveHeldMembers == 1 && ReferenceEquals(owner.HeldForTest(0), members[0]) && owner.HeldForTest(1) is null && owner.HeldForTest(2) is null &&
            owner.CopyCleanupOffsets().SequenceEqual(new[] { Offsets[2], Offsets[1] }), "failed count owner retained while other real members drain");
        Check(raw!.Take(160).All(b => b == 0) && raw!.Skip(160).All(b => b == 0x9e) && Value<int>(members[0], "countAtF0") == -1, "cohort refusal preserves source clear and poisoned count");
        foreach (var view in views.Concat(directViews)) Throws<ObjectDisposedException>(() => view.ObserveRelativeByte(0), "both retained cohort and standalone views close");
        Throws<ObjectDisposedException>(() => owner.BorrowView(0), "retained cohort cannot lend views");
        var retry = Throws<New_Player90ec8CohortCleanupException>(keeper.New_RetryCleanup, "unrestored count refuses retained cohort retry"); boundedFailureCases++;
        Check(retry.InnerException is InvalidOperationException && owner.LiveHeldMembers == 1 && owner.CopyCleanupOffsets().Length == 2 &&
            members[0].ObserveLifetime().CleanupAttempts == 2 && members[1].ObserveLifetime().CleanupAttempts == 1 && members[2].ObserveLifetime().CleanupAttempts == 1,
            "retry reaches only retained member and does not automatically repair count or repeat other releases");
        Set(members[0], "countAtF0", 0); // Explicit test-only restoration of this test's poison.
        keeper.New_RetryCleanup(); keeper.New_RetryCleanup();
        Check(owner.Stage == S.Disposed && owner.LiveHeldMembers == 0 && owner.CopyCleanupOffsets().SequenceEqual(Offsets.Reverse()), "original keeper drains same retained member after explicit restoration");
        AssertReleased(members[0], 0, 3, false, raw); AssertReleased(members[1], 1, 1, false); AssertReleased(members[2], 2, 1, false);
    }

    static void CohortMultipleCleanupFailures()
    {
        var owner = G.New_ConstructSourceOrder(); var members = Members(owner); var raw = Value<byte[]>(members[0], "raw"); Array.Fill(raw, (byte)0xcd); Set(members[0], "countAtF0", 1);
        var afterRelease = new Exception("third release callback"); var beforeDrop = new Exception("second before drop"); bool dropFailed = false;
        members[1].Fault = (_, point, _) => { if (point == P.BeforeDrop && !dropFailed) { dropFailed = true; throw beforeDrop; } };
        owner.Fault = (_, point, index) => { if (point == GP.AfterRelease && index == 2) throw afterRelease; };
        var keeper = Throws<New_Player90ec8CohortCleanupException>(owner.Dispose, "mixed reverse cleanup failures"); boundedFailureCases++;
        Check(keeper.InnerException is AggregateException errors && errors.InnerExceptions.Count == 3 && ReferenceEquals(errors.InnerExceptions[0], afterRelease) &&
            ReferenceEquals(errors.InnerExceptions[1], beforeDrop) && errors.InnerExceptions[2] is InvalidOperationException, "reverse error order preserves release, before-drop, and actual count refusal");
        Check(owner.Stage == S.CleanupIncomplete && owner.LiveHeldMembers == 2 && ReferenceEquals(owner.HeldForTest(0), members[0]) && ReferenceEquals(owner.HeldForTest(1), members[1]) &&
            owner.HeldForTest(2) is null && owner.CopyCleanupOffsets().SequenceEqual(new[] { Offsets[2] }), "only failed actual owners retained after mixed errors");
        TracesEqual(members[1], CleanupWrites[1], [], "second actual source writes persist before failed NEW drop");
        Throws<New_Player90ec8CohortCleanupException>(keeper.New_RetryCleanup, "remaining poisoned count after other retained owner drains"); boundedFailureCases++;
        Check(owner.LiveHeldMembers == 1 && owner.HeldForTest(1) is null && owner.CopyCleanupOffsets().SequenceEqual(new[] { Offsets[2], Offsets[1] }) &&
            members[1].ObserveLifetime().CleanupAttempts == 2 && members[2].ObserveLifetime().CleanupAttempts == 1, "retry drains newly successful owner despite earlier retained count failure");
        Set(members[0], "countAtF0", 0); // Explicit test-only restoration; cleanup never resets a refused count.
        keeper.New_RetryCleanup(); keeper.New_RetryCleanup();
        Check(owner.Stage == S.Disposed && owner.LiveHeldMembers == 0 && owner.CopyCleanupOffsets().SequenceEqual(Offsets.Reverse()), "mixed-failure retained owner eventually releases exactly once");
        AssertReleased(members[0], 0, 3, false, raw); AssertReleased(members[1], 1, 2, false); AssertReleased(members[2], 2, 1, false);
    }

    static int Main(string[] args)
    {
        (string Name, Action Run)[] tests =
        [
            ("independent contract and fixed public surface", ContractAndPublicSurface),
            ("all known bytes, unknown bytes, gaps, names, and defensive copies", NormalMembersAndUnknownBytes),
            ("stepwise knownness and real 160/80/count construction writes", StepwiseKnownnessAndActualClears),
            ("actual inline words, anti-bot literal-zero skip, complete empty cleanup", InlineStorageAndEmptyCleanup),
            ("all thirteen construction failures and NEW-only unknown-count cleanup", AllConstructionFailures),
            ("all eight cleanup callback failures and retained source effects", AllCleanupFailures),
            ("actual signed count ordering and explicit NEW nonzero guard", ActualSignedCountAndNewGuard),
            ("operation-first retained member aggregates and retry", MemberOperationThenRetainedCleanup),
            ("cohort source order, reverse drain, and all construction failures", CohortNormalAndConstructionFailures),
            ("cohort release callbacks, continued drain, and error order", CohortCallbackFailures),
            ("failed count cohort retention, both view kinds, explicit restoration", CohortRetainedCountAndOperationOrder),
            ("mixed cohort cleanup errors retain only failed actual owners", CohortMultipleCleanupFailures)
        ];
        var outcomes = new List<object>(); int failedTests = 0;
        foreach (var test in tests)
        {
            try { test.Run(); outcomes.Add(new { name = test.Name, passed = true, error = (string?)null }); }
            catch (Exception error) { failedTests++; outcomes.Add(new { name = test.Name, passed = false, error = error.ToString() }); Console.Error.WriteLine(test.Name + ": " + error); }
        }
        string output = args.Length == 0 ? Path.Combine("runtime", "managed-result.json") : args[0];
        string fullPath = Path.GetFullPath(output); Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        var result = new
        {
            schema = "gs-player-cohort-90ec8-managed-result-v1", passed = failedTests == 0, assertions, boundedFailureCases,
            memberConstructionBoundaries = constructionBoundaries, memberCleanupCallbacks = cleanupBoundaries,
            cohortConstructionBoundaries, cohortReleaseCallbacks = cohortReleaseBoundaries,
            sourceWriteCounts = new[] { 3, 1, 2 }, sourceCleanupReadCounts = new[] { 1, 0, 0 }, sourceCleanupWriteCounts = new[] { 2, 2, 0 },
            actualMembers = 3, actualRawStorageBytes = 240, placementGaps = Gaps, thirdUnknownPrefixBytes = 40,
            nonzeroCountGuardIsNewScope = true, negativeNativePredicateNotReimplemented = true,
            sourceExecution = false, nativeExecution = false, sourcePointerReadsOnFreshPath = 0, sourceDeleteCallsOnFreshPath = 0,
            nativeEhClosed = false, unknownCheckMethodsImplemented = false, prefixModified = false,
            tests = outcomes
        };
        File.WriteAllText(fullPath, JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine);
        Console.WriteLine(JsonSerializer.Serialize(new { passed = failedTests == 0, assertions, boundedFailureCases, output = fullPath }));
        return failedTests == 0 ? 0 : 1;
    }
}
