using Jianxia2.Server.GS.ActiveAiOwnership;
using Jianxia2.Server.GS.ActiveEnemySearch;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    /// <summary>NEW opt-in installation on an already exclusively owned, registered
    /// actual root. Only source GS rows47/49/107; no scene factory or Host enables it.</summary>
    public AiBindingResult NewInstallHeldOriginalTable5Ai(Recovered_Table5RegistryOwner registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            if(heldRoot is null || metric is not null)throw new InvalidOperationException("Actual native held-root profile required.");
            if(revision==long.MaxValue)throw new OverflowException("Revision exhausted before AI install.");
            var r=heldRoot.NewInstallHeldOriginalTable5(owner,registry);
            if(r.Disposition==AiBindingDisposition.Applied){pending=null;revision++;}
            return r;
        }
    }
    public AiBindingResult NewUninstallHeldTable5Ai()
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            if(heldRoot is null)throw new InvalidOperationException("Actual held root required.");
            if(revision==long.MaxValue)throw new OverflowException("Revision exhausted before AI uninstall.");
            var r=heldRoot.NewUninstallHeldTable5(owner);
            if(r.Disposition==AiBindingDisposition.Applied){pending=null;revision++;}
            return r;
        }
    }
    private void ContinueHeldTable5CommonPrefix(uint sourceFrame,Known<int> config,Action<uint,string,int,ulong?> mark)
    {
        if(!heldRoot!.NewTryGetHeldTable5Strategy(owner,out var strategy) || strategy is null)
            throw new PrefixStop(0x58b41b,"Actual nonnull EF8 strategy is not the supported typed table5 allocation",0xfa0);
        mark(0x58b41b,"Table5Virtual10",0xfa0,strategy.TickVirtualEntry);
        var globals=new AiCommonPrefixGlobals(SearchObserved<uint>.Of(sourceFrame),
            config.IsKnown?SearchObserved<int>.Of(config.Value):default);
        var result=Recovered_Table5CommonPrefix.Continue(strategy,new HeldAiContext(this,mark),globals);
        if(result.PendingMember is {} member)mark(result.BoundaryPc,"ResolvedMember",member.ObjectOffset,member.EntryPc);
        if(!result.SourceReturned)throw new PrefixStop(result.BoundaryPc,result.Detail,-1);
        mark(result.BoundaryPc,"CommonLoopReturned1",-1,1);
        // Existing caller now performs58b427/58b432 on this SAME held root.
    }
    private sealed class HeldAiContext(FiniteWalkAuthority a,Action<uint,string,int,ulong?> mark):IAiCommonPrefixContext
    {
        public AiCommonPrefixState ReadState()=>a.heldRoot!.NewReadHeldAiCommonState(a.owner);
        public AiCommonPrefixResult ContinueExisting(AiResolvedMember member,AiCommonPrefixGlobals globals)
            =>a.nativeTable5Pair is{} pair?pair.ContinueExisting(a,member,globals,ApplyWrites):
                new(false,0xe091dd,"No actual held region existing-target resolver is bound.",Array.Empty<AiCommonFieldWrite>(),member);
        public AiCommonPrefixResult ContinueProactive(AiResolvedMember member,AiCommonPrefixGlobals globals)
            =>a.nativeTable5Pair is{} pair?pair.ContinueProactive(a,member,globals,ApplyWrites):
                new(false,0xe09991,"No actual owned native region/pool producer is bound.",Array.Empty<AiCommonFieldWrite>(),member);
        public AiBindingResult RestoreBaseline()
        {
            var r=a.heldRoot!.NewRestoreHeldAiBaseline(a.owner);
            if(r.Disposition==AiBindingDisposition.Applied)mark(0xe090eb,"RestoreActualBaseline",0xfa0,null);
            return r;
        }
        public void ApplyWrites(IReadOnlyList<AiCommonFieldWrite> writes)
        {
            // EFC is authoritatively projected by WalkState; never write stale backing
            // bytes that the actual current bridge would immediately shadow.
            foreach(var w in writes)
            {
                if(w is { Pc:0xe09102,NpcOffset:0xefc,Bits:0 } || w is { Pc:0xe09a95,NpcOffset:0xefc } || w is { Pc:0xe09665,NpcOffset:0xefc,Bits:0 })a.state.Data=a.state.Data with {FieldEFC=Known<int>.Of(unchecked((int)w.Bits))};
                else a.heldRoot!.NewWriteHeldCommonPrefixField(a.owner,w);
                mark(w.Pc,"Write",w.NpcOffset,w.Bits);
            }
        }
    }
}
