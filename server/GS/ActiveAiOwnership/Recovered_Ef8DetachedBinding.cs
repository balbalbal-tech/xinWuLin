using Jianxia2.Server.GS.ActiveEnemySearch;

namespace Jianxia2.Server.GS.ActiveAiOwnership;

/// <summary>NEW detached, checked projection of five EF8 fields. No full EF8 deque
/// construction/reset, held NPC bridge, pool registration or virtual-call capability
/// is claimed. Strategy pointers are borrowed from the single supplied registry.</summary>
public sealed partial class Recovered_Ef8DetachedBinding
{
    private readonly Recovered_Table5RegistryOwner registry;
    private uint stamp, interval;
    private Table5StrategyHandle? current, baseline;
    private DetachedAiNpcOwner? npc;
    private int noopCalls;
    private bool disposed;
    private Recovered_Ef8DetachedBinding(Recovered_Table5RegistryOwner registry, DetachedAiNpcOwner? npc)
    { this.registry = registry; this.npc = npc; }

    /// <summary>Only represented initial facts: 58b040 sets stamp/interval zero,
    /// a8/b0 null, then 58b22a sets b8 to the supplied identity. Not a live NPC reset.</summary>
    public static Recovered_Ef8DetachedBinding NewCreateProjection(Recovered_Table5RegistryOwner registry, DetachedAiNpcOwner? npc)
    { ArgumentNullException.ThrowIfNull(registry); return new(registry, npc); }

    public Ef8DetachedSnapshot Snapshot()
    { lock (registry.Sync) return new(stamp, interval, current, baseline, npc, noopCalls, disposed); }

    public AiBindingResult ApplyTemplateInterval(short signedTemplate7E)
    {
        lock (registry.Sync)
        {
            if (disposed || CommonStampPending) return Stop(0x5adb11, "NEW disposed or suspended common-loop binding guard.");
            // 5adb06 movsx -> 5adb11 DWORD NPC+f14 == EF8+1c.
            interval = unchecked((uint)(int)signedTemplate7E);
            return Applied(0x5adb11, "Source signed-short interval extended into 32-bit field.");
        }
    }
    public AiBindingResult SetDetachedOwnerAt58B22A(DetachedAiNpcOwner? owner)
    {
        lock (registry.Sync)
        {
            if (disposed || CommonStampPending) return Stop(0x58b23e, "NEW disposed or suspended common-loop binding guard.");
            npc = owner; return Applied(0x58b23e, "Owner identity field projected; no live owner grant.");
        }
    }
    public AiBindingResult InstallTable5(bool alsoSetBaseline = true)
    {
        lock (registry.Sync)
        {
            if (registry.LookupSlot3At4F2EEE() is not { } strategy)
                return Stop(0x5adeb1, "NEW table5 installation requires a live registry3 allocation.");
            return InstallBorrowedAt58B1BC(strategy, alsoSetBaseline);
        }
    }
    public AiBindingResult InstallBorrowedAt58B1BC(Table5StrategyHandle? strategy, bool alsoSetBaseline)
    {
        lock (registry.Sync)
        {
            if (disposed || CommonStampPending) return Stop(0x58b1bc, "NEW disposed or suspended common-loop binding guard.");
            if (strategy is not null && (!ReferenceEquals(strategy.Registry, registry) || strategy.Released))
                return Stop(0x58b1bc, "NEW foreign-registry or released strategy guard.");
            if (current is not null)
            {
                if (current.Released) return Stop(0x58b202, "NEW stale borrowed strategy guard before virtual30.");
                // This exact class's virtual+30 resolves 55adb6: return0, no writes,
                // no refcount, no destructor, no deallocation. Even same-pointer sets call it.
                if (noopCalls == int.MaxValue) return Stop(0x58b202, "NEW audit counter exhausted.");
                noopCalls++;
            }
            current = strategy; // 58b20c
            if (alsoSetBaseline) baseline = strategy; // 58b221, only if original third arg !=0
            return Applied(alsoSetBaseline ? 0x58b221u : 0x58b20cu, "Borrowed pointer assignment; registry allocation is unchanged.");
        }
    }
    public AiBindingResult RestoreBaselineAt58B2A4()
    { lock (registry.Sync) return InstallBorrowedAt58B1BC(baseline, false); }

    public AiBindingResult SwitchRegistryAt58B248(int registryId)
    {
        lock (registry.Sync)
        {
            if (disposed || CommonStampPending) return Stop(0x58b248, "NEW disposed or suspended common-loop binding guard.");
            if (registryId is < 0 or > 23 || current is null)
                return new(AiBindingDisposition.SourceIgnored, 0x58b2a2, "Original range/current-null guard; no lookup or pointer writes.");
            if (registryId != 3) return Stop(0x58b286, "Other original registry slots are not represented; not guessed null.");
            return InstallBorrowedAt58B1BC(registry.LookupSlot3At4F2EEE(), false);
        }
    }

    /// <summary>58b392 schedule with distinct observations for its TWO frame reads.
    /// This is not a heartbeat entry. Nonnull strategy+owner reaches the exact virtual
    /// call and stops unsupported, without writing a successful post-call timestamp.</summary>
    public AiTickResult DispatchScheduleAt58B392(SearchObserved<uint> frameAt58B3A8, SearchObserved<uint> frameAt58B427)
    => DispatchScheduleCore(frameAt58B3A8, frameAt58B427, null);

    private AiTickResult DispatchScheduleCore(SearchObserved<uint> frameAt58B3A8, SearchObserved<uint> frameAt58B427, AiCommonPrefixGlobals? globals)
    {
        lock (registry.Sync)
        {
            uint before = stamp;
            AiCommonPrefixResult? prefix = null;
            var strategyThis = current;
            var ownerArgument = npc;
            AiTickResult Unsupported(uint pc, string why, uint? callback = null) => new(AiTickDisposition.Unsupported,
                pc, false, before, stamp, callback, strategyThis, ownerArgument, why, prefix);
            if (disposed) return Unsupported(0x58b392, "NEW detached binding is disposed.");
            if (CommonStampPending) return Unsupported(0x58b427, "NEW pending common-loop continuation must resume the post-call stamp, not replay callback.");
            if (!frameAt58B3A8.IsKnown) return Unsupported(0x58b3a8, "Unknown first source frame read.");
            if (unchecked(frameAt58B3A8.Value - stamp) <= interval)
                return new(AiTickDisposition.SourceNotDue, 0x58b43b, false, before, stamp, null, null, null,
                    "Source unsigned strict-greater predicate false; second frame was not read.");
            if (current is not null && npc is not null)
            {
                if (current.Released) return Unsupported(0x58b3f2, "NEW stale borrowed strategy guard before vptr read.");
                if (globals is null)
                    return Unsupported(0x58b41b,
                        "Dispatch resolves virtual+10 to e09052(this=registry3, arg=detached owner); common loop and live owner bridge unsupported.",
                        current.TickVirtualEntry);
                prefix = ContinueOwnedCommonPrefix(current, npc, globals);
                if (!prefix.SourceReturned)
                    return Unsupported(prefix.BoundaryPc, prefix.Detail, strategyThis!.TickVirtualEntry);
            }
            if (!frameAt58B427.IsKnown)
            {
                if (prefix is not null) commonPending = new(before, strategyThis!, ownerArgument!, prefix);
                return Unsupported(0x58b427, "Unknown second source frame read; stamp unchanged.", prefix is null ? null : strategyThis!.TickVirtualEntry);
            }
            stamp = frameAt58B427.Value;
            return prefix is null
                ? new(AiTickDisposition.SourceReturnedWithoutCallback, 0x58b434, true, before, stamp, null, null, null,
                    "Source due branch skipped null strategy or owner, wrote second frame and returned1.")
                : new(AiTickDisposition.SourceReturnedAfterCallback, 0x58b434, true, before, stamp,
                    strategyThis!.TickVirtualEntry, strategyThis, ownerArgument,
                    "Recovered common prefix returned1; schedule wrote the second frame. Detached projection only.", prefix);
        }
    }

    /// <summary>NEW detached projection disposal, not an original NPC destructor.
    /// Clears only this managed projection; it never releases a shared AI allocation.</summary>
    public void NewDisposeDetachedProjection()
    { lock (registry.Sync) { current = null; baseline = null; npc = null; commonPending = null; disposed = true; } }
    private static AiBindingResult Stop(uint pc, string why) => new(AiBindingDisposition.Unsupported, pc, why);
    private static AiBindingResult Applied(uint pc, string why) => new(AiBindingDisposition.Applied, pc, why);
}
