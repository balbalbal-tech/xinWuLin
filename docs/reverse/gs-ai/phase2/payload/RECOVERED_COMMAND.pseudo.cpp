// STATIC RECOVERY PHASE 2; derived ELF SHA ecc28850...3a225cf.
// Deliberately NOT compilable: Unknown_ calls, memory reads, and native ABI
// remain visible. Names not proven by .dynsym remain address/offset aliases.
// This is NOT a Unity adapter or proof that any current NPC ran these paths.

// COMPLETE leaves: 5daa0c, 5daa8e, 5daacc, 5dab44, 5dab2a.
// q = actor + 0x144c; five entries of six DWORDs; signed BYTE metadata.
Ptr QueueAllocate_5daa0c(Ptr q) {
    if (I8(q+0x78) > 4) return null;
    int index = (I8(q+0x79) + I8(q+0x78)) % 5; // signed, trunc toward zero
    I8(q+0x78) = wrap8(I8(q+0x78) + 1);
    return q + sign_extend(wrap8(index))*24;
}
Ptr QueuePeek_5daa8e(Ptr q) {
    return I8(q+0x78)>0 ? q+I8(q+0x79)*24 : null;
}
void QueuePop_5daacc(Ptr q) {
    if (I8(q+0x78)<=0) return;
    I32(q + I8(q+0x79)*24) = 0; // ONLY command DWORD, not parameters
    I8(q+0x79)=wrap8(I8(q+0x79)+1); // 5dab44; wrap occurs BEFORE modulo
    I8(q+0x79)=I8(q+0x79)%5;
    I8(q+0x78)=wrap8(I8(q+0x78)-1);
}
void QueueClear_5dab2a(Ptr q) { I8(q+0x78)=0; I8(q+0x79)=0; }
// No inferred safeguards for corrupted signed metadata: original can address
// before q. Valid queue model assumes 0<=count<=5 and 0<=head<=4.

// NEW reachability: 5aa094's actor frame branch:
// 5aaa5e optional AI holder tick; 5aaa6a ConsumeOne_5af3cc;
// 5aaad8 dispatches actor's member token+148/adjustor+150 afterwards.
// No loop draining every queued command in this consumer.
void ConsumeOne_5af3cc(Ptr a) {
    Ptr slot=QueuePeek_5daa8e(a+0x144c);
    if (!slot || !ConsumptionGate_5ae9ee(a,slot)) return;
    Copy24(a+0x12f0,slot);             // 5af421..5af442
    QueuePop_5daacc(a+0x144c);         // 5af456, BEFORE dispatch
    Copy24(a+0x1308,a+0x12f0);         // raw accepted command snapshot
    if (!Dispatch_5ae43e(a)) return;   // popped even when dispatcher rejects
    Copy24(a+0x1320,a+0x12f0);
    if (I32(a+0x12f0)==3 || I32(a+0x12f0)==25) {
        I32(a+0x12fc)=U16(a+0x1388) + (U8(a+0x138a)<<16) + (U8(a+0x13c0)<<24);
        // 5af53e..5af8ce parameter4 rewrite is proven bytewise but not fully
        // reduced here: selected/replacement skill type20 selector12 branch,
        // timing ratios via 6aa83c, then bytes +1440/+1441 + timing fields.
        Unknown_RecoveredRegion_5af53e_5af8ce(a);
        I32(a+0x1304)=0;
        if (I16(a+0x1394)>0)
            I32(a+0x1304)=0x40000000+U16(a+0x1394)+(U8(a+0x1396)<<16);
        Unknown_5d75d0(a);
        if (Flag138_200(a) && I32(a+0x12f0)==25) Unknown_5ce15a(a,0);
    }
    if (!Flag138_200(a) && I32(a+0x12f0) in {2,18,24})
        I32(a+0x12fc)=wrap32(Attr(a,0x99)<<16);
    if (Flag138_200(a)) {
        Ptr p=Unknown_5ffb94(a);
        if (!p || U32(p+0x5b20)==UID(a)) return;
    }
    Packet_64935a(a,U8(a+0x12f0),I32(a+0x12f4),I32(a+0x12f8),
                  I32(a+0x12fc),I32(a+0x1300),I32(a+0x1304));
}

// Complete gate control flow; callees retain opaque native-address identities.
// Helpers below are pseudocode labels for inlined regions, not invented native
// functions. Memory reads after events/pop/callees remain fresh native reads.
int ConsumptionGate_5ae9ee(Ptr a,Ptr c) {
    if (I32(c) in {8,9,18}) { Unknown_5ab1b0(a,8,I16(a+0x1388),0,0,1,0);return 1; }
    if (I32(c) in {24,25} && SkillType_5d7250(I16(a+0x1388))!=0) {
        Unknown_5ab1b0(a,8,I16(a+0x1388),0,0,1,0); return 1;
    }
    if (I32(c)==3 && SkillType_5d7250(U32(c+12)&65535)==20 && (Attr(a,0xa8)&2))
        { QueuePop_5daacc(a+0x144c);return 0; }
    // 5aeba2..5aece3: linked identities, not guessed pet/owner gameplay names.
    if (I32(a+0x15c)==7 && I32(a+0xe8)>0 && I32(a+0x1348)>0 && I32(c)!=27) {
        Ptr linkedActor=ActorPool_4bb42e(I32(a+0xe8));
        Ptr linkedObject=Unknown_4f3e80(Global+0x12a9f8,I32(a+0x1348));
        if (linkedActor && UID(linkedActor)==U32(a+0xec) && linkedObject &&
            UID(linkedObject)==U32(a+0x1344) &&
            Unknown_4d4906(linkedActor,28)!=0 &&
            U32(linkedActor+0x12f4)==UID(linkedObject)) {
            QueuePop_5daacc(a+0x144c);return 0;
        }
    }
    switch (U32(a+0x140)) { // switch0x1387790; >21 (including negatives) => final
        case 2: case 8: case 9: case 10: case 11: case 14: case 15: case 16:
            return 0; // keep queue head
        case 21:
            if (I32(c) in {3,14,2,19,20,17,15,4,27}) {
                QueuePop_5daacc(a+0x144c); return 0;
            }
            break;
        case 7:
            if (!Action7Region_5aedd1(a,c)) return 0;
            break;
        default: break;
    }
    // Final shared block5af2e1. Levels here are arithmetic >>16, NO &255.
    if (I32(c)==3) {
        Ptr s=SkillLookup(I32(c+12)&65535,I32(c+12)>>16,0,-1);
        if (s && (V10(s,0x1a)&4)) {
            Unknown_5ab1b0(a,20,I32(c+4),I32(c+8),I32(c+12),1,0);
            QueuePop_5daacc(a+0x144c);return 0;
        }
    }
    return 1;
}
// Return1 means continue to the gate's FINAL check, not unconditional dispatch.
int Action7Region_5aedd1(Ptr a,Ptr c) {
    if (I32(c)==3) {
        int id=I32(c+12)&65535,level=(I32(c+12)>>16)&255;
        int requestedType=SkillType_5d7250(id);
        Ptr current=SkillCurrent_5d74f8(a);
        Ptr requested=SkillLookup(id,level,0,-1);
        if (!requested) return 0; // keep
        if (V10(requested,0x1a)&4) {
            Unknown_5ab1b0(a,20,I32(c+4),I32(c+8),I32(c+12),1,0);
            QueuePop_5daacc(a+0x144c);return 0;
        }
        if (requestedType==23 && I16(a+0x1388)==id) {
            Unknown_60b5cc(a+0x1c0,I16(a+0x1388));
            Unknown_5ab1b0(a,8,I16(a+0x1388),0,0,1,0);
            QueuePop_5daacc(a+0x144c);return 0;
        }
        if (current && I16(a+0x1388)==id && V10(current,0x13)>0 && V10(current,0x14)==1) {
            RepositionProgress_5ce32c(a); // return ignored, NOT a new preparation
            QueuePop_5daacc(a+0x144c);
            //5af002..5af04e: reads parameters AFTER pop (pop only zeros cmd).
            // BYPASSES actual-ID/level normalization in ConsumeOne_5af3cc.
            Packet_64935a(a,3,I32(c+4),I32(c+8),I32(c+12),I32(c+16),I32(c+20));
            return 0;
        }
        if (requestedType!=11 && !(requestedType==13 && (Attr(a,0xc2)&1)))
            return 0; // ordinary next skill request stays queued during action7
        return 1;
    }
    if (I32(c) in {2,4}) {
        int currentType=SkillType_5d7250(I16(a+0x1388));
        Ptr current=SkillCurrent_5d74f8(a);
        if (current && (V10(current,9)&4)) return 1;
        if (currentType in {10,0}) return 0; // keep
        if (currentType==13) {
            RepositionProgress_5ce32c(a);
            I32(a+0x1300)=-1;
            QueuePop_5daacc(a+0x144c);
            // Source reads global+0x10 before c's position params.
            int global10=I32(Global+0x10);
            Packet_64935a(a,2,I32(c+4),I32(c+8),global10,0,0);
            return 0;
        }
        if (currentType in {20,23}) return 1;
        Unknown_5ab1b0(a,8,I16(a+0x1388),0,0,1,0);return 1;
    }
    if (I32(c) in {24,26}) {QueuePop_5daacc(a+0x144c);return 0;}
    if (I32(c) in {5,10,11}) {
        Unknown_5ab1b0(a,8,I16(a+0x1388),0,0,1,0);return 1;
    }
    QueuePop_5daacc(a+0x144c);return 0;
}
// COMPLETE control flow5ce32c..5ce46f. Source virtual20(selector16,level,a)
// semantics and6b421e's effects remain unknown; no guessed cooldown semantics.
int RepositionProgress_5ce32c(Ptr a) {
    if (I32(a+0x140)!=7) return 0;
    Ptr s=SkillLookup(I16(a+0x1388),I8(a+0x138a),0,-1);
    if (!s) return 0;
    int progress=V20(s,0x10,I8(a+0x138a),a);
    progress=I32(a+0x1398)>0 ? wrap32(progress*100)/I32(a+0x1398) : 0;
    I32(a+0x18b0)=progress;
    int remainder=wrap32(I32(a+0x18ac)-I32(a+0x18b0));
    Unknown_6b421e(a+0x14d8,I16(a+0x1388),I8(a+0x138a),remainder,0,0);
    return 1;
}

// COMPLETE dispatch topology; unexpanded arms remain native callees.
int Dispatch_5ae43e(Ptr a) {
    int result=0;U8(a+0x158)=0; byte saved[24]=Read24(a+0x12f0);
    switch (U32(a+0x12f0)) { // table0x1387714
        case 2: case 18: case 24: result=MovePrepare_5b63e0(a); break;
        case 3: case 25:
            if (I32(a+0x15c)==13 && Unknown_5a1cd6(a)==5) break;
            result=SkillPrepare_5b880c(a);
            int t=SkillType_5d7250(U32(a+0x12fc)&65535);
            if (!result) {
                if (t!=11 && !(t==13 && (Attr(a,0xc2)&1))) {
                    I16(a+0x1388)=0;I8(a+0x138a)=0;Unknown_5b6276(a);
                }
            } else if (Attr(a,0xc1)&2)
                Unknown_60b5cc(a+0x1c0,Unknown_60e6dc(a+0x1c0,0x168));
            if (result && t not_in {-1,3,25,6}) Unknown_b18526(a+0xc30);
            break;
        default: result=Unknown_OtherDispatchArmFromPinnedJumpTable(a); break;
    }
    if ((U8(a+0x158)^1)!=0) Write24(a+0x12f0,saved);
    return result; // NOT proof of damage, relocation, or client delivery
}

// Skill preparation 5b880c is 6060 bytes, with 5bfcb6 (4869 bytes) resolving
// actual skill. Not fully recovered. Exact positively recovered checkpoints:
// - input ID=(a+12fc)&65535; level=((a+12fc)>>16)&255.
// - optional associated-player predicate4ec042 can reject.
// - 5bfcb6(a,id,level)==0 rejects before setting an action.
// - rereads actual ID WORD+1388/level signedBYTE+138a after resolver.
// - skill lookup null or target UID resolver<=0 rejects.
// - type-dependent gates, resource/timing helpers can reject after queue pop.
// - 5b993d writes total+18ac; 5b994a clears progress+18b0.
// - 5b9f55 sets actor action7 through5aaec6; 5b9fa4 is callback6c124a,
//   whose referenced string is /script/global/skill_process_callback_s.lua,
//   NOT the skill impact itself. Native Lua was not executed.

// Actual action-member bridge, with exact table words:
// table1c225c0: action1->{5bcb1e,0}; action7->{5bea98,0}.
// 5aaec6 copies these to actor+148/+150 (5ab0e5..5ab0fc).
// Same outer tick calls the installed member at5aaad8.
void SkillActionTick_5bea98_Partial(Ptr a) {
    Ptr s=SkillCurrent_5d74f8(a);
    if (!s) { I16(a+0x1388)=0;I8(a+0x138a)=0;Unknown_5b6276(a);return; }
    int type=V10(s,4);
    if (I32(a+0x18b0)>=I32(a+0x18ac)) { // COMPLETE leaf5b55b6
        Unknown_CompletionRegion_5beb22_5beeea(a,s,type);
        // Includes restore/action transition, optional follow skill reentry,
        // callbacks and clear ID/level. Not assumed simply 'idle'.
        return;
    }
    Unknown_SkillRuntime_69c818(s,I32(a+0xc),I8(a+0x138a),
        I32(a+0x12f4),I32(a+0x12f8),I32(a+0x18b0),a+0x13c4);
    // Positive boundary:69c818 is reached on incomplete action; it rejects
    // absent actor or level<=0/above manager maximum before later timing,
    // target, missile/effect helpers. Its full effects are NOT recovered here.
    Unknown_PostRuntimeRegion_5bef45_5bf049(a,s,type);
}

// FULL observed packet field writes64935a AFTER actor/owner resolution.
// Buffer byte0x16 has no write in this function; retain unspecified byte.
void PacketFields_64935a(Ptr buf,Ptr a,U8 cmd,I32 p1,I32 p2,I32 p3,I32 p4,I32 p5) {
    U32(buf+1)=(cmd==3||cmd==25)?30:22;
    U8(buf)=0x26;U32(buf+5)=UID(a);U8(buf+9)=cmd;
    I32(buf+10)=p1;I32(buf+14)=p2;I32(buf+18)=p3;
    if (cmd==3||cmd==25) {I32(buf+23)=p4;I32(buf+27)=p5;}
    Unknown_SendRegion_64844a(a,buf,U32(buf+1)+1,100);
}

// REAL .dynsym names establish attributes0x145..148 SkillConvertFrom1..4,
// 0x149..14c SkillConvertTo1..4. This selection is only a region of5bfcb6,
// after earlier skill-owning/level gates and before other type-specific paths.
Pair FirstConversion_5c005b_5c0129(Ptr a,int requestedId) {
    Pair result={0,0};
    for (int i=0;i<4;i++) {
        U32 from=Attr(a,0x145+i),to=Attr(a,0x149+i);
        if (from!=0 && to!=0 && ((from&65535)==requestedId || (from>>16)==requestedId))
            { result={to>>16,to&65535};break; }
    }
    return result;
}
// Later5c0217..5c0254: both positive => actual ID=lowWORD(result.id),
// actual level=lowBYTE(result.level). Other branches can override differently.
// NO observed table or hardcoded bridge proves701->11971 or NPC->Unity IDs.
