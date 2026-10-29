# Related16 map read — NEW20261029 cold recovery

Source complete4F2D44(87B)+4E6812(180B). Four wrapperFDEs37/26/34/21B pinned;19 paired complete reachable mapFDEs/798B prove equivalence with published signed-map source. No duplicate tree port. Actual C# map sources are exact copies; source proof verifies original ELF, fullFDE/disassembly, entire callgraph equivalence and published source equality. No original GS/emulator execution.

Constructor writesWORD0/2/4/6, BYTE8, WORD A/C/E; padding9 untouched. Read function calls constructor on explicit live16B scratch image, actualFind(related+87260,key), then Clear16, End, iterator difference. Hit fetches pair+4 QWORD FIRST, pair+C QWORD SECOND; returns two machine words. Miss reads local QWORD0 THEN8 after clear. All use one identical raw memory backing; no independently copied pseudo-object.

`Clear16` is the known final-byte semantics of original libc memset(local,0,16), NOT a recovery of its internal implementation/write widths/atomicity. Tests observe the boundary before/after operation only. Unknown allocator/lifecycle/related identity/live scratch lifetime remain caller requirements. Scratch is not silently allocated or aliasing some different C# image. Missing backing fails, not defaults to actual map miss. Pointer arithmetic wraps64. Related object type/Unity mapping is not inferred from field offsets.

15 cold authored tests: exact constructor widths/order/padding; missing scratch; real empty/signed-key tree; negative miss; missing map beforeclear; payload missing first/second; fresh second payload;Find-time scratch mutation then clear; captured iterator despite clear-time root change;miss local freshread;wrapped constructor/map;two related managers on same memory. Payload startsnode+24, spans16B: do not apply Slot5D7476 integer-value semantics. C# build/run pending, no PASS assertion yet.

Partial boundaries: this closes two direct source-local callees, not completeTiming6AA83C, originalFP/timebase, casting or productionAI.18f does not establish18Hz. Real GS→modern storage bridge remains required. The prior16/66146 and15/132625 author-pass packages remain untouched.

`python3 verify_source.py` uses the recovered generation's original ELF and published source roots; pure C# project is package-relative and does not need ELF. Empty NuGet source and ancestor imports disabled. Explicit source graph verification uses only static readelf/objdump and writes no frozen files.
