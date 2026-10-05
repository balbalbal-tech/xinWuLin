using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using Member = Jianxia2.Server.GS.Actors.Recovered_PlayerChild92980;

internal sealed class InjectedFault(string message) : Exception(message) { }

internal static class Program
{
    private const uint Poison = 0xa5a5a5a5;
    private const string ConstructorHash = "9dc6ce24397e3527e2a3c9f7da5d738f800f81502742543536cc9a3594d5024a";
    private const string CleanupHash = "101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e";
    private static int assertions, constructorCases, cleanupCases, retainedCases;
    private static Recovered_Player92980Write[] model = [];
    private static readonly FieldInfo[] ActualFields = [ActualField("dwordAt00"), ActualField("dwordAt04"), ActualField("dwordAt08")];
    private readonly record struct Boundary(New_Player92980Point Point, int Index, int Prefix);
    private static readonly Boundary[] ConstructorBoundaries =
    [
        new(New_Player92980Point.BeforeSourceWrite, 0, 0),
        new(New_Player92980Point.AfterSourceWrite, 0, 1),
        new(New_Player92980Point.BeforeSourceWrite, 1, 1),
        new(New_Player92980Point.AfterSourceWrite, 1, 2),
        new(New_Player92980Point.BeforeSourceWrite, 2, 2),
        new(New_Player92980Point.AfterSourceWrite, 2, 3),
        new(New_Player92980Point.BeforePublication, 0, 3)
    ];
    private static readonly New_Player92980Point[] CleanupBoundaries =
        [New_Player92980Point.BeforeSourceCleanup, New_Player92980Point.BeforeManagedRelease];
    private sealed record PrefixSnapshot(string Point, int Index, int Prefix, uint[] ActualDwords,
        Recovered_Player92980Fields KnownFields, byte?[] KnownBytes, Recovered_Player92980Write[] Writes);
    private sealed record FailureSnapshot(string Kind, string ConstructorPoint, int ConstructorIndex,
        string CleanupPoint, int Prefix, New_Player92980Cleanup BeforeRetry, New_Player92980Cleanup AfterRetry);
    private static readonly List<PrefixSnapshot> PrefixSnapshots = [];
    private static readonly List<FailureSnapshot> FailureSnapshots = [];

    private static int Main(string[] args)
    {
        Check(args.Length == 1, "output-argument");
        TestStaticEvidence();
        TestFixedPublicContract();
        TestPoisonedConstruction();
        TestMutableFieldsCopiesAndCleanup();
        TestConstructorFailures();
        TestDirectCleanupFailures();
        TestRetainedRollbackPairs();
        Check(PrefixSnapshots.Count == 7 && constructorCases == 7 && cleanupCases == 2 && retainedCases == 14,
            "finite-matrix-complete");
        var result = new
        {
            schemaVersion = 1,
            status = "passed",
            assertionCount = assertions,
            constructorHookSnapshots = PrefixSnapshots.Count,
            constructorFailureBoundaries = constructorCases,
            directCleanupFailureBoundaries = cleanupCases,
            retainedRollbackPairs = retainedCases,
            totalInjectedFailureCases = constructorCases + cleanupCases + retainedCases,
            sourceEntry = "c71398",
            sourceCleanupEntry = "c713c2",
            playerOffset = "92980",
            representedExtent = 12,
            placementDistance = 24,
            unknownPlacementBytes = 12,
            actualScalarFields = 3,
            actualFieldPoison = "a5a5a5a5",
            sourceWrites = model,
            constructorFunctionSha256 = ConstructorHash,
            cleanupFunctionSha256 = CleanupHash,
            staticEvidenceMemberFdes = 2,
            staticEvidenceMemberBytes = 52,
            staticEvidenceNegativeCases = 84,
            nativeCleanupObjectReads = 0,
            nativeCleanupObjectWrites = 0,
            nativeCleanupCalls = 0,
            cleanupPreservesMutatedActualFields = true,
            sameActualMemberRetained = true,
            staleViewsRejectedAtCleanupStart = true,
            copiedObservationsImmutable = true,
            rollbackIsNewPolicy = true,
            nativeSizeKnown = false,
            nativeClassNameKnown = false,
            nativeFieldTypesKnown = false,
            originalCodeExecuted = false,
            originalEhInferred = false,
            fullPlayerClaimed = false,
            traceSnapshots = PrefixSnapshots,
            failureSnapshots = FailureSnapshots
        };
        string destination = Path.GetFullPath(args[0]);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.WriteAllText(destination, JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        Console.WriteLine($"PASS: {assertions} assertions; {PrefixSnapshots.Count} constructor hook snapshots; {constructorCases + cleanupCases + retainedCases} injected failure cases ({constructorCases} constructor, {cleanupCases} cleanup, {retainedCases} retained rollback pairs)");
        return 0;
    }

    private static void TestStaticEvidence()
    {
        using var contractDocument = ReadEvidence("contract.json");
        JsonElement contract = contractDocument.RootElement;
        Check(contract.GetProperty("sourceEntry").GetInt32() == 0xc71398 &&
            contract.GetProperty("sourceCleanupEntry").GetInt32() == 0xc713c2 &&
            contract.GetProperty("sourcePlayerOffset").GetInt32() == 0x92980, "evidence-source-identities");
        foreach (string name in new[] { "provedClassName", "provedMethodNames", "originalFieldTypes", "nativeSize" })
            Check(contract.GetProperty(name).ValueKind == JsonValueKind.Null, "evidence-native-identity-and-types-unknown");
        Check(contract.GetProperty("representedExtent").GetInt32() == 12 &&
            contract.GetProperty("placementDistance").GetInt32() == 24, "evidence-extent-not-size");
        JsonElement gap = contract.GetProperty("unknownPlacementRanges");
        Check(gap.GetArrayLength() == 1 && gap[0][0].GetInt32() == 12 && gap[0][1].GetInt32() == 24, "evidence-unknown-gap");
        model = contract.GetProperty("constructorWrites").EnumerateArray().Select(w => new Recovered_Player92980Write(
            w.GetProperty("site").GetInt32(), w.GetProperty("offset").GetInt32(),
            w.GetProperty("width").GetInt32(), w.GetProperty("bits").GetUInt32())).ToArray();
        Check(model.SequenceEqual(new Recovered_Player92980Write[]
        {
            new(0xc713a4, 0, 4, 0), new(0xc713ae, 4, 4, 0), new(0xc713b9, 8, 4, uint.MaxValue)
        }), "evidence-three-ordered-dword-stores");
        foreach (string name in new[] { "constructorReads", "constructorCalls", "constructorBranches", "cleanupReads",
            "cleanupWrites", "cleanupCalls", "cleanupBranches", "globalsReadOrWritten", "resourcesAllocatedOrFreed" })
            Check(contract.GetProperty(name).GetArrayLength() == 0, "evidence-no-invented-source-effects");
        JsonElement proposal = contract.GetProperty("implementationProposal");
        Check(!proposal.GetProperty("rootReferenceStored").GetBoolean() &&
            !proposal.GetProperty("newSharedGlobalsOrStartupContext").GetBoolean() &&
            proposal.GetProperty("sharedProductionChanges").GetInt32() == 0, "evidence-no-context-or-shared-changes");
        using var spansDocument = ReadEvidence("function-spans.json");
        JsonElement spans = spansDocument.RootElement;
        Check(spans.GetArrayLength() == 2, "evidence-two-complete-member-fdes");
        int[] starts = [0xc71398, 0xc713c2], sizes = [42, 10], instructions = [11, 5];
        string[] hashes = [ConstructorHash, CleanupHash];
        for (int i = 0; i < 2; i++)
        {
            JsonElement span = spans[i];
            byte[] bytes = Convert.FromHexString(span.GetProperty("hex").GetString()!);
            Check(span.GetProperty("start").GetInt32() == starts[i] &&
                span.GetProperty("endExclusive").GetInt32() == starts[i] + sizes[i] &&
                span.GetProperty("bytes").GetInt32() == sizes[i] && bytes.Length == sizes[i] &&
                span.GetProperty("instructions").GetArrayLength() == instructions[i], "evidence-complete-fde-boundaries");
            Check(span.GetProperty("sha256").GetString() == hashes[i] &&
                Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() == hashes[i], "evidence-complete-fde-hash");
            Check(span.GetProperty("exactSymbols").GetArrayLength() == 0 &&
                span.GetProperty("containingSymbols").GetArrayLength() == 0, "evidence-no-class-symbol-inference");
        }
        using var summaryDocument = ReadEvidence("verification-summary.json");
        JsonElement summary = summaryDocument.RootElement;
        Check(summary.GetProperty("status").GetString() == "PASS" && summary.GetProperty("memberFdes").GetInt32() == 2 &&
            summary.GetProperty("memberBytes").GetInt32() == 52 && summary.GetProperty("negativeTests").GetInt32() == 84 &&
            summary.GetProperty("unknownPlacementBytes").GetInt32() == 12, "evidence-accepted-static-result");
        Check(summary.GetProperty("constructor").GetProperty("knownBytes").EnumerateArray().Select(b => b.GetByte())
            .SequenceEqual(Enumerable.Repeat((byte)0, 8).Concat(Enumerable.Repeat((byte)255, 4))), "evidence-eight-zero-four-ff-bytes");
    }

    private static void TestFixedPublicContract()
    {
        Type type = typeof(Member);
        MethodInfo[] factories = type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        Check(type.IsSealed && !type.IsGenericType && type.GetConstructors().Length == 0 && factories.Length == 1 &&
            factories[0].Name == "Recovered_ConstructAtC71398" && factories[0].ReturnType == type &&
            factories[0].GetParameters().Length == 0, "fixed-no-argument-factory-no-arbitrary-context");
        FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Check(fields.Count(f => f.FieldType == typeof(uint)) == 3, "three-actual-uint-bit-fields");
        Check(fields.All(f => f.FieldType == typeof(uint) || f.FieldType == typeof(int) || f.FieldType == typeof(bool) ||
            f.FieldType == typeof(New_Player92980Stage) || f.FieldType == typeof(List<Recovered_Player92980Write>) ||
            f.FieldType == typeof(Action<Member, New_Player92980Point, int>)), "no-invented-borrowed-root-globals-context-storage");
    }

    private static void TestPoisonedConstruction()
    {
        int seen = 0;
        Member member = Member.New_TestConstruct((owner, point, index) =>
        {
            if (!IsConstructorPoint(point)) return;
            VisitConstructor(owner, point, index, ref seen);
            PrefixSnapshots.Add(new(point.ToString(), index, ConstructorBoundaries[seen - 1].Prefix,
                ReadActual(owner), owner.New_TestFields,
                Enumerable.Range(0, 24).Select(owner.New_TestObserveRelativeByte).ToArray(), owner.CopyConstructionWrites()));
        });
        Check(seen == 7 && member.ObserveLifetime() == new New_Player92980Lifetime(New_Player92980Stage.Live, 3, 0),
            "normal-publication-after-all-seven-boundaries");
        Check(member.SourceEntry == 0xc71398 && member.SourceCleanupEntry == 0xc713c2 && member.SourcePlayerOffset == 0x92980 &&
            member.RepresentedExtent == 12 && member.PlacementDistance == 24 && member.NativeSize is null &&
            member.ProvedClassName is null && member.ProvedFieldTypes is null, "public-metadata-preserves-unknowns");
        Check(member.SourceConstructionCompleted && member.SourceWritesCompleted &&
            member.CopyFields() == new Recovered_Player92980Fields(0, 0, uint.MaxValue), "normal-three-scalar-values");
        Check(member.CopyFields().BitsAt08AsSigned == -1 && member.ProvedFieldTypes is null, "unchecked-minus-one-is-only-a-projection");
        Check(member.CopyByteObservations().SequenceEqual(Enumerable.Repeat<byte?>(0, 8).Concat(Enumerable.Repeat<byte?>(255, 4))),
            "normal-eight-zero-four-ff-bytes");
        for (int i = 12; i < 24; i++) Check(member.ObserveRelativeByte(i) is null, "public-relative-twelve-to-twenty-four-unknown");
        bool negativeRejected = false;
        try { member.ObserveRelativeByte(-1); }
        catch (ArgumentOutOfRangeException error) when (error.ParamName == "offset") { negativeRejected = true; }
        Check(negativeRejected, "negative-relative-offset-rejected");
        member.Dispose();
        Check(ReadActual(member).SequenceEqual(new uint[] { 0, 0, uint.MaxValue }), "cleanup-preserves-actual-dwords");
        AssertPrefix(member, 3);
        AssertCleanup(member, 1, 1, true, 1, false, New_Player92980Stage.Disposed);
        AssertRepeatInert(member, member.Dispose);
    }

    private static void TestMutableFieldsCopiesAndCleanup()
    {
        Member member = Member.Recovered_ConstructAtC71398();
        Recovered_Player92980View view = member.BorrowView();
        Recovered_Player92980Fields oldFields = member.CopyFields();
        byte?[] oldBytes = member.CopyByteObservations();
        Recovered_Player92980Write[] oldWrites = member.CopyConstructionWrites();
        uint[] changed = [0x10203040, 0x89abcdef, 0x76543210];
        member.New_TestSetRawFields(changed[0], changed[1], changed[2]);
        Check(ReadActual(member).SequenceEqual(changed) && view.CopyFields() == new Recovered_Player92980Fields(changed[0], changed[1], changed[2]),
            "live-view-reads-actual-mutated-fields");
        for (int i = 0; i < 12; i++)
            Check(view.ObserveRelativeByte(i) == unchecked((byte)(changed[i / 4] >> ((i % 4) * 8))), "live-view-bytes-read-actual-fields");
        Check(oldFields == new Recovered_Player92980Fields(0, 0, uint.MaxValue) &&
            oldBytes.SequenceEqual(Enumerable.Repeat<byte?>(0, 8).Concat(Enumerable.Repeat<byte?>(255, 4))), "old-field-and-byte-copies-immutable");
        oldWrites[0] = new(1, 1, 1, 1);
        oldBytes[0] = 77;
        Check(member.CopyConstructionWrites().SequenceEqual(model) && member.CopyByteObservations()[0] == 0x40,
            "returned-arrays-do-not-alias-member-state");
        Recovered_Player92980Fields changedCopy = view.CopyFields();
        int cleanupHooks = 0;
        member.Fault = (owner, point, index) =>
        {
            Check(ReferenceEquals(owner, member) && point == CleanupBoundaries[cleanupHooks] && index == 0,
                "normal-cleanup-hook-order-and-owner");
            cleanupHooks++;
            AssertStaleView(view);
            AssertPublicReadsRejected(owner);
        };
        member.Dispose();
        Check(cleanupHooks == 2 && ReadActual(member).SequenceEqual(changed), "cleanup-preserves-actual-dwords");
        Check(member.New_TestFields == changedCopy && oldFields == new Recovered_Player92980Fields(0, 0, uint.MaxValue),
            "cleanup-retains-actual-fields-and-old-copy");
        AssertStaleView(view);
        AssertCleanup(member, 1, 1, true, 1, false, New_Player92980Stage.Disposed);
        AssertRepeatInert(member, member.Dispose);
        Check(cleanupHooks == 2, "successful-repeat-does-not-reenter-cleanup");
    }

    private static void TestConstructorFailures()
    {
        foreach (Boundary target in ConstructorBoundaries)
        {
            var fault = new InjectedFault("constructor");
            Member? actual = null;
            int seen = 0, thrown = 0;
            bool caught = false;
            try
            {
                Member.New_TestConstruct((owner, point, index) =>
                {
                    actual = owner;
                    if (!IsConstructorPoint(point)) { AssertPrefix(owner, target.Prefix); return; }
                    VisitConstructor(owner, point, index, ref seen);
                    if (point == target.Point && index == target.Index) { thrown++; throw fault; }
                });
            }
            catch (InjectedFault error) when (ReferenceEquals(error, fault)) { caught = true; }
            Check(caught && thrown == 1 && actual is not null, "constructor-exact-injected-fault-identity");
            AssertPrefix(actual, target.Prefix);
            AssertCleanup(actual, 1, 1, true, 1, true, New_Player92980Stage.Disposed);
            Check(!actual.SourceConstructionCompleted && actual.SourceWritesCompleted == (target.Prefix == 3), "failed-constructor-never-published");
            AssertPublicReadsRejected(actual);
            AssertRepeatInert(actual, actual.Dispose);
            FailureSnapshots.Add(new("constructor", target.Point.ToString(), target.Index, "none", target.Prefix,
                actual.CopyCleanupSummary(), actual.CopyCleanupSummary()));
            constructorCases++;
        }
    }

    private static void TestDirectCleanupFailures()
    {
        foreach (New_Player92980Point target in CleanupBoundaries)
        {
            Member member = Member.Recovered_ConstructAtC71398();
            Recovered_Player92980View view = member.BorrowView();
            uint[] changed = [0x12345678, 0x87654321, 0xfedcba98];
            member.New_TestSetRawFields(changed[0], changed[1], changed[2]);
            Recovered_Player92980Fields before = member.CopyFields();
            var fault = new InjectedFault("direct cleanup");
            bool armed = true, caught = false;
            int thrown = 0, hooks = 0;
            member.Fault = (owner, point, index) =>
            {
                hooks++;
                Check(ReferenceEquals(owner, member) && index == 0, "direct-cleanup-same-actual-member");
                AssertStaleView(view);
                AssertPublicReadsRejected(owner);
                Check(ReadActual(owner).SequenceEqual(changed), "cleanup-preserves-actual-dwords");
                if (point == target && armed) { armed = false; thrown++; throw fault; }
            };
            try { member.Dispose(); }
            catch (InjectedFault error) when (ReferenceEquals(error, fault)) { caught = true; }
            Check(caught && !armed && thrown == 1, "direct-cleanup-exact-injected-fault-identity");
            int completed = target == New_Player92980Point.BeforeManagedRelease ? 1 : 0;
            AssertCleanup(member, 1, completed, completed == 1, 0, false, New_Player92980Stage.CleanupIncomplete);
            New_Player92980Cleanup failed = member.CopyCleanupSummary();
            Check(member.New_TestFields == before && ReadActual(member).SequenceEqual(changed), "failed-cleanup-retains-mutated-fields");
            member.Dispose();
            AssertCleanup(member, 2, completed + 1, true, 1, false, New_Player92980Stage.Disposed);
            Check(member.New_TestFields == before && ReadActual(member).SequenceEqual(changed) && thrown == 1,
                "disarmed-direct-retry-preserves-actual-fields");
            int successfulHooks = hooks;
            AssertRepeatInert(member, member.Dispose);
            Check(hooks == successfulHooks, "direct-successful-repeat-inert");
            AssertStaleView(view);
            FailureSnapshots.Add(new("cleanup", "none", -1, target.ToString(), 3, failed, member.CopyCleanupSummary()));
            cleanupCases++;
        }
    }

    private static void TestRetainedRollbackPairs()
    {
        foreach (Boundary target in ConstructorBoundaries)
        foreach (New_Player92980Point cleanupTarget in CleanupBoundaries)
        {
            var operation = new InjectedFault("operation");
            var cleanup = new InjectedFault("rollback cleanup");
            Member? actual = null;
            AggregateException? aggregate = null;
            bool cleanupArmed = true;
            int seen = 0, operationThrows = 0, cleanupThrows = 0, cleanupHooks = 0;
            try
            {
                Member.New_TestConstruct((owner, point, index) =>
                {
                    if (actual is null) actual = owner;
                    Check(ReferenceEquals(actual, owner), "all-pair-hooks-same-actual-member");
                    if (IsConstructorPoint(point))
                    {
                        VisitConstructor(owner, point, index, ref seen);
                        if (point == target.Point && index == target.Index) { operationThrows++; throw operation; }
                        return;
                    }
                    cleanupHooks++;
                    AssertPrefix(owner, target.Prefix);
                    AssertPublicReadsRejected(owner);
                    if (point == cleanupTarget && cleanupArmed) { cleanupArmed = false; cleanupThrows++; throw cleanup; }
                });
            }
            catch (AggregateException error) when (IsExpectedPair(error, operation, cleanup)) { aggregate = error; }
            Check(aggregate is not null && actual is not null && operationThrows == 1 && cleanupThrows == 1 && !cleanupArmed,
                "aggregate-operation-first-exact-cleanup-second");
            var keeper = (New_Player92980CleanupException)aggregate.InnerExceptions[1];
            Check(ReferenceEquals(keeper.RetainedOwner, actual), "retained-same-actual-member");
            AssertPrefix(actual, target.Prefix);
            Recovered_Player92980Fields writtenCopy = actual.New_TestFields;
            int completed = cleanupTarget == New_Player92980Point.BeforeManagedRelease ? 1 : 0;
            AssertCleanup(actual, 1, completed, completed == 1, 0, true, New_Player92980Stage.CleanupIncomplete);
            New_Player92980Cleanup failed = actual.CopyCleanupSummary();
            keeper.New_RetryCleanup();
            AssertCleanup(actual, 2, completed + 1, true, 1, true, New_Player92980Stage.Disposed);
            AssertPrefix(actual, target.Prefix);
            Check(actual.New_TestFields == writtenCopy && !actual.SourceConstructionCompleted && operationThrows == 1 && cleanupThrows == 1,
                "retained-disarmed-retry-preserves-written-prefix");
            int successfulHooks = cleanupHooks;
            AssertRepeatInert(actual, keeper.New_RetryCleanup);
            Check(cleanupHooks == successfulHooks && ReferenceEquals(keeper.RetainedOwner, actual), "retained-successful-repeat-inert");
            FailureSnapshots.Add(new("retained rollback", target.Point.ToString(), target.Index, cleanupTarget.ToString(),
                target.Prefix, failed, actual.CopyCleanupSummary()));
            retainedCases++;
        }
    }

    private static bool IsExpectedPair(AggregateException error, InjectedFault operation, InjectedFault cleanup) =>
        error.InnerExceptions.Count == 2 && ReferenceEquals(error.InnerExceptions[0], operation) &&
        error.InnerExceptions[1].GetType() == typeof(New_Player92980CleanupException) &&
        ReferenceEquals(error.InnerExceptions[1].InnerException, cleanup);

    private static bool IsConstructorPoint(New_Player92980Point point) =>
        point is New_Player92980Point.BeforeSourceWrite or New_Player92980Point.AfterSourceWrite or New_Player92980Point.BeforePublication;

    private static void VisitConstructor(Member owner, New_Player92980Point point, int index, ref int seen)
    {
        Check(seen < ConstructorBoundaries.Length && ConstructorBoundaries[seen].Point == point &&
            ConstructorBoundaries[seen].Index == index, "constructor-hook-order");
        Boundary boundary = ConstructorBoundaries[seen++];
        if (seen == 1) owner.New_TestSetRawFields(Poison, Poison, Poison);
        AssertPrefix(owner, boundary.Prefix);
        Check(owner.ObserveLifetime() == new New_Player92980Lifetime(New_Player92980Stage.Constructing, boundary.Prefix, 0) &&
            !owner.SourceConstructionCompleted, "construction-knownness-before-publication");
        AssertPublicReadsRejected(owner);
    }

    private static void AssertPrefix(Member owner, int prefix)
    {
        uint[] actual = ReadActual(owner);
        for (int i = 0; i < 3; i++)
            Check(actual[i] == (i < prefix ? model[i].Bits : Poison), $"prefix-actual-dword-{i * 4:00}");
        Recovered_Player92980Fields fields = owner.New_TestFields;
        Check(fields == new Recovered_Player92980Fields(prefix >= 1 ? model[0].Bits : null,
            prefix >= 2 ? model[1].Bits : null, prefix >= 3 ? model[2].Bits : null), "prefix-knownness-follows-real-writes");
        Check(owner.ObserveLifetime().CompletedSourceWrites == prefix && owner.CopyConstructionWrites().SequenceEqual(model.Take(prefix)),
            "prefix-exact-ordered-write-trace");
        for (int offset = 0; offset < 24; offset++)
        {
            byte? expected = offset < prefix * 4 ? unchecked((byte)(model[offset / 4].Bits >> ((offset % 4) * 8))) : null;
            Check(owner.New_TestObserveRelativeByte(offset) == expected, "prefix-byte-knownness-and-unknown-gap");
        }
    }

    private static void AssertCleanup(Member owner, int attempts, int invocations, bool completed, int releases,
        bool rollback, New_Player92980Stage stage)
    {
        Check(owner.ObserveLifetime().Stage == stage && owner.ObserveLifetime().CleanupAttempts == attempts, "cleanup-stage-and-attempts");
        Check(owner.CopyCleanupSummary() == new New_Player92980Cleanup(completed, invocations, 0, 0, 0, releases, rollback),
            "source-empty-cleanup-separated-from-new-lifetime");
    }

    private static void AssertRepeatInert(Member owner, Action repeat)
    {
        var lifetime = owner.ObserveLifetime();
        var cleanup = owner.CopyCleanupSummary();
        var fields = owner.New_TestFields;
        uint[] actual = ReadActual(owner);
        var writes = owner.CopyConstructionWrites();
        repeat();
        Check(owner.ObserveLifetime() == lifetime && owner.CopyCleanupSummary() == cleanup && owner.New_TestFields == fields &&
            ReadActual(owner).SequenceEqual(actual) && owner.CopyConstructionWrites().SequenceEqual(writes), "successful-release-repeat-inert");
    }

    private static void AssertStaleView(Recovered_Player92980View view)
    {
        ExpectDisposed(() => view.CopyFields(), "stale-view-rejected-at-cleanup-start");
        ExpectDisposed(() => view.ObserveRelativeByte(0), "stale-view-bytes-rejected-at-cleanup-start");
    }

    private static void AssertPublicReadsRejected(Member owner)
    {
        ExpectDisposed(() => owner.CopyFields(), "nonlive-field-copy-rejected");
        ExpectDisposed(() => owner.ObserveRelativeByte(0), "nonlive-byte-read-rejected");
        ExpectDisposed(() => owner.CopyByteObservations(), "nonlive-byte-copy-rejected");
        ExpectDisposed(() => owner.BorrowView(), "nonlive-new-view-rejected");
    }

    private static void ExpectDisposed(Action action, string label)
    {
        bool caught = false;
        try { action(); }
        catch (ObjectDisposedException error) when (error.ObjectName == nameof(Recovered_PlayerChild92980)) { caught = true; }
        Check(caught, label);
    }

    private static uint[] ReadActual(Member member) => ActualFields.Select(field => (uint)field.GetValue(member)!).ToArray();
    private static FieldInfo ActualField(string name)
    {
        FieldInfo? field = typeof(Member).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        Check(field is not null && field.IsPrivate && field.FieldType == typeof(uint), "actual-private-uint-field-shape");
        return field;
    }

    private static JsonDocument ReadEvidence(string name) => JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "testdata", name)));
    private static void Check([DoesNotReturnIf(false)] bool condition, string label)
    {
        assertions++;
        if (condition) return;
        // Hooks execute inside production rollback catches: never throw an assertion into them.
        Console.Error.WriteLine("System.Exception: FAIL: " + label);
        Environment.Exit(1);
        throw new InvalidOperationException("Unreachable after fail-fast exit");
    }
}
