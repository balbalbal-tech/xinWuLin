using Jianxia2.Server.GS.ActiveAiOwnership;
using Jianxia2.Server.GS.ActiveEnemySearch;
namespace Jianxia2.Server.GS.Actors;

public sealed partial class Recovered_NpcFreshConstruction
{
    private Recovered_Table5RegistryOwner? heldTable5Registry;
    internal SearchObserved<int> NewObserveKnpcVirtual10(object owner)
    {
        NewAssertAuthority(owner);
        if (!currentReferences.TryGetValue(0, out var vptr) || vptr is not SourceVirtualMetadata { Name: "symbol:_ZTV4KNpc", TableAddend: 0x10 } ||
            !currentReferences.TryGetValue(0xfb0, out var childOwner) || !ReferenceEquals(childOwner, this)) return default;
        for (int i = 0; i < 8; i++)
        {
            var v = ReadCurrent(i); var o = ReadCurrent(0xfb0 + i);
            if (!v.IsKnown || v.ReferenceTag != "symbol:_ZTV4KNpc" || v.ReferenceOffset != 0x10 ||
                !o.IsKnown || o.ReferenceTag != "npc" || o.ReferenceOffset != 0) return default;
        }
        // Original KNpc address point1c22570 +10 ->5d74e8 returns1.
        return SearchObserved<int>.Of(1);
    }
    internal AiCommonPrefixState NewReadHeldAiCommonState(object owner)
    {
        NewAssertAuthority(owner);
        SearchObserved<uint> U(int offset) => NewTryReadScalar(owner, offset, 4, out var n) ? SearchObserved<uint>.Of((uint)n) : default;
        SearchObserved<int> I(int offset) { var n=U(offset); return n.IsKnown ? SearchObserved<int>.Of(unchecked((int)n.Value)) : default; }
        return new() { OwnerVirtual10Result=NewObserveKnpcVirtual10(owner), TimerF64=I(0xf64), TargetUidEFC=U(0xefc),
            TargetIndexF00=I(0xf00), ObjectUidF04=U(0xf04), ObjectIndexF08=I(0xf08), FlagF24=I(0xf24), StateF5C=I(0xf5c) };
    }
    private bool TryHeldAiPointer(int offset, out Table5StrategyHandle? handle)
    {
        handle=null;
        if (currentReferences.TryGetValue(offset, out var value))
        {
            if (value is not Table5StrategyHandle h || !ReferenceEquals(h.Registry, heldTable5Registry)) return false;
            for (int i=0;i<8;i++) { var b=ReadCurrent(offset+i); if(!b.IsKnown || b.ReferenceTag!="ai.table5.registry" || b.ReferenceOffset!=3)return false; }
            handle=h;return true;
        }
        return IsKnownNull(offset);
    }
    internal bool NewTryGetHeldTable5Strategy(object owner, out Table5StrategyHandle? handle)
    { NewAssertAuthority(owner); return TryHeldAiPointer(0xfa0,out handle) && handle is not null; }
    private void WriteHeldAiPointer(int offset, Table5StrategyHandle? handle)
    {
        if(handle is null)currentReferences.Remove(offset);else currentReferences[offset]=handle;
        for(int i=0;i<8;i++)WriteCurrent(offset+i,handle is null?new(offset+i,true,0,null,null):new(offset+i,true,null,"ai.table5.registry",3));
    }
    internal AiBindingResult NewInstallHeldOriginalTable5(object owner, Recovered_Table5RegistryOwner registry)
    {
        NewAssertAuthority(owner);ArgumentNullException.ThrowIfNull(registry);
        AiBindingResult Stop(string s)=>new(AiBindingDisposition.Unsupported,0x5adeb1,s);
        // Original template argument is stored at NPC+1380 (5ad46a).
        // NPC+14d0 comes from template+f0 (5ad59c), NOT the template identity.
        // NEW opt-in finite source-template domain; no mobile ID/name inference and no AI4 conversion.
        if(!NewTryReadScalar(owner,0x15c,4,out var kind) || kind!=0 ||
            !NewTryReadScalar(owner,0x1380,4,out var template) || template is not (0xedacd627 or 0xeda8b81c or 0xeda1e62c))
            return Stop("Only original GBK-name hash keys for rows47/49/107 (table AI5) are supported.");
        if(!NewObserveKnpcVirtual10(owner).IsKnown || !IsKnownNull(0xfa0) || !IsKnownNull(0xfa8) ||
            currentReferences.ContainsKey(0xfa0) || currentReferences.ContainsKey(0xfa8))
            return Stop("Actual KNpc/self owner and two known-null borrowed AI fields required.");
        lock(registry.Sync)
        {
            var strategy=registry.LookupSlot3At4F2EEE();if(strategy is null || strategy.Released)return Stop("Registry3 has no live owned allocation.");
            currentReferences.EnsureCapacity(currentReferences.Count+2);
            heldTable5Registry=registry;
            // These exact rows all have original vision300 / interval9 / AI5.
            NewFiniteScalar(owner,0xf10,4,300); //5adafc
            NewFiniteScalar(owner,0xf14,4,9); //5adb11, signed-short9 ->dword
            WriteHeldAiPointer(0xfa0,strategy); //58b20c
            WriteHeldAiPointer(0xfa8,strategy); //58b221
            return new(AiBindingDisposition.Applied,0x58b221,"Installed one registry-owned typed table5 reference and its baseline on this actual held root.");
        }
    }
    internal AiBindingResult NewRestoreHeldAiBaseline(object owner) => AssignHeldAi(owner,false);
    internal AiBindingResult NewUninstallHeldTable5(object owner) => AssignHeldAi(owner,true);
    private AiBindingResult AssignHeldAi(object owner,bool clearBoth)
    {
        NewAssertAuthority(owner);
        AiBindingResult Stop(uint pc,string s)=>new(AiBindingDisposition.Unsupported,pc,s);
        if(heldTable5Registry is null)return Stop(0x58b1bc,"No installed typed table5 ownership.");
        lock(heldTable5Registry.Sync)
        {
            if(!TryHeldAiPointer(0xfa0,out var old) || !TryHeldAiPointer(0xfa8,out var baseline))
                return Stop(0x58b1bc,"Unknown/foreign actual AI fields cannot be overwritten.");
            if(old?.Released==true || (!clearBoth && baseline?.Released==true))
                return Stop(0x58b202,"Released borrowed strategy before original virtual30.");
            // Exact class virtual30=55adb6: returns0, no writes/destruction/refcount.
            WriteHeldAiPointer(0xfa0,clearBoth?null:baseline);
            if(clearBoth)WriteHeldAiPointer(0xfa8,null);
            return new(AiBindingDisposition.Applied,clearBoth?0x58b221u:0x58b20cu,"Original borrowed-pointer assignment; registry allocation remains owned by registry.");
        }
    }
    internal void NewWriteHeldCommonPrefixField(object owner,AiCommonFieldWrite write)
    {
        NewAssertAuthority(owner);
        bool valid=write switch
        {
            { Pc:0xe090f4,NpcOffset:0xf64,Bits:0 } or { Pc:0xe09110,NpcOffset:0xf00,Bits:0 } or
            { Pc:0xe0911e,NpcOffset:0xf24,Bits:1 } or { Pc:0xe0912c,NpcOffset:0xf5c,Bits:0 } or
            { Pc:0xe0977b,NpcOffset:0xf08,Bits:0 } or { Pc:0xe09789,NpcOffset:0xf04,Bits:0 } or
            { Pc:0xe09673,NpcOffset:0xf00,Bits:0 } or { Pc:0xe09681,NpcOffset:0xf24,Bits:1 } or { Pc:0xe0968f,NpcOffset:0xf5c,Bits:0 } or
            { Pc:0xe09512,NpcOffset:0xf68,Bits:0 } or { Pc:0xe0952a,NpcOffset:0xf20 } or
            { Pc:0xe0953e,NpcOffset:0xf1c } or { Pc:0xe09552,NpcOffset:0xf60 } or
            { Pc:0xe09a7f,NpcOffset:0xf20 } or { Pc:0xe09aa2,NpcOffset:0xf00,Bits:>0 } or { Pc:0xe09aac,NpcOffset:0xf24,Bits:0 } =>true,
            _=>false
        };
        if(!valid)throw new InvalidOperationException("Only the recovered common-prefix/acquisition non-EFC writes are supported.");
        NewFiniteScalar(owner,write.NpcOffset,4,write.Bits);
    }
}
