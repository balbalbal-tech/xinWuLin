using System.Text.Json;
using Jianxia2.Server.GS.Actors;

internal static class Program
{
    private const byte Poison = 0xa5;
    private const int Extent = 92;
    private static int assertions;
    private static int knownnessPrefixes;
    private static int constructorFaultCases;
    private static int rollbackDropFaultCases;
    private static int rollbackGuardFaultCases;
    private static int directGuardFaultCases;
    private static int directDropFaultCases;

    private static readonly (int Site, int Offset, int Width)[] Writes =
    [
        (0xbcd20c, 0, 8),
        (0xbcd217, 12, 4),
        (0xbcd222, 16, 8),
        (0xbcd22e, 8, 4),
        (0xbcd24a, 24, 68),
    ];

    private static readonly (New_Player910d0Point Point, int Index, int Prefix, bool Allocated)[] Faults =
    [
        (New_Player910d0Point.BeforeAllocation, 0, 0, false),
        (New_Player910d0Point.AfterAllocation, 0, 0, true),
        (New_Player910d0Point.AfterSourceWrite, 0, 1, true),
        (New_Player910d0Point.AfterSourceWrite, 1, 2, true),
        (New_Player910d0Point.AfterSourceWrite, 2, 3, true),
        (New_Player910d0Point.AfterSourceWrite, 3, 4, true),
        (New_Player910d0Point.AfterSourceWrite, 4, 5, true),
        (New_Player910d0Point.BeforePublication, 0, 5, true),
    ];

    private static int Main(string[] args)
    {
        try
        {
            Check(args.Length == 1, "exactly one result JSON path is required");
            TestPoisonedConstruction();
            TestFixedFactoryAndCopies();
            TestAllConstructorFailures();
            TestAllAllocatedRollbackDropFailures();
            TestConstructorAndGuardFailure();
            TestEveryDirectGuardFailure();
            TestDirectDropFailure();
            Check(knownnessPrefixes == 6, "six distinct poisoned construction prefixes were inspected");
            Check(constructorFaultCases == 8, "all eight constructor fault points were exercised");
            Check(rollbackDropFaultCases == 7, "all seven allocated constructor points retained owners on rollback failure");
            Check(directGuardFaultCases == Extent, "every represented byte was individually guarded");

            var result = new
            {
                schemaVersion = 1,
                status = "passed",
                assertionCount = assertions,
                knownnessPrefixCount = knownnessPrefixes,
                constructorFaultPointCount = constructorFaultCases,
                rollbackDropFaultCaseCount = rollbackDropFaultCases,
                rollbackGuardFaultCaseCount = rollbackGuardFaultCases,
                directGuardFaultCaseCount = directGuardFaultCases,
                directDropFaultCaseCount = directDropFaultCases,
                faultCaseCount = constructorFaultCases + rollbackDropFaultCases + rollbackGuardFaultCases + directGuardFaultCases + directDropFaultCases,
                sourceConstructorEntry = "bcd1fc",
                sourcePlayerOffset = "910d0",
                sourceWriteCount = Writes.Length,
                representedExtent = Extent,
                knownByteCount = Extent,
                unknownPlacementGapByteCount = 4,
                actualBackingPoison = "a5",
                actualOrderedSourceWritesVerified = true,
                originalCleanupBehavior = "Unknown",
                originalCleanupExecuted = false,
                newCleanupSummaryMode = "LatestAttempt",
                nativeCleanupKnown = false,
                nativeSizeKnown = false,
                provedClassNameKnown = false,
                fullPlayer = false,
                independentUnresolvedBefore = 15,
                independentUnresolvedAfter = 15,
                originalCodeExecuted = false,
                next91130Expanded = false,
                worlddbUsed = false,
                pausedColumn16Touched = false,
                pakRequired = false,
            };
            string resultPath = Path.GetFullPath(args[0]);
            Directory.CreateDirectory(Path.GetDirectoryName(resultPath)!);
            File.WriteAllText(resultPath, JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }) + "\n");
            Console.WriteLine($"PASS: {assertions} assertions; {result.faultCaseCount} fault cases; 6 knownness prefixes; native cleanup Unknown; unresolved 15");
            return 0;
        }
        catch (Exception error)
        {
            // A poisoned-byte assertion can cause the constructor's NEW rollback to
            // refuse that same dirty backing. Preserve both errors, but keep a real
            // test assertion recognizable at the top level for bounded mutants.
            // Unrelated runtime/build/environment errors are never relabeled FAIL.
            Exception? assertion = FindExplicitFailure(error);
            Exception displayed = assertion is not null && !ReferenceEquals(assertion, error)
                ? new Exception(assertion.Message, error)
                : error;
            Console.Error.WriteLine(displayed);
            return 1;
        }
    }

    private static void TestPoisonedConstruction()
    {
        byte[]? actual = null;
        Recovered_PlayerChild910d0? actualOwner = null;
        var points = new List<(New_Player910d0Point Point, int Index)>();
        var owner = Recovered_PlayerChild910d0.New_TestConstruct((current, point, index) =>
        {
            actualOwner ??= current;
            Check(ReferenceEquals(actualOwner, current), "all construction hooks receive the same owner");
            if (point == New_Player910d0Point.BeforeManagedDrop)
            {
                Check(current.ObserveLifetime().Stage.ToString() == "CleanupIncomplete", "managed drop hook sees cleanup stage");
                Check(ReferenceEquals(actual, current.New_TestBacking), "managed drop hook receives the actual retained backing");
                Check(actual is not null && actual.All(value => value == 0), "managed drop hook occurs before actual zero backing is dropped");
                return;
            }
            points.Add((point, index));
            if (point == New_Player910d0Point.BeforeAllocation)
            {
                Check(current.New_TestBacking is null, "before allocation has no backing");
                CheckPrefix(current, 0, null);
            }
            else if (point == New_Player910d0Point.AfterAllocation)
            {
                actual = RequireBacking(current, "poisoned construction");
                Array.Fill(actual, Poison);
                CheckPrefix(current, 0, actual);
                knownnessPrefixes++;
            }
            else if (point == New_Player910d0Point.AfterSourceWrite)
            {
                CheckPrefix(current, index + 1, actual);
                knownnessPrefixes++;
            }
            else if (point == New_Player910d0Point.BeforePublication)
            {
                CheckPrefix(current, 5, actual);
                Check(current.SourceWritesCompleted, "all source writes precede publication");
                Check(!current.SourceConstructionCompleted, "publication has not completed inside its before hook");
                ExpectClosed(() => current.BorrowView(), "cannot borrow before publication");
            }
            else
            {
                Fail("unexpected construction hook");
            }
        });

        Check(ReferenceEquals(owner, actualOwner), "published owner is the actual hook owner");
        Check(points.Count == Faults.Length, "exactly eight construction hooks");
        for (int index = 0; index < Faults.Length; index++)
        {
            Check(points[index] == (Faults[index].Point, Faults[index].Index), $"construction hook order {index}");
        }
        Check(owner.SourceConstructionCompleted, "successful source construction is published");
        Check(owner.SourceWritesCompleted, "successful source construction completes all five writes");
        CheckLifetime(owner, "Live", true, 5, 0);
        CheckMetadata(owner);
        CheckHistory(owner, 5);
        CheckSummary(owner, 0, 0, 0, false);
        CheckCleanupJson(owner);
        CheckLiveBytes(owner);
        var view = owner.BorrowView();
        CheckByte(view.ObserveRelativeByte(0), true, 0, "live view first byte");
        CheckByte(view.ObserveRelativeByte(91), true, 0, "live view final represented byte");
        CheckByte(view.ObserveRelativeByte(92), false, 0, "live view gap is unknown");
        var liveSnapshot = owner.ObserveLifetime();
        var cleanupSnapshot = owner.CopyCleanupSummary();
        owner.Dispose();
        CheckLifetime(owner, "Disposed", false, 5, 1);
        CheckSummary(owner, 92, 92, 1, false);
        CheckCleanupJson(owner);
        Check(owner.New_TestBacking is null, "successful cleanup releases the actual backing reference");
        Check(actual is not null && actual.All(value => value == 0), "released actual backing is cleared");
        Check(owner.Fault is null, "successful cleanup removes fault callback reference");
        Check(liveSnapshot.Stage.ToString() == "Live" && liveSnapshot.HoldsStorage, "lifetime observations are stable snapshots");
        Check(cleanupSnapshot.NewGuardReadBytes == 0 && cleanupSnapshot.NewClearedBytes == 0, "cleanup summaries are stable snapshots");
        AssertClosed(owner);
        ExpectClosed(() => view.ObserveRelativeByte(0), "disposed borrowed view closes reads");
        ExpectClosed(() => view.CopyByteObservations(), "disposed borrowed view closes snapshots");
        CheckHistory(owner, 5);
        owner.Dispose();
        CheckLifetime(owner, "Disposed", false, 5, 1);
        CheckSummary(owner, 92, 92, 1, false);
    }

    private static void TestFixedFactoryAndCopies()
    {
        var factories = typeof(Recovered_PlayerChild910d0).GetMethods(
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly);
        Check(factories.Length == 1 && factories[0].Name == "Recovered_ConstructAtBcd1fc" &&
            factories[0].GetParameters().Length == 0 && factories[0].ReturnType == typeof(Recovered_PlayerChild910d0),
            "one exact fixed public constructor factory, without arbitrary source entries or callbacks");
        Check(typeof(Recovered_PlayerChild910d0).GetConstructors().Length == 0, "no public unfinished-owner constructor");
        var first = Recovered_PlayerChild910d0.Recovered_ConstructAtBcd1fc();
        var second = Recovered_PlayerChild910d0.Recovered_ConstructAtBcd1fc();
        CheckMetadata(first);
        CheckHistory(first, 5);
        CheckLiveBytes(first);
        byte[] firstBacking = RequireBacking(first, "first factory owner");
        byte[] secondBacking = RequireBacking(second, "second factory owner");
        Check(!ReferenceEquals(first, second), "fixed factory returns independent owners");
        Check(!ReferenceEquals(firstBacking, secondBacking), "fixed factory owns distinct actual storage");
        var writeCopy = first.CopyConstructionWrites();
        var anotherWriteCopy = first.CopyConstructionWrites();
        Check(!ReferenceEquals(writeCopy, anotherWriteCopy), "write history returns independent arrays");
        Array.Clear(writeCopy);
        CheckHistory(first, 5);
        Check(anotherWriteCopy[0].Site == Writes[0].Site && anotherWriteCopy[4].Width == 68, "write array mutation does not change an earlier copy");
        var observations = first.CopyByteObservations();
        var anotherObservations = first.CopyByteObservations();
        Check(!ReferenceEquals(observations, anotherObservations), "byte observations return independent arrays");
        Array.Clear(observations);
        CheckByte(first.ObserveRelativeByte(0), true, 0, "byte array mutation does not change owner");
        CheckByte(anotherObservations[0], true, 0, "byte array mutation does not change another copy");
        var view = first.BorrowView();
        var viewCopy = view.CopyByteObservations();
        Array.Clear(viewCopy);
        CheckByte(view.ObserveRelativeByte(0), true, 0, "view snapshot cannot mutate live owner");
        firstBacking[8] = 0x41;
        CheckByte(first.ObserveRelativeByte(8), true, 0x41, "owner observes actual backing mutation");
        CheckByte(view.ObserveRelativeByte(8), true, 0x41, "borrowed view delegates to actual owner");
        CheckByte(anotherObservations[8], true, 0, "previous byte observation is a value snapshot");
        CheckByte(second.ObserveRelativeByte(8), true, 0, "separate owner is isolated from backing mutation");
        firstBacking[8] = 0;
        first.Dispose();
        CheckByte(second.ObserveRelativeByte(8), true, 0, "separate owner remains live after first disposal");
        second.Dispose();
    }

    private static void TestAllConstructorFailures()
    {
        foreach (var target in Faults)
        {
            var original = new ApplicationException($"constructor fault {target.Point}/{target.Index}");
            Recovered_PlayerChild910d0? retained = null;
            byte[]? actual = null;
            int targetHits = 0;
            int dropHooks = 0;
            Exception caught = Capture(() => Recovered_PlayerChild910d0.New_TestConstruct((owner, point, index) =>
            {
                retained ??= owner;
                Check(ReferenceEquals(retained, owner), "constructor rollback uses actual construction owner");
                if (point == New_Player910d0Point.AfterAllocation)
                {
                    actual = RequireBacking(owner, "constructor fault storage");
                    Array.Fill(actual, Poison);
                }
                if (point == New_Player910d0Point.BeforeManagedDrop)
                {
                    dropHooks++;
                    CheckLifetime(owner, "CleanupIncomplete", true, target.Prefix, 1);
                    CheckSummary(owner, KnownCount(target.Prefix), 0, 0, true);
                    CheckActualPrefix(actual!, target.Prefix, "rollback before actual clear");
                    return;
                }
                if (point == target.Point && index == target.Index)
                {
                    targetHits++;
                    CheckPrefix(owner, target.Prefix, actual);
                    throw original;
                }
            }));
            Check(ReferenceEquals(caught, original), "successful rollback rethrows the exact original exception");
            Check(targetHits == 1, "constructor fault hook fired once");
            Check(retained is not null, "constructor fault exposes owner to its test hook");
            var failed = retained!;
            Check(!failed.SourceConstructionCompleted, "failed constructor is never published");
            Check(failed.SourceWritesCompleted == (target.Prefix == 5), "failed constructor tracks source writes separately from publication");
            CheckLifetime(failed, "Disposed", false, target.Prefix, 1);
            CheckSummary(failed, KnownCount(target.Prefix), target.Allocated ? 92 : 0, target.Allocated ? 1 : 0, true);
            CheckHistory(failed, target.Prefix);
            Check(dropHooks == (target.Allocated ? 1 : 0), "drop hook occurs only when storage was allocated");
            Check(failed.New_TestBacking is null, "rollback releases owner storage");
            Check(actual is null || actual.All(value => value == 0), "rollback actually clears all allocated bytes, including unknown poison");
            Check(failed.Fault is null, "successful rollback releases its hook");
            AssertClosed(failed);
            failed.Dispose();
            CheckLifetime(failed, "Disposed", false, target.Prefix, 1);
            CheckSummary(failed, KnownCount(target.Prefix), target.Allocated ? 92 : 0, target.Allocated ? 1 : 0, true);
            constructorFaultCases++;
        }
    }

    private static void TestAllAllocatedRollbackDropFailures()
    {
        foreach (var target in Faults.Where(item => item.Allocated))
        {
            var original = new ApplicationException($"construction fault retained {target.Point}/{target.Index}");
            var cleanupFailure = new ApplicationException("NEW drop refusal");
            Recovered_PlayerChild910d0? actualOwner = null;
            byte[]? actual = null;
            int dropHooks = 0;
            var aggregate = Expect<AggregateException>(() => Recovered_PlayerChild910d0.New_TestConstruct((current, point, index) =>
            {
                actualOwner ??= current;
                Check(ReferenceEquals(actualOwner, current), "double failure callbacks retain one actual owner");
                if (point == New_Player910d0Point.AfterAllocation)
                {
                    actual = RequireBacking(current, "double failure storage");
                    Array.Fill(actual, Poison);
                }
                if (point == New_Player910d0Point.BeforeManagedDrop)
                {
                    dropHooks++;
                    CheckActualPrefix(actual!, target.Prefix, "failed rollback must preserve pre-clear actual bytes");
                    throw cleanupFailure;
                }
                if (point == target.Point && index == target.Index)
                {
                    throw original;
                }
            }), "construction plus NEW drop failure is aggregated");
            Check(aggregate.InnerExceptions.Count == 2, "double failure reports exactly two ordered exceptions");
            Check(ReferenceEquals(aggregate.InnerExceptions[0], original), "original constructor error is first and unchanged");
            Check(aggregate.InnerExceptions[1] is New_Player910d0CleanupException, "second error is retained-owner cleanup exception");
            var cleanup = (New_Player910d0CleanupException)aggregate.InnerExceptions[1];
            Check(ReferenceEquals(cleanup.InnerException, cleanupFailure), "cleanup exception preserves the exact NEW drop error");
            Check(ReferenceEquals(cleanup.RetainedOwner, actualOwner), "cleanup exception retains the actual owner, not a reconstructed clone");
            var owner = cleanup.RetainedOwner;
            Check(ReferenceEquals(owner.New_TestBacking, actual), "failed cleanup retains the exact backing array");
            Check(dropHooks == 1, "first rollback reached one managed drop hook");
            CheckLifetime(owner, "CleanupIncomplete", true, target.Prefix, 1);
            CheckSummary(owner, KnownCount(target.Prefix), 0, 0, true);
            CheckHistory(owner, target.Prefix);
            Check(!owner.SourceConstructionCompleted, "retained failed construction was never published");
            AssertClosed(owner);
            CheckActualPrefix(actual!, target.Prefix, "retained actual storage after rollback refusal");
            owner.Fault = null;
            cleanup.New_RetryCleanup();
            CheckLifetime(owner, "Disposed", false, target.Prefix, 2);
            CheckSummary(owner, KnownCount(target.Prefix), 92, 1, true);
            Check(actual is not null && actual.All(value => value == 0), "cleanup retry clears the original actual backing");
            Check(owner.New_TestBacking is null, "cleanup retry drops original owner's storage reference");
            CheckHistory(owner, target.Prefix);
            cleanup.New_RetryCleanup();
            CheckLifetime(owner, "Disposed", false, target.Prefix, 2);
            CheckSummary(owner, KnownCount(target.Prefix), 92, 1, true);
            rollbackDropFaultCases++;
        }
    }

    private static void TestConstructorAndGuardFailure()
    {
        var original = new ApplicationException("constructor error plus known-byte corruption");
        Recovered_PlayerChild910d0? actualOwner = null;
        byte[]? actual = null;
        var aggregate = Expect<AggregateException>(() => Recovered_PlayerChild910d0.New_TestConstruct((current, point, index) =>
        {
            actualOwner ??= current;
            if (point == New_Player910d0Point.AfterAllocation)
            {
                actual = RequireBacking(current, "constructor guard fault storage");
                Array.Fill(actual, Poison);
            }
            if (point == New_Player910d0Point.AfterSourceWrite && index == 1)
            {
                actual![12] = 0x6b;
                throw original;
            }
        }), "constructor and real guard failure are aggregated");
        Check(aggregate.InnerExceptions.Count == 2, "guard aggregate has exactly two errors");
        Check(ReferenceEquals(aggregate.InnerExceptions[0], original), "guard aggregate retains original constructor error first");
        Check(aggregate.InnerExceptions[1] is New_Player910d0CleanupException, "guard aggregate exposes retained-owner cleanup failure");
        var cleanup = (New_Player910d0CleanupException)aggregate.InnerExceptions[1];
        Check(cleanup.InnerException is InvalidOperationException, "cleanup wrapper preserves guard refusal");
        var owner = cleanup.RetainedOwner;
        byte[] retainedBacking = actual ?? throw new Exception("FAIL: constructor guard failure did not retain allocated backing");
        Check(ReferenceEquals(owner, actualOwner), "guard aggregate retains same actual construction owner");
        Check(ReferenceEquals(actual, owner.New_TestBacking), "guard aggregate retains same actual construction storage");
        CheckLifetime(owner, "CleanupIncomplete", true, 2, 1);
        CheckSummary(owner, 9, 0, 0, true);
        Check(retainedBacking[12] == 0x6b && retainedBacking[8] == Poison && retainedBacking[91] == Poison, "failed guard neither repairs corruption nor clears unknown bytes");
        CheckHistory(owner, 2);
        AssertClosed(owner);
        Expect<InvalidOperationException>(() => cleanup.New_RetryCleanup(), "unrepaired retained owner still refuses retry");
        CheckLifetime(owner, "CleanupIncomplete", true, 2, 2);
        CheckSummary(owner, 9, 0, 0, true);
        Check(ReferenceEquals(actual, owner.New_TestBacking), "failed explicit retry retains exact storage");
        retainedBacking[12] = 0;
        owner.Fault = null;
        cleanup.New_RetryCleanup();
        CheckLifetime(owner, "Disposed", false, 2, 3);
        CheckSummary(owner, 12, 92, 1, true);
        Check(retainedBacking.All(value => value == 0), "repaired rollback clears actual storage including unclaimed poison");
        CheckHistory(owner, 2);
        cleanup.New_RetryCleanup();
        CheckLifetime(owner, "Disposed", false, 2, 3);
        CheckSummary(owner, 12, 92, 1, true);
        rollbackGuardFaultCases++;
    }

    private static void TestEveryDirectGuardFailure()
    {
        for (int offset = 0; offset < Extent; offset++)
        {
            var owner = Recovered_PlayerChild910d0.Recovered_ConstructAtBcd1fc();
            var view = owner.BorrowView();
            byte[] actual = RequireBacking(owner, "direct guard storage");
            var originalHistory = owner.CopyConstructionWrites();
            actual[offset] = 0x5a;
            CheckByte(owner.ObserveRelativeByte(offset), true, 0x5a, "guard input is real backing corruption");
            CheckByte(view.ObserveRelativeByte(offset), true, 0x5a, "live view sees real guard input");
            Expect<InvalidOperationException>(() => owner.Dispose(), $"nonzero known byte {offset} is refused");
            int scanned = GuardOrdinal(offset);
            CheckLifetime(owner, "CleanupIncomplete", true, 5, 1);
            CheckSummary(owner, scanned, 0, 0, false);
            Check(ReferenceEquals(actual, owner.New_TestBacking), "direct guard failure retains exact owner storage");
            Check(actual[offset] == 0x5a, "direct guard refusal does not silently repair corruption");
            Check(actual.Where((value, index) => index != offset).All(value => value == 0), "guard refusal does not change other actual bytes");
            CheckHistory(owner, 5);
            Check(originalHistory.Length == 5 && originalHistory[4].Width == 68, "direct failure preserves prior history snapshot");
            AssertClosed(owner);
            ExpectClosed(() => view.ObserveRelativeByte(offset), "guard refusal closes old borrowed view");
            ExpectClosed(() => view.CopyByteObservations(), "guard refusal closes old view snapshot");
            Expect<InvalidOperationException>(() => owner.Dispose(), "unrepaired direct retry refuses again");
            CheckLifetime(owner, "CleanupIncomplete", true, 5, 2);
            CheckSummary(owner, scanned, 0, 0, false);
            Check(ReferenceEquals(actual, owner.New_TestBacking), "second failed guard keeps same actual storage");
            actual[offset] = 0;
            owner.Dispose();
            CheckLifetime(owner, "Disposed", false, 5, 3);
            CheckSummary(owner, 92, 92, 1, false);
            Check(actual.All(value => value == 0), "direct retry actually clears original backing");
            Check(owner.New_TestBacking is null, "direct retry drops original storage reference");
            CheckHistory(owner, 5);
            ExpectClosed(() => view.ObserveRelativeByte(0), "old view remains closed after repaired cleanup");
            owner.Dispose();
            CheckLifetime(owner, "Disposed", false, 5, 3);
            CheckSummary(owner, 92, 92, 1, false);
            directGuardFaultCases++;
        }
    }

    private static void TestDirectDropFailure()
    {
        var owner = Recovered_PlayerChild910d0.Recovered_ConstructAtBcd1fc();
        byte[] actual = RequireBacking(owner, "direct drop storage");
        var view = owner.BorrowView();
        var original = new ApplicationException("direct NEW managed drop failure");
        int hits = 0;
        owner.Fault = (current, point, index) =>
        {
            Check(ReferenceEquals(current, owner), "direct managed drop uses exact live owner");
            Check(point == New_Player910d0Point.BeforeManagedDrop && index == 0, "direct cleanup only invokes the NEW drop hook");
            CheckLifetime(current, "CleanupIncomplete", true, 5, 1);
            CheckSummary(current, 92, 0, 0, false);
            Check(ReferenceEquals(actual, current.New_TestBacking), "drop hook runs before actual reference release");
            hits++;
            throw original;
        };
        Exception caught = Capture(() => owner.Dispose());
        Check(ReferenceEquals(caught, original), "direct cleanup propagates its exact original error");
        Check(hits == 1, "direct drop failure hook fires once");
        CheckLifetime(owner, "CleanupIncomplete", true, 5, 1);
        CheckSummary(owner, 92, 0, 0, false);
        Check(ReferenceEquals(actual, owner.New_TestBacking), "direct managed drop failure retains actual backing");
        CheckHistory(owner, 5);
        AssertClosed(owner);
        ExpectClosed(() => view.ObserveRelativeByte(0), "NEW drop refusal closes borrowed view");
        owner.Fault = null;
        owner.Dispose();
        CheckLifetime(owner, "Disposed", false, 5, 2);
        CheckSummary(owner, 92, 92, 1, false);
        Check(actual.All(value => value == 0) && owner.New_TestBacking is null, "direct drop retry clears and releases same storage");
        owner.Dispose();
        CheckLifetime(owner, "Disposed", false, 5, 2);
        CheckSummary(owner, 92, 92, 1, false);
        directDropFaultCases++;
    }

    private static void CheckMetadata(Recovered_PlayerChild910d0 owner)
    {
        Check(owner.SourceEntry == 0xbcd1fc, "exact source constructor address");
        Check(owner.SourcePlayerOffset == 0x910d0, "exact source parent placement offset");
        Check(owner.RepresentedExtent == 92, "represented extent is exactly 92");
        Check(owner.NativeSize is null, "native sizeof remains unknown");
        Check(owner.ProvedClassName is null, "original class name remains unproved");
        Check(owner.SourceCleanupEntry is null, "no invented source cleanup entry");
    }

    private static void CheckPrefix(Recovered_PlayerChild910d0 owner, int prefix, byte[]? actual)
    {
        CheckLifetime(owner, "Constructing", actual is not null, prefix, 0);
        Check(!owner.SourceConstructionCompleted, "construction prefix is not published");
        Check(owner.SourceWritesCompleted == (prefix == 5), "source completion reflects five completed actual writes");
        CheckHistory(owner, prefix);
        CheckSummary(owner, 0, 0, 0, false);
        int known = 0;
        for (int offset = 0; offset < 96; offset++)
        {
            bool expectedKnown = IsKnown(prefix, offset);
            CheckByte(owner.New_TestObserveRelativeByte(offset), expectedKnown, 0, $"prefix {prefix} observation {offset}");
            if (expectedKnown) known++;
        }
        Check(known == KnownCount(prefix), "prefix has precisely the proved number of known bytes");
        CheckByte(owner.New_TestObserveRelativeByte(int.MaxValue), false, 0, "far relative byte remains unknown");
        if (actual is not null)
        {
            Check(ReferenceEquals(actual, owner.New_TestBacking), "prefix inspection uses actual owner backing");
            CheckActualPrefix(actual, prefix, "poisoned prefix");
        }
        ExpectClosed(() => owner.ObserveRelativeByte(0), "public observation cannot escape unfinished construction");
        ExpectClosed(() => owner.CopyByteObservations(), "public snapshot cannot escape unfinished construction");
    }

    private static void CheckActualPrefix(byte[] actual, int prefix, string label)
    {
        Check(actual.Length == Extent, label + " exact backing extent");
        for (int offset = 0; offset < Extent; offset++)
        {
            Check(actual[offset] == (IsKnown(prefix, offset) ? (byte)0 : Poison), $"{label}: actual byte {offset} after source prefix {prefix}");
        }
    }

    private static void CheckLiveBytes(Recovered_PlayerChild910d0 owner)
    {
        var observations = owner.CopyByteObservations();
        Check(observations.Length == Extent, "copied observations contain only represented bytes");
        for (int offset = 0; offset < Extent; offset++)
        {
            CheckByte(owner.ObserveRelativeByte(offset), true, 0, $"live known byte {offset}");
            CheckByte(observations[offset], true, 0, $"copied known byte {offset}");
        }
        for (int offset = 92; offset < 96; offset++)
        {
            CheckByte(owner.ObserveRelativeByte(offset), false, 0, $"placement gap byte {offset} is unknown");
        }
        CheckByte(owner.ObserveRelativeByte(int.MaxValue), false, 0, "unrepresented far offset is unknown");
        Expect<ArgumentOutOfRangeException>(() => owner.ObserveRelativeByte(-1), "negative relative byte is rejected");
        var view = owner.BorrowView();
        Expect<ArgumentOutOfRangeException>(() => view.ObserveRelativeByte(-1), "view rejects negative relative byte");
    }

    private static void CheckHistory(Recovered_PlayerChild910d0 owner, int prefix)
    {
        var records = owner.CopyConstructionWrites();
        Check(records.Length == prefix, "source history contains exactly the completed writes");
        for (int index = 0; index < prefix; index++)
        {
            var expected = Writes[index];
            Check(records[index].Site == expected.Site, $"source write {index} exact site");
            Check(records[index].Offset == expected.Offset, $"source write {index} exact relative offset and order");
            Check(records[index].Width == expected.Width, $"source write {index} exact width");
            Check(records[index].Value == 0, $"source write {index} exact zero value");
        }
    }

    private static void CheckLifetime(Recovered_PlayerChild910d0 owner, string stage, bool holdsStorage, int prefix, int attempts)
    {
        var state = owner.ObserveLifetime();
        Check(state.Stage.ToString() == stage, $"lifetime stage {stage}");
        Check(state.HoldsStorage == holdsStorage, "lifetime actual storage ownership");
        Check(state.CompletedSourceWrites == prefix, "lifetime exact completed source-write count");
        Check(state.CleanupAttempts == attempts, "lifetime exact NEW cleanup attempt count");
    }

    private static void CheckSummary(Recovered_PlayerChild910d0 owner, int reads, int cleared, int dropped, bool rollback)
    {
        var summary = owner.CopyCleanupSummary();
        Check(summary.SourceCleanupBehavior.ToString() == "Unknown", "original cleanup remains Unknown");
        Check(!summary.SourceCleanupExecuted, "original cleanup is never executed or credited");
        Check(summary.NewGuardReadBytes == reads, "latest NEW attempt counts actual guard reads in source-write order");
        Check(summary.NewClearedBytes == cleared, "latest NEW attempt counts actually cleared managed bytes");
        Check(summary.NewDroppedReferences == dropped, "latest NEW attempt counts actual managed reference releases");
        Check(summary.NewConstructionRollback == rollback, "NEW rollback is distinguished from direct cleanup");
    }

    private static void CheckCleanupJson(Recovered_PlayerChild910d0 owner)
    {
        using JsonDocument document = JsonDocument.Parse(JsonSerializer.Serialize(owner.CopyCleanupSummary()));
        JsonElement root = document.RootElement;
        JsonElement behavior = root.GetProperty("SourceCleanupBehavior");
        Check(behavior.ValueKind == JsonValueKind.String && behavior.GetString() == "Unknown", "serialized source cleanup knowledge is the string Unknown, never numeric zero");
        Check(root.GetProperty("SourceCleanupExecuted").ValueKind == JsonValueKind.False, "serialized summary never claims source cleanup execution");
        foreach (JsonProperty property in root.EnumerateObject())
        {
            Check(!property.Name.StartsWith("Source", StringComparison.Ordinal) || property.Name is "SourceCleanupBehavior" or "SourceCleanupExecuted", "summary does not invent source cleanup operation counters");
        }
    }

    private static void CheckByte(Recovered_Player910d0Byte observation, bool known, byte value, string label)
    {
        Check(observation.Kind.ToString() == (known ? "Scalar" : "Unknown"), label + " knownness");
        Check(known ? observation.Value == value : observation.Value is null, label + " nullable byte value");
    }

    private static void AssertClosed(Recovered_PlayerChild910d0 owner)
    {
        ExpectClosed(() => owner.ObserveRelativeByte(0), "non-live owner rejects byte access");
        ExpectClosed(() => owner.CopyByteObservations(), "non-live owner rejects byte snapshots");
        ExpectClosed(() => owner.BorrowView(), "non-live owner rejects new borrowed views");
    }

    private static bool IsKnown(int prefix, int offset)
    {
        for (int index = 0; index < prefix; index++)
        {
            if (offset >= Writes[index].Offset && offset < Writes[index].Offset + Writes[index].Width) return true;
        }
        return false;
    }

    private static int KnownCount(int prefix)
    {
        int count = 0;
        for (int index = 0; index < prefix; index++) count += Writes[index].Width;
        return count;
    }

    private static int GuardOrdinal(int offset)
    {
        int reads = 0;
        foreach (var write in Writes)
        {
            for (int relative = write.Offset; relative < write.Offset + write.Width; relative++)
            {
                reads++;
                if (relative == offset) return reads;
            }
        }
        Fail("guard ordinal requires a represented offset");
        return 0;
    }

    private static byte[] RequireBacking(Recovered_PlayerChild910d0 owner, string label)
    {
        Check(owner.New_TestBacking is not null, label + " actual storage exists");
        byte[] actual = owner.New_TestBacking!;
        Check(actual.Length == Extent, label + " actual storage has exact represented extent");
        return actual;
    }

    private static void ExpectClosed(Action action, string label) => Expect<InvalidOperationException>(action, label);

    private static T Expect<T>(Action action, string label) where T : Exception
    {
        Exception caught = Capture(action);
        Check(caught is T, $"{label}: expected {typeof(T).Name}, received {caught.GetType().Name}");
        return (T)caught;
    }

    private static Exception Capture(Action action)
    {
        try
        {
            action();
        }
        catch (Exception error)
        {
            return error;
        }
        Fail("expected an exception");
        throw new Exception("FAIL: unreachable after missing exception");
    }

    private static void Check(bool condition, string message)
    {
        assertions++;
        if (!condition) Fail(message);
    }

    private static Exception? FindExplicitFailure(Exception error)
    {
        if (error.GetType() == typeof(Exception) && error.Message.StartsWith("FAIL: ", StringComparison.Ordinal)) return error;
        if (error is AggregateException aggregate)
        {
            foreach (Exception nested in aggregate.InnerExceptions)
            {
                Exception? found = FindExplicitFailure(nested);
                if (found is not null) return found;
            }
        }
        else if (error.InnerException is not null)
        {
            return FindExplicitFailure(error.InnerException);
        }
        return null;
    }

    private static void Fail(string message) => throw new Exception("FAIL: " + message);
}
