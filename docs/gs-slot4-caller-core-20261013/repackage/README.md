# Slot4 compressed release reproduction

This is a transport-only repack of the original isolated slot4 caller. Production, expected decoded bytes, source models, and coverage remain unchanged. No original GS execution, Host integration, scheduler, sender, client protocol, or game-rule expansion is claimed.

## Current entry point

From a checkout containing the previously released AttributePackets, ScalarPairAttributeHelpers, and CacheReset source and tests:

```sh
python3 docs/gs-slot4-caller-core-20261013/repackage/run-portable.py \
  --sdk /absolute/path/to/dotnet-8.0.425/dotnet \
  --lock-file /absolute/path/to/shared-sdk-owner.lock \
  --relocate /absolute/path/to/new-empty-portable-checkout
```

The script infers the repository from its own location. It uses only installed Roslyn and explicit installed net8.0/8.0.31 references, checks a shared exclusive lock and absence of other dotnet processes, disables core dumps, and performs no MSBuild, restore, NuGet access, installation, or network request. This repack has not validated the standard csproj build. Historical standard-project build results are not current repack build results.

The default output is runtime/gs-slot4-compressed. A full run builds all four libraries and four test executables, runs four complete positive suites, compiles and rejects all 25 historical semantic mutants including the two true two-sided order exchanges, checks missing/empty fixture cases plus gzip truncated/corrupt/valid-gzip-wrong-content cases, restores production assemblies, and reruns the full caller. `--relocate` hardlinks read-only repository inputs into a distinct path and actually reruns all four positive suites there, without any fixture environment variable. Mutable compiler outputs and negative inputs are separate files. `--positive-only` intentionally skips mutations and is not a substitute for the full run.

## Source and transport verification

- `TRANSPORT_IDENTITY.json` gives stored and original decoded byte counts/SHA256 for both gzip files. Gzip is deterministic with mtime 0, empty filename, level 9. No uncompressed fallback is accepted.
- `regenerate_fixtures.py` imports the byte-identical historical source generators, replaces only their output sink, and streams all six outputs through hash/compression. It checks the original decoded identity and exact compressed identity without writing expanded JSON.
- `verify_source.py` retains the original mathematical verifier and second event-replay logic; only base-path/fixture loading is adapted.
- `verify_arithmetic.py` only repairs the historical design-plan path to the shipped DESIGN_INPUT_PLAN.json. Its 12 goldens, 65,536 signed residues, and 215 design inputs are unchanged.
- `verify_actual.py --actual /path/to/actual-slot4-results.json.gz` rechecks all 545 recorded caller invocations, 8 reset boundaries, 20 guards, 9,355 assertions, and full original actual result identity, using the historical review equations. This is an implementation rerun, not a new independent review.
- The unchanged `../source/verify_static.py --elf /path/to/SO2GameSvrD.unpacked.elf` validates pinned source ELF bytes, complete function boundaries and selected anchors. The ELF is not copied into this repack or executed. Full original ELF SHA256 is ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf.

## Historical records and current evidence

Files outside this repackage directory under this documentation tree are preserved historical source/provenance and original implementation/review records. Their original Program/FrozenInputs hashes, build outputs, paths, and independent PASS conclusions apply to the historical candidate, not automatically to this repack. In particular the old verify_candidate.py and review/verify_actual_results.py are historical entry points; use the current repackage scripts above. ORACLE_MANIFEST.json remains byte-identical and describes logical decoded bytes, including unchanged generators. `source_io.py` validates that complete freeze against the stored gzip mapping.

The original root manifest is retained as HISTORICAL_CANDIDATE_MANIFEST.json. The repack root MANIFEST.json is the exact publication inventory, not the historical allowlist. Current execution and compiler inputs/results are recorded separately under repackage/evidence after the run. Current external independent review, if any, is separate and must name the final manifest identity.

Current actual observations are written directly through C# Utf8JsonWriter and GZipStream: 39,953 stored bytes, 345,740 decoded bytes; no expanded actual file is written. actual-storage-identity.json records both identities. The caller assembly also matches the fresh same-compiler old-source baseline byte-for-byte; production-il-identity.json records each method and normalized IL. Historical native GS is never loaded or executed.
