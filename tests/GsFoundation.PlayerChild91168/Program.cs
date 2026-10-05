using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.GS;
using Jianxia2.Server.GS.Actors;
using Member = Jianxia2.Server.GS.Actors.Recovered_PlayerChild91168<BorrowedPlayer>;

internal sealed class BorrowedPlayer : IDisposable
{
    internal int DisposeCalls;
    public void Dispose()
    {
        DisposeCalls++;
        throw new InvalidOperationException("Borrowed Player must never be disposed");
    }
}

internal sealed class InjectedFault(string message) : Exception(message) { }

internal static class Program
{
    private const byte Poison = 0xa5;
    private const uint PublishedHash = 0x80e65837;
    private const uint WarmValue = 0x80000001;
    private const string RawPathHex = "5c7363726970745c6d6572696469616e5c6d6572696469616e5f6578705f65786368675f7a68656e71692e6c7561";
    private static int assertions, prefixSnapshots, constructorCases, cleanupCases, retainedCases, currentReadCases;
    private static readonly List<BoundarySnapshot> TraceSnapshots = [];
    private static readonly List<FailureSnapshot> FailureSnapshots = [];
    private static readonly FieldInfo OwnerField = ActualField(typeof(Member), "ownerAt00", typeof(Recovered_OwnerObservation<BorrowedPlayer>));
    private static readonly FieldInfo ByteField = ActualField(typeof(Member), "byteAt08", typeof(byte));
    private static readonly FieldInfo GlobalsField = ActualField(typeof(Member), "globals", typeof(New_KMeridianScriptIdGlobals));
    private static readonly FieldInfo GlobalValueField = ActualField(typeof(New_KMeridianScriptIdGlobals), "currentValue", typeof(uint));
    private static readonly New_Player91168Point[] CleanupBoundaries =
    [
        New_Player91168Point.BeforeSourceCleanup,
        New_Player91168Point.AfterSourceCleanup,
        New_Player91168Point.BeforeManagedOwnerDrop,
        New_Player91168Point.AfterManagedOwnerDrop,
        New_Player91168Point.BeforeManagedGlobalsDrop
    ];

    private readonly record struct Boundary(New_Player91168Point Point, int Index, int Prefix);
    private sealed record BoundarySnapshot(string Mode, string Point, int Index, int CompletedSourceSteps,
        int CompletedInstanceWrites, bool OwnerKnown, bool SameBorrowedRoot, byte RawByte, byte? KnownByte,
        bool SameGlobals, uint GlobalBits, int GlobalSigned, bool Published, string Stage,
        Recovered_Player91168Action[] Trace);
    private sealed record FailureSnapshot(string Mode, string ConstructorPoint, int ConstructorIndex,
        string CleanupPoint, int Prefix, bool HeldOwnerBeforeRetry, bool HeldGlobalsBeforeRetry,
        uint GlobalBitsBeforeRetry, uint GlobalBitsAfterRetry, New_Player91168Cleanup BeforeRetry,
        New_Player91168Cleanup AfterRetry);

    private static int Main(string[] args)
    {
        // Assertion failures terminate immediately, including inside source hooks. Unexpected
        // IO, reflection, runtime and production exceptions are never relabeled as expected faults.
        Check(args.Length == 1, "output-argument");
        TestStaticEvidence();
        TestPublicContractAndGlobals();
        TestActualConstructionPrefixes();
        TestSharedInstancesAndExternalReset();
        TestCapturedCurrentReadOrder();
        TestActualReadsCopiesAndRelease();
        TestConstructorFailures();
        TestDirectCleanupFailures();
        TestRetainedRollbackPairs();
        Check(prefixSnapshots == 22 && constructorCases == 22 && cleanupCases == 10 && retainedCases == 110 &&
            currentReadCases == 2, "finite-matrix-complete");
        var result = new
        {
            schemaVersion = 1,
            status = "passed",
            assertionCount = assertions,
            constructorHookSnapshots = prefixSnapshots,
            coldConstructorHooks = 13,
            warmConstructorHooks = 9,
            constructorFailureBoundaries = constructorCases,
            directCleanupFailureBoundaries = cleanupCases,
            retainedRollbackPairs = retainedCases,
            totalInjectedFailureCases = constructorCases + cleanupCases + retainedCases,
            capturedCurrentReadCases = currentReadCases,
            sourceEntry = "b9789c",
            sourceInitializeEntry = "b97988",
            sourceCleanupEntry = "b978c6",
            sourceCleanupHelper = "b979c2",
            playerOffset = "91168",
            representedExtent = 9,
            unknownPlacementBytes = 6159,
            sourceObjectWrites = 2,
            coldSourceSteps = 6,
            warmSourceSteps = 4,
            rawPathHex = RawPathHex,
            publishedHashBits = PublishedHash,
            publishedHashSigned = unchecked((int)PublishedHash),
            staticEvidenceNegativeCases = 484,
            typedSameBorrowedRootVerified = true,
            actualBytePrepoison = "a5",
            sameActualGlobalsVerified = true,
            sharedSequenceHashCalls = new[] { 1, 0, 1 },
            nativeCleanupObjectReads = 0,
            nativeCleanupObjectWrites = 0,
            nativeCleanupGlobalReads = 0,
            nativeCleanupGlobalWrites = 0,
            nativeCleanupHelperCallsPerCompletedAttempt = 1,
            rollbackIsNewPolicy = true,
            cleanupPreservesPriorGlobalStore = true,
            nativeSizeKnown = false,
            nativeClassNameKnown = false,
            originalCodeExecuted = false,
            originalEhInferred = false,
            fullPlayerClaimed = false,
            traceSnapshots = TraceSnapshots,
            failureSnapshots = FailureSnapshots
        };
        string destination = Path.GetFullPath(args[0]);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.WriteAllText(destination, JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        Console.WriteLine($"PASS: {assertions} assertions; {prefixSnapshots} constructor hook snapshots; {constructorCases + cleanupCases + retainedCases} injected failure cases ({constructorCases} constructor, {cleanupCases} cleanup, {retainedCases} retained rollback pairs); {currentReadCases} captured-read cases");
        return 0;
    }

    private static void TestStaticEvidence()
    {
        using var contractDocument = ReadEvidence("contract.json");
        JsonElement contract = contractDocument.RootElement;
        Check(contract.GetProperty("sourceEntry").GetInt32() == 0xb9789c &&
            contract.GetProperty("sourceInitializeEntry").GetInt32() == 0xb97988 &&
            contract.GetProperty("sourceCleanupEntry").GetInt32() == 0xb978c6 &&
            contract.GetProperty("sourceCleanupHelper").GetInt32() == 0xb979c2 &&
            contract.GetProperty("sourcePlayerOffset").GetInt32() == 0x91168, "evidence-source-identities");
        Check(contract.GetProperty("nativeSize").ValueKind == JsonValueKind.Null &&
            contract.GetProperty("provedClassName").ValueKind == JsonValueKind.Null &&
            contract.GetProperty("representedExtent").GetInt32() == 9 &&
            contract.GetProperty("placementDistance").GetInt32() == 6168, "evidence-unknown-name-size");
        JsonElement gap = contract.GetProperty("unknownPlacementRanges");
        Check(gap.GetArrayLength() == 1 && gap[0][0].GetInt32() == 9 && gap[0][1].GetInt32() == 6168,
            "evidence-unknown-gap");
        JsonElement writes = contract.GetProperty("constructorObjectWrites");
        Check(writes.GetArrayLength() == 2 && writes[0].GetProperty("site").GetInt32() == 0xb978b4 &&
            writes[0].GetProperty("offset").GetInt32() == 0 && writes[0].GetProperty("width").GetInt32() == 8 &&
            writes[0].GetProperty("kind").GetString() == "PlayerReference" &&
            writes[0].GetProperty("value").GetString() == "actual second argument" &&
            writes[1].GetProperty("site").GetInt32() == 0xb97998 && writes[1].GetProperty("offset").GetInt32() == 8 &&
            writes[1].GetProperty("width").GetInt32() == 1 && writes[1].GetProperty("value").GetInt32() == 0,
            "evidence-two-ordered-instance-writes");
        foreach (string name in new[] { "constructorObjectReads", "sourceCleanupObjectReads", "sourceCleanupObjectWrites" })
            Check(contract.GetProperty(name).GetArrayLength() == 0, "evidence-empty-object-effects");
        JsonElement cleanupCalls = contract.GetProperty("sourceCleanupCalls");
        Check(cleanupCalls.GetArrayLength() == 1 && cleanupCalls[0].GetProperty("site").GetInt32() == 0xb978d9 &&
            cleanupCalls[0].GetProperty("target").GetInt32() == 0xb979c2, "evidence-complete-cleanup-helper-call");
        JsonElement global = contract.GetProperty("globalState");
        JsonElement binding = global.GetProperty("binding");
        Check(binding.GetProperty("symbol").GetString() == "_ZN9KMeridian18ms_nExpChgScriptIdE" &&
            binding.GetProperty("address").GetInt32() == 0x3ab1d60 && binding.GetProperty("size").GetInt32() == 4 &&
            global.GetProperty("readSite").GetInt32() == 0xb979a3 && global.GetProperty("branchSite").GetInt32() == 0xb979a7 &&
            global.GetProperty("coldStoreSite").GetInt32() == 0xb979be &&
            !global.GetProperty("startupWritesClosed").GetBoolean() &&
            !global.GetProperty("independentInitializedFlag").GetBoolean() &&
            !global.GetProperty("cleanupResetsGlobal").GetBoolean(), "evidence-current-global-no-once-or-reset");
        JsonElement path = contract.GetProperty("path");
        byte[] terminated = Convert.FromHexString(RawPathHex + "00");
        Check(path.GetProperty("hex").GetString() == RawPathHex + "00" &&
            path.GetProperty("bytesIncludingTerminator").GetInt32() == 47 &&
            path.GetProperty("rawBytesExcludeTerminator").GetInt32() == 46 &&
            path.GetProperty("resultUnsigned").GetUInt32() == PublishedHash &&
            path.GetProperty("resultSigned").GetInt32() == -2132387785 &&
            path.GetProperty("sha256").GetString() == "196d4113eeab51c27ec3bf2d582b1ea5b9360ce3241b784e4f41bc289fc0d636" &&
            Convert.ToHexString(SHA256.HashData(terminated)).ToLowerInvariant() == path.GetProperty("sha256").GetString(),
            "evidence-literal-raw-path-and-published-hash");
        using var spansDocument = ReadEvidence("function-spans.json");
        JsonElement spans = spansDocument.RootElement;
        int[] starts = [0xb9789c, 0xb978c6, 0xb97988, 0xb979c2, 0xf5680b];
        int[] lengths = [41, 26, 58, 10, 172];
        string[] hashes =
        [
            "fba80dd05c21c7b69c508de2ac4a30ffcb2ccd750961d867810859bb6280c4b1",
            "e7bf0a0b24a703bae24a3a3fcdfe38bb08705a9f78b0e812fb1a17e8ccd29416",
            "1631f4d49c730b53d8c75eec50437df3de88f272ece13bc390c3cd96c8ca6e3a",
            "101b438b70c7389090b67c13030bc857d51ed21d89b263c20d1d48d5b931287e",
            "83133aebd124986af9543a6f5900bd562ccb7e6072056c2ea3bf1f5036b3d8bf"
        ];
        Check(spans.GetArrayLength() == 5, "evidence-four-member-plus-one-hash-fdes");
        for (int i = 0; i < starts.Length; i++)
        {
            byte[] bytes = Convert.FromHexString(spans[i].GetProperty("hex").GetString()!);
            Check(spans[i].GetProperty("start").GetInt32() == starts[i] &&
                spans[i].GetProperty("endExclusive").GetInt32() == starts[i] + lengths[i] &&
                spans[i].GetProperty("bytes").GetInt32() == lengths[i] && bytes.Length == lengths[i], "evidence-exact-fde-span");
            Check(spans[i].GetProperty("sha256").GetString() == hashes[i] &&
                Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() == hashes[i], "evidence-fde-sha256");
            Check(spans[i].GetProperty("exactSymbols").GetArrayLength() == 0 &&
                spans[i].GetProperty("containingSymbols").GetArrayLength() == 0, "evidence-no-invented-class-symbol");
        }
        Check(spans[3].GetProperty("hex").GetString() == "554889e548897df8c9c3", "evidence-complete-empty-helper");
        using var verificationDocument = ReadEvidence("verification-summary.json");
        JsonElement verification = verificationDocument.RootElement;
        Check(verification.GetProperty("status").GetString() == "PASS" &&
            verification.GetProperty("memberFdes").GetInt32() == 4 && verification.GetProperty("memberBytes").GetInt32() == 135 &&
            verification.GetProperty("reusedHashBytes").GetInt32() == 172 &&
            verification.GetProperty("negativeTests").GetInt32() == 484, "evidence-prior-static-verification");
        // This reads frozen evidence only. No ELF, native code, script, archive or world database is opened.
    }

    private static void TestPublicContractAndGlobals()
    {
        Type open = typeof(Recovered_PlayerChild91168<>);
        Check(open.IsSealed && open.IsGenericTypeDefinition && open.GetGenericArguments().Length == 1 &&
            (open.GetGenericArguments()[0].GenericParameterAttributes & GenericParameterAttributes.ReferenceTypeConstraint) != 0,
            "public-typed-borrowed-owner");
        Check(typeof(Member).GetConstructors().Length == 0, "public-no-uninitialized-member-constructor");
        MethodInfo factory = open.GetMethod("Recovered_ConstructAtB9789c", BindingFlags.Public | BindingFlags.Static)!;
        Check(factory is not null, "public-exact-source-factory");
        ParameterInfo[] parameters = factory!.GetParameters();
        Check(parameters.Length == 2 && parameters[0].ParameterType == open.GetGenericArguments()[0] &&
            parameters[1].ParameterType == typeof(New_KMeridianScriptIdGlobals) && parameters.All(p => !p.IsOptional),
            "public-factory-requires-actual-root-and-globals");
        Check(!typeof(IDisposable).IsAssignableFrom(typeof(New_KMeridianScriptIdGlobals)), "shared-globals-not-disposable-owned-resource");
        FieldInfo[] globalFields = typeof(New_KMeridianScriptIdGlobals).GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
        Check(globalFields.All(field => !field.IsStatic), "shared-globals-no-process-static-cell");
        Check(typeof(Member).GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)
            .All(field => !field.FieldType.IsArray && field.FieldType != typeof(Memory<byte>) && field.FieldType != typeof(ReadOnlyMemory<byte>)),
            "member-no-gap-backing-array");
        byte[] sourcePath = Member.CopySourcePathBytes();
        Check(sourcePath.SequenceEqual(Convert.FromHexString(RawPathHex)) && sourcePath.Length == 46,
            "public-literal-raw-path");
        Check(Recovered_KapkArchive.FilenameHash(sourcePath) == PublishedHash, "accepted-pak-real-raw-path-hash");
        sourcePath[0] = 0;
        Check(Member.CopySourcePathBytes().SequenceEqual(Convert.FromHexString(RawPathHex)), "public-path-copy-not-production-storage");
        var load = New_KMeridianScriptIdGlobals.New_FromLoadImageZero();
        var observedZero = New_KMeridianScriptIdGlobals.New_FromObservedCurrentValue(0);
        CheckGlobal(load, 0, New_KMeridianScriptIdOrigin.LoadImageZero, "load-image-zero-factory");
        CheckGlobal(observedZero, 0, New_KMeridianScriptIdOrigin.ObservedCurrentValue, "observed-zero-factory");
        Check(!ReferenceEquals(load, observedZero) && load.Origin != observedZero.Origin, "zero-factories-distinct-origin");
        foreach (uint value in new[] { 0u, 1u, 0x80000000u, PublishedHash, uint.MaxValue })
        {
            var globals = New_KMeridianScriptIdGlobals.New_FromObservedCurrentValue(value);
            CheckGlobal(globals, value, New_KMeridianScriptIdOrigin.ObservedCurrentValue, "observed-current-factory-exact-32-bits");
            var root = new BorrowedPlayer();
            Member member = Member.Recovered_ConstructAtB9789c(root, globals);
            CheckMetadata(member);
            int steps = value == 0 ? 6 : 4;
            CheckHistory(member.CopyConstructionTrace(), steps, value, "public-cold-warm-highbit-trace");
            CheckGlobal(globals, value == 0 ? PublishedHash : value, globals.Origin, "public-cold-warm-highbit-result");
            CheckActualOwner(member, root, true, "public-actual-root-identity");
            CheckActualGlobals(member, globals, true, "public-actual-globals-identity");
            CheckActualByte(member, 0, "public-actual-byte-zero");
            Check(member.SourceConstructionCompleted && member.InstanceWritesCompleted, "public-publication-after-source");
            ExpectExact<ArgumentOutOfRangeException>(() => member.ObserveRelativeByte(-1), "public-negative-offset");
            member.Dispose();
            AssertReleased(member, root, globals, steps, 1, false, 1, 2, 0, value == 0 ? PublishedHash : value,
                "public-cleanup");
        }
        var nullRoot = ExpectExact<ArgumentNullException>(() => Member.Recovered_ConstructAtB9789c(null!, load), "public-null-player");
        var nullGlobals = ExpectExact<ArgumentNullException>(() => Member.Recovered_ConstructAtB9789c(new BorrowedPlayer(), null!), "public-null-globals");
        Check(nullRoot.ParamName == "player" && nullGlobals.ParamName == "globals", "public-null-parameter-identities");
        bool entered = false;
        ExpectExact<ArgumentNullException>(() => Member.New_TestConstruct(null!, load, (_, _, _) => entered = true), "test-null-player");
        ExpectExact<ArgumentNullException>(() => Member.New_TestConstruct(new BorrowedPlayer(), null!, (_, _, _) => entered = true), "test-null-globals");
        Check(!entered, "null-admission-before-any-source-hook");
    }

    private static void TestActualConstructionPrefixes()
    {
        foreach (uint initial in new[] { 0u, WarmValue })
        {
            var root = new BorrowedPlayer();
            var globals = MakeGlobals(initial);
            var events = new List<(New_Player91168Point, int)>();
            var copies = new List<(int Prefix, Recovered_Player91168Fields<BorrowedPlayer> Fields, Recovered_Player91168Action[] Trace)>();
            Boundary[] boundaries = ConstructorBoundaries(initial);
            Member member = Member.New_TestConstruct(root, globals, (actual, point, index) =>
            {
                events.Add((point, index));
                if (point == New_Player91168Point.BeforeSourceStep && index == 0) Prepoison(actual);
                Boundary boundary = FindBoundary(boundaries, point, index);
                CheckActualPrefix(actual, root, globals, boundary.Prefix, initial, "actual-prefix");
                copies.Add((boundary.Prefix, actual.New_TestFields, actual.CopyConstructionTrace()));
                TraceSnapshots.Add(Capture(actual, root, globals, initial, point, index));
                prefixSnapshots++;
            });
            Check(events.SequenceEqual(boundaries.Select(b => (b.Point, b.Index))), "exact-cold-warm-constructor-hook-order");
            Check(copies.Count == (initial == 0 ? 13 : 9), "all-actual-hook-snapshots-present");
            foreach (var copy in copies)
            {
                CheckFields(copy.Fields, root, copy.Prefix, copy.Prefix > 0, 0, "constructor-copies-retain-prefix");
                CheckHistory(copy.Trace, copy.Prefix, initial, "constructor-trace-copies-retain-prefix");
            }
            Check(member.ObserveLifetime().Stage == New_Player91168Stage.Live && member.SourceConstructionCompleted,
                "publication-only-after-last-hook");
            member.Fault = null;
            member.Dispose();
            foreach (var copy in copies)
                CheckFields(copy.Fields, root, copy.Prefix, copy.Prefix > 0, 0, "prefix-copies-survive-cleanup");
            Check(root.DisposeCalls == 0, "prefix-root-never-disposed");
        }
    }

    private static void TestSharedInstancesAndExternalReset()
    {
        var root = new BorrowedPlayer();
        var globals = New_KMeridianScriptIdGlobals.New_FromLoadImageZero();
        Member first = Member.Recovered_ConstructAtB9789c(root, globals);
        Member second = Member.Recovered_ConstructAtB9789c(root, globals);
        CheckActualGlobals(first, globals, true, "first-same-shared-holder");
        CheckActualGlobals(second, globals, true, "second-same-shared-holder");
        CheckHistory(first.CopyConstructionTrace(), 6, 0, "first-cold-trace");
        CheckHistory(second.CopyConstructionTrace(), 4, PublishedHash, "second-warm-current-trace");
        var view = second.BorrowView();
        var snapshot = second.CopySharedGlobal();
        first.Dispose();
        CheckGlobal(globals, PublishedHash, New_KMeridianScriptIdOrigin.LoadImageZero, "first-release-does-not-reset-shared-global");
        Check(view.CopySharedGlobal() == snapshot && ReferenceEquals(view.CopyFields().OwnerAt00.Value, root),
            "second-member-usable-after-first-release");
        // A deliberately explicit test-only external write. This is never production repair.
        globals.New_TestSetCurrent(0);
        Check(view.CopySharedGlobal().Bits == 0 && snapshot.Bits == PublishedHash,
            "current-shared-view-versus-copied-snapshot");
        Member third = Member.Recovered_ConstructAtB9789c(root, globals);
        CheckActualGlobals(third, globals, true, "third-same-holder-after-explicit-reset");
        CheckHistory(third.CopyConstructionTrace(), 6, 0, "reset-to-zero-cold-again-no-once-flag");
        int[] hashes = [HashCount(first), HashCount(second), HashCount(third)];
        Check(hashes.SequenceEqual(new[] { 1, 0, 1 }), "shared-cold-warm-external-reset-hash-count-1-0-1");
        Check(view.CopySharedGlobal().Bits == PublishedHash, "second-live-view-sees-third-global-store");
        second.Dispose();
        third.Dispose();
        CheckGlobal(globals, PublishedHash, New_KMeridianScriptIdOrigin.LoadImageZero, "all-releases-preserve-global-store");
        Check(root.DisposeCalls == 0, "shared-members-borrowed-root-never-disposed");
        var independent = New_KMeridianScriptIdGlobals.New_FromObservedCurrentValue(0);
        Member fourth = Member.Recovered_ConstructAtB9789c(root, independent);
        Check(HashCount(fourth) == 1 && !ReferenceEquals(globals, independent), "separate-current-cell-no-process-once-flag");
        fourth.Dispose();
    }

    private static void TestCapturedCurrentReadOrder()
    {
        foreach (uint initial in new[] { 0u, WarmValue })
        {
            var root = new BorrowedPlayer();
            var globals = MakeGlobals(initial);
            var events = new List<(New_Player91168Point, int)>();
            New_KMeridianScriptIdSnapshot beforeExternalWrite = default;
            uint externallyWritten = initial == 0 ? 0x13579bdfu : 0u;
            Member member = Member.New_TestConstruct(root, globals, (actual, point, index) =>
            {
                events.Add((point, index));
                if (point == New_Player91168Point.BeforeSourceStep && index == 0) Prepoison(actual);
                if (point == New_Player91168Point.AfterSourceStep && index == 2)
                {
                    CheckHistory(actual.CopyConstructionTrace(), 3, initial, "captured-global-read-before-external-write");
                    CheckActualGlobals(actual, globals, true, "captured-read-same-actual-holder");
                    beforeExternalWrite = globals.CopyCurrent();
                    globals.New_TestSetCurrent(externallyWritten);
                    CheckGlobal(globals, externallyWritten, globals.Origin, "explicit-after-read-external-write");
                }
                if (point == New_Player91168Point.AfterSourceStep && index == 3)
                {
                    CheckHistory(actual.CopyConstructionTrace(), 4, initial, "branch-uses-single-captured-current-read");
                    CheckGlobal(globals, externallyWritten, globals.Origin, "branch-does-not-repair-external-write");
                }
            });
            Check(events.SequenceEqual(ConstructorBoundaries(initial).Select(b => (b.Point, b.Index))),
                "captured-read-controls-following-source-hooks");
            Check(beforeExternalWrite.Bits == initial, "captured-read-copy-retained");
            CheckHistory(member.CopyConstructionTrace(), initial == 0 ? 6 : 4, initial, "captured-read-final-trace");
            uint final = initial == 0 ? PublishedHash : 0;
            CheckGlobal(globals, final, globals.Origin, "captured-read-final-global");
            member.Fault = null;
            member.Dispose();
            CheckGlobal(globals, final, globals.Origin, "captured-read-cleanup-preserves-actual-global");
            currentReadCases++;
        }
    }

    private static void TestActualReadsCopiesAndRelease()
    {
        var root = new BorrowedPlayer();
        var globals = New_KMeridianScriptIdGlobals.New_FromLoadImageZero();
        Member member = Member.Recovered_ConstructAtB9789c(root, globals);
        var view = member.BorrowView();
        var fields = member.CopyFields();
        var bytes = member.CopyByteObservations();
        var history = member.CopyConstructionTrace();
        var globalCopy = member.CopySharedGlobal();
        Check(bytes.Length == 9, "only-nine-byte-observations-represented");
        for (int offset = 0; offset < 9; offset++)
            CheckByte(bytes[offset], root, offset, 6, true, 0, "live-represented-observation");
        for (int offset = 9; offset < 6168; offset++)
            CheckByte(view.ObserveRelativeByte(offset), root, offset, 6, true, 0, "entire-relative-gap-remains-unknown");
        member.New_TestSetRawByteAt08(0x7e);
        CheckActualByte(member, 0x7e, "explicit-live-byte-mutation");
        CheckFields(member.CopyFields(), root, 6, true, 0x7e, "fields-read-actual-byte");
        CheckFields(view.CopyFields(), root, 6, true, 0x7e, "view-reads-actual-byte");
        CheckByte(view.ObserveRelativeByte(8), root, 8, 6, true, 0x7e, "byte-view-reads-actual-byte");
        globals.New_TestSetCurrent(uint.MaxValue);
        Check(member.CopySharedGlobal().Bits == uint.MaxValue && view.CopySharedGlobal().SignedValue == -1,
            "global-views-read-actual-current-cell");
        Check(globalCopy.Bits == PublishedHash && globalCopy.SignedValue == -2132387785, "global-copy-retains-highbit-value");
        CheckFields(fields, root, 6, true, 0, "field-copy-independent-of-later-byte-write");
        CheckByte(bytes[8], root, 8, 6, true, 0, "byte-copy-independent-of-later-write");
        history[0] = default;
        bytes[0] = default;
        CheckHistory(member.CopyConstructionTrace(), 6, 0, "trace-copy-cannot-mutate-actual-history");
        CheckByte(member.CopyByteObservations()[0], root, 0, 6, true, 0x7e, "byte-copy-cannot-mutate-actual-owner");
        var cleanupEvents = new List<New_Player91168Point>();
        member.Fault = (actual, point, index) =>
        {
            Check(ReferenceEquals(actual, member) && index == 0, "normal-cleanup-same-member");
            cleanupEvents.Add(point);
            AssertViewInvalid(view, "normal-cleanup-invalidates-view-at-first-hook");
            AssertCleanupBoundary(actual, root, globals, 6, point, false, 0x7e, uint.MaxValue,
                "normal-source-empty-versus-new-drops");
        };
        ((IDisposable)member).Dispose();
        Check(cleanupEvents.SequenceEqual(CleanupBoundaries), "normal-five-cleanup-hooks-in-order");
        AssertReleased(member, root, globals, 6, 1, false, 1, 2, 0x7e, uint.MaxValue, "normal-release");
        CheckFields(fields, root, 6, true, 0, "old-field-copy-retains-borrowed-root-after-release");
        Check(globalCopy.Bits == PublishedHash, "old-global-copy-survives-release");
        AssertViewInvalid(view, "old-view-remains-invalid");
        AssertRepeatReleaseInert(member, "normal-repeat-dispose-inert");
        globals.New_TestSetCurrent(1);
        Member later = Member.Recovered_ConstructAtB9789c(root, globals);
        CheckHistory(later.CopyConstructionTrace(), 4, 1, "globals-usable-after-all-earlier-reference-drops");
        later.Dispose();
        Check(root.DisposeCalls == 0, "normal-no-borrowed-root-disposal");
    }

    private static void TestConstructorFailures()
    {
        foreach (uint initial in new[] { 0u, WarmValue })
        foreach (Boundary boundary in ConstructorBoundaries(initial))
        {
            var root = new BorrowedPlayer();
            var globals = MakeGlobals(initial);
            var injected = new InjectedFault("constructor");
            Member? captured = null;
            Recovered_Player91168Fields<BorrowedPlayer> fields = default;
            Recovered_Player91168Action[]? history = null;
            var constructorEvents = new List<(New_Player91168Point, int)>();
            var cleanupEvents = new List<New_Player91168Point>();
            InjectedFault observed = ExpectExact<InjectedFault>(() => Member.New_TestConstruct(root, globals, (actual, point, index) =>
            {
                if (captured is null) captured = actual;
                Check(ReferenceEquals(actual, captured), "constructor-failure-same-actual-member");
                if (point == New_Player91168Point.BeforeSourceStep && index == 0) Prepoison(actual);
                if (IsCleanup(point))
                {
                    cleanupEvents.Add(point);
                    AssertCleanupBoundary(actual, root, globals, boundary.Prefix, point, true,
                        RawForPrefix(boundary.Prefix), GlobalForPrefix(initial, boundary.Prefix), "constructor-rollback-boundary");
                    return;
                }
                constructorEvents.Add((point, index));
                if (point == boundary.Point && index == boundary.Index)
                {
                    CheckActualPrefix(actual, root, globals, boundary.Prefix, initial, "constructor-fault-actual-prefix");
                    fields = actual.New_TestFields;
                    history = actual.CopyConstructionTrace();
                    throw injected;
                }
            }), "constructor-explicit-injected-fault");
            Check(ReferenceEquals(observed, injected), "constructor-original-operation-exception-identity");
            Check(captured is not null && history is not null, "constructor-failed-member-and-copy-captured");
            CheckConstructorEventPrefix(constructorEvents, initial, boundary, "constructor-stops-at-exact-hook");
            Check(cleanupEvents.SequenceEqual(CleanupBoundaries), "constructor-successful-rollback-five-hooks");
            Member member = captured!;
            AssertReleased(member, root, globals, boundary.Prefix, 1, true, 1, 2,
                RawForPrefix(boundary.Prefix), GlobalForPrefix(initial, boundary.Prefix), "constructor-released-prefix");
            CheckHistory(member.CopyConstructionTrace(), boundary.Prefix, initial, "constructor-retained-actual-history");
            CheckFields(fields, root, boundary.Prefix, boundary.Prefix > 0, 0, "constructor-prefix-copy-survives-rollback");
            CheckHistory(history!, boundary.Prefix, initial, "constructor-trace-copy-survives-rollback");
            Check(!member.SourceConstructionCompleted, "constructor-failure-never-published");
            AssertRepeatReleaseInert(member, "constructor-repeat-release-inert");
            constructorCases++;
        }
    }

    private static void TestDirectCleanupFailures()
    {
        foreach (uint initial in new[] { 0u, WarmValue })
        foreach (New_Player91168Point boundary in CleanupBoundaries)
        {
            var root = new BorrowedPlayer();
            var globals = MakeGlobals(initial);
            Member member = Member.Recovered_ConstructAtB9789c(root, globals);
            int prefix = initial == 0 ? 6 : 4;
            uint finalGlobal = GlobalForPrefix(initial, prefix);
            member.New_TestSetRawByteAt08(0x7e);
            var view = member.BorrowView();
            var fields = member.CopyFields();
            var globalCopy = member.CopySharedGlobal();
            var injected = new InjectedFault("direct cleanup");
            var events = new List<New_Player91168Point>();
            member.Fault = (actual, point, index) =>
            {
                Check(ReferenceEquals(actual, member) && index == 0, "direct-cleanup-same-actual-member");
                events.Add(point);
                AssertViewInvalid(view, "direct-cleanup-view-invalid-at-every-hook");
                AssertCleanupBoundary(actual, root, globals, prefix, point, false, 0x7e, finalGlobal,
                    "direct-cleanup-actual-prefix");
                if (point == boundary) throw injected;
            };
            InjectedFault observed = ExpectExact<InjectedFault>(member.Dispose, "direct-cleanup-explicit-injected-fault");
            Check(ReferenceEquals(observed, injected), "direct-cleanup-original-exception-identity");
            Check(events.SequenceEqual(CleanupBoundaries.Take(CleanupIndex(boundary) + 1)), "direct-cleanup-stops-at-exact-hook");
            AssertCleanupBoundary(member, root, globals, prefix, boundary, false, 0x7e, finalGlobal,
                "direct-cleanup-retained-actual-state");
            CheckFields(fields, root, prefix, true, 0x7e, "direct-cleanup-old-copy-retains-root");
            Check(globalCopy.Bits == finalGlobal, "direct-cleanup-old-global-copy");
            var before = member.CopyCleanupSummary();
            bool heldOwner = member.ObserveLifetime().HoldsOwnerReference;
            bool heldGlobals = member.ObserveLifetime().HoldsGlobalsReference;
            uint beforeBits = globals.CurrentBits;
            member.Fault = null;
            member.New_ReleaseManagedReferences();
            AssertReleased(member, root, globals, prefix, 2, false, boundary == CleanupBoundaries[0] ? 1 : 2,
                before.NewReferencePresenceReads + 2, 0x7e, finalGlobal, "direct-cleanup-explicit-disarmed-retry");
            AssertViewInvalid(view, "direct-cleanup-view-invalid-after-retry");
            CheckFields(fields, root, prefix, true, 0x7e, "direct-cleanup-copy-survives-retry");
            AssertRepeatReleaseInert(member, "direct-cleanup-repeat-release-inert");
            FailureSnapshots.Add(new(Mode(initial), "Live", 0, boundary.ToString(), prefix, heldOwner, heldGlobals,
                beforeBits, globals.CurrentBits, before, member.CopyCleanupSummary()));
            cleanupCases++;
        }
    }

    private static void TestRetainedRollbackPairs()
    {
        foreach (uint initial in new[] { 0u, WarmValue })
        foreach (Boundary constructor in ConstructorBoundaries(initial))
        foreach (New_Player91168Point cleanup in CleanupBoundaries)
        {
            var root = new BorrowedPlayer();
            var globals = MakeGlobals(initial);
            var operationError = new InjectedFault("operation");
            var cleanupError = new InjectedFault("rollback cleanup");
            Member? captured = null;
            Recovered_Player91168Fields<BorrowedPlayer> fields = default;
            Recovered_Player91168Action[]? history = null;
            var constructorEvents = new List<(New_Player91168Point, int)>();
            var cleanupEvents = new List<New_Player91168Point>();
            uint finalGlobal = GlobalForPrefix(initial, constructor.Prefix);
            AggregateException aggregate = ExpectExact<AggregateException>(() => Member.New_TestConstruct(root, globals, (actual, point, index) =>
            {
                if (captured is null) captured = actual;
                Check(ReferenceEquals(actual, captured), "retained-every-hook-same-actual-member");
                if (point == New_Player91168Point.BeforeSourceStep && index == 0) Prepoison(actual);
                if (IsCleanup(point))
                {
                    cleanupEvents.Add(point);
                    AssertCleanupBoundary(actual, root, globals, constructor.Prefix, point, true,
                        RawForPrefix(constructor.Prefix), finalGlobal, "retained-cleanup-prefix");
                    if (point == cleanup) throw cleanupError;
                    return;
                }
                constructorEvents.Add((point, index));
                if (point == constructor.Point && index == constructor.Index)
                {
                    CheckActualPrefix(actual, root, globals, constructor.Prefix, initial, "retained-operation-actual-prefix");
                    fields = actual.New_TestFields;
                    history = actual.CopyConstructionTrace();
                    throw operationError;
                }
            }), "retained-exact-aggregate");
            Check(aggregate.InnerExceptions.Count == 2 && ReferenceEquals(aggregate.InnerExceptions[0], operationError),
                "retained-aggregate-operation-first-original-identity");
            Check(aggregate.InnerExceptions[1].GetType() == typeof(New_Player91168CleanupException<BorrowedPlayer>),
                "retained-aggregate-typed-keeper-second");
            var keeper = (New_Player91168CleanupException<BorrowedPlayer>)aggregate.InnerExceptions[1];
            Check(captured is not null && history is not null && ReferenceEquals(keeper.RetainedOwner, captured) &&
                ReferenceEquals(keeper.InnerException, cleanupError), "retained-keeper-same-actual-member-and-fault");
            Member member = keeper.RetainedOwner;
            CheckConstructorEventPrefix(constructorEvents, initial, constructor, "retained-constructor-exact-hook-prefix");
            Check(cleanupEvents.SequenceEqual(CleanupBoundaries.Take(CleanupIndex(cleanup) + 1)), "retained-cleanup-exact-hook-prefix");
            AssertCleanupBoundary(member, root, globals, constructor.Prefix, cleanup, true,
                RawForPrefix(constructor.Prefix), finalGlobal, "retained-exact-root-globals-partial-drops");
            Check(!member.SourceConstructionCompleted && member.InstanceWritesCompleted == (constructor.Prefix >= 2),
                "retained-never-published-despite-completed-instance-writes");
            CheckFields(fields, root, constructor.Prefix, constructor.Prefix > 0, 0, "retained-copied-fields-before-drops");
            CheckHistory(history!, constructor.Prefix, initial, "retained-copied-trace");
            var before = member.CopyCleanupSummary();
            bool heldOwner = member.ObserveLifetime().HoldsOwnerReference;
            bool heldGlobals = member.ObserveLifetime().HoldsGlobalsReference;
            uint beforeBits = globals.CurrentBits;
            member.Fault = null;
            keeper.New_RetryCleanup();
            AssertReleased(member, root, globals, constructor.Prefix, 2, true,
                cleanup == CleanupBoundaries[0] ? 1 : 2, before.NewReferencePresenceReads + 2,
                RawForPrefix(constructor.Prefix), finalGlobal, "retained-one-explicit-disarmed-retry");
            CheckFields(fields, root, constructor.Prefix, constructor.Prefix > 0, 0, "retained-copies-survive-successful-retry");
            CheckHistory(member.CopyConstructionTrace(), constructor.Prefix, initial, "retained-history-not-erased-by-retry");
            var completed = member.CopyCleanupSummary();
            keeper.New_RetryCleanup();
            AssertRepeatReleaseInert(member, "retained-repeat-release-inert");
            Check(member.CopyCleanupSummary() == completed && member.ObserveLifetime().CleanupAttempts == 2,
                "retained-keeper-repeat-retry-inert");
            FailureSnapshots.Add(new(Mode(initial), constructor.Point.ToString(), constructor.Index, cleanup.ToString(),
                constructor.Prefix, heldOwner, heldGlobals, beforeBits, globals.CurrentBits, before, completed));
            retainedCases++;
        }
    }

    private static Boundary[] ConstructorBoundaries(uint initial)
    {
        var result = new List<Boundary>();
        int count = initial == 0 ? 6 : 4;
        for (int index = 0; index < count; index++)
        {
            result.Add(new(New_Player91168Point.BeforeSourceStep, index, index));
            result.Add(new(New_Player91168Point.AfterSourceStep, index, index + 1));
        }
        result.Add(new(New_Player91168Point.BeforePublication, 0, count));
        return result.ToArray();
    }

    private static Boundary FindBoundary(Boundary[] boundaries, New_Player91168Point point, int index)
    {
        foreach (Boundary boundary in boundaries)
            if (boundary.Point == point && boundary.Index == index) return boundary;
        Fail("unexpected-constructor-hook");
        return default;
    }

    private static Recovered_Player91168Action[] ExpectedTrace(uint initial) =>
    [
        new(0xb978b4, Recovered_Player91168ActionKind.OwnerWrite, null, null),
        new(0xb97998, Recovered_Player91168ActionKind.ByteWrite, 0, null),
        new(0xb979a3, Recovered_Player91168ActionKind.GlobalRead, initial, null),
        new(0xb979a7, Recovered_Player91168ActionKind.NonzeroBranch, null, initial != 0),
        new(0xb979b0, Recovered_Player91168ActionKind.PathHash, PublishedHash, null),
        new(0xb979be, Recovered_Player91168ActionKind.GlobalWrite, PublishedHash, null)
    ];

    private static void CheckActualPrefix(Member member, BorrowedPlayer root, New_KMeridianScriptIdGlobals globals,
        int prefix, uint initial, string group)
    {
        var lifetime = member.ObserveLifetime();
        Check(lifetime.Stage == New_Player91168Stage.Constructing && lifetime.CompletedSourceSteps == prefix &&
            lifetime.CompletedInstanceWrites == Math.Min(prefix, 2) && lifetime.HoldsOwnerReference == (prefix > 0) &&
            lifetime.HoldsGlobalsReference && lifetime.CleanupAttempts == 0, group + "/actual-lifetime");
        Check(!member.SourceConstructionCompleted && member.InstanceWritesCompleted == (prefix >= 2), group + "/publication-last");
        CheckActualOwner(member, root, prefix > 0, group + "/actual-owner");
        CheckActualGlobals(member, globals, true, group + "/same-actual-globals");
        CheckActualByte(member, RawForPrefix(prefix), group + "/actual-byte-not-just-knownness");
        CheckFields(member.New_TestFields, root, prefix, prefix > 0, 0, group + "/known-fields");
        for (int offset = 0; offset < 10; offset++)
            CheckByte(member.New_TestObserveRelativeByte(offset), root, offset, prefix, prefix > 0, 0, group + "/known-byte");
        CheckByte(member.New_TestObserveRelativeByte(6167), root, 6167, prefix, prefix > 0, 0, group + "/unknown-gap-end");
        CheckGlobal(globals, GlobalForPrefix(initial, prefix), globals.Origin, group + "/actual-global-after-prefix");
        CheckHistory(member.CopyConstructionTrace(), prefix, initial, group + "/actual-source-step-trace");
        AssertUnavailable(member, group + "/unpublished-unavailable");
        Check(root.DisposeCalls == 0, group + "/borrowed-root");
    }

    private static void AssertCleanupBoundary(Member member, BorrowedPlayer root, New_KMeridianScriptIdGlobals globals,
        int prefix, New_Player91168Point point, bool rollback, byte rawByte, uint globalBits, string group)
    {
        int index = CleanupIndex(point);
        bool dropped = index >= 3;
        bool held = prefix > 0 && !dropped;
        var lifetime = member.ObserveLifetime();
        Check(lifetime.Stage == New_Player91168Stage.CleanupIncomplete && lifetime.CleanupAttempts == 1 &&
            lifetime.CompletedSourceSteps == prefix && lifetime.CompletedInstanceWrites == Math.Min(prefix, 2) &&
            lifetime.HoldsOwnerReference == held && lifetime.HoldsGlobalsReference, group + "/lifetime");
        CheckActualOwner(member, root, held, group + "/actual-retained-or-dropped-root");
        CheckActualGlobals(member, globals, true, group + "/actual-retained-shared-holder");
        CheckActualByte(member, rawByte, group + "/actual-byte-preserved");
        CheckFields(member.New_TestFields, root, prefix, held, rawByte, group + "/fields-preserve-knownness");
        CheckGlobal(globals, globalBits, globals.Origin, group + "/shared-write-never-rolled-back");
        var summary = member.CopyCleanupSummary();
        AssertNativeEmpty(summary, group + "/source-empty-effects");
        Check(summary.SourceEmptyPathCompleted == (index > 0) && summary.SourceHelperCalls == (index > 0 ? 1 : 0) &&
            summary.NewReferencePresenceReads == (dropped ? 1 : 0) &&
            summary.NewOwnerReferenceDrops == (dropped && prefix > 0 ? 1 : 0) &&
            summary.NewGlobalsReferenceDrops == 0 && summary.NewConstructionRollback == rollback,
            group + "/source-empty-separated-from-new-reference-drops");
        AssertUnavailable(member, group + "/invalidated-before-cleanup-start");
        Check(root.DisposeCalls == 0, group + "/no-root-disposal");
    }

    private static void AssertReleased(Member member, BorrowedPlayer root, New_KMeridianScriptIdGlobals globals,
        int prefix, int attempts, bool rollback, int helperCalls, int presenceReads, byte rawByte, uint globalBits, string group)
    {
        var lifetime = member.ObserveLifetime();
        Check(lifetime.Stage == New_Player91168Stage.Disposed && lifetime.CleanupAttempts == attempts &&
            lifetime.CompletedSourceSteps == prefix && lifetime.CompletedInstanceWrites == Math.Min(prefix, 2) &&
            !lifetime.HoldsOwnerReference && !lifetime.HoldsGlobalsReference, group + "/lifetime");
        CheckActualOwner(member, root, false, group + "/actual-owner-default");
        CheckActualGlobals(member, globals, false, group + "/actual-globals-reference-dropped");
        CheckActualByte(member, rawByte, group + "/actual-byte-not-cleaned");
        CheckFields(member.New_TestFields, root, prefix, false, rawByte, group + "/knownness-remains-executed-prefix");
        for (int offset = 0; offset < 10; offset++)
            CheckByte(member.New_TestObserveRelativeByte(offset), root, offset, prefix, false, rawByte, group + "/internal-byte-observation");
        CheckGlobal(globals, globalBits, globals.Origin, group + "/global-still-usable-and-unmodified");
        var summary = member.CopyCleanupSummary();
        AssertNativeEmpty(summary, group + "/source-empty-effects");
        Check(summary.SourceEmptyPathCompleted && summary.SourceHelperCalls == helperCalls &&
            summary.NewReferencePresenceReads == presenceReads && summary.NewOwnerReferenceDrops == (prefix > 0 ? 1 : 0) &&
            summary.NewGlobalsReferenceDrops == 1 && summary.NewConstructionRollback == rollback,
            group + "/actual-source-and-new-cleanup-counts");
        Check(member.Fault is null, group + "/successful-release-disarms-hooks");
        AssertUnavailable(member, group + "/released-unavailable");
        Check(root.DisposeCalls == 0, group + "/borrowed-root-never-disposed");
    }

    private static void AssertRepeatReleaseInert(Member member, string group)
    {
        var lifetime = member.ObserveLifetime();
        var summary = member.CopyCleanupSummary();
        var history = member.CopyConstructionTrace();
        member.Dispose();
        member.New_ReleaseManagedReferences();
        Check(member.ObserveLifetime() == lifetime && member.CopyCleanupSummary() == summary &&
            member.CopyConstructionTrace().SequenceEqual(history), group);
    }

    private static void CheckMetadata(Member member) => Check(member.SourceEntry == 0xb9789c &&
        member.SourceInitializeEntry == 0xb97988 && member.SourceCleanupEntry == 0xb978c6 && member.SourceCleanupHelper == 0xb979c2 &&
        member.SourcePlayerOffset == 0x91168 && member.RepresentedExtent == 9 && member.PlacementDistance == 6168 &&
        member.NativeSize is null && member.ProvedClassName is null, "public-proved-metadata-only");

    private static void CheckGlobal(New_KMeridianScriptIdGlobals globals, uint bits, New_KMeridianScriptIdOrigin origin, string group)
    {
        Check((uint)GlobalValueField.GetValue(globals)! == bits && globals.CurrentBits == bits &&
            globals.CurrentSignedValue == unchecked((int)bits), group + "/actual-current-uint-and-unchecked-int");
        var copy = globals.CopyCurrent();
        Check(copy.Bits == bits && copy.SignedValue == unchecked((int)bits) && copy.Origin == origin && globals.Origin == origin,
            group + "/copy-and-origin");
        Check(globals.SourceAddress == 0x3ab1d60 && globals.SourceSymbol == "_ZN9KMeridian18ms_nExpChgScriptIdE" &&
            !globals.OriginalStartupWritesClosed, group + "/source-symbol-with-startup-unknown");
    }

    private static void CheckFields(Recovered_Player91168Fields<BorrowedPlayer> fields, BorrowedPlayer root,
        int prefix, bool held, byte rawByte, string group)
    {
        Check(fields.OwnerAt00.IsKnown == held && ReferenceEquals(fields.OwnerAt00.Value, held ? root : null), group + "/owner");
        Check(fields.ByteAt08 == (prefix >= 2 ? rawByte : (byte?)null), group + "/byte");
    }

    private static void CheckByte(Recovered_Player91168Byte<BorrowedPlayer> observation, BorrowedPlayer root,
        int offset, int prefix, bool held, byte rawByte, string group)
    {
        if (offset < 8 && prefix > 0)
            Check(observation.Kind == Recovered_Player91168ByteKind.OwnerReference && observation.Value is null &&
                observation.OwnerByteIndex == offset && observation.Owner.IsKnown == held &&
                ReferenceEquals(observation.Owner.Value, held ? root : null), group + "/typed-reference-never-native-address-byte");
        else if (offset == 8 && prefix >= 2)
            Check(observation.Kind == Recovered_Player91168ByteKind.Scalar && observation.Value == rawByte &&
                !observation.Owner.IsKnown && observation.Owner.Value is null && observation.OwnerByteIndex is null, group + "/scalar");
        else
            Check(observation == default && observation.Kind == Recovered_Player91168ByteKind.Unknown &&
                observation.Value is null && !observation.Owner.IsKnown && observation.OwnerByteIndex is null, group + "/unknown");
    }

    private static void CheckActualOwner(Member member, BorrowedPlayer root, bool held, string group)
    {
        var actual = (Recovered_OwnerObservation<BorrowedPlayer>)OwnerField.GetValue(member)!;
        Check(actual.IsKnown == held && ReferenceEquals(actual.Value, held ? root : null), group);
    }

    private static void CheckActualGlobals(Member member, New_KMeridianScriptIdGlobals globals, bool held, string group) =>
        Check(ReferenceEquals(GlobalsField.GetValue(member), held ? globals : null) &&
            ReferenceEquals(member.New_TestGlobals, held ? globals : null), group);

    private static void CheckActualByte(Member member, byte value, string group) => Check((byte)ByteField.GetValue(member)! == value, group);

    private static void Prepoison(Member member)
    {
        member.New_TestSetRawByteAt08(Poison);
        CheckActualByte(member, Poison, "test-only-actual-a5-byte-before-first-source-write");
        Check(member.New_TestFields.ByteAt08 is null && member.New_TestObserveRelativeByte(8).Kind == Recovered_Player91168ByteKind.Unknown,
            "test-only-a5-prepoison-does-not-invent-byte-knownness");
    }

    private static void CheckHistory(Recovered_Player91168Action[] history, int prefix, uint initial, string group) =>
        Check(history.Length == prefix && history.SequenceEqual(ExpectedTrace(initial).Take(prefix)), group);

    private static void CheckConstructorEventPrefix(List<(New_Player91168Point, int)> events, uint initial, Boundary boundary, string group)
    {
        Boundary[] boundaries = ConstructorBoundaries(initial);
        int position = Array.IndexOf(boundaries, boundary);
        Check(position >= 0 && events.SequenceEqual(boundaries.Take(position + 1).Select(b => (b.Point, b.Index))), group);
    }

    private static void AssertNativeEmpty(New_Player91168Cleanup summary, string group) => Check(summary.SourceObjectReads == 0 &&
        summary.SourceObjectWrites == 0 && summary.SourceGlobalReads == 0 && summary.SourceGlobalWrites == 0, group);

    private static void AssertUnavailable(Member member, string group)
    {
        ExpectExact<ObjectDisposedException>(() => member.CopyFields(), group + "/fields");
        ExpectExact<ObjectDisposedException>(() => member.CopyByteObservations(), group + "/byte-copy");
        ExpectExact<ObjectDisposedException>(() => member.ObserveRelativeByte(0), group + "/byte-observation");
        ExpectExact<ObjectDisposedException>(() => member.CopySharedGlobal(), group + "/shared-global");
        ExpectExact<ObjectDisposedException>(() => member.BorrowView(), group + "/view");
    }

    private static void AssertViewInvalid(Recovered_Player91168View<BorrowedPlayer> view, string group)
    {
        ExpectExact<ObjectDisposedException>(() => view.CopyFields(), group + "/fields");
        ExpectExact<ObjectDisposedException>(() => view.ObserveRelativeByte(0), group + "/byte");
        ExpectExact<ObjectDisposedException>(() => view.CopySharedGlobal(), group + "/global");
    }

    private static BoundarySnapshot Capture(Member member, BorrowedPlayer root, New_KMeridianScriptIdGlobals globals,
        uint initial, New_Player91168Point point, int index)
    {
        var lifetime = member.ObserveLifetime();
        var fields = member.New_TestFields;
        return new(Mode(initial), point.ToString(), index, lifetime.CompletedSourceSteps, lifetime.CompletedInstanceWrites,
            fields.OwnerAt00.IsKnown, ReferenceEquals(fields.OwnerAt00.Value, root), (byte)ByteField.GetValue(member)!,
            fields.ByteAt08, ReferenceEquals(GlobalsField.GetValue(member), globals), globals.CurrentBits,
            globals.CurrentSignedValue, member.SourceConstructionCompleted, lifetime.Stage.ToString(), member.CopyConstructionTrace());
    }

    private static New_KMeridianScriptIdGlobals MakeGlobals(uint initial) => initial == 0
        ? New_KMeridianScriptIdGlobals.New_FromLoadImageZero()
        : New_KMeridianScriptIdGlobals.New_FromObservedCurrentValue(initial);
    private static uint GlobalForPrefix(uint initial, int prefix) => initial == 0 && prefix >= 6 ? PublishedHash : initial;
    private static byte RawForPrefix(int prefix) => prefix >= 2 ? (byte)0 : Poison;
    private static string Mode(uint initial) => initial == 0 ? "cold" : "warm";
    private static int HashCount(Member member) => member.CopyConstructionTrace().Count(a => a.Kind == Recovered_Player91168ActionKind.PathHash);
    private static bool IsCleanup(New_Player91168Point point) => CleanupBoundaries.Contains(point);
    private static int CleanupIndex(New_Player91168Point point)
    {
        int index = Array.IndexOf(CleanupBoundaries, point);
        Check(index >= 0, "expected-exact-cleanup-hook");
        return index;
    }
    private static JsonDocument ReadEvidence(string name) =>
        JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "testdata", name)));

    private static FieldInfo ActualField(Type owner, string name, Type fieldType)
    {
        FieldInfo? field = owner.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
        Check(field is not null && field.FieldType == fieldType && !field.IsStatic, "actual-field-shape/" + name);
        return field!;
    }

    private static T ExpectExact<T>(Action action, string group) where T : Exception
    {
        try { action(); }
        catch (T exception) when (exception.GetType() == typeof(T))
        {
            assertions++;
            return exception;
        }
        Fail(group + "/expected-exact-" + typeof(T).Name);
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
        // A callback assertion must not become a constructor fault and be hidden by rollback.
        Console.Error.WriteLine("System.Exception: FAIL: " + group);
        Environment.Exit(1);
        throw new InvalidOperationException("Unreachable after explicit test failure");
    }
}
