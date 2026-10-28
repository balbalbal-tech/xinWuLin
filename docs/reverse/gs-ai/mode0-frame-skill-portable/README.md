# Portable GS partial-recovery / composition candidate

**Prepared exact-source closure; NOT yet built or run from this package.** Existing upstream author passes are evidence about the old workspace projects only. Independent portable rebuild/run is required before release claims. No original GS executable, native execution, production AI or complete skill subsystem is supplied.

Five independent .NET8 console test projects share content-addressed exact source/data copies. Every Compile/None path is inside this package; no dated sibling directory, absolute private path, external NuGet package, or original GS binary is needed to build/run these C# tests. Source-proof disassembly/table metadata is included, but independently re-disassembling the original still requires the separately held ELF with the pinned digest.

## Build and run (after permission/window)
From this folder, replace NAME with one row below:

```text
dotnet build projects/NAME/NAME.csproj -c Release -m:1 -p:UseSharedCompilation=false -p:BuildInParallel=false
dotnet projects/NAME/bin/Release/net8.0/NAME.dll
```

| NAME | Upstream author cases/checks | Scope |
|---|---:|---|
| Mode0LookupCheck | 20 / 34 | Partial6C0140 mode0 guards/cache hit; miss, lifetime and skill virtual call required |
| FrameRetentionCheck | 11 / 44 | Actual target acquisition/retention, caller root read and Frame getter; stop at required RNG/Position |
| KSkillFieldsCheck | 22 / 74 | Full27B+65B field leaves, plus marked/skip-load branch of189B function |
| Mode0ConsumerCheck | 16 / 66 | Same-backing mode0/Consumer; virtual28/10 semantics explicit fixtures |
| KSkillConsumerCheck | 17 / 65 | Same backing with actual field10/18 and marked-only28 leaves; initialization/cast still required |

`python3 verify_portable.py` verifies portable source closure and the frozen manifest only. It does not compile or run C#. Optional `--upstream-root PATH` also checks exact copied bytes against original workspace files. That option is not needed by projects or normal portable verification.

Read `qa/BOUNDARIES.md` before interpreting test results. Source bytes are copied exactly; new project files only relocate explicit source/data references and RestoreConfigFile. Original data Link names, .NET version, checked arithmetic, nullable/warnings-as-errors and disabled ancestor imports are retained. Shared copies are not silently merged: each project selects precisely its original compile set by SHA.

## Marker semantic clarification (doc-only r2)
Original marker!=0 means the original marked/skip-load branch. It does **not** prove successful attribute/script initialization, a normal usable skill, or a successful cast. The caller writes marker1 after6A6200 returns without testing success, including rowId<=1 no-op, empty script, or failed script lookup return. Historical source/test identifiers such as InitializedOnly remain byte-identical for evidence continuity; interpret them only as the marker-guarded no-callee path. r2 changes documentation only, not source, tests, projects, expected outputs or coverage.
