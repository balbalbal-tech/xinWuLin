# Explicit .NET NPC pool configuration and lifetime CLI

`tools/GsNpcPoolInspect` is a new executable entry for the complete, explicitly selected **2000 deployment profile**. It reads original settings bytes, creates the actual compact cold pool, captures bounded actual held-state information, and releases every owned root in `finally` before emitting JSON. The normal request constructs exactly the first 199 roots. `--capacity-check-full` actually reserves all 1990 usable slots across ten source blocks and reaches the actual Full result.

This is a configuration/profile check and actual pool-lifetime probe. It is not complete server startup. It does not change `GsConfigInspect`, the self-written server `Program`, or Godot entry behavior. `ServerReady`, `FullServerReady`, `ActorActivated`, AI execution and world registration remain false.

## Explicit execution

Build the separate tool with the existing .NET SDK and existing repository modules, then run one of these forms using absolute host paths:

```sh
dotnet restore tools/GsNpcPoolInspect/GsNpcPoolInspect.csproj --configfile tests/GsNpcPoolInspect/NuGet.Config
dotnet build tools/GsNpcPoolInspect/GsNpcPoolInspect.csproj -c Release --no-restore

dotnet runtime/gs-foundation/npc-pool-cli/bin/tool/Release/net8.0/GsNpcPoolInspect.dll \
  --settings-pak /explicit/original/gs-packages/settings_s.pak \
  --profile /explicit/repository/server/config/gs-npc-capacity-2000/settings/game_setting.ini

# Directory mode opens only the fixed settings_s.pak child, without scanning.
dotnet runtime/gs-foundation/npc-pool-cli/bin/tool/Release/net8.0/GsNpcPoolInspect.dll \
  --package-directory /explicit/original/gs-packages \
  --profile /explicit/repository/server/config/gs-npc-capacity-2000/settings/game_setting.ini \
  --capacity-check-full
```

`--max-owned-roots 0..1990` can only tighten the actual compact root budget. The ordinary first-block request requires at least 199; the full request requires 1990. A full request with budget 199 stops after 199 actual reservations, returns non-success, and still releases the existing 199 roots. An early budget stop is never labeled Full.

Exactly one of `--settings-pak` and `--package-directory` is required, together with `--profile`. Duplicate options, relative paths, unsupported names, unknown options and incomplete groups fail before any input read. Only host files named `settings_s.pak` and `game_setting.ini` are accepted. No default files are discovered from CWD. Directory mode combines the explicit directory with a fixed allowlisted filename; a source virtual path is never converted into a host path.

The tool explicitly binds the supplied KAPK as an already-successful in-memory mount at configuration key 2 and binds the complete profile as a separate loose observation. It does not claim that the whole `server_package.ini` mounting sequence or original native global-publication timing has executed.

## Preflight and original-source provenance

The first two reads are separately labeled **NEW no-construction probes** using the existing ConfigNpcPool entry with `MaximumOwnedRoots=0`:

1. The original package-only fixed virtual `\settings\game_setting.ini` lookup
2. The same lookup with the explicitly supplied loose deployment profile selected

Both execute the existing seven source integer getters. Their actual source values, getter status/order, selected `Recovered_FileOrigin`, raw requested-path hex, lengths and hashes are retained separately. A probe's zero-root-budget refusal is NEW and is not an original initializer failure. Its original initializer return remains null. A complete source INI read can independently have original global-config-loader return 1.

The tool then checks that the selected original member is the proved 141-byte configuration, SHA256 `d23ccd853b3b1f3372d82257155a7208414f827c5b438f5a9087824b6589d264`, and that the supplied profile is the complete 140-byte version with only `MaxNpcCount=60000` changed to `MaxNpcCount=2000`, SHA256 `1eca4abab64e1807227cb9affee0115f5ea140b5075deab78d6cdd3667069fa8`. Full bytes are compared in memory; unrelated source fields and CRLF must remain unchanged. The complete archive fingerprint is reported as observed input provenance, not silently replaced with a pinned archive identity. The supplied original fixture's archive hash is independently checked in tests.

A two-line INI, an unrelated field edit, a missing NPC key giving source default 30000, or an unchanged source maximum 60000 is refused without constructing roots. The actual effective source value and NEW preflight refusal remain in the report. This intentionally narrow current-profile policy does not prohibit general configuration editing; another profile or change set needs a separately defined input policy.

After that check, the tool invokes the published explicit compact configuration entry again with its resolved actual budget. This NEW preflight/re-read arrangement is an executable adapter, not a claim that original startup read the file twice. All reading uses immutable supplied byte observations. No report JSON drives a maximum, descriptor, owner or root.

## Actual held state and cleanup

The normal path records first-block and final actual state without reserving or activating any NPC. Full mode actually calls the same cold owner's reservation method until Full, checking all 1990 expected reservations. The result includes counts, current source +14, logical accounting and a deterministic digest of inspected storage state.

Digest encoding is SHA256 over increasing raw storage indices, one 24-byte little-endian row per source slot: raw index, storage-state enum value, actual root index +0c, identity +08, kind +15c, and frame stamp +18e8. Root columns are zero placeholders only for rows with no root, distinguished by that row's actual storage-state enum. This digest is produced from the live held registry and roots, never reconstructed from reports. Raw zero slots, unmaterialized slots and actual held roots have separate counts.

The source dimension is 2000 index slots with stride 200: ten reserved local-zero slots and 1990 usable root/index slots. First-block construction yields +14=1. Full reservation reaches +14=9 through the already verified existing/lazy branch distinction. Those words are not described as empty-block counts.

Every path after receiving an actual owner enters the same `finally` cleanup, including partial full-capacity refusal and managed operation exceptions. The tool calls the actual owner's disposal method, validates released/unlinked counts, previously released count, ownership-violation status and zero live child bytes, then emits a bounded receipt. Reverse release order is represented by count and SHA256 of little-endian raw indices, not a large array. No root escapes in the report.

Serialization and console output occur after cleanup. A broken output stream returns exit 74. The tool does not promise disposal under process termination, CLR fatal failure or an unrestored native unwind path. A cleanup or receipt-projection failure cannot produce successful exit 0.

## Exit codes and read guards

- 0: the requested first-block/full operation completed and actual final cleanup was verified
- 2: selected package/INI, strict complete-profile, actual initialization or full-capacity admission refused
- 64: malformed arguments or explicit ordinary-file/path/size contract violation
- 66: explicitly supplied host file absent, inaccessible or unreadable; this does not manufacture an original loader-null observation or a source default
- 70: NEW managed operation or cleanup/receipt verification failure
- 74: JSON could not be written to the output stream after the owner had already been cleaned up

The package host-input cap is 32 MiB; the complete-profile host-input cap is 8192 bytes. Existing KAPK/INI decode and logical budgets also remain in force. Inputs use read-only streams which are closed before pool construction; input bytes remain unchanged. The report contains hashes and bounded permitted field projections, without raw file contents, roots, full arrays or private absolute host paths.

The sequential ancestor/leaf reparse-point and directory/device checks follow the existing CLI's ordinary seekable-file contract. This is not an atomic hostile-filesystem sandbox. Concurrent path/content replacement and special Unix file kinds are unsupported; callers must supply ordinary files. The CLI performs no network operations, no host directory scan, no Lua or original GS execution, and no worlddb read. Source virtual names never authorize arbitrary host access.

## Tests and reproduction

The new test suite validates bad arguments before reads, missing files, corrupt package mount/decode, malformed INI, prior/later getter errors, source 60000 and missing-key default 30000, strict full-profile preservation, symlinks/directories, input bounds, first-block/full budgets, actual counts and release-order digests. A same-process internal fault seam throws after construction or the first real reservation, proving that those error paths still release actual roots. It is not a CLI option, factory callback or source-success flag.

Debug and Release run independent CLI subprocesses and fault tests, compare deterministic reports, and use a 512 MiB managed heap cap. A separate default-relative project graph is built and run. The unchanged historical Bootstrap, Map, NPC, Script, Point, Layout and OwnedMember programs and CLI tests are run through the existing owned-member regression runner, together with its independent held/grid oracles. That runner may report its much older historical-baseline comparison as unavailable; this delivery instead pins and rechecks the current old CLI and every old assertion source unchanged. It does not claim an unavailable historical comparison was run.

Run `tests/GsNpcPoolInspect/run-tests.sh` with the existing SDK and explicitly named original fixture environment variables documented by the older CLI suites, plus `GS_NPC_PROFILE` naming the complete published 2000 profile. `GS_FOUNDATION_REPO` optionally selects the published baseline for staging; no tools or packages are downloaded. Exact outcomes and input/dependency hashes are in `evidence/acceptance-summary.json` and `evidence/dependencies.json`.

Only `files.txt` is the delivery whitelist. This slice adds files only. The old CLI, source modules, old assertions and default server/client programs are not edited. Runtimes, binaries, package bytes, malformed test fixtures and unnormalized transient logs are excluded.
