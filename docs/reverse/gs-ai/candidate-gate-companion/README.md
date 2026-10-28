# Candidate gate companion — static GS recovery, Phase 17

Standalone .NET 8 recovery code and pure trace tests. **No original GS/Lua program was executed or emulated. No production wiring or automatic runtime-type adapter is provided.** Previous ActiveAttack2, search, audit and relation packages remain unchanged.

## Concrete result

The search candidate gate `5d0b00..5d0b8c` is now compiled, including the exact flags and current-pointer getter leaves. The gate reads **flags DWORD `actor+1448`, mask 8**: this is not `ActionEquals(8)`.

1. Mask 8 present: return 0 before current-AI reads.
2. Mask absent, **first** current pointer null: return 1 without a second getter or virtual call.
3. First pointer nonnull: read current pointer **again**, load the **second object's** vptr and its slot `+20`, then invoke that captured target with the second object as `this`, selector 0.
4. Virtual result exactly 0 rejects; **any nonzero int32**, including negative values, accepts. Return is normalized to 0/1.

No second null guard exists in the original. The managed code does not fabricate one. A null second pointer is outside the supported valid-memory domain; a separately labeled managed fault test must not be read as native fault equivalence.

The conditional virtual binding is also narrower than “unknown function”, but not universal:

- Twenty of the 23 previously proved registry classes have static vtable slot `+20 -> e0b96c`. This 46-byte leaf accepts only signed selector 0, reads DWORD strategy `+8` and returns it uninterpreted; other selectors return -1 without a read.
- Slot 2 `KClientAI -> 560c70`, slot 12 `KClientNpcAI -> 8d5b24`, slot 13 `KDeludeAI -> 59b2e6`. Each target is a separate 18-byte function returning **constant 0**, with no storage read. These constants are proven instructions, not defaults supplied for missing behavior.
- `binding-map.json` binds each class to its constructor's vptr write, symbol/relocation and **only one QWORD virtual slot**, not an entire dumped vtable. It also rechecks the prior registry factory call/store instruction references. **This does not prove that a gate's live current pointer belongs to any of these classes.** Unknown types/targets still require `IGateVirtual20.Invoke`; the library does not dispatch by registry number, class name or an assumed current strategy.
- None of these 23 pinned slots points to `5d0c1a`. That separate recursive predicate is not used as the virtual implementation here.

## Compiled scope and provenance

| Original FDE, end exclusive | Bytes | Recovered method |
|---|---:|---|
| `5d0b00..5d0b8c` | 140 | `Gate5D0B00` |
| `4d48e2..4d4906` | 36 | `Flags4D48E2` |
| `5d6ef0..5d6f05` | 21 | `Current5D6EF0` |
| `e0b96c..e0b99a` | 46 | `SelectorE0B96C`, conditionally bound leaf |
| `560c70..560c82` | 18 | `Selector560C70`, conditionally bound constant |
| `8d5b24..8d5b36` | 18 | `Selector8D5B24`, conditionally bound constant |
| `59b2e6..59b2f8` | 18 | `Selector59B2E6`, conditionally bound constant |

Seven compiled FDEs total **297 bytes**, with **6 conditional-branch sites, 4 call sites (3 direct, 1 indirect), and 28 critical instruction pins**. The caller at `64243a` contributes a separate 5-byte call pin. Class bindings contain **917 additional bounded evidence bytes** across constructor receiver/vptr instructions, selected factory call/store instructions and 23 single-slot QWORDs. Counts describe static evidence, not executed native coverage.

Source: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`, original `SO2GameSvrD` blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`. Exact derived ELF SHA-256:

```
ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf
```

ELF64LE x86-64; no recovered DWARF/type layouts. API names describe observed offsets and call sites, not original C++ source declarations. Bounded objdump text removes misleading nearest-symbol annotations.

`binding-map.json` cites the earlier Phase 8 registry map's exact file hash and frozen Phase 3 manifest. Registry slot labels and the complete factory/ownership proof originate there; this small package does **not** reproduce the entire constructor/factory execution chain. Its native verifier rechecks the included source instructions, containing FDEs, relocations/symbols and slot values directly against the input ELF without needing that older package.

## Build/run after copying this directory

Use an already installed .NET 8 SDK; no installation or download is part of this package. Enter the copied directory, then in a shell or PowerShell:

```sh
dotnet build tests/GateTraceCheck.csproj --configuration Release
dotnet run --project tests/GateTraceCheck.csproj --configuration Release --no-build
```

`global.json` selects .NET 8 with `latestFeature`. Empty NuGet sources and disabled audit avoid feed dependencies. Both projects disable ancestor `Directory.Build.props`, `.targets` and `Directory.Packages.props` imports **before** explicit SDK imports. Compile white lists include exactly two library sources and exactly two test sources; no fake enters the library. No absolute path, original binary, game data or earlier report is needed to compile/test.

Observed with SDK 8.0.415: **0 warnings / 0 errors; 50 scenarios / 50 result assertions / 131 strictly ordered boundary operations**. Of these, 49 use the supported pure storage/dispatch domain and one is explicitly the second-null managed fault witness. `tests/trace-result.json` contains every trace. A copied source directory under deliberately failing ancestor build files produced byte-identical JSON; see `tests/build-receipt.json`. These counts are not all-input equivalence or original-program runs.

The test fixture has no implicit successful native call. Every external result is scripted; extra, omitted or reordered operations fail, and each queue must be consumed. A→B current-pointer cases require `Vptr00:B` and `Invoke:...:B:0`, so caching the first pointer or calling the first receiver is detected. Negative/INT_MIN virtual results demonstrate that acceptance is “nonzero”, not “equals 1”. Known-leaf fixtures explicitly select one proved target; they are not evidence that such a target is active in the game.

## Native source verification

With the exact authorized input ELF, Python 3 and existing GNU `readelf` / `objdump`:

```sh
python verify_source.py --elf /path/to/derived.data
```

Use a local path and compatible tools on Windows. The verifier performs read-only file analysis; it never executes the input. It writes no file unless `--output` is specified; direct requested output to a separate temporary location rather than altering the frozen package. Checks cover ELF SHA/class/machine, seven FDE boundaries and hashes, bounded disassembly, branch/call/critical pins, the original search call, and 23 conditional constructor/single-slot bindings. Exact text comparison may fail under differently formatted binutils even if raw bytes match; that is a formatting issue, not automatically a recovered semantic mismatch.

The initial binding-map generation failed because its analysis script assumed every constructor stored `this` at `[rbp-8]`. Slots 14/15 actually use `[rbp-18]`. The corrected map records each separately proved parameter-store/receiver-load pair. `evidence/analysis-failure-record.json` preserves that resolved analysis-tool failure; no compiled core mismatch or original execution was involved.

## Explicit remaining boundaries

`native-boundary-map.json` lists **5 required storage signatures and 1 required indirect-dispatch signature**. No default implementation is supplied.

- Original actor flags, current strategy pointer, strategy DWORD `+8`, strategy identity/lifetime, vptr and vtable storage are absent.
- `Current5D6EF0` accepts an actor facade as a managed address projection: the original helper receiver was holder `actor+EF8`, and its QWORD `+A8` is actor `+FA0`. The native helper contains only that load. It is not a mutating callback or a presumed registry lookup.
- The first/second getter observations remain separate. Different scripted results model an allowed observation sequence for the recovery boundary, **not proof of an actual race or mutation in the original runtime**. No current-pointer coherence or cache is invented.
- `ReadVTable00` and `ReadSlot20` are ordered raw storage projections. `Invoke` must invoke the captured slot with the captured second receiver. Constructor/vtable evidence permits a leaf implementation only if actual target binding is established separately.
- The generic gate does not assume `e0b96c`, even though it appears in many pinned classes. The four leaf methods are separately callable, not an automatic resolver or a fallback policy. For a matched constant leaf, returning 0 follows its actual `mov eax,0`; for an unproved target, returning 0 would be an invented default and is not supplied.
- Valid actor memory and, when the first pointer is nonnull, a valid second strategy/vptr/slot are required. Arbitrary ABI aliasing, native faults/exceptions, corrupted pointers and dynamic symbol interposition outside the pinned binding are not modeled. Managed null exceptions are not original crash tests.
- No live ownership claim, NPC/skill/network ID conversion, Unity AI-script mapping, full production AI or loaded-online-build equality is established. The GS/Unity bridge remains unauthenticated.

## Publish only the manifest white list

Suggested destination: `docs/reverse/gs-ai/candidate-gate-companion/`, outside production compile globs. Publish `manifest.json` and its listed files only. Exclude `bin`, `obj`, Python cache, `_local` generation workspace, isolated build copies and raw local build logs. No original ELF, original full tables/vtables, scripts, runtime data, credentials or compiled binaries are included. Each published file has a size, SHA and origin classification. Earlier frozen packages are neither modified nor required for compilation.
