# Finite actual GS walk-step contract

2026-10-14. Static-source recovery for a NORMAL ON-FOOT, SINGLE-HERO, KNOWN SAME-REGION, DIRECT-CLEAR movement slice. Implementation-ready semantics, not a implemented/playable integration or full heartbeat. Never executed, loaded or emulated original GS. No SDK, repository, Git, Library or live-owner changes.

## Result and exact scope

The selected source action chain closes as action1 → 5bcb1e → 5bbd96 → 5ffd94 → direct-clear/near 5e9ea4; successful commits perform real ordered occupancy mutations and trigger-cache handling. There is no elapsed-time ticker, target snapping, fake terrain callback or implicit script no-op. Region transition and obstacle search remain explicitly unsupported. Source command establishment, notification, admission and heartbeat boundaries remain the separate WALK_DISPATCH_CONTRACT; this document cannot authorize bypassing them.

Evidence: exact ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. EVIDENCE.json has complete raw hex, file offsets, SHA256, direct call sites and freshly disassembled ASM for 20 finite ranges (7,935 bytes), plus 528 bytes of direction tables/pointers. All ASM bytes were checked against corresponding PT_LOAD bytes. Symbol names stripped from objdump output because nearest-export names were misleading. extract_static.py reproduces read-only verification. No whole ELF is copied here.

## 1. Admission profile and shared authority

Require one serialized authority object shared by command/action/position/terrain/occupancy. Coordinates and dynamic overlay must be from the exact same world snapshot/version. The root's embedded context owner pointer at +118 must refer to this same root. Native pointer storage is represented by explicit identity relations in managed code, never callable native pointers.

Required known observations:
- Selected action1 and its source callback tag5bcb1e; positive root pool index+0c; real pool slot resolves this root; real player-root flag+138 &200 and player relation used by stop. The trigger helper tests +0c, NOT owner+13c.
- Existing dispatch profile, including actual no-companion tuple, A[c2]&1==0 for stop/action installation, and known mode fields. A[177]==0; A[182]==0; on-foot +1448&100==0; A[b9]<=0. These are supplied/verified values, not defaults. A[b9]>0 requires60e794; A[182]!=0 can require609580. They are not assumed no-ops.
- Current command target C.x/C.y (root12f4/12f8), operand3 (12fc), current direction94; location world74, region7c, cells80/84, offsets8c/90; context128/12c/130/134; flags138 and1448 separately; root110c trigger cache.
- Initial playable profile uses known kind15c!=4, actual occupancy ownership and +138&400==0, mode0. Type4 mode2 function semantics exist but live type4 activation mode0-vs2 provenance remains unresolved: do not activate it through this profile. Unknown kind is not equivalent to !=4. Native skip-occupancy flag branch can be tested separately when flag400 is known set; it is not a way to avoid normal live ownership.
- Valid region index<world+28; region origin168/16c known; valid cell x0..15,y0..31; fixed offsets0..32768 inclusive. World/region identity stable through operation. Require target within this region's native-unit rectangle and all global fixed-point arithmetic representable in int32. Require squared native target distance<2^24 and dy*1024 representable. This finite bound removes int32 overflow and binary32 rounding ambiguity. The selected same-region rectangle normally makes distance-square much smaller than2^24; still check actual values.
- Every terrain cell actually read by existing6da1f2/6cf854 is known and authoritative. A direct-clear probe means that source query returned0 before old occupancy removal. A presumed empty map or a navigation mesh result is insufficient.
- Each successful destination's trigger DWORD is known zero. Exact source query is below. It may be proven by actual loaded zero cells, or a separately identified NEW trigger-free world construction with known producer history; never infer from no observers or zero barrier.

The finite adapter may preflight against a versioned scratch state and then commit once, or execute source prefixes with explicit partial results. Preflight/transactionality is NEW safety policy. No executing copied machine code or generic x86 emulation is involved.

## 2. Coordinates, direction and float rules

5ffd12(root,0,0) calls6d99d0(world,region,cellX,cellY,0,0,out baseX,out baseY). With valid region:
baseX = region.origin168 + cellX*32; baseY = origin16c + cellY*32.
5ffd94 makes fx=baseX*1024+offsetX; fy=baseY*1024+offsetY. This is fixed1024, NOT Q16. Its target remains integer native units. 5e9ea4 uses arithmetic fx>>10,fy>>10 for both arrival and direction; sub-unit fractions do not participate in those tests.

Near test5ea5f0 is signed-int32 (ix-targetX)^2+(iy-targetY)^2 >= 16^2. Thus strictly <256 is near. For near5e9ea4 writes context+10,+14,+1c to0 (root128,12c,134); leaves context+18/root130 and outputDirection unchanged; returns0. No terrain access or direction quantization. 5ffd94 still writes preserved direction through6005ae before returning0; 6005ae is a leaf low-byte store to94 with no other effects.

Non-near uses516d81(ix,iy,targetX,targetY):
1. Identical coordinates return-1 (unreachable after finite non-near check).
2. 506118 computes signed int32 sum of squared coordinate differences; cvtsi2ss at506164 converts to binary32, cvtps2pd at50616b promotes it to binary64; sqrt@PLT44b538; cvttsd2si at506173 truncates toward zero. Do NOT generally substitute double-only hypot, Math.Round, or exact integer sqrt. Under the explicit nonnegative sum<2^24 bound the int→float conversion is exact regardless of rounding mode. The selected positive finite input plus standard sqrt/truncation is sufficient here; this is not recovery of process-wide FP environment.
3. d=distance result; d==0 returns-1. q=truncTowardZero(((targetY-iy)*1024)/d), signed idiv at516df9. Require -1024<=q<=1024; refuse arithmetic-unsafe states rather than accessing invalid table memory.
4. Start selected=-1; for i=0..31, stop when Y[i]<q; otherwise selected=i. For finite q this selects a valid index0..31. If Y[selected]!=q, compare upperGap=Y[selected]-q and lowerGap=q-Y[selected+1]; increment selected only when upperGap>lowerGap. Ties retain lower index. The lookahead may access Y[32].
5. If targetX-ix>=0 AND selected!=0, direction=64-selected; otherwise direction=selected. Result in0..63. No atan2 or trigonometry substitutes.

Tables: read actual DWORD constants, not regenerated sin/cos. GOT relocation1e8a8b0 → symbol g_nSin1e94dc0 → pointer1e94bc0 supplies Y; GOT1e8c050 → g_nCos1e94dc8 → pointer1e94cc0 supplies X. EVIDENCE records ELF relocations and pointer bytes. DIRECTION_TABLES.json includes all128 exact integers. 5d787e returns X[direction];5d7854 returns Y[direction], each via4c16d0(direction,64), which reduces to direct index. Cardinals: d0=(0,+1024), d16=(-1024,0), d32=(0,-1024), d48=(+1024,0). d8=(-724,+724), d56=(+724,+724). This is source-native orientation, not the Godot/presentation orientation policy.

Resolver delta = table component * supplied probe step. At command establishment the step is10. At actual commit it is the current clamped substep1..31. 5ea652 reads the context owner's CURRENT map/region/cells/offsets and passes deltaX/deltaY to6da1f2; do not pass world target or pre-scaled speed.
- Query0: set only context+14/root12c=0; outputDirection=computed direction; return1. Do not reset other context words.
- Query255: source returns-1, no output/context writes on this branch. Distinguish a real known255 from UnsupportedUnknownRegion. It can be tested as a terminal source failure; initial live profile excludes nonlocal probes, so does not intentionally walk into it.
- Any other nonzero result enters obstacle/stateful search5e9fc5 onward. Finite adapter returns UnsupportedObstacleBranch with actual code and boundary BEFORE inventing any direction. Existing code4/5 dynamic barriers are not source stop0 by themselves.

A direct-clear resolver probes the destination delta through6da1f2, not a general swept-segment/NavMesh raycast. Do not claim this proves every intermediate point clear or add interpolated collision checks while calling them original. Any additional whole-path authorization is a labeled NEW mobile policy. Direction is recomputed per substep from truncated native-unit current coordinates, so “straight-clear” names the direct resolver branch, not an exact continuous line integrator.

Use existing query kernel's >=32768 probe normalization, static quadrant interpretation and self-cell code4 exception unchanged. Commit below deliberately uses >32768. A probe and a commit can name different grid cells exactly at an offset boundary: both observations must be represented, not reconciled by changing source comparisons. Require BOTH probe and commit stay in the supported region; trigger query uses COMMIT cell.

## 3. Action1 and finite substeps

5bcb1e:
1. Read A[a8]; if bit2 set, invoke real finite stop5b6276 and return. No movement, and no second idle callback in this frame.
2. Read signed16 field14cc. If >100 clear +1448 bit2000000 with5a9398; otherwise set it according to +1448&100. On-foot gives clear in either case. A182==0 proves no recalc callback; retain actual flag writes.
3. Read A177; selected domain0 bypasses entire positive-speed-accumulation path. It does not rewrite18cc on this callback's zero branch.
4. unsigned high16 of C.operand3 when >0 is selected speed; otherwise read A99 because mode2000000 was cleared. This is current C, not LastSuccessful. No duration scaling.
5. Invoke5bbd96(root,speed) once.

5bbd96 ordinary action1 fixes special action7 flag=false. If A177==0 and speed>32, speed becomes31. Otherwise retain speed. For positive speed, split signed quotient/remainder by31 and call5ffd94 once for each31, then nonzero remainder. For selected profile speed1..31 gives one call, speed32 gives31+1, speed33 or larger gives one31. Speed0 yields no calls but DOES reach final flag writes and remains action1; it must not be normalized into automatic stop. Negative speeds are outside initial live profile (native -1..-30 reach negative remainder call and stop; other negative-multiple cases differ).

On each successful5ffd94:
- Read A[b9]; <=0 proves60e794(root attributes,0x74) branch skipped. Never replace positive by no-op.
- Call5f08da(root+1058,root), detailed below, after EVERY successful substep, before the next query.

On any source5ffd94 return0: special action7 flag=false so stop5b6276, return immediately; no final movement flag writes. Earlier completed substeps and their occupancy/trigger effects remain committed. Failed substep's near-context reset/direction store also remain. There is no whole-frame rollback, target snap, automatic queue replay or external stop-command notification generated by this helper.

If all substeps complete (including zero-substep speed0):5a9398 sets +1448 bit1000000 and clears +1448 bit400. These flags are distinct from occupancy mask400 at +138. A182==0 guards both. Caller5bcb1e then returns. It does not itself run idle after a stop.

## 4. Exact5ffd94 same-region commit

Step<=0 → source0 immediately, before location accesses. Step>31 clamps31. Negative region7c → source0. Initial playable domain requires valid positive step and valid region; these early exits still make good leaf tests.

1. Compute fixed coordinates via5ffd12/6d99d0. Resolve pool slot via4bb42e using root+0c: leaf returns null when index<0 or index>=pool+8; otherwise returns pointerArray[index]. It does not allocate/activate. Require explicit slot identity to this root, not a fabricated pool object. Lookup happens even if near branch will stop.
2. Initialize outputDirection from signed byte94; invoke5e9ea4 with actual step and current C target; call6005ae BEFORE comparing resolver result to1.
3. If result!=1 return0; no position or occupancy effects. Near context effects remain.
4. On1 recompute deltas with outputDirection and step; save old(region,cellX,cellY,offX,offY); write offX+=dx then offY+=dy (5fff2a..5fff56).
5. Read root+138 mask400. If zero call Remove6d048c on OLD region/cells; mode=(resolvedPoolRoot.kind15c==4?2:0). Return ignored. Initial live profile0. Do not skip when cell unchanged.
6. Normalize X offset first, then Y: if <0 decrement respective cell and add32768; else if >32768 increment cell and subtract32768; equality32768 remains. Exactly one normalization per axis, not a while-loop. Domain step<=31, table components<=1024 and starting offsets0..32768 proves at most one required adjustment.
7. For selected same-region branch normalized cellX0..15,cellY0..31, all four region-transition arms are skipped. Still test current region>=0 at6001cb.
8. Re-read root+138 mask400; if zero call Add6cfab6 on NEW cells/current region, same kind mode, value0. Return ignored. Occupancy effects follow their exact saturating count contract. Mode0 remove0 then add1 is source behavior on inconsistent state; the host must not invent successful rollback/inverse assumptions.
9. Compare current region to saved region at600414. Equal jumps directly to600589, return1. This is the source proof that6dd0de,6dd502,8014f6,768666 and region-list/player side effects DO NOT execute in this domain. No observers alone is not that proof. Root78 cached region ID is unchanged because its write is only in crossed-region tail.

## 5. Region transition refusal and rollback distinctions

Cross-region native behavior retained as evidence, not implemented by this profile:
- X<0 uses old Region+130 and adds16 to cellX; X>15 uses+140 and subtracts16.
- Then negative region branches600346; ONLY exactly-1 restores saved region/cells/offsets, unconditionally Add on old cells (no repeated flags138&400 gate), and returns0. Direction/context are not restored. This is per-substep position recovery, not whole-action rollback, and saturating occupancy need not be inverse.
- Y<0 uses current Region+138 and adds32; Y>31 uses+128 and subtracts32. Y transition does not repeat the same negative-region check before Add.
- Other cross-region outcomes invoke list/player/trigger effects. No clean generic native rollback is proven.

Recommended NEW safety rule: preflight all reads and mutations for a bounded action on an isolated semantic shadow state with version checks. Refuse unknown/obstacle/nonlocal destinations without committing that planned action. Earlier command dispatch may already be committed; report that prefix honestly. Better, a host choosing request-level inert refusal may perform NEW preflight before dequeue; label it as an adaptation rather than native ordering. A real source near return0 is NOT Unsupported and must commit source stop plus any already-successful substep.

Do not call source Remove then attempt to use Add as a general inverse when later host validation fails. Validate first, or retain exact original bytes for NEW atomic apply rollback. Never claim a thrown serializer or lost socket authorizes replaying a native action.

## 6. Trigger closure, no hidden callbacks

5f08da is called with firstArg=root+1058. It tests player flag via4b9eee; positive root index via4d48bc (literal root+0c getter); world74>=0; region7c>=0. Our live profile takes all these gates.

6cf6ca(region,x,y) is a pure leaf, range6cf6ca..6cf71b. It checks x<0,y<0,x>15,y>31 in that order; invalid returns0 without access. Valid returns signed DWORD at Region+0x970+4*(32*x+y). This is x-major trigger storage, separate from static barrier170 and all byte overlays1170/1370/1570.

Compare returned trigger with (root+1058)+b4=root110c. Equal: return, no write/callback. Changed: store new trigger to110c; if0 return. Changed nonzero: player lookup5ffb94 followed by script4b223a, unsupported in first slice. Requiring known trigger0 proves script branch unreachable while preserving necessary reset when old cache was nonzero. Unknown trigger is a blocker; do not default it0. The safest first live contract restricts all future traversable supported cells to known0; otherwise stop at NEW preflight before any mutation.

## 7. Proposed bounded API and trace

NEW interfaces, not native symbols:
- KnownWalkSnapshot: root/shared command/action/flags/attributes/context/location/player+pool identity; owned region version, origin/static/dynamic/trigger data knowledge.
- PlanSelectedActionOnce(snapshot,acceptedFrameBoundary): SourceActionPlan or Unsupported{pc,reason,requiredObservation,committedPrefix}. Frame boundary is inherited from actual source command/action slice, not a new ticker or standalone accepted-core permission.
- Plan carries ordered reads, root writes, overlay mutations, per-substep SourceReturn, trigger-cache writes and stop/action-selection changes. Integrate existing query and occupancy modules; no second terrain or actor copy becomes live authority.
- Apply(plan,expectedVersion) commits once in existing serial actor/world update. Event consumers cannot reenter mutable state. Planning/version enforcement is NEW hosting; emitted semantic order matches source.
- Immutable trace: Action1Invoked → mode update → speed selection → for each substep{current target snapshot, direction-resolver result, direction write, offsets write, old occupancy remove/result, X/Y normalization, new occupancy add/result, SourceReturn1, trigger query/cache change} → final flag writes; or SourceReturn0 → StopSelected. No success event for Unsupported.
- Distinguish `StoppedNearTarget`, `StoppedSourceFailure`, `Moved`, `NoSubstepsSpeedZero`, `Unsupported`. Near arrival is derived from exact near branch, not equality of positions. Count successful substeps and report final actual position.
- Source stop changes action/idle counters using dispatcher contract. A NEW mobile owner terminal49 may consume one moving→idle trace, but is not recovered GS ACK. No C2S47/48/54 reported position becomes authoritative. No 48 cadence or delta-time is introduced.

## 8. Literal implementation test matrix (planned, not GS executions)

1. Native direction cardinals and diagonals: from(0,0) to(100,0)→48;(-100,0)→16;(0,100)→0;(0,-100)→32;(100,100)→56;(-100,100)→8. Exact table integers724, not round(sqrt(.5)*1024) regenerated at runtime.
2. Actual quantizer tie: q877 between Y5=903 and Y6=851 gives gaps26/26, retains selected5. q876 selects6. Use this table test rather than an atan2-derived angle tie.
3. near distance225 (15,0)→0;256 (16,0)→non-near. Literal squared255 is not representable as sum of two integer squares; test helper comparison abstractly if needed, and use actual vector(15,5)→250 vs(16,0)→256. Fractional fixed coordinate near boundary uses arithmetic >>10, not rounded float world position.
4. Direction resolver near clears root128/12c/134 only; preserves130 and direction. Direct-clear only clears12c; preserves128/130/134. Source255 preserves all context/direction. Code4/5→UnsupportedObstacleBranch in finite adapter, not successful0.
5. Mode0 registered current cell count1, same-cell query self-code4 exemption→0; commit removes1→0 then adds0→1 despite no grid change. Different probe cell containing another actor remains blocked. Query reads before remove.
6. OffX1024,dx31744 gives32768: commit old cell/off32768 while probe increments cell/off0. Next positive move normalizes once. Test negative off0 with dx=-1024 gives previous cell/off31744. X then Y normalization ordering.
7. Speeds1,30,31→one substep;32→31+1;33,65535→31 underA177==0. Speed0→no query/occupancy/trigger, but sets1448 bit1000000 and clears1448 bit400, does not stop. Unsupported negative live speed remains separate.
8. Start native x64,targetx80,y same,speed32,clear query: first31-unit movement ends x95 (15 beyond target), trigger query runs; second1 call near-stops without moving. Final actual x95, no snapping; final flag writes skipped. Test direction/context stop writes and retained first commit. Speed31 leaves action1 atx95 until next frame near-stops.
9. Starting near on action1: no overlay/trigger operation; stop once, no idle callback same frame. Establishing near command2 still records source command success/notification before same-frame near stop.
10. Zero trigger with old cache123 writes0; zero→zero no cache write. Unknown zero cannot be assumed. Changed nonzero→Unsupported before planned mutation; positiveA[b9] or A182 nonzero similarly blocked, no fake callee.
11. Probed same-region but commit cell differs at equality boundary: query and trigger read each proper cell. Probe region transition even when commit remains old region→unsupported selected profile. Commit region transition likewise unsupported.
12. Missing pool identity, map origin, overlay byte, current flags/kind, trigger knowledge or dispatch boundary→typed unsupported with real committed prefix, not source0. Applying against stale version fails NEW atomic policy without duplicates.
13. Cross-region exact-1 rollback verified only by static pins; do not enable live generic rollback. Already committed prior substep remains on later real near0/source failure.
14. Existing source frame rejected→no action invocation; exactly one invocation per actual NPC boundary. Command queue and C target are the sole existing owners, including backlog-discarded C change.

The bundle's validation runs only byte extraction, source-pin assertions and hand-derived arithmetic/table fixtures. It does not test any managed implementation or execute/emulate the original ELF. Release still requires candidate build/tests, actual map/actor provenance and Godot/mobile wiring validation.
