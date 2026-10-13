# Lossless transport repack

Current verification is in REPACK_VERIFICATION.json and repack-verification/. The older REPORT/RESULT and evidence remain historical, unchanged except physical gzip segmentation. They do not claim that the earlier Roslyn runs were MSBuild runs.

All original production and test C# bytes are unchanged. Each split gzip is consecutive original compressed bytes in at most 768 KiB parts; ordered path/size/SHA, complete gzip identity and decoded identity are checked before a temporary complete original gzip is materialized. No decoded large JSON is written to disk. The original C# loaders and expected comparison logic remain unchanged.

Dependencies now pin the current compressed slot3/slot4 releases, including their necessary transport-aware legacy test files. Missing or changed current-repository prerequisites are rejected without SDK invocation. Standalone standard-entry own-input negatives first preload a healthy temporary view, then remove or corrupt the original input while selecting an intentionally nonexistent SDK; both reject the original input before SDK use. Tool-owned temporary views are rebuilt so stale files cannot conceal a missing source. No formal fallback to historical workspace candidates is used.

Current fresh verification: complete original Roslyn regression suite, real compiled semantic mutants, original input fail-closed tests, transport fault tests, independent source/original evidence checks, and a fresh relocated same-repository formal run. The formal entry also ran actual dotnet restore/build/run with an empty NuGet source list and zero third-party package libraries. The original inplace test and production csproj files were used unchanged.

Reproduce from the complete single repository: set DOTNET_ROOT to the existing pinned 8.0.425 SDK directory, optionally GS_VERIFICATION_OUTPUT and GS_SDK_LOCK_ROOT, then run bash docs/gs-inplace-callers-20261013/reproduce-tests.sh. The command runs both the legacy explicit Roslyn full suite and the actual standard project fixture runs, and fails on any error. No SDK installation, GS ELF execution/emulation, Host changes, game networking, or NEW32/36 changes are included.
