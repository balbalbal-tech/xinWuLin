# Pre-checker scalar and task-counter leaves

Bounded static study of `0x4e22ae`, `0x4ba3c7` and `0x9e6a6a`, plus their immediate Player callsites and existing task getter. No GS execution, SDK, implementation, Git write or Host change. The task-state study remains unchanged. ELF SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

## Result

These leaves can be recovered without expanding chat, task or database systems. Reuse the already-published task getter/setter and synchronous shared memory interface, but supply the real manager/global/Player storage. The principal precision issue is **three distinct manager-key reads**: the key used to read a task and the key used to write a task are not necessarily the same observation.

Main reuse was freshly fixed at `48b0558e107ff5dc37b63e76cad5bd821e56f7ce`. Main now contains `PlayerTaskSetter`; its source blob is pinned below. Six narrow ASM ranges contain 338 contiguous instruction bytes. Evidence and exact source snapshots are in `PINS.json`, `ASM_RANGES.json` and `MAIN_REUSE.json`.

## 1. Scalar update 0x4e22ae

Input is Player P in RDI. The complete 50-byte function has no calls, guards, division, sign tests or conditional stores.

1. `0x4e22b6`: read QWORD GOT slot `0x1e8e4c8`, giving global object G.
2. `0x4e22bd`: read DWORD `[G+0x24]` once.
3. `0x4e22c6`: read DWORD `[P+0x300]` once.
4. `0x4e22ce`: 32-bit subtraction, preserving only the low32 bits.
5. `0x4e22d8`: write those bits as DWORD `[P+0x8717c]`.

The exact expression is `low32(Read32(G+0x24) - Read32(P+0x300))`. A signed or unsigned host representation is acceptable only if it preserves those bits with explicit wrapping arithmetic. Do not clamp negative interpretations, saturate, use checked subtraction, divide by a frame rate, or sample a host clock. This narrow source does not prove the units or epoch of global+0x24. It is distinct from global+0x1c, which other components use as the frame field, and from the saved Region time argument.

G is resolved once here, not reread after the scalar reads. P is the original function argument. No task owner lookup is involved. A failed mandatory read prevents the store; no fallback zero is source behavior. The source leaves RAX containing P on return, but the inspected caller ignores the return register; no scalar-status contract should be invented from it.

### Placement

In WorkB, `0x4dc368..0x4dc38f` conditionally calls `0x4e6c82` when `[P+0x6830]==1` and signed16 savedNPC+0xd6>54. Both normal paths then converge at `0x4dc394`, passing P to `0x4e22ae` at `0x4dc39b`. It is unconditional once that program point is reached and occurs before the later global-frame modulo10800 test. Do not move it before the conditional callback, cache its fields before that callback, or execute it once per network timer.

## 2. Manager getter 0x4ba3c7

The complete 13-byte body reads QWORD GOT slot `0x1e8bc38` at `0x4ba3cb` and returns it. It has no lazy initialization, allocation, guard, null check or further dereference.

`readelf` independently identifies that GOT relocation as `R_X86_64_GLOB_DAT` for `_ZN9KChatCtrl7ms_instE`, value `0x33af7e0`, an 8-byte static object in this ELF. The getter returns the address of this object. It does not load a separate instance pointer from `[0x33af7e0]`; that location's first DWORD is precisely what `0x9e6a6a` subsequently reads as a key.

The global GOT slot `0x1e8e4c8` likewise resolves to `g_GlobalVariable` at `0x1f67ea0`. These fixed-ELF symbol addresses establish identity/provenance, not permission to fabricate managed memory or pin a runtime value to zero. This study deliberately does not inspect the manager's constructor/configuration or infer the current key from static BSS placement. Its live memory contents remain a mandatory provider.

## 3. Task-counter wrapper 0x9e6a6a

Inputs: manager C in RDI, Player P in RSI. Both are saved in locals. The complete body is 114 bytes.

1. `0x9e6a7f` reads signed32 `C+0` as first key observation K1. Test is equality to0, not positivity. If K1==0, return with no second key read, task read or task write.
2. `0x9e6a89` freshly reads `C+0` as K2. Form task member M by adding `0x68f8` to the saved argument P at `0x9e6a8f`. Call `0x7e61e2(M,K2)` at `0x9e6a9b`.
3. Capture the getter's signed32 return V at `0x9e6aa0`. If V==0, return with no third key read and no setter call. Negative nonzero V is eligible.
4. `0x9e6aac` forms low32(V+1). It is wrapping32 arithmetic: -1 becomes0; INT_MAX becomes INT_MIN; neither case is skipped.
5. `0x9e6ab3` freshly reads `C+0` as K3. Re-form M from the same saved input P at `0x9e6ab9`. Do not resolve P from the task owner, a pool, current selection, or a newly sampled visit.
6. Set R8D=0 and ECX=0, then at `0x9e6ad0` call `0x7e6212(M,K3,low32(V+1),needSync=0,accessCode=0)`.
7. Normal return follows directly. The enclosing Player callsite does not inspect the returned EAX. Do not make setter return0 abort the surrounding visit, translate it into a new unavailable state, or retry the wrapper automatically. An exception remains an exception with the setter's committed prefix intact.

K1, K2 and K3 may differ. K1 only controls the first guard; it does not supply either task call's key. K2 determines the captured old task V; K3 determines the destination task. K3 may be0 even though K1 was nonzero. The source neither repeats the nonzero guard for K2/K3 nor proves their stability. A wrapper that caches one manager key is observably different when the live provider changes between reads.

### Exact task-helper boundaries to reuse

`0x7e61e2` returns0 for signed key<0 or>65535 before reading any task slot. Key0 is valid. Therefore invalid K2 produces the wrapper's ordinary V==0 return without a third key read; it does not require a special manager-level bounds check. If K1 was negative but K2 becomes valid, the valid getter path is still reached.

The published setter also rejects invalid signed K3 before task/config reads. Valid K3 uses the setter's own current old value, independently of the V captured from K2. A valid protected destination with config access not0 reaches the real mismatch diagnostics and returns0 without storing. Preserve this behavior rather than replacing access0 with the destination's configured code.

needSync=0 skips the setter's change event and native send, but it does not skip its raw store or eligible mission callbacks. Per the existing read-order precision correction, it also does not skip the later reached owner/null/link eligibility loads: needSync is checked after those source loads. Reuse the complete published setter so these details remain intact. Missing mission/config/diagnostic providers still block any path that reaches them.

### Placement

In WorkA, `0x4dc2f7` first processes the local queue through `0x4e72c0(P)`. On normal return, `0x4dc2fc` calls the manager getter; `0x4dc30b` calls the wrapper with its returned address and the saved Player. Only afterward does `0x4dc314` read P+0x144 for later callbacks. There is no per-visit manager pointer snapshot before the queue call, no outer skip for manager-key0, and no task-result check in the caller. These two calls are unconditional at their reached program points, not proof that the wrapper always writes.

## 4. Direct reuse at fixed main

`MAIN_REUSE.json` contains exact local snapshots and independently matched Git blob hashes:

- `PlayerTaskSetter/Recovered_PlayerTaskSetter.cs`, blob `2406f5d8135f907579b040f6e5531e539f0797e3`: directly reuse public `GetSaveVal7e61e2` and `SetSaveVal7e6212`. It already carries invalid-key checks, shared raw memory, access validation, mission dispatch, original read order and exception/committed-prefix behavior. Do not copy/reimplement a weaker task dictionary or modify the frozen setter for these leaves.
- `PlayerPreCheckerCallbacks/Recovered_PlayerPreCheckerCallbacks.cs`, blob `3a13f1dd099177cb3854aff169ef72621b8ce368`: directly reuse `IExternal_PlayerCallbackMemory` (`Read32`, `Read64`, `Write32`) and `GlobalVariableGot=0x1e8e4c8`. This is the same memory type used by the setter. It defines an interface, not a real global/manager/Player state provider. Its private frame helper reads global+0x1c, so it is not a substitute for global+0x24.
- `PlayerLifetime/New_PlayerLifetime.cs`, blob `897d24477259a80bc37d5b2b478b6cc47285723a`: `New_PlayerVisitContext.Player` carries the correct saved P into segment providers. Existing WorkA/WorkB remain mandatory segment boundaries; adding these leaves alone does not complete either whole segment. Existing ReadGlobalFrame/target-frame-rate and counter logic concern other fields and are not equivalent implementations of `0x4e22ae`.
- `ClockReference/Recovered_LegacyClockReference.cs`, blob `cf452b80bd0554cc0d40fc93ba09c97a90ba08b6`: arithmetic reference over explicitly supplied clock samples, not live storage and not a producer for global+0x24. Do not reuse its timeval/elapsed conversion to invent units for this scalar subtraction.

The inspected four files contain no implementation of the three newly studied leaves. Fixed-main named GS inventory has 122 modules; this bounded comparison is not a repository-wide absence proof. No manager configuration/chat lifecycle or full task/DB system was followed.

## 5. Minimal implementation and test boundary

A small new leaf component can accept the shared mandatory memory interface plus the existing task component, expose the exact getter/wrapper/scalar operations, and let a future complete segment invoke them in source order. The implementation needs no new task registry, host clock, boolean readiness token or loop scheduler. Managed checked opaque-address arithmetic and unsupported/null identity refusal may be documented NEW safety domains; do not convert unknown addresses into observed zero/null or add null-skipping source behavior.

Static-derived test cases (not executed in this study):

- Scalar trace: one GOT read, global+0x24 read, P+0x300 read, P+0x8717c write, in that order; mutation after a read does not cause an extra sample.
- Scalar arithmetic: equal operands→0;0−1→0xffffffff;0x80000000−1→0x7fffffff; no checked overflow/clamp.
- Manager getter returns the GOT value without dereferencing the manager. No singleton constructor is invoked.
- K1=0: only first manager read. K1 nonzero/K2 invalid: two key reads and invalid getter return, no task-memory/third read. K1 nonzero/K2=0: actual task0 read.
- V=0: no third read. V=-1: setter requested0 still reached. V=INT_MAX: setter requested INT_MIN.
- Three distinct keys K1/K2/K3: assert K2 supplies getter, K3 supplies setter, V+1 is retained even when destination differs. K3=0 is valid; K3 invalid uses the setter's ordinary rejection.
- Actual setter mismatch preserves diagnostics/no-store; permitted needSync0 path preserves mission side effects and owner/link loads. Setter return0 does not suppress later Player callsite work; callback failure propagates without replay.
- Source call ordering: local queue before manager getter/wrapper; conditional WorkB callback before scalar update; no pre-sampled global/key/task state.

Remaining mandatory evidence/providers: live global+0x24 and P+0x300 state/lifetimes; real static-manager mapping and mutable key; same Player/task backing and explicit owner bind; every reached setter provider; the other calls in WorkA/WorkB. No live qualification or Host enablement is claimed.
