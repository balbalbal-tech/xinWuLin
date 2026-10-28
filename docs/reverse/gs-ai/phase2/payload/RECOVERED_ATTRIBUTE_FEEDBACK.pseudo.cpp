// STATIC RECOVERY ONLY; not executable C++ and not a live combat port.
// Same SHA-pinned ELF as Phases1-3. Native names below are exact .dynsym names.

// Complete normal local control flow, 7297b4..729988, size468:
// KSpecialAttribute::DamageLifeDirectly(int, KNpc*, int).
// The final int's source name is NOT recovered; call it mode, not a guessed enum.
void Recovered_7297b4_DamageLifeDirectly(Ignored self,int amount,Actor target,int mode) {
    if(mode!=0)return;
    target.i32[0x1248]=amount; // original request before clamp; even <=0 stored
    if(Attr(target,2)<amount)amount=Attr(target,2); // native reread retained
    if(amount<=0)return;
    Unknown_60abe0_WithKnownPrefix(target+0x1c0,2,wrap32(-amount),1);
    // Prefix below proves the real attr2 write; its postprocessing can alter it.
    byte packet[10];
    packet[0]=0x35;
    WriteU32LE(packet+1,UID(target));
    WriteI32LE(packet+5,amount); // not a fresh before/after life difference
    packet[9]=(target.i32[0x15c]==5?0:2);
    Unknown_64844a(GlobalFunction+0x2950,target,packet,10,100);
    int sourceIndex=target.i32[0x184c];
    if(sourceIndex<0 || sourceIndex==Index(target))return;
    Actor source=PoolLookup(sourceIndex);
    if(source==null || UID(source)!=target.u32[0x1878])return;
    Unknown_5e0a46_WithRecoveredRecordTail(target+0x1240,sourceIndex,amount,0);
    Recovered_58ba7e_NotifyCurrentAi(target+0xef8,source); //729979, AFTER record
}

// Complete scalar PREFIX 60abe0..60acf7, not complete attribute side effects.
// attrs is actor+1c0; Attr reader4d483a directly reads DWORD attrs[index*4].
void Prefix_60abe0_WriteAttribute(Opaque attrs,int index,int value,int addMode) {
    if(addMode==0)attrs.i32[index*4]=value;
    else {
        int old=attrs.i32[index*4];
        int sum=wrap32(old+value);
        if(old>0 && value>0)attrs.i32[index*4]=(sum>0?sum:INT_MAX);
        else if(old<0 && value<0)attrs.i32[index*4]=(sum<0?sum:INT_MIN);
        else attrs.i32[index*4]=sum;
    }
    // Remaining attribute-specific control flow is NOT omitted from native:
    Unknown_60abe0_PostWriteBranches(attrs,index,value,addMode);
}

// BOUNDED attr2 post-write excerpt60ade5..60aef2. Actual order matters.
void Excerpt_60ade5_Attr2PostWrite(Opaque attrs,int originalValue) {
    if(originalValue<0 && (attrs.i32[0x2a0]>>6)==3 &&
       Native_4d4a00_Random(attrs.i32[0x5d4])==0)
        Unknown_60e794(attrs.ptr[0xa90]+0x1c0,0x64);
    if(attrs.i32[0x620]!=0 || attrs.i32[0x624]!=0)Unknown_609b7e(attrs);
    if(attrs.i32[0x46c]>0 && attrs.i32[8]<=0) { // attr117
        attrs.i32[8]=1;
        attrs.i32[0x46c]=wrap32(attrs.i32[0x46c]-1);
        if(attrs.i32[0x46c]<=0)Unknown_60e794(attrs,0x117);
    }
    if(attrs.i32[0x470]>0 && attrs.i32[8]<=0) { // attr118
        attrs.i32[8]=attrs.i32[0x470];
        Unknown_60e794(attrs,0x118);
    }
    // Further 60aef2..60b009 callbacks remain native: b17e64 and possible
    // 7edc15 script-call route (literal "OnHurt" at139ca04, "ddd" at139ca00).
    // The latter uses owner+1104, Index(owner), -originalValue and a derived
    // representative value. No final life / death outcome is asserted.
}

// 5c3062..5c3139 bounded scalar region. This is not a normal attack formula.
// .dynsym names anchor attr7e = DamageLifePercentWhenDoSkill at71f6b2,
// attr15a = DamageLifePointWhenDoSkill at7279d6. Those add/remove handlers
// manage their attribute; they do not themselves run the ordinary attack.
int Excerpt_5c3062_WhenDoSkillRequest(int attr2,int attr7e,int attr15a) {
    int request=attr2>10000 ? wrap32((attr2/1000)*attr7e)
                         : wrap32(attr2*attr7e)/1000;
    return wrap32(request+attr15a);
    // Native checks request>0, stores PRECLAMP request to actor+1248, clamps
    // request down to attr2, rechecks>0, calls60abe0(attr2,-request,1), sends
    // packet35, and conditionally records5e0a46 using UID-matched actor+1860.
}

// Complete valid-pointer path4ca0a4..4ca26c. This resolves the cleaner's 800
// threshold to native coordinate-distance units, not Unity meters.
int Recovered_4ca0a4_Distance(Ignored this,int indexA,int indexB) {
    Actor a=PoolLookup(indexA),b=PoolLookup(indexB);
    // Native rejects different worlds ONLY when BOTH pointers are nonnull;
    // null falls through to dereference. This pseudo has the same precondition,
    // not an invented null->-1 safety branch.
    if(a!=null && b!=null && a.i32[0x74]!=b.i32[0x74])return -1;
    int dx,dy;
    if(a.i32[0x7c]==b.i32[0x7c]) {
        dx=wrap32(wrap32(a.i32[0x80]-b.i32[0x80])*32 +
                  (wrap32(a.i32[0x8c]-b.i32[0x8c])>>10));
        dy=wrap32(wrap32(a.i32[0x84]-b.i32[0x84])*32 +
                  (wrap32(a.i32[0x90]-b.i32[0x90])>>10));
    } else {
        (int ax,int ay)=Native_5ffc8a_Position(a);
        (int bx,int by)=Native_5ffc8a_Position(b);
        dx=wrap32(bx-ax);dy=wrap32(by-ay);
    }
    int squared=wrap32(wrap32(dx*dx)+wrap32(dy*dy));
    return X86_CVTTSD2SI(sqrt(double(float32(squared))));
    // Integer squares -> FLOAT32 -> DOUBLE sqrt -> truncating signed int;
    // wrapped negative squared produces NaN -> native indefinite INT_MIN.
}

// Complete getter5d6f4c..5d6fab, no bounds checks in this leaf.
int Recovered_5d6f4c_EffectCount(Skill s,int category,int level) {
    if(category==0)return s.i32[0x1d84+4*level];
    if(category==1)return s.i32[0x93f8+4*level];
    return s.i32[0x10a6c+4*level]; // all OTHER category values, not just2
}
// Receiver5b5dfc calls this for0/1/2. Positive count0 gates5c5d52 at5b6083;
// that 32422-byte routine's complete effect/damage semantics remain unknown.
// No evidence here establishes what a runtime-loaded GS701 level contains.
