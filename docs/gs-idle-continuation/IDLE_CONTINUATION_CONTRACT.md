# Action0 finite idle continuation contract

2026-10-14. Static-only recovery. No original GS execution/emulation, native calls, SDK, production implementation, repository changes, or publication. This closes a finite callback contract, not the full positive-index heartbeat.

## Result

Action0 at 0x5bc85e can continue indefinitely within a small explicitly known source domain. Counter +0x18c4 advances through 180 to181; the next callback performs HP restoration, MP restoration, two attribute-decay calls, then resets the counter to0. With no intervening stop, regeneration repeats every182 callback invocations from counter0. This is callback-count cadence, not a new wall-clock timer or global-frame modulus.

The existing PassiveRegeneration1228 consumer is NOT this operation. Its shared-ELF provenance matches, but its consumer is the separate heartbeat point/percent restoration at 0x5b1176 using slots0x62/0x64. Idle uses slots0x5e/0x5f. Reuse only the verified saturating-add primitive and known-input/owner design where appropriate; do not call ConsumeAcceptedSharedFrame instead of the action0 callback, and do not grant/refresh skill1228 to make idle work.

Finite permanent closure is possible with known A[3],A[4] in0..11999: each decay reduces a slot by50 down to0, never changes its signed /12000 quotient, and therefore never enters broad derived-attribute recalculation. Explicit known0 is supported; absent data must not become zero.

## Provenance

ELF: /tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf
SHA256: ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf

EVIDENCE.json stores complete exact hex, virtual start/end-exclusive, PT_LOAD file offset and SHA256 for six ranges (3139 bytes). asm/ contains objdump PCs and bytes with misleading nearest unrelated export names removed. VALIDATION.json records checks actually performed: ELF hash, static extraction/disassembly, and eight source-file hashes. No implementation tests ran.

Compared actual source files under /tmp/jianxia-godot-mobile-integration-20261014/server/GS/PassiveRegeneration1228 and PassiveAdmission1228. Exact paths, SHA256 and Git object-form hashes are in EVIDENCE.json; hashing is not a Git/repository query. Recovered_RegenerationMath.SourceElfSha256 exactly matches the ELF above. Source manifest identity is inherited from the preceding walk report (27cd15ba1adeef5496294d77d6510d0cea66aae7), not independently refreshed or claimed current main.

## Exact callback order and read/write dependencies

A[i] means signed int32 at root+0x1c0+4*i. Attribute getter 0x4d483a simply loads this word. hp=A[2], maxHp=A[1]; mp=A[0xf], maxMp=A[0xe]. These are shared source attributes, not a second HP/MP copy beside persistence.

1. 5bc86f reads signed counter18c4. Compare180 at5bc875, signed jle at5bc87a. If <=180, only increment by1 at5bcb03..5bcb10 and return. In particular180→181 does not heal. Negative counters also increment in source; a nonnegative counter restriction is NEW finite admission, not native rejection.
2. For counter>180, read signed int16 root+14cc (5bc884..5bc89c). Local q is that value if >50, otherwise0; clamp q to0..100 at5bc8a7..5bc8bc. Hence signed value50 givesq0,51 givesq51,100 or101 givesq100. Do not use the walking threshold100 here.
3. Read A[c6] at5bc8d5. If nonzero, skip the entire HP restoration AND its HP max-clamp; continue to MP. This is a gate, not a zero delta with an unconditional clamp.
4. With A[c6]==0, read A[5e] at5bc8f9. Compute d=truncTowardZero(wrapInt32(A[5e]*(100-q))/100). The multiply is low32 at5bc908; signed divide-by100 magic is5bc90b..5bc920. If d==0 ONLY, replace with1 at5bc925..5bc92b. Negative values are not raised to1. Call writer60abe0(A,2,d,mode1) at5bc94f.
5. Re-read HP then maxHp at5bc966/5bc97f. If hp>maxHp signed, re-read maxHp at5bc99f and call60abe0(A,2,maxHp,mode0) at5bc9be. Otherwise no clamp write. The add and subsequent clamp are two ordered operations, not one fused min().
6. Read A[c7] at5bc9d5. If nonzero, skip MP restoration AND its MP max-clamp. If zero, read A[5f] at5bc9f9 and use the same q and arithmetic, replacing only zero d with1. Call60abe0(A,0xf,d,mode1) at5bca4f. Re-read mp/maxMp at5bca66/5bca7f, and if mp>maxMp re-read maxMp and set mp via mode0 at5bcabe.
7. Always call5cdd8a(root,1,50) at5bcad4, then5cdd8a(root,2,50) at5bcaea, even if both restore gates blocked healing.
8. Only after both calls complete, write counter18c4=0 at5bcaf3 and return. There is no increment on this same callback after resetting.

This callback does not inspect FIFO, command targets, source/global frame, elapsed time, map, mount flag, player relation, passive1228 ownership, or dead flag. Its invocation/admission context belongs to the existing accepted-frame command/action owner. Do not add absent native gates to this callback or use its local simplicity to skip unresolved heartbeat predecessors/tail.

## Writer60abe0: what can safely be reused

0x60abe0..0x60acf7 implements signed32 saturating addition for mode1 and direct assignment for mode0. Recovered_RegenerationMath.SourceSaturatingAdd matches this arithmetic. However the writer has post-write side effects; the primitive alone is not the complete HP setter.

For slots3,4,0xf: after the store, the special-index tests at60acf7,60ad69,60addb,60b00e and60b21b..60b237 all fail; return60b245. Thus these calls have no additional writer-side effects in this exact binary. They still must preserve their real shared attribute writes.

For slot2:
- Negative requested argument can enter additional status/observer/damage paths at60ade5,60aef2,60af2d. It is not enough that resulting HP is positive. First finite domain rejects negative requested HP delta before callback mutation, or returns a documented partial-source boundary if execution already began.
- It reads A[188], then A[189] when188 is0 at60ae35..60ae4f. Either nonzero invokes609b7e at60ae58: unsupported in this finite contract. Require both explicitly known0 whenever an HP writer will execute.
- It reads A[117] at60ae61; positive values matter only when resulting HP<=0. Then it reads A[118] at60aebb; positive values again matter only when resulting HP<=0. These are genuine reads. Under hp>0, maxHp>=1, nonnegative delta, and A188=A189=0, HP remains positive and neither effect triggers, regardless of known A117/A118 values. Do not unnecessarily require them0, but supply known values if preserving source read trace.
- Mode0 clamp passes maxHp as its requested argument. Requiring maxHp>=1 keeps that argument nonnegative and resulting HP positive.

The existing HpInputs/Consume envelope cannot represent idle MP, q14cc, A5e/A5f, A3/A4 or this counter; its global-frame%9/%180 and A62/A64 writes are observably different. Existing New_HpHostBoundary only supports HP writes and does not own all this state. A new source-named finite action0 adapter must use the same authoritative actor lock, current source attributes and persistence machinery; it cannot be an independent passive ticker.

## Helper5cdd8a and the finite no-recompute domain

For argument1, read old A[3] at5cddb9. If old>50, call writer(A,3,-50,1) at5cdde7; otherwise call writer(A,3,0,0) at5cde0a. Afterward compare trunc(old/12000) against trunc(re-read A[3]/12000) at5cde0f..5cde59. The signed division magic is multiplier0x057619f1 with high-half arithmetic shift8, i.e. division12000, not10000. Unequal calls60731c at5cde71.

Argument2 follows the same algorithm for A[4], read5cde8d, writes5cdebb or5cdede, quotient comparison5cdee3..5cdf2d, recalculation call5cdf41. The source helper actually takes this second branch for any argument other than1; this callback supplies exactly2.

60731c is a broad recalculation boundary, not a notification that can be dropped. Its pinned body calls60737e,60877c,609b7e,609580,60a6d8,60a824,60a6fe in that order. These can change derived HP/MP/movement attributes; this report does not close their bodies.

Smallest indefinitely closed domain: A3,A4 known integers0..11999. Decay is max(old-50,0); both before/after quotients stay0 for every future idle callback, assuming other writers remain within the admitted domain. This permits nonzero values and preserves actual decay; it is not a fabricated no-op. More general single-invocation support can allow any known value whose source before/after quotients match, but e.g.12050→12000 is safe only this time and12000→11950 enters recalculation next cycle. Do not advertise that broader one-shot domain as indefinitely closed.

## Recommended finite input contract and explicit unsupported cases

Required shared state: selected source action0/callback tag5bc85e, current signed counter18c4, signed16 field14cc, known A[c6],A[c7], A3,A4, and gated restoration inputs. For HP-enabled branch require HP>0,maxHp>=1, known A5e, computed d>=0 after zero→1 rule, known A188=A189=0 and known A117/A118. For MP-enabled branch require known MP,maxMp,A5f; a first implementation may choose MP>=0,maxMp>=0 and computed d>=0 as a declared NEW finite domain. WriterAf has no hidden special side effects even for negative values; broader exact arithmetic support can be added without pretending the HP negative-delta paths are solved.

For a minimally restrictive finite adapter, don't demand missing HP-specific inputs when A[c6]!=0 or MP-specific inputs when A[c7]!=0. q14cc and decay inputs still must be known on every regeneration visit. Before counter>180, the native callback reads no restoration/decay fields at all; prevalidating future closure at host admission is a NEW policy.

Unsupported must identify exact field/PC: unknown source attributes; A188/189 requiring609b7e; negative requested HP delta and its side effects; HP nonpositive/resurrection writer paths; quotient-changing A3/A4 requiring60731c; invalid actor/frame ownership or unresolved callback invocation context. Existing walking and heartbeat exclusions remain separate.

Choose either NEW whole-callback preflight with no mutation on unsupported, or source-ordered partial execution with explicit committed prefix. Do not heal HP, encounter unsupported MP/decay, then roll back or replay HP on next frame. Reset18c4 only after both decays; don't reset it at unsupported entry. Serialize writes and counter changes under the same actor owner as dispatch/action and stored HP/MP. Source does not itself guarantee mobile packet emission or durable save; those are declared host integration responsibilities.

## Tests to implement (not executed here)

- Counter179→180,180→181 do not heal;181 runs full sequence then0; next callback1. Starting0 reaches first regeneration on invocation182, second364. An explicit command1 first resets0 and the same-frame callback leaves1.
- Empty command queue does not prevent the selected action0 callback. Exactly one callback per owned accepted visit; rejected shared frame has no writes. A callback that stops action1 must not also invoke action0 recursively.
- Signed14cc values-1,0,50 produceq0;51 gives51;99 gives99;100,101,32767 give100. A5e/A5f=0 still givesdelta1 if enabled. q100 still givesdelta1, even with positive nominal restoration. This prevents an invented zero-heal optimization.
- Arithmetic wrap occurs before division, divide truncates toward0, and only zero becomes1. Negative computed HP delta must hit explicit unsupported rather than silently clamp it to1. Saturation at int.MaxValue then real max-clamp order must match.
- c6 blocked and existing HP above max: no HP writer/clamp. c7 independent. Both blocked: A3/A4 still decay and counter resets.
- Enabled HP above max: add first, then set-max; record both writes even when final value was predictable. HP/MP gates and reads observe the same authoritative attribute owner; no parallel persistence copies.
- A188 or189 nonzero is unsupported before any writes under preflight policy. Positive A117/118 with HP remaining positive must be supported if known; these do not unconditionally invoke effects.
- A3/A4 values0,49,50,51,11999 yield0,0,0,1,11949. Write3 precedes write4, reset comes last. 12000→11950 demands60731c;12050→12000 does not this cycle but must not gain permanent admission. Negative values outside the chosen domain are explicit unsupported.
- Force a failure after HP, after MP, after A3: a partial-execution policy preserves exact prefix, does not reset counter early, and must not blindly retry the entire callback. Whole-callback preflight is a separately identified policy.
- Verify existing heartbeat1228 and idle effects can coexist in one authoritative frame without substituting or deduplicating one for the other. This requires separately recovered heartbeat ordering; this contract does not supply full-heartbeat completion evidence.

## Integration status

This work removes the uncertainty about how an ordinary finite idle callback can get past181. It supplies exact source bytes and a stable restricted domain, not a runtime implementation or evidence that host source attributes already exist. The host still needs a real producer/current-state binding for these attributes and writes. Do not block independent pure movement/query checkpoints, and do not call a live network candidate indefinitely playable until its chosen idle adapter is implemented and tested against these requirements.
