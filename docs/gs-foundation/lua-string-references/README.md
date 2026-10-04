# Recovered string reference initialization

This fixed prefix continues at f99293 with the actual `_INPUT` string already on the stack. It saves that string, writes the actual returned reference ID into the original userdata payload, pushes and saves the original `_OUTPUT` string, and writes the second returned ID. It stops before f992cc starts preparing stdio arguments. No FILE pointer, standard stream, GC callback, or registered function body is created or executed.

The fixed original ELF SHA-256 is ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. The baseline is 7c1e76489768eea9e6166d75bf5bfe88806e2570; 619 complete source/evidence dependencies are pinned. The preceding nine-entry API keeps its f99293 boundary.

## Native order and actual ownership

The borrowed reference owner starts with the original four-row allocation, count1, free−1, and the original startup table in row0. That array owns96 raw bytes,96 knownness bytes, and32 bytes of actual table-reference slots. f8af60(1,1,24,0x7ffffffd) and f8af60(2,1,24,0x7ffffffd) both return the same allocation. The two branches are independently verified against the original XOR/count tests. There is no native reference-array allocation or growth during this fixed caller.

Each append still performs the original source stores:

1. f8653d publishes the same actual array at+98
2. f86557 charges source b0 by24
3. f86562 reads current count; f86568 saves the local return index; f86572 increments count
4. f8657c locates the actual destination array; f8659e rereads current top−1
5. f865a8 copies the first QWORD with unknown padding; f865af copies the second QWORD and the actual interned-string reference
6. f865b7 rereads the array; f865e7 writes the original−4 marker
7. f865ee rereads current top; f865f9 pops it; f865fc returns the saved actual index

The original caller writes the first returned ID at f9929c to payload+0. It reads1c1e068→1580787, pushes bytes5f4f555450555400 (`_OUTPUT\0`) using the existing string implementation, calls the same reference routine at f992c0, then writes its returned ID at f992c9 to payload+4. The existing `_INPUT\0` bytes are5f494e50555400 from1c1e060→1580780. IDs1 and2 follow from the actual count stores; they are not substituted by the caller.

The source word and reference copies share one located source. The later pop uses current top independently. Partial failure after the first word leaves any prior payload reference intact until the second word writes. Source b0/count/array publication and already copied bytes remain visible when a later read fails. A result is returned only after the actual pop. The−4 marker is stored as original data; this does not implement weak-reference processing or native GC.

String references live in a separately allocated four-element typed array owned by the same ReferenceRows object. Its32 bytes are budgeted before source publication. The existing table row remains a real table; new string rows are not exposed as table references. The strings themselves remain bucket-owned. Reference disposal drops its typed references and backing but does not release strings or subtract source b0.

Normal raw10000 output is count3/free−1, capacity4, top1, strings80, closures60, b0=171150. Rows1/2 refer to the actual `_INPUT`/`_OUTPUT` objects and have status−4; row0 keeps the original table; row3 is still source-unknown. Payload DWORDs are1,2,6,7. The fixed source charge increases92 (24+44+24). NEW tracked backing increases120:32 string-reference-slot bytes and88 raw/knownness bytes for `_OUTPUT`. ReferenceRows itself increases224→256 tracked bytes. CLR object headers and total runtime/native heap size are not measured.

## Compatibility and mixed rows

The old public reference-save method retains its table/nil input domain. Internal string saves only admit the proved same-array append domain, count1/2, capacity4, free−1. The existing public save/release paths reject a pending internal same-owner string operation before effects; negative release retains its original earlier no-effect fast path.

The original table-save growth path can subsequently encounter these mixed rows. Its existing allocator/copy/publication order remains intact, while the managed copy now also owns and copies the actual string-reference array. For the next table append, count3→4 rounds to8: new tracked backing512 bytes, old+new peak768, and source append charge24. Unknown bytes and spare rows remain unknown. Both table and string identities survive the copy; the old backing becomes invalid when the existing implementation releases it. A later free-list table overwrite clears the old string sidecar at the payload store, without freeing the bucket string. Nil still returns−1 and pops without modifying rows or source accounting.

Exactly three existing files have reversible deltas and full before copies: ReferenceRecords (typed metadata, copy/overwrite/release, accounting and pending admission), Userdata (partial declarations only), and UserdataLibraryRegistration (same-startup continuation proof). Two new production files implement the bounded string-save steps, fixed payload stores, and caller. ColdStorage accounting/disposal and the old producer/init bodies remain unchanged.

## Verification

The new suite checks the actual fixed chain, every24-byte row and16-byte payload, all11 save phases, source word/reference failure prefixes, actual top rereads, metadata/owner budgets, mixed table growth and dual-block budget edges, table overwrite/free-list reuse, nil behavior, and early/final disposal. The independent original-byte model checks source addresses, strings, growth decisions, per-byte knownness, source counters and returned IDs against managed vectors, including the mixed-growth results.

The bounded aggregate runs four old before/current suites: ReferenceRecords, ColdStartup, UserdataInitialization, and UserdataLibraryRegistration. It also runs the new suite through overridden and default project paths, checks exact reversible imports and source whitelists, and regenerates the ELF evidence. Historical nested matrices, Debug, and the full server build are not run by this stage.

From this staged root:

```bash
source /workspace/scratch/82170c2f696a/shared-game-dev-tools-recovery/env.sh
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
export GS_FOUNDATION_REPO="$PWD/../../target"
export GS_ELF="$PWD/../../analysis-inputs/SO2GameSvrD.decoder-verified.elf"
bash tests/GsFoundation.LuaStringReferences/run-tests.sh
```

The next real missing dependency is the stdin resource read at f992d3/f992da and the subsequent f992eb→f97815 call. The frozen acceptance summary records only the implemented prefix.

Final verification: 44 managed scenarios / 851 checks; 4,091 independent source/row/knownness checks across 11 outcome vectors, 11 phase snapshots and 5 mixed-row vectors; 26 exact compatibility checks; 15,317 prior nine-entry source-model checks. The final bounded aggregate completed 10 serial Release builds with 0 warnings / 0 errors and 11 original JSON outputs byte-identical across four before/current suites. One earlier short Release build and new-suite run also passed.
