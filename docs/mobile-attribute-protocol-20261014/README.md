# Mobile attribute protocol84–87

This slice publishes one independent C# protocol project and its test project:

- `shared/MobileAttributeProtocol/`
- `tests/MobileAttributeProtocol.Tests/`

All fixtures, provenance, source contract, scripts and proof records live under `docs/mobile-attribute-protocol-20261014/`. No repository-root README, Shared.csproj, Host source, bin or obj file is part of this overlay.

The prerequisite `shared/MobileWorldProtocol` remains a separate project. Its five exact source/project identities are listed as existing dependencies in `PUBLISH_MANIFEST.json`; this slice does not publish another copy or define ObjGuid/Packet again.

The source-derived schema covers exact GUID8, all11 concrete property-array sizes, 84/85 LSB-first masks, 86/87 unsigned16 indices, raw32/raw64 union values, ignored padding and the different property callback behavior. It contains no GS semantic adapter, entity registry, cache scheduling, AOI recipient selection or network sending.

Verification: checked Debug/Release standard offline builds,6557 independently frozen source cases per configuration,121 guard/type checks,0 warnings/errors/packages. Both full actual streams hash to `e88045a32e838878269f979512aa66000b3439622fc66897c79268011698b152`. The independent review reproduced the same expected stream directly from source and raw payloads.

The comparator pins the exact fixture hash,2737656 bytes,6557 cases and IDs c00000..c06556. Fourteen coverage-tamper probes reject missing/duplicate/reordered/changed records, including edited expected plus synchronized metadata; normal Python and Python -O both pass. C# source and actual records were unchanged by that hardening.

Use `REPRODUCTION.md` for this repository layout. `source-contract/CONTRACT.md` contains the broader GS/mobile semantic design and explicit unresolved mappings; it is not a live runtime translation claim. `independent-review/` preserves the inspected technical review records.

## Published repository-layout gate

The final repository-layout gate passed with the standard serial, build-server-disabled wrapper: checked Debug and Release each compared all6557 source cases and passed121 guard/type checks, with0 warnings/errors and0 external packages. The actual stream hash remained `e88045a32e838878269f979512aa66000b3439622fc66897c79268011698b152`. See `REPO_LAYOUT_VALIDATION.json` and `repo-layout-proof/` for the verified receipt and small execution logs. This receipt covers the three protocol/test projects; it makes no Host/TCP or real-client interoperability claim. The documentation append did not modify any tested C#, project, fixture or wrapper bytes.
