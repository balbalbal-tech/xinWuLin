// Static loader/key recovery, not source declarations, runtime values, or an
// assertion that the associated text resources were loaded by this ELF build.
// Source SHA ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.

// Complete hash arithmetic4b306a; bounded inputs only in the pure C# leaf.
// Original flag0 copies into a256-byte stack buffer then f64d1c lowercases
// ASCII A..Z bytewise. Do not silently decode to Unicode or hash UTF-8 instead.
U32 NameKey_4b306a(Ptr bytes,int preserveCase) {
    if (!bytes || U8(bytes)==0) return 0;
    Ptr p=bytes;
    if (!preserveCase) {p=NativeCopyToStackBuffer(bytes);LowerAscii_f64d1c(p);}
    U32 h=0;int position=0;
    while (U8(p)!=0) {
        position=wrap32(position+1);
        U32 sum=wrap32(h+wrap32(I8(p)*position)); // signed BYTE multiplication!
        if (sum>=0x8000000bU) sum-=0x8000000bU;  // unsigned comparison
        h=wrap32(-wrap32(sum*17));++p;
    }
    return h^0x12345678;
}

// PARTIAL5f6eec: exact key/data association, remaining columns are native
// table reads retained in asm. Caller4c7815 supplies g_NpcTemplate and original
// literal "\\settings\\npcs.txt". Not an invented physical-row key lookup.
void TemplateLoad_5f6eec_Partial(Ptr manager,Ptr path,Ptr otherPath) {
    Unknown_5f7db2(manager,otherPath);
    Zero(manager+0x60,0x16c); // fallback record
    Ptr table=Unknown_f5a0d4(path,0,0);
    if (!table) goto tail;
    int height=TableV28(table);
    for (int row=2;row<=height;row++) {
        byte value[0x16c]={0};byte name[128];
        TableV38(table,row,1,"",name,128);
        if (name[0]==0) continue;
        if (NativeStrlen(name)>63) {Unknown_Log_f6029c(...);continue;}
        NativeCopy(value+4,name,64);U8(value+0x43)=0;
        U32 key=NameKey_4b306a(value+4,0);  //5f70cd -> local-324
        I32(value)=row;                    //5f70db -> local-5c0, a DIFFERENT field
        Unknown_TableColumnsRegion_5f70e1_5f7cc9(table,row,value);
        //5fe23c copies key to pair+0 and all364 bytes to pair+4.
        Pair pair={key,Copy364(value)};
        Unknown_TreeInsert_5fe38a(manager,pair); //result not checked by loader
    }
tail: Unknown_5fe3d2(manager+0x30);
}
// Tree key comparator45d3a8 is unsigned32 < (SETB), not signed-int <.
// Lookup5f816a passes the caller's key to5d7e3c->5d8830; on found iterator
//5fe54c returns node+20 and caller adds4 for the364-byte value. Miss =>manager+60.
//5ad3f6 stores its supplied key unchanged at actor+1380 and uses same key here.
//4d48ce reads that DWORD;649729 writes it unchanged to native NPC packet+13.
// A physical row is therefore NOT the native wire template key.

// COMPLETE normal fourthArgument==0 branch of6c0140, except named native
// allocator/lookup/virtual-call bodies remain explicit boundaries.
Ptr NormalSkillLookup_6c0140(Ptr manager,int id,int level) {
    int recordIndex=Unknown_5d7476(manager,id); //manager+108 ID->record-index map
    if (recordIndex<=0) return null;
    Ptr record=P64(manager+0xc8)+(I64)recordIndex*0x4c;
    if (level<=0 || level>I32(record+0x30)) return null;
    Ptr s=P64(P64(manager+0xd0)+(I64)recordIndex*8);
    if (s) {
        if (!V28(s,P64(manager+0xf0),I32(record),level,1)) return null;
        return s;
    }
    s=NativeNew(0x18110);
    Constructor_69c01c(s); //69c046 writes exact _ZTV6KSkill+10, no guessed class
    if (V28(s,P64(manager+0xf0),I32(record),level,0)) {
        P64(P64(manager+0xd0)+(I64)recordIndex*8)=s;return s;
    }
    if (s) V08_Delete(s);
    return null;
}
// The fifth input parameter and special fourthArgument!=0 branch are NOT covered by
// this specialization. Ordinary AI/runtime calls examined pass fourthArg0.

// COMPLETE KSkill v28=6aa77e. It ignores read-function return codes and marks
// level's first DWORD loaded regardless; never claim its true proves valid data.
int SkillLoad_6aa77e(Ptr s,Ptr table,int row,int level,int alreadyCreated) {
    if (!alreadyCreated) Unknown_StaticFields_6a59b6(s,table,row,level);
    Ptr loaded=s+0x98+(I64)level*0x160;
    if (I32(loaded)==0) {
        Unknown_LevelFieldsAndLuaBoundary_6a6200(s,table,level,row);
        I32(loaded)=1;
    }
    return 1;
}

// ORIGINAL COLUMN LABELS, not guessed C++ member or enum names.
// verify_phase2.py pins45 string/LEA/destination/virtual-call links in
// evidence/phase2-loader-fields.json. Selected examples:
// Static6a59b6 (table virtual48 gets original label + destination pointer):
// ID +8; Type +18; MoveType +2c; TargetType +30; NextSkillID +50;
// FollowingSkillID +54; FollowingSkillBurstMode +58; FollowingSkillTargetType +5c;
// SubSkill1ID +60; SubSkill2ID +64; MissleID +74; MisslesForm +78;
// MissleReferenceFrame +7c; MissleClientOnly +84.
// Level6a6200 (all offsets additionally +signedLevel*160):
// ValidObject +9c; UseRange +a4; BurstTime +d8; BurstSpeed +d0;
// NextSkillWaitTime +ec; MissleNum +194; MissleWaitTime +19c.
// The form1 spacing read at+1a0 is NOT labeled by these proven strings.
// Type postprocessing6a5af7..6a5b5a: -1 becomes0, quotient(Type/100)->+1c,
// remainder(Type%100)->+18. Manager5d7250 instead reads metadata+24, built by
//6beff3..6bf11b from signed Type%100 WITHOUT the -1->0 step. Keep them distinct.
// Local associated skill701 row has explicit ID701, not row-number ID663;
// this is separate from NPC templates whose map key is the name-byte hash.
