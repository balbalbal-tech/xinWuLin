# GS AI phase 1: publication and safe reproduction

This is static reverse-engineering evidence and a partial, annotated translation, not restored production AI. Current game AI remains the project's explicitly NEW implementation. No original GS executable was run, and this publication changes no server/client gameplay sources.

The frozen `phase1/manifest.json` identifies 97 files; the manifest itself has SHA256 `2c8142668bf12f985d4f4b3964a12f991a7c3534c35e7121a88a909d796d50e4`. Phase 1 contains 66 bounded original function spans (40,600 emitted instruction bytes), 23 checked direct call edges, and three vtable checks. The root independently compared these against the authorized local original bytes. The 120,019 assertions test our isolated scalar translation, not native GS execution or complete gameplay equivalence.

The original packed resource is `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c:SO2GameSvrD`; its remote Git blob was independently confirmed as `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`. Neither the original executable nor complete original configuration tables are included here.

## Reproduce without modifying the frozen packet

Copy `docs/reverse/gs-ai/phase1` into a disposable working directory first. The historical README commands refer to the author's old scratch layout; substitute this copied directory and your installed .NET 8 SDK.

For the pure translation checks, run from the disposable copy:

```
dotnet build tests/ScalarCheck.csproj --configfile tests/NuGet.Config -c Release -m:1 -p:UseSharedCompilation=false
dotnet tests/bin/Release/net8.0/ScalarCheck.dll
```

For native-byte verification, separately provide authorized inputs in a directory selected by `GS_AI_INPUT_DIR`: `derived.data`, `SO2GameSvrD.data`, `frames.txt`, and `static-unpack-original.json.transport.json`. These are not downloaded by the scripts. Python 3, GNU `readelf` and `objdump` are needed. With that environment variable set, run `python3 verify_evidence.py` in the disposable copy. It reads/disassembles binary data; do not launch the original program. This verifier writes `evidence/verified-native-map.json`, so running inside the committed snapshot would change its hashes. The retained original verification report has two non-sensitive historical scratch paths; they are provenance, not required current paths.

## Boundaries

Recovered functions and branch conditions are bounded evidence, not complete original C++ source or debugging symbols. The annotated pseudocode intentionally preserves unresolved native calls. GS-to-Unity prototype/skill identity, complete damage/effect semantics and original runtime behavior remain unverified. In particular, GS skill 701 must not be silently equated with Unity skill 11971. Escape is not automatically a return-home rule. Later research belongs in separate numbered packets and must not overwrite this frozen phase.
