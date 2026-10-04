# Owned construction for Player+910d0

This independent NEW managed adapter performs the five proved writes of `4d937a -> bcd1fc / Player+910d0` on one actual 92-byte array. It provides the fixed factory `Recovered_PlayerChild910d0.Recovered_ConstructAtBcd1fc()`. It does not integrate into fixed46 or follow the next `4d938c -> 4f44a4 / +91130` initializer. There are no shared source changes. The independent unresolved inventory remains **15** because original cleanup behavior has not been recovered by this implementation.

## Original evidence and actual storage

The eight published static-proof files are copied exactly. Their manifest remains SHA-256 `4fd7681a4b80edf6485123f07ebcf2eb1aec632a6bd07fdbd32440b650e09be0`; the original contract remains `bcd7bbc373980ecd17bf9ca81a7f8e4518d7c0b0393e143be5d8207e00729a3b`. Its complete constructor FDE `[bcd1fc,bcd251)` is 85 bytes/20 instructions, with four scalar stores and one identified `memset(this+24,0,68)`. This adapter needs no tree, vector, list, Lua, PAK or settings dependency.

The managed constructor executes these operations, in this order:

| Original site | Relative bytes | Managed operation |
| --- | --- | --- |
| bcd20c | [0,8) | WriteUInt64LittleEndian zero |
| bcd217 | [12,16) | WriteUInt32LittleEndian zero |
| bcd222 | [16,24) | WriteUInt64LittleEndian zero |
| bcd22e | [8,12) | WriteUInt32LittleEndian zero |
| bcd24a | [24,92) | Array.Clear of 68 bytes |

Only a completed actual write appends its source record and establishes knownness. The initial CLR array allocation is NEW and establishes no source-known bytes. A constructor failure preserves the precise completed-write prefix. The construction log is copied on observation and remains available after managed disposal; it describes past writes, not live storage.

Live byte observations read the actual backing, rather than returning constants from metadata. The four placement bytes `[92,96)` are unallocated and Unknown. Negative byte offsets are rejected; other bytes beyond the represented extent remain Unknown. Native `sizeof`, original business class name and field meanings remain unproved. No nearby disassembler name is adopted.

## Original cleanup stays Unknown

The published complete normal-parent path has 264 visited instructions, 42 jumps and 52 direct receiver calls. It passes +91130 and then +910b8, without a direct +910d0 receiver. That limited fact is retained as evidence. It does not prove every callee's transitive footprint, all states, nonfresh cleanup, LSDA selection or throwing behavior.

`SourceCleanupEntry` remains null. Runtime diagnostics state `SourceCleanupBehavior = Unknown` and `SourceCleanupExecuted = false`. The enum serializes as the text `Unknown`, not numeric zero. There are no original-cleanup read/write/release counters whose zeros could suggest recovered behavior, and no recovered destructor or successful native-cleanup callback. The published static proof remains unchanged and retains its original static-only status.

## Explicit NEW lifetime and failure policy

`Dispose()` delegates to `New_ReleaseManagedStorage()`. This is owned managed-memory release only. An attempt first enters `CleanupIncomplete`, immediately invalidating ordinary byte observations and previously borrowed views. A NEW fresh-state guard reads the actual bytes covered by completed source writes, in source-write order. It ignores unexecuted regions, refuses the first nonzero known byte, and retains the same backing and owner. It supplies no automatic repair. Guard reads are reported only as `NewGuardReadBytes`.

After the guard succeeds, one NEW `BeforeManagedDrop` test boundary precedes the actual whole-array clear and reference drop. A failure at that boundary leaves both backing and source history held. Successful release records the actual NEW cleared-byte count and one dropped storage reference, then enters `Disposed`. A repeated successful disposal is inert, including counters and attempts. Source history and lifetime diagnostics remain readable; live byte/view access is unavailable once cleanup begins. The three NEW operation counters summarize the latest attempt; `CleanupAttempts` is cumulative.

The eight construction injection points are before allocation, after allocation, after each of five completed writes, and before publication. These hooks are internal test machinery, not original calls. A failure triggers NEW rollback of the actual owner. Successful rollback rethrows the same original operation exception. If rollback also fails, the aggregate orders that operation exception first and a `New_Player910d0CleanupException` second. The latter retains the exact same owner and retries only its NEW release. A failure before storage allocation owns no array and reports no NEW clear/drop. Source cleanup remains Unknown for complete and partial constructions alike.

The existing +875a8 ownership pattern is a design precedent only. Its constructor is not invoked or relabeled. There is no full Player, native pool, startup-ready flag, native destructor simulation or subsequent-member behavior.

## Finite validation and reproduction

The suite uses a test-only A5 fill after the actual 92-byte allocation, before source writes. It checks all six knownness prefixes and exact five operations, preventing CLR default zeros from hiding an omitted store. It covers the eight construction faults, allocated rollback failures, all 92 individually poisoned known bytes, retained-owner identity/retry, actual clearing of partial A5 storage, idempotence, view invalidation and copy isolation. Test repair of intentionally corrupted bytes is explicit and never production behavior.

The first actual Debug/Release run passes18,404 assertions and109 fault cases per configuration, with zero warnings/errors and byte-identical JSON/stdout. It rechecks the published6FDE/203 negatives and passes43 adapter-contract negatives. The new golden was produced from that actual successful Debug run and matched by Release. A separate source-only mutant tree passes its actual baseline and all14 compiled mutants are rejected by explicit behavioral assertions. Every one of the17 worker builds has zero warnings/errors. All12 production/test/project/tool source hashes remain identical to the first tested set. A final exact source-only delivery snapshot is prepared; its independent fresh managed run remains parent acceptance work and has not been claimed as a worker pass. The Python adapter-contract checks and selector preflight can also run without .NET. The original static verifier reads only its already accepted finite byte ranges; it never loads or executes the original program. No old unrelated component matrix is required because shared production source is unchanged.

Use the approved SDK environment with `DOTNET_GCHeapHardLimit=0x20000000`, `DOTNET_PROCESSOR_COUNT=2`, `UseSharedCompilation=false`, `DOTNET_CLI_USE_MSBUILD_SERVER=0`, and `MSBUILDDISABLENODEREUSE=1`. `DOTNET` must identify that host. All output directories must be absent. `ELF` names the approved original ELF, with SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`; no PAK input is necessary for this leaf.

```sh
python3 -B tools/gs_player_910d0_owned/check_contract.py
python3 -B tools/gs_player_910d0_owned/check_whitelist.py --published-root "$PUBLISHED_ROOT"
python3 -B tools/gs_player_910d0_owned/test_compiled_mutants.py --check-selectors
# Only in an available managed window; the actual reviewed golden is already present:
python3 -B tools/gs_player_910d0_owned/run_checks.py --elf "$ELF" --output runtime/checks-review
# Once its actual golden is added to the candidate whitelist:
python3 -B tools/gs_player_910d0_owned/test_compiled_mutants.py --output runtime/mutants
python3 -B tools/gs_player_910d0_owned/prepare_isolated_validation.py --published-root "$PUBLISHED_ROOT" --output runtime/source-only
python3 -B runtime/source-only/tools/gs_player_910d0_owned/run_checks.py --elf "$ELF" --output runtime/source-only/runtime/checks
```

Original GS/native/Lua execution, worlddb, the paused column16 branch and new binary research are outside this slice. The worker managed tests validate this NEW adapter only; they do not recover unknown original cleanup. The first-pass, compiled-mutant and acceptance-summary records distinguish completed worker checks from the pending parent fresh/full-server acceptance.
