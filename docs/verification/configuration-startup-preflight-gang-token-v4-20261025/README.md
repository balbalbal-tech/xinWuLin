# Configuration-startup preflight v4: gang-token restriction snapshot

Additive successor to the published v3 preflight at `0f20192a4959de431c2950db2ab1d5747536373e`. The existing runner changes **only** its manifest filename/default and exact manifest SHA-256; no preflight operation or observation changes.

`expected.v4.json` changes exactly two existing reviewed-source hashes:

- `server-business/Online/SourceItems/OrdinaryWeaponRestrictionEvidence.cs`
- `server-business/Online/SourceItems/SourceItemRestrictionConfiguration.cs`

These are the gang-token packet's only production-file edits. All other 31 source pins, all 40 resource pins, all 29 deployed runtime-source pins, the runtime configuration hash and all five child-L1 serialized-row hashes remain unchanged. No Host project or resource wiring changes. The v1/v2/v3 manifests and all earlier dated results remain byte-unchanged.

The separate gang-token packet supplies the detailed 20-row semantic evidence. This refresh does **not** repeat or claim that semantic test scope; it closes the current startup lock over the exact reviewed compiled source changes, then reruns only the existing read-only configuration preflight.

## Verification

```sh
dotnet build tools/configuration-startup-preflight/ConfigurationStartupPreflight.csproj -c Release --disable-build-servers -m:1
dotnet tools/configuration-startup-preflight/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll --source-root <repository-root>
```

The actual Host plus preflight probe compiled with zero warnings/errors. The preflight exits zero with empty stderr. Its **entire 60-line JSONL output is byte-identical to v3**, including checkpoint counts, 26 runtime-cost rows and all five existing child rows. The evidence SHA-256 remains `3c19edb71f4e8b76ea673bf58f68675900226ee342bff6ba79799192bd85b413`.

Substituting either stale v3 source independently rejects before any consumer output. Altering the v4 manifest also rejects before any consumer output. `lock-delta.v4.json` and `verification.v4.json` record exact pins and focused checks. The sole new raw-byte checkout-protection path is `tools/configuration-startup-preflight/expected.v4.json` (`-text`); both changed code files were already protected by v3.

No source admission, cost, gameplay, Host entry point, listener, RNG or original GS/Lua execution occurred. This was prepared in an isolated source copy; the parent owns final shared Host integration/PDB checks and publication.
