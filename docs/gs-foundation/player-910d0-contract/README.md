# Static contract for the initial member at Player+910d0

This document closes the bounded static evidence for the single initial call `4d937a -> bcd1fc / Player+910d0`. It supplies no C# implementation and does not extend the fixed46 draft. The independent unresolved inventory remains **15**. The next excluded call is `4d938c -> 4f44a4 / Player+91130`; only its caller bytes are checked.

## Original construction and naming

The complete FDE is `[bcd1fc,bcd251)`, 85 bytes and 20 instructions. Its SHA-256 is `20b48a1d471f12dd61461500ab6eb3c888920177941038834dfeb26e93951b07`. The same complete span already appears as an excluded boundary function in the accepted player-cohort-91048 evidence. No exact address symbol or vptr establishes this member's original class name. The disassembler's nearby `KPlayerRegularClear` label is not this function's name; this contract keeps address naming and does not claim native `sizeof`.

The returning constructor executes these effects in order:

| Source site | Relative offset | Width | Effect |
| --- | --- | --- | --- |
| bcd20c | 0 | 8 | scalar zero |
| bcd217 | 12 | 4 | scalar zero |
| bcd222 | 16 | 8 | scalar zero |
| bcd22e | 8 | 4 | scalar zero |
| bcd24a | 24 | 68 | `memset(this+24, 0, 68)` |

The only call is `bcd24a -> 44b268`. The complete 16-byte PLT stub addresses GOT `1e8e7d8`, whose `R_X86_64_JUMP_SLOT` relocation names `memset`, with addend zero. The static model treats this identified standard memory-fill call as the stated write; it does not execute or reverse the external libc implementation.

The five writes cover exactly `[0,92)`. There are no object reads, conditional branches, allocator calls or container-header dependencies in this constructor. The next placement begins 96 bytes later, leaving `[92,96)` Unknown. These are placement bounds, not a native object-size claim. A future implementation must execute all five writes and publish knownness only after each completes; CLR allocation zeros alone would not prove the original writes.

## Normal parent cleanup

The exact accepted `player-cohort-875a8/evidence/parent-cleanup-audit.json` is reused without edits. Its SHA-256 is `9de69f302a066d29a3f6cad8ca00227261225d3325211fd6cac62137f0a5e4bb`. The verifier checks five complete supporting FDEs against that evidence, plus the one member constructor FDE. The supporting functions establish the normal pool-release route, its paired construction/rollback context, and the complete original Player constructor and cleanup bodies. They are checked as static source bytes, not invoked.

The cleanup role is supported by `4bba96` calling `4bd930` at `4bbb38`; its reverse array loop decrements the actual receiver by `92e90` and calls `4da29c` at `4bda21`. Both the full context and the receiver/stride operands are pinned. At `4da2ba`, cleanup stores the `_ZTV7KPlayer+16` identity obtained from the exact GOT relocation at `1e8d9e0`. There is no exact method symbol at `4da29c`, so the role does not depend on adjacent labels.

The complete FDE `[4da29c,4dacd6)` contains 714 decoded instructions. Following the actual normal call-return route from its entry to return `4dacd5` visits 264 instructions, 42 unconditional jumps and 52 direct calls, with no conditional branch on that route. The verifier tracks receiver provenance through every visited instruction and invalidates volatile registers after calls. Every actual call and receiver must match the accepted complete inventory. The sole direct object write on this route is the root-vptr store.

Within this full traversal, `4da52e -> 4f44be` receives **Player+91130**. The following jump `4da533 -> 4da554` reaches `4da561 -> 79d8fe`, whose receiver is **Player+910b8**. No receiver in `[Player+910d0, Player+91130)` is passed, and no direct parent read/write/free for this member is emitted. Therefore `SourceCleanupEntry` remains null and the limited basis is `CompleteNormalFreshParentEmitsNoMemberCall`.

This is a normal fresh-parent statement. It does not close every other callee's transitive access footprint, LSDA selection, throwing paths, nonfresh states or all-state trivial destructibility. No empty callback or invented member destructor replaces missing evidence. Future managed clearing and reference release would be separate NEW lifetime policy, as in the accepted +875a8 representation; source cleanup would not be credited with those operations.

## Scope and reproduction

The smallest later implementation could own 92 initialized bytes with five knownness transitions and immutable source-write observations. It needs no new tree/vector/list factory and no shared production change. The existing +875a8 knownness and NEW-disposal approach is a design precedent; its fixed factory must not be relabeled or called as though it were original `bcd1fc`. No implementation or fixed47 integration is included here.

Only Python's standard library, GNU `readelf`, the two pinned repository inputs and the approved original ELF are required. There is no dependency on a local recovery index, SDK, PAK, build cache or prior managed output. From an ordinary source checkout containing this payload:

```sh
python3 -B tools/gs_player_910d0_contract/check_whitelist.py
python3 -B tools/gs_player_910d0_contract/verify_elf.py --elf /absolute/path/to/SO2GameSvrD.unpacked.elf
```

For an isolated candidate, add `--standalone` to the whitelist check. Optional `--published-root /path/to/source` compares the two unchanged input files with another source checkout. These checks are read-only. The ELF must have SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

The recorded run passes 203 bounded negatives: 85 constructor-byte pins, 14 constructor semantic mutations, seven PLT/GOT binding mutations, all 52 normal-parent direct-call targets, five normal-parent flow/receiver/vtable mutations, four caller-boundary mutations, four pool-role operand mutations, six missing-FDE cases and 26 contract mutations. Semantic tests call the relevant bounded decoder directly, bypassing whole-span hashes so a hash mismatch alone cannot count as their rejection. The native code is never loaded or executed. No managed build/test, production edit, worlddb input or paused column16 work is involved.
