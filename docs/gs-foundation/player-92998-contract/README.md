# Player +92998: shared helper resets on construction and cleanup

This finite static contract proves `4d93e4 → c8784e / Player+92998`, its complete constructor and normal cleanup closure. Both original wrappers call the same helper atc8781c with the same actual member. The helper writes DWORD+0=1 and calls memset on member+4 with byte0 and length12. Cleanup therefore really resets the16 represented bytes; the preceding+92980 empty-cleanup implementation is not equivalent.

The confirmed published baseline is `4984c4ad8f20ce305e5ec2670f8be441b0f3289a`, including accepted+92980. There are11 independently unresolved initial members (47 and52–61). This static contract reduces that count by0. It adds no C# implementation or parent factory; NEW49 remains unchanged and+910d0 original cleanup remains Unknown.

## Exact source and receiver evidence

Original ELF SHA256: `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

| Role | Complete FDE | Bytes | Instructions | SHA256 |
| --- | --- | ---: | ---: | --- |
| Shared helper | [c8781c,c8784e) | 50 | 14 | abe5d6562a2e211ce20c05508c91d7a31a5352e50f23f1f52519e0457e7d7ed6 |
| Constructor wrapper | [c8784e,c87868) | 26 | 9 | baf808daee93fc62507286adf7e4010944dab5ec3837504170decd9a37467349 |
| Cleanup wrapper | [c87868,c87882) | 26 | 9 | 10ec7288fef79dd129844e1e8c9da56afd035d10495c3e13eab2ec9764a8b3b0 |

None has an exact or containing nonzero-size source symbol. Nearby `KEquipEvolutionCfg` does not name this member. Concrete class, stripped method names, field declarations/types and native sizeof remain Unknown.

The18-byte constructor caller `[4d93d7,4d93e9)` has SHA `eb5eb0221bc226467f8f39419e976ef73c30e95d9bf26e523947f61526a46533`. It passes actual Player+92998 to c8784e. Atc87861, the wrapper passes that same receiver to c8781c.

The complete accepted parent proof remains pinned: five full support FDEs, all714 instructions of the parent cleanup FDE, and its entire264-instruction/42-jump/52-call returning normal path. Its unique actual+92998 call is `4da462 → c87868`. Caller `[4da455,4da467)` is18 bytes, SHA `8624f8ed00a74704fe1b1184d61b508429531d8de3ff89098f630a5f2820e9e0`. Atc8787b, this cleanup wrapper calls c8781c with the same member. The receiver is established by full control-flow replay and KPlayer pool/vtable evidence, not a nearby exceptional call or lexical offset match.

## Two actual effects on each path

The complete helper first executes `c8782c: DWORD [this+0] =1`. It then computes this+4, loads edx=12 and esi=0, and calls `c87847 → 44b268`.

The six-byte PLT operand is `ff256a35a401`, resolving to GOT1e8e7d8. Its exact relocation is type7/addend0, symbol `memset`, undefined address0/size0, function symbol type2. These bytes and the three actual call arguments are independently checked. The modeled effect is the named memset operation on precisely bytes4..15. It is adapted at the boundary of that entire call. The contract does not recover libc's individual write order, timing, exception behavior or atomicity.

Thus construction and normal cleanup each perform the same ordered effects:

1. Write four little-endian bytes `01 00 00 00` at relative0
2. Zero the actual12-byte span at relative4

The final represented state is byte1 followed by15 zero bytes. There are no object reads, global accesses, source allocations or frees in this closure. Stack receiver spills/loads are not object reads. No root/global/context parameter, configuration parser, script registry or Lua runtime is required.

The next placement is Player+929b0,24 bytes later. Only relative `[0,16)` is written; `[16,24)` is eight Unknown bytes and must not acquire zero knownness from a managed backing allocation. The next caller `[4d93e9,4d93fb)` is pinned solely as `4d93f6 → cb4d98 / Player+929b0`, SHA `466bce5b69f2e3f2a1a834469d533cc2f6134ed86a311b237b05cd4ab68bf117`. Its body is not followed.

## Reuse and minimum implementation boundary

The prior scalar member writes0/0/0xffffffff and its source cleanup is empty. Reusing that full constructor or cleanup would produce wrong fields and miss the resetting destructor effects. No equivalence to another accepted scalar leaf is claimed.

There is direct evidence for reuse inside this member: both wrappers actually call c8781c. A standalone managed alias `Recovered_PlayerChild92998` can hold one real16-byte buffer and share one source-backed helper between its two distinct entry identities. It can use the already accepted bounded managed-clear representation, with a real DWORD write followed by a real12-byte clear. It needs no existing production shared change or parallel startup context. The8-byte placement gap remains unallocated/unrepresented.

Construction history and current memory/knownness must be separate. Immutable construction history records which constructor effects completed. Actual current bytes and their knowledge reflect all later actual writes, including cleanup. Cleanup does not erase previously known bytes; it establishes knowledge for any previously unwritten locations that it actually resets.

For example, after only the first constructor DWORD, constructor history contains one effect and only bytes0..3 have source-established knowledge. If a NEW rollback policy calls the proved normal cleanup, that cleanup writes the DWORD again and clears bytes4..15 on the same storage. Current16-byte state is then fully known, while the original constructor history still has one effect. Claiming that rollback preserved the old dirty bytes or rewriting construction history to two successful effects would both be wrong. This combination is a prospective NEW rollback policy, not a recovered native constructor-EH path.

NEW managed release should drop the real buffer only after resetting source cleanup completes. Any failure retains the same member/buffer and the actual partial cleanup writes for retry. Drop is not an original free. Public view invalidation and copied observations require explicit lifetimes. Native EH, original field declarations and any other member behavior remain unknown.

A sufficient managed test plan should target the actual differences: A5 constructor prefixes, dirty-buffer cleanup prefixes, exact4/0/12 clear arguments, shared actual storage across both paths, failures before/after each whole write operation, cleanup retry with current bytes distinct from construction history, stable copied history, and the8-byte Unknown gap. It should not import an empty-cleanup preservation assertion or copy a historical large matrix/fixed mutant quota. No runtime implementation or test pass is claimed by this contract.

## Static verification and reproduction

```sh
python3 -B tools/gs_player_92998_contract/check_whitelist.py
python3 -B tools/gs_player_92998_contract/verify_elf.py --elf /path/to/SO2GameSvrD.unpacked.elf
```

These checks require only Git/source files and the pinned original ELF; no recovery index, SDK, PAK, database or original execution is used. Three exact published proof dependencies are reused. The source-only whitelist excludes original inputs and generated caches.

Actual checks pass3 complete member FDEs/102 bytes, the named memset PLT/GOT and arguments, the complete normal parent receiver, poisoned construction and dirty cleanup effects, and separate constructor history/current state under prospective NEW rollback. The source model computes a whole-call memset result; its Python byte assignment does not assert an order of native internal writes or atomicity. Snapshots explicitly distinguish current known offsets from offsets written by the current invocation.

The155 selected negative cases cover102 member byte pins,3 missing FDEs,6 invented symbols,9 actual helper/clear semantic changes,2 omitted constructor/cleanup helper calls,6 PLT bytes,6 relocation fields,6 caller/boundary changes,2 current parent-receiver changes and13 material contract boundaries. Semantic changes are challenged without full-span hashes. The unchanged historical parent mutation matrix is not repeated.

Original GS/native/Lua execution, worlddb, both safety-stopped branches and all next-member bodies remain excluded. This artifact changes no production source and leaves independent count11 unchanged.
