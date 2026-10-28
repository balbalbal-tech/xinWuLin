// STATIC ONLY. Same SHA-pinned ELF; offsets/numeric codes are not DWARF names.
// Local function control flow is complete below; Unknown_* bodies stay unknown.

// Complete 5b5dfc..5b6276 (1146 bytes). Prior receiver5b4484 has further gates.
int Recovered_5b5dfc_EffectDispatch(Actor target,int sourceIndex,int skillId,
    int level,int arg4,byte arg5,int arg6) {
    Actor source=PoolLookup(sourceIndex);
    Skill skill=Native_6c0140(SkillManager,skillId,level,0,-1);
    if(skill==null || source==null)return 0;
    target.i32[0x1240]=source.i32[0xc]; // 4b9edc, BEFORE later rejection
    if(Attr(target,0x15f)>0 && skillId!=366) {
        int style=V10(skill,6); // original column Style1 -> skill+20
        if(style==9||style==11||style==13||style==16||style==18) {
            Unknown_60abe0(target+0x1c0,0x15f,-1,1);
            if(Attr(target,0x15f)<=0)Unknown_60e794(target+0x1c0,0x157);
            return 0; // no effect-category calls below
        }
    }
    byte resultByte=0;int first=0,second=0;
    int style=V10(skill,6),damageType=V10(skill,8); // original DamageType column
    Recovered_5c372a_SourceValues(source,damageType,&first,&second,0);
    if((uint32)style<=18 && ((1ULL<<style)&0x50aff)!=0) {
        target.i32[0x18dc]=Global.i32[0x1c];
        source.i32[0x18dc]=Global.i32[0x1c];
    }
    int count=Recovered_5d6f4c_EffectCount(skill,0,level);
    if(count>0)
        Unknown_5c5d52_WithKnownTail(target,count,skill,source,first,second,
                                 level,arg4,arg5,&resultByte,arg6);
    count=Recovered_5d6f4c_EffectCount(skill,1,level);
    if(target.i32[0x15c]!=4 && target.i32[0x15c]!=14 && count>0)
        Unknown_5c4904(target,count,skill,source,first,second,
                       level,arg4,&resultByte,arg6);
    count=Recovered_5d6f4c_EffectCount(skill,2,level);
    if(target.i32[0x15c]!=4 && target.i32[0x15c]!=14 && count>0)
        Unknown_5c4008(target,count,skill,source,first,second,
                       level,arg4,&resultByte,arg6);
    Unknown_6c2ae6(SkillManager,target,source,skillId,level);
    // Re-read attributes AFTER effect and postprocessing calls. Numeric event
    // 4/5 is not named death/kill here. Callback implementation is unrecovered.
    if(Attr(target,2)<=0)
        Unknown_b17e64(source+0xc30,(target.i32[0x138]&0x200)?5:4,target,0,0);
    if(Attr(source,2)<=0)
        Unknown_b17e64(target+0xc30,(source.i32[0x138]&0x200)?5:4,source,0,0);
    return 1; // category return values/resultByte are NOT tested here
}

// Complete local flow5c372a..5c3a54 (810 bytes), native getters remain unknown.
// No assertion that returned values equal final life loss or loaded701 values.
void Recovered_5c372a_SourceValues(Actor source,int damageType,int* first,
                                  int* second,int mode) {
    int upper=0,lower=0;
    if(damageType==0){upper=Attr(source,0x1f);lower=Attr(source,0x1e);}
    else if(damageType==1){upper=Attr(source,0x21);lower=Attr(source,0x20);}
    else if(damageType==2){upper=1;lower=0;}
    if(wrap32(upper+lower)<=0){*first=0;*second=0;return;}
    switch(mode) {
    case 0:
        *first=upper==lower?lower:wrap32(Native_libc_rand()%wrap32(upper-lower)+lower);
        if(Attr(source,0xb6)!=0 || Recovered_4d4a00(Attr(source,0xdb))) *first=upper;
        else if(Recovered_4d4a00(Attr(source,0xd8))) *first=wrap32(upper+lower)/2;
        break;
    case 1:*first=lower;break;
    case 2:*first=upper;break;
    case 3:*first=wrap32(upper+lower)/2;break;
    default:break; // native leaves caller's first output unchanged
    }
    *second=0;
    Ptr p=Unknown_5ffb94(source);if(!p)return;
    int index=Unknown_76997c(p+0x3a8,2);if(index<=0)return;
    Ptr object=Unknown_4f3e80(Global.ptr[0x12a9f8],index);if(!object)return;
    int packed=0;
    if(damageType==0)packed=object.i32[0x7c];
    else if(damageType==1)packed=object.i32[0x80];
    upper=packed>>16;lower=packed&0xffff; // signed high half, unsigned low half
    *second=upper==lower?upper:wrap32(Native_libc_rand()%wrap32(upper-lower)+lower);
    if(mode==3)*second=wrap32(upper+lower)/2;
    // The second sample still occurs BEFORE mode3 midpoint overwrite; preserve
    // random call consumption. No sorted-endpoints or inclusive-range fixup.
}

// Complete f628c6..f62903, a DIFFERENT generator from libc rand used above.
uint32 Recovered_f628c6(uint32 bound) {
    if(bound==0)return 0; // no state mutation
    GlobalDWORD_1e9cda0=wrap32(GlobalDWORD_1e9cda0*0xf25+0x7385);
    return GlobalDWORD_1e9cda0%bound; // unsigned DIV, not signed IDIV
}
// Complete 4d4a00..4d4a20: signed comparison, no threshold clamp.
int Recovered_4d4a00(int threshold){return (int)Recovered_f628c6(100)<threshold;}

// 6c2ae6 is pinned but remains PARTIAL. It first requires both actor pointers
// and target+b84 nonzero; it examines manager tables+2e8/+318/+320/+328/+330,
// invokes710f22 and70f3a4 for selected entries, then60b5cc for list values.
// It is NOT assumed to be a skill-ID remapper or an unconditional new attack.
