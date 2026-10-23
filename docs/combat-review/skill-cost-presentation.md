# Current admitted skill cost in support text

Baseline: keyboard checkpoint cdd431466387a5739febed699c4ef6fb16909be9; offline cost checkpoint 61ed85f31834a0ef0927ec84e163413ecb35dacd remains separate and does not grant higher levels.

Eight support descriptions formerly embedded MP1/3/4/5/10 even when a permitted NEW-test-variant startup configuration changed the cost. The primary cost field and authoritative debit used the changed value, while the shortcut tooltip and skill panel description contradicted it.

The production view now prefixes root-combat support descriptions with existing CostText, derived from the selected admitted definition and resource owner. Eight MP literals are removed. Unknown costs remain unknown; gas and aggregated_qi are not relabelled as MP. Per-skill original damage factors, cooldown/execution limits and missing-feature statements are retained. No protocol, gameplay admission, resource arithmetic, damage or skill-level capability changes.

The standalone test links the complete actual view and references actual Shared configuration/admission code. Only the immutable networking cooldown snapshot is stubbed. Run separate processes for immutable startup modes original, eight-variants, and upper-boundary. Each covers all26 admitted L1 definitions, resource labels, unknown catalog/selection, invalid definitions, pending state, and invalid zero/negative/above-bound cost fixtures through the real parser. The eight changed fixtures exercise every formerly stale MP description. Upper-bound fixtures test MP1000000, gas10 and aggregated_qi3. Variant fixtures test presentation only; they do not verify altered original script bytes or authorize host execution. Original source scripts are never executed.

Fresh validation completed with the actual Shared project and the linked production view: build succeeded with zero warnings and zero errors in 6.04 seconds. Three independent processes (original, eight-variants and upper-boundary) each passed 287 checks over all 26 admitted L1 definitions. The 189 frozen inputs matched before and after execution. The rejection and boundary cases are part of those checks, not additional totals. A full Client build and GUI tooltip observation remain outside this headless test.

## Reproduce

Use an isolated checkout of the stated baseline plus these four files and .NET SDK 8.0.426. From the repository root, build the test project with normal project references, then run each mode in a separate process:

```sh
dotnet build tests/MobileSkillCostPresentation/MobileSkillCostPresentation.csproj --disable-build-servers -m:1 -p:UseSharedCompilation=false -p:NuGetAudit=false
dotnet tests/MobileSkillCostPresentation/bin/Debug/net8.0/MobileSkillCostPresentation.dll original
dotnet tests/MobileSkillCostPresentation/bin/Debug/net8.0/MobileSkillCostPresentation.dll eight-variants
dotnet tests/MobileSkillCostPresentation/bin/Debug/net8.0/MobileSkillCostPresentation.dll upper-boundary
```

These tests write synthetic presentation fixtures only beside their isolated test output. They do not contact a server. Skill scope is still selected by ID; only the cost fields in these descriptions are dynamic. This does not establish higher-level costs or complete skill configuration/runtime coverage. The production view, test Program and project file are unchanged from the executed validation; only this documentation was updated afterward.
