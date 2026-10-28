using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.CandidateGate;
using GsAiStaticRecovery.RecursivePredicate;
using GsAiStaticRecovery.Position;
namespace GsAiStaticRecovery.CommandValidation;

// Full5ACCE2..5AD3F6 control projection; native dependencies remain required.
// Return0/1 here is evidence-backed gate output, NOT producer success/execution.
public sealed class ValidationCore
{
    readonly IValidationRoots roots;readonly IValidationNative n;readonly IValidationMemory memory;
    readonly PositionCore position;
    public ValidationCore(IValidationRoots roots,IValidationNative native,IValidationMemory memory,IPositionRoots positionRoots)
    {
        this.roots=roots??throw new ArgumentNullException(nameof(roots));n=native??throw new ArgumentNullException(nameof(native));
        this.memory=memory??throw new ArgumentNullException(nameof(memory));position=new PositionCore(positionRoots);
    }
    public int Gate5ACCE2(IValidationActorImage a,int command,int p1,int p2,int p3,int p4)
    {
        // P1/P4 are saved in original prologue but never read again in this FDE.
        if((Read32(a,0x140)==5&&command!=9)||Read32(a,0x140)==6)return 0;
        if(command==8||command==9)return 1;
        if(Byte1360Nonzero5D0566(a)!=0&&unchecked((uint)command)<=28u&&
            ((1u<<command)&0x1402c000u)!=0)
        {
            if(CommandProducerCore.Flags138And200_4B9EEE(a)!=0)
            {
                IPredicateActorImage? related=n.Resolve5FFB94(a);
                if(related!=null)n.Notify4E7A20(related,roots.ReadMessageAddressAE100(),3);
            }
            return 0; // notification result cannot turn rejection into acceptance
        }
        if(CommandProducerCore.Flags138And200_4B9EEE(a)!=0)
        {
            IPredicateActorImage? related=n.Resolve5FFB94(a);
            if(related!=null&&CommandProducerCore.RelatedFlags4D49B8(related,0x1000)!=0)return 0;
        }
        if((RecursivePredicateCore.Attribute4D483A(a,0xa8)>>6)==2&&
            command!=18&&command!=5&&command!=11&&command!=10)return 0;
        if((RecursivePredicateCore.Attribute4D483A(a,0xc1)&8)!=0&&
            command!=18&&command!=24&&command!=25&&command!=5&&command!=11&&command!=10)return 0;
        if((RecursivePredicateCore.Attribute4D483A(a,0xa8)>>6)==1||
            (RecursivePredicateCore.Attribute4D483A(a,0xa8)>>6)==3)return 0;
        if(RecursivePredicateCore.ActionEquals4D4906(a,20)!=0&&command!=21)return 0;
        if(RecursivePredicateCore.ActionEquals4D4906(a,23)!=0)return command==2||command==23?1:0;
        if(command==6||command==7)
        {
            if(Read32(a,0x140)!=0||QueueCount5D6EDA(a.QueueAddress144C())>0)return 0;
        }
        else if(command==3)
        {
            bool checkSelectedType=(RecursivePredicateCore.Attribute4D483A(a,0xa8)&2)!=0;
            if(!checkSelectedType)checkSelectedType=CandidateGateCore.Flags4D48E2(a,0x400000)!=0;
            if(!checkSelectedType)
            {
                int actualId=a.ReadI16(0x1388);
                checkSelectedType=roots.ReadSkillManager().Query5D7250(actualId)==14;
            }
            int selectedId=p3&0xffff;
            if(checkSelectedType&&roots.ReadSkillManager().Query5D7250(selectedId)==20)return 0;
            // Fresh query even when the just-observed same ID had another type.
            if(roots.ReadSkillManager().Query5D7250(selectedId)==14)
            {
                // Capture region BEFORE subworld, then fetch receiver root.
                int region=Read32(a,0x7c),world=Read32(a,0x74);
                int index=roots.ReadRegionManager3420().RegionUid64140A(world,region,unchecked((uint)p2));
                IPredicateActorImage? target=null;
                if(index>0)target=RecursivePredicateCore.PoolLookup4BB42E(roots.ReadActorPool12A9E8(),index);
                if(index<=0||target==null)return 0;
                int templateId=TemplateId4D48CE(target);
                IValidationTemplateImage template=roots.ReadTemplateManager().Lookup5F816A(templateId);
                if(template.ReadU8(0x44)==14)return 0; // no invented template null guard
                Position32 point=position.PositionValue5FFC8A(new PositionActor(target));
                int dx=n.Direction5D787E(memory.ReadI8(target,0x94),64);
                int x=unchecked(point.X-((unchecked(dx*3)<<5)>>10));
                int dy=n.Direction5D7854(memory.ReadI8(target,0x94),64);
                int y=unchecked(point.Y-((unchecked(dy*3)<<5)>>10));
                if(n.Navigate5EA968(a,0x118,x,y,1)==0)return 0;
            }
            if(roots.ReadSkillManager().Query5D7250(selectedId)==50)
            {
                IPredicateActorImage? related=n.Resolve5FFB94(a);
                if(related!=null&&related.ReadI32(0x2fc)>=0)
                {
                    object dispatcher=n.DispatcherC8D948();
                    n.InvokeC8DA2A(dispatcher,14,0x1387660,related,selectedId,0,null,0);
                    int index=related.ReadI32(0x2fc); // fresh AFTER required invocation
                    roots.ReadSender2950().Send64F77A(index,32,0);
                }
                return 0;
            }
        }
        else if(command==2)
        {
            if(Read32(a,0x15c)==3)return 0;
            int actualId=a.ReadI16(0x1388);
            if(roots.ReadSkillManager().Query5D7250(actualId)==14&&
                (Read32(a,0x140)==15||Read32(a,0x140)==14||Read32(a,0x140)==16))return 0;
            if((RecursivePredicateCore.Attribute4D483A(a,0xa8)&2)!=0||
                CandidateGateCore.Flags4D48E2(a,0x400000)!=0)return 0;
            if(Read32(a,0x15c)==5)
            {
                if(Read32(a,0x74)<0)return 0;
                int requestedWorld=p3&0xffff;
                IPositionWorldTable worlds=roots.ReadWorldTable5AD3B7();
                int world=Read32(a,0x74); // fresh index AFTER capturing the root/base
                int actualWorld=worlds.AtByteOffset((long)world*0xc70)!.ReadI32(0x10);
                if(requestedWorld!=actualWorld)return 0;
            }
        }
        return 1;
    }
    static int Read32(IValidationActorImage actor,int offset)=>((IPredicateActorImage)actor).ReadI32(offset);
    // These three new tiny wrappers are full FDEs, not inferred gameplay names.
    public static int Byte1360Nonzero5D0566(ICommandActorImage a)=>a.ReadI8(0x1360)!=0?1:0;
    public static int QueueCount5D6EDA(ICommandQueueImage q)=>q.ReadI8(0x78);
    public static int TemplateId4D48CE(IPredicateActorImage a)=>a.ReadI32(0x1380);
    // Address/type view only; same target storage, no snapshot or extra reads.
    sealed class PositionActor(IPredicateActorImage actor):IPositionActorImage
    {public int ReadI32(int offset)=>actor.ReadI32(offset);}
}
