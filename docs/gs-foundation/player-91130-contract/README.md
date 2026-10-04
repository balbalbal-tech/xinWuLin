# Static construction and fresh cleanup contract at Player+91130

This finite artifact proves the original initial call `4d938c -> 4f44a4 / Player+91130` and its actual normal fresh cleanup `4da52e -> 4f44be` from the approved ELF. It writes no C# implementation and performs no managed builds. The independent unresolved inventory remains **15**. The previous +910d0 member's native cleanup knowledge remains **Unknown**; this member's distinct call chain does not change that conclusion.

## Constructor, original names and storage

The complete returning constructor entry order is `4f44a4 -> 4f6aee -> 4fa204 -> 4fd24a -> 4be820`. Across these five complete FDEs, the model visits 47 instructions and performs exactly three QWORD zero stores: `4fa220` at +0, `4fa22b` at +8 and `4fa237` at +16. The deepest constructor leaf is a complete 10-byte function with no object effects. There are no constructor object reads, conditional branches, allocations, vptr writes or self-reference writes in this closure.

The proved represented extent is 24 bytes, with three fresh zero words. The next placement starts at +91158, a distance of 40 bytes, so relative `[24,40)` remains Unknown and unallocated by a proposed representation. Placement distance is not native `sizeof`. None of the 15 constructor/cleanup entries has an exact or containing ELF symbol. Nearby `std::map` or `std::vector<int>` annotations do not establish this member's class or element type. The source class name, element type and native size all remain unknown.

All 15 complete function byte strings, hashes, bounds and empty exact-symbol lists are retained in `evidence/function-spans.json`. They total 604 bytes:

| Role | Complete FDE ranges, end exclusive |
| --- | --- |
| Construction | 4f44a4–4f44be; 4f6aee–4f6b08; 4fa204–4fa241; 4fd24a–4fd264; 4be820–4be82a |
| Fresh cleanup | 4f44be–4f452c; 4f6b86–4f6b94; 4f6b94–4f6bbd; 4fa241–4fa266; 4fd264–4fd272; 4f6b08–4f6b85; 4f6e4a–4f6e7e; 4f6ad4–4f6aee; 4bd864–4bd87e; 4be5aa–4be5b4 |

## Actual normal fresh cleanup

Let M denote the same member address, Player+91130. Its cleanup enters these ten functions, in order:

`4f44be, 4f6b86, 4f6b94, 4fa241, 4fd264, 4f6b08, 4f6e4a, 4f6ad4, 4bd864, 4be5aa`

The returning fresh route visits 127 instructions. It performs these actual object reads, all width eight and all zero in the constructed fresh state:

| Site | Relative field |
| --- | --- |
| 4f44e0 | +8 |
| 4f44e8 | +0 |
| 4f6b1b | +16 |
| 4f6b26 | +0 |
| 4f6b3d | +0 |

`4f6b86(M)` returns M without reading object fields. The range helper receives `(word00, word08, M)` at `4f6b94`, then passes the two range values through `4fa241` to the complete 14-byte leaf `4fd264`; the leaf only spills its arguments. The base cleanup computes `(word10 - word00) >> 2` using the actual arithmetic-right-shift instruction and calls `4f6e4a(M, word00, count)`. This shift is source arithmetic evidence, not an exact element-type name. The contract also records incoming rdi/rsi/rdx values; these are observed register values, not inferred three-argument prototypes for every helper.

Fresh word00 is null, so `4f6e63` takes JE to `4f6e7c`. The nonfresh call `4f6e77 -> 4fa3ec` is the first excluded edge; its callee is not expanded. The normal route then calls `4f6ad4 -> 4bd864 -> 4be5aa`; the final complete 10-byte function has no object effects. This proved fresh route has zero object writes and reaches no allocation/free or external-host call. It is an actual ten-function source cleanup route, not an invented empty callback or the previous member's no-direct-call conclusion.

The normal jumps `4f44f6 -> 4f4517` and `4f6b4f -> 4f6b70` bypass original EH blocks. Complete function hashes retain those bytes, but this contract does not recover LSDA selection, throwing cleanup or nonfresh behavior. It also does not close every other member's transitive effects across the entire Player cleanup.

## Same-parent receiver proof and next boundary

The existing `player-cohort-875a8/evidence/parent-cleanup-audit.json` is copied exactly, with SHA-256 `9de69f302a066d29a3f6cad8ca00227261225d3325211fd6cac62137f0a5e4bb`. Five supporting complete FDEs preserve the known pool-release role, construction context and full Player cleanup. The verifier replays the entire normal parent route: 264 instructions, 42 jumps and all 52 actual receiver calls, including **4da52e -> 4f44be with Player+91130**. It does not substitute a nearby EH receiver or rely on text searching.

The constructor caller `[4d937f,4d9391)` is pinned to SHA-256 `851d40a265ff3195031cb1cfcccc5c498d0137a97c4cb1e958325402797e5f99`; the normal cleanup caller `[4da521,4da533)` to `85caccd640b20f7dcc6fd8abb37ad29a627461248cbe94cbcb73b7be58ec56e5`.

The next excluded call is **4d93a6 -> b8b8ac / Player+91158**, with the same Player passed as its second argument. Only the 26-byte caller span `[4d9391,4d93ab)` is checked, SHA-256 `33b5966b8b6df3482dd8556ab6c9ca2f0f1291eb4fc00d017ba0f20cecccb8ac`. That constructor body is not followed.

## Minimal later implementation proposal

The accepted `Recovered_FreshVectorHeader` already represents three actual null words. The smallest suggested shared change would append one fixed `Recovered_ConstructAt4f6aee` factory to `server/GS/AttributeConstruction/Recovered_FreshAttributeParts.cs`, whose checked current SHA-256 is `453f3f1c7d8e0e2ec3e0e5932ba13298e906f8965628263a8101ec5bd6e09503`. Existing factories and representation remain unchanged. This is a proposal only; no shared file is changed here.

A standalone member owner could hold that exact returned header, keep outer SourceEntry=4f44a4 and header SourceEntry=4f6aee, and read its actual fields in the five witnessed cleanup positions. It must not relabel an existing factory as though original GS called it. No original source class name is supplied by the managed vector-shaped representation.

Only the fresh all-null state would be admitted. Refusal of nonfresh state would be an explicitly NEW scope guard after the relevant actual source reads, preserving the same owner and executed read prefix. Completing original fresh read/branch semantics does not make a managed reference drop an original native free. Any later NEW rollback, storage release, retry and view invalidation must be labeled separately. No fixed46 integration, completed-member count reduction or next-member behavior is proposed in this artifact.

## Reproduction and bounded negative checks

The tool requires Python's standard library, GNU `readelf`, the two pinned repository inputs and the approved ELF SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. No SDK, PAK, recovery index or managed/native execution is needed. The byte replay is a bounded static data model, not execution of the original program.

```sh
python3 -B tools/gs_player_91130_contract/check_whitelist.py
python3 -B tools/gs_player_91130_contract/verify_elf.py --elf "$ELF"
```

Optional `--published-root "$PUBLISHED_ROOT"` also verifies the proposed shared header's exact before hash; it does not edit it. Add `--standalone` to the whitelist checker for an isolated nine-file candidate.

The recorded run passes 138 bounded negatives: 15 member-byte pins, 20 missing-FDE cases, nine constructor semantic changes, six cleanup read/arithmetic changes, four fresh/EH control-flow changes, all 52 parent-call targets, eight caller/boundary changes, 23 contract changes and one actual non-null-begin model probe reaching the first excluded edge. Semantic probes bypass complete-span hashes and require the corresponding decoder/model to reject the changed behavior. The normal, native-EH and nonfresh boundaries are not merged.

Original GS/native/Lua execution, worlddb and the paused column16 branch remain excluded. All production, fixed46 and earlier frozen artifacts remain unchanged.
