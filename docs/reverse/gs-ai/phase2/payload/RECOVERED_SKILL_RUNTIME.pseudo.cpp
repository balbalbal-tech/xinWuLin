// Instruction-backed continuation, NOT compilable original source.
// ELF ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.
// Real .dynsym identities: _ZTV6KSkill, g_MissleManager, g_MissleSet.
// Original spelling is "Missle". Offset aliases are NOT recovered field names.
// No original code/Lua was run. Unknown native calls remain unknown.

// COMPLETE getters, conditional on KSkill's exact vtable image1c228b0.
// No bounds checks occur here. The level is NOT a Unity spellLevelID.
int SkillV10_6b13e4(Ptr s,int selector) {return I32(s+8+(I64)selector*4);}
int SkillV18_6b1400(Ptr s,int selector,int level) {
    return I32(s+0x98+(I64)level*0x160+(I64)selector*4);
}
float ActorFactor_6b14f2(Ptr a) {
    return I32(a+0x15c)==14 ? 1.0f : Float32(I32(a+0x1398))/100.0f;
}
float ActorFactor_6b1530(Ptr a) {
    return I32(a+0x15c)==14 ? 1.0f : Float32(I32(a+0x139c))/100.0f;
}

// PARTIAL69c818: exact scheduler skeleton and simplest same-skill launch route.
// The omitted regions contain real movement/secondary-skill selection, not
// invented stubs. Original function is fully byte-pinned in evidence/69c818.asm.
void Runtime_69c818_Partial(Ptr s,int actorIndex,int level,int p1,int p2,
                           int progress,Ptr state /* actor+13c4 */) {
    Ptr a=ActorPool_4bb42e(actorIndex);
    if (!a || level<=0 || level>Unknown_5d71b8(SkillManager,I32(s+8),1)) return;
    Ptr associated=Unknown_5ffb94(a);
    // progress%18==0: unknown69ea1c and optional event8 (69c8d9..69ca0c).
    Unknown_Region_69c8d9_69ce24(s,a,level,p1,p2,progress,associated);
    float factor=ActorFactor_6b14f2(a),otherFactor=ActorFactor_6b1530(a);
    if ((U8(state)^1)!=0) { // source compares XOR, not merely nonzero
        I32(state+4)=I32(s+8);I32(state+8)=0;
        U8(state+12)=1;U8(state+13)=0;U8(state+14)=0;U8(state)=1;
    }
    for (int i=0;i<=9;i++) {
        Ptr entry=state+12*i;
        if ((U8(entry+12)^1)!=0) continue;
        if (I32(entry+8)!=progress) {
            if (I32(entry+8)<progress) U8(entry+12)=0;
            continue; // strict equality triggers; an overdue entry is dropped
        }
        Ptr chosen=SkillLookup(I32(entry+4),level,0,-1);
        if (!chosen) {U8(entry+12)=0;continue;}
        //69cf6a..69d292 can insert a NextSkillID into last free slot9..0,
        // adjust iterator for a same-progress lower slot, and apply a type-specific
        // delay. Exact float CVTTSS2SI behavior is not replaced by floor/ceil.
        Unknown_NextSkillAndTimingRegion_69cf6a_69d292(chosen,state,i,level,progress,factor);
        // The above region can continue/modify i; this skeleton is NOT executable.
        if (p1==-1 && U32(p2)!=UID(a)) Unknown_5ab1b0(a,9,p2,0,0,0,0);
        if (I32(chosen+0x60)>0 || I32(chosen+0x64)>0) {
            Unknown_AlternativeSkillRegion_69d30a_69d9b5(...); // explicit partial boundary
        } else {
            //69d9ba..69da56: same-ID path skips target conversion helper69c222.
            int q1=p1,q2=p2;
            if (I32(chosen+8)==I32(s+8) || Unknown_69c222(chosen,&q1,&q2,level,a))
                DispatchEffect_6a2804(chosen,actorIndex,level,q1,q2,0);
        }
    }
    Unknown_Type20Or23TailAndCallback_69dac7_69dbe1(...);
}

// PARTIAL6a2804, specifically actor-source mode0; other source modes and the
// other 51-entry type table arms are explicit unknowns. Native table13b4078.
int DispatchEffect_6a2804_Partial(Ptr s,int actorIndex,int level,int p1,int p2,int sourceMode) {
    if (p1!=-1 && p1!=-2 && (p1<0 || p2<0)) return 0;
    if (sourceMode!=0) return Unknown_NonActorSourceRegion_6a2a78_6a2d2a(...);
    Ptr a=ActorPool_4bb42e(actorIndex);
    if (!a || I32(a+0x74)<0) return 0;
    Ptr associated=Unknown_ActorAssociationRegion_6a28d2_6a2911(a);
    Ptr target=null;
    if (p1==-1) {
        if (p2<0) return 0;
        p2=I32(s+0x18) in {3,25} ? actorIndex :
            Unknown_64140a(I32(a+0x74),I32(a+0x7c),p2);
        if (p2<=0 || p2>=I32(GlobalLimits+8)) return 0;
        target=ActorPool_4bb42e(p2);
        if (!target || I32(target+0x74)!=I32(a+0x74)) return 0;
    } else if (p1==-2) {
        Unknown_SecondIdentityRegion_6a29ec_6a2a78(...);
    }
    Unknown_AssociatedHooks_6a2d2a_6a2daa(a,associated,target,s,level);
    int result=0;
    switch (U32(s+0x18)) {
        case 0:case 1:case 5:case 10:case 50:
            result=FormDispatch_6a3714(s,actorIndex,level,p1,p2,sourceMode,0);break;
        case 19:
            result=FormDispatch_6a3714(s,actorIndex,level,p1,p2,sourceMode,1);break;
        default: result=Unknown_OtherTypeTable13b4078Arm(...);break;
    }
    Unknown_ResultHooksAndCallback_6a312a_6a3253(...);
    return result; // even this is NOT damage or effect success proof
}

// PARTIAL6a3714, positively recovered key controls:
// V18(s,63,level)<=0 or I32(s+84)==1 => returns1 WITHOUT spawning anything.
// SourceMode0 resolves actor; sourceMode1 returns0; sourceMode2 follows another
// object/owner identity. Target lookup and coordinate conversions stay explicit.
// s+7c picks origin coordinates:0/2/3 source,1 target,other return0.
// s+78 selects table13b4144:
//   0->6a3ef4,1->6a40fa,2->6a4252,3->6a45dc,4->6a4798; other return0.
// Those called helper returns are IGNORED by6a3714. It later returns1 after
// associated-object hooks, even if a helper produced zero objects.
// Thus neither AI request true, dispatch true, nor this true means a hit.

// COMPLETE form1 control flow6a40fa..6a4251; native callees remain opaque.
// Raw offsets are retained rather than assigning unproven original enums.
void Form1_6a40fa(Ptr s,int x,int y,int direction,int level,int actorIndex,
                 int priorObjectIndex,int targetIndex) {
    Ptr a=ActorPool_4bb42e(actorIndex);
    int count=V20(s,0x3f,level,a);
    int spacing=I32(s+0x1a0+(I64)level*0x160);
    for (int i=0;i<count;i++) {
        int nx=wrap32(x+(wrap32(wrap32(spacing*i)*Unknown_5d787e(direction,64))>>10));
        int ny=wrap32(y+(wrap32(wrap32(spacing*i)*Unknown_5d7854(direction,64))>>10));
        if (nx<0 || ny<0) continue;
        if (Spawn_6a4a92(s,nx,ny,direction,level,actorIndex,priorObjectIndex,targetIndex,i)<=0)
            break; // failure ends this form, NOT retry next index
    }
}

// PARTIAL6a4a92: positively recovered allocation/identity/delay checkpoints.
// I32(s+74) must be1..65535. It indexes g_MissleManager via69ba20.
// Actor must exist. Allocation6b1606(g_MissleSet,actor.world,x,y,template+20==1)
// returning<=0 fails. Object address is g_MissleSet.array+index*0x120.
// Numerous copied/virtual-derived fields are retained only in pinned asm.
// Key writes6a4f69..6a5057:
//   object+28=skill+74 (template key), +2c=object index, +30=skill pointer,
//   +38=lowBYTE(level), +3c=actor+74, +40/+44=x/y, +48=lowBYTE(direction),
//   +4c=actorIndex, +50=actorUID, +54=targetIndex, +58=resolved targetUID or0,
//   +64=priorObjectIndex.
//6a50ab..6a5169:
//   factor=ActorFactor_6b14f2(actor);
//   if sequence<0 or !(factor>0): object.delay68=0;
//   else object.delay68=x86_cvttss2si(Float32(wrap32(
//       I32(skill+19c+level*160)+Unknown_6a7766(skill,sequence,level,actorIndex)))/factor);
//   if signed delay68>1: --delay68; // not max(0,delay-1)
//6a51ed: object.age88=0.
//6a5482 calls e23b26: object.state8c=0 (complete leaf).
// The immediately following64ae3e call has state0 and hence sends no0x2b packet.
// Other associated-object notifications64b370 and hooks remain separate.

// Positive list ownership: allocation6954a6 computes region, writes index/world,
// calls6cf16c(region,index).6cf16c validates index and object+114==0, then
//4d4810(region+98,object+f8),6d8590(object+f8). The frame's6ce6a4 iterates SAME
// region+98 nodes, resolves array+node.index*120, optionally64ae3e, then e236ae.
// Network check PRECEDES that object's tick (6ced46 then6ced7c).

// Complete state0 branch control flowe23b3e..e23cf4. This is called only after
// e236ae has checked object index, owner UID/world, and other type-specific gates.
void MissleState0_e23b3e(Ptr m) {
    Ptr a=ActorPool_4bb42e(I32(m+0x4c));
    if (!a) {Unknown_e275c4(m,1,0);return;}
    bool cancel=false;
    if (I32(m+0x64)<0 && I32(Unknown_69ba20(MissleManager,I32(m+0x28))+0x20)!=2 &&
        I32(Unknown_69ba20(MissleManager,I32(m+0x28))+0x20)!=3 &&
        I32(a+0x15c)!=4 && I32(a+0x15c)!=14) {
        if (I32(a+0x140)!=7 || !SkillCurrent_5d74f8(a)) cancel=true;
        else {
            int currentId=V10(SkillCurrent_5d74f8(a),0); // fresh second lookup
            cancel=currentId==V10(P64(m+0x30),0x13); // equality, not inequality
        }
    }
    if (cancel) {Unknown_e275c4(m,1,0);return;}
    if (I32(m+0x88)<I32(m+0x68)) return;
    if (Unknown_e23cf4(m)) Activate_e24486_Partial(m);
    else Unknown_e275c4(m,1,0);
}
// e24486 requires owner lookup nonnull. For template+20==4 it can create a
// further actor via4cb242 and perform many effect/link writes; explicit unknown.
// Normal successful tail e24933 writes object.state8c=1. No age reset there.
// e236ae dispatches state0/1/2/3 ->e23b3e/e2494c/e272c8/e2769a; its normal
// tail e23b05..e23b16 increments age88 AFTER state callback, including waiting.
// Owner-invalid early exits instead call unknown_e275c4 and skip that increment.

// COMPLETE0x2b packet field assignments64ae3e AFTER gates.
// Requires index>0,state8c in1/2/3,skill pointer nonnull. Real KSkill v10(0)
// reads skill+8; no integer-ID remap exists in these field assignments.
void MisslePacketFields_64ae3e(Ptr packet,Ptr m,int objectIndex) {
    U8(packet)=0x2b;U8(packet+1)=U8(m+0x8c);U8(packet+2)=U8(m+0x38);
    U16(packet+3)=low16(V10(P64(m+0x30),0));
    int wireObjectId=Unknown_658fa2(MissleSet,objectIndex);
    I32(packet+13)=wireObjectId;U32(packet+17)=U32(m+0x50);
    Position_5d7ab4(m,&I32(packet+5),&I32(packet+9));
    // Outer function sends21 bytes to eligible players in own/eight neighboring
    // regions. UID, state, perception attribute and distance gates may suppress.
    Unknown_RecipientLoopAndSend_64af62_64b20d(packet,m);
}
// No native701->Unity11971 or native template->Unity2006..2009 identity proof.
// No recovered damage formula or hit confirmation is asserted by this file.
// Loader recovery labels +84 MissleClientOnly, +50 NextSkillID, +54
// FollowingSkillID, +58 FollowingSkillBurstMode, +74 MissleID, +78 MisslesForm,
// and per-level +194 MissleNum / +19c MissleWaitTime. See RECOVERED_LOADERS.
// These are original table-column labels, not DWARF member declarations.
