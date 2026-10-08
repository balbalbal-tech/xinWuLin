# Original-client catalog compatibility

This standalone test compiles the unchanged original `AdventureEnvelope` and its two display-validation dependencies in `BaselineReader`. Their exact byte hashes are pinned both in the manifest and the test. A small bridge exposes the original catalog reader without replacing or weakening it.

The test starts real production loopback hosts in both default starter modes and sends their actual catalog packets to the original reader. It requires exactly three male choice fields and checks the original reader rejects a reconstruction of the pre-fix six-field packet. A separate real city-mode host emits a mixed catalog; the current reader must accept the male three-field/female six-field response and reject malformed, partial or unknown metadata. Normal male/female creation and actual CLI help are also checked.

`dotnet run --project tests/FemaleCreationStory/Compatibility/Compatibility.Tests.csproj -- repository-root verified-maps fresh-report-directory`

The r2 evidence is in `tests/FemaleCreationStory/compatibility-results-r2`. Earlier `results/` remains immutable pre-fix history. No Godot, original GS execution, credentials or external writes are involved.
