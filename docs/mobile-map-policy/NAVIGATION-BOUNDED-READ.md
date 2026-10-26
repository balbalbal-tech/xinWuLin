# Navigation payload single-handle bounded read

## Shipping consumer evidence

`client/Business/BusinessMain.MobileBootstrap.cs` calls `MobileOnePathState.LoadNavigation` for both the one-path motion and repeated-motion paths (reviewed lines483/493). `client/Networking/MobileBootstrap/MobileOnePathState.cs:31` calls `NavigationMesh.ReadPayload`, verifies the configured scene identity, and constructs native navigation. This is not an unused helper or only a QA entry.

The previous shared reader checked `FileInfo(path).Length`, then separately called `File.ReadAllBytes(path)`. A growing/replaced file could force a larger allocation before DecodePayload rejected the resulting oversized array. The change opens one FileStream, captures Length once, checks the64MiB limit before allocating, reads exactly that size and checks EOF. Shrink/extra bytes fail with InvalidDataException `navigation_payload_changed`; initial oversize retains `navigation_payload_too_large`. Ordinary filesystem open/read exceptions remain filesystem exceptions. `Load` delegates its redundant independent precheck to this same bounded reader.

The64MiB input and decoded expansion limits are unchanged. DecodePayload is byte-identical, including gzip detection by case-insensitive `.gz` suffix and the existing `navigation_expansion_limit` error. This does not promise an atomic snapshot against same-length concurrent rewrites, nor detect changes after its final EOF observation. It does not change map identity, admission, movement authority or saves.

## Dependency and ownership

This patch's exact NavigationMesh preimage is the already-reviewed spawn-radius candidate SHA256 `19d3405e214c18429ee1623b41f85c2eca3263eada1faa0e9f4885e365de2d74`. The entire radius fix is retained unchanged. Parent must apply after that preimage, not overwrite it from an older published Shared file. No root source tree, NPC files, full-client outputs or previous packet were modified. Compilation used isolated source-linked Shared inputs/output only.

## Reproduce

```
dotnet run --project tools/navigation-bounded-read-integrity/NavigationBoundedReadIntegrity.csproj -- client/assets/maps/10025_quanzhou/navigation.json.gz client/assets/maps/10008_quanzhoufuxi/navigation.json.gz
dotnet build shared/Jianxia2.Shared.csproj
```

Sixteen checks passed with the two real nav inputs: deterministic streams exercise exact/partial reads, single Length access, growth, truncation and rejection before reading;64MiB input boundary, oversized sparse file, ordinary/gzip parity and compressed expansion limit are covered. Test-only reflection reaches the private stream reader to make races deterministic rather than rely on flaky filesystem timing. The real25/8 loads remain native. Shared compiled with0 warnings/0 errors. No client rebuild, gameplay/GPU or engine run occurred.
