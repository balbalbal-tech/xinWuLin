// STATIC RECOVERY ONLY, NOT EXECUTABLE C++ AND NOT A LIVE-AI IMPLEMENTATION.
// ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.
// Every arithmetic add/sub/mul marked wrap32 is x86 DWORD wrapping; signed
// comparisons are intentional. Unknown/native callees are explicit boundaries.
// N32/N16/N8 and AI64 are offset reads, NOT a proposed portable object layout.

// Complete FDE 58b392..58b442. actor tick calls this at 5aaa5e with actor+ef8.
int Recovered_58b392_Schedule(Holder h) {
    uint first = Native_4d4a8a_ReadGlobal1c(); // not wall time; receiver ignored
    if (wrap32(first - h.u32[0]) <= h.u32[0x1c]) return 0; // unsigned <=
    if (h.ptr[0xa8] != null && h.ptr[0xb8] != null)
        NativeVirtual(h.ptr[0xa8], 0x10)(h.ptr[0xa8],h.ptr[0xb8]);
        // KActiveAttack2AI AND KEscapeAI resolve this slot to e09052.
    h.u32[0] = Native_4d4a8a_ReadGlobal1c(); // a second actual read
    return 1; // may have skipped callback; does not mean an attack happened.
}

// Complete FDE e0b0fa..e0b1e7. AI member+a0 token c1 -> vslot c0.
int Recovered_e0b0fa_ResolveExistingTarget(AI ai, Actor actor, Ignored arg3) {
    if (actor.u32[0xefc] == 0) return 0;
    int index = Native_64140a_RegionUidLookup(
        GlobalFunction+0x3420,actor.i32[0x74],actor.i32[0x7c],actor.u32[0xefc]);
    Actor other = Native_4bb42e_PoolLookup(GlobalVariable.ptr[0x12a9e8],index);
    if (other == null) return 0;
    if (Native_4d4906_ActionEquals(other,5)) return 0;
    if (Native_4d4906_ActionEquals(other,6)) return 0;
    if (Native_4d48e2_Flags1448And(other,0x80000)) return 0;
    if (Native_5d0c1a_RecursiveAttributePredicate(other)) return 0;
    return index; // caller separately requires signed index>0, relooks up pointer.
}

// Complete FDE e0b4d0..e0b727, active class member+c0 token e1 -> vslot e0.
// It is an approach-or-switch-to-escape decision, NOT a return-home function.
int Recovered_e0b4d0_ApproachOrEscape(AI ai, Actor actor, Actor other) {
    if (actor == null || other == null) return 0;
    (int ax,int ay) = Native_5ffc8a_Position(actor);
    (int bx,int by) = Native_5ffc8a_Position(other);
    int dx = AbsWrap32(wrap32(ax-bx)); // INT_MIN stays negative, no repair.
    int dy = AbsWrap32(wrap32(ay-by));
    if (!Native_4d48e2_Flags1448And(actor,0x4000)
        && signed(wrap32(GlobalVariable.i32[0x1c]-actor.i32[0xf60]))
           > signed(wrap32(GlobalVariable.i32[0x126f90]*18))
        && actor.i32[0xf68] >= GlobalVariable.i32[0x126f98]
        && !(ai.u64[0x20]==0x41 && ai.i64[0x28]==0)) {
        // e0b5f4..e0b650. Native emits these in this order.
        actor.i32[0xf68]=0; actor.i32[0xf60]=0; actor.i32[0xf20]=0;
        Native_58b248_SwitchCurrentRegistry(actor+0xef8,9); // baseline retained
        actor.i32[0xf64]=GlobalVariable.i32[0x1c]; // fresh read after switch
        return 1;
    }
    int range = Native_56d66a_CurrentSkillEffectiveRange(actor); // not raw UseRange
    int standOff = truncTowardZero(signed(wrap32(range*2))/3);
    if (standOff <= 39) standOff=40;
    int threshold = wrap32(standOff+16);
    if (dx>threshold || dy>threshold) {
        (int x,int y) = Native_641faa_ApproachPoint(ax,ay,bx,by,standOff);
        Native_5aca52_Command(actor,2,x,y,actor.i32[0x70],0,0,0,0);
        // Return ignored. This call is not proof of accepted movement/pathing.
    }
    return 1; // also returns1 when already inside the rectangle, no command.
}

// Complete FDE e0a4c2..e0a5c5. KEscapeAI constructor sets member+30=0x69,
// so e09052's interval-qualified action dispatch calls this, not skill selection.
int Recovered_e0a4c2_EscapePointCommand(AI ai, Actor actor, Actor other) {
    if (actor==null || other==null) return 0;
    (int bx,int by)=Native_5ffc8a_Position(other); // order: other first
    (int ax,int ay)=Native_5ffc8a_Position(actor);
    int x=wrap32(wrap32(ax*2)-bx), y=wrap32(wrap32(ay*2)-by);
    x=wrap32(x + (x>ax ? 200 : -200)); // equality chooses -200
    y=wrap32(y + (y>ay ? 200 : -200));
    Native_5aca52_Command(actor,2,x,y,actor.i32[0x70],0,0,0,0);
    return 1; // command return ignored; not path/nav success.
}

// Complete FDE 6422fe..64255e, entered with relationMask8, excludeUid0,
// allowWithout_5d0b00=0 by the e0a656 -> 641c32 -> 641ab4 path.
Actor Recovered_6422fe_SearchOneList(Actor actor,int vision,int relationMask,
    List list,out int bestDistance,uint excludeUid,int allowWithout_5d0b00) {
    Actor best=null; bestDistance=65535;
    (int ax,int ay)=Native_5ffc8a_Position(actor);
    for (Node n=Native_4f23a8_First(list); n!=null; n=Native_4f230c_Next(n)) {
        Actor candidate=Native_4bb42e_PoolLookup(GlobalVariable.ptr[0x12a9e8],n.i32[0x18]);
        if(candidate==null || candidate.u32[8]==excludeUid) continue;
        int relation = actor.i32[0x15c]==13
           ? Native_4c8f0a_RelationByIndex(GlobalVariable+0x28,actor.i32[0xc],candidate.i32[0xc],0)
           : Native_4c8dc8_RelationByPointer(GlobalVariable+0x28,actor,candidate);
        if((relation&relationMask)==0) continue;
        if(allowWithout_5d0b00==0 && Recovered_5d0b00_CandidateGate(candidate)==0) continue;
        if(candidate.i32[0x140]==5 || candidate.i32[0x140]==6) continue;
        if(Native_4d483a_Attribute(candidate+0x1c0,0xc2)&1) continue;
        (int bx,int by)=Native_5ffc8a_Position(candidate);
        int d=wrap32(AbsWrap32(wrap32(ax-bx))+AbsWrap32(wrap32(ay-by)));
        if(d<vision && d<bestDistance) {bestDistance=d;best=candidate;}
        // signed comparisons; equal distance retains earlier list node.
    }
    return best;
}
// 641ab4: search own region+8 list, then eight neighbor indices at region+128
// in order 0..7 (skip index<0), replacing only when neighbor distance is smaller.
// e0a656 THEN rejects winner.flags1448&80000 and returns0; it does NOT retry
// runner-up. e09052 relooks selected index up and applies more postfilters.

// e09052..e09b42 specialized ONLY to constructor member images of registry3
// KActiveAttack2AI or registry9 KEscapeAI, with unchanged member tokens/adjustors.
// Native memory reads are NOT automatically coalesced across calls.
int Recovered_e09052_CommonTick_Class3Or9(AI ai,Actor a) {
    if(NativeVirtual(a,0x10)(a)==0)return 1; // KNpc address point+10 -> 5d74e8 ->1
    if(a.i32[0xf64]>0
       && signed(wrap32(GlobalVariable.i32[0x1c]-a.i32[0xf64]))
          >signed(wrap32(GlobalVariable.i32[0x126f94]*18))) {
        Native_58b2a4_RestoreBaseline(a+0xef8);
        a.i32[0xf64]=0; a.u32[0xefc]=0; a.i32[0xf00]=0;
        a.i32[0xf24]=1; a.i32[0xf5c]=0; return 1;
    }
    if(a.u32[0xefc]!=0) {
        int idx=Recovered_e0b0fa_ResolveExistingTarget(ai,a,0);
        Actor b=null; bool valid=false;
        if(idx>0) {
            b=Native_4bb42e_PoolLookup(GlobalVariable.ptr[0x12a9e8],idx);
            if(b!=null
               && (a.s16[0xd6]>Native_4d483a_Attribute(b+0x1c0,0xc0)
                   ||a.s16[0xd6]>b.s16[0xd6]
                   ||Native_4b9eee_Flags138And200(a)!=0
                   ||Native_4d48e2_Flags1448And(a,0x4000)!=0)
               && Native_5d0c1a_RecursiveAttributePredicate(a)==0) {
                // e09293..e09312. For BOTH pinned constructor images token20=49,
                // so the generic special token41/adjustor0 exemption is false.
                valid=Native_4d48e2_Flags1448And(a,0x4000)!=0
                  ||signed(wrap32(GlobalVariable.i32[0x1c]-a.i32[0xf20]))
                     <signed(wrap32(GlobalVariable.i32[0x126f88]*18));
            }
        }
        if(!valid) {a.u32[0xefc]=0;a.i32[0xf00]=0;a.i32[0xf24]=1;a.i32[0xf5c]=0;return 1;}
        // The resolver's previous action check does not license deleting this reread.
        if(Native_4d4906_ActionEquals(b,5)!=0) {
            if(ai.isRegistry3) Native_e0b1e8_TryAttackThenApproach(ai,a,b);
            else Native_e0b27a_CallEscape(ai,a,b);
            return 1;
        }
        if(Native_4d48e2_Flags1448And(b,8)!=0) {
            a.u32[0xefc]=0;a.i32[0xf00]=0;a.i32[0xf24]=1;a.i32[0xf5c]=0;return 1;
        }
        int elapsed=wrap32(Native_4d4a8a_ReadGlobal1c()-a.i32[0xf1c]);
        int firstF18=a.i32[0xf18],secondF18=a.i32[0xf18];
        int attr=Native_4d483a_Attribute(a+0x1c0,0x2f);
        int threshold=wrap32(firstF18+truncTowardZero(signed(wrap32(secondF18*attr))/100));
        if(elapsed>threshold) {
            int r=ai.isRegistry3 ? Recovered_e09e1c_SelectAndRequest(ai,a,b)
                                 : Recovered_e0a4c2_EscapePointCommand(ai,a,b);
            if(r!=0) {
                a.i32[0xf68]=0;
                a.i32[0xf20]=GlobalVariable.i32[0x1c];
                a.i32[0xf1c]=GlobalVariable.i32[0x1c];
                a.i32[0xf60]=GlobalVariable.i32[0x1c]; // third separate read
                return 1;
            }
        }
        // class3 member+c0=e1; class9 left it zero in e08b78.
        if(ai.isRegistry3) Recovered_e0b4d0_ApproachOrEscape(ai,a,b);
        return 1;
    }
    if(a.i32[0xf08]>0) {a.i32[0xf08]=0;a.u32[0xf04]=0;return 1;}
    // Both classes: member90/60/70=0, member50=79 -> e0a656.
    int idx=Native_e0a656_ProactiveIndex(ai,a,0);
    if(idx!=0) {
        Actor b=Native_4bb42e_PoolLookup(GlobalVariable.ptr[0x12a9e8],idx);
        if(b!=null
           && Native_4ca0a4_Distance(GlobalVariable+0x28,a.i32[0xc],idx)<a.i32[0xf10]
           && (Native_4b9eee_Flags138And200(a)!=0
               ||a.s16[0xd6]>Native_4d483a_Attribute(b+0x1c0,0xc0)
               ||a.s16[0xd6]>b.s16[0xd6])) {
            a.i32[0xf20]=GlobalVariable.i32[0x1c];
            a.u32[0xefc]=Native_4b9eca_ReadUid(b);
            a.i32[0xf00]=idx; a.i32[0xf24]=0;
        }
        return 1; // no attack on this acquisition tick, no fallback on rejection.
    }
    Native_e0aa56_IdleWander(ai,a,0); // rand()&15==0 gates command2 via6412b4
    return 1;
}

// Complete FDE 58b442..58b5d1. Caller provides output pointers; pseudocode assumes
// nonnull outputs, as actual e09e1c does. Arbitrary DWORD sum also wraps natively.
int Recovered_58b442_SelectFourSlots(Holder h,out int id,out int level) {
    int total=0;
    for(int i=0;i<4;i++)total=wrap32(total+h.i32[0x54+4*i]);
    if(total<=0){id=0;level=0;return -1;}
    int largest=0,fallback=0;
    for(int i=0;i<4;i++) {
        int weight=h.i32[0x54+4*i];
        if(weight>largest){largest=weight;fallback=i;}
        int draw=NativeImportedRand_44bee8(); // fresh EVERY slot, even weight<=0
        int remainder=signedRemainder(draw,total);
        if(weight>remainder){id=h.i32[0x34+4*i];level=h.i32[0x44+4*i];return i;}
    }
    id=h.i32[0x34+4*fallback];level=h.i32[0x44+4*fallback];return fallback;
}

// Complete FDE e09e1c..e0a2dd, leaves native skill/boss/cast callees explicit.
int Recovered_e09e1c_SelectAndRequest(AI ai,Actor a,Actor b) {
    int id,level;
    int ignoredIndex=Recovered_58b442_SelectFourSlots(a+0xef8,out id,out level);
    if(Native_4d48e2_Flags1448And(a,0x4000)!=0) {
        int attr2=Native_4d483a_Attribute(a+0x1c0,2);
        int attr1=Native_4d483a_Attribute(a+0x1c0,1);
        if(attr1<=0)return 0;
        int ratio=attr1>10000 ? truncTowardZero(attr2/truncTowardZero(attr1/100))
                             : truncTowardZero(signed(wrap32(attr2*100))/attr1);
        byte text[64]={0};
        int changed=Native_935066_UnknownBossOverride(g_SuperBoss,
            Native_4d48ce_TemplateId(a),ratio,a.i32[0x1840],a+0xf6c,&id,&level,text);
        if(text[0]!=0)Native_5ab1b0_UnknownTextEffect(a,7,text,NativeStrlen(text),0,0,0);
        if(changed!=0&&id>0&&level>0
           &&(Native_56d5ee_OwnedSkillCheck(a+0x14d8,id)==0
              ||Native_4f24e6_OwnedSkillValue(a+0x14d8,id,1)!=level))
            Native_6b2e4c_UnknownRegistration(a+0x14d8,id,level,1,0);
        a.u8[0xf82]=(byte)ratio;
    }
    if(id<=0)return 0;
    if(Native_56d63c_CurrentSignedWordId(a)!=id
       ||Native_56d652_CurrentSignedByteLevel(a)!=level)
        Native_5c115e_TrySetCurrent(a,id,level); // result IGNORED, may fail
    int bIndex=Native_4d48bc_Index(b); // preserve native getter order
    int aIndex=Native_4d48bc_Index(a);
    int distance=Native_4ca0a4_Distance(GlobalVariable+0x28,aIndex,bIndex);
    int range=Native_56d66a_CurrentSkillEffectiveRange(a); // can differ from selected pair
    if(distance>=range)return 0;
    Skill selected=Native_6c0140_ManagerLookup(g_SkillManager,id,level,0,-1);
    if(selected!=null) {
        int type=NativeVirtual(selected,0x10)(selected,4);
        if(type!=3&&type!=25&&!(type==0&&Native_4d4906_ActionEquals(a,7)!=0)) {
            int validObject=NativeVirtual(selected,0x18)(selected,1,level);
            uint targetUid=(validObject&2)!=0?Native_4b9eca_ReadUid(a):Native_4b9eca_ReadUid(b);
            int encoded=wrap32((level<<16)+id);
            Native_5aca52_Command(a,3,-1,targetUid,encoded,0,0,0,0);
        }
    }
    return 1; // null selected or rejected type STILL returns1, resets common-tick stamps!
}

// Complete FDE 5d0b00..5d0b8c. Called by proactive search with skip flag0.
// This replaces the earlier UnknownPredicate boundary; its gameplay label is unknown.
int Recovered_5d0b00_CandidateGate(Actor a) {
    if(Native_4d48e2_Flags1448And(a,8)!=0)return 0;
    AI current=Native_5d6ef0_Current(a+0xef8);
    if(current!=null) {
        current=Native_5d6ef0_Current(a+0xef8); // SECOND read retained
        if(NativeVirtual(current,0x20)(current,0)==0)return 0;
        // For both registry3/9 vslot20=e0b96c, selector0 reads AI DWORD+8.
    }
    return 1;
}

// 5ffc8a -> 6d99d0. Native region conversion, not Unity unit conversion.
void Recovered_6d99d0_Position(SubWorld w,int regionIndex,int cellX,int cellY,
    int fracX,int fracY,out int x,out int y) {
    if(regionIndex<0||regionIndex>=w.i32[0x28]){x=0;y=0;return;}
    Region r=w.ptr[0x18]+regionIndex*0x1f88;
    x=wrap32(r.i32[0x168]+wrap32(cellX<<5)+(fracX>>10));
    y=wrap32(r.i32[0x16c]+wrap32(cellY<<5)+(fracY>>10));
}

// 4ca0a4..4ca26c, CONDITIONAL on both pool lookups being nonnull.
// Native null branches reach dereferences; no fabricated null-safe return is supplied.
int Recovered_4ca0a4_FinalDistance(Actor a,Actor b) {
    if(a.i32[0x74]!=b.i32[0x74])return -1;
    int dx,dy;
    if(a.i32[0x7c]==b.i32[0x7c]) {
        dx=wrap32(wrap32((a.i32[0x80]-b.i32[0x80])<<5)
                  +(wrap32(a.i32[0x8c]-b.i32[0x8c])>>10));
        dy=wrap32(wrap32((a.i32[0x84]-b.i32[0x84])<<5)
                  +(wrap32(a.i32[0x90]-b.i32[0x90])>>10));
    } else {
        (int ax,int ay)=Native_5ffc8a_Position(a);
        (int bx,int by)=Native_5ffc8a_Position(b);
        dx=wrap32(bx-ax);dy=wrap32(by-ay);
    }
    int squares=wrap32(wrap32(dx*dx)+wrap32(dy*dy));
    float s=Native_Cvtsi2ss(squares); // int32 -> float32 before promotion
    double root=NativeImportedSqrt_44b538((double)s);
    return Native_Cvttsd2si(root); // FP exception mode and invalid conversions explicit
}

// 5aca52: command-request outer function recovered through slot population.
// Inner checker, special current-skill branch and actual drain remain boundaries.
// This is NOT a success-return API and caller does not inspect EAX.
void Recovered_5aca52_CommandBoundary(Actor a,int command,int p1,int p2,int p3,
    int p4,int p5,byte p6,byte p7) {
    if((a.u32[0x1448]&0x100000)!=0)return;
    if(Native_5acce2_UnknownCommandChecker(a,command,p1,p2,p3,p4)==0)return;
    Player p=Native_4d4f3c_UnknownPoolLookup(GlobalVariable.ptr[0x12a9e0],Native_4b9f08_UnknownIndex(a));
    if(p!=null&&Native_4d49b8_UnknownFlagPredicate(p,0x40000)!=0&&command!=8&&command!=9)return;
    if(command==2&&a.i32[0x140]==7) {
        Skill s=Native_5d74f8_UnknownSkillLookup(a);
        if(s!=null&&NativeVirtual(s,0x10)(s,4)==20
          &&NativeVirtual(s,0x18)(s,0x42,a.s8[0x138a])<0)p4=a.i32[0x1300];
    }
    if(command==8||command==9)Native_5dab2a_UnknownQueueOperation(a+0x144c);
    if(command==2&&Native_4d4906_ActionEquals(a,23)!=0)Native_5bb940_Unknown(a);
    Slot slot=Native_5daa0c_UnknownSlotProvider(a+0x144c);
    if(slot==null)return;
    slot.i32[0]=command;slot.i32[4]=p1;slot.i32[8]=p2;
    slot.i32[12]=p3;slot.i32[16]=p4;slot.i32[20]=p5;
    if(Native_4b9eee_Flags138And200(a)!=0)a.u32[0x1448]&=~0x80000u;
    Native_5cdf62_UnknownCommandDrain(a);
    a.i32[0x18e4]=Native_4d4a8a_ReadGlobal1c();
}
