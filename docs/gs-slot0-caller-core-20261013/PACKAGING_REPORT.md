# Slot0 lossless transport packaging

This change only solves the publication reader's 1 MiB-per-binary limit. It does not change GS production code, C# tests, either project file, original source evidence, mathematical specifications, oracle generators, or any decoded expected bytes. Original GS ELF execution and ISA emulation remain prohibited.

## Frozen identity

The original candidate root manifest is SHA256 `4e104946c3b369aa8b39300644c85b39ecb177e249e5b6392bc40c540c59a2cc`, 64 formal files / 2,071,823 bytes. Original acceptance and independent-review evidence remains historical evidence of that source/test batch. New packaging validation is recorded separately in `TRANSPORT_VERIFICATION.json`; it is not inferred from those historical PASS records.

`source/ORACLE_FREEZE.json` is unchanged. Its logical `oracle-fixtures.json.gz` is stored as consecutive byte ranges, not as independently compressed gzip members:

- `oracle-fixtures.json.gz.part000`: 786,432 bytes; SHA256 `4b4b32e6472b7658034fda3cb56d9a2f985cc0a544841dd008a3da92aa980a37`.
- `oracle-fixtures.json.gz.part001`: 340,726 bytes; SHA256 `5cc9ee720df8fd58750660b048bae4b27cb0db92e5ac02e0e9e9fd197813327c`.
- Concatenated original gzip: 1,127,158 bytes; SHA256 `4fbcd245c1e65f5dbd8cf4b6c5bc0ecb5125bec8cd5350ddb5a079f0880f7ff2`.
- Decoded original JSON: 59,837,410 bytes; SHA256 `b26015a13dccfa69733556d7148cf6e897b959c4540a8044271dfea34a6faa78`.

The descriptor `source/oracle-fixtures.json.gz.parts.json` declares the exact ordered parts. `fixture_transport.py` rejects ambiguous monolith/parts, missing or extra parts, duplicate/reordered/unsafe names, wrong lengths or part digests, and any mismatch against the unchanged freeze's complete compressed and decoded identities. It hashes gzip-decoded bytes in a bounded streaming pass without writing decoded JSON.

## Reproduction

Run `python3 fixture_transport.py` and `python3 verify_transport.py` from this directory for transport identities and all 16 added rejection cases. `python3 verify_oracle.py --regenerate` also regenerates the original deterministic gzip from the unchanged independent specification and verifies byte identity.

`reproduce-tests.sh` materializes verified canonical gzip files under `$GS_VERIFICATION_OUTPUT/materialized-fixtures`, sets `SLOT0_ORACLE_DIRECTORY` there, and runs the unchanged C# loader and all five project builds/tests with the installed SDK 8.0.425, empty package sources and zero packages. The temporary canonical gzip can exceed 1 MiB; no formal published binary does. C# still independently checks the original complete compressed and decoded identities. For direct `dotnet run`, first use `python3 fixture_transport.py --materialize OUTPUT` and set `SLOT0_ORACLE_DIRECTORY=OUTPUT`.

For mutations, create a disposable source tree with `prepare-negative-staging.py --output OUTPUT` outside the repository. Restore its `tests/GsSlot0AttributeCaller/GsSlot0AttributeCaller.csproj` once with the supplied `offline.NuGet.Config`, then set `GS_NEGATIVE_STAGING`, `GS_VERIFICATION_OUTPUT`, `GS_SDK_LOCK_ROOT`, and `DOTNET` before invoking `reproduce-negative-tests.py`. This entry point independently materializes and verifies its canonical fixtures, runs all 56 successfully compiled semantic mutants plus the original six missing/empty/truncated gzip cases, restores source, rebuilds and reruns the unchanged complete caller suite.

The original independent `review/verify_actual.py` remains byte-identical. Point its `--source` to the materialized directory and its `--actual` to the generated actual-results JSON. The materialized directory includes unchanged freeze/spec identity files for this purpose.

`verify_candidate.py` requires fresh packaging SDK revalidation by default. `--allow-pending-sdk` is only a packaging inspection mode and reports the pending state explicitly. Historical `review/verify_final_logs.py` is retained as evidence of the original batch and contains its original local path; it is not the new portable entry point.

## Evidence boundaries

`TRANSPORT_VERIFICATION.json` and its referenced evidence describe the actual new run. The full new actual-results JSON is losslessly gzip-packaged as `evidence/repacked-actual-slot0-results.json.gz`; both packed and decoded identities are recorded. Raw per-mutant compiler logs remain local validation outputs, not formal payload. All production, test, project and pinned old-dependency source identities are checked again after restored tests. No old regression, mutation or fail-closed coverage is reduced.
