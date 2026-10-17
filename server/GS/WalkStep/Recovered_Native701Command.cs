using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.NativeSkill701;
namespace Jianxia2.Server.GS.WalkStep;

public enum NewOriginal701CommandDisposition { StoredLocally, RejectedBeforeStore, UnsupportedBoundary }
public readonly record struct NewOriginal701TypeLookup(uint SourcePc,int Id,int Index,int Type);
public sealed record NewOriginal701CommandObservation(NewOriginal701CommandDisposition Disposition,uint BoundaryPc,string Detail,
    int? SkillType,int? LevelFlags,uint? TargetUid,Recovered_RawNpcCommand? Command,RawQueueSnapshot Before,RawQueueSnapshot After,
    bool RootQueueMatches,int? PlayerPoolIndex,bool? PlayerPoolSlotNull,uint[] FrameReads,NewOriginal701TypeLookup[] TypeLookups,NewNpcSkill701Write[] Writes);
public sealed partial class NewMobileRuntimeRegistry
{
    public sealed partial class NativeTable5PairWorld
    {
        private bool newOriginal701CommandEnabled,newOriginal701CommandAttempted,newOriginal701CommandFaulted;
        private NewOriginal701CommandObservation? lastOriginal701Command;
        public void NewEnableOriginal701CommandProduction()
        {
            lock(registry.gate)
            {
                Live();ExactPool(sourceRoot);
                if(newOriginalSelectionRand is null||newOriginalSkillCache is null||newOriginal701CommandEnabled)
                    throw new InvalidOperationException("Unpublished installed701 selection must be bound before command production.");
                sourceAuthority.NewValidateOriginal701SelectionBinding(this);newOriginal701CommandEnabled=true;
            }
        }
        public NewOriginal701CommandObservation? InspectOriginal701Command()
        {lock(registry.gate){Live(false);return lastOriginal701Command;}}
        internal bool NewTryProduceOriginal701Command(FiniteWalkAuthority caller,NewOwnedSkill701Cache cache,NewBorrowedSkill701 skill,
            int id,int level,NativeExistingFacts sourceFacts,NativeExistingFacts targetFacts,uint frame,out NewOriginal701CommandObservation result)
        {
            result=null!;if(!newOriginal701CommandEnabled)return false;
            if(!Monitor.IsEntered(registry.gate)||!ReferenceEquals(caller,sourceAuthority)||!ReferenceEquals(cache,newOriginalSkillCache)||newOriginal701CommandAttempted)
                throw new InvalidOperationException("Same actual bounded command owner and single source invocation required.");
            ExactPool(sourceRoot);ExactPool(playerRoot);
            if(!Monitor.IsEntered(playerAuthority.NewSourceRegionGate)||!ReferenceEquals(sourceFacts.Actor.Root,sourceRoot)||
                !ReferenceEquals(targetFacts.Actor.Root,playerRoot)||playerRetired||targetFacts.Actor.Uid!=playerRoot.CurrentIdentityAt08)
                throw new InvalidOperationException("Original target root/UID changed before command argument production.");
            newOriginal701CommandAttempted=true;
            try{result=lastOriginal701Command=caller.NewProduceOriginal701Command(this,cache,skill,id,level,sourceFacts,targetFacts,frame);return true;}
            catch{newOriginal701CommandFaulted=true;throw;} //retain any committed FIFO/stamps; release-only, never rollback/replay.
        }
        internal bool? NewOriginalCommandPlayerSlotNull(int index)
        {
            if(!Monitor.IsEntered(registry.gate)||registry.playerPoolState is not{} actual)throw new InvalidOperationException("Actual shared Player pool gate required.");
            actual.RequireLive();
            //4d4f47/57 checks signed index against actual array count. Index0 is
            //accepted by source lookup; inspect its REAL null cell, never assume <=0.
            if(actual.Pool.SlotCount!=actual.Players.Length)throw new InvalidOperationException("Actual Player pool backing length changed.");
            ulong backing=actual.Pool.Find(index); //same recovered4d4f3c signed lookup on actual owned backing
            if(index<0||index>=actual.Pool.SlotCount)return backing==0?true:null;
            if(backing==0&&actual.Players[index] is null&&actual.Slots[index] is null&&actual.Reservations[index] is null)return true;
            return null; //non-null Player flag/lifecycle branch is outside this profile.
        }
    }
}
public sealed partial class FiniteWalkAuthority
{
    internal NewOriginal701CommandObservation NewProduceOriginal701Command(NewMobileRuntimeRegistry.NativeTable5PairWorld pair,
        NewOwnedSkill701Cache cache,NewBorrowedSkill701 skill,int id,int level,NativeExistingFacts s,NativeExistingFacts p,uint sourceFrame)
    {
        AssertFiniteCommitOwner();RequireLiveHeldBinding();
        if(metric is not null||!ReferenceEquals(pair,nativeTable5Pair)||heldRoot is null||!ReferenceEquals(s.Actor.Root,heldRoot)||
            !heldRoot.NewHasInstalledOriginal701(owner)||id!=701||level!=2)throw new InvalidOperationException("Actual installed701 held source required.");
        var before=state.Queue.Capture();var writes=new List<NewNpcSkill701Write>(8);var types=new List<NewOriginal701TypeLookup>(4);var frames=new List<uint>(2);
        int? skillType=null,levelFlags=null,playerIndex=null;uint? targetUid=null;bool? playerNull=null;Recovered_RawNpcCommand? command=null;
        NewOriginal701CommandObservation Stop(uint pc,string why,NewOriginal701CommandDisposition disposition=NewOriginal701CommandDisposition.UnsupportedBoundary)
            =>new(disposition,pc,why,skillType,levelFlags,targetUid,command,before,state.Queue.Capture(),NewNative701QueueMatches(),playerIndex,playerNull,frames.ToArray(),types.ToArray(),writes.ToArray());
        bool Read(int at,int width,out int v){v=0;if(!heldRoot.NewTryReadScalar(owner,at,width,out var raw))return false;v=unchecked((int)(uint)raw);return true;}
        bool Type(uint pc,int rawId,out int value)
        {value=-1;if(!cache.NewTryReadOriginalType(rawId,out int index,out value))return false;types.Add(new(pc,rawId,index,value));return true;}
        //e0a19d virtual+10 selector4 ->6b13e4: this+8+4*4.
        if(!skill.NewTryReadKnownInt32(0x18,out int type))return Stop(0xe0a19d,"Unknown actual KSkill type header.");skillType=type;
        if(type is 3 or 25)return Stop(0xe0a2c9,"Original skill type rejects attack before command call.",NewOriginal701CommandDisposition.RejectedBeforeStore);
        if(type!=0)return Stop(0xe0a1ae,"Only actual original701 type0 admission is closed.");
        if(!Read(0x140,4,out int action))return Stop(0x4d4915,"Unknown source action140.");
        if(action==7)return Stop(0xe0a2c9,"Original type0/action7 rejects attack before command call.",NewOriginal701CommandDisposition.RejectedBeforeStore);
        //e0a205 virtual+18 selector1, actual L2 offset35c (normalized flags).
        if(!skill.NewTryReadKnownInt32(0x98+2*0x160+4,out int flags))return Stop(0xe0a205,"Unknown actual original L2 flags.");levelFlags=flags;
        var actualTarget=(flags&2)!=0?s.Actor.Root:p.Actor.Root;
        targetUid=actualTarget.CurrentIdentityAt08; //e0a22b/e0a287 ->4b9eca reads UID08, not pool index.
        if(targetUid==0)return Stop(0x4b9eca,"Actual target UID must remain nonzero.");
        int packed=unchecked((level<<16)+id);
        command=new(3,-1,unchecked((int)targetUid.Value),packed,0,0); //e0a213..e0a2c4; both trailing byte arguments0.
        //5aca52 caller guard, then full finite kind3 branch of5acce2 in source order.
        if(!Read(0x1448,4,out flags))return Stop(0x5aca80,"Unknown source command flags.");
        if((flags&0x100000)!=0)return Stop(0xe0a2c9,"Original command flag100000 rejects store.",NewOriginal701CommandDisposition.RejectedBeforeStore);
        if(!Read(0x140,4,out action))return Stop(0x5acd07,"Unknown original action140.");
        if(action==5)return Stop(0xe0a2c9,"Original action5 rejects command3.",NewOriginal701CommandDisposition.RejectedBeforeStore);
        if(!Read(0x140,4,out action))return Stop(0x5acd1c,"Unknown original action140 second read.");
        if(action==6)return Stop(0xe0a2c9,"Original action6 rejects command3.",NewOriginal701CommandDisposition.RejectedBeforeStore);
        if(!Read(0x1360,1,out _))return Stop(0x5d0572,"Unknown source1360 byte."); //kind3 does not match1402c000 mask even if set.
        if(!Read(0x138,4,out flags))return Stop(0x5acde1,"Unknown original Player classification flags.");
        if((flags&0x200)!=0)return Stop(0x5acdf6,"Non-null Player branch requires its exact lifecycle and flags.");
        const int a8=0x1c0+4*0xa8,c1=0x1c0+4*0xc1;
        if(!Read(a8,4,out int v))return Stop(0x5ace3c,"Unknown actual attributeA8.");
        if((v>>6)==2)return Stop(0xe0a2c9,"Original A8 mode2 rejects command3.",NewOriginal701CommandDisposition.RejectedBeforeStore);
        if(!Read(c1,4,out v))return Stop(0x5ace82,"Unknown actual attributeC1.");
        if((v&8)!=0)return Stop(0xe0a2c9,"Original C1 bit8 rejects command3.",NewOriginal701CommandDisposition.RejectedBeforeStore);
        if(!Read(a8,4,out v))return Stop(0x5aced3,"Unknown actual attributeA8 reread.");
        if((v>>6)==1)return Stop(0xe0a2c9,"Original A8 mode1 rejects command3.",NewOriginal701CommandDisposition.RejectedBeforeStore);
        if(!Read(a8,4,out v))return Stop(0x5acef2,"Unknown actual attributeA8 third read.");
        if((v>>6)==3)return Stop(0xe0a2c9,"Original A8 mode3 rejects command3.",NewOriginal701CommandDisposition.RejectedBeforeStore);
        if(!Read(0x140,4,out action))return Stop(0x5acf25,"Unknown action20 predicate input.");
        if(action==20)return Stop(0xe0a2c9,"Original action20 rejects command3.",NewOriginal701CommandDisposition.RejectedBeforeStore);
        if(!Read(0x140,4,out action))return Stop(0x5acf5a,"Unknown action23 predicate input.");
        if(action==23)return Stop(0xe0a2c9,"Original action23 rejects command3.",NewOriginal701CommandDisposition.RejectedBeforeStore);
        if(!Read(a8,4,out v))return Stop(0x5ad003,"Unknown command3 A8 predicate.");
        bool special=(v&2)!=0;
        if(!special)
        {
            if(!Read(0x1448,4,out flags))return Stop(0x5ad01b,"Unknown command3 flag400000.");special=(flags&0x400000)!=0;
            if(!special)
            {
                if(!Read(0x1388,2,out int word))return Stop(0x5ad028,"Unknown actual current1388 signed short.");
                if(!Type(0x5ad03c,unchecked((short)word),out int currentType))return Stop(0x5ad03c,"Current1388 metadata outside exact owned0/701 domain.");
                special=currentType==14;
            }
        }
        if(special)
        {
            if(!Type(0x5ad070,packed&0xffff,out int selectedType))return Stop(0x5ad070,"Unknown selected metadata type.");
            if(selectedType==20)return Stop(0xe0a2c9,"Original special predicate rejects selected type20.",NewOriginal701CommandDisposition.RejectedBeforeStore);
        }
        if(!Type(0x5ad0a2,packed&0xffff,out int candidateType))return Stop(0x5ad0a2,"Unknown selected metadata type.");
        if(candidateType==14)return Stop(0x5ad0b5,"Original type14 Player callback branch remains unsupported.");
        if(!Type(0x5ad224,packed&0xffff,out candidateType))return Stop(0x5ad224,"Unknown selected metadata type reread.");
        if(candidateType==50)return Stop(0x5ad237,"Original type50 Player notification branch remains unsupported.");
        //5ad3e7 returns1; caller then resolves its ACTUAL Player pool at13c.
        if(!Read(0x13c,4,out int index))return Stop(0x4b9f14,"Unknown actual Player index13c.");playerIndex=index;
        playerNull=pair.NewOriginalCommandPlayerSlotNull(index);
        if(playerNull!=true)return Stop(0x5acaed,"Actual non-null Player pool slot requires original flag40000 branch.");
        //kind3 skips all kind2/8/9 caller branches, reaches original reserve/store.
        if(!NewNative701QueueMatches()||before.Count!=0)return Stop(0x5acc2b,"Bounded producer requires the same empty actual FIFO and held view.");
        if(revision==long.MaxValue||state.Queue.MutationVersion==long.MaxValue)throw new OverflowException("Native command owner reservation exhausted before writes.");
        int tail=(before.RawHeadIndex+before.Count)%Recovered_RawNpcCommandQueue.Capacity;
        if(state.Queue.Recovered_StoreRaw(command.Value)!=Recovered_RawCommandStoreResult.StoredLocally)return Stop(0x5accdb,"Original FIFO full; store not performed.",NewOriginal701CommandDisposition.RejectedBeforeStore);
        pending=null;revision++;
        uint[] pcs={0x5acc46,0x5acc4f,0x5acc59,0x5acc63,0x5acc6d,0x5acc77};
        int[] words={command.Value.KindAt0x00,command.Value.OperandAt0x04,command.Value.OperandAt0x08,command.Value.OperandAt0x0c,command.Value.OperandAt0x10,command.Value.OperandAt0x14};
        for(int i=0;i<6;i++)writes.Add(new(pcs[i],0x144c+24*tail+4*i,4,unchecked((uint)words[i])));
        //Reuse the already recovered source suffix. Both independent global1C
        //reads come from this accepted source frame, not a wall clock or Host scan.
        new Recovered_QueuedCommandSuffix(new Native701SuffixMemory(this,writes),()=>{frames.Add(sourceFrame);return sourceFrame;}).RunAfterSuccessfulStore(QueuedSuffixMemory.Address);
        if(!NewNative701QueueMatches())throw new InvalidOperationException("Stored command lost same held FIFO/root-view agreement.");
        return Stop(0xe0a2c9,"Original command3 was stored on the same held FIFO; stop before handler return/common-loop stamp and command consumption.",NewOriginal701CommandDisposition.StoredLocally);
    }
    private bool NewNative701QueueMatches()
    {
        if(heldRoot is null||!Monitor.IsEntered(state.Gate)||!heldRoot.NewTryReadScalar(owner,0x14c4,1,out var count)||!heldRoot.NewTryReadScalar(owner,0x14c5,1,out var head))return false;
        var q=state.Queue.Capture();if(count!=(ulong)q.Count||head!=(ulong)q.RawHeadIndex)return false;
        for(int i=0;i<q.Pending.Count;i++)
        {
            int slot=(q.RawHeadIndex+i)%5;var c=q.Pending[i];int[] words={c.KindAt0x00,c.OperandAt0x04,c.OperandAt0x08,c.OperandAt0x0c,c.OperandAt0x10,c.OperandAt0x14};
            for(int j=0;j<6;j++)if(!heldRoot.NewTryReadScalar(owner,0x144c+24*slot+4*j,4,out var raw)||raw!=unchecked((uint)words[j]))return false;
        }
        return true;
    }
    private sealed class Native701SuffixMemory(FiniteWalkAuthority authority,List<NewNpcSkill701Write> trace):IExternal_QueuedCommandSuffixMemory
    {
        private readonly QueuedSuffixMemory memory=new(authority);
        public uint Read32(ulong address)=>memory.Read32(address);
        public void Write32(ulong address,uint value)
        {
            memory.Write32(address,value);int offset=checked((int)(address-QueuedSuffixMemory.Address));
            uint pc=offset switch{0x1448=>0x5acca5,0x18d8=>0x5cdf78,0x18e4=>0x5acccc,_=>throw new InvalidOperationException("Source suffix write outside scope.")};
            trace.Add(new(pc,offset,4,value));
        }
    }
}
