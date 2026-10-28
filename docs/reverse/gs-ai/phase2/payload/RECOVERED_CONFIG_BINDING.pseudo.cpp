// STATIC native + exact same-commit resource evidence. NO Lua/GS execution.
// Script-derived values below are CONDITIONAL mathematical deductions, not
// observed loaded records. Native source actor attributes remain unknown.

// Category3 specialization of6a7396; other categories remain in exact asm.
// 6a6200 supplies category3 for original string SKILL_MAGIC_DAMAGE_ATTRIB.
void Category3_6a7396_ParseDamageRecord(Skill s,char* returnedText,int level) {
    char* name=Native_strtok(returnedText,","); // modifies buffer, global tokenizer
    int count=s.i32[0x1d84+4*level];
    if(count>19)return; // signed; no invented negative-count validation
    Ptr rec=s+0x1dd8+(int64)level*0x5a0+(int64)count*72;
    for(int i=0;i<=37;i++) {
        if(Native_strcmp(name,(char*)(0x13b5c60+32*i))==0) {
            rec.i32[0x3c]=i;break;
        }
    }
    // Unknown name does NOT abort here and no default type is assigned here.
    s.i32[0x1d84+4*level]=wrap32(count+1);
    for(int i=0;i<10;i++) {
        char* token=Native_strtok(null,",");
        if(token!=null && token[0]!=0)rec.i32[0x14+4*i]=Native_atoi(token);
        // Missing token leaves native field unchanged, not zero-filled here.
    }
    for(int i=0;i<5;i++) {
        char* token=Native_strtok(null,",");
        if(token!=null && token[0]!=0)rec.i32[4*i]=Native_atoi(token);
    }
}
// Exact original name slots:10="damage_life",30="damage_add_enmity_p".
// Same-commit skillfunctions.lua serializes A,B,C,D,E,F,M,X,Y,Z then
// probability A,B,C,D,X. Thus damage_factor_x -> record+30, not record+44.
// +40/+44 are later computed probability/value, not directly the Lua X token.

// Complete getter5d6fac. Unlike memory-safe C#, native leaf has no bounds checks.
Ptr Recovered_5d6fac_EffectRecord(Skill s,int category,int level,int index) {
    int base=category==0?0x1dd8:category==1?0x944c:0x10ac0;
    return s+base+(int64)level*0x5a0+(int64)index*72;
}

// BOUNDED scalar expression5b581c..5b5a45; not full5b5670 or final HP loss.
// Each integer multiply wraps BEFORE signed /100. A..E products are divided
// separately, summed with DWORD wrapping, then converted to double.
int Excerpt_5b584f_PreModifierValue(Ptr rec,int sampledFirst,int sampledSecond,
    int skillLevel,int attr12,int attr15,int attr13,int attr14,int attr16) {
    int p0=wrap32(rec.i32[0x30]*sampledFirst)/100; // original factor X
    int sum=wrap32(rec.i32[0x14]*attr12)/100;
    sum=wrap32(sum+wrap32(rec.i32[0x18]*attr15)/100);
    sum=wrap32(sum+wrap32(rec.i32[0x1c]*attr13)/100);
    sum=wrap32(sum+wrap32(rec.i32[0x20]*attr14)/100);
    sum=wrap32(sum+wrap32(rec.i32[0x24]*attr16)/100);
    double scale=1.0+(double(rec.i32[0x34])*double(skillLevel))/100.0;
    double value=double(p0)+double(sum)*scale;
    value=value+double(wrap32(rec.i32[0x28]*sampledSecond)/100);
    value=double(rec.i32[0x38])+value;
    return X86_CVTTSD2SI(value); //5b5a41 -> rec+44 at5b5a45
}
// The very next native path calls cc214e(source+1928,skillId,mode,type,value)
// and REPLACES record+44. Its bounded local arithmetic is recovered below.
// Positive factor M (+2c) is also adjusted, then signed-min caps record+44.
// Source kind7/13 can select a UID-matched representative's five attributes;
// probability calculation, later receiver modifiers and damage_life case10
// remain separate from this bounded scalar expression.

// CONDITIONAL source deduction, not Lua execution:
// exact script4960409a... specifies X points(1,50),(20,1000), other tables empty.
// exact helper2df0ce37... defaults missing point function to Line, uses floor,
// and serializes absent damage factors0, probability D/X100 (others0).
// Therefore for integer skill levels1..20, the text-derived X is50*level;
// at level2 the hypothetical parsed record has type10, factorX100, all other
// damage factors0, probability factors{0,0,0,100,100}.
// Its PRE-cc214e value becomes wrap32(sampledFirst*100)/100, which can overflow;
// it is NOT universally sampledFirst, NOT100 damage, and NOT final life loss.

// Complete local128-byte cc214e, with the container resolution below explicit.
int Recovered_cc214e_Adjust(Opaque block,int skillId,int mode,int effectType,int value) {
    Ptr entry=Recovered_cc2040_Lookup(block,skillId,mode,effectType);
    if(entry!=null)
        value=wrap32(entry.i32[4]+wrap32(value*wrap32(entry.i32[8]+100))/100);
    return value; // missing entry is identity; no lower/upper value clamp
}
// Complete269-byte local lookup flow; container implementations remain native.
// Do not invent what populates the maps or assert that a real701 entry exists.
Ptr Recovered_cc2040_Lookup(Opaque block,int skillId,int mode,int effectType) {
    if(mode<0||mode>2)return null;
    Ptr map=block+0x10+(int64)mode*0x30;
    auto outer=Unknown_cc89f0(map,&skillId),end=Unknown_cc8a16(map);
    if(Unknown_cc8a30(&outer,&end))return null;
    auto inner=Unknown_cc8a68(Unknown_cc8a52(&outer)+8,&effectType);
    auto innerEnd=Unknown_cc8a8e(Unknown_cc8a52(&outer)+8); // native repeats lookup
    if(Unknown_cc8aa8(&inner,&innerEnd))return null;
    return Unknown_cc8aca(&inner)+4;
}
// Complete40-byte5d816b: signed int comparison; equal values select first ptr.
int* Recovered_5d816b_Min(int* first,int* second){return *second<*first?second:first;}

// PARTIAL loader68ed54, exact ID map and Type binding only.
void Partial_68ed54_MissileTemplateLoad(Manager manager) {
    Unknown_68ecb6_Reset(manager);
    Ptr table=Unknown_f5a0d4("\\settings\\skill\\missles.txt",0,0);
    manager.ptr[0]=table;if(!table)return;
    int rows=TableV28(table)-1;manager.i32[0x40]=rows;if(rows<=0)return;
    // Allocates rows records of92 bytes and invokes6950b0 on each.
    Unknown_AllocateAndConstruct92ByteRecords(manager,rows);
    for(int row=2;row<rows+2;row++) {
        int id=TableV48(table,row,"ID",-1);
        if(id<=0||id>65535)return; // native aborts remaining load
        *Unknown_MapIndex_4f3770(manager+0x10,&id)=manager.i32[0x44];
        Ptr rec=manager.ptr[8]+(int64)manager.i32[0x44]*92;
        Unknown_ReadName(table,row,rec);
        rec.i32[0x20]=TableV48(table,row,"Type",0);
        Unknown_ReadRemainingColumns(table,row,rec);
        // Other exact named columns/pointers are retained in68ed54.asm.
        manager.i32[0x44]=wrap32(manager.i32[0x44]+1);
    }
}
// Complete69ba20: input is explicit ID map key, not physical table row.
Ptr Recovered_69ba20_MissileTemplate(Manager manager,int id) {
    int index=*Unknown_MapIndex_4f3770(manager+0x10,&id);
    return manager.ptr[8]+(int64)index*92;
}
// Same-commit table row164 has ID199/Type0; this only binds a conditional record
// if those bytes are loaded. Type/ID getters do not establish a live session.
