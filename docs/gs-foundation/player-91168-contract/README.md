# Player +91168: finite constructor and normal cleanup contract

This static slice closes the initial member call `4d93c0 → b9789c / Player+91168`. It records two actual instance writes and a conditional shared static DWORD update. It adds no managed implementation or prefix factory. The independent unresolved count stays13; +910d0 original cleanup remains Unknown.

The ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. No original executable, native library, Lua runtime or script is executed. The proof reads the original bytes and models only the finite member instructions and the already published raw path hash. It does not inspect either stopped branch or the next member body.

## Exact source extent and names

| Entry | Full FDE | Bytes | Instructions | Role |
| --- | --- | ---: | ---: | --- |
| b9789c | [b9789c,b978c5) | 41 | 13 | Store actual incoming Player reference, call initializer |
| b97988 | [b97988,b979c2) | 58 | 17 | Store BYTE0, read shared DWORD, conditional hash/store |
| b978c6 | [b978c6,b978e0) | 26 | 9 | Call cleanup helper with this same member |
| b979c2 | [b979c2,b979cc) | 10 | 5 | Complete empty helper |
| f5680b | [f5680b,f568b7) | 172 | 54 | Previously recovered raw path hash |

Each entry has no exact symbol and no containing nonzero-size symbol. `KPetCfg` shown by objdump is merely a nearby symbol and is not this class's name. The relocation proves the global field name `KMeridian::ms_nExpChgScriptId`; using that field alone does not prove this receiver's class or stripped method names. Concrete class, native sizeof and unspecified field names remain Unknown.

The exact constructor caller `[4d93ab,4d93c5)` sets rdi to Player+91168 and rsi to the same actual Player. Its26-byte SHA is `a77e1794a35f1b5fd779f9c68b06e9920855982fa4ed84ad05447e2bc8371aab`.

## Instance and shared effects, in original order

1. `b978b4`: store the actual Player second argument at member+0 as an8-byte reference
2. `b978be`: call `b97988` with the same member receiver
3. `b97998`: store BYTE0 at member+8
4. `b979a3`: read the current shared DWORD through GOT `1e8ce90`
5. `b979a7`: JNE to `b979c0` if that actual current value is nonzero; no hash and no shared write on this branch
6. When it is zero, `b979b0` calls `f5680b` with the exact pointer `14bdaa0`, then `b979be` writes the actual returned DWORD through that same global binding

The represented instance extent is only9 bytes. The next caller uses Player+92980, giving a placement distance of0x1818,6168 bytes. Relative `[9,6168)` is6159 Unknown bytes, not known zeros and not a proved native size. No backing array for that gap is proposed. Native numeric pointer bytes are not fabricated for the borrowed Player reference.

GOT `1e8ce90` has type6/addend0 binding `_ZN9KMeridian18ms_nExpChgScriptIdE`, address `3ab1d60`, size4, object symbol type1. The symbol lies in a writable SHT_NOBITS section. That proves load-image zero initialization of these4 bytes. This slice does not close startup writes or other writers before this constructor. Each call must use an actual shared holder's current DWORD, not assume cold state or create a per-member replacement.

There is no separate initialized/once bit in this source. If an actual hash result were zero, the stored value would remain zero and a later call would still take the cold branch. The fixed path here produces nonzero `0x80e65837` (unsigned2162579511, signed-2132387785). The original store preserves all32 bits, including the high bit. A managed representation must preserve that exact uint32 bit pattern; an int projection requires an unchecked bit reinterpretation, never a checked numeric conversion that throws or truncates the source result. A caller resetting the shared value to zero would cause another hash; the model checks cold→warm→reset-to-zero as1/0/1 hash calls. Cross-thread atomicity, synchronization and all possible global writers are not closed here.

The fixed raw path is `\script\meridian\meridian_exp_exchg_zhenqi.lua`,46 non-NUL bytes followed by one NUL. The contract pins all47 bytes and their SHA. They are fed directly to the recovered raw-byte arithmetic; no code-page conversion, filename normalization beyond the original ASCII case/slash arithmetic, archive lookup, registry lookup or script execution is introduced. A filename suffix is not an execution dependency. The hash has signed high-byte behavior and uint32 wrapping; the fixed path fits the already accepted helper's1..259 non-NUL-byte domain.

## Actual normal cleanup

The complete accepted parent cleanup proof is reused with exact hashes, all714 instructions of the cleanup FDE, and its entire264-instruction/42-jump/52-call normal returning path. That path uniquely calls `4da4c8 → b978c6` on actual Player+91168. The18-byte caller span `[4da4bb,4da4cd)` has SHA `15c9f18d19e36062a52575c1a12f81090279028344cbbe76a235540fb11fb038`.

The nearby call at4da4ae is off that normal path. It is not substituted for the verified receiver. Parent role is supported by the complete pool-release functions and `_ZTV7KPlayer` binding, not by a lexical search for an offset.

`b978c6` passes this same receiver to `b979c2`; the complete helper contains only frame setup, a local argument spill, leave and return. These two FDEs perform no object or global read/write, allocation release, Player destruction or virtual call. This is positive evidence for this exact cleanup closure, not inference from +910d0 or an absent EH call. It does not close the parent constructor's EH sequence or all transitive behavior of other calls.

The original normal cleanup does not reset the static DWORD or drop the borrowed Player reference. A future managed reference drop or rollback policy must be named NEW. A later injected managed failure after the shared store must preserve that real store; inventing transactional rollback would contradict the observed cleanup. Failure before the store leaves the earlier two instance writes as an executed prefix. Native exception behavior remains Unknown.

## Smallest implementation proposal

A standalone `Recovered_PlayerChild91168<TOwner>` can hold a real typed borrowed owner, actual byte at+8, and per-write knownness. It should accept the same actual Player and a real shared `New_KMeridianScriptIdGlobals` holder. That NEW holder represents the named source DWORD and retains its actual current value across instances. Its creation must distinguish explicit load-image-zero state from any restored current value; it must not assert that the original startup chain has been reconstructed.

The cold branch can directly reuse `Recovered_KapkArchive.FilenameHash(ReadOnlySpan<byte>)` from the exact published Pak project. Only the pure static hash method is needed; no archive is opened. There is no need to copy its algorithm into production, add a callback, or create a Lua host. The proposed production shared delta is zero; the new project can reference the existing Pak project. No process-wide thread-safe once behavior is inferred.

Future managed failure hooks should observe the real owner write, BYTE write, global read, hash return and shared write. They must retain the same member owner and executed prefix if NEW cleanup itself fails, preserve shared effects, and avoid disposing the borrowed Player or shared holder. Original empty cleanup observation and NEW managed release must remain separate. Successful repeated managed release should be inert; retained views and copied observations should have explicit lifetimes. These are implementation requirements only, not passed runtime tests.

The next caller is pinned solely as the boundary `4d93d2 → c71398 / Player+92980`, `[4d93c5,4d93d7)`. Its body is not followed. This contract does not add a NEW50 factory, change default33, alter strict46, or reduce the independent13 gaps. Any implementation and acceptance are subsequent work.

## Reproduction and actual validation

From a source checkout containing the five pinned published dependencies and this slice:

```sh
python3 -B tools/gs_player_91168_contract/check_whitelist.py
python3 -B tools/gs_player_91168_contract/verify_elf.py --elf /path/to/SO2GameSvrD.unpacked.elf
```

No recovery-index file, original machine path or Git metadata is required. The verifier checks five complete new/reused FDEs plus five full parent-support FDEs, source symbols, GOT binding, NOBITS metadata, all raw path bytes and actual current-value branches. Five current-global cases cover zero, positive, high-bit, cached hash and all-one values. Complete cleanup is replayed after each. The arithmetic fixtures cover slash/case equivalence and signed high bytes.

The final static run rejects484 deliberate negative cases:307 complete-function byte mutations,10 false names,10 missing FDEs,52 parent calls,7 caller/boundary mutations,47 raw-path bytes,16 semantic member mutations that bypass full-span hashing,5 global bindings and30 contract-field changes. Environmental or Python errors are not counted as rejected cases. Static preparation corrected one wrong high-byte fixture and completed mutation-wrapper metadata before this passing run. No C# source was written or .NET build/run performed.

The source-only whitelist contains seven new documentation/tool files, five exact published dependencies and the whitelist itself. The original ELF, PAK files, scripts, binaries, build caches and unrelated candidate sources are excluded.
