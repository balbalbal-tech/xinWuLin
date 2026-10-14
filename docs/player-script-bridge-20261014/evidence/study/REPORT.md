# Player script bridge: finite source, resource identity and ModernLua boundary

## Result

The complete `4b1c86` bridge (295 bytes) and its small direct helpers `6f648c` (191 bytes) and `f5680b` (172 bytes) are now retained and byte-verified. Together they expose exact argument guards, two separate path hashes, lookup/load/validation order, successful last-script-ID publication, downstream dispatch and diagnostic/return behavior. `4b1dae`, manager lookup/load bodies, script virtual validation and diagnostics remain mandatory. This study does not enter their implementation graphs.

The two requested paths both exist in `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`:

| Resource | Official Git blob | Accepted original bytes |
|---|---|---|
| `script/global/mate.lua` | `e4a340d80497adb7b3ebe883d40f9dcb31965d5a` | Yes:1145 bytes, strict GBK/CRLF round-trip, SHA256 `9429b0237658b8bb0332cf80fb74d5b2c59e9137af3690e1adef976aa3d28cc7` |
| `script/item/standin_doll.lua` | `1cd9d61dd54610afa909cc142c6533d29a18d982` | No: connector returns a lossy UTF8 projection, even with encoding=base64; six U+FFFD characters and a mismatching blob |

`SCRIPT_RESOURCES.json` distinguishes accepted source from preview. The standin preview must not be admitted as original source, executed, re-published as repaired code or used to claim exact script semantics. No replacement bytes were guessed. Failed raw retrieval and bounded local/archive search are recorded in `RESOURCE_LIMITS.json`; resource absence is not inferred from those searches.

Existing main `Recovered_KapkArchive.FilenameHash` is reusable only within its explicitly bounded stable-byte domain. Existing ModernLua infrastructure provides useful protected-call and byte-preserving host-callback machinery, but **does not currently implement this GS bridge or these two entries**. It cannot be connected by treating missing scripts/APIs as successful empty callbacks.

## 1. Complete bridge `4b1c86..4b1dad`

The six captured argument positions are: RDI=this/GF, RSI=source object P, RDX=script-path pointer, RCX=function-name pointer, R8D=raw32 argument5, R9D=raw32 argument6. Unlike the preceding timer-only study, this complete bridge confirms both latter values are saved as DWORDs. Their meaning in the downstream Lua invocation is still outside this body.

### Ordered validation and invalid-input branch

`4b1ca7..4b1cd0` short-circuits in this exact order:

1. P must be nonzero. If zero, neither path nor function first byte is read here.
2. Path pointer must be nonzero.
3. Read byte[path]; it must be nonzero.
4. Function pointer must be nonzero.
5. Read byte[function]; it must be nonzero.

The bridge does not validate GF/this or arbitrary full-string readability. An invalid path/function condition reaches a diagnostic rather than a silent return: `4b1cd2..4b1d11` selects each nonnull original pointer, or literal `0x135de3f="(null)"` for a null pointer, then calls `f6029c(level3, format0x135dfb0, pathArgument, functionArgument)`. The exact format is retained in `LITERAL_STRINGS.json`. After that call returns normally, the bridge returns0 at `4b1d16`. Do not decode or snapshot all strings before these guards, and do not treat logging as an optional no-op. A failure during a reached read or diagnostic stops before this normal return.

### Valid-input path: lookup result is not the dispatch decision

1. At `4b1d27`, read GOT `0x1e8d2a0` for the **g_LuaScript object address**, then call `6f648c(luaObject, originalPath)` at `4b1d31`.
2. Store its returned pointer in local `[rbp-28]` at `4b1d36`. The bridge never reads this local again. In particular, there is **no lookup-result null test**, no early return on lookup0 and no direct call through that pointer here.
3. Independently call `f5680b(originalPath)` at `4b1d41`. This is a second path-hash pass after any lookup/load/validation effects. Do not reuse the hash computed inside6f648c.
4. At `4b1d6a`, call mandatory `4b1dae(originalGF, originalP, secondHashRaw32, originalFunctionPointer, originalArg5Raw32, originalArg6Raw32)`.
5. Capture its raw32 result at `4b1d6f`. If it is nonzero, return it unchanged. Negative nonzero values also avoid the failure diagnostic; there is no positive-only check.
6. If the result is zero, call `f6029c` at `4b1d9e` with level3, format `0x135dff8`, secondHash as the unsigned32 formatting argument, and original path/function pointers. Then return the captured0, not the logger's result.

The bridge's failure format names `tagGLOBAL_FUNCTIONS::ExecuteScript3` and says it cannot find a script. That diagnostic text does not prove why downstream4b1dae returned0 or how original Lua errors are converted. It must not be used to collapse missing resource, script exception and callback exception into one invented successful outcome.

The instructions contain no catch, retry, rollback or cleanup of the discarded lookup pointer. Managed-provider failures should propagate unless a deeper, separately recovered source boundary defines normal error conversion. Normal bridge0 is different from an exception: the already studied timer wrappers ignore a normal result and still write the supplied full64 stamp after any normal return. An exception prevents that wrapper's post-call stamp write.

## 2. Complete lookup helper `6f648c..6f654b`

The first argument is the observed g_LuaScript object; its first QWORD is the manager pointer. This helper is not a bare map lookup.

1. Independently validate path pointer and first byte. Null/empty returns0 without hashing or manager access. This extra observation remains even though an outer bridge previously checked the path.
2. Call `f5680b(path)` at `6f64bf`, capturing **firstHash**.
3. Read64 luaObject+0 and call mandatory `f68302(manager, firstHash)` at `6f64d6`.
4. If that result is nonzero, skip the load and the virtual validation entirely, then go to the successful publication below. The apparent cached-hit path is not revalidated through virtual+20.
5. If zero, **freshly read64 luaObject+0** again, then call mandatory `f68186(freshManager, originalPath)` at `6f64f7`.
6. A zero load result returns0 without writing last-script-ID. For a nonzero loaded object, read its vtable pointer, read QWORD[vtable+20], and invoke that captured target with the loaded object as this at `6f651c`. There is no extra vtable/function-pointer null guard. Zero virtual result returns0; any nonzero result, including negative, reaches success.
7. On either an initial nonzero lookup result or successful loaded-object validation, read GOT `0x1e8de60` and write firstHash as a DWORD through that returned address at `6f6543`. Then return the captured script-object pointer.

The relocation identifies `g_LuaScript` at0x2111080, size16; `g_dwLastGetScriptID` at0x27f2320, size4. These identities do not initialize either object. An unknown manager/global/string read is a failure, not a fabricated empty cache or observed0. A failed lookup/load may have provider side effects before the helper returns0; no rollback is present. A later hash/dispatch/log failure in the outer bridge also does not undo a successful LastID store.

`f68302` and `f68186` are named frontiers with exact argument order. Their internal storage, collision behavior, filesystem/Pak search, compilation, cache lifetime and failure atomicity are not recovered here. The labels “lookup” and “load” describe the observed call roles, not a claim that a replacement dictionary or file loader is equivalent.

## 3. Complete byte hash `f5680b..f568b7` and main reuse domain

The helper has no calls. It reads a NUL-terminated byte sequence, keeps a wrapping32 index/hash, normalizes ASCII A..Z to lowercase and `/` to `\`, interprets the resulting byte as signed8, and updates:

`sum = low32(hash + low32((index+1) * signedByte));`

`if unsigned(sum) >= 0x8000000b: sum = low32(sum - 0x8000000b);`

`hash = low32(-17 * sum);`

The returned raw32 is `hash XOR 0x12345678`. All source DWORD arithmetic wraps. High-bit bytes contribute negative signed8 values; this is not a Unicode/culture hash. Empty input returns0x12345678. The raw helper has no null/length guard, no UTF8/GBK decoding, no filesystem access and no mutation of the path.

### Fresh observations are part of the source

At `f56894..f568a7`, each loop condition reads path[index] and tests for NUL. If nonzero, `f56827..f56833` reads **that same byte again** for the body. Index is sign-extended from32 bits for address formation. Do not flatten this into a pre-decoded managed string or one read per byte if the provider permits observable mutation. The source has no259-byte cap; a managed bounded path domain is an added safety qualification, not a newly discovered native limit.

Fixed main `server/GS/Pak/Recovered_KapkArchive.cs`, blob `c208f41585c5227213c6dfcbb609254a192684b2`, lines105..122, has `Recovered_KapkArchive.FilenameHash(ReadOnlySpan<byte>)` with this arithmetic. Its existing guard admits only **1..259 non-NUL bytes**, and it hashes a stable supplied span once per byte. Within that bounded stable-byte domain its scalar result is directly reusable, including ASCII slash/case normalization and signed-byte treatment. It is not a generic substitute for the native helper's raw live-memory observation trace, empty string result or unbounded domain.

The two fixed ELF path literals are short ASCII strings within that domain when used as immutable source literals. Nevertheless, the bridge/lookup's separate stages and two hash invocations must remain explicit; no shared cached result should erase a later hash or its reached provider failure. For a general mutable path provider, keep exact NUL/read behavior as a mandatory boundary or implement it in a separately qualified source-shaped wrapper. Do not widen or rewrite the existing Pak component to conceal these differences.

## 4. Script resource recovery and bounded entry observations

Official read-only fetches used exactly the fixed repo/ref and the two requested paths. Initial repository file responses supplied original Git blob identities, but their content projection was transcoded. Each response is retained under `remote/`.

### Exact `mate.lua`

The returned UTF8 text can be strictly encoded back to GBK. The reconstructed1145 bytes recompute to the official blob `e4a340d80497adb7b3ebe883d40f9dcb31965d5a`; only after that match were they admitted as `scripts/mate.lua`. CRLF is preserved. GBK decoding is an explanatory text view, not a source rewrite.

Lines1..2 Include `\script\item\standin_doll.lua` and Import `\script\global\mate_head.lua`. Neither dependency graph is loaded or traversed here. The exact `UpdateLove(interval)` body is lines27..48:

- Evaluate `GetMateOnlineStatus()==1`, or only if needed `IsDollActive()==1`, using Lua's short-circuit order.
- If neither matches1, return without the following task reads/writes.
- Read `GetTask(TASK_INCLOVE_TIME)`, then **GetTask(2023)** into a local that is not subsequently used. The latter still remains a real source call; do not optimize it out when API observations matter.
- Add the supplied interval. If below `INTERVAL_INCLOVE`, set TASK_INCLOVE_TIME to the new value.
- Otherwise read TASK_LOVEGRADE and add **VALUE_INCCLOVE**, preserving that source spelling. If above MAX_LOVEGRADE, set TASK_INCLOVE_TIME=0 and return.
- On the remaining branch, perform `print(format(..., GetName(), love))`, then SetTask(TASK_LOVEGRADE,love), then SetTask(TASK_INCLOVE_TIME,0).

The native caller's raw R8D value60 is proved by the earlier leaf; whether and how it becomes this Lua interval argument is still hidden behind4b1dae. The named constants/task IDs and APIs depend on resources or bindings outside this narrow body. No numeric definitions, missing APIs or task storage are synthesized. Exact task read/write side effects and prefix behavior require source-backed providers, not a default dictionary.

### `standin_doll.lua`: existence proved, body not byte-admitted

The official file response reports blob `1cd9d61dd54610afa909cc142c6533d29a18d982`. Its base64 decodes to2290 **UTF8 projection bytes**, whose Git blob is instead `1799c7fc6dee53f9d131403d5ce46b46fffdefcd`; six replacement characters show irreversible decoding loss. Direct blob fetch fails on invalid UTF8 byte0xc1; the raw Git-data endpoint rejects non-UTF8, and the contents endpoint returns the same lossy projection. Strict alternative re-encoding did not match the official blob. No candidate bytes were accepted.

The preview exposes an `UpdateTime(interval)` function and references to GetTask/SetTask, floor/mod, FinishDoll and a message containing damaged text. This is useful only as a locator/dependency hint. It is not exact original-body evidence and is insufficient for a source-faithful executable module or message bytes. `scripts/standin_doll.preview.utf8.txt` is explicitly named and marked as non-executable/unadmitted in metadata.

A basename search under the recorded local scratch/tmp/shared roots found no prior original file;35 ZIPs in the three recorded restored/archive roots had no matching script entry. These are limited local searches, not claims about repository absence. The original blob exists. This source-byte frontier remains open without asking the resting user for resources or guessing missing characters.

## 5. Existing ModernLua: useful substrate, not a ready bridge adapter

Nine exact fixed-main files from `balbalbal-tech/xinWuLin@66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4` are pinned in `MAIN_IDENTITIES.json`. These comparisons inspect code only; no DLL, script, Host or VM is run.

- `ModernLua/LuaVm.cs` is internal, requires runtime version **Lua5.5.1**, serializes protected calls and rejects reentry/disposal during a call. Its managed callback catches exceptions and returns an error status; native business_lua.c turns that callback status into a Lua error inside a protected boundary. This is useful safety machinery, not proof of the original GS error/return semantics.
- `native/business_lua.c:102..124` registers explicit finite host API sets; it does not register Include/Import or general package loading. Its public execution exports are OnDeath, a dialog whitelist, and a finite transfer profile at178..190. UpdateTime/UpdateLove are not admitted entry names there.
- `WantedLuaVm.Invoke(player,entry)` looks generic at the managed signature, but `native/wanted_lua.c` explicitly restricts allowed names in wanted_lua_run. UpdateTime/UpdateLove are absent. It provides useful byte-string/scalar callback encoding and floor/mod helpers, but its host API set does not supply the complete doll/mate API surface or their state. Do not evade its whitelist or repurpose its fixed profiles silently.
- `PlayerGrowthLuaVm` and `native/growth_lua.c` have their own OnLevelUp/OnTimer dispatch and API list. `InvokeTimer` calls a zero-argument OnTimer; it is not the bridge carrying native raw arguments5/60 alongside the UpdateTime/UpdateLove names, whose Lua argument mapping remains unclosed. `VerifiedPlayerGrowthEntry.cs` explicitly verifies source blobs and constructs a finite derived module without loading the Include/Import graph. That is a reusable verification pattern, not evidence that these new scripts are already admitted.
- ModernLua's normal protected-call success uses status0 (`LuaResult.Success => Status==0`). This GS bridge treats downstream4b1dae result0 as a diagnostic branch and returns it; timer callers still continue after normal0. Therefore directly forwarding a LuaResult status as the native bridge result is unjustified. The conversion of original lookup/compile/runtime/host errors into4b1dae's result must be separately established before connecting them.

Further differences requiring an explicit future profile are source encoding/message bytes, original numeric and argument-marshaling behavior, current-Player identity, task getter/setter effects, script cache/LastID lifetime, missing head constants and host APIs, and normal failure versus exception mapping. Native original Lua version is not inferred from the new host's version. A sandboxed modern implementation may intentionally differ, but those differences must be documented and tested rather than claimed as native equivalence.

The smallest eventual route is a separately verified finite-entry profile with complete exact source resources and mandatory real APIs, plus a source-shaped outer bridge retaining guards/lookup/hash/diagnostics. It is not a generic Include loader or a complete script subsystem. Until resource bytes and downstream behavior are qualified, keep those providers mandatory and fail when unavailable.

## 6. Exact frontier and suggested next finite checks

Recovered here: complete4b1c86 outer flow, complete6f648c lookup wrapper and LastID effects, completef5680b scalar/byte-read algorithm, exact diagnostics and caller literals, one exact original script, evidence that the second exists but its raw bytes are unavailable, and positive bounded reuse of main Pak/ModernLua infrastructure.

Still mandatory: f6029c diagnostics; f68302 manager lookup; f68186 resource/load operation; loaded script virtual slot+20; full4b1dae dispatch (FDE `4b1dae..4b223a`,1164 bytes); live manager/LastID/path/Player state; unadmitted standin original bytes; head constants, script APIs and actual Lua marshaling/failure semantics. No Include dependency graph was executed or recursively fetched.

Finite tests for a future component should cover short-circuit pointer/first-byte guards, diagnostic-before-normal0, lookup0 still followed by second hash and dispatch, hit skipping virtual validation, miss fresh manager read, negative validation result treated nonzero, LastID written only after success and before outer second hash, changing paths between every observation, second hash distinct from the first, captured args5/6 raw32, negative dispatch result bypassing failure log, dispatch0 logging then returning captured0, and failures preserving the committed LastID/callback prefix. Hash reuse tests must distinguish supported immutable1..259-byte inputs from native empty/mutable/unbounded cases.

## Evidence boundaries

`ASM_RANGES.json`: three complete FDE windows,658 bytes. `LITERAL_STRINGS.json`: seven exact NUL-terminated ELF literals,225 bytes. Function/relocation/symbol metadata are retained in `source/`. `SCRIPT_RESOURCES.json`, `RESOURCE_LIMITS.json`, two original connector receipts and nine main receipts preserve the encoding/identity distinctions. `verify.py` checks pins, actual ELF bytes, literals, accepted mate blob, rejected preview mismatch, main Git blobs and the three prior input identities. Original GS execution/emulation, original script execution, SDK use, Host edits and Git writes are absent.
