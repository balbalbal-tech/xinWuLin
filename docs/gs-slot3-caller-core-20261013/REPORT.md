# Slot3 lossless compressed release package

This is a transport repack of the previously completed slot3 batch, with no reduction in cases, oracles, regressions or source evidence. Production source, original source-inputs, linked fixtures, oracle algorithm and decoded expected scenarios remain byte-identical. The old candidate and its manifest remain untouched.

## Storage and frozen evidence

- `source/oracle/source_scenarios.json.gz`: deterministic gzip with empty filename and mtime 0. Stored 469,487 bytes, SHA256 `7fb8d9ee105cbad56c3b8d7b53735b2c5a7f92fd095dbc1ccc592e5667d5b0d5`. Decoded 30,616,497 bytes, SHA256 `ef746833c1ba5c4bc948b625a85e969fc90352ea826dafb2f86da2bf71a5fa0e`.
- `source/STORAGE_IDENTITY.json` preserves logical decoded identities and maps the two updated generator/reader scripts to their unchanged frozen historical copies. Original source and oracle manifests remain byte-identical historical freezes. They describe logical original content; they are not the transport inventory. The root candidate MANIFEST describes every physical delivered file.
- `results/ACTUAL_RESULT_SUMMARY.json.gz` is the complete original actual report, losslessly stored with its original decoded hash `0e41024c2914efbf562603159a90441f3149aadc2b81eafeb53d8d25ab647029`. Its dual hash is in LEGACY_ACTUAL_STORAGE_IDENTITY.json.
- Fresh primary and relocated actual reports are under `compressed-repack/primary` and `compressed-repack/relocated`, each with explicit compressed/decoded identity. Removing only the two added storage metadata properties produces JSON exactly equal to the old actual report. Every scenario, event and final-state value remains present.
- The earlier independent review under `review/` and earlier `results/` are historical evidence for the unchanged original semantics. This report does not claim independent approval of the new package. The prior top-level report and changed scripts/harness identities are preserved under `history/original-overlay/`.

Every physical formal file is at most 4 MiB; every binary gzip item is at most 1 MiB (the largest is 469,487 bytes). No raw 30 MB fixture is present in the transport manifest. It can be restored exactly by standard gzip decompression when sufficient destination space is available. The source generator streams JSON through gzip without writing the uncompressed large fixture and emits both identities. A complete regeneration reproduced the compressed bytes and all unchanged input/linked/sample bytes exactly.

## Final actual verification

Pure local installed Roslyn with explicit net8.0 reference assemblies built and ran slot3, unchanged scalar-helper and attribute-packet suites. No NuGet, restore, MSBuild, download or original GS execution/emulation was used for the repack. Standard csproj builds were not rerun for the compressed package; earlier csproj evidence is historical only.

The final slot3 run passed all 1,713 source scenarios, 74 linked two-call cases, 19 guards, 11 actual managed-IL checks, 196,608 production WORD exhaustive cases and 3,959,251 assertions. All 23 source mutants compiled and were rejected; 22 were runtime fixture/guard failures and the second-WORD zero-extension mutant was rejected by the intended static managed-IL check. Missing/empty/truncated/corrupted gzip, a gzip containing empty scenario data, missing linked data and empty linked data were rejected by their named fixture checks. Production was restored and the complete positive test ran again.

The reader checks the exact compressed length/hash before decompression and checks decoded length/hash afterward. This catches missing gzip trailers even when a platform decoder tolerates them. Cases and assertions are not skipped for packaging failures.

All 11 existing prerequisite files are checked against their original hashes before compilation. Dotnet, csc and every explicit reference assembly hash are retained. The original frozen production source was also freshly recompiled under the same Roslyn inputs: its whole DLL matches the new-package DLL byte-for-byte (SHA256 `02652094578554dde571f47b0a937a70d9a743a1fb60c15b60f54d6ad7cb5754`). All three methods additionally match opcode/operand/local/maxstack/init-locals evidence; metadata member/string tokens are resolved for comparison. This is a fresh old-source baseline, not a claim of possessing a historical MSBuild DLL.

The final published reproduction script was copied into a relocated same-repository tree and actually compiled and ran all three full positive suites, located both fixtures through that repository's ancestry, and repeated the managed-IL baseline comparison. No sibling candidate is needed by that entrypoint. SDK ownership was released at 2026-10-13T20:44:47Z after this run; subsequent packaging checks are Python-only.

## Reproduction

From an integrated repository containing the unchanged prerequisite projects, run:

`python3 docs/gs-slot3-caller-core-20261013/reproduction/run-portable.py --sdk /path/to/dotnet-8.0.425/dotnet --lock-file /path/to/shared-sdk-owner.lock`

The entrypoint locates the repository from its own path. `--repository` and `--output` can be explicit. Optional `--relocate /new/path/on/same/filesystem` performs the same-repository hardlink relocation and positive rerun while retaining the same SDK lock. Use the shared lock used by other SDK users. The script refuses a pre-existing dotnet process and requires the already-installed 8.0.425 compiler plus 8.0.31 reference/runtime packs; it installs nothing.

`python3 docs/gs-slot3-caller-core-20261013/verify_artifacts.py` checks the formal compressed evidence, historical mappings, exact current actual replay and release identities without SDK. `source/oracle/verify_oracle.py` independently replays the full source specification. `source/oracle/build_fixtures.py --output /new/output/path` recreates deterministic gzip and its dual hash. The unchanged source verifier accepts `--elf` for read-only original ELF verification.

## Boundaries and intermediate attempts

Host/NPC business mapping, scheduler, NEW32/36, live transport and end-to-end client integration remain outside this isolated core. NEW raw-read ports are managed harness abstractions, not native callbacks. Full 448-byte comparisons occur in the actual tests; the retained actual report preserves event-state hashes and mutable final bytes without synthesizing internal helper events.

Intermediate local attempts are retained under `compressed-repack/preflight-history/`. Initial compilation included /noconfig inside response files, producing CS2023; the final script passes /noconfig directly and final compile logs are clean. An attempted probe confirmed historical compiled DLLs were unavailable; it did not produce an IL comparison or a pass. The final source-baseline comparison and complete reruns supersede that probe. The source/scenario contents and production behavior were never changed.
