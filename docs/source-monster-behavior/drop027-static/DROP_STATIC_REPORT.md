# 无赖 drop027: original GS static contract

**Recovered: loader layout, selection arithmetic and RNG leaf. Not admitted: NPC death-triggered item creation/grant.** No original executable or gameplay was run.

## Identity and chain

GS revision `5988037fa7f800370581c30c23d3b12a37655a9c`, original `SO2GameSvrD` SHA256 `882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884`; data-only derived ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Both hashes were verified. FDE ranges, bytes and exact hashes are recorded in `DROP_STATIC_CONTRACT.json`. Code ranges are in the first ELF LOAD segment: file offset = VA − 0x400000. Disassembler nearest-symbol labels were removed because stripped-function labels are misleading.

Pinned `npcs.original.txt` physical row 48, 无赖, has raw row SHA256 `755c855309ad8a6c7100c9c99ab823acc59e7b2015605d409ac8e7609857c252`. Zero-based column 37 names `\settings\droprate\npcdroprate027.ini`; column 38 is lexical `1`, not yet a proved repetition rule. The 873-byte INI has SHA256 `48a6f7c34ae827e0eea6db8b6b5f61d82fe72790ad16638cc25fcaa8d543fc1f` and Git blob `bc85e2e430bf05057bdccd9f3cfa2ff67241f45a` (both checked).

## Loader, not inferred INI semantics

FDE `[0x5f682c,0x5f6c76)` rejects null/empty pathname and unsuccessful open, allocates a 0x30-byte object, and passes Main-section key/default/output tuples to the opened object's vtable +0x50 method:

| Key | Output offset | Default argument |
|---|---:|---:|
| Count | 0x00 | 0 |
| MagicRate | 0x04 | 0 |
| RandRange | 0x08 | 0 |
| MoneyRate | 0x0c | 20 |
| MoneyScale | 0x10 | 50 |
| MinItemLevelScale | 0x14 | 20 |
| MaxItemLevelScale | 0x18 | 10 |
| MinItemLevel | 0x1c | 1 |
| MaxItemLevel | 0x20 | 10 |

Count <= 0 returns null. Otherwise Count*16 bytes are allocated and stored at +0x28. Sections are numbered `i+1`, format `%d`; each row receives Genre/Detail/Particular/RandRate at +0/+4/+8/+12 with default argument zero. Native numeric grammar, duplicate keys and malformed-file behavior remain unproved: this is not permission to substitute a generic INI parser.

Cached wrapper `[0x5f6c76,0x5f6e33)` calls this loader on a cache miss. Actor construction callsite 0x5adbdc passes template storage +0x94 and stores the return at actor +0x1218. This is a real consumer link, not solely matching strings.

## Bounded selection contract

In `[0x77a1fc,0x77a4db)`, null drop pointer or missing actor lookup returns -1 before RNG. Otherwise +0x08 supplies the RNG bound. At 0x77a27d–0x77a2e7, the row loop uses signed 32-bit comparisons and cumulative 32-bit additions: select the first row satisfying `cumulative <= draw < cumulative + RandRate`; otherwise add RandRate and advance. Exhausting Count returns -1. This is not normalization to total weight.

RNG leaf `[0xf628c6,0xf62903)` uses global 32-bit state at 0x1e9cda0. A zero bound returns zero without updating state. A nonzero bound computes `state = (state * 0xf25 + 0x7385) mod 2^32`, then returns unsigned `state % bound`. Do not replace the global original stream with a separately seeded modern RNG and claim replay parity.

For the verified positive drop027 data, Count=12, RandRange=1000000 and total weight=625000. Thus draws in `[625000,1000000)` select no row; the zero-weight seventh section is never selected. This is an interval statement, **not** a claim about death-drop probability or uniform RNG distribution. Exact intervals are in JSON. Later steps load the tuple and enter item creation; no grant is implied by selection alone.

## Exact remaining execution gap

The actor +0x1218 consumer at 0x4cc932 calls wrapper 0x77a4dc; another path lies inside large FDE `[0x5c5d52,0x5cdbf8)`. Full eligibility, repetition, ownership and death conditions are not closed. Wrapper 0x77a4dc invokes selector/constructor 0x77a1fc, then placement 0x77aa3e and rollback 0x779e18. Item creation 0x779c3a and postcreation mutations also require recovered ownership contracts. The original global RNG seed/interleaving must be integrated or explicitly classified as NEW before any runtime activation. AI, money/magic policy and behavior trees remain unsupported; loaded keys are not proof of their formulas.

`SourceMonsterDropSelection` implements the reusable pure RNG and row-selection arithmetic, not an actor wrapper. It takes explicit uint32 state/range and a span of signed weights; no seed, global state, table loading, eligibility, normalization, issuance or lifecycle authority is invented. Signed wrap behavior and unsigned-to-signed draw interpretation are preserved, including nonpositive weights and high-bit draws. The empty-span exhaustion behavior is documented separately from the loader's Count > 0 requirement.

The standalone check project compiles the exact production source with checked arithmetic enabled, proving the explicit unchecked operations are deliberate. It checks 25 RNG vectors and selection intervals, zero-weight/empty/negative/overflow/high-bit boundaries. These are arithmetic checks, not gameplay tests. Actor integration remains disabled. Large consumer FDE hashes remain in JSON as local-investigation-only evidence; the relevant direct callsite slices are included in `consumer-xrefs.asm`.
