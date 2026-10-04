# GS host library fixed registration at 1c1e080

This stage continues the same actual receiver after the base opener has returned. Host `f67f8c` reaches `f993bb`, which calls the already recovered registration function `f9fb53` with the original table `1c1e080` and count 11. Each entry creates a real zero-upvalue closure, interns its actual name, executes context/tag dispatch and global assignment, then pops. The stage stops before `f991cc -> f869de(16)`, the first userdata producer in the following setup.

The names below denote fixed symbolic function identities. No function body is executable through this representation. In particular, registration does not execute commands, terminate a process, read environment variables, generate filenames, or operate filesystem objects. No library name is inferred from nearby symbol labels. No userdata, placeholder handle, native pointer, or standard stream is created by this stage.

| Index | Original name | Function address | Source value slot |
| ---: | --- | --- | ---: |
| 0 | _ERRORMESSAGE | f98d65 | 6 |
| 1 | clock | f9887e | 50 |
| 2 | date | f98ad8 | 49, later moved to 37 |
| 3 | debug | f98cb1 | 48 |
| 4 | execute | f98725 | 46 |
| 5 | exit | f98c7a | 60 |
| 6 | getenv | f9883b | 51 |
| 7 | remove | f98766 | 15 |
| 8 | rename | f987a8 | 4 |
| 9 | setlocale | f98bce | 26 |
| 10 | tmpname | f9880c | 49 |

The ELF witness records every exact 16-byte record, name pointer, NUL-terminated name byte string, and function pointer. It also includes the actual fixed-count caller and reused loop. The source input SHA-256 remains `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

## Fixed source effects and ownership

`f9fb8f` passes nup 0 to `f85b35`. The new fixed producer follows the existing exact 32-byte allocation, next/root/mark/count publication, 32-byte source charge, top-minus-zero store, stack payload/type stores and top advance. The fixed function identity and kind are written only after the inner push returns normally. The old zero-upvalue `Capture` identity set is unchanged; a new dedicated global-copy layer admits only this original eleven-entry family. All previous entry points retain their behavior and stop boundaries.

Entry 0 finds the same already-interned `_ERRORMESSAGE` object, reads the actual existing tag 5 and null method slot, and uses the source direct copy at `f92cd4/f92cdb`. The previous base error-message closure remains owned. There is no new string or key placement for this replacement. The global copy validates the actual new closure at the second-word read, preserving the already-copied first word and old payload if that reference is unavailable.

The remaining entries reuse actual pure key placement. `clock`, `date`, `debug`, and `execute` insert real collision links. `exit` moves `foreach` from node 60 to 44, repairing predecessor 22; `getenv` moves `curpack` from 51 to 43, repairing predecessor 9; `tmpname` moves the actual newly registered `date` closure from 49 to 37, repairing predecessor 11. Each movement uses the existing five-word raw/knownness/reference copy and source firstfree scan. `_VERSION` remains a string value, and all four previously registered one-upvalue closures keep their object and string-upvalue identities.

At entry 6, `getenv` is the 65th unique string. Its actual insertion and source charge precede the existing string-bucket resize from 64 to 128. A growth failure retains that string and the already-pushed closure, keeps the bucket at 64, and stops before context lookup, node insertion, or pop. The pending resize remains owned until actual bucket-owner cleanup.

For startup argument 10000, successful registration yields strings 69, held closures 51, top 0, Nodes 64, firstfree 34, string buckets 128, and `b0=169883`. Source growth from the previous boundary is `11*32 + 429 + 512 = 1293`. The tracked NEW backing increase is `11*64 + 2*429 + 64*17 = 2650`: actual closure raw/knownness, string raw/knownness, and the string bucket's raw/reference/known-slot backing. It is not total CLR allocation or original GS heap size. Object headers, diagnostic receipts, JIT/runtime costs, and other unmeasured overhead are excluded.

The existing userdata bucket still has size 1/count 0, and the tag-table last index is still 5. The registration loop returns at `f9fbc0`, followed by entering `f991b3`; this wrapper has not returned. The next real dependency is a 16-byte userdata payload with distinct allocation, source accounting, typed ownership, and stack representation. Subsequent userdata upvalues, string reference-record storage, and real standard-stream bindings are separate work.

## Scope and verification

Only `Recovered_StartupClosure.cs` (append eleven symbolic identities) and `Recovered_BaseCompatibility.cs` (same-receiver completed-base borrow check) are shared deltas. Their full before bytes and exact reversible replacements are pinned. The new sources are `Recovered_HostLibraryClosure.cs` and `Recovered_HostLibraryRegistration.cs`. Neither target nor prior frozen stages are modified by this stage.

Tests use real cold, 35-entry, string-tail, and four-entry base producers. They verify normal raw arguments 0/1/10000; all eleven closure/key/value receipts; retained old error closures; three real relocations; every closure/string count boundary; mixed 32/48-byte closure backing limits; existing node/link budgets; failed and successful string growth at the tracked peak 8925/8926 boundary; net string backing limits 7837/7838; unavailable second-word references; repeated duplicate-key replacement; old Capture rejection; and actual early/final owner cleanup. Prefix disposal drops receipts only.

The independent source model reconstructs the preceding base graph, then all eleven actual records, and checks every one of the 64 slots, closure identity ordinals, upvalues, source accounting, firstfree, bucket growth and each partial registration receipt. Exact compatibility checks reject changed, mixed, extra or missing payload files. A bounded before/current matrix compares existing suite JSON outputs byte-for-byte. It does not recursively run historical matrices or execute original GS/Lua.

From the stage root, after obtaining the serial build window:

```sh
source /workspace/scratch/82170c2f696a/shared-game-dev-tools-recovery/env.sh
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
export GS_FOUNDATION_REPO="$PWD/../../target"
export GS_ELF="$PWD/../../analysis-inputs/SO2GameSvrD.decoder-verified.elf"
sha256sum -c docs/gs-foundation/lua-host-library-registration/SHA256SUMS
bash tests/GsFoundation.LuaHostLibraryRegistration/run-tests.sh
```

Final staged acceptance: 54 managed scenarios / 562 checks; 24,897 independent source/64-slot/identity checks across 40 vectors; 23 exact compatibility checks; 12 clean Release builds. Five affected before/current suites produced 12 byte-identical JSON outputs. The prior base-compatibility source model also passed its 11,552 checks against the exact before sources. This stage ran no Debug or full-server build.
