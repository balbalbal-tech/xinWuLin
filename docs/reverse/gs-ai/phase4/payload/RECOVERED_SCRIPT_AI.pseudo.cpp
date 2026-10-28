// Phase9 — readable static recovery, NOT original source or executable C++.
// Symbols shown by their original literal name only where tied to export tables.
// Every unknown call remains an address; offsets are not invented DWARF fields.

// TEMPLATE/CREATION PATH, independent of the earlier AI0..8 switch:
// 5f6eec: one-based column53 ("行为树脚本" in the pinned source table), maximum80B.
template.dword154 = path[0] ? f5680b_path_hash(path) : 0; // 5f7c93..5f7cc3
// 5ad3f6, later than AI mapping at5add51..5ae045:
if (template.dword154 != 0) {                            // 5ae395
    int actorIndex = fn_4b9edc(actor);                    // 5ae3aa
    (void)fn_7edc15(template.dword154,"OnCreate","d",actorIndex,0); // 5ae3d8
}
return 1; // callback result ignored; no evidence callback succeeded

// 7edc15 generic call bridge, not an AI32-only dispatcher:
script = fn_6f641c(globalScriptHolder, hash); // hash0 or failed lookup -> null
if (!script) return 0;
// Actual calls f67ba6(number), f67aaa(name); semantic names are literal evidence.
fn_f67ba6(script,0.0);  fn_f67aaa(script,"PlayerIndex");
fn_f67ba6(script,0.0);  fn_f67aaa(script,"PlayerId");
fn_f67ba6(script,-1.0); fn_f67aaa(script,"SubWorld");
int saved = 0; fn_f6794e(script,&saved);
int result = fn_f668a8(script,functionName,0,format,va_list);
fn_f6798e(script,saved); return result; // caught exception ->0; nonmatching rethrow

// f668a8, ONLY the format"d" path used above:
if (!script.dword08 || !script.ptr110) return 0;
// Several name/context preparation calls omitted, not asserted side-effect-free.
fn_f67b28(script,functionName);
if (fn_f853d9(script.ptr110,-1) != 5) return 0; // opaque original type code
// jump-table157c9ac['d'-0x4e] ->f66a99; consumes signed int via va_list.
fn_f85a04(script.ptr110,(double)va_arg_int(args)); argumentCount++;
// After setting an opaque VM control value through f86ce1:
int code=fn_f89468(script.ptr110,argumentCount,requestedResults /*0*/);
// Restore VM control through f86ce1. Nonzero code logs and returns0; else1.
// VM implementation, script loading/cache and actual OnCreate body remain unknown.

// NATIVE EXPORT REGISTRATION, not merely names found in strings:
// 4b0a58 ->4aff4f ->9918a8. 4aff4f gets manager pointer via4ba2ae.
// 9918a8 calls f680ee(manager,GameScriptFuns,996) at9918cc;
// and f680ee(manager,g_NpcScriptFuncs,19) at991923. Relocations bind both tables.
int fn_f680ee(manager, pairs, int count) {
    if (count<=0 || !manager.ptr00) return 0;
    for(int i=0;i<count;i++) {
        fn_f85b35(manager.ptr00,pairs[i].function,0);
        fn_f86223(manager.ptr00,pairs[i].name);
    }
    return 1;
}
// Pairs include ChangeNpcToFight=e3889b, AddUnitStates=e44dc0,
// PushAiParam=9ddf2c, ClearAiParam=9de081. VM internals are explicit boundaries.

// e3889b "ChangeNpcToFight", arguments after original numeric conversion.
int ChangeNpcToFight(L) {
    int n=fn_f84cf7(L), index=0, registry=1, kind=1;
    switch(n) {
      case 3: int k=cvttsd2si(fn_f8569a(L,3)); if(k>=0 && k<=15)kind=k;
              // fallthrough
      case 2: int r=cvttsd2si(fn_f8569a(L,2)); if(r>=0 && r<=23)registry=r;
              // fallthrough
      case 1: index=cvttsd2si(fn_f8569a(L,1)); break;
      default:return 0;
    }
    if(index<=0 || index>=globalLimit) return 0;
    actor=fn_4bb42e(pool,index);
    if(!actor || actor.dword15c==5) return 0;
    actor.dword15c=kind;
    ai=fn_4f2eee(factory,registry);
    fn_58b1bc(actor+0xef8,ai,0); // CURRENT A8 only, baseline B0 unchanged!
    fn_64c262(..., packet{word0=0x51,word2=(short)kind},...); // remaining protocol unknown
    return 0;
}
// registry16 is accepted numerically but factory slot16 was never populated.
// registry17/18/19/20/23 can reach respective SMAI classes through this API;
// that does NOT prove any specific brain script calls it or updates baseline.
// AddUnitStates e44dc0: state/type argument7 accepts registry0..23 then same
// factory/58b1bc(...,0) path at e452df/e452fa. Other state types not recovered here.

// 9ddf2c "PushAiParam" and9de081 "ClearAiParam":
if(fn_f84cf7(L)<=0) return 0;
int index=cvttsd2si(fn_f8569a(L,1));
if(index<=0 && globalLimit<=index) return 0; // original odd AND, do not fix
actor=fn_4bb42e(pool,index); if(!actor)return 0;
// Push reads args2..6 without an explicit six-argument guard:
fn_58bd76(actor+0xef8, intArg2,intArg3,intArg4,intArg5,intArg6);
fn_f85a04(L,1.0); return 1; // returns success value even if queue push drops full
// Clear instead calls58be4c, then also pushes1.0 and returns1.

// 58bd76: queue/container at holder+110 == actor+1008; separate from144c commands.
void PushAiParamRecord(holder, p0,p1,p2,p3,p4) {
    if(fn_591e56(holder+0x110) > 9u) return;
    fn_591e70(holder+0x110,Record5Dwords{p0,p1,p2,p3,p4});
}
// 58be4c repeats591e96(front removal) while591e56(size)!=0.
// 58be0e tests591eb0(empty); returns null or591eca(front).
// Native deque allocation/error behavior in5931e8/5932e6 etc is not recovered.

// 566c42: registry17/18/19 memberB0=f9 ->vF8. Constants use Phase8 constructors.
int SmaiQueuedPointIdle(ai,actor,opaque) {
    rec=fn_58be0e(actor+0xef8); if(!rec)return 0;
    point={rec.dword04,rec.dword08}; self=fn_5ffc8a(actor);
    // x86 wrap32 at subtraction, abs and sum; signed <=96, not safe Euclidean math.
    if(wrap32(abs32(wrap32(self.x-point.x))+abs32(wrap32(self.y-point.y)))<=96) {
        if(ai.virtual20(0)==19)
            fn_58bd76(actor+0xef8,rec[0],rec[1],rec[2],rec[3],rec[4]); // before pop
        fn_58bdee(actor+0xef8);
        rec=fn_58be0e(actor+0xef8); if(!rec)return 0;
        point={rec[1],rec[2]};
    }
    point=fn_6412b4(point,96); // two original LCG draws; Phase8 recovery
    (void)fn_5aca52(actor,2,point.x,point.y,actor.dword70,0,0,0,0);
    return 0; // even if movement was enqueued; acceptance/arrival not established
}
// At count10, patrol's requeue is rejected BEFORE pop: count then becomes9.
// At count1, patrol requeues then pops, leaving the single destination in place.
// These are pure queue consequences, not observations of original GS execution.

// UNRESOLVED JOIN: NPC AI32 -> missing brain OnCreate body -> chosen native AI/
// timer/graph. No original graph registration or Unity567..570 mapping proven.
