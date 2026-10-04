# First stdio input binding

This candidate implements the first fixed initialization binding from f992cc through the return at f992f0. It borrows a real, explicitly created temporary input resource through a NEW typed host lease, builds the external userdata, grows the userdata bucket from one slot to two, assigns `_INPUT`, and performs the actual captured stack pop. The original GS and Lua code, FILE operations, and registered function bodies are never executed.

The baseline production sources are pinned to 10949494120078b8002107fa65d36751e01cf623. The published static contract is from 7af4816bb71655537ad0bda1f3b737970af4555c. Later Player documentation does not change these source bytes. `evidence/baseline-sources.json` pins each required source, test fixture, and prior contract with size, SHA-256, and Git blob SHA-1; no local recovery index or invented HEAD is required.

## Resource and address contract

`New_TemporaryInputOwner.NewCreateTemporaryInput(receiver)` creates a unique, empty temporary FileStream using CreateNew and DeleteOnClose. Only that owner holds the stream. The recovered initializer has no stream read, write, or close API. Creation and eventual cleanup are separate NEW host actions. No actual stdin, user file, OS descriptor, libc FILE structure, or unrelated process memory is accessed.

The same owner pins a real 24-byte identity array. A lease provides its actual address at offset zero or eight. The optional bit choice selects between real addresses inside this owned array to exercise both hash residues; it never supplies a numerical pointer. This mapped identity is explicitly NEW and is not the FileStream object address or a native FILE pointer. The existing control userdata separately pins its real 56-byte backing and uses the checked payload offset 40. No mapped address is placed into purported original pointer bytes. Source pointer observations remain typed, with unknown original bits.

The receiver and resource owner must match. Disposing the owner revokes acquisition and address access immediately. Its real stream and pin stay held until the final lease is released. The userdata holds its own lease; disposing a prefix only drops receipts. The bucket owner releases the userdata lease, while the actual host owner decides when to dispose the stream and unpin. Each source step and independent lookup hold the real host owner’s private gate while checking liveness, computing hashes, and applying that step’s writes. Host Dispose takes only this gate and never acquires a receiver lock. Reentrant calls use the same gate; there is no reverse lock order. The existing receiver/backing operations retain their exclusive, non-concurrent mutation contract. Historical numeric observations are never accepted as new hash inputs. Public numeric pointer arguments are absent.

This adapter changes the possible bucket topology: the original FILE value is unknown, so only the topology produced by the actual NEW mapped witnesses is claimed. Runtime tests create real owned resources and pins. The ELF evidence separately proves the original GOT → imported stdin variable → FILE* load sequence without reading that runtime pointer.

## Source sequence and boundary

The wrapper reads tag6 from the original control payload at +8. The producer captures the stack destination before lookup. Pointer lookup computes `uint32(pointer >> 3) & uint32(size - 1)`, compares the held payload identity before reading its tag, and checks the requested −1 wildcard only after the actual tag comparison.

On the first miss, a distinct 40-byte external header is allocated. Mark0, nextNULL, length0, tag0, and the external identity are written in source order. Source b0 increases by 37. The old head is linked, the new head published, and count becomes two while size remains one. The two-slot bucket is allocated and each slot cleared independently. Traversal saves each old next before rewriting it and visits external then control. Equal residues reverse that list to control → external; different residues place one object in each bucket.

The old bucket is released at f8ec6a. Old views become invalid there, before source b0+8, size2, and new pointer publication. The new bucket remains independently owned during this interval. Only after the resize returns does the external header become tag6. The captured stack slot receives the actual header; the type store and final increment reread the current stack top independently.

The existing string owner supplies the already interned `_INPUT` key. Context/tag lookup and pure key placement execute normally. The existing `foreach` closure moves from node44 to node18, predecessor22 is repaired, and firstfree becomes12. The TValue first word is copied before reading and replacing the typed payload reference. Only the actual second-word store clears a previous closure or string reference. The real captured pop returns top to one. The prefix stops at f992f0, before `_OUTPUT` setup.

The original explicit close and GC helpers remain static evidence only. They compare with the then-current standard FILE values. A matching standard pointer avoids fclose; explicit close returns1. Nonstandard explicit close retags7 before fclose, while the GC helper uses its separately proved close path. No such function body is implemented or executed here.

## Accounting and failure state

Tracked NEW backing counts are not CLR allocation sizes or the original GS heap size. Object headers, runtime internals, FileStream buffers, GCHandle table costs, and operating-system resource costs are not measured by this budget.

- External userdata: 40 raw bytes +40 knownness bytes +8 typed lease slot +8 actual owner-reference slot =96 additional tracked bytes
- Old userdata bucket: 8 raw bytes +8 typed head slot +1 knownness byte =17
- New userdata bucket: 16 raw bytes +16 typed head slots +2 knownness bytes =34; simultaneous tracked bucket peak is51
- Node userdata reference array: 64×8 =512 bytes, actually owned by the existing Nodes object
- Normal receiver-owned backing increase: 96 +(34−17) +512 =625 bytes
- Separate host identity array:24 bytes, held by the real host owner and reported separately
- Source b0 increase:37 +8 =45; raw10000 reaches171195

Budget failure before header allocation preserves only reached NEW lease/pin metadata. Bucket peak failure preserves the initialized tag0 header, linked head, count2, size1, and source37 charge. A later failure can retain both buckets, partially changed links, or a freed old bucket with the not-yet-published new bucket. Independent ownership, rather than a possibly broken source next chain, drives final cleanup. Revocation never fabricates source success or rolls back historical source b0/count fields.

A failed userdata payload read after a global first-word store keeps the old typed payload reference until disposal or a later authorized payload store. Existing string and both closure setter branches clear userdata references at that same payload store, including f92cdb via their existing common helper. Existing closure-only relocation rejects a userdata resident before its first relocation write. The fixed 32→64 rehash does not become a 64→128 rehash.

## Scope and reproduction

Exactly four existing files change; their complete before bytes and reversible patches are delivered. Four new production partials add the host owner/lease, external producer, node userdata value, and first-input orchestration. The old 31-entry, 35-entry, base tail, compatibility, userdata, nine-entry, and string-reference public entry domains retain their boundaries.

Source the approved SDK environment, then run the short new suite with `bash tests/GsFoundation.LuaStdioInput/run-new.sh`. For bounded before/current comparisons set `GS_FOUNDATION_REPO` to the verified source checkout, `GS_ELF` to the pinned decoded ELF, and run `python3 -B tests/GsFoundation.LuaStdioInput/run-aggregate.py`. Builds are serial Release with `-m:1`, shared compilation disabled, a 512MiB GC limit, and two logical processors. The aggregate runs the new suite, five directly affected old suites on before/current source-only trees, and an independent default-project build. Each new execution is independently checked against the ELF/model because real pin topology may differ across processes.

The Python model reads the ELF as bytes, verifies source pins/instructions/calls, reconstructs all64 global nodes from the actual registration tables, and checks every node byte/knownness plus the repeated bucket migration sequence. It does not load or execute the ELF.

Subsequent `_OUTPUT`, `_STDIN`, `_STDOUT`, `_STDERR`, their alias lookup, 2→4 userdata growth, 64→128 global rehash, GC registration, full VM execution, and library return remain outside this candidate. The frozen published static-contract deliverable and the target checkout remain unchanged.

## Recorded validation

Revision2 new and independent default-project executions each passed 62 scenarios /1594 checks. They cover real FileStream creation, pin stability across collection, same-bucket and different-bucket migration, both concurrent revocation orders without deadlock, logical versus physical lifetime, every producer failure phase, partial second-node migration, all existing mixed payload stores, and the exact first-input global/pop boundary.

Each execution independently passed 7981 ELF/source/64-node/35-phase checks. Exact source-scope and reversible-delta verification passed124 checks. Both revision2 serial Release builds reported zero warnings and zero errors. The previous candidate’s12 serial Release builds also passed; its five affected before/current suites returned 43/542, 60/846, 44/851, 41/1352, and143/7027 respectively; all15 emitted JSON files matched byte for byte. These old suites were not rerun in revision2 because the four shared source files remain byte-identical and the fixes are confined to the NEW allocation paths. Debug and a full main-server build were not run in this candidate; final integration compilation belongs to the receiving checkout.

For an independent receiving-checkout acceptance without repeating the old matrix: run the new suite with `run-new.sh`, prepare source-only before/current inputs with `prepare-variants.py`, run `verify-model.py` using the prepared before tree and the new suite’s `vectors.json`/`phases.json`, then run `verify-compatibility.py` against the receiving checkout. `prepare-variants.py` accepts only the exact before bytes or this candidate’s exact shared after bytes and never writes inside the supplied foundation tree.

## Revision2 allocation cleanup

Two NEW preparation failures are closed. Lease creation now succeeds before the checked borrow-count publication, so a failed lease allocation cannot leave an unowned borrow. After a lease is borrowed for the producer, control pinning, result allocation, and operation allocation all share one failure cleanup region. Only successful operation publication transfers the lease. A failure releases the unpublished lease and retains the control pin with its actual control owner until that owner disposes it.

A finite internal, one-shot fault selector throws managed OutOfMemoryException immediately before the three NEW lease/result/operation allocations. Five added scenarios check lease failure with zero or one existing borrow and all three producer preparation cuts. They verify unchanged source counters, no published operation or external userdata, retained control pin where reached, and final real resource/pin release. These are injected NEW managed allocation failures; no original allocator or original exception handler is executed.

Use `run-revision.py` with the same GS_FOUNDATION_REPO, GS_ELF, and verified SDK environment for the focused two-build revision validation. The original43-file candidate remains intact in its separate frozen staging directory. `previous-candidate-acceptance.json` and `previous-candidate-build-results.txt` retain its validation provenance; current evidence files describe revision2.
