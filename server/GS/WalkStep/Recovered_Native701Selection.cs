using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.NativeSkill701;
using Jianxia2.Server.GS.ActiveAiOwnership;
using Jianxia2.Server.GS.ActiveEnemySearch;
namespace Jianxia2.Server.GS.WalkStep;

public readonly record struct NewOriginal701Draw(uint SourcePc,int Slot,int Raw,int Sum,int Remainder,int Weight);
public sealed record NewOriginal701SelectionObservation(uint BoundaryPc,string Detail,int SelectedSlot,int SkillId,int Level,
    NewCurrentNpcSkill701? Before,NewCurrentNpcSkill701? After,bool? SetCurrentReturned,int? Distance,int? Range,int CacheLookups,
    NewBorrowedSkill701? Skill,NewOriginal701Draw[] Draws,NewNpcSkill701Write[] Writes);
public sealed partial class NewMobileRuntimeRegistry
{
    public sealed partial class NativeTable5PairWorld
    {
        private NewOwnedNpcRand? newOriginalSelectionRand;
        private NewOriginal701SelectionObservation? lastOriginal701Selection;
        private bool newOriginalSelectionAttempted;
        /// <summary>NEW explicit unpublished capability. It owns the supplied external-rand
        /// adaptation; actual installed original701 and original-settings pair are required.</summary>
        public void NewEnableOriginal701Selection(NewOwnedNpcRand random)
        {
            ArgumentNullException.ThrowIfNull(random);
            lock(registry.gate)
            {
                Live();ExactPool(sourceRoot);
                if(originalSettings is null||newOriginalSkillCache is null||newOriginalSkillInstallFaulted||newOriginalSelectionRand is not null)
                    throw new InvalidOperationException("Fresh original-settings/installed701 pair required.");
                sourceAuthority.NewValidateOriginal701SelectionBinding(this);
                random.NewClaim(this);newOriginalSelectionRand=random;
            }
        }
        public NewOriginal701SelectionObservation? InspectOriginal701Selection()
        {lock(registry.gate){Live(false);return lastOriginal701Selection;}}
        private AiCommonPrefixResult ContinueOriginal701Selection(NativeExistingFacts sourceFacts,NativeExistingFacts targetFacts,
            AiResolvedMember member,uint sourceFrame,Func<uint,string,AiCommonPrefixResult> stop)
        {
            if(member is not{ObjectOffset:0x30,EncodedToken:0x59,ThisAdjustment:0,EntryPc:0xe09e1c})return stop(0xe0941e,"Exact actual table5 attack member required.");
            if(newOriginalSelectionAttempted)return stop(lastOriginal701Selection?.BoundaryPc??0xe09e6f,"The bounded selection already stopped; no random replay.");
            newOriginalSelectionAttempted=true;
            lastOriginal701Selection=sourceAuthority.NewRunOriginal701Selection(this,newOriginalSelectionRand!,newOriginalSkillCache!,sourceFacts,targetFacts,sourceFrame);
            return stop(lastOriginal701Selection.BoundaryPc,lastOriginal701Selection.Detail);
        }
    }
}
public sealed partial class FiniteWalkAuthority
{
    internal void NewValidateOriginal701SelectionBinding(NewMobileRuntimeRegistry.NativeTable5PairWorld pair)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            if(heldRoot is null||metric is not null||!ReferenceEquals(pair,nativeTable5Pair)||!heldRoot.NewHasInstalledOriginal701(owner)||
                heldRoot.ReadKnownDword(0xef8)!=0||heldRoot.ReadKnownDword(0xefc)!=0)
                throw new InvalidOperationException("Selection capability requires the same installed root before its first source tick.");
        }
    }
    internal NewOriginal701SelectionObservation NewRunOriginal701Selection(NewMobileRuntimeRegistry.NativeTable5PairWorld pair,
        NewOwnedNpcRand random,NewOwnedSkill701Cache cache,NativeExistingFacts sourceFacts,NativeExistingFacts targetFacts,uint sourceFrame)
    {
        RequireLiveHeldBinding();
        if(!Monitor.IsEntered(state.Gate)||heldRoot is null||metric is not null||!ReferenceEquals(pair,nativeTable5Pair)||!ReferenceEquals(sourceFacts.Actor.Root,heldRoot))
            throw new InvalidOperationException("Actual owned native source tick required.");
        var draws=new List<NewOriginal701Draw>(4);var writes=new List<NewNpcSkill701Write>(2);
        int selected=-1,id=0,level=0,lookups=0;int? distance=null,range=null;bool? setReturned=null;
        NewCurrentNpcSkill701? before=null,after=null;NewBorrowedSkill701? skill=null;
        NewOriginal701SelectionObservation Stop(uint pc,string why)=>new(pc,why,selected,id,level,before,after,setReturned,distance,range,lookups,skill,draws.ToArray(),writes.ToArray());
        if(!heldRoot.NewHasInstalledOriginal701(owner))return Stop(0xe09e6f,"Actual installed701 cache/map lifetime is unavailable.");
        var actual=heldRoot.NewInspectHeldOriginal701(owner);
        if(actual.AiIds.Length!=4||actual.AiLevels.Length!=4||actual.AiWeights.Length!=4||actual.AiWeights.Any(x=>x is null))
            return Stop(0x58b483,"Unknown actual source weight tuple.");
        int sum=0;foreach(var weight in actual.AiWeights)sum=unchecked(sum+weight!.Value); //58b487
        if(sum<=0)return Stop(0xe0a2d0,"Original selector writes two zero outputs and returns-1; following common-loop return0 handling remains unsupported.");
        int maximum=0,maximumIndex=0;
        for(int i=0;i<4;i++)
        {
            int weight=actual.AiWeights[i]!.Value;
            if(weight>maximum){maximum=weight;maximumIndex=i;} //58b4ec..58b506
            if(!random.NewDraw(pair,out int raw))return Stop(0x58b51b,"NEW owned external-rand adaptation has no sample; no replay or extra draw.");
            int remainder=raw%sum;draws.Add(new(0x58b51b,i,raw,sum,remainder,weight));
            if(weight>remainder){selected=i;break;} //58b52a/58b52c, independent draw per visited slot.
        }
        if(selected<0)selected=maximumIndex; //58b589 fallback
        if(actual.AiIds[selected] is not{} actualId||actual.AiLevels[selected] is not{} actualLevel)return Stop(0x58b548,"Unknown actual selected ID/level.");
        id=actualId;level=actualLevel;
        if(!sourceFacts.Actor.Flags1448.IsKnown)return Stop(0xe09e86,"Unknown actual source flags1448.");
        if((sourceFacts.Actor.Flags1448.Value&0x4000)!=0)return Stop(0xe09e98,"SuperBoss branch remains unsupported after the original selection draw.");
        if(id<=0)return Stop(0xe0a2d0,"Original nonpositive selected ID returns0; following common-loop branch remains unsupported.");
        if(id!=701||level!=2)return Stop(0xe0a0ad,"Only actual installed original701/L2 is supported.");
        before=heldRoot.NewReadCurrentOriginal701(owner);
        if(before.Value.SkillId!=id||before.Value.Level!=level)
            setReturned=heldRoot.NewSetSelectedOriginal701(owner,id,level,writes); //e0a0fb ignores the source setter's bool.
        after=heldRoot.NewReadCurrentOriginal701(owner);
        //e0a12f ->4ca0a4: actual same-region source locations, wrapped int then float32 sqrt.
        if(sourceFacts.Actor.Location is not{} s||targetFacts.Actor.Location is not{} t||s.Map!=t.Map||s.Region!=t.Region)
            return Stop(0x4ca0a4,"Same actual source-region locations required.");
        unchecked
        {
            int dx=((s.CellX-t.CellX)<<5)+((s.OffsetX-t.OffsetX)>>10);
            int dy=((s.CellY-t.CellY)<<5)+((s.OffsetY-t.OffsetY)>>10);
            int squared=dx*dx+dy*dy;if(squared<0)return Stop(0x4ca1cf,"Overflow/NaN distance conversion is outside this bounded domain.");
            distance=(int)Math.Sqrt((float)squared);
        }
        //56d66a uses CURRENT native1390/1392, not the selector's uncommitted locals.
        if(cache.NewGetOriginal(after.Value.SkillId,after.Value.Level,out skill)==NewSkill701CacheResult.UnsupportedDomain||skill is null)
            return Stop(0x56d6a8,"Current source skill cannot resolve the actual cache.");
        lookups++;
        if(!ReferenceEquals(skill,actual.Skill))return Stop(0x56d6ad,"Actual range cache lookup changed KSkill identity.");
        var resolved=heldRoot.NewReadOriginal701Range(owner,skill);
        if(!resolved.Supported)return Stop(resolved.BoundaryPc,resolved.Detail);
        range=resolved.Value;
        if(distance.Value>=range.Value)return Stop(0xe0a14c,"Original strict distance<range is false; handler returns0 and following common-loop branch remains unsupported.");
        if(cache.NewGetOriginal(id,level,out var attackSkill)==NewSkill701CacheResult.UnsupportedDomain||attackSkill is null)
            return Stop(0xe0a16f,"Selected original attack skill cannot resolve the actual cache.");
        lookups++;
        if(!ReferenceEquals(attackSkill,skill))return Stop(0xe0a174,"Original two cache lookups did not retain the same actual KSkill.");
        if(pair.NewTryProduceOriginal701Command(this,cache,skill,id,level,sourceFacts,targetFacts,sourceFrame,out var produced))
            return Stop(produced.BoundaryPc,produced.Detail);
        return Stop(0xe0a183,"Original selection/current fields/strict range and two real cache lookups completed; later skill admission and command3 remain unsupported.");
    }
}
