# Mobile world protocol: repository overlay

This batch adds only the independent net8.0 world codec, its standalone test harness and its bounded source/fixture/review evidence. Existing Shared.csproj wiring is an integration-owner change outside this overlay. Parent projects must exclude the child source directory from recursive Compile before adding its ProjectReference.

## One formal test entrypoint

From repository root, after obtaining current serialized SDK ownership:

```
python3 docs/mobile-world-protocol-20261014/reproduce.py --dotnet /approved/absolute/path/dotnet
```

Python-only path/source/fixture/review validation, with no SDK:

```
python3 docs/mobile-world-protocol-20261014/reproduce.py --validate-only
```

The wrapper verifies the exact53-case fixture set and frozen manifest/writer hashes, checks44 original C# source Git blobs and19 archived independent review files, replays the independent source-only reader (6,624 fields), then performs serialized offline restore, checked-overflow Debug and Release builds/tests. Build calls use -m:1, -p:UseSharedCompilation=false, -p:BuildInParallel=false and --disable-build-servers, with MSBuild server/node reuse disabled in the environment. Each prior runtime run passed53 fixtures/36,577 assertions. Each new runtime output is also compared with6,555 independently reviewed opcode82 field expectations.

Production C#, test Program.cs and both csproj files are byte-identical to the already tested candidate. Fixtures now live under this document directory. The unchanged Program reads fixtures beside its DLL, so the wrapper stages verified copies into tests/MobileWorldProtocol/bin/{Debug,Release}/net8.0/fixtures after each build. Direct dotnet/csproj execution is only an unsealed runtime test and can lack fixtures; it is not the formal entrypoint. No fixture argument was invented.

Current logs and semantic output go to .mobile-world-test-output under the repo by default; --output may select another writable local directory. Committed artifacts/ are the original candidate evidence and are never overwritten by this wrapper. Do not publish bin/obj, CLI/NuGet state or new output directories.

## Included evidence and limits

- source-contract/: all44 raw fixed jian2Code source files, contract, source index, original report, CRLF/LF reconciliation and verification helper/results. No unrelated source tree. The original-MANIFEST.sha256 is historical; overlay-wide publication hashes are in the external PUBLISH_MANIFEST.json supplied with this batch.
- fixtures/:53 independent binary fixtures plus exact frozen manifest. freeze_source_fixtures.py is the unchanged manual source-derived writer; it is not executed by formal tests and must not regenerate expectations from codec output. FIXTURE_FREEZE.sha256 paths are relative to this directory.
- review/: the19 world-only reviewed files plus the review's original MANIFEST.json, all byte-identical. Attribute/movement reviews and PEs are excluded. Historical reviewer helper defaults refer to the original temporary candidate; use portable verify_evidence.py or the formal wrapper instead. Historical PE/source pins are records of the earlier run, not a claim that PEs are included.
- artifacts/:7 original restore/build/test/decoded-semantic/guard evidence files. candidate-README.md, candidate-VERIFICATION.json and candidate-MANIFEST.sha256 are preserved historical candidate records; their original paths/file counts are not the relocated publication manifest.
- generate_models.py is a relocated development generator, not a test prerequisite. It reads source-contract and writes repo shared/MobileWorldProtocol. Regeneration changes require a fresh review/build gate.

Repository-layout SDK acceptance is PASS. The Host SDK owner ran this exact wrapper in the restored repository: checked Debug and Release each passed53 fixtures/36,577 assertions, with6,555 independent creation-field comparisons and all44 source/19 review/6,624 source-field checks before and after. REPO_LAYOUT_VALIDATION.json records exact tested inputs and actual log hashes without publishing the temporary logs. Packaging/receipt authors did not run a second SDK job. Only documentation and this receipt changed after the tested efc6ea4f500fbbead7875d24fa2233f63ce1e6af0589244bd8ffdf3f8331bca2 manifest. Python-only relocation/source/fixture/reviewer checks also passed. This does not prove Unity rendering, nativeLZ4 interoperability, server synchronization, a full playable login, original GS wire compatibility or historical NEW32/36 bridging. Mobile bytes follow jian2Code; scheduler/adaptation authority is a separate GS contract. Asset display-projection evidence is a separate deliverable and not included here.
