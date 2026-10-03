# Original region coordinate and packed-identifier assignment

This additive revision makes the existing held `Recovered_RegionConstructionState` execute the complete normal function at `0x6cde00`. It writes the eleven original DWORDs, returns the original integer 1, and preserves every other byte observation and all six actual list objects. It also exposes the caller's finite slot arithmetic and its separate four-byte index store. There is no full world-setup wrapper.

Original input: statically decoded `SO2GameSvrD.decoder-verified.elf`, 26,589,960 bytes, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. [Exact bytes](evidence/elf-witness.json) and [selected instructions](evidence/selected-instructions.asm) cover the complete assignment and the actual caller. The original ELF, allocator, libraries and scripts were never run. There are no package, Unity or worlddb inputs to this slice.

## Finite assignment, including overflow

`0x6cde00..0x6cdf43` takes the region object in RDI and two 32-bit integers in ESI/EDX. It contains no external call or conditional branch. Define `pack(x,y) = (low16(y) << 16) | low16(x)`, with a 32-bit unsigned result. The exact store order is:

| Store address | Field offset | Value |
| --- | --- | --- |
| `0x6cde22` | `+4` | `pack(X,Y)` |
| `0x6cde31` | `+0x168` | low32 of `X << 9` |
| `0x6cde43` | `+0x16c` | low32 of `Y << 10` |
| `0x6cde60` | `+0x148` | `pack(X,Y+1)` |
| `0x6cde80` | `+0x14c` | `pack(X-1,Y+1)` |
| `0x6cde9d` | `+0x150` | `pack(X-1,Y)` |
| `0x6cdebd` | `+0x154` | `pack(X-1,Y-1)` |
| `0x6cdeda` | `+0x158` | `pack(X,Y-1)` |
| `0x6cdefa` | `+0x15c` | `pack(X+1,Y-1)` |
| `0x6cdf17` | `+0x160` | `pack(X+1,Y)` |
| `0x6cdf37` | `+0x164` | `pack(X+1,Y+1)` |

It then executes `mov eax,1; leave; ret` at `0x6cdf3d`. Increment, decrement and origin shifts operate in 32-bit registers. They wrap modulo 2^32; packing subsequently keeps only the low 16 bits of each coordinate. Origins use the full 32-bit input before the shift, not the already-truncated packed halves. For example, X=65,536 produces a zero packed X half but origin bits 33,554,432. Negative and extreme inputs are supported by this finite arithmetic reference without fabricating a native pointer or accessing an array.

The managed method is `Recovered_AssignCoordinatesAt6cde00(int regionX, int regionY)`. Only its 44 written bytes acquire `CoordinateAssignmentWrite` provenance. The six list objects, their sentinels, existing members and links retain identity. Barrier, MapTrap, activation, neighbor-index fields and untouched padding retain their prior values and knownness. In particular, this function does not initialize unknown Barrier, reset runtime grids, or assign DWORD `+0`.

The original method name and region class name are not exported. Method/type naming remains `Recovered` plus an exact address. `+4` is the proved packed coordinate identifier; it is not inferred to be a map ID, template ID or native entity ID.

## Actual world-setup caller and parameter meanings

At `0x6da825..0x6da8a0`, the four-value `MAIN/rect` result supplies world `+0x2c = left`, `+0x30 = top`, `+0x20 = right-left+1`, and `+0x24 = bottom-top+1`. These are the previously recovered inclusive region-coordinate bounds. Both strings and the relevant stores are included in byte verification.

The setup loop keeps its outer row at stack local `-0x44` and inner column at `-0x48`; the gates at `0x6dac07..0x6dac39` compare them with width/height. It performs:

1. Call `0xf55fa3` at `0x6daa19` using the current map path
2. Compute `index = low32(width * row + column)` at `0x6daa1e..0x6daa2f`
3. Compute `X = low32(left + column)` and `Y = low32(top + row)`; sign-extend index to 64 bits for the array displacement `index * 0x1f88`
4. Call the assignment at `0x6daa6f`
5. If its return is nonzero, call the separately recovered reset at `0x6daa9b`, then write the computed index into region DWORD `+0` at `0x6daabd`
6. Run the separate eight-neighbor packed-ID to array-index loop

The finite arithmetic is available as `Recovered_CalculateSlotAt6daa1e(widthAt20,leftAt2c,topAt30,columnAtLocal48,rowAtLocal44)`. It requires explicit raw source-field inputs and returns the two assignment parameters, signed 32-bit index bits, and signed relative byte displacement. It does not validate a descriptor, allocate an array, create a pointer or authorize array access. Its raw overflow behavior is tested independently; a future allocating adapter must impose explicitly NEW bounds before using it.

`Recovered_StoreArrayIndexAt6daabd(int indexBits)` implements only that exact four-byte store, with distinct `ArrayIndexAssignmentWrite` provenance. It does not call assignment/reset or claim that the preceding world operations ran. Thus `+0` is supported here as the array-slot value at this particular source assignment; the module does not extrapolate every use of the field.

The early `0xf55fa3` has global path-prefix writes and is not called or represented by a success stub in this module. The finite arithmetic method begins after that call has returned; callers must not treat it as completion of the surrounding world function. Assignment and index store are callable independently so their effects and ordering remain explicit.

## Packed neighbors are distinct from neighbor array indices

The eight DWORDs at `+0x148..+0x167` are packed neighboring coordinate identifiers in the order shown above. The following source loop `0x6daacb..0x6dac01` reads them and writes a different eight-DWORD array at `+0x128..+0x147`:

- Extract each packed half, subtract world left/top with 16-bit subtraction, then interpret each delta as signed16
- If either delta is negative, or signed column delta >= width, or signed row delta >= height, store DWORD -1
- Otherwise store low32 of `signedRowDelta * width + signedColumnDelta`

These are integer array indices, not pointers. The old RegionConstruction README's phrase “neighboring pointers/coordinates” was inaccurate and is explicitly corrected to raw coordinate/adjacency fields. Constructor zeros in this array do not mean null pointers or prove connected neighbors. This revision does not execute the conversion loop; after assignment those fields still retain their previous constructor/observed state. No world-neighbor readiness flag is introduced.

## Preservation and revision history

The previous commit is `fda3dafcbf225ef947d335751227bd5cca9187cf`. Only two existing files change: the held-state source and its README. [Before/after hashes](evidence/changed-file-baseline.json) identify both. The enum adds two provenance values at the end, preserving all prior numeric values. Existing constructor, reset and query implementations are unchanged. Their test files are copied byte-for-byte into a runtime dependency tree and executed against this revised class.

The earlier `docs/gs-foundation/region-construction/SHA256SUMS` remains the immutable historical freeze for the previous revision. It is deliberately not rewritten. This slice's new manifest supersedes the two changed entries for the current revision; checks of the historical manifest against those two current files naturally report that they changed. All other dependency/regression hashes are fixed separately in [dependency-baseline.json](evidence/dependency-baseline.json).

## Tests and running them

The production project remains `server/GS/RegionConstruction/GsFoundation.RegionConstruction.csproj`; there is no duplicate detached-only region implementation. New tests live under `tests/GsFoundation.RegionPlacement`. Set `GS_ELF` to the fixed read-only ELF. In isolated staging, set `GS_FOUNDATION_REPO` to the source repository and run `bash tests/GsFoundation.RegionPlacement/run-tests.sh`.

The runner recognizes only the recorded before/after revisions, copies unchanged dependencies and regression tests under local runtime, then overlays the exact revised held-state source. It builds and runs the new suite and the unchanged prior suite. SDK outputs and generated reports stay under `runtime/gs-foundation/region-placement`; it never builds into the read-only input repository. Frozen evidence is not overwritten.

Acceptance: both Release builds have zero warnings/errors. **14 new scenarios / 178,724 assertions** pass, including complete 8,072-byte preservation, existing-member identity, low16/shift32 differences, signed extrema, 10,000 full-width coordinate pairs and 10,000 raw caller-input cases checked with BigInteger. **The unchanged prior suite passes 20 scenarios / 930,394 assertions**, plus its 72 independent checks. The prior count increases by 23 because its reflection-based no-native-import assertion visits the newly added methods and result-record members; the test source hash is unchanged. New independent verification passes **107 checks**: 49 original-byte/call checks, 16 unchanged dependency/regression hashes, four old/new revision checks and 38 independent Python arithmetic/whole-state vectors. See [acceptance-summary.json](evidence/acceptance-summary.json).

## Remaining boundary before a descriptor can initialize a region array

The complete finite assignment is now available on an actual held region. A descriptor-to-array initializer still needs a separate bounded ownership/array-lifetime adapter, the packed-neighbor-to-index conversion, explicit integration of the original file-path context, and well-defined partial-initialization/error states. Source code creates the region array before its later member-loading loop, but this static observation does not prove any runtime array or missing-file region was constructed here.

At `0x6dacdc`, later setup calls `0x6cdf44` for each region's member loading; at `0x6dad33` it invokes the separate `0x6db5c2` random-NPC path. The existing descriptor and grid parsers do not execute fixed-NPC creation, remaining section consumers, dynamic spawns, script bindings, memberships or callbacks. Those boundaries are not covered by the assignment's return1. PAK absence still does not establish open failure or zero grids. Array/world readiness, native allocator behavior, lifecycle cleanup and live gameplay were not implemented or tested by this slice.
