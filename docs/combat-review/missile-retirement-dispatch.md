# Executable source retirement request composition

## Implementation scope

This continues the source-backed expiry component with original e275c4. The original algorithm was already documented in retained assembly/static pseudocode; this is an executable composition and finite-world adapter, not a new discovery or complete gameplay integration.

`MissileRetirementDispatch.RunE275c4` reuses the expiry object's existing observation interface and actual `MissileSuccessorDispatch`. It uses only the low byte of force, matching the original AL store. The forced path captures slot2C, reads signed world3C, then requests world message0xFA1 with the captured slot and two zero arguments. It does not enter phase3, read byte38 or run a successor.

The nonforced path falls back from zero argument to signed byte38, writes phase8C=3, queries the current skill's selector48, and for a positive result re-reads the skill before actual successor stage2. There is no invented positivity clamp, return-as-hit interpretation or immediate pool release. A failing successor does not roll back phase3.

`MissileRetirementQueueBinding` supplies a NEW explicit immutable mapping from nonnegative world IDs to distinct held `MissileWorldMessageSlice` instances. It uses those existing real managed intrusive queues. Unknown world, alias/duplicate binding, out-of-slice message shape and capacity exhaustion are explicit failures, never redirected to a default queue or reported as a successful second request. These managed binding/capacity restrictions are NEW boundaries, not claims about native allocation failure. Supplied ownership is a prerequisite, not an authenticated live Host capability.

## Evidence

Original retained body: `docs/reverse/gs-ai/phase2/payload/evidence/e275c4.asm`,214bytes, SHA256 `0d472892a10b732486c8d56bc48595d755d15546764d7fd742f3877963a5c298`, pinned in `docs/feature-gaps/missile-retirement-phase-20261108/SOURCE_PINS.json`. Rechecking the text's continuous byte columns does not re-prove ELF/FDE metadata or execute GS.

The previously451-tested expiry file and its test snapshots remain unchanged. This fixture separately links that actual expiry component and demonstrates its retirement dependency using the new implementation. No prior result is inflated into a combined run.

## Validation status

First coordinated run passed135 assertions, with zero build warnings/errors. It source-links13 actual component files with no project references or output outside the target directory. It includes the existing real intrusive queue and its required source dependencies; template/skill/effect/emission observations remain explicit fixture adapters.

Executed coverage: low-byte force edge values, signed level/argument values, ordered reads, phase3-before-selector, live skill replacement, actual stage2 successor rejection/failure, real finite-world queue roundtrip, unknown-world and capacity boundaries, and actual expiry→effect→stage1→phase3→stage2 ordering. No damage, Host, native GS, full lifecycle owner or physical release acceptance is claimed. In particular, a successful queue append/pop is not `ReleaseOwned` success.

The run verified the retained214-byte e275c4 body against its existing source pins. It also verified the unchanged451-tested expiry dependency SHA256 `98f86c827fc1bbece3f7d5330dfe6825311a0aa8bbf7b0ad3a437843b4b66b59`; the pin was recorded during P2 preparation, not retroactively asserted as original-run instrumentation.

Guard:3.26s, peak group310180KiB/process166540KiB, exit0/no bounded failure. Original shared runtime.lock,120s timeout,1024MiB group/768MiB process,2415919104B preflight,2281701376B disk-stop and32MiB output/tmp limits remained intact, with this target additionally capped at2MiB. Actual total454656B; free disk10528886784B. `first.disk.json` and `first.log.result.json` retain the guard results; raw log/build outputs remain local. No original GS/ELF, frozen scene, previous failed target or entire Host was executed.
