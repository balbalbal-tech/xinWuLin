// STATIC, READABLE PSEUDOCODE; not compilable or production-bound.
// Input ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.
// Original exported vtable names are evidence of class names, NOT DWARF fields.
// See phase8-registry-map.json for all23 constructors, 24slots and virtual bytes.
// Offset names below are deliberately opaque. Unknown calls remain unknown.

// Complete local block 5add51..5ae045 inside partial loader 5ad3f6.
void ApplyTemplateAiBlock(Actor a, Template t) {
    if(a.i32[0x1840]>=0)return; // no replacement in THIS block
    int slot=-1;
    if(a.i32[0x15c]>=0 && a.i32[0x15c]<=4) {
        int originalSwitchValue=t.s16[0x7c];
        switch(originalSwitchValue) { // original table column24, header "AI类型"
        case 1:slot=1;break; case 2:slot=5;break; case 3:slot=6;break;
        case 4:slot=4;break; case 5:slot=3;break; case 6:slot=7;break;
        case 7:slot=10;break;
        case 8:
            // Allocation/constructor occurs before installing registry22.
            a.ptr[0x1a28]=NativeNew(0x88,UnknownCtor_5d7716);
            slot=22;break;
        default:slot=-1;break; // includes0, negatives, >8
        }
        Native_58b1bc_SetCurrent(a+0xef8,slot<0?null:Registry[slot],1);
        if(originalSwitchValue==6)a.u8[0x18f2]=1; // branch-specific original store
    } else {
        Native_58b1bc_SetCurrent(a+0xef8,a.i32[0x15c]==6?Registry[0]:null,1);
    }
    // Caller continues setting attack interval/attributes; no whole-loader claim.
}

// 58b1bc complete, 58b248/58b2a4 complete wrappers.
void SetCurrent(Holder h, AI next, int updateBaseline) {
    if(h.ptr[0xa8]!=null)NativeVirtual(h.ptr[0xa8],0x30)(h.ptr[0xa8]);
    h.ptr[0xa8]=next;
    if(updateBaseline!=0)h.ptr[0xb0]=next;
}
void SwitchTemporaryRegistry(Holder h,int index) {
    if(index<0 || index>23 || h.ptr[0xa8]==null)return;
    SetCurrent(h,Registry[index],0); // index16 is null in initialized factory
}
void RestoreBaseline(Holder h) {SetCurrent(h,h.ptr[0xb0],0);}
// These three functions contain NO position reads/writes or move request.
// e09052 timeout: positive actorF64 and wrap(frame-F64)>wrap(config126F94*18)
// calls restore, clears F64/EFC/F00, sets F24=1/F5C=0, and returns1.
// Active1 is NOT exempt from this F64 timeout if a timer was otherwise assigned.

// Complete e09bd4, registry1's event0 member20=41 resolves vslot40.
// Wrapper e08d96 supplies resolved source then resolved owner, and already stamps F20.
int FirstSourceOnly(AI ai,Actor source,Actor owner) {
    if(owner.u32[0xefc]!=0)return 0;
    owner.u32[0xefc]=Native_4b9eca_Uid(source);
    owner.i32[0xf00]=Native_4d48bc_Index(source);
    owner.i32[0xf20]=GlobalVariable.i32[0x1c];
    owner.i32[0xf24]=0;
    return 1;
}
// Registry3 and5 instead use member20=49 -> e09c58 (Phase3 ledger selector).
// Registry1/3 both set member50=79 -> e0a656 proactive search;
// registry5 leaves member50=0 after base memset, so this common-tick search is skipped.
// All three retain attack member30=59 -> e09e1c, chaseC0=e1 -> e0b4d0,
// idleB0=a1 -> e0aa56. Passive therefore does not mean immobile/no skill selection.
// For unchanged registry1 image only, common e092da tests token20==41/adjustor28==0
// as an inactivity-expiry exemption; e0b5bc tests the same image to skip stuck->9.
// This is NOT an exemption from every earlier target-invalid/death/flag check.

// Complete6412b4. DWORD arithmetic wraps; signed SAR is not /2 for negative widths.
Point RandomSquare(int x,int y,int width) {
    if(width==0)return Point(x,y); // no LCG draws
    int lowX=wrap32(x-(width>>1)),lowY=wrap32(y-(width>>1));
    uint drawX=Native_f628c6_Lcg((uint)width); // Phase6 constants, unknown live seed
    uint drawY=Native_f628c6_Lcg((uint)width);
    return Point(wrap32(lowX+(int)drawX),wrap32(lowY+(int)drawY));
}
// Completee0aa56; current-position wandering, not radius512 or birth-point leash.
int WanderCurrent(AI ai,Actor a,Ignored unused) {
    if((NativeLibcRand_44bee8()&15)!=0)return 0;
    Point now=Native_5ffc8a_Position(a);
    Point p=RandomSquare(now.x,now.y,512); // each axis current-256 .. current+255 normally
    Native_5aca52_Command(a,2,p.x,p.y,a.i32[0x70],0,0,0,0);
    return 1; // queue return ignored
}
// Completee0ab1a; ctor0/10 memberB0=a9 -> vA8. Fresh width read after gate.
int WanderAnchor(AI ai,Actor a,Ignored unused) {
    if((NativeLibcRand_44bee8()&15)!=0 || a.i32[0xf10]<=0)return 0;
    Point p=RandomSquare(a.i32[0x98],a.i32[0x9c],a.i32[0xf10]);
    Native_5aca52_Command(a,2,p.x,p.y,a.i32[0x70],0,0,0,0);
    return 1;
}

// Completee0a2de; registry10 member30=61 -> v60. Native actor pointers assumed valid.
int AreaActionOrAnchorRequest(AI ai,Actor a,Actor target) {
    Point current=Native_5ffc8a_Position(a), other=Native_5ffc8a_Position(target);
    // 506118: wrap32(dx*dx+dy*dy) -> float32 -> double sqrt -> cvttsd2si.
    int distance=Recovered_506118_WrappedFloatDistance(current,other);
    if(distance>a.i32[0xf10]) {
        Native_5aca52_Command(a,2,a.i32[0x98],a.i32[0x9c],a.i32[0x70],0,0,0,0);
        return 0; // IMPORTANT: common tick may immediately fall back to chase!
    }
    int skill,level;
    Native_58b442_SelectFour(a+0xef8,&skill,&level);
    if(skill<0)return 0; // zero is NOT rejected by this leaf
    if(Native_56d63c_CurrentId(a)!=skill || Native_56d652_CurrentLevel(a)!=level)
        Native_5c115e_SetCurrentSkill(a,skill,level); // return ignored
    int targetIndex=Native_4d48bc_Index(target);
    int actorIndex=Native_4d48bc_Index(a);
    int actualDistance=Native_4ca0a4_Distance(GlobalVariable+0x28,actorIndex,targetIndex);
    if(actualDistance>=Native_56d66a_CurrentRange(a))return 0; // strict less to request
    int packed=wrap32(skill+wrap32(level<<16)); // ADD, no explicit16-bit masks
    Native_5aca52_Command(a,3,-1,Native_4b9eca_Uid(target),packed,0,0,0,0);
    return 1; // does not prove queue acceptance/skill execution
}
// e09503 call(member30) -> result0 -> e0955d.. memberC0 -> e0b4d0 for registry10.
// If fallback chase reaches its distance branch, TWO command2 requests can be attempted
// in order: anchor, then approach. If stuck-gate fires, second path switches toEscape.
// Neither clears target in the area distance branch. Do not rewrite return0 into1.

// Anchor provenance: complete407-byte4ca85e has original diagnostic literal "AddNpc".
// It hashes createRecord[0..] name, calls native4cb242 with record40/44 as coordinates,
// then if result nonnull writes result98=record40, result9c=record44.
// 5bf1e6 is only partially recovered: at5bf9eb/5bf9fb, a later native lookup's outputs
// can replace those fields; at5bfbd9 they are passed toUnknown_6401f0(...,1,1).
// This supports a creation-associated, mutable anchor, NOT immutable original spawn.

// Registry22 PathPatrol overrides tick:5a1e60 is partial, not same e09052 function.
// Proven prefix: aiD0=Native_5a8c18(actor)=actor1A28; null ->return0.
// Current world coordinates ->float32 object78/7C. If object50/54 equals(0,0),
// object50/54 AND58/5C receive current pair. IfUnknown_5a8c2e(object)!=0,
// object58/5C is replaced by QWORD atUnknown_5a8c48(object). No spawn proof here.
// Full local idle leaf5a295e:
int PatrolPointRequest(AI ai,Actor a,Ignored unused) {
    Opaque p=ai.ptr[0xd0]; // NO null guard inside this leaf
    int distance=Recovered_506118_WrappedFloatDistance(
        Point(CVTTSS2SI(p.f32[0x78]),CVTTSS2SI(p.f32[0x7c])),
        Point(CVTTSS2SI(p.f32[0x58]),CVTTSS2SI(p.f32[0x5c])));
    if(distance>20)Native_5aca52_Command(a,2,CVTTSS2SI(p.f32[0x58]),
        CVTTSS2SI(p.f32[0x5c]),a.i32[0x70],0,0,0,0);
    return 1; // not proof of route source or pathfinding success
}

// BOUNDED LOCAL continuation5b0931..5b0bb0 in partial18793-byte actor5afb1a.
// Earlier gates/period are unknown. F24 is not established as a return-home flag.
void DisengageRecoveryLocalBlock(Actor a) {
    if(a.i32[0xf24]==1) {
        a.i32[0xf5c]=wrap32(a.i32[0xf5c]+1);
        if(a.i32[0xf5c]!=wrap32(GlobalVariable.i32[0x126f84]*2))return;
        a.i32[0xf5c]=0;
        if(Attr(a,5)!=0 || Attr(a,6)!=0) {a.i32[0xf24]=0;return;}
        Native_5e2022_ResetLedger(a+0x1240);
        a.i32[0xf24]=2; return; // no same-block stage2 on this visit
    }
    if(a.i32[0xf24]!=2)return;
    int maxCheck=Attr(a,1),maxReread=Attr(a,1);
    int increment=maxCheck>200000
        ?wrap32(trunc(maxReread/10000)*GlobalVariable.i32[0x126f80])
        :trunc(wrap32(maxReread*GlobalVariable.i32[0x126f80])/10000);
    Native_60abe0_AttributeUpdate(a+0x1c0,2,increment,1);
    if(Attr(a,2)>Attr(a,1)) {
        Native_60abe0_AttributeUpdate(a+0x1c0,2,Attr(a,1),0);
        a.i32[0xf24]=0;
    }
    // Equality does NOT resetF24. This local block writes no move/anchor command.
}
