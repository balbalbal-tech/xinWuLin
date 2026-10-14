# WorldSet low32 time sample operation

## Finite recovered behavior

`server/GS/WorldSetTime24/Recovered_WorldSetTime24.cs` implements only the 47-byte block `[0x6e8251, 0x6e8280)` within WorldSet `0x6e7f4e`.

`Recovered_WorldSetTime24.SampleAt6e8251(memory, time)` performs these observations in order:

1. Read64 the published `GlobalVariableGot` constant, `0x1e8e4c8`.
2. Read32 the obtained base plus `0x1c`, capturing that frame bit pattern once.
3. When `(frame & 15) != 0`, return an absent nullable result immediately. No time call, second GOT read or write is reached.
4. Otherwise call mandatory synchronous `IExternal_WorldSetTimeNull.CallTimeNull44b9d8()` once.
5. Freshly read64 the same GOT slot after the time provider returns, preserving any intervening provider effects.
6. Write32 the newly obtained base plus `0x24`, with unchecked low32 of the sampled signed64 time.
7. Return the original full signed64 time only after that write returns normally.

The null result represents only the original branch to `0x6e82c5`. Present `0` and `-1` are real results. Source `time(NULL)` returning `-1` is not a managed exception: it writes `0xffffffff` and returns present `-1`. High bits are discarded only for the DWORD store, never for the caller's continuation value. No old raw24 read, changed-value check, frame positivity check, clock clamp, elapsed conversion, rate constant or sampled-time validity check is added. Repeated identical seconds still cause a new time call and raw store on each reached gate.

## Actual source provenance

The retained final study is `source-study/REPORT.md`, SHA256 `a27f1a7ae5036b18f851c57668f1330175ad7ae0462522a1b023a3aa7e343653`; its `PINS.json` SHA256 is `accd1d7d4d3a3b9c1b8a60b9110d7a3e0ea65627359ed104ea82eb04baf30989`. `SOURCE_REVIEW.md` is the independent PASS on those exact final identities, SHA256 `2e215f09c0bc66c1d78436a03a76d1f4244e56cc83b63bc6ddcf566121d4cfa6`.

That study retains 14 complete instruction windows totaling 1,559 bytes, including the sampling block and following localtime/business/event calls. Its bounded write searches explicitly do not establish universal alias closure or a unique writer. Candidate verification checks its 28 pinned files, all windows against the SHA256-pinned ELF, and the fixed-main dependency blobs. The original GS is never executed or emulated.

The source distinguishes accepted-frame `global+0x1c`, the cached low32 wall-clock-seconds sample `global+0x24`, and the later independent full64 Region Player time argument. The frame gate is a bit test, not a fixed elapsed-time schedule. In the recovered call chain the frame increment occurs before WorldSet; this operation does not implement that increment or certify the preceding operations. It may observe backwards wall time. The initial ELF BSS zero-fill is not live-state or scheduling qualification.

## Reuse and mandatory provider

The operation directly reuses `IExternal_PlayerCallbackMemory` from the real `PlayerPreCheckerCallbacks` project and the published GOT constant. It introduces no second memory framework, automatic storage, clock cache, alternate task storage or default adapter. Four unchanged source/project files from fixed main `66e79a9a8b3934abd3297bbdfbb6a36e38afcdb4` form the transitive callbacks/intrusive dependency closure; `FIXED_MAIN_DEPENDENCIES.json` pins each official Git blob and byte hash.

The required time interface is a synchronous observation boundary for the source call. There is no built-in wall clock implementation. Existing ClockReference arithmetic, Lifecycle elapsed time and Region-captured time do not establish the correct call point and full64 `time(NULL)` behavior and are not substituted here.

Missing storage or time behavior must fail through the supplied provider. A time exception stops before the second GOT read. A second GOT-read or write exception stops before any successful return. There is no retry, catch/fallback, rollback or failure-to-skip conversion. If a write provider commits and then throws, the committed effect survives while this operation still fails. The adapter does not invent write atomicity.

## Managed limits and continuation seam

Mandatory reference null checks at entry and checked opaque-address additions are explicit NEW managed safety limits. Address checks occur only at their reached access, so a non-gate does not validate a future destination. Raw scalar narrowing is explicitly unchecked. The operation adds no special zero-pointer guard: supplied mapped bytes at zero-based opaque addresses are handled by the same provider contract.

The caller must serialize access and supply real live mappings; synchronous provider effects remain observable in the specified sequence. The operation is stateless and provides no lifecycle owner or reentry protection. Constructing a test map or recovering a source constructor does not authorize a live visit.

A sampled result is the full T for the continuation at `0x6e8280`, where the original code calls localtime and later business/event operations before processing worlds. This operation does not invoke those continuations. A real enclosing implementation must keep the full T and complete the reached required calls before proceeding. A failure in that later work does not undo the already completed raw24 store. The nullable result is not visit eligibility, whole-WorldSet success or permission to bypass unknown calls.

The Host still lacks a proven real caller at this exact WorldSet point, its preceding services, the subsequent localtime/business/event continuation, valid global storage and mandatory clock-provider wiring. There is no Host/project-default change, network/DB connection, timer scheduling or claim that accepted-frame/Player eligibility is complete.

## Candidate verification

`TEST_EVIDENCE.md` records the final isolated Debug and Release runs and compiled mutation controls. `BUILD_INPUTS.json` records the exact non-generated inputs before/after the final rebuild. `PDB_CLOSURE.json` binds retained DLLs to their portable PDBs and the exact source documents, including the unchanged dependencies and generated inputs. `ARTIFACTS.json` locates the actual binaries outside the source overlay. Only the new module, its test project and its evidence belong to this overlay.
