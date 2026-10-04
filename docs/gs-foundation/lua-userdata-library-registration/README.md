# Recovered userdata-upvalue registration prefix

This fragment continues the actual successful userdata/tag prefix at f99210. It performs all nine original table entries at 1c1e140, pushes the original `_INPUT\0` string, and stops before f99293 calls f86477(1). It does not claim the containing library returned, save a string reference, access a standard stream, install a GC method, or execute any registered function.

The fixed ELF is SO2GameSvrD.decoder-verified.elf, SHA-256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf. The source baseline is c280b8c8db0797e17be19f9e258ee2b8d25492c1. `evidence/dependency-baseline.json` pins 586 complete source/evidence files. No original/native/Lua program is run.

## Actual data and order

| Entry | Name bytes before NUL | Function identity | Actual destination |
|---|---|---|---|
| 0 | appendto | f97c97 | 43 |
| 1 | closefile | f97973 | 31 |
| 2 | flush | f9867e | 29 |
| 3 | openfile | f97a65 | 28 |
| 4 | read | f98157 | 5 |
| 5 | readfrom | f97c4b | 25 |
| 6 | seek | f9855b | 53 |
| 7 | write | f983fa | 13 |
| 8 | writeto | f97c71 | 21 |

The caller copies the original control userdata on each iteration. f85379 captures the destination before f84bcc(-1) reads the current top and resolves the source. f85390 copies the first QWORD, including source-unknown padding; f85397 copies the second QWORD and the actual header reference. The second store clears any prior table, closure, or string reference. The limit check follows both writes; f853cf advances current top only on the normal path. Captured destination, located source, and final current top are distinct observations.

Each nup1 closure owns real byte[48], byte[48] knownness, and one separate userdata reference slot. Allocation is followed by next at f89d29, root publication at f89d35, self mark at f89d41, count1 at f89d4e, and source b0+48 at f89d68. f923ef consumes one stack cell. f9241e and f92426 copy the two words from the SAME located source; f92426 does not relocate that source by rereading top. The stack payload and type stores do independently reread top. Function and kind are written only after normal stack-limit return and final top advance.

All nine upvalues identify the SAME Recovered_UserdataAtF8eece header held by the original bucket owner. They never hold its interior payload view. The userdata header tag stays0; payload+8/+12 retain6/7; payload+0..7 remain unknown. The original cell0 remains type0 throughout the loop. The real global setter captures top2, interns the actual key, performs context0/tag lookup, places the key, copies the closure value, then pops once to top1.

Existing key placement performs two actual full-node moves: curpack43→34 with predecessor9, and settagmethod53→23 with predecessor6. All old raw words, knownness, links, and closure identities remain governed by the existing relocation implementation. There is no node or string-bucket growth in this fixed path. At the end, f99282 uses the existing string push for bytes5f494e50555400 from1580780, loading its original pointer from1c1e060. The next actual missing operation is f99293→f86477(1), whose existing finite implementation supports table/nil inputs only.

For raw10000 the successful stop has strings79, closures60, top2, 59 global keys, Nodes64, firstfree18, string buckets128, userdata size1/count1, b0=171058. From the preceding userdata boundary source b0 increases866 (nine48-byte closures plus434 bytes of interned strings). NEW tracked backing increases1804:936 bytes across the nine closures and868 raw/knownness string bytes. These are held backing/reference-slot budget charges; CLR object headers, runtime metadata, and total managed/native heap cost are not measured. No extra userdata body or stack reference array is allocated by this prefix.

## Fixed shared scope

Exactly three existing source files change, with full before files and reversible deltas:

- Recovered_StartupClosure.cs: append the nine fixed symbolic identities and account/release the separately owned userdata-upvalue reference slot
- Recovered_OneUpvalueClosure.cs: the old string observer returns unknown when no string reference backing exists; its actual string path remains unchanged
- Recovered_UserdataInitialization.cs: an internal proof requires the same startup and completed prior prefix

Two new production files hold the finite userdata-copy/upvalue behavior and its nine-entry caller. Existing nup0/Capture APIs and old31/35/tail/compatibility/host/userdata stop boundaries remain unchanged. No arbitrary function identity, general upvalue count, executable callback, or native pointer is accepted.

Internal step receipts expose testable partial effects without introducing a public pause/resume API. Failure after a first-word copy retains the old payload reference until the actual second-word store. A published closure stays on its real owner chain if a later source read or limit check stops. NEW prefix disposal drops receipts only; closure disposal releases its own raw/knownness/reference backing without freeing bucket userdata. Final aggregate disposal releases the real stack, nodes, strings, closures, userdata, and context. This is the existing managed ownership adaptation and makes no claim about native GC callbacks, source charge subtraction, or original GC unlinking.

## Verification

The managed suite covers the complete chain, actual node and upvalue identities, closure/string/metadata budget edges, mixed payload overwrites, captured versus reread stack positions, partial word/reference failures, stack-limit failures, and disposal at each internal copy/closure phase. The independent ELF model verifies original names/functions/instructions, all64 table slots and closure identity ordinals, and every byte/knownness position in the staged48-byte closures.

The final bounded aggregate runs only five affected before/current suites: StartupClosure, BaseCompatibility, HostLibraryRegistration, UserdataInitialization, and ColdStartup. It also regenerates source evidence and checks exact before/after import, source whitelist, and reversible deltas. It does not recursively rerun historical matrices or claim a full server build.

From this staged root, using a currently verified before or reviewed after target:

```bash
source /workspace/scratch/82170c2f696a/shared-game-dev-tools-recovery/env.sh
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
export GS_FOUNDATION_REPO="$PWD/../../target"
export GS_ELF="$PWD/../../analysis-inputs/SO2GameSvrD.decoder-verified.elf"
bash tests/GsFoundation.LuaUserdataLibraryRegistration/run-tests.sh
```

Final measured results and the frozen delivery whitelist are recorded in `evidence/acceptance-summary.json` and `evidence/delivery-manifest.json`.

Final verification:60 managed scenarios/846 checks;15,317 independent source/graph/knownness checks across19 outcome vectors and19 phase snapshots;26 exact compatibility checks;1,560 prior userdata source-model checks. The bounded final aggregate completed12 serial Release builds with0 warnings/0 errors and11 original JSON outputs byte-identical across the five before/current suites. One earlier short Release build/new-suite run also passed. No Debug or full-server build was run by this stage.
