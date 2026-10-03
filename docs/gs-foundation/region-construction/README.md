# Original region normal construction and separate reset

The complete normal constructor at `0x6cdbfc` and the separate reset at `0x6cdd74` are executable here as bounded managed state operations. The constructor owns six real list objects from the published IntrusiveLists module. It proves zero MapTrap state but **does not initialize Barrier**. This distinction remains visible in every query and snapshot API.

Original input: the statically decoded `SO2GameSvrD.decoder-verified.elf`, 26,589,960 bytes, SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. [Exact bytes](evidence/elf-witness.json), [selected instructions](evidence/selected-instructions.asm), and [frozen dependencies](evidence/dependency-baseline.json) are verified independently. No original executable, native library or script was run. No package, worlddb input or derived client map was read by this slice.

## Complete source closure

`0x6cdbfc..0x6cdd72` contains six calls to the previously recovered constructor `0x4b9cfa` and six calls to the actual `memset` import at PLT `0x44b268`. It has no unresolved normal callee. The list closure already proves two KNode constructors and inner links for each container. The memset import identity is checked against its ELF relocation, not inferred solely from disassembly text.

Neither this constructor, reset, nor activation getter has an exact exported method symbol. `Recovered_RegionConstructionState` and address-suffixed methods are descriptive managed names. No original `KRegion` class identity is claimed. Nearest unrelated symbols plus offsets are omitted from the selected disassembly.

The original allocated array calls the constructor at `0x6da949` and advances its element pointer by `0x1f88` at `0x6da94e`. The managed observed extent is consequently 8,072 bytes. Allocation, destruction, whole-map initialization and exception cleanup of that array are not implemented.

The normal constructor's complete order is:

1. Construct six distinct dual-sentinel lists at `+8`, `+0x38`, `+0x68`, `+0x98`, `+0xc8`, `+0xf8`, in that order
2. Write DWORD `+0 = -1`, then DWORD `+4 = -1`
3. Write DWORDs `+0x1f80`, `+0x1f70`, `+0x1f74`, `+0x1f78` to zero, in that order
4. Clear `+0x128` for `0x20` bytes
5. Clear `+0x1170`, `+0x1370`, `+0x1570` for `0x200` bytes each
6. Clear `+0x1770` for `0x800` bytes
7. Write DWORD `+0x1f7c` to zero
8. Clear MapTrap `+0x970` for `0x800` bytes, then return

The extent partitions exactly into **5,692 numeric bytes written**, **288 bytes represented by typed list-node slots**, and **2,092 untouched bytes**. The untouched intervals are `+0x148..+0x16f` (40 bytes), Barrier `+0x170..+0x96f` (2,048 bytes), and tail `+0x1f84..+0x1f87` (4 bytes). Untouched means no write in this constructor closure, not a claim about allocator contents.

## Held state, membership and knownness

`Recovered_ConstructAt6cdbfc()` creates a new owned state and six independently mutable list objects. Their twelve sentinels have distinct object identities. Every list begins empty, with head.next = tail, tail.previous = head, and both outer links null. Raw native pointers and vtable integers are never fabricated. The 288 node-slot bytes are explicitly tagged `TypedNodeSlot`, with their real relationships exposed through the six list properties.

The remaining storage has per-byte evidence: Unknown, ExplicitPreconstructorObservation, ConstructorWrite, ResetWrite or ExplicitGridLoadDecision. `ReadByteObservation` returns null for unobserved bytes and typed node slots. Managed zero-filled backing arrays do not count as source observations. `TryReadUInt32` refuses a value if any of its four bytes lack a numeric observation. Copies of observation arrays are owned by the caller.

`Recovered_ConstructWithObservedStorageAt6cdbfc` accepts exactly `0x1f88` explicitly observed preconstructor bytes, copies them, and performs the same source construction. It preserves all untouched numeric observations and overrides every proved write. It does not import pointers from the supplied bytes; the constructor replaces its node slots with freshly constructed typed nodes. This is a NEW observation interface, not a native parameter or an assumption that allocator storage was zero.

Only `+0x1f80` receives the semantic alias Activation: getter `0x69b9ec` reads this DWORD, and world code `0x6d97ca..0x6d97d6` tests its result for nonzero before updating the region. The four neighboring tail words retain offsets; they do not inherit that name. No activation setter or heartbeat is introduced.

The six list categories are already documented by the published Lifecycle evidence: primary NPC, secondary NPC, object, Missle, player, and an unknown category, respectively. Here they remain `ListAt08` through `ListAtF8`. Linking a generic node demonstrates owned list state, not a completed game-entity registration: native region membership has additional counters, node payloads and entity-side operations outside this constructor. No callbacks or destruction stubs are supplied.

## Separate reset, with its own exact effects

`0x6cdd74..0x6cddff` calls four memsets, then writes one DWORD:

- Clear `+0x1170`, `+0x1370`, `+0x1570`, each `0x200` bytes
- Clear `+0x1770`, `0x800` bytes
- Set DWORD `+0x1f7c` to zero

It writes exactly **3,588 bytes**. It preserves the lists and their members, Barrier, MapTrap, the raw coordinate/adjacency fields, Activation and every other tail word. It is not a full reset or destruction operation. The constructor ends before this entry and does not call it; `Recovered_ResetAt6cdd74()` is therefore a separate callable operation.

For meaningful dirty-input verification, `Recovered_CopyAndResetObservedStorageAt6cdd74` takes a complete explicitly observed storage block and returns an owned copy with only those writes applied. All other bytes are preserved opaquely. That projection does not import node objects or treat copied pointer-sized bytes as usable references. Wrong-sized inputs fail before a result is published, and input storage is never modified.

Original world setup calls coordinate assignment `0x6cde00` at `0x6daa6f`, then this reset at `0x6daa9b`, then assigns the region array index through DWORD `+0` at `0x6daabd`. Those surrounding operations are distinct from normal construction. Coordinate packing, neighbor wiring, member loading, world scheduling and array lifecycle remain outside this slice.

## Query and explicit loader-decision composition

The existing RegionGrid component proves the two 512-DWORD planes and their query semantics. This module references the frozen project rather than duplicating its triangle arithmetic. `QueryKnownStaticBarrier` returns null for unknown Barrier input. An unsafe cell index receives the same explicit managed rejection used by RegionGrid. `ReadKnownMapTrap` returns the proved value of an in-range cell; the original out-of-range return zero is preserved without reading a cell.

Fresh construction consequently permits a MapTrap-zero observation while a complete `Recovered_RegionGridSnapshot` remains unavailable. `TryCopyGridSnapshot` returns a new immutable snapshot only after both full planes are known. This does not infer that any region member file exists or that an actual server constructed a region from a particular map.

`ApplyExplicitGridDecision` is a NEW composition adapter requiring an explicitly supplied frozen RegionGrid LoadDecision. It does not perform a lookup, infer an open failure, or construct a decision from a package miss. It prepares the complete projection and copies before mutating held state. Per-plane Retain preserves both values and their evidence; Clear/Replace writes receive ExplicitGridLoadDecision evidence.

When a decision entirely overwrites an unknown plane, it may use a reported irrelevant managed placeholder for that plane in RegionGrid's concrete prior API. The placeholder is never exposed as original constructor state. For a real explicitly created fresh state, a short present file's Clear Barrier / Retain MapTrap decision is completely supported: its MapTrap prior is the constructor's proved zero, and the unknown Barrier prior is irrelevant.

**Unknown Retain boundary:** the general admission helper returns `NewUnsupportedUnknownRetainedMapTrap` for Clear Barrier / Retain unknown MapTrap. This is a managed adapter refusal, not a native return or a claim that the original loader made no writes. The original decision still describes a Barrier clear. The concrete-prior RegionGrid API cannot project a retained unknown plane without an observation; this adapter does not supply a fictitious zero or claim full source equivalence for that case. Its normal fresh-state factory always establishes known MapTrap, so it does not create that unknown-MapTrap case. The helper tests the unsupported boundary explicitly for future callers. A retained unknown Barrier is guarded in the same way, although current published decisions never request Barrier Retain.

A PAK-member miss alone remains an unobserved supplied source. It does not call a constructor, imply MapTrap zero, invoke `ObserveOpenFailure`, or establish clear Barrier. Only an explicit fresh region object can provide the construction evidence described here. No absent original map members are turned into these objects by this module.

## API, budget and verification

Project: `server/GS/RegionConstruction/GsFoundation.RegionConstruction.csproj`  
Namespace: `Jianxia2.Server.GS.RegionConstruction`

Each region owns one 8,072-byte backing array, one 8,072-entry evidence array, six list objects and twelve initial sentinel nodes. Observation and grid copies have fixed bounded sizes. This describes allocations, not exact CLR heap overhead. The six lists retain their explicitly NEW per-list member budgets; no world array or unbounded entity pool is allocated. The API is single-threaded or caller-synchronized.

Set `GS_ELF` to the fixed original read-only ELF. In isolated staging, also set `GS_FOUNDATION_REPO` to the repository containing the ten frozen dependencies. Run `bash tests/GsFoundation.RegionConstruction/run-tests.sh`. The runner verifies those hashes and copies only those sources/projects under local `runtime` before building; it does not write dependency outputs into the source repository. SDK obj/bin paths are set before SDK props. All test outputs go under `runtime/gs-foundation/region-construction/acceptance`; frozen evidence is not overwritten.

Final acceptance: Release **zero warnings/errors**, **20 scenarios / 930,371 assertions**. Tests check the entire constructor extent, 64 explicitly observed initial-storage patterns, six distinct children, unknown Barrier versus known MapTrap, owned snapshots, exact reset effects over 32 dirty patterns, list/member preservation, source query boundaries, short/full loader-decision composition, rejected sizes/offsets, unknown Retain admission and the absence of native/scheduler/destructor dependencies. Independent verification passes **72 checks**: 44 original-byte/import/call checks, ten unchanged dependency hashes and 18 Python write-set hash vectors. See the [compact acceptance summary](evidence/acceptance-summary.json).

These are constructor/reset and explicit state-query results. Original GS execution, live region loading, NPC creation, membership lifecycle, heartbeat, callbacks, virtual cleanup and a running world were not tested or claimed.

## Additive placement revision

The subsequent [RegionPlacement slice](../region-placement/README.md) adds the complete `0x6cde00` coordinate/packed-identifier assignment, pure caller slot arithmetic, and the isolated `0x6daabd` index store on this held state. It appends distinct CoordinateAssignmentWrite and ArrayIndexAssignmentWrite provenance. Existing constructor/reset tests and behavior remain unchanged; this document's earlier acceptance counts describe that original slice.

Evidence correction: the reset paragraph previously said “neighboring pointers/coordinates.” The original caller at `0x6daacb..0x6dac01` actually writes eight DWORD neighbor array indices at `+0x128..+0x147`; their constructor-zero state does not establish null pointers. The wording now says raw coordinate/adjacency fields. Packed neighbor identifiers at `+0x148..+0x167` and indices at `+0x128..+0x147` are distinct. The new slice records old/new hashes for this README and the additive source change; the previous frozen SHA256SUMS is not silently rewritten.

## Additive observed member-plane operations

The independently recovered member-loading stage adds three address-named held-state operations: the short-positive-file Barrier clear at 0x6ce05c, Barrier helper 0x6ce2e8, and MapTrap helper 0x6ce362 over explicit complete-read observations. `MemberLoaderWrite` records this separate numerical provenance. MapTrap's initial clear and previously completed runs remain committed if a later read is outside that explicit observation domain. Existing constructor/reset/placement/neighbor operations are unchanged.

These methods do not open or release a native file, resolve package absence as open failure, or execute NPC/object/script callbacks. Source-ordered composition and its first unresolved callback/release boundary are documented in [Region member loading](../region-member-loading/README.md). The new stage carries exact before/after hashes; earlier stage manifests retain their historical meaning.
