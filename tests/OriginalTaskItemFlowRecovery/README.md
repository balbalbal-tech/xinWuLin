# Fresh original task item flow recovery

Scope: zero production changes, freshly compiled no-listener Host integration test for original261→262→263, plus a read-only plan for264–267. This is not a TCP/client/GUI acceptance claim.

The test creates a disposable new BusinessStore and uses the production CreateAdventurePlayer, StarterStoryService.Accept/Finish (MobileV2 dispatch), EquipMobileTask and CommitStarterStory. Task variables and item/task/equipment receipts are never fabricated. The isolated position fixture calls the production private CommitMetricRecord helper at verified NPC coordinates solely to establish contact, not to claim movement/UI coverage.

Build against the freshly restored pinned repository using .NET8.0.415:

DOTNET_CLI_HOME=<writable-dir> dotnet build tests/OriginalTaskItemFlowRecovery/OriginalTaskItemFlowRecovery.csproj -m:1 -p:UseSharedCompilation=false

dotnet tests/OriginalTaskItemFlowRecovery/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll <pinned-repo-root> <new-output-directory>

Before test actions, the executable checks its and Host DLL CodeView GUID against the portable PDB and compares PDB SHA256 document checksums with source files. Original resource rows are independently verified against the pinned Git blob tree in source-row-proof.json.

Published deliverables contain only the test project and source, source-row evidence, the read-only next-step plan, and RECOVERY_VALIDATION.json. The final repository-layout project was rebuilt and rerun successfully. Complete build/run logs remain local; their SHA256 and byte lengths are recorded in the summary. No disposable world, credentials, binaries, SDK, or whole original tables are packaged.

Current validation: 25 behavior checks, 8 source/capability checks, 4 PDB GUID/document-presence checks, and 588 PDB source-document checksum checks (584 Host, 4 test). The aggregate 625 count is not 625 gameplay tests.
