# Exact exported Lua hook-word setters

This independent component implements the three complete, exactly named ELF exports `lua_setcallhook`, `lua_setlinehook` and `lua_settraphook` on the **same actual `Recovered_ColdStorage` instance** already used by the accepted cold initializer. Each reads one held 64-bit observation, stores its replacement, and returns the old observation. It does not invoke a hook or accept a managed callback.

This is interface-state manipulation, not hook execution or another VM initialization step. The accepted executable initialization boundary is still `f9935c`. The `_STDERR`/mixed64→128 continuation remains paused under the [current boundaries](../../gs-reconstruction/CURRENT_BOUNDARIES.md); this component neither depends on nor resumes that continuation. NPC column16 is also unchanged. No original GS/native/Lua code is loaded or executed, and no worlddb-derived authority is used.

## Exact names and complete source contract

The fixed ELF SHA256 is `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. Its dynamic symbol table names each function directly, with size48 and GLOBAL FUNC visibility. These are original names, not labels inferred from a nearby symbol or renamed upstream analogues.

| Original export | Entry | Receiver word | Read instruction | Store instruction | Existing cold null store |
|---|---|---|---|---|---|
| `lua_setcallhook` | `f870de` | `+b8` QWORD | `f870ee` | `f87101` | `f8e6c6` |
| `lua_setlinehook` | `f8710e` | `+c0` QWORD | `f8711e` | `f87131` | `f8e6d5` |
| `lua_settraphook` | `f8713e` | `+c8` QWORD | `f8714e` | `f87161` | `f8e6e4` |

Each complete48-byte function has13 instructions. After the stack-local prologue it reads the old word, saves that exact value locally, writes the argument to the same receiver offset, and returns the saved value. There are no calls, branches, allocator operations, callback invocations, type checks, table lookups or other receiver-field writes. Full bytes, hashes, exact symbols and the three existing cold null stores are recorded in [elf-leaves.json](evidence/elf-leaves.json). The verifier checks all144 function bytes and33 cold-store bytes directly against the fixed input, rather than selected mnemonic snippets.

## Actual managed state and explicit NEW boundaries

The methods live on `Jianxia2.Server.GS.LuaFreshTable.Recovered_ColdStorage`. Their public names retain the proven original spelling. Each accepts and returns `ulong`, representing a complete opaque64-bit word. The unchanged `FieldB8`, `FieldC0` and `FieldC8` observations are the actual read/write locations; no second hook state, lookup dictionary or detached receiver snapshot exists. Their `New_ColdScalar.Address` records the latest exact source store, while the existing cold construction trace remains historical and unchanged.

An input of zero writes the null bit pattern; it is not a request to invoke, resolve or validate a pointer. Arbitrary nonzero and high-bit patterns remain data. Returning the prior bits does not establish that they identify a live executable function or provide callback ownership. There is no pointer marshalling, delegate, native interop, host hook registration or arbitrary callback API. Original function-pointer invocation and lifetime remain unimplemented.

The only existing production edit changes the original class declaration to `partial`; it does not change its fields, constructor, initial stores, cleanup, accounting or other operations. A new source file supplies the three methods. The managed wrapper rejects an already disposed receiver **before** reading or writing with `ObjectDisposedException`; this is an explicit NEW lifecycle policy, absent from the three original leaves. The exclusive/non-concurrent ownership contract is retained. No atomic/concurrent exchange guarantee is invented.

The original source leaves do not depend on table, stack, tag or stdio state. The implementation correspondingly makes no claim that those resources are ready merely because a hook word can be exchanged. Existing NEW disposal releases its resources and preserves scalar observation history; it is not a reconstruction of native hook cleanup. The tests verify both metadata-only cold storage and the same receiver after the already accepted fixed managed initializer has created real tables, stack, buckets, tags, references and a closure.

## Acceptance

[Acceptance evidence](evidence/acceptance.json) records the final isolated run against baseline `bcca58677d34861877613d29188096fb7e3a3e82`. Before validation, all334 baseline source/project/data/test files were matched by Git blob SHA to the actual GitHub tree, including files unrelated to this small delta. The [dependency pins](evidence/dependency-pins.json) retain their exact SHA256 values for reproduction. A partial source checkout is not treated as an authoritative replacement for the complete remote tree.

- New managed suite: Debug and Release each pass9 scenarios /17,200 assertions,111 published exchange vectors and4,096 independent little-endian byte-model operations; both outputs match byte-for-byte
- Null replacement/removal, repeated self-assignment, full64-bit boundaries, correct old-value return, three-word and two-receiver isolation, exact source-store provenance, repeated operations, disposed rejection and compiled read-before-write/call-target checks are covered
- Populated-state tests retain actual table/stack/bucket/tag/reference/closure/context identities, all global-node/stack/initialized-tag observations, source accounting, backing sizes and non-hook control fields; ordinary actual cleanup still releases resources
- Both unchanged old suites are compiled and executed independently against reconstructed baseline and candidate: ColdStartup72 scenarios /26,208 assertions and the already accepted OUTPUT/alias suite101 scenarios /2,917 assertions
- The two ColdStartup outputs and the OUTPUT/alias result summary are byte-identical. The old stdio `vectors.json` and `phases.json` use real pinned-resource address residues; these raw files are retained but **are not asserted byte-identical across processes**. Their existing behavioral assertions pass in both executions
- Five separately compiled incorrect implementations are rejected: returning the new word, truncating high32 bits, writing another hook field, recording the wrong store address and allowing disposed writes. The correct source is restored, rebuilt and rerun before acceptance
- The full server Release build passes with zero warnings/errors. All .NET builds are serialized with `-m:1`; the server and original native program are not run

The first development aggregate assumed all old stdio raw outputs were deterministic and stopped at a cross-process address-dependent vector comparison after both behavioral suites passed. This test-harness expectation was corrected explicitly; no production logic or old regression source was weakened. A fresh complete aggregate produced the published acceptance. An initial static-verifier instruction-count typo14 was corrected to the actual complete13-instruction leaves before acceptance.

## Reproduction

From the repository root, with .NET8, Python3, `readelf`, `objdump` and the explicitly supplied fixed decoded ELF:

    GS_ELF=/path/to/SO2GameSvrD.unpacked.elf \
    DOTNET=/path/to/dotnet \
    bash tests/GsFoundation.LuaHookSetters/run-tests.sh --mutants

The runner refuses to overwrite nonempty results; use `--output /new/empty/path` for another independent run. It builds isolated copies only. In a sparse preparation area, `--baseline-source /path/to/repository` supplies the pinned accepted dependencies. The sole original class-declaration delta is reversed exactly to recreate the old baseline, and its hash must match; arbitrary changes are refused. It then overlays only the two reviewed production files and the new tests, checks static evidence, runs both configurations and both baseline/current regressions, rejects compiled mutants when requested, restores final code, and builds the server. Static evidence can be checked alone:

    python3 -B tools/gs_lua_hook_setters/verify_elf.py \
      --elf /path/to/SO2GameSvrD.unpacked.elf \
      --expected docs/gs-foundation/lua-hook-setters/evidence/elf-leaves.json \
      --output runtime/lua-hook-setters-static.json

The original input is read solely as bytes and disassembly. No upstream runtime is substituted or compiled, and no new original-name claim is inferred from upstream version similarity.
