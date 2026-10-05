using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using M = Jianxia2.Server.GS.Actors.Recovered_PlayerChild91130;
using P = Jianxia2.Server.GS.Actors.New_Player91130Point;
using H = Jianxia2.Server.GS.Actors.Recovered_FreshVectorHeader;

internal static class Program
{
    private sealed class AssertionFailure(string message) : Exception("FAIL: " + message);
    private sealed class InjectedFault(string message) : Exception(message);
    private static int assertions, boundedFailureCases, constructionBoundaries, cleanupBoundaries;
    private static int rollbackFailureCases, actualHeaderPoisonCases, changingReadCases;
    // Independent literal transcription of the accepted original-byte contract.
    private static readonly (int Site, int Offset, int Width)[] Writes =
        [(0x4fa220, 0, 8), (0x4fa22b, 8, 8), (0x4fa237, 16, 8)];
    private static readonly (int Site, int Offset, int Width)[] Reads =
        [(0x4f44e0, 8, 8), (0x4f44e8, 0, 8), (0x4f6b1b, 16, 8), (0x4f6b26, 0, 8), (0x4f6b3d, 0, 8)];
    private static readonly (P Point, int Index)[] ConstructionPoints =
        [(P.BeforeHeaderConstruction, 0), (P.AfterHeaderConstruction, 0), (P.BeforePublication, 0)];
    private static readonly (P Point, int Index)[] CleanupPoints =
        [(P.SourceCleanupRead, 0), (P.SourceCleanupRead, 1), (P.SourceCleanupRead, 2),
         (P.SourceCleanupRead, 3), (P.SourceCleanupRead, 4), (P.SourceNullBranch, 0), (P.BeforeManagedDrop, 0)];

    private static void Check([DoesNotReturnIf(false)] bool condition, string message)
    { assertions++; if (!condition) throw new AssertionFailure(message); }

    // An unexpected exception propagates as itself. Environment errors must never become test FAILs.
    private static T Throws<T>(Action action, string message) where T : Exception
    {
        try { action(); }
        catch (T error) { assertions++; return error; }
        throw new AssertionFailure("missing " + typeof(T).Name + ": " + message);
    }

    private static bool IsExplicitFailure(Exception error) => error is AssertionFailure ||
        (error is AggregateException aggregate && aggregate.InnerExceptions.Any(IsExplicitFailure)) ||
        (error.InnerException is not null && IsExplicitFailure(error.InnerException));

    private static M Fresh() => M.Recovered_ConstructAt4f44a4();
    private static H Header(M member)
    {
        var header = member.New_TestHeader;
        Check(header is not null, "the actual held header is available to the test assembly");
        return header;
    }

    // Deliberately test-only mutation of the real shared header; never substitute a fake header.
    private static void SetPointer(H header, int offset, object? value)
    {
        string property = offset switch { 0 => "PointerAt00", 8 => "PointerAt08", 16 => "PointerAt10", _ => throw new ArgumentOutOfRangeException(nameof(offset)) };
        var field = typeof(H).GetField("<" + property + ">k__BackingField", BindingFlags.Instance | BindingFlags.NonPublic);
        Check(field is not null, "actual auto-property backing field exists: " + property);
        field.SetValue(header, value);
    }

    private static void CheckHeaderNull(H header, string context) => Check(
        header.PointerAt00 is null && header.PointerAt08 is null && header.PointerAt10 is null, context + ": all actual words null");

    private static void CheckWrites(M member, int count, string context)
    {
        var actual = member.CopyConstructionWrites();
        Check(actual.Length == count, context + ": completed source write count");
        for (int i = 0; i < count; i++)
            Check((actual[i].Site, actual[i].Offset, actual[i].Width) == Writes[i] && actual[i].Value == 0,
                context + ": original source write " + i);
        Check(member.SourceWritesCompleted == (count == 3), context + ": source writes completed flag");
        Check(member.ObserveLifetime().CompletedSourceWrites == count, context + ": lifetime write count agrees");
    }

    private static void CheckReads(M member, string[] kinds, string context)
    {
        var actual = member.CopyLatestSourceCleanupReads();
        Check(actual.Length == kinds.Length, context + ": source read prefix count");
        Check(member.CopyCleanupSummary().SourceReadCount == actual.Length, context + ": summary counts only source reads");
        for (int i = 0; i < actual.Length; i++)
        {
            Check((actual[i].Site, actual[i].Offset, actual[i].Width) == Reads[i], context + ": source read position " + i);
            Check(actual[i].Kind.ToString() == kinds[i], context + ": actual source read kind " + i);
            Check(kinds[i] == "Null" ? actual[i].Value == 0 : actual[i].Value is null, context + ": no invented opaque pointer value " + i);
        }
    }

    private static void CheckNullReads(M member, int count, string context) => CheckReads(member, Enumerable.Repeat("Null", count).ToArray(), context);

    private static void CheckClosed(M member, Action observeView, Action copyView)
    {
        Throws<ObjectDisposedException>(() => member.ObserveRelativeByte(0), "direct byte observation closed");
        Throws<ObjectDisposedException>(() => member.CopyByteObservations(), "direct bulk observation closed");
        Throws<ObjectDisposedException>(() => member.BorrowView(), "new borrow closed");
        Throws<ObjectDisposedException>(observeView, "retained byte view closed");
        Throws<ObjectDisposedException>(copyView, "retained bulk view closed");
    }

    private static void CheckReleased(M member, int writes, int attempts, bool rollback)
    {
        var life = member.ObserveLifetime(); var summary = member.CopyCleanupSummary();
        Check(life.Stage.ToString() == "Disposed" && !life.HoldsHeader && life.CompletedSourceWrites == writes && life.CleanupAttempts == attempts,
            "disposed lifetime reports actual final ownership");
        Check(member.New_TestHeader is null, "NEW drop releases only held managed header reference");
        for (int offset = 0; offset < 24; offset++)
            Check(member.New_TestObserveRelativeByte(offset).Kind.ToString() == "Unknown" && member.New_TestObserveRelativeByte(offset).Value is null,
                "released owner has no fabricated residual known byte " + offset);
        CheckWrites(member, writes, "retained construction provenance");
        Check(summary.NewDroppedReferences == (writes == 3 ? 1 : 0) && summary.NewConstructionRollback == rollback, "NEW release and rollback labels are explicit");
        Check(summary.Refusal.ToString() == "None" && summary.UnrecoveredCallSite is null && summary.UnrecoveredCallTarget is null, "successful release has no excluded edge");
        CheckNullReads(member, writes == 3 ? 5 : 0, "successful release");
        if (writes == 3)
        {
            Check(summary.SourceNullBranch is { } branch && branch.Site == 0x4f6e63 && branch.Taken, "source last-begin null branch took original JE");
            Check(summary.SourceCapacityCount == 0 && summary.SourceFreshPathCompleted && summary.NewGuardReadCount == 3, "source count/fresh path and separate NEW three-read guard");
        }
        else
        {
            Check(summary.SourceNullBranch is null && summary.SourceCapacityCount is null && !summary.SourceFreshPathCompleted && summary.NewGuardReadCount == 0,
                "no header means no fabricated source reads, branch, count or fresh path");
        }
        var reads = member.CopyLatestSourceCleanupReads(); var before = member.CopyCleanupSummary();
        member.Dispose(); member.Dispose();
        Check(member.ObserveLifetime() == life && member.CopyCleanupSummary() == before && member.CopyLatestSourceCleanupReads().SequenceEqual(reads), "repeated disposal is inert");
    }

    private static void EvidenceAndPublicSurface()
    {
        using var contract = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "contract.json")));
        var evidence = contract.RootElement;
        Check(evidence.GetProperty("authority").GetString() == "STATIC_CONSTRUCTION_AND_RETURNING_FRESH_CLEANUP_ONLY" &&
            evidence.GetProperty("elfSha256").GetString() == "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf", "independent contract authority and approved ELF pin");
        Check(evidence.GetProperty("sourceEntry").GetInt32() == 0x4f44a4 && evidence.GetProperty("sourceCleanupEntry").GetInt32() == 0x4f44be &&
            evidence.GetProperty("sourcePlayerOffset").GetInt32() == 0x91130 && evidence.GetProperty("representedExtent").GetInt32() == 24, "independent placement and entry identity");
        Check(evidence.GetProperty("nativeSize").ValueKind == JsonValueKind.Null && evidence.GetProperty("provedClassName").ValueKind == JsonValueKind.Null &&
            evidence.GetProperty("provedElementType").ValueKind == JsonValueKind.Null && evidence.GetProperty("unknownPlacementRanges")[0].EnumerateArray().Select(x => x.GetInt32()).SequenceEqual(new[] { 24, 40 }),
            "copied evidence leaves source name, element type, native size and placement gap unknown");
        Check(evidence.GetProperty("constructorWrites").EnumerateArray().Select(x => (x.GetProperty("site").GetInt32(), x.GetProperty("offset").GetInt32(), x.GetProperty("width").GetInt32())).SequenceEqual(Writes), "independent constructor source positions");
        Check(evidence.GetProperty("cleanupReads").EnumerateArray().Select(x => (x.GetProperty("site").GetInt32(), x.GetProperty("offset").GetInt32(), x.GetProperty("width").GetInt32())).SequenceEqual(Reads), "independent five source cleanup positions");
        Check(evidence.GetProperty("constructorFunctionOrder").GetArrayLength() == 5 && evidence.GetProperty("constructorInstructionCount").GetInt32() == 47 &&
            evidence.GetProperty("cleanupFunctionOrder").GetArrayLength() == 10 && evidence.GetProperty("cleanupInstructionCount").GetInt32() == 127, "complete source closures stay distinct");
        Check(evidence.GetProperty("cleanupWrites").GetArrayLength() == 0 && evidence.GetProperty("freshAllocationReleaseCalls").GetInt32() == 0 &&
            evidence.GetProperty("freshExternalHostCalls").GetInt32() == 0, "fresh source route has no mutation or native release");
        Check(evidence.GetProperty("nonfreshFirstExcludedCall").EnumerateArray().Select(x => x.GetInt32()).SequenceEqual(new[] { 0x4f6e77, 0x4fa3ec }), "first excluded native edge is fixed");
        var limits = evidence.GetProperty("limits");
        Check(limits.GetProperty("independentUnresolvedBefore").GetInt32() == 15 && limits.GetProperty("independentUnresolvedAfter").GetInt32() == 15 &&
            limits.GetProperty("prior910d0CleanupKnowledge").GetString() == "Unknown" && !limits.GetProperty("fixed46Modified").GetBoolean(), "inventory and earlier cleanup boundary remain unexpanded");
        Check(evidence.GetProperty("nextBoundary").GetProperty("playerOffset").GetInt32() == 0x91158 && !evidence.GetProperty("nextBoundary").GetProperty("followed").GetBoolean(), "next member is still excluded");
        using var spans = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "function-spans.json")));
        int total = 0;
        foreach (var span in spans.RootElement.EnumerateArray())
        {
            var bytes = Convert.FromHexString(span.GetProperty("hex").GetString()!); total += bytes.Length;
            Check(bytes.Length == span.GetProperty("endExclusive").GetInt32() - span.GetProperty("start").GetInt32() &&
                Convert.ToHexString(SHA256.HashData(bytes)).Equals(span.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase), "copied complete FDE byte span and hash");
            Check(span.GetProperty("exactSymbols").GetArrayLength() == 0, "no source class or element identity inferred from nearby symbols");
        }
        Check(spans.RootElement.GetArrayLength() == 15 && total == 604, "all fifteen exact member FDEs retained");
        var factories = typeof(M).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly).Where(x => !x.IsSpecialName).ToArray();
        Check(factories.Length == 1 && factories[0].Name == "Recovered_ConstructAt4f44a4" && factories[0].ReturnType == typeof(M) && factories[0].GetParameters().Length == 0, "one fixed public factory only");
        Check(typeof(M).GetConstructors().Length == 0 && typeof(M).GetFields(BindingFlags.Instance | BindingFlags.Public).Length == 0, "no public arbitrary construction or callback fields");
        Check(Enum.GetNames<Recovered_Player91130ByteKind>().SequenceEqual(new[] { "Unknown", "Scalar" }) &&
            Enum.GetNames<Recovered_Player91130ReadKind>().SequenceEqual(new[] { "Null", "Other" }), "byte and pointer observations do not invent opaque native values");
        Check(!typeof(M).Assembly.GetExportedTypes().SelectMany(x => x.GetMembers()).Any(x => x.Name.Contains("Ready", StringComparison.OrdinalIgnoreCase)), "no fabricated Player-ready facade");
        var standalone = H.Recovered_ConstructAt4f6aee();
        Check(standalone.SourceConstructorEntry == 0x4f6aee, "exact newly admitted fixed shared-header source entry");
        CheckHeaderNull(standalone, "fixed shared header");
        Check(H.Recovered_ConstructAt4f501a().SourceConstructorEntry == 0x4f501a && H.Recovered_ConstructAt4f4032().SourceConstructorEntry == 0x4f4032,
            "existing factories retain their original identities");
    }

    private static void ActualHeaderAndConstructionPrefixes()
    {
        var calls = new List<(P, int)>(); H? exact = null;
        var member = M.New_TestConstruct((owner, point, index) =>
        {
            calls.Add((point, index));
            Check(owner.ObserveLifetime().Stage.ToString() == "Constructing", "all constructor hooks occur before publication");
            int completed = point == P.BeforeHeaderConstruction ? 0 : 3;
            CheckWrites(owner, completed, "constructor point " + point);
            Check(!owner.SourceConstructionCompleted, "outer source publication is incomplete at constructor hooks");
            Check(owner.CopyLatestSourceCleanupReads().Length == 0 && owner.ObserveLifetime().CleanupAttempts == 0, "constructor does not invent cleanup observations");
            Check(owner.ObserveLifetime().HoldsHeader == (completed == 3), "header ownership begins only after actual factory return");
            for (int offset = 0; offset < 40; offset++)
            {
                var value = owner.New_TestObserveRelativeByte(offset);
                Check(completed == 3 && offset < 24 ? value.Kind.ToString() == "Scalar" && value.Value == 0 : value.Kind.ToString() == "Unknown" && value.Value is null,
                    "partial source knownness at " + point + "/" + offset);
            }
            Throws<InvalidOperationException>(() => owner.BorrowView(), "construction cannot publish a view");
            if (completed == 0) Check(owner.New_TestHeader is null, "no actual header before factory");
            else
            {
                var current = Header(owner);
                Check(current.SourceConstructorEntry == 0x4f6aee, "held header retains actual fixed factory source identity");
                CheckHeaderNull(current, "construction actual header");
                if (exact is null) exact = current;
                else Check(ReferenceEquals(exact, current), "same returned header remains held through publication");
            }
        });
        Check(calls.SequenceEqual(ConstructionPoints), "exact three public-construction instrumentation boundaries");
        Check(ReferenceEquals(exact, Header(member)) && member.SourceConstructionCompleted, "publication keeps exact observed factory-returned header");
        member.Fault = null; // This observer covers construction only; cleanup hooks are tested separately.
        member.Dispose(); CheckReleased(member, 3, 1, false); CheckHeaderNull(exact!, "external header after NEW reference drop");
    }

    private static void NormalBytesViewsAndSnapshots()
    {
        var member = Fresh(); var view = member.BorrowView(); var header = Header(member);
        Check(member.SourceEntry == 0x4f44a4 && member.SourceHeaderConstructorEntry == 0x4f6aee && member.SourceCleanupEntry == 0x4f44be &&
            member.SourcePlayerOffset == 0x91130 && member.RepresentedExtent == 24 && member.NativeSize is null && member.ProvedClassName is null && member.ProvedElementType is null,
            "source identities, extent and unknown name/type/size are separate");
        Check(member.SourceConstructionCompleted && member.SourceWritesCompleted && member.ObserveLifetime().Stage.ToString() == "Live" &&
            member.ObserveLifetime().HoldsHeader && member.ObserveLifetime().CleanupAttempts == 0, "fresh owner is live with no cleanup attempts");
        var beforeCleanup = member.CopyCleanupSummary();
        Check(beforeCleanup.SourceReadCount == 0 && beforeCleanup.SourceNullBranch is null && beforeCleanup.SourceCapacityCount is null &&
            !beforeCleanup.SourceFreshPathCompleted && beforeCleanup.NewGuardReadCount == 0 && beforeCleanup.NewDroppedReferences == 0 && !beforeCleanup.NewConstructionRollback,
            "construction does not prefill future cleanup observations");
        CheckWrites(member, 3, "fresh member");
        var original = member.CopyByteObservations();
        Check(original.Length == 24 && original.All(x => x.Kind.ToString() == "Scalar" && x.Value == 0), "only twenty-four zero bytes are represented");
        Check(view.CopyByteObservations().SequenceEqual(original), "view bulk observations use real owner");
        for (int i = 0; i < 40; i++)
        {
            var actual = member.ObserveRelativeByte(i);
            Check(i < 24 ? actual.Kind.ToString() == "Scalar" && actual.Value == 0 : actual.Kind.ToString() == "Unknown" && actual.Value is null, "fresh bytes and unallocated placement gap " + i);
            Check(view.ObserveRelativeByte(i) == actual, "same live view byte " + i);
        }
        Check(member.ObserveRelativeByte(int.MaxValue).Kind.ToString() == "Unknown" && view.ObserveRelativeByte(int.MaxValue).Value is null, "arbitrary positive out-of-extent stays unknown");
        foreach (int offset in new[] { -1, int.MinValue })
        {
            Throws<ArgumentOutOfRangeException>(() => member.ObserveRelativeByte(offset), "negative direct offset");
            Throws<ArgumentOutOfRangeException>(() => view.ObserveRelativeByte(offset), "negative view offset");
        }
        var byteCopy = member.CopyByteObservations(); byteCopy[0] = default;
        var viewCopy = view.CopyByteObservations(); viewCopy[8] = default;
        Check(member.CopyByteObservations().SequenceEqual(original), "direct and view arrays are detached snapshots");
        var writeCopy = member.CopyConstructionWrites(); writeCopy[0] = default; CheckWrites(member, 3, "defensive write journal");
        var other = Fresh(); Check(!ReferenceEquals(Header(other), header), "independent owners hold distinct header objects"); other.Dispose();
        member.Dispose(); CheckReleased(member, 3, 1, false);
        CheckClosed(member, () => view.ObserveRelativeByte(0), () => view.CopyByteObservations());
        CheckHeaderNull(header, "drop does not mutate external shared header");
        Check(original.All(x => x.Kind.ToString() == "Scalar" && x.Value == 0), "prior byte snapshot survives release");
        var reads = member.CopyLatestSourceCleanupReads(); reads[0] = default; CheckNullReads(member, 5, "defensive cleanup journal");
    }

    private static void ExactFreshCleanupHooks()
    {
        var member = Fresh(); var view = member.BorrowView(); var header = Header(member); var calls = new List<(P, int)>();
        member.Fault = (owner, point, index) =>
        {
            calls.Add((point, index));
            Check(ReferenceEquals(owner, member) && ReferenceEquals(owner.New_TestHeader, header), "all cleanup instrumentation sees same real owner/header");
            Check(owner.ObserveLifetime().Stage.ToString() == "CleanupIncomplete" && owner.ObserveLifetime().HoldsHeader, "views close before cleanup runs while header stays held");
            CheckClosed(owner, () => view.ObserveRelativeByte(0), () => view.CopyByteObservations());
            int readCount = point == P.SourceCleanupRead ? index + 1 : 5;
            CheckNullReads(owner, readCount, "after-actual-read hook");
            var summary = owner.CopyCleanupSummary();
            Check(summary.NewDroppedReferences == 0, "managed drop has not occurred at any cleanup hook");
            if (point == P.SourceCleanupRead) Check(summary.SourceNullBranch is null && summary.NewGuardReadCount == 0 && !summary.SourceFreshPathCompleted, "read hooks precede source branch and NEW guard");
            else Check(summary.SourceNullBranch is { } branch && branch.Site == 0x4f6e63 && branch.Taken, "branch hook runs after branch is recorded");
            if (point == P.SourceNullBranch) Check(summary.NewGuardReadCount == 0 && !summary.SourceFreshPathCompleted, "null-branch callback precedes NEW guard and complete fresh path");
            if (point == P.BeforeManagedDrop) Check(summary.NewGuardReadCount == 3 && summary.SourceFreshPathCompleted, "NEW drop callback follows full fresh cleanup proof");
        };
        member.Dispose();
        Check(calls.SequenceEqual(CleanupPoints), "exact five read, one branch and one managed-drop hooks");
        CheckReleased(member, 3, 1, false); CheckHeaderNull(header, "source fresh cleanup performs no header writes");
    }

    private static void EveryConstructionFailure()
    {
        foreach (var selected in ConstructionPoints)
        {
            M? captured = null; H? actual = null; var fault = new InjectedFault("constructor " + selected.Point);
            var cleanupCalls = new List<(P, int)>();
            var error = Throws<InjectedFault>(() => M.New_TestConstruct((owner, point, index) =>
            {
                if ((point, index) == selected) { captured = owner; actual = owner.New_TestHeader; throw fault; }
                if (CleanupPoints.Contains((point, index))) cleanupCalls.Add((point, index));
            }), "all three construction failure points");
            constructionBoundaries++; boundedFailureCases++;
            Check(ReferenceEquals(error, fault) && captured is not null, "successful NEW rollback preserves exact original operation error");
            int writes = selected.Point == P.BeforeHeaderConstruction ? 0 : 3;
            CheckReleased(captured, writes, 1, true);
            Check(!captured.SourceConstructionCompleted, "failed publication never reports source construction complete");
            Check(cleanupCalls.SequenceEqual(writes == 3 ? CleanupPoints : []), "partial constructor rollback executes only available source cleanup");
            if (actual is not null) CheckHeaderNull(actual, "NEW rollback reference drop leaves original header unchanged");
        }
    }

    private static void EveryCleanupFailureAndRetry()
    {
        foreach (var selected in CleanupPoints)
        {
            var member = Fresh(); var view = member.BorrowView(); var header = Header(member); var fault = new InjectedFault("cleanup " + selected);
            member.Fault = (_, point, index) => { if ((point, index) == selected) throw fault; };
            var error = Throws<InjectedFault>(member.Dispose, "cleanup callback failure");
            cleanupBoundaries++; boundedFailureCases++;
            Check(ReferenceEquals(error, fault), "direct cleanup rethrows exact injected operation error");
            Check(member.ObserveLifetime().Stage.ToString() == "CleanupIncomplete" && member.ObserveLifetime().HoldsHeader && member.ObserveLifetime().CleanupAttempts == 1 &&
                ReferenceEquals(header, member.New_TestHeader), "failed direct cleanup retains exact caller-owned header");
            CheckClosed(member, () => view.ObserveRelativeByte(0), () => view.CopyByteObservations());
            int count = selected.Point == P.SourceCleanupRead ? selected.Index + 1 : 5;
            CheckNullReads(member, count, "failed attempt preserves executed read prefix");
            var oldReads = member.CopyLatestSourceCleanupReads(); var oldSummary = member.CopyCleanupSummary();
            Check(oldSummary.NewDroppedReferences == 0 && !oldSummary.NewConstructionRollback && oldSummary.Refusal.ToString() == "None", "callback failure does not become a native refusal or managed drop");
            Check(selected.Point == P.SourceCleanupRead ? oldSummary.SourceNullBranch is null : oldSummary.SourceNullBranch is { Taken: true }, "only reached branch is recorded");
            Check(oldSummary.SourceFreshPathCompleted == (selected.Point == P.BeforeManagedDrop) && oldSummary.NewGuardReadCount == (selected.Point == P.BeforeManagedDrop ? 3 : 0), "full fresh-path completion is retained at pre-drop failure");
            member.Fault = null; member.Dispose(); CheckReleased(member, 3, 2, false);
            Check(oldReads.Length == count && oldReads.All(x => x.Kind.ToString() == "Null" && x.Value == 0) && oldSummary.NewDroppedReferences == 0,
                "prior attempt snapshots remain immutable when retry resets latest state");
            CheckHeaderNull(header, "retry never repairs or mutates header");
        }
    }

    private static void RealPoisonAndBranchDistinction()
    {
        foreach (int offset in new[] { 0, 8, 16 })
        {
            var member = Fresh(); var view = member.BorrowView(); var header = Header(member); var marker = new object();
            SetPointer(header, offset, marker); actualHeaderPoisonCases++;
            var bytes = member.CopyByteObservations();
            for (int i = 0; i < 24; i++)
                Check(i >= offset && i < offset + 8 ? bytes[i].Kind.ToString() == "Unknown" && bytes[i].Value is null : bytes[i].Kind.ToString() == "Scalar" && bytes[i].Value == 0,
                    "opaque actual pointer is unknown bytes only at poisoned word " + offset + "/" + i);
            Check(view.CopyByteObservations().SequenceEqual(bytes), "view observes actual poisoned shared header");
            Throws<InvalidOperationException>(member.Dispose, "out-of-domain actual header refusal"); boundedFailureCases++;
            string[] kinds = offset switch { 0 => ["Null", "Other", "Null", "Other", "Other"], 8 => ["Other", "Null", "Null", "Null", "Null"], _ => ["Null", "Null", "Other", "Null", "Null"] };
            CheckReads(member, kinds, "poisoned source values");
            var summary = member.CopyCleanupSummary();
            Check(summary.SourceNullBranch is { } branch && branch.Site == 0x4f6e63 && branch.Taken == (offset != 0), "source last begin determines real null branch");
            Check(summary.SourceCapacityCount == (offset == 8 ? (long?)0 : null), "unknown capacity difference is never coerced to zero");
            Check(summary.Refusal.ToString() == (offset == 0 ? "UnrecoveredNonNullRelease" : "NewFreshDomain"), "source excluded-edge and NEW fresh-domain refusals are distinct");
            Check(summary.NewGuardReadCount == (offset == 0 ? 0 : 3) && !summary.SourceFreshPathCompleted && summary.NewDroppedReferences == 0, "source nonnull edge precedes NEW guard and preserves owner");
            Check(offset == 0 ? summary.UnrecoveredCallSite == 0x4f6e77 && summary.UnrecoveredCallTarget == 0x4fa3ec : summary.UnrecoveredCallSite is null && summary.UnrecoveredCallTarget is null, "only source nonnull-begin refusal names original excluded call");
            Check(ReferenceEquals(header, member.New_TestHeader) && member.ObserveLifetime().Stage.ToString() == "CleanupIncomplete", "same poisoned header remains owned");
            CheckClosed(member, () => view.ObserveRelativeByte(0), () => view.CopyByteObservations());
            var snapshot = member.CopyLatestSourceCleanupReads();
            Throws<InvalidOperationException>(member.Dispose, "retry without test repair remains rejected"); boundedFailureCases++;
            Check(ReferenceEquals(header, member.New_TestHeader) && member.ObserveLifetime().CleanupAttempts == 2 && member.CopyLatestSourceCleanupReads().SequenceEqual(snapshot), "production never automatically repairs real poison");
            SetPointer(header, offset, null); member.Dispose(); CheckReleased(member, 3, 3, false);
            Check(snapshot.Select(x => x.Kind.ToString()).SequenceEqual(kinds), "prior poisoned read snapshot survives repaired retry");
        }
    }

    private static void ChangingActualBeginBetweenReads()
    {
        // Each case mutates only the actual +0 backing field at an AFTER-read hook.
        // The final source read controls JE, while all captures/current words constrain NEW freshness.
        (int ChangeAfter, bool StartOther, int? RestoreAfter, string[] Kinds, bool Taken, string Refusal, long? Count)[] cases =
        [
            (1, false, null, ["Null", "Null", "Null", "Other", "Other"], false, "UnrecoveredNonNullRelease", null),
            (3, true, null, ["Null", "Other", "Null", "Other", "Null"], true, "NewFreshDomain", null),
            (3, false, null, ["Null", "Null", "Null", "Null", "Other"], false, "UnrecoveredNonNullRelease", 0),
            (1, true, null, ["Null", "Other", "Null", "Null", "Null"], true, "NewFreshDomain", 0),
            (1, false, 3, ["Null", "Null", "Null", "Other", "Null"], true, "NewFreshDomain", null),
            (4, true, null, ["Null", "Other", "Null", "Other", "Other"], false, "UnrecoveredNonNullRelease", null),
            (4, false, null, ["Null", "Null", "Null", "Null", "Null"], true, "NewFreshDomain", 0)
        ];
        foreach (var probe in cases)
        {
            var member = Fresh(); var header = Header(member); var marker = new object();
            if (probe.StartOther) SetPointer(header, 0, marker);
            member.Fault = (_, point, index) =>
            {
                if (point != P.SourceCleanupRead) return;
                if (index == probe.ChangeAfter) SetPointer(header, 0, probe.StartOther ? null : marker);
                if (index == probe.RestoreAfter) SetPointer(header, 0, null);
            };
            Throws<InvalidOperationException>(member.Dispose, "changing real begin still refuses unsupported route"); boundedFailureCases++; changingReadCases++;
            CheckReads(member, probe.Kinds, "each source read captures current actual begin");
            var summary = member.CopyCleanupSummary();
            Check(summary.SourceNullBranch is { } branch && branch.Site == 0x4f6e63 && branch.Taken == probe.Taken, "JE uses final captured begin independently of earlier reads");
            Check(summary.SourceCapacityCount == probe.Count && summary.Refusal.ToString() == probe.Refusal, "count uses actual capacity/difference captures and refusal uses final branch");
            Check(summary.NewGuardReadCount == (probe.Taken ? 3 : 0) && summary.NewDroppedReferences == 0 && ReferenceEquals(member.New_TestHeader, header), "temporal mutation retains same header with exact guard prefix");
            member.Fault = null; SetPointer(header, 0, null); member.Dispose(); CheckReleased(member, 3, 2, false);
        }
    }

    private static void NewGuardChecksCapturedAndCurrentWords()
    {
        foreach (int offset in new[] { 0, 8, 16 })
        {
            var member = Fresh(); var header = Header(member); var marker = new object();
            member.Fault = (_, point, _) => { if (point == P.SourceNullBranch) SetPointer(header, offset, marker); };
            Throws<InvalidOperationException>(member.Dispose, "current-word NEW guard detects post-branch mutation"); boundedFailureCases++; actualHeaderPoisonCases++;
            CheckNullReads(member, 5, "all captured source reads were null before NEW mutation");
            var summary = member.CopyCleanupSummary();
            Check(summary.SourceNullBranch is { Taken: true } && summary.SourceCapacityCount == 0 && summary.Refusal.ToString() == "NewFreshDomain" &&
                summary.UnrecoveredCallSite is null && summary.UnrecoveredCallTarget is null && summary.NewGuardReadCount == 3 && !summary.SourceFreshPathCompleted && summary.NewDroppedReferences == 0,
                "current-word poison is only NEW guard failure, never a rewritten native branch");
            Check(ReferenceEquals(header, member.New_TestHeader), "NEW guard refusal holds same original header");
            member.Fault = null; SetPointer(header, offset, null); member.Dispose(); CheckReleased(member, 3, 2, false);
        }
        // Earlier end/capacity captures remain relevant even if tests restore them before the branch.
        foreach (int offset in new[] { 8, 16 })
        {
            var member = Fresh(); var header = Header(member); SetPointer(header, offset, new object());
            int readIndex = offset == 8 ? 0 : 2;
            member.Fault = (_, point, index) => { if (point == P.SourceCleanupRead && index == readIndex) SetPointer(header, offset, null); };
            Throws<InvalidOperationException>(member.Dispose, "historical source capture cannot be discarded by current-word restoration"); boundedFailureCases++; changingReadCases++;
            var expected = Enumerable.Repeat("Null", 5).ToArray(); expected[readIndex] = "Other";
            CheckReads(member, expected, "captured nonnull end/capacity survives later restoration");
            var summary = member.CopyCleanupSummary();
            Check(summary.SourceNullBranch is { Taken: true } && summary.Refusal.ToString() == "NewFreshDomain" && summary.NewGuardReadCount == 3 &&
                summary.SourceCapacityCount == (offset == 8 ? (long?)0 : null) && summary.NewDroppedReferences == 0, "fresh guard requires every captured and every current word null");
            CheckHeaderNull(header, "test restoration does not erase captured nonnull source evidence");
            member.Fault = null; member.Dispose(); CheckReleased(member, 3, 2, false);
        }
    }

    private static void EveryRetainedRollbackFailure()
    {
        foreach (var operationPoint in ConstructionPoints.Skip(1))
        foreach (var cleanupPoint in CleanupPoints)
        {
            M? captured = null; H? header = null;
            var operation = new InjectedFault("construction operation " + operationPoint.Point);
            var cleanup = new InjectedFault("rollback cleanup " + cleanupPoint);
            var error = Throws<AggregateException>(() => M.New_TestConstruct((owner, point, index) =>
            {
                if ((point, index) == operationPoint) { captured = owner; header = Header(owner); throw operation; }
                if ((point, index) == cleanupPoint) throw cleanup;
            }), "construction and rollback failures");
            boundedFailureCases++; rollbackFailureCases++;
            Check(error.InnerExceptions.Count == 2 && ReferenceEquals(error.InnerExceptions[0], operation) && error.InnerExceptions[1] is New_Player91130CleanupException,
                "operation is first and retaining cleanup wrapper is second");
            var keeper = (New_Player91130CleanupException)error.InnerExceptions[1];
            Check(captured is not null && ReferenceEquals(keeper.RetainedOwner, captured) && ReferenceEquals(keeper.InnerException, cleanup), "wrapper retains actual same owner and exact cleanup cause");
            Check(ReferenceEquals(captured.New_TestHeader, header) && captured.ObserveLifetime().Stage.ToString() == "CleanupIncomplete" && captured.ObserveLifetime().CleanupAttempts == 1,
                "rollback failure never substitutes owner or drops header");
            Check(!captured.SourceConstructionCompleted && captured.SourceWritesCompleted && captured.CopyCleanupSummary().NewConstructionRollback && captured.CopyCleanupSummary().NewDroppedReferences == 0,
                "failed unpublished owner distinguishes source writes from publication and NEW rollback");
            int count = cleanupPoint.Point == P.SourceCleanupRead ? cleanupPoint.Index + 1 : 5;
            CheckNullReads(captured, count, "retained rollback executed prefix");
            var prior = captured.CopyLatestSourceCleanupReads();
            var repeated = Throws<InjectedFault>(keeper.New_RetryCleanup, "unresolved cleanup callback still fails on retry"); boundedFailureCases++;
            Check(ReferenceEquals(keeper.RetainedOwner, captured) && ReferenceEquals(repeated, cleanup) && captured.ObserveLifetime().CleanupAttempts == 2 &&
                ReferenceEquals(captured.New_TestHeader, header), "retry failure retains same actual owner/header and rethrows exact cause");
            captured.Fault = null; keeper.New_RetryCleanup(); keeper.New_RetryCleanup();
            CheckReleased(captured, 3, 3, true);
            Check(prior.Length == count && prior.All(x => x.Kind.ToString() == "Null" && x.Value == 0), "rollback prior read snapshots survive all retries");
            CheckHeaderNull(header!, "retained-owner retry only drops reference");
        }
    }

    private static void RetainedRollbackActualPoison()
    {
        foreach (int offset in new[] { 0, 8, 16 })
        {
            M? captured = null; H? header = null; var operation = new InjectedFault("publication with actual header poison");
            var error = Throws<AggregateException>(() => M.New_TestConstruct((owner, point, _) =>
            {
                if (point != P.BeforePublication) return;
                captured = owner; header = Header(owner); SetPointer(header, offset, new object()); throw operation;
            }), "operation plus actual shared-header cleanup refusal");
            boundedFailureCases++; actualHeaderPoisonCases++; rollbackFailureCases++;
            Check(error.InnerExceptions.Count == 2 && ReferenceEquals(error.InnerExceptions[0], operation) && error.InnerExceptions[1] is New_Player91130CleanupException,
                "real poison rollback preserves original operation before retained cleanup error");
            var keeper = (New_Player91130CleanupException)error.InnerExceptions[1];
            Check(captured is not null && ReferenceEquals(keeper.RetainedOwner, captured) && keeper.InnerException is InvalidOperationException && ReferenceEquals(captured.New_TestHeader, header),
                "actual poison wrapper contains same owner, header and original guard cause");
            Check(captured.CopyCleanupSummary().Refusal.ToString() == (offset == 0 ? "UnrecoveredNonNullRelease" : "NewFreshDomain") && captured.CopyCleanupSummary().NewConstructionRollback,
                "rollback keeps source nonnull branch distinct from NEW domain guard");
            Throws<InvalidOperationException>(keeper.New_RetryCleanup, "actual poison is never automatically repaired"); boundedFailureCases++;
            SetPointer(header!, offset, null); captured.Fault = null; keeper.New_RetryCleanup(); CheckReleased(captured, 3, 3, true);
        }
    }

    private static int Main(string[] args)
    {
        if (args.Length != 1) throw new ArgumentException("Supply exactly one output JSON path.");
        (string Name, Action Run)[] tests =
        [
            ("independent original contract and bounded public API", EvidenceAndPublicSurface),
            ("actual returned header and all constructor prefixes", ActualHeaderAndConstructionPrefixes),
            ("source identities, byte views, placement gap and snapshots", NormalBytesViewsAndSnapshots),
            ("five actual reads and exact source branch before NEW drop", ExactFreshCleanupHooks),
            ("all three construction faults and partial rollback", EveryConstructionFailure),
            ("all seven cleanup faults and retained direct retry", EveryCleanupFailureAndRetry),
            ("actual begin/end/capacity poison and native versus NEW refusal", RealPoisonAndBranchDistinction),
            ("changing actual begin proves rereads and last-read branch", ChangingActualBeginBetweenReads),
            ("NEW fresh guard checks all captures and current fields", NewGuardChecksCapturedAndCurrentWords),
            ("two-by-seven operation-first rollback failure matrix", EveryRetainedRollbackFailure),
            ("actual poisoned unpublished owner survives failed rollback", RetainedRollbackActualPoison)
        ];
        int failures = 0; var outcomes = new List<object>();
        foreach (var test in tests)
        {
            try { test.Run(); outcomes.Add(new { name = test.Name, passed = true, error = (string?)null }); }
            catch (Exception error) when (IsExplicitFailure(error))
            {
                failures++; outcomes.Add(new { name = test.Name, passed = false, error = error.ToString() });
                Console.Error.WriteLine("System.Exception: FAIL: " + test.Name);
                Console.Error.WriteLine(error);
                return 1; // Stop at the explicit assertion; do not let later injected faults obscure this failure.
            }
        }
        var result = new
        {
            schema = "gs-player-91130-owned-managed-result-v1", passed = failures == 0, assertions, boundedFailureCases,
            constructionBoundaries, cleanupBoundaries, rollbackFailureCases, actualHeaderPoisonCases, changingReadCases,
            sourceConstructorWrites = 3, sourceCleanupReads = 5, sourceCleanupWrites = 0, sourceNullBranchSite = 0x4f6e63,
            unrecoveredNonNullReleaseSite = 0x4f6e77, unrecoveredNonNullReleaseTarget = 0x4fa3ec,
            representedExtent = 24, unknownPlacementRange = new[] { 24, 40 }, actualOwnedHeaders = 1,
            freshNewGuardReads = 3, freshNewReferenceDrops = 1, sourceExecution = false, nativeExecution = false,
            nativeEhClosed = false, nonfreshCleanupClosed = false, sourceClassNameProved = false, sourceElementTypeProved = false, nativeSizeProved = false,
            fixed46Modified = false, independentUnresolvedBefore = 15, independentUnresolvedAfter = 15,
            prior910d0CleanupKnowledge = "Unknown", nextMemberExpanded = false, tests = outcomes
        };
        string fullPath = Path.GetFullPath(args[0]); Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        File.WriteAllText(fullPath, JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }) + Environment.NewLine);
        Console.WriteLine(JsonSerializer.Serialize(new { passed = failures == 0, tests = tests.Length, assertions, boundedFailureCases }));
        return failures == 0 ? 0 : 1;
    }
}
