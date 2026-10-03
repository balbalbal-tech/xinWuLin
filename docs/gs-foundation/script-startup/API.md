# Script startup catalogue API

Namespace: `Recovered.GS.ScriptStartup`; module: `server/GS/ScriptStartup/Recovered.GsScriptStartup.csproj`.

## Source observations

`Recovered_TableObservation` has four immutable factories:

- `Recovered_FromVerifiedBytes(rawBytes, profile, expectedSha256, expectedGitBlobSha1?)`
- `Recovered_NotSupplied(profile)`
- `Recovered_KnownOpenFailure(profile)`
- `Recovered_Unknown(profile)`

The opened factory validates an owned byte snapshot. Obtain expected hashes from trusted source evidence; computing a digest from arbitrary input just before calling this API does not independently prove provenance. The optional Git-style digest is a content check. The module calculates it even when no expected Git blob is supplied, and labels it `CalculatedGitBlobSha1`.

Table observations do not select loose versus package precedence. The caller supplies the source observation for the corresponding fixed target path. Other source roles, actual open attempts and package containers belong to the separate source adapter.

## Catalogue operations

`Recovered_ScriptStartupCatalog.Recovered_ReadScriptInit(source, selector, observations)` binds the query to the original bytes `\settings\script_init.txt`.

`Recovered_ScriptStartupCatalog.Recovered_ReadManifest(source, selector, observations)` binds it to `\data\settings_s.pak.txt`.

Both require the existing `Recovered_TableSelector` and an explicit array of `Recovered_SelectorObservation`. There is no default selector and no extension-based inference. A proven cold state with two known config-open failures can select plain through the proved original default; an unknown warm state cannot. An already initialized selector accepts an empty observation array without reloading. The module does not fabricate missing observations.

`Recovered_CatalogResult<T>` reports:

- `Status`: ParsedPlain, EmptyTable, NotSupplied, KnownOpenFailure, UnsupportedUnknownInput or UnsupportedSelector
- immutable profile/content digest metadata and source byte count
- nullable `SelectorDecision`: exact route, selected factory flag and observations consumed
- `SelectorStateAfter`, defensive `Recovered_CopySelectorSourceHashes()`
- parsed source dimensions, projected row count and candidate count
- defensive `Recovered_CopyRows()` with immutable row objects

Unsupported/absent results contain no projected rows. Dimensions are zero unless a plaintext table was actually parsed. EmptyTable therefore has dimensions zero; the selector decision retains whether a transform flag was selected before the original empty-file early exit.

`Recovered_ScriptInitRow` exposes original one-based row, Enable status/value, Script/FuncName statuses, defensive clipped byte accessors and `IsCallCandidate`. Status 1 means nonempty; -1 is an empty dense cell; 0 means out of range (including missing header). Enable defaults to zero for -1/0. Header lookup is byte-exact and first-match. Fields on a disabled row are catalogue inspection previews, not original getter/call events.

`Recovered_ManifestRow` exposes original row, column-four status, defensive 255-byte name accessor and `IsRegistrationCandidate`, meaning only the proved raw prefix test. Candidate order and duplicates are preserved. The API does not claim an original registry entry, an accessible source, loaded Lua or execution.

## Minimal composition (synthetic example)

```csharp
using Recovered.GS.ScriptStartup;
using Recovered.GS.ConfigurationSelector;

// Only a synthetic example. Real expected hashes must come from independently pinned evidence.
byte[] sample = "Script\tFuncName\tEnable\ncomment\n\\script\\sample.lua\tInit\t-1"u8.ToArray();
string sha = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(sample));
var input = Recovered_TableObservation.Recovered_FromVerifiedBytes(sample, "synthetic", sha);
var selector = new Recovered_TableSelector(Recovered_InitialState.ProvenColdStart);
var result = Recovered_ScriptStartupCatalog.Recovered_ReadScriptInit(input, selector,
    [Recovered_SelectorObservation.Recovered_KnownOpenFailure(),
     Recovered_SelectorObservation.Recovered_KnownOpenFailure()]);
// result.CandidateCount == 1; no registration, file read or script execution occurs.
```

The actual source tests use original package/loose SHA256 values and original selector bytes through its existing allow-field-only projection. The module itself has no package/disk/network API; only the test harness has explicit file arguments. Same-selector calls must be externally ordered; a result is an immutable snapshot, not a live view.
