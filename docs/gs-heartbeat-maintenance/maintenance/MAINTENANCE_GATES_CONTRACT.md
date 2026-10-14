# Ordinary empty-effects maintenance5afb1a: finite conditional closure

2026-10-14. Static-only. No original executable execution, loading or emulation; no SDK, Git or Library operation. Addresses/offsets/attribute indexes below are hexadecimal unless explicitly marked decimal.

## Result and limits

The complete normal path5afb1a..5b4482 is closed for the explicit current-state profile below, composed with the independently recovered three-empty-collections60cfde contract. This is a finite subset of ordinary initialized living players/nonplayers, not a proof that the currently selected gameplay template actually belongs to it. The remaining acceptance work is to supply authoritative observations/producers for this profile on the same live root. Unknown fields must not be fabricated as zero; constructor evidence is valid only for fields not subsequently overwritten.

Every due cadence is executed. This contract does not set skip flags, discard frames, freeze counters, substitute idle regeneration, or grant full-heartbeat readiness independently of the outer-tail contract.

## Profile

- A means root+1c0, with direct signed32 cells A[i]. The current effects collections are genuinely initialized and empty: ring root+a50; vectors root+a78, +a90, +aa8; and60cfde's lists A+a98, A+ac8 and map A+900. Preserve actual headers/owners, not a caller-supplied `empty` claim.
- Signed16 root138c=0. root d2=0. flags1448=0. root f24=0. Root14d0 is a known signed32 scalar, with any value allowed; it is not assumed zero.
- Living bounded resource values: 1<=A[2]<=A[1]<=INT_MAX; 0<=A[f]<=A[e]<=INT_MAX; 0<=A[11]<=A[10]<=INT_MAX. Resource maxima may remain whatever authoritative template supplies. No death/damage path is admitted by this profile.
- Explicit observed zero cells: A[3],A[4],A[5],A[6],A[7],A[8],A[9],A[a],A[b],A[c],A[d],A[3d],A[40],A[41],A[62],A[63],A[64],A[65],A[89],A[8d],A[8e],A[8f],A[a8],A[bd],A[c6],A[c7],A[e8],A[ed],A[f0],A[f1],A[f2],A[10a],A[10b],A[112],A[117],A[118],A[159],A[15b],A[162],A[188],A[189],A[18d],A[1da]. This list includes cells whose later read is gated away in some invocations, allowing a simple stable profile; it is not permission to initialize unknown cells.
- root12b8,12bc,12c0 are known zero (the three root1240 child target slots).
- root18d4 is owned signed32 mutable state, initially2 for source fresh-reset provenance; root18b4 is owned16-bit state, initially0. Never reapply those defaults each tick.
- Nonplayer: flags138&200=0. Player: real flags138&200, signed13c and actual valid player pool slot produce the same live player; player6008=0 and6010=0 are observed. Native180-frame player processing dereferences the resolved player without a null check, so a null player is not an admissible living-player shortcut.
- Current global32 frame is source-observed (serialized stable snapshot is separately declared NEW adaptation). Global+12ef08 is a source-owned current signed32 scalar R. On every180th frame compute D=low32(600*R), then signed frame%D. D must be nonzero. Overflow is native32 wrapping, not unchecked host-long multiplication. Since600 is divisible8, D cannot be-1, so the signed INT_MIN/-1 exception cannot arise for this divisor. A bounded positive default18 source instance gives D10800 decimal, but the setter can change it, including to0.

## Source provenance, not invented defaults

1.606ee2 fresh reset calls memset at6070b3 for A[0..7cc), then6070bc sets A+2f8=A[be]=10 decimal. This supports all named effect zeros while unmodified, but also makes HP zero: later real template/player initialization must establish the live resources. It cannot authorize positive HP by itself.
2. Root+a50 ring constructor4c0d8c writes links at+a50/+a58 to+a50. Root+a78,+a90 vector constructors4fb7c2 write three null pointers; root+aa8 pair vector619386 writes three null pointers. Fresh attribute reset preserves/reset-clears these same headers. Exact held-object representation exists in GS/AttributeConstruction and AttributeFreshReset, and NPC plan records the source writes.
3. root138c=0 at5a9bd9; d2=0 at5a9a44; flags1448=0 at5a9a15; f24=0 at58b0ab.18d4=2 at5a9dff,18b4=0 at5a9dae.
4. Root14d0 is NOT in the constructor zero plan. Actual producer5ad58e..5ad59c copies template DWORD+f0 into root14d0 after reset5a9844. Any known value is supported here because nonzero follows flags1448&4000 clear, then f24=0, and rejoins5b0bb0. An unknown14d0 remains an unavailable read, not0.
5.5e0904 child1240 calls reset5e2022, zeroing child+78..83 at5e2076. These are root12b8,12bc,12c0. No uninitialized child+a8 owner read occurs on this zero-target scan.
6. Player child5fd0 constructor517060->517080 writes+38=0 at5170f3 and+40=0 at5170fe: player6008 and6010. They remain subject to later player initialization/mutation.
7. Global R default is an actual startup store:4b000c inside4affe1 writes18 decimal to global+12ef08. No configuration key is needed for that initial store. Runtime setter4b137a takes a signed numeric argument, compares against current, clamps negative input to0, stores at4b13b1, writes current global frame to global+20, calls f6297a/f6295a on global+12a9b8, and returns current R. It has no upper bound and permits0. Direct callers found: shell wrapper673eb4 and numeric script bindinge6c6ab. No INI key is established by this evidence. Track this state; do not silently pin18.

## Exact source-order profile flow

### Every maintenance invocation,5afb1a..5b0445

1. Read frame; if frame&7==0, call60cfde(A) at5afb52. Compose EFFECT_MAINTENANCE_CONTRACT.md: all three persistent collections empty, local helper construction/cleanup executes, no persistent write. Otherwise skip only that call.
2. Read signed16 root138c. Zero skips skill lookup/virtual call block5afb6e..5afc8a.
3.5d7f3c(root+a50) compares first link with header itself, returning true. Skip5afcaa..5aff68.
4. Read A[f]; if<=1, call5d7ccc(root+a78). This helper reads end then begin through4f5d14/4f5d46, copies local iterators4f9650, compares via5d849f/4f966c. Equality true skips removal; no allocation, persistent store or element read. A[f]>1 skips even the emptiness getter. Repeat same logic A[11]/root+a90 at5b00bf.
5.5d8074(root+aa8) returns signed64(end-begin)>>3. Constructor-null pointers yield0, converted/stored local32 count. Loop5b0240..5b03a3 has zero iterations.
6. Always resolve P=5ffb94(root) at5b03cb: own player-flag read; if nonplayer returnnull, otherwise read13c, global player pool and bounds-checked4d4f3c lookup. If P nonnull, read rootd2; known0 skips944312. Null P skips d2 read.
7. Read global frame through4d4a8a, compute signed frame%9. Nonzero jumps5b1df5, not return.

### Every9th frame,5b044b..5b1df5

8. HP increment: source selects A[1]>200000 decimal at5b0479. Large-max branch computes low32((A[1]/10000)*A[8d])+A[b]; other branch computes trunc(low32(A[1]*A[8d])/10000)+A[b]. If A[8d]>0 and result==0, use1. In this profile coefficients are0, so result0; still call60abe0(A,2,0,1) at5b05c5.
9. Compute trunc(low32(A[e]*A[8e])/10000)+A[c], minimum1 only when rate>0 and result0; call60abe0(A,f,0,1) at5b06a1. Repeat max A[10],rate8f,base d and slot11 at5b077d. Real zero-delta writes remain.
10. Read14d0. Zero jumps5b0bb0. Nonzero calls flags1448 getter(mask4000), clear skips template regen934fee branch; read f24==0 skips both special state1 and2 branches and joins5b0bb0. No f5c reads/writes here.
11. At5b0bb0 read frame%18. If due, read A[a8] and arithmetic-shift6;0!=2 skips movement admission. Always read A[a8]&20, clear skips root+e98 effect-map traversal.
12. Read frame%180. If nonzero jump5b1bb5. If zero, execute180 section below, then rejoin5b1bb5.
13. Clamp resources in order2 against1, f against e,11 against10, calling assignment60abe0 only if signed current>max. Then read2,f,11 in that order and assign1 if negative. Profile already in range; no clamp writer on nine-frame path (zero-delta writers still happened).

### Nested every180th frame,5b0fe1..5b1bb5

14. Call5e1db8(root+1240). Three iterations i0..2 read child+78+4*i; each0 takes5e1f15 with local removal flag0, so no owner/pool/global reads and no persistent writes.
15. Read player flag. If player, resolve5ffb94 again; call5188ba(P+5fd0) reading P+6008, then5d6df6 readingP+6010; both getters always run before signed6008>0 test.0 skips5188e2. Nonplayer skips all these player reads.
16. Read A[c6]==0, then A[62], call60abe0(A,2,0,1) at5b1125. Re-readc6; then readA[64]==0, pruning second HP addition. Always readA[63] and call60abe0(A,f,0,1) at5b1288. Readc7==0, read65==0, prune percentage addition. If P nonnull readA[f] and, only ifpositive, A[e8]==0, skipping item creation.
17. Always call5cdd8a(root,1,50 decimal), then(root,2,50). The first readsA[3];0<=50 executes assignment60abe0(A,3,0,0), then re-reads3 and compares signed division-by12000 bucket before/after; equal0 skips60731c. Second analogously assignsA[4]=0 and compares bucket; no recomputation callback. These are mandatory stores even when unchanged.
18. Read18d4. If==0 read flags1448 and store flags1448&~80000 at5b14ff. Then re-read18d4 and write low32(old-1) at5b151c UNCONDITIONALLY. With original initial2:180→1,360→0,540 clears bit and→-1,720→-2, continuing native32 wrap. No clamp and no permanent zero assumption.
19. ReadA[bd]==0, store WORD18b4=0 at5b15b8, even unchanged.
20. Read frame andR, multiply low32(600*R), signed division/remainder at5b15e3. This precedes P-null test: nonplayer also needs safe nonzero divisor. If remainder nonzero skip to5b1bb5. If remainderzero and P nonnull, readA[ed],A[f0],A[f1],A[f2] in order; each0 prunes independent item repair branches. No item-pool lookup or send occurs.

### Independent18 cadence,5b1df5..5b3f31

21. ReadA[3d]; compute T=trunc(low32(18*(100-A[3d]))/100). Profile0 makesT18. If T==0 OR signed frame%T==0 enter; otherwise jump5b3f31.
22. ReadA[1da]==0 skips player special-cost branch. Initialize all local aggregates. ReadA[5] into HP-loss aggregate, read10a==0 skips percentage component; readA[6]. Reada8&20 clear skips158. Read162==0 skips donor163/index/source-ID branch. Read18d==0 skips position-dependent loss and writesrootc20/c24/c28.
23. If T==0 OR signed frame%(low32(3*T))==0, readA[159] andA[2], clamp this local drain toHP-1 if needed and nonnegative; profile drain0. This54-frame read must not be omitted merely because it causes no persistent write.
24. ReadA[7],A[8],A[e],A[10b]; calculate MP-loss aggregate; read112==0 skips donor transfer. ReadA[9],A[a] into third-resource-loss aggregate. All aggregates0.
25. HP aggregate<=0 jumps5b3ad2, bypassing entire combat/damage/share/network branch. ReadA[89]==0 skips60877c androot14c8 update. MP aggregate<=0 skips drain; third aggregate<=0 skips drain. Read15b==0 skips15c/random/effect creation. Join5b3f31.

### Independent36/108 cadence and final gates,5b3f31..5b4482

26. Read signed frame%36. If due read flags1448 via4d48e2(mask8). Profileclear: re-read frame%108, and if due call60abe0(A,11,1,1) at5b400c. This is real regeneration even with all other effect attrs0. If flag8 were genuinely set, source adds1 each36th instead, but that state is outside this profile.
27. Still inside36th branch: compareA[11] withA[10]. If greater call60abe0(A,11,A[10],0) at5b4087. ELSE readA[11] and ifnegative assign1. The else matters: source does not execute negative test after upper cap.
28. Always readA[40], signed0 skips item-maintenance division/lookup. Always readA[41], signed0 likewise. Return5b4482.

## Scalar writer closure

60abe0(A,index,value,mode) always performs source scalar write first. mode0 assigns. mode!=0 computes low32 old+value; if old>0 && value>0 && result<=0 it clamps INT_MAX; if old<0 && value<0 && result>=0 it clamps INT_MIN; otherwise stores wrapped result. On either overflowing same-sign branch the source first stores the wrapped sum and then stores the saturation correction; retain those writes in source order. This is not a generic host checked addition.

For indexes3,4,f,11 the post-store comparisons (c1,c2,2,15f,2a,30,1d2,1d0) all fail and return, with no other reads/calls. For index2 and nonnegative value (all admitted calls here), negative-value special state/event/script branches are skipped. Read A[188], thenA[189] if first0: both0 skip609b7e. ReadA[117] andA[118];0 skips resurrection branches. It then returns at60b245. Thus delta0 HP still writesHP and reads these four gates. Negative HP deltas are outside this closure.

## Mandatory calls and remaining acceptance evidence

All reached calls on the profile are closed:60cfde(all-three-empty),4d483a getter,4d4a8a frame getter,5d7f3c ring-empty,5d7ccc iterator equality chain,5d8074 pair-count,5ffb94/4b9eee/4d4f3c owner lookup,4d48e2 flags getter,60abe0 scalar subset,5e1db8 three-empty-target scan,5188ba/5d6df6 pure player getters,5cdd8a zero-bucket subset.

What this does NOT prove: a selected real template leaves the named effect cells0 after initialization, or gives known14d0; that an actual player registration resolves correctly; that a runtime global setter has not changedR; or that the owner/source tick observes the same mutable state as movement. Minimum current-state read set is exactly the profile plus source-ordered reached getters above. Obtain template+f0 and applied attribute effects, currentR with startup/setter provenance, actual player identity/link and current collection headers. Do not send production heartbeat through this contract unless these observations exist.

Off-profile blocking callees are explicit in asm/maintenance.asm: skill6c0140/virtual+18/6a9746; nonempty ring/vector removals60b7a2/60b5cc; pair periodic damage60abe0 negative plus64844a; d2=15 callback944312; flags4000 regen934fee; f24 state transitions5e2022; a8 movement/effect admission5aca52/69fffc/710b82; positive player6008 mutator5188e2; decay bucket crossing60731c; item routines76997c/4f3e80/64e132 and related calls; positive damage aggregates enter5b2b72..5b3ad2;891refresh60877c;15b random effects710f22/70f3a4. These are not no-ops merely because a managed application lacks those systems.

## Verification

EVIDENCE.json contains22 complete byte-verified ranges. The extractor checks fixed ELF SHA256 and every objdump raw-byte segment against PT_LOAD bytes. Original source was never run or emulated. No behavioral test was run. Required managed tests include frames8,9,18,36,54,108,180,360,540,10800; zero-delta stores and order; HP post-writer gate reads; saturated11 add then cap; source18d4 wrapping; stable vs modifiedR and D=0 rejection; knownnonzero14d0 withflags4000clear/f24zero; player getters both run even6008zero; every one of three60cfde containers checked; unknown observations rejected rather than zero-filled.

## Postconditions for outer-tail composition

Within this profile maintenance does not change root1920, kind,17b0, flags138, A[c1], owner link or player flags/state. It may only clear flags1448 bit80000; masks1000/400000 remain clear. The closed slot2 subset does not invoke an event or script callback. The player6008 zero branch invokes no player mutator. Consequently the outer-tail c1-bit8/player8721c-bit2 invariant, if established beforehand, survives this maintenance. All these claims depend on executing this full profile rather than silently admitting an off-profile call.
