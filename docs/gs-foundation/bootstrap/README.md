# GS configuration bootstrap: explicit read-only inputs

This slice composes the committed Pak, Configuration, Files and Lifecycle modules into a small configuration inspection library and a standalone .NET CLI. It does not replace `Program`, execute original GS, start the lifecycle, open ports, contact services, read `servercfg.ini` connection values, evaluate Lua, select arbitrary TAB decryption modes, or use worlddb/derived data.

`ServerReady` is always **false**. `ConfigurationReadSuccess` is a separate NEW inspection result: the package INI parsed, and the required GS version was obtained with a nonzero value. Original Init ignores the package loader's normal return value; our inspection requiring a parsed package list must not be presented as a recovered full Init predicate.

## Actual supplied-source result

The checked original files belong to the pinned GS source input set (`5988037fa7f800370581c30c23d3b12a37655a9c`). Four explicit host file bindings are supplied; there is no scan of a deployment directory:

- Original `server_package.ini`: 105 bytes, SHA256 `7b698beadf13a51bd1e78b2e165e9cc7efb72532a703d974960d74a08ab79b01`
- `settings_s.pak`: 3,532,496 bytes, SHA256 `3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0`
- `maps_s.pak`: 27,162,910 bytes, SHA256 `97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585`
- `serverlist.pak`: 4,673 bytes, SHA256 `a71eee3d221b7213da36b4755352789d3c7f0fe960b0cd790299e64faa8f760d`

The original five named entries produce: key0 serverlist **rejected PACK signature**; key1 update **not supplied**; key2 settings **mounted at index0**; key3 maps **mounted at index1**; key4 script **not supplied**. The first absent key5 stops enumeration. Not supplied means absent from this explicit catalog, not a claimed filesystem-wide absence. The separately recorded source-directory metadata confirms update/script were absent in that pinned repository listing; the library does not scan or infer this itself.

The required original member is `\settings\gs_version.ini`, 30 bytes, SHA256 `9eafb14d3875150aecca7bc03277d8f0c33a87e2de46d2d3c930bac4ed88e586`. Its original `[version]` key is **`GameSvrVerion`**, and its value is **309**. The typo and case are preserved. It is read through the mounted settings archive, not hardcoded. A source fixture edit changes both the reported value and byte hash.

## Proven boundaries and explicit limitations

See [version-evidence.md](version-evidence.md) for exact ELF addresses, strings, bytes and branch explanations. The required version read at `0x452308..0x4523b2` defaults to0 and rejects0, not all negative integers. The original getter uses decimal `atoi` behavior; the reused parser supports its documented bounded subset, including numeric-prefix parsing and NEW overflow rejection.

Package startup calls `0xf5590e("\\server_package.ini", "Package", 1)` at `0x452259`. It reads numeric keys0..31 in order, stops at the first absent/empty value, skips a failed package and continues. Both Path and package-name getters use64-byte buffers, thus at most63 data bytes. Successful package indices are compact and differ from configuration keys. Existing source selection preserves loose-before-package and first successful mounted match. A successfully opened malformed loose file does not fall back to PAK; a selected corrupt package member does not fall back to a later matching package.

The supported package Path subset is absolute, nonempty and without a trailing separator; names must be leaf names. Actual `Path=\data` is covered. Original missing-Path cwd fallback, empty-Path unsafe access and trailing-separator append anomalies remain **unsupported**, not silently repaired. The module appends the proven `/` only in this supported subset. The optional original relative `version.ini` / `[Version] Upper` is explicitly not resolved or read because original cwd handling is not implemented. No resulting effective Upper or complete original initialization is claimed.

The library uses supplied immutable bytes only and has no filesystem APIs. `ConfiguredInputs` records every supplied source identifier, virtual path, size and SHA256. Per-file observations retain read status, selected origin and decoded-content hash. A selected-package decode exception is reported without fallback; the frozen source-reader exception API does not expose a completed origin record for a failed decode. Mount errors from the bounded reader can include NEW integrity/safety checks, and are not all described as original loader rejections. Only the witnessed KAPK signature rejection receives that label.

Lifecycle is reused only for machine-visible `FidelityStatus` limits; no clock/tick or startup callback is invoked. `Unsupported` records unresolved cwd, services, credentials, TAB/KAes, Lua and cache boundaries. Reported success does not imply any of them ran.

## Input and resource safety

The NEW catalog limits are at most34 entries (two audited loose INIs and32 supplied packages), at most8MiB per INI and512MiB total supplied bytes. Input enumeration is bounded to35 observations before rejection, including an infinite enumerable. Repeated package keys reuse the same immutable archive object; `UniqueMountedArchiveCount` and `RepeatedMountStoragePolicy` disclose this memory adaptation while preserving ordered mount slots. Original resource/ABI ownership is not claimed.

Only `--package-config FILE`, `--gs-version FILE` and `--pak VIRTUAL_PATH_HEX FILE` select host inputs. CLI options are fully validated before any content reads. A configuration value, extracted member name or virtual lookup is never converted to a host filesystem path. There is no directory argument, recursive discovery or hidden fallback. Per-file size and cumulative remaining bytes are checked before content allocation. The CLI rejects33 package bindings before reading the first file. The two permitted loose virtual INIs are fixed; normalized `servercfg.ini` host basenames are rejected to prevent accidental selection.

The CLI is for explicitly selected ordinary non-secret files in our controlled input set. Sequential symlink/reparse-point observations are rejected, but the attribute check and subsequent open are **not an atomic sandbox against hostile concurrent replacement**. Directory/device checks do not establish exhaustive Unix FIFO/special-file detection; untrusted filesystem trees, special files, hard-link provenance and malicious concurrent mutation are unsupported. No system settings or execution sandbox are changed. Host path labels in CLI output are the caller's explicit bindings, not credentials or file contents.

## Reproduce from repository root

Use the already provisioned official .NET8 SDK. No package download is needed; the test NuGet config has no feeds.

```sh
export DOTNET=/path/to/official/dotnet
export GS_PACKAGE_INI=/explicit/input/server_package.ini
export GS_SETTINGS_PAK=/explicit/input/settings_s.pak
export GS_MAPS_PAK=/explicit/input/maps_s.pak
export GS_SERVERLIST_PAK=/explicit/input/serverlist.pak
export GS_ELF=/explicit/input/SO2GameSvrD.decoder-verified.elf
bash tests/GsFoundation.Bootstrap/run-tests.sh
```

Unset all four input-file variables to run synthetic fixtures only. The four original-file variables are all-or-none; only the named files are read. `GS_ELF` is optional and is read/hashed only by the static verifier, never launched. For pre-integration staging, `GS_DEPENDENCY_ROOT` may identify the committed `server/GS` folder. Otherwise that repo-relative folder is used. The script snapshots only the four named modules' `.cs`/`.csproj` files under `runtime`, records their hashes and builds the copies. It does not write to the dependency repository.

After the build, a read-only CLI invocation is:

```sh
"$DOTNET" runtime/gs-foundation/bootstrap/bin/cli/Debug/net8.0/GsConfigInspect.dll \
  --package-config "$GS_PACKAGE_INI" \
  --pak 5c646174615c73657474696e67735f732e70616b "$GS_SETTINGS_PAK" \
  --pak 5c646174615c6d6170735f732e70616b "$GS_MAPS_PAK" \
  --pak 5c646174615c7365727665726c6973742e70616b "$GS_SERVERLIST_PAK"
```

CLI prints JSON to stdout:0 means this configuration inspection succeeded,2 means missing/unsupported/failed configuration reading,64 means rejected CLI inputs. These are NEW tool exit codes, unrelated to original GS main's exit conventions. Every report keeps `ServerReady=false`.

Build outputs are configured before SDK props under `runtime/gs-foundation/bootstrap/{obj,bin}/{module,tests,cli}`. Copied dependencies also build within that runtime subtree. The CLI lives under `tools`, tests under `tests`, so no top-level Program or generated AssemblyInfo enters `server/**`.

## Validation and frozen evidence

Final validation: **10 scenarios / 54 C# assertions**, **17 CLI checks**, **23 direct ELF checks**, with both builds at0 warnings /0 errors.

The final fixture set covers nonzero success, missing config/version, zero/blank/non-numeric values, negative-version acceptance, exact key spelling, stop-at-gap/empty/31,63-byte getter truncation, named missing/rejected packages, no parse/decode fallback, source edits, input ownership, bounded infinite enumeration, repeated mount storage and actual original byte/hash/origin results. CLI checks cover explicit bindings, pre-read argument/path/count validation, sequential symlink rejection, ordinary-file size and aggregate budget guards, and the real four-file read. Static byte checks revalidate the fixed ELF and decisive version/package facts.

Recorded evidence under `docs/gs-foundation/bootstrap/evidence/` is frozen. All rerun logs, JSON and temporary/sparse fixtures go only to `runtime/gs-foundation/bootstrap/acceptance/`; running tests does not overwrite docs or checksum files. The sparse budget fixture is rejected before its content is allocated/read. Formal implementation review records findings and fixes separately from the final test evidence. This is a configuration-reading acceptance result, not original GS execution, complete Init, network service readiness, gameplay or client compatibility acceptance.
