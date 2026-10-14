# Player runtime scalar 0x4e4864 and direct helper closure

Static-only bounded study. No original GS execution, emulator, SDK, implementation, Git write or Host change. Existing sealed studies are unchanged. ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Main comparison is fixed at `66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4`.

## Decision

`0x4e4864` is a 152-byte read-only scalar computation. It does not mutate Player, NPC, global fields, counters, task variables or movement state. Its small resolver/flag helpers can be closed over exact-width live memory; no complete chat/task/DB subsystem is needed. The still-mandatory runtime input is actual Player/global/NPC-pool identity and readable storage, including two global coefficients. Existing movement snapshots and PlayerMomentum construction/configuration are not equivalent providers.

The critical identity distinction: the enclosing visit has an earlier saved NPC, but this function freshly resolves an NPC from P+0x178. These identities must not be merged. The returned zero is a real result only after a source guard takes that branch; missing memory must never produce a fake zero.

## 1. Exact top-level call/read order

Input is Player P in RDI. Initialize only a stack-local result to0 at `0x4e4871`.

1. At `0x4e487f`, call `0x4e3452(P)` to resolve NPC N and save its returned pointer locally. This is a fresh lookup, independent of the visit's saved NPC.
2. If N==0 at `0x4e488d`, return0 with no flag, coefficient or level read.
3. Call `0x4d48e2(N,0x8)` at `0x4e489b`. This reads DWORD `[N+0x1448]`, ANDs the supplied mask, and returns canonical0/1. The mask is0x8, not a bit index8.
4. If the helper returned nonzero, return0 without reading either coefficient or N+0xd6.
5. `0x4e48a9`: read QWORD global GOT `0x1e8e4c8`; `0x4e48b0`: read DWORD `[G1+0x126f54]` as base B. Save it locally.
6. `0x4e48b9`: freshly read the same global GOT again; `0x4e48c0`: read DWORD `[G2+0x126f58]` as scale S. Do not cache the first global identity or read the scale before the base.
7. `0x4e48ca`: read WORD `[N+0xd6]` once, then interpret it as signed16. It uses the locally saved N, not another resolver call.
8. Compute Q=truncTowardZero(signed16/5); return low32(B + low32(Q*S)). Both multiplication and final addition wrap32. There is no range clamp, positivity check or write to any object.

No task owner, NPC owner-index field, Player link, wall clock, elapsed counter or frame value is read within this function. P's relevant field is solely its NPC index through the resolver. No constructor or global coefficient producer is included in this scope, so field values and gameplay units remain explicit inputs rather than defaults.

### Signed16 division identity

The sequence `0x4e48d1..0x4e48eb` uses signed extension, multiply by0x6667, logical shift32, arithmetic shift16, sign correction16 and final signed extension. It is exactly signed16 division by5 toward zero. `ARITHMETIC_AUDIT.json` records a pure integer-expression comparison for all 65,536 signed16 inputs, with zero mismatches. This audit does not execute the original binary or claim gameplay/runtime testing.

Examples: -32768→-6553, -5→-1, -4→0, -1→0, 0→0, 4→0, 5→1, 32767→6553. Treating the source WORD as unsigned, using floor division for negatives, using a positive-level shortcut, or checking arithmetic overflow changes the source result.

## 2. Player→NPC helper 0x4e3452

The complete 84-byte resolver preserves two separate index observations:

- `0x4e3462`: read signed DWORD `[P+0x178]` as I1. If I1<=0, return0. No second index, global or pool read occurs.
- `0x4e3470`: freshly read `[P+0x178]` as I2. There is no second local I2>0 guard.
- `0x4e3476`: read global GOT. `0x4e347d`: read QWORD `[G+0x12a9e8]` as NPC pool C.
- `0x4e3489`: call `0x4bb42e(C,I2)`; return its pointer, including actual null.

Do not cache I1 for the pool call or reject I2==0 locally. If I1 was positive but I2 is now negative, the helper still reads the global/pool pointer before calling the pool getter, which then rejects the negative index. If I2 became0, the raw pool getter may return slot0. No whole-Player owner or selection-based substitution appears here.

### Finite pool getter 0x4bb42e

The complete 61-byte leaf has no calls or writes:

1. If signed index<0, return0 before dereferencing C.
2. Read signed DWORD `[C+8]` as count. If count<=index, return0.
3. Read QWORD `[C]` as table base T.
4. Read and return QWORD `[T+8*index]`.

Index0 is in range when count>0. The getter does not check allocation membership, active state, generation, root/Player identity or object type. It has no pool/table null guards. Managed checked-address or invalid-identity refusal can be an explicit NEW safety domain, but missing state cannot be converted to an observed null result and a different membership policy cannot be called equivalent recovery.

This closes the lookup algorithm, not its initialization or live storage. A provider must back the correct global NPC pool pointer, count, pointer table and object addresses. Generic local index metadata is insufficient.

## 3. Immediate use in the Player visit

The pinned callsite `0x4dc3a0..0x4dc46b` explains this scalar's effect without expanding other business work:

- A signed global-frame modulo10800 condition gates this caller branch. This is a source visit condition, not permission for a new timed callback or a claimed wall-clock duration.
- At `0x4dc3de`, read signed16 `savedNPC+0xd6`, where savedNPC is the visit's earlier `0x4dc274` result. Pass that value with `G+0x28` to sibling leaf `0x4cddf6` at `0x4dc3f3` to obtain upper bound U.
- `0x4cddf6` reads DWORD `[this+0x126f3c]` then `[this+0x126f40]`, returning low32(first + low32(second*argument)). With this=G+0x28, these are absolute global offsets0x126f64/0x126f68. This bound uses the saved NPC value, which need not equal the new NPC used below.
- Call `0x4e4864(P)` at `0x4dc402` to get R.
- Read DWORD `[P+0x92a98]` after that call. Form C=low32(low32(field+1)*100); form W=low32(R*C); interpret W signed32 and divide by100 toward zero using the emitted multiply/shift sequence. The intermediate wraps are observable; do not algebraically cancel the factor100.
- Read DWORD `[P+0x92a90]`; add that signed quotient with wrap32 and store at `0x4dc449`.
- Freshly reread `[P+0x92a90]` at `0x4dc453`; signed-compare with captured U. If greater, store U at `0x4dc465`. There is no lower clamp in this range.

Thus the caller updates/caps P+0x92a90; the leaf itself does not. No HP, resource name, reward, movement effect or calendar units are established by these instructions. Even R==0 does not authorize skipping this caller branch: its field reads, same-value accumulator store, fresh reread and possible upper clamp still occur. The enclosing Player prefix remains only partly recovered.

## 4. Main-module reuse and limits

`MAIN_REUSE.json` preserves eight exact source blobs at the fixed main commit, each verified against Git's complete blob SHA1.

- `InplaceAttributeCallers/IRecovered_CheckerRawMemory.cs`, blob `0d5aa14e36b624168840527f36fc95db96b723e1`: reusable synchronous exact-width read interface with Read8/16/32/64. It can express all reads in the scalar/resolver closure when supplied one valid live opaque-address provider. Its existing provider contract forbids mutation, retention, reentry and asynchronous reads. Availability and identity are external. No new widened Read32-and-mask operation should silently replace the WORD read.
- `PlayerPreCheckerCallbacks/Recovered_PlayerPreCheckerCallbacks.cs`, blob `3a13f1dd099177cb3854aff169ef72621b8ce368`: already has exact private `ResolvePlayerNpc4e3452` sequencing and an explicit `ResolveNpc4bb42e(pool,index)` boundary. Its shared memory interface supports Read32/64 but not Read16. The resolver is private, so a new external component cannot directly call it without a deliberate reviewed API change; a local source-shaped wrapper or already-authorized resolver boundary can preserve semantics without modifying the frozen component.
- `ActorPool/Recovered_SegmentedActorIndexPool.cs`, blob `1ff061460715797309b93e2e5ee94a9ea8798f17`: local index allocation/permutation/materialization observations with NEW pool/generation guards; it explicitly returns no native object pointer and has no live runtime integration. It is not `0x4bb42e` and cannot replace the raw pointer lookup. `Recovered_ActorIdentity.cs`, blob `02402a907742fe210aaece8055f419a7eda86612`, handles separate identity-counter/equality arithmetic only.
- `WalkDispatch/WalkState.cs`, blob `7ba87d10be5607c6aa95b680e5e8a86823565e00`, carries Known<int> Flags1448 in a movement state. `WalkDispatcher.cs`, blob `c87f83d747e1f35fd58a8104ef2f5e354235a347`, references `0x4d48e2` inside its private mode-changing flow, with different masks/profile and writes. Invoking that flow is not a read-only mask0x8 helper. A future shared identity bridge may expose the actual same NPC field, but a separately selected/snapshotted root is not proof of this resolver's N.
- `HeartbeatMaintenance/FiniteMaintenance.cs`, blob `a3299e61f28b0beb8115f64f208fd7a365090508`, captures supplied root flags in a finite profile, then produces effects/traces. Its profile only permits movement bit0x1000000 and excludes mask0x8. A profile-admitted zero mask is not evidence that the independently resolved NPC's live mask0x8 is clear. The maintenance flow is not reusable as this scalar call.
- `PlayerMomentum/Recovered_PlayerMomentum.cs`, blob `5ed029988e95a4d2c9e821a59203c4e6ef68c215`, owns its constructor footprint and separately recovered rule/config objects. It implements no `0x4e4864`, no live NPC lookup or coefficients at global+0x126f54/+0x126f58, and no P+0x92a90 caller update. Name similarity is not provider equivalence.

These are bounded inspected-file findings, not a claim of exhaustive repository absence. No existing module was modified or compiled.

## 5. Smallest faithful next component

Recover four local functions over exact-width read memory: pool pointer getter, Player NPC resolver, NPC flags-mask test, and scalar computation. Alternatively preserve the already-defined pool resolver as a mandatory external boundary if that exact live binding is provided. Either choice must preserve index rereads, actual null branches, fresh global loads, retained N, WORD signedness and wrap32 arithmetic. Do not expand into pool construction, chat, tasks or DB.

Caller integration is separate. It must supply the earlier saved NPC for its bound calculation while allowing this function's fresh NPC resolution; satisfy the real frame guard; and preserve accumulator reads/writes. Config coefficients, pool pointer/count/table, NPC fields and all involved lifetimes remain mandatory live state. A safe refusing provider is preferable to default coefficients, default NPC levels or no-op mask checks.

Suggested source-derived tests:

- I1<=0: one Player-index read and no later reads. I1>0/I2<0: two index reads plus global/pool pointer loads, then pool negative-index return. I2==0 with a valid count: slot0 is actually read.
- Pool index==count, negative count, count0, null entry, invalid/unavailable memory, and distinct valid table entries. Assert no generation/membership additions.
- N==0 skips flags/config/level; mask0x8 set skips config/level; unrelated flags leave the formula eligible.
- Successful trace: two coefficient GOT reads, base then scale, then one WORD level from retained N. Do not substitute the visit's saved NPC or cache an earlier root snapshot.
- Full signed16 division domain (mathematical identity verified here), negative levels near division boundaries, INT_MIN/INT_MAX coefficient wrap, no overflow exceptions or clamps.
- Caller tests separately distinguish savedNPC and freshly resolved N, preserve wrap before division100, preserve fresh accumulator reread, and show zero R may still cause upper clamping.

Verification in this study: pinned source extraction and exact main blob hashes; finite integer-expression audit for division5. No C#, original GS, Host, transport, scheduling, gameplay or full-visit runtime tests were run.
