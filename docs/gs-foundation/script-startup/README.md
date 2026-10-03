# Byte-only script startup catalogue

## Verified outcome

The own C# reader produces **0 table-driven call candidates from pinned loose `script_init.txt` and 2 from the settings package member**, using the actual original selector observation (`Switch=0`). Both source profiles contain two data rows. Their different Enable values and source hashes remain separate.

| Profile | Bytes | SHA256 | Data rows / call candidates |
|---|---:|---|---:|
| loose | 156 | `1451eca5343a5ec271ac054ebd0e9612361825c199685e177087b2d39859ee72` | 2 / 0 |
| settings-package | 155 | `5cff54e112ce8bd35648e7c003bb46f22a1c124b438d9a4d43b27496872e9bb8` | 2 / 2 |

This count describes only the `script_init` nonzero gate. The independent hardcoded datacenter initialization attempt, conditional old_sys/autoexec path and their dependencies are described in the [source contract](../../gs-server-authority/script-registry/README.md). Zero table candidates does not establish that all startup scripts are disabled.

The optional original `data/settings_s.pak.txt` is **NotSupplied** in this input profile. The catalogue never substitutes a made-up manifest. Manifest parser tests use explicitly synthetic bytes. There is no OS scan, directory-order guess, filename transcoding, in-memory registry or Lua host in this slice. It does not assert that a name was registered by original GS, that a Lua source is readable or that a function executed.

## Original contract → implemented subset

GS source pin: `5988037fa7f800370581c30c23d3b12a37655a9c`; committed source audit: `dca9231faf44f0b65d9763a42108ca30b4b10d34`.

- `0xd78bd6` consumes script_init rows **3..height**, using exact first matching header names `Enable`, `Script`, `FuncName`
- `0xf5ae5c..0xf5af19` named integer getter uses **32-byte capacity**; only cell status 1 passes to `atoi`, otherwise it writes the caller's default, here zero. The new code preserves only the defined signed-32-bit numeric subset and rejects overflow
- The nonzero gate at `0xd78d61..0xd78d66` includes negative values. Script capacity is **128** (127 data bytes), function capacity **64** (63 data bytes)
- `0x6f5de2` manifest consumer uses rows **3..height**, numeric column **4**, capacity **256** (255 bytes), and raw prefix `\settings\static_script`. There is no extra path-segment or extension rule in this branch. Matching duplicates and source order are retained
- Existing `KTabFile` supplies the already frozen byte parser, exact case-sensitive header lookup, dense ragged-row empty cells, status 1/-1/0, blank lines and terminal-TAB behavior
- Existing `Recovered_TableSelector` is called with the **exact original table path and actual byte count**, explicit caller observations and state. Transform, unknown state and unknown/insufficient observations return `UnsupportedSelector` without parsing. No extension heuristic or caller-supplied `plain=true` bypass exists
- Zero-length opened table uses the original selector's `EmptyTableSuccess` route. Its result is `EmptyTable`, even if the factory had selected transformation; no plaintext parser is called

All new class/method names carry `Recovered_`: these semantic catalogue types have no claim to original C++ class names. The only original named reader reused here is the separately proved `KTabFile`.

### Inspection previews versus original actions

All data rows expose clipped Script and FuncName bytes for inspection, including disabled rows. **The original consumer only performs those two getters when Enable is nonzero.** Disabled fields in the catalogue are explicitly previews; they do not represent a performed GS read/call. Missing/empty names are retained and a nonzero Enable remains a call candidate; the catalogue does not invent a validation rule or claim the downstream helper succeeded.

Candidate counts preserve duplicate rows. Registration identity, name hashing, collision policy, file opening and Lua loading are deliberately not simulated. A later registry adapter must recover/use those distinct states rather than promote these candidates into success records.

## Boundaries and safety

`Recovered_TableObservation` verifies SHA256 against caller-supplied source evidence, optionally checks a Git-style blob SHA1, and takes a defensive byte snapshot. Profile labels are caller descriptions, not independent proof of origin. A computed blob identity for a package member is not a claim that it is the loose Git object. Source mismatch throws; it is never converted into a missing-file observation.

No original text file is decoded as a whole. Path/function results remain byte arrays, even if capacity truncation splits a multibyte character. ASCII is used only for fixed field/path literals and the Git content header. Display encoding is a separate consumer choice.

NEW safety bounds: 1 MiB per supplied source, 10,000 data rows (plus two headers), preflighted before dense table allocation; existing 1,000,000 dense-cell limit, at most two explicit selector observations, 128-character profile labels without control characters. NUL bytes can be held in an opaque source observation, allowing unknown/transformed input to be classified first; a confirmed-plain parser then rejects NUL. Integer overflow, invalid digest, invalid input and resource-limit violations throw without returning partial rows. These safety differences do not claim original behavior for undefined/unsafe inputs.

Table availability is explicit: NotSupplied, KnownOpenFailure, Unknown or OpenedVerifiedBytes. Only known table-open failure is sent to the selector as `tableOpened=false`. NotSupplied and unknown input leave the selector untouched. Empty opened bytes remain different from missing bytes.

The module owns no filesystem/network access, package mounting, hot reload or service process. An existing selector instance is retained by the caller; subsequent observations cannot silently replace its cached initialization. Caller order matters: in the original startup route the optional manifest stage precedes script_init. A stream-stage initialization retry cannot retroactively change the factory flag for the current table. Calls sharing that mutable selector must be sequenced by the caller. Parser exceptions can occur after selector initialization, so they do not roll back its already observed state.

## Verification

The 49-case deterministic Python oracle uses the frozen own plaintext reference plus the audited consumer rules: 53 projected data rows, original profiles, missing/duplicate/case-mismatched columns, missing/empty cells, negative/non-numeric/overflow/truncated Enable, 127/63-byte field clipping including raw high bytes, line endings, blank lines, duplicate rows and manifest prefix quirks. It is an independent own implementation, not original GS execution. C# never invokes Python.

The C# harness also tests unknown/warm selector states, exact-path comparison, cold missing observations, stream retry/fixed factory flag, no automatic reload, no supplied manifest, source hash failures, copy isolation and budget boundaries. Its optional original-input mode reads the exact settings package and specified loose table, invokes the existing selector's allowed-field projection in memory, and checks the original SHA256 identities. It does not print/store full selector config or any unrelated field values.

[validation.txt](validation.txt) records the final counts; [source-evidence.json](source-evidence.json) records original inputs, old reader hashes and the additional bounded integer-getter witness. The existing readers were privately copied byte-for-byte for staging builds; their source files in target were not changed.

### Reproduce after integration

Use the already installed official .NET SDK; no package dependencies are fetched beyond the SDK framework. Build outputs are configured **before Sdk.props** under repository `runtime/gs-foundation/script-startup/{obj,bin}/{module,tests}`.

```sh
# Point to your existing official .NET SDK and existing NuGet configuration.
export DOTNET=/path/to/official/dotnet
export NUGET_CONFIG=/path/to/existing/NuGet.Config
export DOTNET_PROCESSOR_COUNT=2 DOTNET_GCHeapHardLimit=0x20000000
$DOTNET build tests/GsFoundation.ScriptStartup/Recovered.GsScriptStartup.Tests.csproj \
  -c Release --configfile "$NUGET_CONFIG" --disable-build-servers -m:1 -p:UseSharedCompilation=false
$DOTNET runtime/gs-foundation/script-startup/bin/tests/Release/net8.0/Recovered.GsScriptStartup.Tests.dll \
  tests/GsFoundation.ScriptStartup/oracle.json \
  ../inputs/gs-packages/settings_s.pak \
  ../inputs/gs-script-registry-source/settings/script_init.txt
python -B tests/GsFoundation.ScriptStartup/generate_oracle.py \
  --authority-root docs/gs-server-authority \
  --elf ../analysis-inputs/SO2GameSvrD.static-derived.elf \
  --output runtime/gs-foundation/script-startup/oracle-regenerated.json
cmp tests/GsFoundation.ScriptStartup/oracle.json runtime/gs-foundation/script-startup/oracle-regenerated.json
sha256sum -c docs/gs-foundation/script-startup/FROZEN.sha256
```

Omit the final two test executable arguments for portable embedded-fixture mode. Omit `--elf` for oracle regeneration without the extra actual-ELF witness check. Both oracle modes emit identical bytes. CLI integration is a separate next stage; no command or existing server was changed here.
