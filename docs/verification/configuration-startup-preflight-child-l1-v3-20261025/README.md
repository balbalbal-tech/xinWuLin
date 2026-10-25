# Configuration-startup preflight v3: existing child L1 + left-pearl snapshot

This is an additive lock/result refresh for the combined configuration batch over `725cc366bf7a1cf9fd0c3df24a832fd8aabe48e3`. It does **not** rewrite `expected.v1.json`, `expected.v2.json`, the dated original preflight JSONL, or the V4 historical verification report.

The existing runner now selects the SHA-256-pinned `expected.v3.json`. Its existing `Content Include="expected.v*.json"` already deploys this file; no preflight project edit is needed.

## Exactly which current input gates change

V2 has 19 reviewed sources, 38 embedded resources and 29 runtime source files. Its only changed existing byte pins in this combined batch are:

1. `server-business/Online/Jianxia2.BusinessHost.csproj`: one new sealed child snapshot resource.
2. `server-business/Online/SourceItems/CanonicalItemSourceBytes.cs`: the previously reviewed explicit left-pearl LF handling. Existing CRLF callers are unchanged.

The five child providers/compiler were **not** previously in the preflight's reviewed-source list. V3 adds their entire narrow row-construction closure (12 code files), and the two changed left-pearl restriction code files. It adds the new child snapshot and the unchanged prior Luohan child snapshot to deployed-resource verification. Totals: **33 reviewed sources, 40 embedded resources, the same 29 runtime sources / 26 runtime cost rows**.

`consumer-impact.v3.json` gives exact before/after hashes, every newly consumed raw-byte path and the inspected current consumers. The completeness lock, unified query's five Python reader pins, V1–V4 skill query catalog and optional table-default catalog declare none of these changed production inputs. They remain untouched. Historical task verification receipts containing the old Host project hash are observations, not current reject gates, and remain intact.

There is no latest-file discovery, automatic trust refresh, runtime fallback or silent pin substitution. Future source changes require another reviewed lock snapshot.

## Narrow additional preflight observations

After all source/resource/runtime-source pins pass, the existing safe startup/configuration calls run unchanged. The runner additionally invokes only `JiayeSource.Row(179/180,1)`, `WeituoSource.Row(182,1)` and `WenshuSource.Row(184/185,1)`, comparing each serialized row to its frozen pre-change SHA-256. These calls select no target, ownership or admission policy; they invoke no `Resolve`, `Select`, RNG, service, cast, world/store or listener.

```sh
dotnet build tools/configuration-startup-preflight/ConfigurationStartupPreflight.csproj -c Release --disable-build-servers -m:1
dotnet tools/configuration-startup-preflight/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll --source-root <repository-root>
```

Actual Host plus preflight compilation passed (zero warnings/errors, 72 project outputs). The preflight exited zero with empty stderr. All five full row hashes pass. Every earlier non-checkpoint observation remains exactly equal after excluding the five new row observations and two newly reported child resources.

Nine focused failures (eight changed-source inputs, including the new reader/binder/providers, existing helper and Host project; one altered v3 lock) reject **before any consumer output**. No original GS/Lua, Host entry point, gameplay, listener or RNG ran. `verification.v3.json` and `result.v3.jsonl` are new dated evidence, not replacements for earlier receipts.

All 33 reviewed source hashes were also checked against the parent's combined source mirror after the run. The original 13-file skill deliverable remains byte-frozen. The parent owns final shared Host/PDB integration and Git publication. The exact newly sealed raw-byte paths in `consumer-impact.v3.json` require effective `-text` checkout protection, including code—not just the resource or lock JSON.
