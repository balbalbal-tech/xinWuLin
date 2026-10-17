using System.Buffers.Binary;
using Jianxia2.Server.GS.ActiveAiOwnership;
using Jianxia2.Server.GS.ActiveEnemySearch;
namespace Jianxia2.Server.GS.WalkStep;

internal sealed record NativeChaseFields(SearchObserved<int> AcquireF20,SearchObserved<int> LastAttackF1C,
    SearchObserved<int> AttackIntervalF18,SearchObserved<int> AttackModifier2F);
public sealed record NativeChaseObservation(NewOriginalNpcAiSettings Settings,uint Frame,int AcquireF20,int Elapsed,int Limit,
    AiResolvedMember? TimeoutMember,int? LastAttackF1C,int? AttackIntervalF18,int? AttackModifier2F,
    int? AttackElapsed,int? AttackThreshold,bool? AttackDue,AiResolvedMember? PendingMember,uint BoundaryPc);

public sealed partial class FiniteWalkAuthority
{
    internal NativeChaseFields NewReadNativeChaseFields()
    {
        // Caller holds this exact root's exclusive owner gate; no fixture observations.
        SearchObserved<int> I(int at)=>heldRoot!.NewTryReadScalar(owner,at,4,out var v)?SearchObserved<int>.Of(unchecked((int)(uint)v)):default;
        return new(I(0xf20),I(0xf1c),I(0xf18),I(0x1c0+4*0x2f));
    }
    internal AiResolvedMember? NewReadActualTable5Member(Recovered_Table5RegistryOwner expectedRegistry,int offset)
    {
        if(!Monitor.IsEntered(expectedRegistry.Sync))throw new InvalidOperationException("Actual strategy owner lock required.");
        if(!heldRoot!.NewTryGetHeldTable5Strategy(owner,out var held)||held is null||held.Released||
            !ReferenceEquals(held.Registry,expectedRegistry)||!expectedRegistry.TryCopyScalarObservations(held,out var raw)||raw is null)return null;
        var descriptions=Recovered_Table5Strategy.Resolve(SearchObserved<short>.Of(5)).Strategy!.Members.Where(m=>m.ObjectOffset==offset).ToArray();
        if(descriptions.Length!=1||offset<0||offset+16>raw.Length)return null;
        Span<byte> bytes=stackalloc byte[16];
        for(int i=0;i<16;i++){if(raw[offset+i] is not{} value)return null;bytes[i]=value;}
        ulong token=BinaryPrimitives.ReadUInt64LittleEndian(bytes);long adjustor=BinaryPrimitives.ReadInt64LittleEndian(bytes[8..]);var d=descriptions[0];
        if(token==0||(token&1)==0||adjustor!=0||token!=d.EncodedToken||adjustor!=d.ThisAdjustment)return null;
        return new(offset,token,adjustor,checked((int)(token-1)),d.VirtualEntry);
    }
}
public sealed partial class NewMobileRuntimeRegistry
{
    public sealed partial class NativeTable5PairWorld
    {
        private NativeChaseObservation? lastChase;
        public NativeChaseObservation? InspectChaseSettings()
        {lock(registry.gate){Live(false);lock(sourceAuthority.NewSourceRegionGate)return lastChase;}}
        private AiCommonPrefixResult ContinueConfiguredExisting(NativeExistingFacts s,NativeExistingFacts p,int index,
            AiResolvedMember resolver,AiCommonPrefixGlobals globals,Action<IReadOnlyList<AiCommonFieldWrite>> apply,Func<string,AiCommonPrefixResult> clear)
        {
            AiCommonPrefixResult Stop(uint pc,string why,AiResolvedMember? pending=null)
            {
                lastExisting=new(pc,index,p.Actor.Uid,true,playerRetired,why);
                if(lastChase is not null)lastChase=lastChase with{BoundaryPc=pc,PendingMember=pending};
                return new(false,pc,why,Array.Empty<AiCommonFieldWrite>(),pending??resolver);
            }
            if(originalSettings is null||!NewOriginalNpcAiSettings.IsCanonical(originalSettings))return Stop(0xe092c7,"Original settings owner is unavailable.");
            if(!globals.FrameAtGlobal1C.IsKnown)return Stop(0xe092af,"Unknown original global frame1C.");
            var f=sourceAuthority.NewReadNativeChaseFields();
            if(!f.AcquireF20.IsKnown)return Stop(0xe092b6,"Unknown actual source acquisitionF20.");
            uint frame=globals.FrameAtGlobal1C.Value;
            //e092bc subtraction and e092cf..d8 shift/add/add are wrapped int32.
            //This establishes source frame arithmetic, not any wall-clock conversion.
            int elapsed=unchecked((int)frame-f.AcquireF20.Value),limit=unchecked(originalSettings.ChaseTime126F88*18);
            lastChase=new(originalSettings,frame,f.AcquireF20.Value,elapsed,limit,null,null,null,null,null,null,null,null,0xe092d8);
            if(elapsed>=limit) // signed JL at e092d8; equality expires
            {
                var timeout=sourceAuthority.NewReadActualTable5Member(ai,0x20);
                if(timeout is null)return Stop(0xe092de,"Actual held registry timeout member is unavailable.");
                lastChase=lastChase with{TimeoutMember=timeout};
                if(timeout is not{EncodedToken:0x49,ThisAdjustment:0,EntryPc:0xe09c58})return Stop(0xe092e2,"Only actual table5 timeout exception check is represented.");
                //Original checks token==41 (and adjustor) for an exception. Actual49
                //does not match, so no virtual call occurs and eligibility staysfalse.
                lastChase=lastChase with{BoundaryPc=0xe09b32};
                return clear("Original ChaseTime15 frame limit expired; actual member20 token49 fails token41 exception and clears target.");
            }
            if(!p.Actor.Action.IsKnown)return Stop(0xe0932f,"Unknown target action140.");
            if(p.Actor.Action.Value==5)return Stop(0xe093bc,"Original target-action5 member80 remains unsupported.");
            if(!p.Actor.Flags1448.IsKnown)return Stop(0xe093cf,"Unknown actual target1448.");
            if((p.Actor.Flags1448.Value&8)!=0)return Stop(0xe093e1,"Alternate target-flag8 four-write branch is outside this finite source pair.");
            var attack=sourceAuthority.NewReadActualTable5Member(ai,0x30);
            if(attack is not{EncodedToken:0x59,ThisAdjustment:0,EntryPc:0xe09e1c})return Stop(0xe0941e,"Actual table5 attack member30 is unavailable.");
            //4d4a8a (called at e09431) reads global frame1C, not a separate clock.
            if(!f.LastAttackF1C.IsKnown)return Stop(0xe0943a,"Unknown actual source F1C.");
            if(!f.AttackIntervalF18.IsKnown)return Stop(0xe0944a,"Unknown actual source F18.");
            if(!f.AttackModifier2F.IsKnown)return Stop(0xe0946d,"Unknown actual source attribute2F.");
            int attackElapsed=unchecked((int)frame-f.LastAttackF1C.Value);
            int threshold=unchecked(f.AttackIntervalF18.Value+unchecked(f.AttackIntervalF18.Value*f.AttackModifier2F.Value)/100);
            bool due=attackElapsed>threshold; // signed JLE e09495 bypasses attack
            lastChase=lastChase with{LastAttackF1C=f.LastAttackF1C.Value,AttackIntervalF18=f.AttackIntervalF18.Value,
                AttackModifier2F=f.AttackModifier2F.Value,AttackElapsed=attackElapsed,AttackThreshold=threshold,AttackDue=due};
            if(due&&newOriginalSelectionRand is not null)
            {
                var selected=ContinueOriginal701Selection(s,p,attack,frame,(pc,why)=>Stop(pc,why,attack));
                return newOriginal701CommonEnabled?CompleteOriginal701Common(s,p,selected,globals,apply):selected;
            }
            if(due)return Stop(0xe09e6f,"Actual member30 dispatch reached e09e1c; original58b442 skill selection and command3 remain unsupported.",attack);
            var follow=sourceAuthority.NewReadActualTable5Member(ai,0xc0);
            if(follow is not{EncodedToken:0xe1,ThisAdjustment:0,EntryPc:0xe0b4d0})return Stop(0xe0965a,"Actual table5 follow memberC0 is unavailable.");
            return Stop(0xe0b4d0,"Attack interval not due; original memberC0 movement/follow body remains unsupported.",follow);
        }
    }
}
