namespace GsAiStaticRecovery.Compiled;

// Static instruction-backed specialization ONLY for unchanged dfcec0 registry3
// constructor/vtable image. Not a generic mutable-member-pointer interpreter.
// Unknown native operations are mandatory boundaries, never fabricated gameplay.
public sealed class ActiveAttack2Core
{
    private readonly IActiveAttack2Native n;
    public ActiveAttack2Core(IActiveAttack2Native native)=>n=native??throw new ArgumentNullException(nameof(native));

    // 58b392..58b442. The second clock read and repeated pointer reads are retained.
    public int Schedule58B392(IHolderImage holder)
    {
        uint first=n.Frame4D4A8A();
        if(!RecoveredAiScalarLeaves.IsScheduleDue(first,holder.ReadU32(0),holder.ReadU32(0x1c)))return 0;
        if(holder.ReadCurrentA8()!=null && holder.ReadOwnerB8()!=null)
        {
            object vtableOwner=holder.ReadCurrentA8()!;
            IActorImage owner=holder.ReadOwnerB8()!;
            object receiver=holder.ReadCurrentA8()!;
            _=n.DispatchAiVirtual10(vtableOwner,receiver,owner);
        }
        holder.WriteU32(0,n.Frame4D4A8A());
        return 1;
    }

    // e09052..e09b42, fixed registry3 member slots. Returns1 even when no action.
    public int TickE09052(IActorImage a)
    {
        unchecked
        {
            if(n.ActorVirtual10(a)==0)return 1;
            if(a.ReadI32(0xf64)>0 && n.ReadGlobalI32(0x1c)-a.ReadI32(0xf64)>n.ReadGlobalI32(0x126f94)*18)
            {
                n.RestoreBaseline58B2A4(a); a.WriteI32(0xf64,0); ClearTarget(a); return 1;
            }
            if(a.ReadU32(0xefc)!=0)
            {
                int idx=ResolveExistingTargetE0B0FA(a);
                IActorImage? b=null; bool valid=false;
                if(idx>0)
                {
                    b=n.PoolLookup4BB42E(idx); // intentionally repeats resolver lookup
                    if(b!=null &&
                       (a.ReadI16(0xd6)>n.Attribute4D483A(b,0xc0) || a.ReadI16(0xd6)>b.ReadI16(0xd6) ||
                        n.Flags138And2004B9EEE(a)!=0 || n.Flags1448And4D48E2(a,0x4000)!=0) &&
                       n.RecursivePredicate5D0C1A(a)==0)
                        valid=n.Flags1448And4D48E2(a,0x4000)!=0 ||
                              n.ReadGlobalI32(0x1c)-a.ReadI32(0xf20)<n.ReadGlobalI32(0x126f88)*18;
                    // token20=49, so original token41 exemption is FALSE for this specialization.
                }
                if(!valid){ClearTarget(a);return 1;}
                if(n.ActionEquals4D4906(b!,5)!=0){_=TryAttackThenApproachE0B1E8(a,b);return 1;}
                if(n.Flags1448And4D48E2(b!,8)!=0){ClearTarget(a);return 1;}
                int elapsed=(int)n.Frame4D4A8A()-a.ReadI32(0xf1c);
                int f18First=a.ReadI32(0xf18),f18Second=a.ReadI32(0xf18);
                int attr=n.Attribute4D483A(a,0x2f);
                int threshold=f18First+(f18Second*attr)/100;
                if(elapsed>threshold && SelectAndRequestE09E1C(a,b!)!=0)
                {
                    a.WriteI32(0xf68,0);
                    a.WriteI32(0xf20,n.ReadGlobalI32(0x1c));
                    a.WriteI32(0xf1c,n.ReadGlobalI32(0x1c));
                    a.WriteI32(0xf60,n.ReadGlobalI32(0x1c));
                    return 1;
                }
                _=ApproachOrEscapeE0B4D0(a,b); return 1;
            }
            if(a.ReadI32(0xf08)>0){a.WriteI32(0xf08,0);a.WriteU32(0xf04,0);return 1;}
            // constructor member90/60/70 are zero; member50=79→e0a656.
            int found=ProactiveIndexE0A656(a);
            if(found!=0)
            {
                IActorImage? b=n.PoolLookup4BB42E(found);
                if(b!=null && n.Distance4CA0A4(n.Index4D48BC(a),found)<a.ReadI32(0xf10) &&
                   (n.Flags138And2004B9EEE(a)!=0 || a.ReadI16(0xd6)>n.Attribute4D483A(b,0xc0) ||
                    a.ReadI16(0xd6)>b.ReadI16(0xd6)))
                {
                    a.WriteI32(0xf20,n.ReadGlobalI32(0x1c));
                    a.WriteU32(0xefc,n.Uid4B9ECA(b)); a.WriteI32(0xf00,found);a.WriteI32(0xf24,0);
                }
                return 1; // no attack, runner-up search or idle fallback on rejected acquisition
            }
            _=IdleWanderE0AA56(a);return 1;
        }
    }
    private static void ClearTarget(IActorImage a)
    {a.WriteU32(0xefc,0);a.WriteI32(0xf00,0);a.WriteI32(0xf24,1);a.WriteI32(0xf5c,0);}

    // e0b0fa..e0b1e7. No added positive-index guard before the original pool lookup.
    public int ResolveExistingTargetE0B0FA(IActorImage a)
    {
        if(a.ReadU32(0xefc)==0)return 0;
        uint uid=a.ReadU32(0xefc);int region=a.ReadI32(0x7c),world=a.ReadI32(0x74);
        int idx=n.RegionUid64140A(world,region,uid);IActorImage? b=n.PoolLookup4BB42E(idx);
        if(b==null || n.ActionEquals4D4906(b,5)!=0 || n.ActionEquals4D4906(b,6)!=0 ||
           n.Flags1448And4D48E2(b,0x80000)!=0 || n.RecursivePredicate5D0C1A(b)!=0)return 0;
        return idx;
    }
    // e0a656..e0a6d9: reject final winner only, no retry of second-best candidate.
    public int ProactiveIndexE0A656(IActorImage a)
    {
        IActorImage? winner=n.Search641C32(a,a.ReadI32(0xf10));
        return winner!=null && n.Flags1448And4D48E2(winner,0x80000)==0?n.Index4D48BC(winner):0;
    }
    // e0b1e8..e0b279: successful selection returns0 here; fallback returns approach result.
    public int TryAttackThenApproachE0B1E8(IActorImage? a,IActorImage? b)
        =>a!=null && b!=null && SelectAndRequestE09E1C(a,b)==0?ApproachOrEscapeE0B4D0(a,b):0;

    // 58b442..58b5d1. Every visited slot draws, including zero/negative weights.
    public SkillChoice SelectFourSlots58B442(IActorImage a)
    {
        unchecked
        {
            int total=0;for(int i=0;i<4;i++)total+=a.ReadI32(0xef8+0x54+4*i);
            if(total<=0)return new(-1,0,0);
            int largest=0,fallback=0;
            for(int i=0;i<4;i++)
            {
                int offset=0xef8+0x54+4*i;
                if(a.ReadI32(offset)>largest){largest=a.ReadI32(offset);fallback=i;}
                int weight=a.ReadI32(offset); // separate native read before rand
                int remainder=n.LibcRand44BEE8()%total;
                if(weight>remainder)return new(i,a.ReadI32(0xef8+0x34+4*i),a.ReadI32(0xef8+0x44+4*i));
            }
            return new(fallback,a.ReadI32(0xef8+0x34+4*fallback),a.ReadI32(0xef8+0x44+4*fallback));
        }
    }
    // e09e1c..e0a2dd: selection/request, NOT accepted cast or actual skill execution.
    public int SelectAndRequestE09E1C(IActorImage a,IActorImage b)
    {
        unchecked
        {
            SkillChoice chosen=SelectFourSlots58B442(a);int id=chosen.Id,level=chosen.Level;
            if(n.Flags1448And4D48E2(a,0x4000)!=0)
            {
                int attr2=n.Attribute4D483A(a,2),attr1=n.Attribute4D483A(a,1);
                if(attr1<=0)return 0;
                int ratio=attr1>10000?attr2/(attr1/100):(attr2*100)/attr1;
                int template=n.TemplateId4D48CE(a);byte[] text=new byte[64];
                int changed=n.BossOverride935066(template,ratio,a.ReadI32(0x1840),a,0xf6c,ref id,ref level,text);
                if(text[0]!=0)n.TextEffect5AB1B0(a,7,text,n.Strlen44B3D8(text),0,0,0);
                if(changed!=0 && id>0 && level>0 &&
                   (n.OwnedSkill56D5EE(a,id)==0 || n.OwnedSkillValue4F24E6(a,id,1)!=level))
                    _=n.RegisterSkill6B2E4C(a,id,level,1,0);
                a.WriteU8(0xf82,(byte)ratio);
            }
            if(id<=0)return 0;
            if(n.CurrentSkillId56D63C(a)!=id || n.CurrentSkillLevel56D652(a)!=level)
                _=n.TrySetCurrent5C115E(a,id,level);
            int otherIndex=n.Index4D48BC(b),selfIndex=n.Index4D48BC(a);
            int distance=n.Distance4CA0A4(selfIndex,otherIndex);
            if(distance>=n.CurrentSkillRange56D66A(a))return 0;
            ISkillImage? skill=n.SkillLookup6C0140(id,level,0,-1);
            if(skill!=null)
            {
                int type=n.SkillVirtual10(skill,4);
                if(type!=3 && type!=25 && !(type==0 && n.ActionEquals4D4906(a,7)!=0))
                {
                    int valid=n.SkillVirtual18(skill,1,level);int encoded=(level<<16)+id;
                    uint uid=n.Uid4B9ECA((valid&2)!=0?a:b);
                    n.Command5ACA52(a,new(3,-1,(int)uid,encoded,0,0,0,0));
                }
            }
            return 1; // null skill and type rejection STILL reset common-tick stamps
        }
    }
    // e0b4d0..e0b727. Escape9 switch is NOT a return-home operation.
    public int ApproachOrEscapeE0B4D0(IActorImage? a,IActorImage? b)
    {
        unchecked
        {
            if(a==null || b==null)return 0;
            Point32 self=n.Position5FFC8A(a),other=n.Position5FFC8A(b);
            int dx=RecoveredAiScalarLeaves.AbsWrap(self.X-other.X),dy=RecoveredAiScalarLeaves.AbsWrap(self.Y-other.Y);
            if(n.Flags1448And4D48E2(a,0x4000)==0 &&
               n.ReadGlobalI32(0x1c)-a.ReadI32(0xf60)>n.ReadGlobalI32(0x126f90)*18 &&
               a.ReadI32(0xf68)>=n.ReadGlobalI32(0x126f98))
            {
                a.WriteI32(0xf68,0);a.WriteI32(0xf60,0);a.WriteI32(0xf20,0);
                n.SwitchCurrent58B248(a,9);a.WriteI32(0xf64,n.ReadGlobalI32(0x1c));return 1;
            }
            int standOff=RecoveredAiScalarLeaves.StandOff(n.CurrentSkillRange56D66A(a));
            int threshold=standOff+16;
            if(dx>threshold || dy>threshold)
            {
                Point32 point=n.ApproachPoint641FAA(self,other,standOff);
                n.Command5ACA52(a,new(2,point.X,point.Y,a.ReadI32(0x70),0,0,0,0));
            }
            return 1;
        }
    }
    // 6412b4 arithmetic with externally owned original-compatible LCG draws.
    public Point32 RandomSquare6412B4(Point32 center,int width)
    {
        if(width==0)return center;
        uint x=n.LcgF628C6(unchecked((uint)width)),y=n.LcgF628C6(unchecked((uint)width));
        var point=RecoveredAiCategoryLeaves.WanderPoint(center.X,center.Y,width,x,y);
        return new(point.X,point.Y);
    }
    // e0aa56..e0ab19, ignores command acceptance and returns1 on request branch.
    public int IdleWanderE0AA56(IActorImage a)
    {
        if(!RecoveredAiCategoryLeaves.WanderGate(n.LibcRand44BEE8()))return 0;
        Point32 point=RandomSquare6412B4(n.Position5FFC8A(a),512);
        n.Command5ACA52(a,new(2,point.X,point.Y,a.ReadI32(0x70),0,0,0,0));return 1;
    }
}
