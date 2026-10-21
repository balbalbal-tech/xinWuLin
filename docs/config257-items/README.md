# Candidate257 immediate medicine configuration consumption

Base commit: 81a39eacd1a712be0c3163daddf09d4bfdab67ed. Rebuilt after a cloud workspace loss on 2026-10-21; previous PASS results are not reused.

Three existing Online files now consume a common SHA-pinned GBK usable.txt tuple parser instead of separate fixed line offsets/literal return fields. A new generic immediate-percent definition handles the already-supported HP/MP arithmetic. Current Root HP105/MP110 restoration, inventory template creation and item-shape validation consume its data. The next small increment also makes both legacy Max100 restoration helpers consume this same verified source percentage, eliminating their remaining literal 60 arithmetic.

Safety remains bounded: only two original medicines in live grants; source hash, no scripts/additional effects/duration, PK -1 and replacement1, validated integer domains, no revival/full use, checked arithmetic, original Root and Max100 guards. Source cooldown values are retained without inventing their units. Ownership, fixed v1 instances4–7, supply rights, receipts, canonical/profile hash, transactions and persistence schemas are unchanged. No trading, arbitrary grant or skill/weapon/quest expansion.

Configuration variation uses isolated synthetic rows only: new tuple999/35percent/stack20 uses the generic parser/handler. This does not authorize its production grant. Runtime Load always checks original SHA256 3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7.

Tests freshly executed after reconstruction: restored original suite448 passed; after the legacy-helper increment, current suite454 passed (supersedes448, not additive), including all Root and Max100 legal-before equivalence, invalid profiles/full/dead, GBK invalid byte, row reorder, unknown effect/script/duration, duplicate tuple and bad source SHA. The entire Host and RootMedicineDefinitionIntegration were freshly rebuilt (0 warnings, 0 errors, explicit exit0). RootMedicineDefinitionIntegration229 checks plus8 historical-ledger groups freshly passed against a read-only historical cloud fixture, with its file hash unchanged. No historical PASS is reused.

Raw save fixtures and credentials are excluded from this patch and backup. No Windows execution, Git commit or push. Further verification logs must record explicit process exit.

## Reproduction and evidence

Pure suite: `dotnet run --project tests/ImmediateMedicineCatalog/ImmediateMedicineCatalog.csproj --disable-build-servers -p:UseSharedCompilation=false -- <pinned-usable.txt>`.

Complete Host-linked build: `dotnet build tests/RootMedicineDefinitionIntegration/RootMedicineDefinitionIntegration.csproj -m:1 --disable-build-servers -p:UseSharedCompilation=false`.

Historical model/receipt suite: `LD_LIBRARY_PATH=<source-built-lua55> dotnet tests/RootMedicineDefinitionIntegration/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll <read-only-test-save>`. It tests the persisted model, replay and private proposals, not TCP transport or actual disk-replacement fault injection. Runtime source libraries/resources and isolated DOTNET_CLI_HOME are prerequisites.

Fresh logs: evidence/final-pure454.log, evidence/rebuilt-host-build.log, evidence/rebuilt-root-integration.log; matching .exit files are all zero. Earlier rebuilt-pure448 is superseded by final454, never summed.
