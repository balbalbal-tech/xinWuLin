# SourceFonts failure cleanup

## Change

Only client/UI/SourceFonts.cs changes in production. A newly returned FontFile is owned locally until complete initialization publishes it in the existing cache. If initialization fails, the caller tries to dispose that unpublished object and rethrows the original exception. A cleanup exception is recorded diagnostically when possible, without replacing the original error. Cached/shared fallback objects remain borrowed.

The before source and AssetFile validator match fixed commit f247e84af4bbc7a625d116c2e4226058fbf7a888. Path validation, reads, size/format checks and successful caching semantics remain unchanged.

## Evidence

The official Godot 4.6.3 Debug API compile and the baseline/candidate managed builds/runs all exited 0. The same 21 ordered observations were executed in separate fresh processes. The baseline reproduces the missing explicit cleanup; the candidate performs the expected cleanup and preserves exception/cache/retry semantics. All 10 original logs, both complete result JSON files and a path-free execution projection are retained in tests/SourceFontsCleanup.Checks.

The fixture uses whole production sources and managed API doubles, not method excerpts or private-cache reflection. Synthetic font headers exercise the real AssetFile validator, but are not decoded fonts.

## Unmeasured boundary

No native allocation/refcount, font decoding/rendering, partially constructed native-object recovery, Prefab/GetImage or K-page lifecycle was tested. Official-API compilation does not establish those behaviors. See the fixture README for the prepare-only recipe and read-only saved-evidence checker.
