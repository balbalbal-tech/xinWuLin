// BOUNDED STATIC EXCERPTS ONLY. Not an implementation of whole5c5d52/5afb1a.
// Same ecc28850...a225cf input. Stack offsets anchor locals, not C++ field names.

// 5c5d62/5c5d76: target = incoming RDI, source = incoming RCX.
// 5c5e0e..13: sourceIndex = Index(source), stored rbp-32c.
// 5c605b: ledgerModifier(rbp-2ec) initially0.
// 5c6083..609e: affectedAttribute[3] = {2,15,17}.

// Partial input extraction5c6311..636b and dispatch5c666d..66a2.
void Excerpt_EffectRecordType30(RecordBase records,int selectedRecord) {
    int type=I32(records+72*selectedRecord+0x3c);
    int value=I32(records+72*selectedRecord+0x44);
    // Earlier record filtering/reordering, and other38-case arms stay unknown.
    // Exact table13879a4[30] ->5cc5a5, not a guessed attribute enum name.
    if(type==30)ledgerModifier=value; //5cc5ab, assigns (not max/add)
}

// Partial tail5cc9a6..5ccc97, reached after unknown effect calculations.
// amount[] = local rbp-410/-40c/-408. Their entire derivation is NOT recovered.
void Excerpt_ApplyThreeAmounts(Actor target,int sourceIndex,int amount[3],int ledgerModifier) {
    int affectedAttribute[3]={2,15,17};
    for(int i=0;i<3;i++) {
        if(amount[i]<=0)continue;
        Unknown_60abe0_WithKnownPrefix(target+0x1c0,affectedAttribute[i],wrap32(-amount[i]),1);
        //5cca06 before record. Attr2 postprocessing may change final life.
        Unknown_5cca0b_Through_5ccb9c_AttributeF3SideEffects(target,affectedAttribute[i],amount[i]);
        if(i==0) //5ccb9c..5ccbd3: only first amount updates this ledger
            Unknown_5e0a46_WithRecoveredRecordTail(target+0x1240,sourceIndex,amount[0],ledgerModifier);
        localPacket[0]=byte(0x35+i);
        WriteU32LE(localPacket+1,UID(target));
        WriteI32LE(localPacket+5,amount[i]);
        if(i==0) {
            localPacket[9]=(Unknown_4b9eee(target)!=0?0:2);
            if(localAtRbpMinus34c!=0)localPacket[9]=3;
        }
        // i1/i2 DO NOT write byte9 here. It may be stale/uninitialized; do not
        // silently fill with0 in a recovered packet serializer.
        Unknown_64844a(GlobalFunction+0x2950,target,localPacket,10,100); //5ccc79
    }
}

// Separate BOUNDED reverse-source branch5ccea6..5ccf4f. Reachability and
// derivation of rbp-310 remain unknown; no universal reflection rule invented.
void Excerpt_5ccf1d_ReverseSource(Actor originalTarget,Actor source,int amount,int affectedAttribute) {
    // Preceding5ccea6..5ccef5 caps amount to source's selected attribute.
    Unknown_60abe0_WithKnownPrefix(source+0x1c0,affectedAttribute,wrap32(-amount),1);
    Unknown_5e0a46_WithRecoveredRecordTail(source+0x1240,originalTarget.i32[0x0c],amount,0);
    // Then constructs packet35 for source. Complete branch/gates not restored.
}

// BOUNDED actor post-action maintenance branch5b0f9b..5b0ff6.
// Call edge5aaaf4 ->5afb1a is after action member invocation in5aa094,
// and skipped there when actor+1448 has flag80.
void Excerpt_5b0ff1_PeriodicLedgerCleanup(Actor actor) {
    int frame=Native_4d4a8a_GlobalFrame();
    if(frame%180==0)Recovered_5e1db8_CleanThreeSlots(actor+0x1240);
    // Other preconditions in the surrounding18793-byte function are unknown.
    // This condition is NOT the cleaner's separate signed elapsed>270 test.
}
