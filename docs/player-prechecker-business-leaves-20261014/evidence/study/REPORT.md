# Remaining pre-checker business leaves: finite source assessment

## Recommendation and size

Implement the two 144-byte timestamp wrappers together first. They have identical finite control-flow shapes, one shared mandatory call boundary, and exact full64 storage behavior. The 209-byte counter wrapper is also bounded, but adds a runtime string-table/strlen boundary and a separate downstream call. None requires implementing the task or database graph.

| Entry, complete FDE | Bytes | Direct calls in this body | Direct storage accesses |
|---|---:|---|---|
| `4e6e18..4e6ea8` | 144 | once, conditionally: `4e6e92 → 4b1c86` | P+a0 QWORD read; conditional fresh re-read; P+a0 QWORD writes; reached g_GlobalFunction GOT read |
| `4e6ea8..4e6f38` | 144 | once, conditionally: `4e6f22 → 4b1c86` | Same shape at P+a8; reached g_GlobalFunction GOT read |
| `4e6c82..4e6d53` | 209 | conditional ordered pair: `4e6d18 → strlen@44b3d8`, `4e6d47 → 703d6c` | global GOT/frame+1c; P+3a0 DWORD decrement and independent re-reads; P+2fc DWORD=-1 on one branch; three separate g_strTable GOT reads and final P+c DWORD on another |

There are no indirect calls in these three bodies. All three complete function bodies total497 bytes. Six retained instruction windows, including two caller windows and the strlen PLT, total624 bytes. This study closes these **wrappers' own source flow**, while retaining downstream behavior as mandatory. It does not claim that scripts, text delivery, Player initialization or live visit eligibility are implemented.

The immediate downstream FDE sizes are retained for planning only: `4b1c86..4b1dad` is295 bytes; `703d6c..703f48` is476 bytes. Their bodies/call graphs are deliberately not expanded here. It would be premature to describe either as a no-op, pure logger, successful script execution or transport completion.

## 1. `4e6e18(P,T)`: full64 stamp at P+a0

`source/timer_4e6e18.asm` is the complete function. Original saved P and full64 T remain the arguments throughout.

1. Read64 P+a0 once at `4e6e2c`.
2. If that first observed value is zero, write all64 bits of the supplied T to P+a0 at `4e6e40` and return. There is no second stamp read or external call on this branch. T=0 is stored as0; the code adds no separate initialized flag.
3. If the first observation was nonzero, freshly read64 P+a0 again at `4e6e4d`. Do not cache the first read, and do not introduce a second zero guard.
4. Compute native wrapping64 `T - secondStamp`, interpreted as signed64 for `cmp ... 4; jle` at `4e6e61..65`. Difference<=4 returns without a store/call. This is neither an unsigned comparison nor a monotonic-time check. Do not clamp negative/backwards inputs or replace overflow with checked subtraction.
5. For signed difference>4, prepare fixed arguments, then read g_GlobalFunction GOT `0x1e8c9e8` at `4e6e88` and call `4b1c86` at `4e6e92` with these ABI positions:
   - RDI: freshly read g_GlobalFunction object address
   - RSI: original P
   - RDX: literal pointer `0x1363cad`, ASCII `\script\item\standin_doll.lua`
   - RCX: literal pointer `0x1363ca2`, ASCII `UpdateTime`
   - R8D:5
   - R9D:0
6. After **any normal return**, write original T to P+a0 at `4e6e9f`, then return. No return-value success check exists.

The literal arguments strongly identify a script-oriented call, but do not recover its implementation or define the C++ parameter types or semantic names of the last two register arguments. Those are exact positional values5 and0, not an invented elapsed-duration value. An arbitrarily overdue call still reaches this boundary once with5; there is no catch-up loop or repeated event replay.

If the boundary throws/fails, no wrapper post-call stamp write occurs. Effects already committed by the provider remain. If it returns normally after modifying P+a0, the wrapper overwrites that location with original T. A managed port should preserve the full64 raw bits on Write64 and use checked opaque address formation only as an explicitly NEW safety limit.

## 2. `4e6ea8(P,T)`: full64 stamp at P+a8

`source/timer_4e6ea8.asm` is also complete. Its control flow matches the preceding wrapper, with these exact substitutions:

- First stamp read `4e6ebc`, zero-branch Write64 at `4e6ed0`, fresh second stamp read `4e6edd`, offsetP+a8.
- Wrapping64 signed difference is compared with59 at `4e6ef1`; only >59 invokes the call.
- Read g_GlobalFunction GOT at `4e6f18`; call `4b1c86` at `4e6f22` with `(fresh GF, original P, 0x1363c7c, 0x1363ccb, 60, 0)`.
- The two literal pointers are `\script\global\mate.lua` and `UpdateLove` respectively.
- After any normal return, Write64 original T to P+a8 at `4e6f2f`.

The same first-zero behavior, two separate reads, signed wrapping arithmetic, no catch-up, ignored normal result and failure-prefix rules apply. Do not combine the two stamps, cache one as the other's input, substitute global24 or re-sample a clock. The incoming Region T is full64 and is already saved by the caller.

### Caller order is shared but guards are distinct

`source/timer_callers.asm` retains `4dc310..4dc353`. The caller reads byteP+144 once. If zero it calls neither wrapper. If nonzero, it reads DWORD P+b0; any nonzero bit pattern, including a negative signed value, reaches `4e6e18` with original P and the saved T. It then reaches `4e6ea8` with the same original P and saved T, whether the first wrapper was skipped by P+b0 or returned normally through any internal branch.

There is no P+144/P+b0 recheck before the second call. A first-wrapper callback that changes those fields does not automatically skip the second wrapper. A first-wrapper exception stops before the second call. Following these calls, the existing outer Player flow applies its own later flags/checker logic; these wrappers do not independently grant or reject a visit.

## 3. `4e6c82(P)`: frame-gated decrement, link write and conditional text call

`source/counter_4e6c82.asm` is complete.

1. `4e6c8f..4e6cbb`: freshly read global GOT `0x1e8e4c8`, then DWORD global+1c, and test the source signed32 remainder by18. Nonzero remainder returns before reading P+3a0. Zero frame and signed-negative multiples of18 are admitted. This is a source bit-pattern/arithmetic gate, not a fixed real-time scheduler.
2. `4e6cc5..4e6cd2`: read32 P+3a0, compute low32(value-1), write it back. There is no positivity or zero-before-decrement check. For example, raw0 becomes0xffffffff; INT_MIN becomesINT_MAX.
3. `4e6cdc`: freshly read P+3a0 after the write. If this observed value equals0, write DWORD0xffffffff to P+2fc at `4e6cea` and return. Do not substitute the computed local decrement result for this re-read.
4. If that second observation was nonzero, `4e6cfa` reads P+3a0 **again**. If this third value is not600, return. A callback/mutation between these observations can therefore change which branch is reached; no cache or combined predicate is equivalent.
5. When the third value is600, `4e6d07` reads g_strTable GOT `0x1e8d1c0`; form firstBase+14100 and call `strlen@44b3d8` at `4e6d18`. Capture **low32** of the returned size_t via `mov ecx,eax` at `4e6d1d`.
6. `4e6d1f` independently re-reads g_strTable GOT and forms secondBase+14100 as RDX. `4e6d2d` reads the GOT a third time and forms thirdBase+2b500 as RSI. The two outgoing addresses need not belong to the same observed base as the strlen input.
7. `4e6d3b..4e6d3f` uses original P and freshly reads DWORD P+c, passing its raw32 in EDI.
8. `4e6d47` calls mandatory `703d6c(EDI=raw Player+c, RSI=thirdBase+2b500, RDX=secondBase+14100, ECX=low32(length))`. Normal return is ignored. No additional stores occur after this call in the wrapper.

The first-string pointer and measured length may differ from the later outgoing string pointer after intervening provider effects. An implementation must not collapse these three GOT reads, fetch Player+c early, or derive the actual text from a fabricated empty C string. The relocation proves g_strTable is the object at0x49043e0, size0xb5a00. Its live loaded contents and those two strings are not established here. There is no assumed initialization/default text/charset mapping in this study.

The source writes a raw link field to-1 in one branch; it does not call a socket close, queue removal, persistence or disconnect-completion API. Do not promote that one write to an invented full disconnect, or automatically return from the enclosing Player function.

### Caller qualification

`source/counter_caller.asm` retains `4dc368..4dc394`. Only when DWORD P+6830 equals1 and the **saved earlier NPC's signed16 level** atNPC+d6 is>54 does the caller invoke this wrapper. It does not freshly resolve the NPC here. After normal return the enclosing source proceeds to `4e22ae` and later work. These caller predicates and the wrapper's own frame gate must remain separate; the body is not globally unconditional.

## 4. Minimal implementation order and reuse

1. **First: the pair `4e6e18`/`4e6ea8`.** Expose two source-shaped operations taking original P and supplied full64 T. Keep one required synchronous boundary for4b1c86 with the exact GF/P/string-address/raw-register arguments. Literal strings can be retained as source identities or byte-pinned values, without implying that the script is present or succeeds. Do not bind these methods to DateTime.Now, a Host timer, fake script callbacks or fresh zero stamp storage.
2. **Second: `4e6c82`.** Recover frame/decrement/re-read/link-write flow, with required runtime strlen/string-table access and703d6c behavior. This is still a useful finite wrapper even before those downstream bodies are recovered, but it does not remove their live requirements.
3. **Later, separately authorized: immediate downstream recovery.** The metadata sizes295/476 suggest bounded next studies may be possible, but no conclusion about their internal dependencies or implementation cost is justified from size alone. No broad script/database graph traversal is proposed.

`MAIN_REUSE.json` pins unchanged main sources from `balbalbal-tech/xinWuLin@66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4`:

- `server/GS/PlayerCallbackBinding/Recovered_PlayerCallbackBinding.cs`, blob `01d9820a87a26a818a21614121855a4da2e03451`, already defines `IExternal_PlayerBindingMemory : IExternal_PlayerCallbackMemory` with `Write64(ulong,ulong)`.
- `server/GS/PlayerPreCheckerCallbacks/Recovered_PlayerPreCheckerCallbacks.cs`, blob `3a13f1dd099177cb3854aff169ef72621b8ce368`, supplies `Read32`, `Read64`, `Write32` and the global-variable GOT constant.

These operations together cover the three bodies' exact memory widths. No new memory framework or split backing store is needed. The interface shape does not establish that any existing backend maps these Player/string-table fields, nor that an observation-only cohort initializes them. Missing mapped bytes and missing downstream behavior must remain reached failures. Other existing module interfaces were not comprehensively searched; this is a positive reuse finding, not a repository-wide absence claim.

## 5. Suggested finite checks and remaining unknowns

For the timestamp pair: first zero including T0/negative/high64; second stamp changes after a nonzero first read; exact thresholds4/5 and59/60; signed wrapping extrema; backwards values without clamp; one call regardless of large elapsed difference; fresh GF only on reached script path; original P/T and exact literals/integers; normal return0 still writes T; callback stamp mutation overwritten only on normal return; callback and Write64 failures preserve their prefixes; first callback mutation does not invent a new second-call eligibility check.

For the counter: non-gate avoids all Player reads; zero/negative18-multiple frames; raw decrement boundaries; second/third counter reads mutate independently; observed0 writes only link-1 and does not reach strings; observed600 reaches exact three string-table reads; size_t high bits are truncated only at ECX; final Player+c is late; string/sender exceptions leave the earlier decrement intact; link write does not imply a full disconnect or enclosing function exit.

These are test-design recommendations, not tests run here. Complete Player stamp/counter initialization, all other writers, actual Lua/script behavior, live string loading,703d6c text delivery, session ownership and Host scheduling remain outside the recovered scope. No empty mission slots, zero task state, no-op scripts or fabricated packet success are introduced.

## Evidence

`ASM_RANGES.json` records six instruction-complete windows/624 bytes. `LITERAL_STRINGS.json` records four exact NUL-terminated ELF strings/76 bytes, with virtual addresses, file offsets, raw hex and SHA256. `source/function_ranges.txt` includes the three full FDEs plus only the two downstream metadata boundaries. `source/relocations.txt` binds global/string GOT entries and strlen; `source/symbols.txt` pins the object identities.

`verify.py` checks retained file hashes, contiguous instructions against the fixed original ELF, literals against actual ELF bytes, two existing main blob identities and four input-study identities. The ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Original GS execution/emulation, SDK use, Host edits and Git writes are all absent. The prior sealed notification study/candidates remain unchanged.
