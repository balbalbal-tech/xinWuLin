# Original packed-neighbor identifiers to array indices

The existing held `Recovered_RegionConstructionState` now executes the complete bounded loop at `0x6daacb..0x6dac01`. With eight known packed identifiers and four explicitly supplied raw world fields, it writes exactly the eight original index DWORDs at `+0x128..+0x147`. Other values, unknown-state evidence and the six actual list objects are preserved.

This is an additive state operation, not a full region-array initializer. It neither changes the original file-path context nor reads member files, allocates a world array, creates entities or invokes lifecycle callbacks.

Original input is the statically decoded `SO2GameSvrD.decoder-verified.elf`, 26,589,960 bytes, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. The [exact byte witnesses](evidence/elf-witness.json) and [selected instructions](evidence/selected-instructions.asm) are checked against that input. The original executable, allocator, native libraries and scripts were not run. No worlddb, client-derived or package data is read by this slice.

## Exact source arithmetic and order

The enclosing caller initializes its slot counter to zero at `0x6daabf`. The loop reads slots in ascending order 0 through 7; `cmp ...,7` and signed `setle` at `0x6dabf8/0x6dabfc` control the backedge to `0x6daacb`. There are no calls in the loop body.

For each slot:

1. Read DWORD `packed = region[0x148 + slot*4]`
2. Subtract world DWORD `+0x2c` from the packed low half using **16-bit SUB**, then retain the result as signed16 column delta
3. Extract the packed high half with a logical 32-bit right shift by 16; subtract world DWORD `+0x30` using **16-bit SUB**, then retain the result as signed16 row delta
4. If either signed16 delta is negative, reject the neighbor
5. Sign-extend each delta and compare against signed32 world width at `+0x20` and height at `+0x24`; equality is outside, so column >= width or row >= height rejects
6. Rejection stores DWORD `0xffffffff` at `+0x128 + slot*4`
7. Otherwise, compute low32 of `signedRowDelta * width + signedColumnDelta` and store those exact DWORD bits

The subtraction wraps modulo 2^16 **before** signed interpretation. It is not a checked full-integer subtraction. For example, packed coordinate zero minus left=65,535 produces signed delta +1. Delta bits `0x7fff` mean +32,767; `0x8000` mean -32,768 and are rejected. Only the low 16 bits of left/top affect subtraction.

Width and height remain full signed32 values. Nonpositive dimensions produce rejection for nonnegative deltas. Large positive dimensions can admit a neighbor whose final multiplication/addition wraps into a negative index. With width=`int.MaxValue`, row delta=2 and column delta=1, the accepted arithmetic stores `0xffffffff`, the same bits used by rejection. This module preserves those bits and does not infer branch provenance or array validity from the output alone.

## Actual held-state API and explicit safety boundary

`Recovered_AssignNeighborIndicesAt6daacb(int widthAt20, int heightAt24, int leftAt2c, int topAt30)` is added directly to `Recovered_RegionConstructionState`. The four integers are explicit raw observations. They do not establish that a descriptor was validated, that a backing region array exists, or that a computed index is safe to dereference. No memory address is constructed or accessed from the result.

Before any write, the method checks all four bytes of all eight packed fields through the existing observation-aware reader. If any field is unknown, it returns `NewUnsupportedUnknownPackedNeighbor` with the first unknown slot and leaves the complete held state unchanged. It never substitutes managed backing-array zeros.

This all-input admission is **NEW safety**, not an original branch or return code. The native loop would read its storage and can write earlier slots before a later invalid read. The adapter makes no claim to reproduce that unsafe partial-write/fault behavior. The owned state is single-threaded or caller-synchronized; the input and output ranges do not overlap.

On admitted inputs, the method writes slots in source order and tags their 32 bytes with the appended `NeighborIndexAssignmentWrite` provenance. `AppliedEightStores` is a new bounded-operation result, not a native function return or world-ready flag. The original loop is inside a larger function and has no separate return value.

The method does not reassign the packed IDs, origin coordinates, own region index, Barrier, MapTrap, activation or padding. All list objects, sentinel identities, current member identities and links remain unchanged. Reassigning coordinates later does not automatically refresh these indices; the two original operations remain explicitly separate. The existing separate reset likewise preserves the computed index array.

## Revision and regression preservation

Previous publication: `07fa620477b9f7539642f0092ac4b97d80fce580`. Only one existing production file changes. [Before/after hashes](evidence/changed-file-baseline.json) identify it. The revision appends one provenance value, one new result enum/record and the one bounded method. An automated verification removes those additions and recovers the exact previous source hash, proving all prior method text is unchanged.

Previous manifests and READMEs are not rewritten. They describe their historical revisions. This slice's SHA256SUMS supersedes the modified source entry for this revision. Both earlier C# test programs/project files are hash-checked and copied unchanged into local runtime before being built against the new source.

## Validation and reproduction

The production project remains `server/GS/RegionConstruction/GsFoundation.RegionConstruction.csproj`. New tests are in `tests/GsFoundation.RegionNeighbors`. With .NET 8 and Python 3 available, set `GS_ELF` to the fixed original read-only ELF; in isolated staging also set `GS_FOUNDATION_REPO` to the repository containing the frozen dependencies. Run `bash tests/GsFoundation.RegionNeighbors/run-tests.sh`.

The runner recognizes only the recorded old/new source revisions, verifies unchanged dependency hashes, and builds from local runtime copies. SDK obj/bin and all generated outputs stay below `runtime/gs-foundation/region-neighbors`. The source repository is read-only, and frozen evidence is not overwritten. The method itself uses a fixed eight-DWORD stack buffer; no map-sized allocation or extra node allocation is introduced.

Acceptance:

- Three Release builds: zero warnings and zero errors
- New suite: **15 scenarios / 459,878 assertions**, including 10,000 raw-world/arbitrary-ID cases against an independent BigInteger oracle; all 540 numeric positions of a 30×18 fixture rectangle; signed16 boundaries; equality and negative dimensions; wrapped accepted indices; exact whole-state preservation; six populated list identities; recomputation and reset behavior
- Admission tests: every one of the 32 input bytes is individually marked unknown in a test-only partial-observation fixture, including late slots; every case preserves all 8,072 bytes of values/knowledge. The fixture changes only the managed observation mask through test reflection; it is not a production mutator or a claimed original constructor state
- Unchanged constructor/reset suite: **20 scenarios / 930,439 assertions**, plus **72 independent checks**. Its reflection-based no-native-import check visits the additional public/record/enum members, accounting for the count increase; test source bytes are unchanged
- Unchanged placement suite: **14 scenarios / 178,724 assertions**
- New independent verifier: **92 checks** = 39 original-byte/call checks, 18 unchanged dependency/regression hashes, three additive-revision checks and 32 independent Python vectors, each comparing all eight actual managed outputs

See [acceptance-summary.json](evidence/acceptance-summary.json). The earlier placement C# suite is rerun; its historical 107-check revision verifier is not claimed to have passed against this later source revision. New original-byte and exact-addition verification covers this revision instead.

## Next prerequisite

The original caller's path-context operation at `0xf55fa3`, invoked before assignment at `0x6daa19` and before region-member loading at `0x6dac80`, remains the next finite prerequisite. It mutates the original global path prefix. This slice deliberately does not replace it with a no-op or set a new host working directory.

After that contract is closed, a bounded descriptor-to-region-array adapter still needs explicit array ownership, error/partial-initialization states and real source-origin-aware member loading. Fixed/dynamic NPC creation, remaining section consumers, script/entity callbacks and cleanup remain separate. None of the constructors, coordinate stores or eight-index assignments implies that a supplied-source miss was an original open failure or that missing grids contain zeroes. No complete world setup or live region membership is claimed here.
