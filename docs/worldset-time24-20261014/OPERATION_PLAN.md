# Minimal WorldSet time24 operation: implementation proposal only

No implementation, SDK/test run, Host change or modification of sealed evidence. This is a small decision-ready proposal based on the corrected study: `global-raw-counter24-study/REPORT.md` SHA256 `a27f1a7ae5036b18f851c57668f1330175ad7ae0462522a1b023a3aa7e343653`; `PINS.json` SHA256 `accd1d7d4d3a3b9c1b8a60b9110d7a3e0ea65627359ed104ea82eb04baf30989`.

## Recommendation

Add one stateless source-shaped operation for **0x6e8251 through the store ending at0x6e8280**, not a WorldSet runner or clock framework. The real caller remains responsible for reaching this exact location after the earlier WorldSet work, and for continuing into the original localtime/business/event block or its existing mandatory boundaries.

Suggested new path: `server/GS/WorldSetTime24/Recovered_WorldSetTime24.cs`.

Suggested API contract (design only):

- `IExternal_WorldSetTimeNull.CallTimeNull44b9d8() -> long`: one required synchronous `time(NULL)` observation. A normal -1 is a real returned value. Unknown input, an absent implementation, or provider failure throws. No optional delegate, cached fallback or fabricated0.
- `Recovered_WorldSetTime24.SampleAt6e8251(IExternal_PlayerCallbackMemory memory, IExternal_WorldSetTimeNull time) -> long?`.
- Return `null` **only** when the source frame&15 gate skips to0x6e82c5. Return a present full64-bit T **only after** the low32 store completes normally; the caller must retain that T for continuation at0x6e8280. Values0 and-1 remain present, distinguishable from a skipped call. Do not reuse null as “unavailable.”

Why retain the result: a bool/void-only sampler would lose the full64-bit sample that the very next source instruction passes by local address to `localtime`. Re-reading global+24 cannot reconstruct it. This tiny nullable result expresses only the two source continuations, not permission to run a visit or completion of the whole WorldSet body.

## Exact operation sequence

1. Read64 GOT0x1e8e4c8 to obtain the frame-read base.
2. Read32 that base+0x1c freshly.
3. If `(rawFrame & 0x0f) != 0`, return null. No time invocation, second GOT load, global24 read/write, localtime call or other callback occurs in this operation.
4. Invoke `CallTimeNull44b9d8()` once. Preserve its full signed64 return T. Do not first fetch Region T, elapsed milliseconds or target frame rate.
5. After the time call, read64 GOT0x1e8e4c8 again for the destination base. Do not cache/reuse the earlier global address.
6. Write32 destination+0x24 with low32(T), unchecked. No time validity check, clamp, unit conversion or comparison with the old value.
7. Return present T to the enclosing caller.

The source gate is bitwise and admits raw patterns such as0xfffffff0. It does not require frame>0. Normal `time` return-1 writes0xffffffff and returns present -1. A64-bit value2^32 writes0 but returns the original2^32, not0. Repeated seconds still perform the source store; there is no changed-value optimization.

Mandatory reference null checks and checked opaque address formation may follow the existing NEW managed safety policy. Keep them explicitly distinguished from source behavior. Address computation must occur at the corresponding reached access; do not prevalidate/read the destination before the gate or time call.

## Failure and caller contract

- If the time provider throws, the operation never performs its subsequent GOT read/store and returns no successful result. Earlier reads and provider-side effects remain; no rollback or retry.
- If the second GOT read or destination write throws, do not convert that failure into null/skip or return a synthesized T. Completed prefix effects remain. Provider write-failure atomicity is not invented by this adapter.
- The operation itself neither calls localtime nor completes the subsequent business/event calls at6e829f..6e82c0. On a sampled result, a real surrounding implementation must preserve the full T and continue those source calls before proceeding to the world loop. If those operations are unavailable, the caller stops; the already-written global24 is not rolled back.
- The operation cannot be called once per Player/Region or from the business Host100ms timer and then described as source-equivalent. It belongs to the reached WorldSet site. It does not establish accepted-frame eligibility or earlier service completion.
- The bit gate is not a fixed16/18-second schedule, and the resulting field is not monotonic. No initial/reset value, first-call guarantee, rate constant, per-frame dedup, catch-up loop or new scheduler is added.

## Existing components: what can be reused

All comparisons below use fixed main `66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4`, with exact snapshots already retained by the composition plan.

- **Direct contract reuse:** `server/GS/PlayerPreCheckerCallbacks/Recovered_PlayerPreCheckerCallbacks.cs`, blob `3a13f1dd099177cb3854aff169ef72621b8ce368`, defines `IExternal_PlayerCallbackMemory.Read32/Read64/Write32`. It has exactly the three operations needed. Reuse this existing live-memory contract rather than introducing another memory framework; the Player-oriented name is a dependency naming detail, not permission to narrow the actual global address domain.
- **Not an equivalent operation:** `server/GS/ClockReference/Recovered_LegacyClockReference.cs`, blob `cf452b80bd0554cc0d40fc93ba09c97a90ba08b6`, projects separate gettimeofday/CPU-clock gate arithmetic. Its contract explicitly performs no clock IO or world callbacks, and it has no raw+24 producer. Do not silently add IO to that reference module or substitute its elapsed-value result.
- **Not an equivalent operation:** `server/GS/Lifecycle/Lifecycle.cs`, blob `da5b51bc8c93efc5edb1d0fc72de8d85d6d93d81`, has NEW `IFrameClock.ElapsedMilliseconds` and `.WallClockSeconds` plus a monotonic/checked Normal18 core model. The property shape can be bridged explicitly if a future caller establishes a suitable real-time observation contract, but that interface alone does not prove `time(NULL)` failure/width/call-point behavior. No default bridge is proposed here.
- **Different sample:** `server/GS/Lifecycle/WorldLoop.cs`, blob `538ffa7af5963572fd2dafbcc80f7820448f1707`, samples `.WallClockSeconds` once at the Region Player stage and places it in `FrameContext.PlayerWallClockSeconds`. That is the later Region sample, not the WorldSet sample. Reusing the captured Region value would change source timing.

No equivalent implementation was found in these inspected clock/lifecycle components. This is a bounded finding, not an exhaustive repository search. The smallest candidate can be one source file, one tiny required time-provider interface and normal isolated project/test plumbing; no constructor lifecycle owner, timer singleton, additional clock hierarchy or Host reference is needed.

## Proposed isolated checks, not run

Check gate fail trace, frame0 and negative-multiple-of16 admission, one time call, fresh destination GOT after time-provider changes,0/-1/extreme64-bit preservation with exact low32 write, unchanged-value store, exceptions at each read/provider/write boundary, and explicit sampled/skip continuations. A composition test must show the same full T reaching a later mandatory localtime boundary and preserve the committed global store if that later boundary fails. Such tests establish only this finite operation; they cannot certify real WorldSet scheduling or live Host qualification.

Decision needed from the parent before implementation: whether to create this isolated sampler candidate with the nullable-full64 result and existing memory interface. The proposal performs no implementation automatically.
