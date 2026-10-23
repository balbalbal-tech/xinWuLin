# MonsterSourceParameters source-health-v2 trace fixture

This test-only correction follows source-health commit `315c144012ae9e26c05c32d93dca5ad1818cbd8a`. That commit removed the synthetic Endurance multiplier10 and uses original GS life144. The old test's third HP input was `TargetHealth.MaxHp`, so its fixture silently changed from `[1,20,1440]` to `[1,20,144]` while its historical golden remained unchanged.

Independent freshly compiled identical probes against historical/current reconstruction Host snapshots reproduce old default `851b5163f7612e9dcb876a4ab1f8fbbf0cc3b193b2698e264dd0e98edeec56ff` and current default `7ead00b5e945c923cffd45bed4696c6aaabdd5fc0f61caed8e5db94b7d91f7a0`. First difference is trace1028 (zero-based), skill2336, seed0: HpBefore1440/144, Damage206/144, HpAfter1234/0. All3084 traces differ only in HP and HP-capped damage fields, including settlement copies. Both snapshots given the same explicit `[1,20,144]` produce byte-identical complete traces and the latter hash. Each independent probe passes9254 checks. This is not a formula, RNG, enum, initialization-order or environment regression.

The default test now fixes `[1,20,144]` and uses the versioned source-health-v2 golden. Before trace calculation it checks the complete original descriptor, configuration/resource identity, runtime/save policy labels, and exact policy144×1. Negative tests mutate all12 descriptor fields, all5 health policy fields, and4 identity labels. An optional explicit expected digest remains for differential checks but cannot bypass the unconditional provenance gate.

Pinned origin: GS revision `5988037fa7f800370581c30c23d3b12a37655a9c`, `settings/npcs.txt`,699994 bytes, table SHA256 `914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47`, physical row48 无赖, row SHA256 `755c855309ad8a6c7100c9c99ab823acc59e7b2015605d409ac8e7609857c252`, column5 生命=`144`. Descriptor SHA256 `6f98aa6898d853e056fad15915ea60c3f955ca142852b2b77e0af9c7c96a4f40`. Display IDs1183/4058 are the existing explicit adapter, not a newly recovered GS foreign key.

Run from repository root with .NET8/Lua configured:

    dotnet run --project tests/MonsterSourceParameters/MonsterSourceParameters.csproj -c Release

This preserves original loader rejection, coefficient/truncation/overflow, probability, RNG schedule and full trace checks. No production files, admissions, state effects, world/Store transaction, deployment or saves change. Tests execute managed settlement only, not an end-to-end live cast. Raw GS source and full trace dumps are intentionally not included in this test/docs patch.
