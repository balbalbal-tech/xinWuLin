# Player pre-checker composition plan

Read-only integration design, 2026-10-14. No code changes, SDK invocation, original GS execution, new reverse-engineering pass, or Host wiring. The original static source identity is ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. This plan reconciles already-pinned studies, exact published files and explicitly identified candidate snapshots.

## 1. Decision and bounded next implementation

Implement a small **source-controlled three-segment runner**, behind the existing `INew_PlayerBoundaries.Execute(segment, New_PlayerVisitContext)` interface. Keep `New_PlayerLifetime` and its gates unchanged. The runner should replace only the current opaque Prefix, WorkA and WorkB bodies with their evidenced branches, reads, stores and call order. It can also dispatch the separately existing `Call51ec10At4dc79b` boundary to the published callback component. Special exit, offline exit and OfflineLive prelude remain explicit external boundaries.

The 27 direct calls inside the three segments divide as follows:

- **9 published-component calls:** task getter x3, task setter x5, local queue consumer x1.
- **4 candidate-component calls:** PreCheckerLeaves x3 and RuntimeStateLeaf scalar x1. RuntimeStateLeaf is author-sealed/tested at this plan's cutoff, with independent review/publication still pending.
- **4 tiny source-known calls to implement locally in the runner:** Player flag helper `4d49b8` x3 and arithmetic helper `4cddf6` x1. Neither helper currently has an appropriate public runtime API in the inspected components. RuntimeStateLeaf does NOT include `4cddf6` or its caller's accumulation/clamp.
- **10 mandatory direct calls:** notification builder `64f77a` x2; `64926e` x2; conditional business functions `4e6e18`, `4e6ea8`, `4e6c82`; and the three-call `localtime` / `snprintf` / `atoi` chain. These are calls, not ten permission booleans. Their unimplemented bodies must remain reached synchronous boundaries.

This closes the *outer source control flow*, not all transitive behavior. The already published setter and queue consumer themselves still have mandatory live-state, mission, event, pool, diagnostic and lifecycle providers.

### Precise continuation rule

Within `[4dc0c2,4dc257)`, `[4dc288,4dc353)`, and `[4dc368,4dc640)`, every evidenced direct branch on a normal-return path rejoins the corresponding end. There is no enclosing Player-function return/exit edge inside these three ranges. A callee changing flags, link, queue membership or owner does **not** automatically exit the enclosing function; the next source read/gate decides what happens. A thrown provider failure or an explicit NEW unsupported-domain exception stops execution with its committed prefix. Do not convert it into `ReachedEnd` or a source `Exited` claim.

Recommended shape, as a design rather than added APIs:

- New module path: `server/GS/PlayerPreCheckerSegments/Recovered_PlayerPreCheckerSegments.cs`.
- Three synchronous methods `RunPrefix(context)`, `RunWorkA(context)`, `RunWorkB(context)` return normally only at their source endpoints. No default `bool`, nullable delegate, successful no-op or optional callback.
- A thin NEW boundary composition implements the existing interface, invokes the appropriate method, then returns `New_PlayerBoundaryResult.ReachedEnd`. It does not expose artificial exits for these three methods.
- The existing remaining-segment provider retains real `Unavailable` / `Exited` / `ReachedEnd` behavior for the other source ranges. Missing references can be rejected on construction without reading gameplay state early. An unavailable reached operation throws; broad catch-and-continue is forbidden.
- Do not restart a partial segment automatically. The saved task local, scalar bound, date comparison value and already-completed callbacks cannot be reconstructed by replaying its prefix safely.

## 2. Fixed identities and exact reusable APIs

Published baseline: `balbalbal-tech/xinWuLin` main observed at `66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4`. `MAIN_READBACK.json` contains the exact file URLs and Git blobs; all 13 snapshots were independently matched to those blobs. Later publication does not change this plan's baseline.

| Repository path | Exact API used / constraint | Git blob |
|---|---|---|
| `server/GS/PlayerLifetime/New_PlayerLifetime.cs` | `New_PlayerLifetime.Visit(long regionTimeSeconds)`; `INew_PlayerBoundaries.Execute(New_PlayerSegment, New_PlayerVisitContext)`; `Player`, `RegionTimeSeconds`, `HasSavedNpcAt4dc274`, `SavedNpcAt4dc274` | `897d24477259a80bc37d5b2b478b6cc47285723a` |
| `server/GS/PlayerPreCheckerCallbacks/Recovered_PlayerPreCheckerCallbacks.cs` | `Run51ec10(ulong member)`, `AttemptSaveQueue4cd16a(ulong unusedThis,int playerIndex)`, `Run4e7024(ulong player)`; `IExternal_PlayerCallbackMemory`; `New_PlayerQueueObjects` | `3a13f1dd099177cb3854aff169ef72621b8ce368` |
| `server/GS/PlayerCallbackBinding/Recovered_PlayerCallbackBinding.cs` | `InitializeAt51eba8(member,memory)`, `StoreOwnerAt51ed0e(member,owner,memory)`, `BindAt51ebd0(member,owner,memory)`; `New_PlayerCallbackQueueLifetime` projection | `01d9820a87a26a818a21614121855a4da2e03451` |
| `server/GS/PlayerLocalQueueConsumer/Recovered_PlayerLocalQueueConsumer.cs` | `Run4e72c0(ulong player,int newIterationBudget)`; constructor requires memory, boundaries, same queue mapping and `New_PlayerEventPayloads` | `ebd0a6f138408855d8ec5feb732f581ff07a4540` |
| `server/GS/PlayerTaskSetter/Recovered_PlayerTaskSetter.cs` | `GetSaveVal7e61e2(ulong task,int key)`; `SetSaveVal7e6212(ulong task,int key,int requested,int needSync,int accessCode)` | `2406f5d8135f907579b040f6e5531e539f0797e3` |
| `server/GS/PlayerCheckerTail/Recovered_PlayerCheckerTail.cs` | Existing `RunAt4dc7a0`; runner never bypasses this gate or invokes checker directly | `2f31d7d0de6700f0306239cbded90c21ce55a9fd` |
| `server/GS/CheckerComposition/Recovered_CheckerComposition.cs` | Existing `RunOnce()` plus stable borrowed `CheckerBytes`; a real address-to-checker bridge is still required | `1ed7fb9dbc59ecb3accd74e0f9a0f64850f03a13` |
| `server/GS/InplaceAttributeCallers/IRecovered_CheckerRawMemory.cs` | Exact-width `Read8/16/32/64`; read-only view for runtime leaf/checker, no invented data | `0d5aa14e36b624168840527f36fc95db96b723e1` |

Candidates, not part of fixed main:

- `server/GS/PlayerTaskStateBinding/Recovered_PlayerTaskStateBinding.cs`: candidate blob `d13e9ea366bd5ba9cdeb9634dad43afcc32ef711`, SHA256 `8c64f5709b00b2574b16f8124a334d005ef4192d6b5d0e4522e4ed80d79cb498`. `Recovered_PlayerTaskStorage.Recovered_ConstructAt7e6104(M)`, `.Recovered_BindOwnerAt4d9512(P)`, `.Recovered_ResetAt7e6154()`; `Recovered_PlayerTaskConfiguration.Recovered_ConstructAt7e6d76(address,factory)`, `.Recovered_LoadAt7e6da4()`, `.GetConfiguration7e6cd4()`; `New_PlayerTaskSharedMemory(task,configuration,external)`. Candidate evidence reports 62 Debug and 62 Release tests plus 16 semantic negative controls. This plan did not rerun them.
- `server/GS/PlayerPreCheckerLeaves/Recovered_PlayerPreCheckerLeaves.cs`: candidate blob `a5e05be05b124b9a26b9b61d8b7b6c26d8085d6c`, SHA256 `13f50b76d602dda8b5196c993ecd4e9de536fc50cd7d7c05a6eac997131f361a`. Public `GetChatController4ba3c7()`, `IncrementConfiguredTask9e6a6a(manager,player)`, `StoreElapsedRawCounter4e22ae(player)`. Its constructor builds the genuine task setter using the supplied same memory/config/mission/event/diagnostic/sender providers. Candidate evidence reports 71 tests per configuration and 18 semantic controls; not rerun here.
- `server/GS/PlayerRuntimeStateLeaf/Recovered_PlayerRuntimeStateLeaf.cs`: **author-sealed tested candidate, not independently accepted/published at cutoff**, blob `29126b11e8aec3ce98f391f1e39138899cc89c00`, SHA256 `87ff9185bc6e8960f490ac6e34de11cf19125eddcd79c71c76772ba0b2d5008c`. Constructor takes `IRecovered_CheckerRawMemory`. APIs `PoolPointer4bb42e(pool,index)`, `ResolveNpc4e3452(player)`, `HasMask4d48e2(npc,mask)`, `Scalar4e4864(player)`. Four read-only helpers; no caller mutation or clamp. The retained source matches the author-sealed FINAL_MANIFEST SHA256 `76577311916e21cdf6d2876e7840f2807935f5b1de23618684201c105451f5ce`; author evidence reports54 tests per configuration and18 semantic controls. This plan did not rerun them. Reconcile independent acceptance/publication before treating it as a main dependency.

Full candidate manifest identities are in `CANDIDATE_IDENTITIES.json`; a Git-blob hash computed locally is an exact byte identity, not proof of publication. No existing module is edited by this plan.

## 3. Complete 27-call alignment

`M` means `context.Player + 0x68f8` at each source formation; `T` means the exact saved signed64 Region sample. `F` below means a fresh signed32 load from the global-variable object `+0x1c` at the particular site, not one value cached across the segment/visit. `GF` is the global-functions object obtained through GOT `0x1e8c9e8`, distinct from the global-variable GOT `0x1e8e4c8`.

| # | Call site → target | Source guard / arguments / route |
|---|---|---|
| 1 | `4dc158 → 64f77a` | Prefix day-boundary, byte P+bc nonzero, first signed link>=0. Mandatory notification call `(fresh GF+2950, fresh link, 0x22, 0)`; normal return ignored. |
| 2 | `4dc19e → 4d49b8` | Fresh read32 P+8720c, mask8000. Local source helper; nonzero skips only task portion. |
| 3 | `4dc1c2 → 7e61e2` | Flag8000 absent: published getter `(M,339)`; preserve captured signed result V. |
| 4 | `4dc225 → 7e6212` | V!=0 and F%18==0: decrement local V with wrap32, published setter `(M,339,V,1,0)`; ignore normal 0/1. |
| 5 | `4dc252 → 7e6212` | Captured/local V==0, including initial zero: setter `(M,33a,0,1,0)`; no fresh V read. |
| 6 | `4dc2eb → 64f77a` | WorkA F%1080==0: mandatory `(fresh GF+2950,link,0x46,raw global+24)`; raw24 read precedes link read. No negative-link guard here. |
| 7 | `4dc2f7 → 4e72c0` | Unconditional published `Run4e72c0(P, explicit NEW budget)`. Actual persistent queue/mappings and reached providers required. |
| 8 | `4dc2fc → 4ba3c7` | Unconditional candidate `GetChatController4ba3c7()`, one GOT object-address read, saved as C. |
| 9 | `4dc30b → 9e6a6a` | Unconditional candidate `IncrementConfiguredTask9e6a6a(C,P)`; its real internal guards decide. |
| 10 | `4dc33b → 4e6e18` | Fresh byte P+144 nonzero and then DWORD P+b0 nonzero: mandatory `(P,T)`; ignored normal return. |
| 11 | `4dc34e → 4e6ea8` | The earlier P+144 branch was taken: mandatory `(P,T)` after #10 if #10 reached. Do not re-test P+144 or b0. |
| 12 | `4dc38f → 4e6c82` | WorkB DWORD P+6830==1, then signed16 **saved old NPC**+d6>54: mandatory `(P)`; ignored normal return. |
| 13 | `4dc39b → 4e22ae` | Unconditional candidate `StoreElapsedRawCounter4e22ae(P)` after #12. |
| 14 | `4dc3f3 → 4cddf6` | Fresh F%10800==0: captured signed16 old NPC+d6, then fresh global+28 as this. Local helper reads this+126f3c, then this+126f40; returns wrap32(base+scale*level). Save U. |
| 15 | `4dc402 → 4e4864` | Same branch: candidate `Scalar4e4864(P)` resolves its own **new NPC**, returns signed32 R. Caller accumulation/clamp is new runner code from pinned source. |
| 16 | `4dc477 → 4d49b8` | Always after modulo branch: fresh P flags8000. Local helper. |
| 17 | `4dc49b → 7e61e2` | Flag absent: published getter `(M,a26)`; save Dold before date conversion. |
| 18 | `4dc4aa → 44b868 localtime` | Same branch: mandatory localtime of address/value of the **same saved T**; returns tm identity, not a fresh clock. |
| 19 | `4dc4fd → 44b588 snprintf` | After zeroing local9 bytes and tm reads: mandatory original format identity `136351d`, capacity9, year/month/day; ordinary result ignored. |
| 20 | `4dc509 → 44b298 atoi` | Mandatory conversion of that same output buffer; signed32 D result is consumed. |
| 21 | `4dc53c → 7e6212` | Signed D>Dold: setter `(M,a26,D,1,0)`; ordinary return ignored. |
| 22 | `4dc563 → 7e6212` | Same captured comparison: setter `(M,a25,0,1,0)` even if #21 returned0. |
| 23 | `4dc57d → 64926e` | Same captured comparison: mandatory `(fresh GF+2950,P)`, after both setters; ordinary return ignored. |
| 24 | `4dc5c5 → 4d49b8` | Fresh F%90==0, sampled after preceding date branch/callbacks: fresh P flags8000. Local helper. |
| 25 | `4dc5e5 → 7e61e2` | Flag absent: getter `(M,a25)` then captured newValue=wrap32(result+5). |
| 26 | `4dc614 → 7e6212` | Setter `(M,a25,newValue,1,0)`; ordinary return ignored. Then write captured newValue to P+683c, not a fresh task value. |
| 27 | `4dc63b → 64926e` | After direct P+683c store, mandatory `(fresh GF+2950,P)`; ordinary return ignored. End4dc640. |

Machine-readable classification and arguments are retained in `CALL_ALIGNMENT.json`. These are 27 static callsites, not a claim every dynamic visit executes 27 calls.

## 4. Segment details that composition must preserve

### Prefix

Compute signed remainder of `wrap64(T - 0xb6d0)` by86400. Nonzero stores byte P+bc=1. Zero reads P+bc; when nonzero it reads link for signed>=0, then reads link again as the actual notification argument. Only after notification normal return: byte P+bc=0, read global+172ce0, wrap increment, fresh global GOT read for the destination store. Do not merge the two global reads or defer the stores past task callbacks.

The task339 local is intentionally independent from later storage mutation. A rejected normal setter return0 still leaves the local decrement in effect, and local zero still triggers task33a. Initial task339 zero calls the task33a setter every unflagged visit. Negative values are nonzero; decrement is wrapping, not saturating.

### WorkA

The old NPC has already been resolved/bound by `New_PlayerLifetime` after Prefix. A source null NPC exits there, after Prefix effects and before WorkA. Do not replace that outer lookup with `ResolveNpc4e3452`, which has a different positive-first-index gate and two Player index reads.

Execute notification, local queue, manager getter, manager task wrapper, temporal branches in the listed order. The local queue can mutate flags and task/manager state before the next calls. The outer flags10 exit occurs only **after WorkA completes**, at4dc362. A queue callback setting flags10 does not skip the manager wrapper or reached temporal calls.

`IncrementConfiguredTask9e6a6a` must retain K1/K2/K3 as three distinct manager DWORD reads. K1 only checks !=0, K2 is the getter key, K3 is the setter key. Preserve invalid getter→0 and invalid setter→0 behavior from the genuine task component. It uses the saved P to form M twice, never task owner as a replacement P. needSync0 still allows mission effects and late owner/link reads inside the setter.

### WorkB

Use old NPC identity from `context.SavedNpcAt4dc274`, but read its level freshly at4dc37b and, if reached, again at4dc3de. The saved identity is not a saved level snapshot. `4e6c82` can mutate source state before the unconditional elapsed raw-counter leaf and later frame/level observations.

For modulo10800 work, `4cddf6` captures U before `4e4864` performs its fresh NPC resolution. Its absolute coefficient fields are global+126f64/+126f68 because the supplied this is global+28. The scalar's coefficients are separately global+126f54/+126f58. They are not interchangeable configuration fields.

After scalar returns R:

1. Read P+92a98. Compute C=wrap32(wrap32(value+1)*100).
2. W=wrap32(R*C); q=truncSigned32(W/100), toward zero.
3. Read P+92a90; write wrap32(old+q) at4dc449.
4. Re-read P+92a90 at4dc453 and compare signed with saved U; if greater, write U at4dc465.

Do not cancel the multiply/divide by100 algebraically, move a read before a call, introduce a lower clamp, interpret R as HP, or skip the caller stores when R==0. That zero still permits the later signed upper clamp.

The date branch happens on every flags8000-clear visit, independently of modulo10800. Preserve its saved Dold across provider effects. After date setters/notification, sample frame freshly for modulo90 and then flags freshly. The final P+683c store uses the captured getter+5 local even when setter returned0 or a callback overwrote the task slot.

## 5. Mandatory interfaces and failure semantics

The following are proposed NEW seam signatures, not claims that source ABI return types were fully recovered:

- `void Call64f77a(ulong sourceThis,int link,int subtype,int value)` and `void Call64926e(ulong sourceThis,ulong player)`. Void means the enclosing source ignores the normal return. Exact native builder/body behavior stays mandatory. Do not replace them with direct mobile opcode guesses or treat TaskSetter's native0x50 sender as either builder.
- `void Call4e6e18(ulong player,long savedRegionTime)`, `void Call4e6ea8(ulong player,long savedRegionTime)`, `void Call4e6c82(ulong player)`. These calls may mutate shared state; they supply no “continue bool.” A normal return always resumes at the source successor. An unavailable implementation throws only when reached.
- Date provider retains **three separate operations**, not a single `TodayAsInteger()` convenience method: localtime44b868 returns a source-compatible tm handle; exact DWORD tm reads consume offsets+c (day), +10 (month), +14 (year) in that order; snprintf44b588 writes the same initialized9-byte local buffer with capacity9 and source format identity136351d; atoi44b298 consumes that buffer and returns signed32. Month+1 and year+1900 use wrap32. Snprintf's normal return is ignored. No new clock sample, implicit UTC, locale assumption, fabricated tm on failure or direct year*10000 arithmetic shortcut.

This integration-only pass does not newly recover format-string bytes or libc exceptional/extreme-year behavior. Passing the pinned format identity through the mandatory formatter avoids inventing its spelling. A later implementation that wants to replace the formatter itself must supply exact format/runtime evidence first. A null/unknown tm cannot become date0; native code proceeds to dereference its fields, so a managed invalid-domain refusal stops explicitly.

Existing nested boundaries remain mandatory:

- Tasks: `IExternal_PlayerTaskConfiguration`, `IExternal_PlayerTaskMissions.Map74401a/Resolve4f3e80/DispatchD85c6a`, event center/getter/dispatch, both diagnostic calls, captured native sender. Every one of36 mission slots can matter. Equal-value writes and needSync0 are not no-effect proofs. Unknown mapper/mission state must throw; fresh PlayerChild3a8 construction does not prove live slots empty.
- Queue: actual same `New_PlayerQueueObjects` and `New_PlayerEventPayloads`; `ResolveLocalQueue5f70`, Player/NPC pool calls, `PrepareRemovePlayer4cbb50`, `SetNpcFlag5a9398`, `SetPlayerFlag4dcea8`, `ApplyPlayer4e3538`, both diagnostics. Do not confuse dequeue with save completion. Unknown tags and exhausted explicit budget throw their existing NEW exceptions; never report the queue segment completed after refusal.
- PoolPointer4bb42e from the accepted runtime leaf can implement the NPC callback boundary if the same raw source pool layout/identity is supplied. It cannot implement Player resolver4d4f3c by name similarity. `ResolveNpc4e3452` cannot replace direct pool calls that lack its two-read positive-index guard.

The queue budget is a caller-selected managed safety limit, not a source cadence, actual list length assumption or readiness token. A real empty queue is legal, but still runs First and reached entry flag/counter checks. Constructor-created empty lists are not evidence that today's live queues are empty.

## 6. Shared storage and lifetime composition

Use one serialized address/identity domain. Existing interfaces are compatible *views*, not proof of shared backing:

1. The runner needs Read8, Read16, Read32, Read64, Write8 and Write32. Existing callback memory has only Read32/Read64/Write32; existing checker raw memory adds read8/read16 but no writes. A NEW small facade/view pair is needed. Its width-specific operations must alias the same actual storage; adding getters must not copy the Player or rebuild dictionaries per visit. Keep read-only leaf/checker provider contracts (no retention, reentry, asynchronous reads or read-induced gameplay mutation).
2. `New_PlayerTaskSharedMemory` can route task/config Read32/Read64/Write32 to its actual owned objects and forward other addresses. A broader facade must explicitly reject unsupported cross-region/width access, not fall through to a second zero-filled representation. Runner byte/word accesses are Player/NPC fields outside task/config; owner initialization remains through its exact lifecycle API.
3. Use the same facade/config/missions/events/diagnostics/sender when constructing the standalone task setter and PreCheckerLeaves' internal task setter. Multiple stateless setter wrappers are fine; multiple conflicting task/config stores are not. Queue consumer and standalone save callbacks share this facade and exactly the same queue object mapping.
4. Actual task identity is M=P+68f8. Task owner M+40808=P+47100 is separately bound by4d9512 after construction; reset7e6154 preserves it. Save-timer member is S=P+47120 with owner S+40010=P+87130 and timestamp S+40008=P+87128. Do not cross-wire these owners or use one component's “constructed” bit for another.
5. TaskStateBinding owns separate writable task storage; it does not expose a writable alias into the observation-only PlayerCohort6838. Choose/establish one canonical mapping for that address. Copying the cohort's freshly zeroed values into a second runtime object is not evidence of persisted/live tasks.
6. Configuration construction exposes native zero bytes before load, but the candidate deliberately adds a NEW completed-load-attempt gate. Explicit load fills FF before open; real observed null open is a normal completed attempt, while unknown acquisition throws. Loader normal return0 is never success/failure. The pinned official table can back a real fixture/provider; its existence does not prove runtime loading or task values. Original-table SHA256 `703bb89236cf50c6eca0d72a5ed34180d9c9630925aed6c1c1244820ea66cbcd`.
7. `New_PlayerCallbackQueueLifetime` constructs only its documented save/global and local node/list projection. It does not initialize the additional global+130ac0 and global+130af0 queues required by tags1/3, attach arbitrary event payloads, or recover DB consumption. Supply independently evidenced existing objects via `New_PlayerQueueObjects`; no speculative empty queues.
8. Context carries saved P/T/oldNPC only. Do not cache all flags, global pointers, frame, raw24, links, coefficients, owners, tasks or NPC levels in it. Fresh GOT loads must remain fresh, including the two bases used for Prefix's global counter read/write and the scalar's two coefficient loads.

## 7. Retain the outer Lifetime and checker boundaries

Keep current order: Prefix → outer direct NPC pool resolution/bind oldNPC → WorkA → fresh flags10 exit → WorkB → existing flags40000/deadline/80000 and exact link==-1 branches → ordinary `Run51ec10(P+47120)` if reached → existing counter/checker tail.

The runner may dispatch `Call51ec10At4dc79b` directly to published `Run51ec10`. That callback has its own fresh owner/frame/index/flags checks and can enqueue; it must not be replaced by “save already done in WorkA.” Its ordinary return resumes the tail even when it enqueued nothing. Special flag40000 paths may legitimately skip this ordinary callback under the existing outer CFG.

`Run4e7024` is available to a future implementation of its special/offline source paths, but its existence does not complete those whole opaque exit ranges. Keep `SpecialExit4dc69fTo4dcea0`, `OfflineExit4dc710To4dcea0`, and `ExecuteOfflineLivePrelude(P)` mandatory. Do not run OfflineLive during a normal visit or fabricate T/NPC for it.

The tail continues to decrement positive P+8731c with its three fresh reads; only the observed transition to0 writes link=-1 and skips checker. `CallChecker52f74e` must map the exact P+5cf0 to the actual borrowed448-byte checker plus persistent relation state and routing providers. The checker performs its own fresh owner/link/NPC lookup; neither oldNPC nor scalar's newNPC may replace it. A checker normal return is not packet delivery, complete Player update beyond4dc7f8, or proof that every slot advanced.

## 8. Real Host initialization and scheduling qualification checklist

These are still required before claiming a live Host can produce source-qualified visits. They are not new demands to reverse the whole DB/script graph in this task.

### Storage and initialization

- Actual Player allocation/reuse identity, valid lifetime and all reached known bytes, not only the counter's constructor event. Known source constructor/reset/bind events must be applied in their real order. Cleanup stops future use; reuse needs its actual lifecycle, not silent object resurrection.
- Canonical Player/NPC/raw pool mappings with real pointers/counts/slots and lifetime valid across synchronous calls. Existing generation pools/snapshots are different managed domains unless an explicit binding proves correspondence.
- Live task input after construction, task owner bind, shared configuration singleton mapping and real load attempt. Persisted-input wrapper522654 and its task setter/mission effects remain outside TaskStateBinding; a fresh65536-zero array is not evidence of a returning player's state.
- Save-timer owner/frame binding, real local/global queue membership, stable node payloads, additional queues for tags1/3, and actual required lifecycle callbacks. Save enqueue is not DB completion; no fabricated empty queues.
- Actual global-variable/functions/chat identities and reached fields: frame+1c; raw+24; counters; coefficient fields126f54/58/64/68; manager keys; link, flags, levels, P+300, P+92a98/92a90/683c. Raw+24's producer/unit is still unknown, and must not be supplied from frame or wall-clock by convenience.
- Real checker448-byte storage, initial method/slot/cache/owner/pending state, relation binding/records, native sender and AOI routing. Merely constructing `Recovered_CheckerComposition` does not reset/bind the underlying source state.

### Entry opportunity and ordering

- An accepted core-frame event and the source world/active-Region traversal opportunity, not an arbitrary timer, NPC heartbeat or all-online-players loop.
- Existing accepted-frame+1c, separate Region `time(NULL)` sample T, and raw global+24 remain three different sources. Region samples T once for its Player stage and passes that same signed64 sample to each reached Player visit. `Visit(T)` must receive it; never use DateTime.Now per Player/segment.
- Source world validity, Region activation and six-stage order; real Player list+0xc8 membership. The native loop saves next before calling Player, has no Player per-frame dedup, and source lookup is not a new “null means safely skip everything” policy.
- If reusing published `Lifecycle/WorldLoop.cs`, explicitly retain its NEW snapshot/membership/generation policy and limit equivalence to a suitable stable-membership domain. Its `RegionLoop.Update` already samples `IFrameClock.WallClockSeconds` once into `FrameContext.PlayerWallClockSeconds` for the Player stage; a bridge may pass that supplied value, rejecting missing values. It does not by itself prove original pool/node identity or complete source qualification.
- Published `Lifecycle/Lifecycle.cs` uses NEW monotonic/checked Normal18 scheduling and no CPU fallback; `ClockReference` supplies arithmetic projections, not actual gettimeofday/clock observations or callbacks. Do not label either as a complete original clock implementation or convert checker slot count into100ms cadence.
- All reached segment providers, later special/offline behavior, ordinary save callback, tail and checker routing must be real. Exceptions/budget refusals preserve committed state and terminate that attempt; no automatic retry, rollback or hidden passage to checker.
- A single normal Player call has at most one checker call. General live migration can create multiple Player opportunities across Region visits within a frame; do not introduce dedup or silently promise one visit per accepted frame.

### Current inspected Host evidence

At fixed main, `server-business/Online/Jianxia2.BusinessHost.csproj` blob `c3075c845847b9084edbff654b9492b10264bb9c` directly references Lifecycle, AttributeFreshReset and several gameplay modules, but does not directly reference the PlayerLifetime/TaskSetter/LocalQueue components above. `BusinessServer.Lifecycle.cs` blob `ed74978a412140a31436e1960ef4bec8f85dc2f2` contains a separately documented NEW100ms/1s business scheduler and no invocation of this composition. Those two files are retained as scoped evidence; this is not an exhaustive repository-wide absence assertion. Their existing periodic timer cannot be presented as recovered Player/checker cadence. This plan changes neither Host defaults nor its scheduler.

Current reusable scheduling file identities: Lifecycle `da5b51bc8c93efc5edb1d0fc72de8d85d6d93d81`; WorldLoop `538ffa7af5963572fd2dafbcc80f7820448f1707`; ClockReference `cf452b80bd0554cc0d40fc93ba09c97a90ba08b6`.

## 9. Finite implementation/test handoff

Recommended next isolated candidate: three-segment runner + exact-width shared facade + mandatory call/date interfaces + thin existing-Lifetime boundary adapter. Consume accepted leaf versions; keep other required bodies external. No production Host project reference, default provider, timer, DB parser or script graph expansion is necessary to validate this composition.

Future tests should run the real published task setter and queue consumer, not weakened mocks of them. The following are planned tests, **not executions claimed by this report**:

1. Compare each segment's ordered call/read/store trace against the27-site alignment, including every normal branch-to-end and every required failure stopping point.
2. Prefix boundary/nonboundary T including signed wrap; byte/link skip paths; duplicate link/global loads; task339 zero/nonzero/negative and frame%18; setter rejection still followed by local-zero task33a.
3. WorkA queue changes manager/tasks/flags before leaves; flags10 set inside queue still permits remainder of WorkA and only then outer exit; temporal first callback changes144/b0 without suppressing already-selected second call; same exact T.
4. WorkB oldNPC level changes at callbacks; newNPC differs from oldNPC; scalar null/mask8 zero still enters caller store/re-read/clamp; signed16 extremes, wrapping products, no cancellation of100, signed upper bound and no lower clamp.
5. Date exact same T, tm day/month/year read order, zeroed9-byte buffer, three separate calls, captured Dold, truncation/failure, signed comparison; first setter normal0 does not suppress second setter/notification.
6. Date callback changes frame/flags before90 gate; last setter mutates task slot but P683c gets saved getter+5; all additions wrap32.
7. Same backing across tasks/leaves/queues/tail/checker; distinguish task owner/save owner/visit P; real unknown mission/queue mapping throws after committed prefix; no fresh-constructor readiness claim.
8. Real queue unknown tag/budget exception blocks remaining WorkA; callback exception at every stage blocks later source work without rollback/replay; ordinary void returns never create `Exited`.
9. Boundary composition preserves oldNPC bind timing, exact outer guards, ordinary51ec10 routing, counter1/2/negative behavior, and fresh checker lookup. Unimplemented special/offline paths stay unavailable.

Passing these isolated tests would justify the recovered segment composition within its supplied provider/normal-domain contract. It would not close the Host checklist, complete Player update after4dc7f8, or demonstrate live HP/mobile packet production.
