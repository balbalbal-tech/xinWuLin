> Parent integration completed: see `parent-integration.v9.json` and `preflight.v9.20261025.jsonl`. Component-only evidence below remains historical.

# Dacheng GS30/L1 authored passive configuration

Base: `9813d10462405b66724ea01497f58a6ca794faa5`. Configuration-only; **root actual Host build and deployed V9 preflight are pending**.

## Exact bounded change

The already-admitted source30/L1 passive uses the three original `damage_factor_z` values **5 / 10 / 20** through `DachengPassiveSource.Original`, rather than separate value-construction and Maximums literals. This is not a new passive, source level, effect executor, cost row, learn permission, or runtime admission. Source MaxLevel10 remains metadata; Type3 is raw source metadata and blank DamageType stays blank. Missing cost remains null, not zero.

Original script SHA `f35875b6ae08f616448a56833a65ab01dd20fac9c15575cc2fc0c97832f2ec7b`, blob `a923f1aee6aa94532f7fc2d0ad1ee070b8b3abbc`, at original commit `5988037fa7f800370581c30c23d3b12a37655a9c`. Exact curves and all three produced records are in `source-evidence.json`.

The existing manifest/group/level/catalog/identity validation is factored from `TumoSourceConfig.ReadGroup` into static preparation. Its complete manifest loader and validation statements are retained verbatim. Prepared query budgets are copied, not exposed as mutable manifest arrays. The new reader uses `SourceSkillLiteralReader` only, preserves the per-category terminator budget, and uses only the pure `ReadManaPointCost` classifier. The legacy Lua APIs retain their previous path but are not called by this consumer or corrected checks. The manifest remains required and unchanged; independently hard-sealed original script/helper paths cannot be replaced by the NEW runtime-cost profile.

**Operational boundary:** this consumer no longer requires a native Lua VM to load/query the originals. Native-library/load/query failures are intentionally not preserved. Selected pure contribution calculations now share the original source dependency. We do not claim every old operational failure case is identical. Whole-manifest static failures and the exact source/pure errors are preserved where shown by the narrowly scoped checks.

All fixed receipt/witness105/110/120, baseline100, divisor100, bounds1000000, checked arithmetic/truncation, clamps, fresh L1/route0 gates, no-stack/no-free-heal, revisions, owner/error contracts, stored grant/serialization fields, and existing Parse exact-record gate are unchanged. Only the Host source-loading lambda is deduplicated; no Host csproj or resource changes.

## Evidence, not gameplay

The small component links three actual production files against a frozen copy of current actual Host output DLLs. Test-only CS0436 suppression is explicit because those linked types shadow the old dependency Host. The changed Host policy and V9 runner await the root graph build. No full source-tree copy was created.

Component build: 0 warnings, 0 errors. Checks cover exact values and fresh projection, six relevant bound projections, inactive bounds, pure no-stack/no-free-heal/clamp/revision behavior, 46 exact source/pure rejections, ten isolated static manifest failures, and unchanged parameters under the existing NEW cost-only variant. The latter initializes the configuration only; it does not repeat runtime-profile startup checks or execute gameplay. No store, character, clock, RNG, or original script ran.

Two initial calls to the existing legacy `ReadDacheng` stopped at `DllNotFoundException` while creating `business_lua`, before any VM/script load or execution. No native library was supplied or retried. One complete raw stop stack is retained in `validation.json`. After static transitive-path auditing, all corrected runs use the nonexecuting path; this correction is recorded, not hidden.

## V9 closure and root integration

V1–V8 historical files remain untouched. V9 updates the existing TumoSourceConfig pin and adds five reviewed paths: three Dacheng consumer sources plus the existing Dacheng script and source-manifest. Totals: **61 reviewed source / 43 resources / 29 runtime sources / 26 cost rows**, with six independent deployment-file pins. Six newly raw-byte-pinned paths, including expected.v9.json, require checkout protection; TumoSourceConfig was already V8-pinned. See `preflight-lock-delta.v9.json` and `root-integration-checklist.json`.

The runner adds only source values, a read-only pure fixed-grant projection, and deployed original/manifest evidence: expected76 lines, with all72 prior V8 noncheckpoint observations unchanged. **No current V9 deployed result is included or claimed.** Root will build/integrate the actual graph, verify byte protection, run the narrow config-only preflight, compare prior observations, and produce a separate dated result.

Component reproduction from an integrated source root:

```sh
dotnet build tools/dacheng-passive-configuration-integrity/DachengPassiveConfigurationIntegrity.csproj -c Release --disable-build-servers -m:1
# Default dependency directory is the already-built actual Host Release/net8.0 output.
dotnet tools/dacheng-passive-configuration-integrity/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll .
```

The source30 contribution gap is closed by this packet if root integration passes; this is not a claim that all SKILL configuration gaps are closed.
