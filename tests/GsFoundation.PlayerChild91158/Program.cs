using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using Member = Jianxia2.Server.GS.Actors.Recovered_PlayerChild91158<BorrowedPlayer>;

internal sealed class BorrowedPlayer : IDisposable
{
    internal int DisposeCalls;
    internal bool ThrowOnDispose;
    public void Dispose()
    {
        DisposeCalls++;
        if (ThrowOnDispose) throw new InvalidOperationException("Borrowed Player must never be disposed");
    }
}

internal static class Program
{
    private const uint DwordPoison = 0xa5a5a5a5;
    private const byte BytePoison = 0xa5;
    private static int assertions, prefixCount, constructorCases, cleanupCases, retainedCases, partialPoisonCases;
    private static readonly FieldInfo OwnerField = ActualField("ownerAt00", typeof(Recovered_OwnerObservation<BorrowedPlayer>));
    private static readonly FieldInfo DwordField = ActualField("dwordAt08", typeof(uint));
    private static readonly FieldInfo ByteField = ActualField("byteAt0c", typeof(byte));
    private static readonly Recovered_Player91158Write[] Writes =
    [
        new(0xb8b8c0, 0, 8, Recovered_Player91158ByteKind.OwnerReference, null),
        new(0xb8b8c7, 12, 1, Recovered_Player91158ByteKind.Scalar, 0),
        new(0xb8b8cf, 8, 4, Recovered_Player91158ByteKind.Scalar, 0)
    ];
    private static readonly (New_Player91158Point Point, int Index, int Prefix)[] ConstructorBoundaries =
    [
        (New_Player91158Point.BeforeSourceWrite, 0, 0),
        (New_Player91158Point.AfterSourceWrite, 0, 1),
        (New_Player91158Point.BeforeSourceWrite, 1, 1),
        (New_Player91158Point.AfterSourceWrite, 1, 2),
        (New_Player91158Point.BeforeSourceWrite, 2, 2),
        (New_Player91158Point.AfterSourceWrite, 2, 3),
        (New_Player91158Point.BeforePublication, 0, 3)
    ];
    private static readonly New_Player91158Point[] CleanupBoundaries =
    [
        New_Player91158Point.BeforeSourceCleanup,
        New_Player91158Point.AfterSourceCleanup,
        New_Player91158Point.BeforeManagedDrop
    ];

    private static int Main(string[] args)
    {
        // Only explicit assertions produce a bounded FAIL. IO, reflection, runtime,
        // and unexpected production exceptions deliberately escape unchanged.
        Check(args.Length == 1, "output-argument");
        TestStaticEvidence();
        TestPublicContract();
        TestActualConstructionPrefixes();
        TestActualReadsCopiesAndRelease();
        TestConstructorFailures();
        TestDirectCleanupFailures();
        TestRetainedRollbackPairs();
        TestAlreadyDroppedReferenceAndPartialPoison();
        Check(prefixCount == 4 && constructorCases == 7 && cleanupCases == 3 && retainedCases == 21 && partialPoisonCases == 1,
            "finite-matrix-complete");
        var result = new
        {
            schemaVersion = 1,
            status = "passed",
            assertionCount = assertions,
            knownnessPrefixes = prefixCount,
            constructorFailureBoundaries = constructorCases,
            directCleanupFailureBoundaries = cleanupCases,
            retainedRollbackPairs = retainedCases,
            matrixInjectedFailureCases = constructorCases + cleanupCases + retainedCases,
            extraPartialPoisonFailureCases = partialPoisonCases,
            totalInjectedFailureCases = constructorCases + cleanupCases + retainedCases + partialPoisonCases,
            sourceEntry = "b8b8ac",
            sourceCleanupEntry = "b8b8d8",
            playerOffset = "91158",
            representedExtent = 13,
            unknownPlacementGapBytes = 3,
            sourceWriteOffsets = new[] { 0, 12, 8 },
            nativeCleanupObjectReads = 0,
            nativeCleanupObjectWrites = 0,
            nativeCleanupCalls = 0,
            nativeOwnerAddressBytesKnown = false,
            actualScalarPoison = "a5",
            typedSameBorrowedPlayerVerified = true,
            snapshotsAndViewInvalidationVerified = true,
            rollbackIsNewPolicy = true,
            nativeSizeKnown = false,
            sourceClassNameKnown = false,
            originalCodeExecuted = false,
            originalEhInferred = false,
            fullPlayerClaimed = false
        };
        string destination = Path.GetFullPath(args[0]);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.WriteAllText(destination, JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        Console.WriteLine($"PASS: {assertions} assertions; 4 prefixes; 32 injected failure cases (7 constructor, 3 cleanup, 21 retained rollback pairs, 1 partial poison)");
        return 0;
    }

    private static void TestStaticEvidence()
    {
        using var contractDocument = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "testdata", "contract.json")));
        JsonElement contract = contractDocument.RootElement;
        Check(contract.GetProperty("sourceEntry").GetInt32() == 0xb8b8ac &&
            contract.GetProperty("sourceCleanupEntry").GetInt32() == 0xb8b8d8 &&
            contract.GetProperty("sourcePlayerOffset").GetInt32() == 0x91158, "evidence-entry-offsets");
        Check(contract.GetProperty("provedClassName").ValueKind == JsonValueKind.Null &&
            contract.GetProperty("nativeSize").ValueKind == JsonValueKind.Null &&
            contract.GetProperty("representedExtent").GetInt32() == 13 &&
            contract.GetProperty("placementDistance").GetInt32() == 16, "evidence-unknown-native-size-name");
        JsonElement range = contract.GetProperty("unknownPlacementRanges");
        Check(range.GetArrayLength() == 1 && range[0][0].GetInt32() == 13 && range[0][1].GetInt32() == 16,
            "evidence-placement-gap");
        JsonElement stores = contract.GetProperty("constructorWrites");
        Check(stores.GetArrayLength() == 3, "evidence-three-stores");
        for (int i = 0; i < Writes.Length; i++)
        {
            Check(stores[i].GetProperty("site").GetInt32() == Writes[i].Site &&
                stores[i].GetProperty("offset").GetInt32() == Writes[i].Offset &&
                stores[i].GetProperty("width").GetInt32() == Writes[i].Width, "evidence-store-order");
            Check(i == 0
                ? stores[i].GetProperty("kind").GetString() == "PlayerReference" &&
                  stores[i].GetProperty("value").GetString() == "actual second argument"
                : stores[i].GetProperty("kind").GetString() == "Scalar" && stores[i].GetProperty("value").GetInt32() == 0,
                "evidence-store-values");
        }
        foreach (string name in new[] { "constructorReads", "constructorCalls", "cleanupReads", "cleanupWrites", "cleanupCalls", "cleanupBranches" })
            Check(contract.GetProperty(name).GetArrayLength() == 0, "evidence-empty-native-effects");
        Check(contract.GetProperty("constructorParentCall").GetProperty("secondArgument").GetString() == "same Player root" &&
            contract.GetProperty("ownership").GetProperty("ownerPointerNumericBytes").GetString() == "Unknown" &&
            !contract.GetProperty("ownership").GetProperty("referencedOwnerDisposedBySource").GetBoolean(), "evidence-borrowed-same-root");
        using var spanDocument = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "testdata", "function-spans.json")));
        JsonElement spans = spanDocument.RootElement;
        Check(spans.GetArrayLength() == 2, "evidence-two-functions");
        int[] starts = [0xb8b8ac, 0xb8b8d8];
        int[] lengths = [44, 10];
        string[] hashes =
        [
            "f0e96b20ffb3f4f65f8b09c33426f285d42ccc603099f2d12fd7e26e84918779",
            "101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e"
        ];
        for (int i = 0; i < spans.GetArrayLength(); i++)
        {
            byte[] bytes = Convert.FromHexString(spans[i].GetProperty("hex").GetString()!);
            Check(spans[i].GetProperty("start").GetInt32() == starts[i] &&
                spans[i].GetProperty("endExclusive").GetInt32() == starts[i] + lengths[i] &&
                spans[i].GetProperty("bytes").GetInt32() == lengths[i] && bytes.Length == lengths[i], "evidence-exact-function-spans");
            Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() == hashes[i] &&
                spans[i].GetProperty("sha256").GetString() == hashes[i], "evidence-span-sha256");
            Check(spans[i].GetProperty("exactSymbols").GetArrayLength() == 0, "evidence-no-invented-symbol");
        }
        Check(spans[1].GetProperty("hex").GetString() == "554889e548897df8c9c3", "evidence-complete-empty-cleanup");
    }

    private static void TestPublicContract()
    {
        Type open = typeof(Recovered_PlayerChild91158<>);
        Check(open.IsSealed && open.IsGenericTypeDefinition && open.GetGenericArguments().Length == 1, "public-typed-generic-leaf");
        Check((open.GetGenericArguments()[0].GenericParameterAttributes & GenericParameterAttributes.ReferenceTypeConstraint) != 0,
            "public-reference-owner-constraint");
        Check(typeof(Member).GetConstructors().Length == 0, "public-no-default-or-uninitialized-construction");
        MethodInfo[] factories = open.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        Check(factories.Length == 1 && factories[0].Name == "Recovered_ConstructAtB8b8ac" &&
            !factories[0].IsGenericMethod && factories[0].ReturnType.IsGenericType &&
            factories[0].ReturnType.GetGenericTypeDefinition() == open, "public-exact-fixed-factory");
        ParameterInfo[] parameters = factories[0].GetParameters();
        Check(parameters.Length == 1 && parameters[0].ParameterType == open.GetGenericArguments()[0] &&
            !parameters[0].IsOptional, "public-factory-requires-typed-owner");
        Check(!open.GetMembers(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Any(member => member.Name.Contains("Ready", StringComparison.OrdinalIgnoreCase) ||
                member.Name.Contains("FullPlayer", StringComparison.OrdinalIgnoreCase)), "public-no-ready-full-player-claim");
        ArgumentNullException nullError = Expect<ArgumentNullException>(() => Member.Recovered_ConstructAtB8b8ac(null!), "new-public-null-admission");
        Check(nullError.ParamName == "player", "new-public-null-parameter");
        bool entered = false;
        Expect<ArgumentNullException>(() => Member.New_TestConstruct(null!, (_, _, _) => entered = true), "new-test-null-admission");
        Check(!entered, "new-null-rejected-before-source");
        var root = new BorrowedPlayer();
        Member member = Member.Recovered_ConstructAtB8b8ac(root);
        Check(member.SourceEntry == 0xb8b8ac && member.SourceCleanupEntry == 0xb8b8d8 &&
            member.SourcePlayerOffset == 0x91158 && member.RepresentedExtent == 13 &&
            member.NativeSize is null && member.ProvedClassName is null, "public-proved-metadata-only");
        Check(member.SourceConstructionCompleted && member.SourceWritesCompleted, "public-source-completed");
        CheckFields(member.CopyFields(), root, 3, false, 0, 0, "public-same-root");
        Expect<ArgumentOutOfRangeException>(() => member.ObserveRelativeByte(-1), "public-negative-offset");
        AssertLive(member, 3, 0, "public-live");
        member.Dispose();
        AssertReleased(member, root, 3, 1, false, 1, 0, 0, "public-dispose");
    }

    private static void TestActualConstructionPrefixes()
    {
        var root = new BorrowedPlayer();
        var events = new List<(New_Player91158Point Point, int Index)>();
        var snapshots = new List<Recovered_Player91158Fields<BorrowedPlayer>>();
        var histories = new List<Recovered_Player91158Write[]>();
        Member member = Member.New_TestConstruct(root, (actual, point, index) =>
        {
            events.Add((point, index));
            if (point == New_Player91158Point.BeforeSourceWrite && index == 0)
            {
                Poison(actual);
                CheckActualPrefix(actual, root, 0, "initial-prefix-zero");
                snapshots.Add(actual.New_TestFields);
                histories.Add(actual.CopyConstructionWrites());
                prefixCount++;
            }
            if (point == New_Player91158Point.AfterSourceWrite)
            {
                CheckActualPrefix(actual, root, index + 1, "ordered-written-prefix");
                snapshots.Add(actual.New_TestFields);
                histories.Add(actual.CopyConstructionWrites());
                prefixCount++;
            }
            if (point == New_Player91158Point.BeforePublication)
            {
                CheckActualPrefix(actual, root, 3, "before-publication");
                Check(!actual.SourceConstructionCompleted, "publication-is-last");
            }
        });
        Check(events.SequenceEqual(ConstructorBoundaries.Select(boundary => (boundary.Point, boundary.Index))), "exact-source-callback-order");
        Check(snapshots.Count == 4 && histories.Count == 4, "all-prefix-copies-present");
        for (int prefix = 0; prefix <= 3; prefix++)
        {
            CheckFields(snapshots[prefix], root, prefix, false, 0, 0, "prefix-snapshots-remain-copies");
            CheckHistory(histories[prefix], prefix, "prefix-histories-remain-copies");
        }
        AssertLive(member, 3, 0, "prefix-live");
        member.Dispose();
        CheckFields(snapshots[1], root, 1, false, 0, 0, "old-prefix-copy-survives-release");
        Check(root.DisposeCalls == 0, "prefix-borrowed-root-not-disposed");
    }

    private static void TestActualReadsCopiesAndRelease()
    {
        var root = new BorrowedPlayer { ThrowOnDispose = true };
        Member member = Member.Recovered_ConstructAtB8b8ac(root);
        Recovered_Player91158View<BorrowedPlayer> view = member.BorrowView();
        Recovered_Player91158Fields<BorrowedPlayer> fields = member.CopyFields();
        Recovered_Player91158Byte<BorrowedPlayer>[] bytes = member.CopyByteObservations();
        Recovered_Player91158Write[] history = member.CopyConstructionWrites();
        Check(bytes.Length == 13, "copy-represented-byte-count");
        for (int offset = 0; offset < 16; offset++)
            CheckByte(view.ObserveRelativeByte(offset), root, offset, 3, false, 0, 0, "live-byte-shape");
        DwordField.SetValue(member, 0x44332211u);
        ByteField.SetValue(member, (byte)0x7e);
        CheckFields(member.CopyFields(), root, 3, false, 0x44332211u, 0x7e, "actual-field-changes-are-observed");
        CheckFields(view.CopyFields(), root, 3, false, 0x44332211u, 0x7e, "borrowed-view-reads-current-fields");
        for (int offset = 8; offset < 13; offset++)
            CheckByte(member.ObserveRelativeByte(offset), root, offset, 3, false, 0x44332211u, 0x7e, "actual-scalar-bytes-little-endian");
        CheckFields(fields, root, 3, false, 0, 0, "field-copy-independent-of-mutation");
        for (int offset = 0; offset < bytes.Length; offset++)
            CheckByte(bytes[offset], root, offset, 3, false, 0, 0, "byte-copy-independent-of-mutation");
        history[0] = new(1, 1, 1, Recovered_Player91158ByteKind.Unknown, 123);
        CheckHistory(member.CopyConstructionWrites(), 3, "history-copy-cannot-mutate-owner");
        bytes[0] = default;
        CheckByte(member.CopyByteObservations()[0], root, 0, 3, false, 0x44332211u, 0x7e, "byte-copy-cannot-mutate-owner");
        ((IDisposable)member).Dispose();
        AssertReleased(member, root, 3, 1, false, 1, 0x44332211u, 0x7e, "release-preserves-poisoned-scalars");
        AssertViewInvalid(view, "old-view-invalid-after-release");
        CheckFields(fields, root, 3, false, 0, 0, "old-field-copy-survives-release");
        New_Player91158Cleanup summary = member.CopyCleanupSummary();
        member.Dispose();
        member.New_ReleaseManagedOwnerReference();
        Check(member.CopyCleanupSummary() == summary && member.ObserveLifetime().CleanupAttempts == 1, "release-idempotence");
        Check(root.DisposeCalls == 0, "release-never-disposes-throwing-root");
    }

    private static void TestConstructorFailures()
    {
        foreach (var boundary in ConstructorBoundaries)
        {
            var root = new BorrowedPlayer();
            var injected = new InvalidOperationException("constructor injection");
            Member? captured = null;
            Recovered_Player91158Fields<BorrowedPlayer> before = default;
            Recovered_Player91158Write[]? history = null;
            var cleanupEvents = new List<New_Player91158Point>();
            Exception observed = Expect<InvalidOperationException>(() => Member.New_TestConstruct(root, (actual, point, index) =>
            {
                captured = actual;
                if (point == New_Player91158Point.BeforeSourceWrite && index == 0) Poison(actual);
                if (CleanupBoundaries.Contains(point))
                {
                    cleanupEvents.Add(point);
                    AssertNativeEmpty(actual.CopyCleanupSummary(), "rollback-native-empty");
                    Check(actual.ObserveLifetime().Stage == New_Player91158Stage.CleanupIncomplete, "rollback-invalidates-before-native-cleanup");
                }
                if (point == boundary.Point && index == boundary.Index)
                {
                    CheckActualPrefix(actual, root, boundary.Prefix, "constructor-fault-prefix");
                    before = actual.New_TestFields;
                    history = actual.CopyConstructionWrites();
                    throw injected;
                }
            }), "constructor-injected-exception");
            Check(ReferenceEquals(observed, injected) && captured is not null, "constructor-original-exception-identity");
            Member failed = captured!;
            Check(cleanupEvents.SequenceEqual(CleanupBoundaries), "constructor-new-rollback-order");
            AssertReleased(failed, root, boundary.Prefix, 1, true, boundary.Prefix > 0 ? 1 : 0,
                boundary.Prefix >= 3 ? 0 : DwordPoison, boundary.Prefix >= 2 ? (byte)0 : BytePoison, "constructor-new-rollback-released");
            Check(!failed.SourceConstructionCompleted && failed.SourceWritesCompleted == (boundary.Prefix == 3), "constructor-failure-never-published");
            CheckFields(before, root, boundary.Prefix, false, 0, 0, "constructor-prefailure-copy-survives");
            CheckHistory(history!, boundary.Prefix, "constructor-prefailure-history-survives");
            New_Player91158Cleanup summary = failed.CopyCleanupSummary();
            failed.Dispose();
            Check(failed.CopyCleanupSummary() == summary && failed.ObserveLifetime().CleanupAttempts == 1, "constructor-rollback-idempotent");
            constructorCases++;
        }
    }

    private static void TestDirectCleanupFailures()
    {
        foreach (New_Player91158Point boundary in CleanupBoundaries)
        {
            var root = new BorrowedPlayer();
            Member member = Member.Recovered_ConstructAtB8b8ac(root);
            Recovered_Player91158View<BorrowedPlayer> view = member.BorrowView();
            Recovered_Player91158Fields<BorrowedPlayer> fields = member.CopyFields();
            var injected = new InvalidOperationException("cleanup injection");
            var events = new List<New_Player91158Point>();
            member.Fault = (actual, point, index) =>
            {
                Check(ReferenceEquals(actual, member) && index == 0, "direct-cleanup-same-member");
                events.Add(point);
                AssertNativeEmpty(actual.CopyCleanupSummary(), "direct-native-empty");
                AssertViewInvalid(view, "direct-view-invalid-at-first-cleanup-boundary");
                if (point == boundary) throw injected;
            };
            Exception observed = Expect<InvalidOperationException>(member.Dispose, "direct-cleanup-injected-exception");
            Check(ReferenceEquals(observed, injected), "direct-cleanup-exception-identity");
            Check(events.SequenceEqual(CleanupBoundaries.Take(Array.IndexOf(CleanupBoundaries, boundary) + 1)), "direct-cleanup-boundary-order");
            AssertIncomplete(member, root, 3, 1, false, boundary, "direct-cleanup-retains-reference");
            CheckFields(fields, root, 3, false, 0, 0, "direct-cleanup-old-copy-stable");
            member.Fault = null;
            member.New_ReleaseManagedOwnerReference();
            AssertReleased(member, root, 3, 2, false, 1, 0, 0, "direct-cleanup-retry");
            AssertViewInvalid(view, "direct-cleanup-old-view-remains-invalid");
            member.Dispose();
            Check(member.ObserveLifetime().CleanupAttempts == 2, "direct-cleanup-retry-idempotent");
            cleanupCases++;
        }
    }

    private static void TestRetainedRollbackPairs()
    {
        foreach (var constructor in ConstructorBoundaries)
        foreach (New_Player91158Point cleanup in CleanupBoundaries)
        {
            var root = new BorrowedPlayer();
            var operationError = new InvalidOperationException("operation injection");
            var cleanupError = new InvalidOperationException("rollback injection");
            Member? captured = null;
            Recovered_Player91158Fields<BorrowedPlayer> fields = default;
            Recovered_Player91158Write[]? history = null;
            var cleanupEvents = new List<New_Player91158Point>();
            AggregateException aggregate = Expect<AggregateException>(() => Member.New_TestConstruct(root, (actual, point, index) =>
            {
                captured = actual;
                if (point == New_Player91158Point.BeforeSourceWrite && index == 0) Poison(actual);
                if (point == constructor.Point && index == constructor.Index)
                {
                    CheckActualPrefix(actual, root, constructor.Prefix, "retained-constructor-prefix");
                    fields = actual.New_TestFields;
                    history = actual.CopyConstructionWrites();
                    throw operationError;
                }
                if (CleanupBoundaries.Contains(point))
                {
                    cleanupEvents.Add(point);
                    AssertNativeEmpty(actual.CopyCleanupSummary(), "retained-native-cleanup-empty");
                    if (point == cleanup) throw cleanupError;
                }
            }), "retained-aggregate");
            Check(aggregate.InnerExceptions.Count == 2 && ReferenceEquals(aggregate.InnerExceptions[0], operationError),
                "retained-operation-first-original-identity");
            Check(aggregate.InnerExceptions[1] is New_Player91158CleanupException<BorrowedPlayer>, "retained-typed-cleanup-exception");
            var retained = (New_Player91158CleanupException<BorrowedPlayer>)aggregate.InnerExceptions[1];
            Check(captured is not null && ReferenceEquals(retained.RetainedOwner, captured) &&
                ReferenceEquals(retained.InnerException, cleanupError), "retained-same-actual-child-and-cleanup-identity");
            Member member = retained.RetainedOwner;
            Check(cleanupEvents.SequenceEqual(CleanupBoundaries.Take(Array.IndexOf(CleanupBoundaries, cleanup) + 1)), "retained-cleanup-prefix-order");
            AssertIncomplete(member, root, constructor.Prefix, 1, true, cleanup, "retained-incomplete");
            Check(!member.SourceConstructionCompleted && member.SourceWritesCompleted == (constructor.Prefix == 3), "retained-never-published");
            CheckFields(fields, root, constructor.Prefix, false, 0, 0, "retained-prefix-copy");
            CheckHistory(history!, constructor.Prefix, "retained-history-copy");
            CheckActualScalars(member, constructor.Prefix >= 3 ? 0 : DwordPoison,
                constructor.Prefix >= 2 ? (byte)0 : BytePoison, "retained-partial-scalars-untouched");
            Exception retryError = Expect<InvalidOperationException>(retained.New_RetryCleanup, "retained-failed-retry");
            Check(ReferenceEquals(retryError, cleanupError), "retained-failed-retry-exception-identity");
            AssertIncomplete(member, root, constructor.Prefix, 2, true, cleanup, "retained-failed-retry-state");
            member.Fault = null;
            retained.New_RetryCleanup();
            AssertReleased(member, root, constructor.Prefix, 3, true, constructor.Prefix > 0 ? 1 : 0,
                constructor.Prefix >= 3 ? 0 : DwordPoison, constructor.Prefix >= 2 ? (byte)0 : BytePoison,
                "retained-successful-retry");
            CheckFields(fields, root, constructor.Prefix, false, 0, 0, "retained-copy-survives-successful-retry");
            New_Player91158Cleanup summary = member.CopyCleanupSummary();
            retained.New_RetryCleanup();
            member.Dispose();
            Check(member.ObserveLifetime().CleanupAttempts == 3 && member.CopyCleanupSummary() == summary, "retained-retry-idempotence");
            retainedCases++;
        }
    }

    private static void TestAlreadyDroppedReferenceAndPartialPoison()
    {
        var root = new BorrowedPlayer();
        Member member = Member.Recovered_ConstructAtB8b8ac(root);
        OwnerField.SetValue(member, default(Recovered_OwnerObservation<BorrowedPlayer>));
        DwordField.SetValue(member, DwordPoison);
        ByteField.SetValue(member, BytePoison);
        Check(!member.ObserveLifetime().HoldsOwnerReference && !member.CopyFields().OwnerAt00.IsKnown,
            "test-only-explicit-owner-field-default");
        member.Dispose();
        AssertReleased(member, root, 3, 1, false, 0, DwordPoison, BytePoison, "no-owner-native-empty-and-managed-presence-accounted");

        var operationError = new InvalidOperationException("partial poisoned operation");
        Member? partial = null;
        Expect<InvalidOperationException>(() => Member.New_TestConstruct(root, (actual, point, index) =>
        {
            partial = actual;
            if (point == New_Player91158Point.BeforeSourceWrite && index == 0) Poison(actual);
            if (point == New_Player91158Point.AfterSourceWrite && index == 0)
            {
                DwordField.SetValue(actual, 0xdeadbeefu);
                ByteField.SetValue(actual, (byte)0x6c);
                throw operationError;
            }
        }), "partial-poison-does-not-invent-native-guard");
        Check(partial is not null, "partial-poison-member-captured");
        AssertReleased(partial!, root, 1, 1, true, 1, 0xdeadbeefu, 0x6c, "partial-poison-not-auto-cleared");
        Check(partial!.New_TestFields.DwordAt08 is null && partial.New_TestFields.ByteAt0c is null,
            "partial-poison-unwritten-fields-remain-unknown");
        partialPoisonCases++;
    }

    private static void CheckActualPrefix(Member member, BorrowedPlayer root, int prefix, string group)
    {
        New_Player91158Lifetime lifetime = member.ObserveLifetime();
        Check(lifetime.Stage == New_Player91158Stage.Constructing && lifetime.CompletedSourceWrites == prefix &&
            lifetime.HoldsOwnerReference == (prefix > 0) && lifetime.CleanupAttempts == 0, group + "/lifetime");
        Check(!member.SourceConstructionCompleted && member.SourceWritesCompleted == (prefix == 3), group + "/publication");
        CheckActualOwner(member, root, prefix > 0, group + "/actual-owner");
        CheckActualScalars(member, prefix >= 3 ? 0 : DwordPoison, prefix >= 2 ? (byte)0 : BytePoison, group + "/actual-scalars");
        CheckFields(member.New_TestFields, root, prefix, false, 0, 0, group + "/known-fields");
        for (int offset = 0; offset < 16; offset++)
            CheckByte(member.New_TestObserveRelativeByte(offset), root, offset, prefix, false, 0, 0, group + "/known-byte");
        CheckHistory(member.CopyConstructionWrites(), prefix, group + "/history");
        AssertUnavailable(member, group + "/not-yet-live");
    }

    private static void AssertIncomplete(Member member, BorrowedPlayer root, int prefix, int attempts, bool rollback,
        New_Player91158Point boundary, string group)
    {
        New_Player91158Lifetime lifetime = member.ObserveLifetime();
        Check(lifetime.Stage == New_Player91158Stage.CleanupIncomplete && lifetime.CompletedSourceWrites == prefix &&
            lifetime.CleanupAttempts == attempts && lifetime.HoldsOwnerReference == (prefix > 0), group + "/lifetime");
        CheckActualOwner(member, root, prefix > 0, group + "/actual-owner-retained");
        New_Player91158Cleanup summary = member.CopyCleanupSummary();
        AssertNativeEmpty(summary, group + "/native-empty");
        Check(summary.SourceEmptyPathCompleted == (boundary != New_Player91158Point.BeforeSourceCleanup) &&
            summary.NewReferencePresenceReads == 0 && summary.NewReferenceAssignments == 0 &&
            summary.NewDroppedOwnerReferences == 0 && summary.NewConstructionRollback == rollback, group + "/latest-attempt-summary");
        CheckHistory(member.CopyConstructionWrites(), prefix, group + "/history");
        AssertUnavailable(member, group + "/unavailable");
        Check(root.DisposeCalls == 0, group + "/borrowed-root");
    }

    private static void AssertReleased(Member member, BorrowedPlayer root, int prefix, int attempts, bool rollback,
        int drops, uint actualDword, byte actualByte, string group)
    {
        New_Player91158Lifetime lifetime = member.ObserveLifetime();
        Check(lifetime.Stage == New_Player91158Stage.Disposed && !lifetime.HoldsOwnerReference &&
            lifetime.CompletedSourceWrites == prefix && lifetime.CleanupAttempts == attempts, group + "/lifetime");
        CheckActualOwner(member, root, false, group + "/actual-owner-default");
        CheckActualScalars(member, actualDword, actualByte, group + "/scalars-untouched");
        CheckFields(member.New_TestFields, root, prefix, true, actualDword, actualByte, group + "/internal-knownness");
        for (int offset = 0; offset < 16; offset++)
            CheckByte(member.New_TestObserveRelativeByte(offset), root, offset, prefix, true, actualDword, actualByte, group + "/internal-byte-knownness");
        New_Player91158Cleanup summary = member.CopyCleanupSummary();
        AssertNativeEmpty(summary, group + "/native-empty");
        Check(summary.SourceEmptyPathCompleted && summary.NewReferencePresenceReads == 1 &&
            summary.NewReferenceAssignments == 1 && summary.NewDroppedOwnerReferences == drops &&
            summary.NewConstructionRollback == rollback, group + "/separate-new-reference-accounting");
        CheckHistory(member.CopyConstructionWrites(), prefix, group + "/history");
        AssertUnavailable(member, group + "/unavailable");
        Check(root.DisposeCalls == 0, group + "/borrowed-root-never-disposed");
    }

    private static void AssertLive(Member member, int prefix, int attempts, string group)
    {
        New_Player91158Lifetime lifetime = member.ObserveLifetime();
        Check(lifetime.Stage == New_Player91158Stage.Live && lifetime.HoldsOwnerReference &&
            lifetime.CompletedSourceWrites == prefix && lifetime.CleanupAttempts == attempts, group);
    }

    private static void AssertNativeEmpty(New_Player91158Cleanup summary, string group) =>
        Check(summary.SourceObjectReads == 0 && summary.SourceObjectWrites == 0 && summary.SourceCalls == 0, group);

    private static void AssertUnavailable(Member member, string group)
    {
        Expect<ObjectDisposedException>(() => member.CopyFields(), group + "/fields");
        Expect<ObjectDisposedException>(() => member.CopyByteObservations(), group + "/byte-copy");
        Expect<ObjectDisposedException>(() => member.ObserveRelativeByte(0), group + "/byte-observation");
        Expect<ObjectDisposedException>(() => member.BorrowView(), group + "/view");
    }

    private static void AssertViewInvalid(Recovered_Player91158View<BorrowedPlayer> view, string group)
    {
        Expect<ObjectDisposedException>(() => view.CopyFields(), group + "/fields");
        Expect<ObjectDisposedException>(() => view.ObserveRelativeByte(0), group + "/byte");
    }

    private static void CheckFields(Recovered_Player91158Fields<BorrowedPlayer> fields, BorrowedPlayer root,
        int prefix, bool released, uint dword, byte oneByte, string group)
    {
        Check(fields.OwnerAt00.IsKnown == (prefix >= 1 && !released) &&
            ReferenceEquals(fields.OwnerAt00.Value, prefix >= 1 && !released ? root : null), group + "/owner");
        Check(fields.DwordAt08 == (prefix >= 3 ? dword : (uint?)null) &&
            fields.ByteAt0c == (prefix >= 2 ? oneByte : (byte?)null), group + "/scalars");
    }

    private static void CheckByte(Recovered_Player91158Byte<BorrowedPlayer> value, BorrowedPlayer root,
        int offset, int prefix, bool released, uint dword, byte oneByte, string group)
    {
        bool ownerKnown = offset < 8 && prefix >= 1;
        bool scalarKnown = offset is >= 8 and < 12 && prefix >= 3 || offset == 12 && prefix >= 2;
        if (ownerKnown)
            Check(value.Kind == Recovered_Player91158ByteKind.OwnerReference && value.Value is null &&
                value.OwnerByteIndex == offset && value.Owner.IsKnown == !released &&
                ReferenceEquals(value.Owner.Value, released ? null : root), group + "/typed-reference-never-address-byte");
        else if (scalarKnown)
        {
            byte expected = offset == 12 ? oneByte : unchecked((byte)(dword >> (8 * (offset - 8))));
            Check(value.Kind == Recovered_Player91158ByteKind.Scalar && value.Value == expected &&
                !value.Owner.IsKnown && value.Owner.Value is null && value.OwnerByteIndex is null, group + "/scalar");
        }
        else
            Check(value == default && value.Kind == Recovered_Player91158ByteKind.Unknown && value.Value is null,
                group + "/unknown");
    }

    private static void CheckHistory(Recovered_Player91158Write[] history, int prefix, string group) =>
        Check(history.Length == prefix && history.SequenceEqual(Writes.Take(prefix)), group);

    private static void CheckActualOwner(Member member, BorrowedPlayer root, bool held, string group)
    {
        var actual = (Recovered_OwnerObservation<BorrowedPlayer>)OwnerField.GetValue(member)!;
        Check(actual.IsKnown == held && ReferenceEquals(actual.Value, held ? root : null), group);
    }

    private static void CheckActualScalars(Member member, uint dword, byte oneByte, string group) =>
        Check((uint)DwordField.GetValue(member)! == dword && (byte)ByteField.GetValue(member)! == oneByte, group);

    private static void Poison(Member member)
    {
        DwordField.SetValue(member, DwordPoison);
        ByteField.SetValue(member, BytePoison);
        CheckActualScalars(member, DwordPoison, BytePoison, "test-only-actual-a5-poison-before-first-write");
    }

    private static FieldInfo ActualField(string name, Type type)
    {
        FieldInfo? field = typeof(Member).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        Check(field is not null && field.FieldType == type && !field.IsStatic, "actual-field-shape/" + name);
        return field!;
    }

    private static T Expect<T>(Action action, string group) where T : Exception
    {
        try { action(); }
        catch (T exception)
        {
            assertions++;
            return exception;
        }
        Fail(group + "/expected-" + typeof(T).Name);
        return null!;
    }

    private static void Check(bool condition, string group)
    {
        assertions++;
        if (!condition) Fail(group);
    }

    [DoesNotReturn]
    private static void Fail(string group)
    {
        // Exiting here prevents a callback assertion from being caught as a
        // constructor operation and then continuing into another injected fault.
        Console.Error.WriteLine("System.Exception: FAIL: " + group);
        Environment.Exit(1);
        throw new InvalidOperationException("Unreachable after explicit test failure");
    }
}
