# Player task setter: retained execution and identity evidence

## Final results

- Debug: 49 passed, 0 failed; build succeeded with 0 warnings and 0 errors.
- Release: 49 passed, 0 failed; build succeeded with 0 warnings and 0 errors.
- Twelve semantic mutations each compiled successfully and failed the named behavioral assertion. No compilation failure is counted as a killed mutation.
- The original implementation was restored, then the final Debug and Release outputs were built and tested. All nine recorded pre-final source/project/configuration files remain byte-identical. Sealing changed documentation and the publication overlay only.
- Both build-server shutdown success messages are retained. No new SDK process was started during sealing or identity verification.

Exact test assemblies recorded by the execution scripts and rechecked against retained files:

- Debug GsPlayerTaskSetter.dll: `ceb2a76ceb81d5fc849bc57cfe3f271cac288720210f2cfb7bc0434fca3fb41f`
- Release GsPlayerTaskSetter.dll: `ea21cb9053fdafb24570723665ac9eee7d3c6ec2a62ef97b66fd21ad1bdb5de5`

`logs/build-*.log` and `logs/run-*.log` retain the actual final build and test output. `logs/dll-*.sha256` names the exact test DLL used. `BUILD_INPUTS.json` records SHA256 and Git blob identities for all nine source/project/configuration inputs and all sixteen retained test-directory DLL/PDB files. `PDB_CLOSURE.json` records eight DLL-to-PDB identity/checksum bindings and all 28 unique compiler source documents, including generated inputs. Every PDB source checksum was compared to the actual retained source bytes. The unchanged four existing dependency files match fixed main `260ac26e1c9de649b2320e49d664c5902c2663c8`.

## Behavioral coverage

The full list of 49 assertions is in each final run log. The suite covers invalid and inclusive-boundary signed keys; raw stride-4 task values; stride-8 access configuration; old-before-config capture; the mismatch branch's second fresh configuration read, exact diagnostic formatting and call order; both diagnostic failures; same-value stores and side effects; all 36 live mission slots; positive and nonpositive mapper/record results; uncached second record reads; exact pool lookup; live owner/global/current mutations; current-before-collection ordering; event owner-before-center ordering; original requested values in the event and native packet; separate null/link owner reads before the needSync check; sender-before-final-recipient capture; signed guard/final link behavior; mandatory missing providers and storage; prefix retention after failures; the distinct setter and save-queue owner slots; and checked-address safety.

Strict synthetic providers deliberately throw on unknown memory, unavailable configuration, mapping, resolution, dispatch, diagnostics, or sender state. These are finite wrapper tests, not observations of a running original GS or an integrated game server.

## Mutation controls

Each entry in `logs/negatives.json` records successful build exit 0, run exit 1, the intended failed assertion, the mutated source hash, and the hashes recorded for the executed test/module DLLs. Individual build/run logs are retained. The twelve mutation-source hashes were reproduced statically from the final restored implementation and the exact archived `negative.py` replacements.

1. `equal-fast-return`: wrongly suppresses same-value stores and side effects.
2. `cached-mismatch-access`: reuses the first access value in the diagnostic.
3. `skip-last-slot`: omits mission slot 35.
4. `cache-mission-current`: reuses requested instead of the live callback current value.
5. `cache-mission-record`: omits the fresh second record read.
6. `owner-after-center`: captures event owner after the event-center getter.
7. `sync-gate-before-link`: skips reached owner/link loads when needSync is zero.
8. `recipient-before-sender`: loads final recipient before sender capture.
9. `event-fresh-slot`: substitutes post-callback storage for original requested in the event.
10. `packet-fresh-slot`: substitutes post-callback storage for original requested in the native packet.
11. `reorder-current-after-collection`: computes the collection before capturing current.
12. `guard-cached-owner`: merges the separate sender null and link owner observations.

Mutation binaries were overwritten by later builds and are not retained. Their recorded binary hashes are historical evidence, not a claim of a fresh binary audit. The final unmutated DLL/PDB set is retained and was fully audited without rerunning the SDK.

## Static source proof

`SOURCE_PINS.json` binds the original study and the eight ASM slices. `verify_source.py` compares all 1,693 represented machine-code bytes to the pinned ELF's load segments; it never executes the original GS. The complete original study pins are archived in `evidence/ORIGINAL_STUDY_PINS.json`, with its report, calls, strings, ASM and documentation-only PlayerChild3a8 reference source retained alongside them. All eleven original study pins and all three precision addendum pins were rechecked. The extra raw getter slice is additionally pinned and byte-verified.

## Reproduction and limits

The archived scripts are the candidate-workspace scripts. They assume a candidate root with `source/`, `logs/`, `overlay/docs/player-task-setter-20261014/`, and the paths shown in `BUILD_INPUTS.json`; placing them directly in a repository documentation directory does not turn that directory into a candidate workspace. The source tree contains the four new files from this overlay, the four exact existing dependency files from `FIXED_MAIN_DEPENDENCIES.json`, and the offline `NuGet.Config` below:

```xml
<configuration><packageSources><clear /></packageSources></configuration>
```

`run.sh` builds and runs Debug and Release with .NET SDK 8.0.425, one MSBuild worker, node reuse disabled and shared compilation disabled. `negative.py` temporarily changes the implementation and restores it in `finally`; always run the final `run.sh` after the mutations. `audit_pdb.py` and `verify_source.py` use Python only. `seal_candidate.py` packages the already-verified inputs and evidence and emits the candidate's external `FINAL_MANIFEST.json`; it is not a replacement for the independent source/PDB review. Original study paths and the pinned ELF must be materialized for source verification; original GS execution is never required or permitted by these scripts.

No binaries, generated build directories, existing dependency source, or replacement repository NuGet configuration are part of the publication overlay. The overlay contains only four new source/project files and their documentation/evidence. No full repository build, Host integration, live configuration loader, task-owner initialization, complete mission system, real native network delivery, mobile opcode compatibility, persistence, or complete Player visit was tested or claimed. Parent publication approval remains separate from these author-side results.
