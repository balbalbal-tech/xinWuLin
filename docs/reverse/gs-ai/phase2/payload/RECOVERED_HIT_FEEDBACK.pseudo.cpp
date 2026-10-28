// STATIC RECOVERY, NOT EXECUTABLE C++ OR A PORTABLE OBJECT LAYOUT.
// Input SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.
// Names describe observed dataflow, NOT recovered source declarations.
// Every Unknown_* boundary remains native/unrecovered. No HP/damage formula claim.

// Complete normal control flow, FDE e250ba..e2525b.
// Return meanings follow caller e2494c: 0 continue, 1 -> e27224, 2 -> e275c4(0,0).
int Recovered_e250ba_Substep(Object m, int step, int checkCandidates) {
    int kind = Native_69ba20_Template(m.i32[0x28]).i32[0x20];
    if (kind != 2) {
        byte b = Unknown_6d9e28(World(m.i32[0x3c]), m.i32[0x90],
            m.i32[0x94],m.i32[0x98],m.i32[0x9c],m.i32[0xa0],0,0);
        if (b == 1 || b == 3) return 2;
    }
    if (kind != 2 && checkCandidates != 0 && Unknown_e2525c_CandidateScan(m))
        return 1; // scan/filter success, NOT proof of applied damage
    if (step == 0 && m.u8[0x24] != 0) return 0;
    int dx=0,dy=0;
    if (m.i8[0x24] >= 1 && m.i8[0x24] <= 3) {
        dx=wrap32(m.i32[0xa8]*step); dy=wrap32(m.i32[0xa4]*step);
    }
    return Unknown_e26cbe_UpdatePosition(m,dx,dy) ? 0 : 2;
}

// Complete FDE e27224..e272c7. State 2 does NOT guarantee a hit/HP mutation.
void Recovered_e27224_EnterState2(Object m,int level) {
    if(level==0) level=m.i8[0x38];
    m.i32[0x8c]=2;
    if(Global.i32[0x1c]>=m.i32[0xcc]) Unknown_e25d96_ApplyCandidates(m);
    if(V18(m.ptr[0x30],0x47,level)>0)
        Unknown_6a3260(m.ptr[0x30],1,level,m);
}

// Complete FDE e275c4..e27699. Nonzero BYTE queues unknown event; it does not
// execute the state=3 store in this function. Do not call it immediate deletion.
void Recovered_e275c4_Exit(Object m,byte queueEvent,int level) {
    if(queueEvent!=0) {
        Unknown_6d85f4(World(m.i32[0x3c])+0x38,0xfa1,m.i32[0x2c],0,0);
    } else {
        if(level==0)level=m.i8[0x38];
        m.i32[0x8c]=3;
        if(V18(m.ptr[0x30],0x48,level)>0)
            Unknown_6a3260(m.ptr[0x30],2,level,m);
    }
}

// BOUNDED EXCERPT ONLY from e25d96, not a replacement for that function.
// Earlier: MissleClientOnly (V10 selector1f / skill+84) !=0, empty dimensions,
// absent owner, region/candidate/attribute/relationship/69e64c gates can skip.
// If m+c8 == -1, candidate UID is compared with five DWORDs at m+d0..e0;
// equality skips this candidate. The whole region traversal is NOT recovered.
void Excerpt_e26631_BeforeReceiver(Object m,Actor source,Actor candidate) {
    Recovered_58ba7e_NotifyCurrentAi(candidate+0xef8,source); // e2664c
    candidate.u8[0x95]=m.u8[0x48];
    // Then e26669..e26a5e computes/clamps opaque args and calls 5b4484 at one
    // of e267d4/e26882/e269b6/e26a59. All four are AFTER the AI notification.
    Unknown_Remaining_e25d96_Branches();
}
// 5b4484 is 4402B and remains partial: many target-kind/action/attribute and
// relationship gates precede 5b535f -> 5b5dfc(target,sourceIndex,skillId,level,
// opaqueR9,opaqueByte,opaqueStackArg). Optional second pair at 5b53b1.
// 5b5dfc's effect dispatch and health callbacks remain unknown here.

// Complete FDE 58ba7e..58bcad. Caller passes ORIGINAL source to v8 even if the
// relation-check representative was resolved differently. Priority v10 THEN v8.
void Recovered_58ba7e_NotifyCurrentAi(Holder h,Object source) {
    if(source==null)return;
    Actor representative=null;
    if(NativeVirtual(source,0x10)()!=0) representative=source;
    else if(NativeVirtual(source,0x08)()!=0)
        representative=PoolLookup(source.i32[0x178]);
    if(representative==null || h.ptr[0xa8]==null ||
       Native_4d4906_ActionEquals(h.ptr[0xb8],5) ||
       Native_4d4906_ActionEquals(h.ptr[0xb8],6))return;
    int relation=Unknown_4c8f0a(Global+0x28,Index(h.ptr[0xb8]),Index(representative),0);
    if((relation&0x62001)!=0) {
        Object p=Unknown_5ce6fc(representative); if(p==null)return;
        representative=Unknown_4e3452(p); if(representative==null)return;
        relation=Unknown_4c8f0a(Global+0x28,Index(h.ptr[0xb8]),Index(representative),0);
    }
    if(relation!=8)return; // exact equality, not bit-test
    h.i32[0x2c]=0;
    NativeVirtual(h.ptr[0xa8],0x08)(h.ptr[0xa8],0,source,h.ptr[0xb8],h+4,h+8);
    // Class3 v8 = e08d96; constructor dfceee member+20 = {token49,adjustor0}.
}

// Complete FDE e08d96..e09051. The last two pointer args are UNUSED.
// This wrapper uses v8 THEN v10 (different priority from 58ba7e above).
Actor Recovered_e08d96_InlineResolve(Object object) {
    if(NativeVirtual(object,0x08)()!=0)return PoolLookup(object.i32[0x178]);
    if(NativeVirtual(object,0x10)()!=0)return object;
    return null;
}
int Recovered_e08d96_Event(AI ai,int event,Object first,Object second,
                         Ignored out4,Ignored out8) {
    Actor source=Recovered_e08d96_InlineResolve(first);
    Actor owner=Recovered_e08d96_InlineResolve(second);
    if(source==null || owner==null)return 0;
    owner.i32[0xf20]=Global.i32[0x1c]; // also occurs for unhandled event codes
    int member;
    if(event==0)member=0x20;
    else if(event==1)member=0x30;
    else if(event==2)member=0x40;
    else return 0;
    if(ai.u64[member]==0)return 0;
    // Itanium pointer-to-member: odd token => vtable[token-1], even direct;
    // this pointer adjusted by signed QWORD at member+8. See exact asm.
    return NativeMember(ai,member)(source,owner);
    // Class3 event0: token49 => vslot48 => e09c58 below.
}

// Complete FDE 5e1f5c..5e2021. Original function-table entry at 1e97a00 is
// {1467656 -> "GetWhoHitNpcMost", 9de8f2}; wrapper 9de98b calls this leaf.
// This names the QUERY, not a DWARF class/member or a proven damage unit.
// Called with owner+1240. Exactly THREE candidates, not the four skill slots.
int Recovered_5e1f5c_ThreeCandidateChoice(Opaque block) {
    int bestSlot=-1,bestScore=0;
    for(int i=0;i<3;i++) {
        int score=truncTowardZero(wrap32(block.i32[0x84+4*i]*
                                     (block.i16[0x9c+2*i]+100))/100);
        if(block.i32[0x78+4*i]>0 && score>bestScore) {
            bestSlot=i;bestScore=score; // strict greater: earliest tie wins
        }
    }
    return bestSlot<0?0:block.i32[0x78+4*bestSlot];
}

// BOUNDED TAIL 5e15ca..5e172f of 5e0a46, NOT that entire function.
// Entry gates already require source lookup nonnull and amount>0. Earlier code
// has side effects/owner resolution and writes block+0c=amount. Here comparisons
// use original sourceIndex, NOT the owner-resolved value just written at block+0.
int Excerpt_5e15ca_RecordThreeSlots(Opaque block,int sourceIndex,int amount,int modifier) {
    int lastEmpty=-1;
    for(int i=0;i<3;i++) {
        if(block.i32[0x78+4*i]==0)lastEmpty=i; // LAST free slot, not first
        else if(block.i32[0x78+4*i]==sourceIndex) {
            block.i32[0x84+4*i]=wrap32(block.i32[0x84+4*i]+amount);
            if(block.i16[0x9c+2*i]<modifier)
                block.i16[0x9c+2*i]=low16(modifier); // compare BEFORE narrowing
            block.i32[0x90+4*i]=Global.i32[0x1c];
            return 1;
        }
    }
    if(lastEmpty<0)return 0; // full -> no eviction, even for a larger amount
    block.i32[0x78+4*lastEmpty]=sourceIndex;
    block.i32[0x84+4*lastEmpty]=amount;
    block.i32[0x90+4*lastEmpty]=Global.i32[0x1c];
    // Native NEW-slot path does NOT write modifier! Existing/stale WORD retained.
    return 1;
}

// Complete FDE 5e1db8..5e1f5c. Does not run inside the choice leaf itself.
// A verified caller is 5e1774 at5e17bb; another raw caller candidate at5b0ff1 is
// not promoted to verified until its instruction/function evidence is acquired.
void Recovered_5e1db8_CleanThreeSlots(Opaque block) {
    for(int i=0;i<3;i++) {
        bool clear=false;
        if(block.i32[0x78+4*i]>0) {
            Actor a=PoolLookup(block.i32[0x78+4*i]);
            if(a==null)clear=true;
            else if(a.i32[0x74]!=block.ptr[0xa8].i32[0x74] ||
                    Native_4d4906_ActionEquals(a,5)||Native_4d4906_ActionEquals(a,6))
                clear=true;
            else if(signed(wrap32(Global.i32[0x1c]-block.i32[0x90+4*i]))>270)
                clear=true; // equality270 retained; frames, not seconds
            else {
                int n=Unknown_4ca0a4(Global+0x28,block.i32[0x78+4*i],Index(block.ptr[0xa8]));
                if(n>800||n<0)clear=true; // units unresolved
            }
        }
        if(clear){block.i32[0x78+4*i]=0;block.i32[0x84+4*i]=0;}
        // timestamp/modifier remain untouched, including on clear.
    }
}
// 5e20d2 clears indexes/values/timestamps of all3 but NOT modifiers.
// 5e2022 zeros all four arrays, including the three modifier WORDs.

// Complete FDE e09c58..e09d91. Owner null checked; source expected nonnull
// from e08d96. Does NOT enqueue attack, does NOT require successful damage.
int Recovered_e09c58_UpdateTarget(AI ignored,Actor source,Actor owner) {
    if(owner==null)return 0;
    Actor chosen=source;
    int index=Recovered_5e1f5c_ThreeCandidateChoice(owner+0x1240);
    if(index>0) {
        Actor candidate=PoolLookup(index);
        if(candidate!=null)chosen=candidate; // invalid winner: fall back SOURCE,
        // not second-ranked candidate; no UID check inside this leaf.
    }
    if(owner.u32[0xefc]!=Native_4b9eca_UID(chosen))
        owner.i32[0xf60]=Global.i32[0x1c];
    if(owner.i32[0xf20]>owner.i32[0xf60])
        owner.i32[0xf68]=wrap32(owner.i32[0xf68]+1);
    owner.i32[0xf24]=0;
    owner.u32[0xefc]=Native_4b9eca_UID(chosen);
    owner.i32[0xf00]=Native_4d48bc_Index(chosen);
    owner.i32[0xf20]=Global.i32[0x1c];
    return 1;
}
