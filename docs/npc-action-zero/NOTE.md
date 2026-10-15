# Real finite action0 installation and completion capability

Static original GS only; pinned SO2GameSvrD.unpacked.elf SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. Source: 5AAEC6..5AB1AE (existing gs-walk-dispatch evidence/5aaec6.asm), 4D483A..4D4853; complete writer60ABE0..60B251 (player-checker-binding evidence/attribute-writer.asm), especially60ACE1..60ADD6. No execution of the original ELF.

## Actual stores, bounded domain

Recovered_NpcActionZero.InstallAt5aaec6 accepts the actual NPC address through shared live memory, not a detached WalkInitialState or constructor-history snapshot. It extends existing IExternal_PlayerCallbackMemory only with actual 64-bit and byte stores. Missing/unknown storage must throw. Caller must keep the same NPC and its providers serialized and non-reentrant throughout.

For old idle0 or walk1, original source performs:

1. Write DWORD N+140=0 at5AB0CE.
2. Read actual callback table1C225C0, write QWORD N+148 at5AB0F0.
3. Read actual second table entry1C225C8, write QWORD N+150 at5AB0FC. No hardcoded callback or zero adjustment is substituted.
4. Read actual A[C2] via4D483A (direct DWORD attributes+C2*4). If bit0 set, read action again; in the serialized ordinary installation it is0. Read A[C2] again, clear bit0 and call full60ABE0(attributes,C2,value,mode0).
5. Only after that complete call returns, write BYTE N+158=1 at5AB19E. Only then issue completion.

This recovers the actual normal installation, not just a mandatory action callback shell. The complete bit-clear A[C2] domain needs no attribute business call; its absence follows the branch, not a substituted no-op. The leaf does not infer that A[C2] starts at zero, does not manufacture initial members, and leaves FIFO/current/successful records, speed, counter18B0/18C4 and location alone. Stop counters/companion work belong to the outer5B6276 shell.

## Required unsupported business

The existing WalkDispatcher.NewStop/Install and FiniteWalkStep.Stop are finite snapshot helpers with checked no-companion/attribute domains; NewStop refuses C2 setter after action/pair writes. They are not generic live-memory installers. They remain unchanged; their callback constants/state are not copied as a second authority. This leaf uses the shared memory contract and original live callback table. No published complete general60ABE0 implementation was found to reuse.

60ABE0(C2,mode0) is not a pure scalar write. It writes the attribute, reads attribute+A90 owner NPC, calls5FFB94 to resolve actual Player, then (if nonnull)4E48FC(P,2,current bit0). That provider and any reached flag/business/network work remain mandatory. IExternal_NpcActionZeroBusiness.SetAttribute60abe0 has no fallback or successful empty implementation. Missing setter fails after action/callback stores and before158. A caller cannot substitute memory.Write32(C2,value) for this provider.

The old action27 branch first calls5CF304(N,0). Zero returns from5AAEC6 before any installation; API returns null and emits no completion. Nonzero must call5CEC5C(N,0,0,0,0,0,1). After that, source reads current action afresh; the bounded implementation supports continuation only if it is now ordinary0/1. These action27 providers remain explicit and missing providers throw. No source claim is made that a real action27 leave necessarily changes to idle. Old action7's609B7E branch and action21's script branch are not silently skipped; unsupported actions throw before normal stores, retaining any prior27 effects. Extra finite-domain/address/reentry guards are NEW limits, not native early exits.

## Receipt meaning and trust boundary

Completion is a sealed reference object with no public constructor/setter/cloning API. The issuing leaf alone records the exact outstanding object. TryConsumeCompletion requires the same issuer instance's outstanding reference and the same NPC, is one-use, and rejects copies, fabricated same-field objects, another issuer's receipt and a second consumption. Starting any subsequent installation attempt invalidates the prior receipt, including attempts which return null or fail.

The capability means: this bound instance reached every mandatory stage in its supported action0 installation and the final158 write returned. It is not created by observing Action==0, receiving case13's native return0, or seeing Case13Returned. Caller must use the trusted leaf bound to its actual current NPC memory/business authority; constructing a separate fixture leaf cannot establish anything about the live NPC.

It is an action-stage completion, NOT a transfer/companion/region completion or a continuing liveness certificate. It must be consumed under the same live NPC/lifetime gate at the genuine stop stage, before unrelated action mutation. It does not auto-observe writes by other components. A future metric route adapter must verify its own identity/lifetime and all surrounding transfer stages; no adapter, route retirement, Host or Portal is enabled here.

## Validation

31 focused checks, Debug zero warnings/errors: actual old0/1 store order and table reads, unchanged FIFO/current/successful/speed sentinels, action27 zero return, action27 mandatory leave failure and explicitly modeled ordinary continuation, unsupported7/21/9, required C2 setter placement, failure after action/callback prefix and at158, wrong-NPC/foreign-issuer/fabricated/replayed/stale receipts. Tests use explicit memory/business spies; the successful setter and27 continuation fixtures do not claim production business recovery.
