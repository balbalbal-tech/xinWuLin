using System.Collections.ObjectModel;
using Jianxia2.Server.GS.WalkDispatch;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class FiniteWalkAuthority
{
    // NEW whole-tail preflight under serialized stable observations. This deliberately
    // refuses unsupported later branches before this stage's mandatory c1 mutation;
    // it does not roll back prefix, action or maintenance. No sender is fabricated.
    private uint ApplyFiniteOuterTail(FiniteHeartbeatObservations o,List<FiniteHeartbeatTrace> trace)
    {
        void Mark(uint pc,string operation,int offset,long? value=null)=>trace.Add(new(pc,operation,offset,value));
        uint flags138=(uint)ReadHeld(0x138,4,0x4b9eee);
        bool player=(flags138&0x200)!=0;
        Mark(0x4b9eee,"read.flags138",0x138,flags138);
        FiniteHeartbeatPlayerObservations? p=null;
        if(player)
        {
            p=ResolveFinitePlayer(o);
            Mark(0x4d4f3c,"resolve.player",0x13c,p.Index13C.Value);
            uint flags=K(p.Flags8720C,0x4d49b8,"player8720c");
            Mark(0x4d49b8,"read.player8720c",0x8720c,flags);
            if((flags&0x40000)!=0)return 0x5aaeba;
            // Empty valid skill profile: actual child index and same root slot first.
            int childIndex=unchecked((int)(uint)ReadHeld(0x14d8,4,0x6b4afe));
            int rootIndex=K(root.RootPoolIndex0C,0x4bb42e,"root pool index");
            int count=K(root.PoolCount,0x4bb42e,"root pool count");
            Need(childIndex==rootIndex && childIndex>=0 && childIndex<count &&
                K(root.PoolSlotRootIdentity,0x4bb42e,"root pool slot")==root.Identity,
                0x4bb42e,"Skill child does not resolve this held root.");
            Mark(0x4bb42e,"resolve.skill.root",0x14d8,childIndex);
            // Source repeats these getters; stable owner observations are explicitly NEW.
            Mark(0x4b9eee,"read.skill.flags138",0x138,unchecked((long)ReadHeld(0x138,4,0x4b9eee)));
            p=ResolveFinitePlayer(o);Mark(0x4d4f3c,"resolve.skill.player",0x13c,p.Index13C.Value);
            int active=K(p.Active0C,0x4dcef4,"player+c");
            Mark(0x4dcef4,"read.player.active",0xc,active);
            Need(active!=0,0x4dcef4,"Ordinary live-player profile requires nonzero active field.");
            uint skillCount=(uint)ReadHeld(0x17b0,4,0x6b4b8c);
            Mark(0x6b4b8c,"read.skill.count",0x17b0,skillCount);
            Need(skillCount==0,0x6b4b8c,"Nonempty skill tail unsupported.");
        }
        uint outerFlags=(uint)ReadHeld(0x1448,4,0x4d48e2);
        Mark(0x4d48e2,"read.flags1448.1000",0x1448,outerFlags);
        Need((outerFlags&0x1000)==0,0x5c3696,"Flag1000 tail unsupported.");
        outerFlags=(uint)ReadHeld(0x1448,4,0x4d48e2);
        Mark(0x4d48e2,"read.flags1448.400000",0x1448,outerFlags);
        Need((outerFlags&0x400000)==0,0x5a9398,"Flag400000 tail unsupported.");
        int old=unchecked((int)(uint)ReadHeld(0x1c0+4*0xc1,4,0x5aad05));
        Mark(0x5aad05,"read.attribute.c1",0x1c0+4*0xc1,old);
        bool trigger=false;
        Mark(0x4b9eee,"read.trigger.flags138",0x138,unchecked((long)ReadHeld(0x138,4,0x4b9eee)));
        if(player && metric is not null)
        {
            ReadCurrentMetricWorld();
            Mark(0x5ffbe0,"NEW.metric-world.owned-membership",-1);
            Mark(0x6cf6ca,"NEW.metric-world.explicit-no-gameplay-triggers",-1,0);
        }
        else if(player)
        {
            var location=K(state.Data.Location,0x5ffbe0,"current location");
            // NEW ordinary in-world bound; source negative/null region path not admitted.
            var currentWorld=world.Capture();
            Need(location.Map>=0 && location.Map==currentWorld.Map && location.Region>=0 &&
                location.Region==currentWorld.Region && location.Region<currentWorld.RegionCount &&
                K(root.OwnsCurrentOccupancy,0x5ffbe0,"owned occupancy"),0x5ffbe0,"Current player region authority invalid.");
            Mark(0x5ffbe0,"resolve.owned.region",0x7c,location.Region);
            if(location.CellX>=0 && location.CellX<16 && location.CellY>=0 && location.CellY<32)
            {
                int? cell=currentWorld.Trigger(location.CellX,location.CellY);
                Need(cell.HasValue,0x6cf6ca,"Unknown current trigger cell.");
                uint bits=unchecked((uint)cell!.Value);
                Mark(0x6cf6ca,"read.trigger.xmajor",0x970+4*(32*location.CellX+location.CellY),bits);
                trigger=bits is 0xa18ead86 or 0x6cd626ff or 0x6ead2f84 or 0x6864d509 or 0x6a33da9e or 0x678ac023;
            }
            else Mark(0x6cf6ca,"source.out-of-range.trigger-zero",-1,0);
        }
        int next=trigger?old|0x4000:old&~0x4000;
        // Safety preflight, not source ordering. Missing/mismatched owner cannot be null-skipped.
        Need(heldRoot!.NewAttributeOwnerIsSelf(owner),0x60acf7,"Actual attribute owner is not this held root.");
        if(player)
        {
            p=ResolveFinitePlayer(o);
            uint playerFlags=K(p.Flags8721C,0x4e4a02,"player8721c");
            Need(((playerFlags&2)!=0)==((next&8)!=0),0x4e48fc,"Unsynchronized flag2 needs unimplemented typed sender; NEW preflight refuses before c1 write.");
        }
        int timer=unchecked((int)(uint)ReadHeld(0x1920,4,0x5ce470));
        Need(timer<=0,0x5ce470,"Positive1920 helper unsupported.");
        int kind=K(state.Data.Kind15C,0x5aeba2,"kind15c");
        Need(kind!=7,0x5aeba2,"Kind7 outer owner/timer tail unsupported.");
        var attrs=new Dictionary<int,int>(state.Data.Attributes){[0xc1]=next};
        var after=state.Data with {Attributes=new ReadOnlyDictionary<int,int>(attrs)};
        // All validation/allocation finished. Mandatory write even when unchanged.
        ApplyOuterC1Prepared(old,next,after);revision++;
        Mark(0x60acee,"write.attribute.c1.mode0",0x1c0+4*0xc1,next);
        Mark(0x60acf7,"read.attribute.owner.same-root",0xc50);
        Mark(0x4b9eee,"read.owner.flags138",0x138,flags138);
        if(player)
        {
            Mark(0x4d4f3c,"resolve.writer.player",0x13c,p!.Index13C.Value);
            Mark(0x60acf7,"read.attribute.c1.bit8",0x1c0+4*0xc1,next);
            Mark(0x4e4a02,"read.player.flag2.equal-no-send",0x8721c,p.Flags8721C.Value);
        }
        Mark(0x5ce470,"read.signed1920",0x1920,timer);
        Mark(0x5aeba2,"read.kind",0x15c,kind);
        Mark(0x5aaec4,"source.return",-1);
        return 0x5aaec4;
    }
}
