# Candidate43 support reference tests, portable source-only R1

This placement has NOT been compiled or run. The unchanged C# test bodies were previously compiled and executed at their mapped private locations: two-OS-process old40→new43 upgrade (235 overlapping assertions), current43 three-attack/45 chain (145), and typed foreign-field cold checks (38). Those results do not certify the new projects, runners, or exporter. No production code, formal254 file, or existing candidate43 source was changed.

## Five isolated projects

- Upgrade40To43/Parent: BCL only. Synthetic fresh credentials remain in parent memory and inherited anonymous pipes; never argv, environment, disk, logs, package, or a shared Host process.
- Upgrade40To43/Seed40: only explicit Host40Snapshot + Networking40; exact old40 RuntimePins.
- Upgrade40To43/Upgrade43: only explicit Host43Snapshot + Networking43 and UPGRADE43; exact new43 RuntimePins. Old child must exit and release its lease before parent clones the actual files and starts the new child.
- CurrentV5Mingjing: only current43 dependencies. Actual 2374→2376→2367, sole53, two45 windows, final Leave/cold. Not four-v5-roots or a restart scenario.
- ForeignCold: current43 Host only. One untouched full constructor and two exact typed-foreign failures. Requires an explicit private copy of the exact exited actual145 input whose two JSON hashes remain enforced by the unchanged Program. The save is NOT distributed; arbitrary fresh saves are not interchangeable.

No old/new Host DLL may be loaded into one test project. Copied dependency sets and all actual produced artifacts are bound after a successful build. Separate artifact directories remain mandatory. Do not edit runtime hashes to accept an arbitrary rebuild. These are the actually verified Linux pairs, not Windows certification or a bundle of distributable DLLs.

## Explicit runner interface

Invoke Python explicitly. All dependency paths are required, without private-path defaults:

    "$PYTHON" tests/ChanyuanCandidate43/tools/portable.py build \
      --root40 "$SOURCE40" --root43 "$SOURCE43" \
      --host40 "$HOST40" --host43 "$HOST43" \
      --networking40 "$NETWORKING40" --networking43 "$NETWORKING43" \
      --maps "$MAPS" --native-lua-dir "$SOURCE_BUILT_LUA_DIR" \
      --dotnet "$DOTNET_8_0_415" --artifacts "$FRESH_ARTIFACTS" \
      --evidence "$FRESH_BUILD_EVIDENCE"

Operations: verify (hashes only), build (all five reference projects, sequentially), run-upgrade, run-current, run-cold. Runs require the successful build's same artifacts/BINDING.json, the same explicit inputs, a NEW --evidence directory, and a NEW --output directory. run-cold additionally requires --readonly145. No runner automatically starts a gameplay case after build. Scheduler approval is still required before each execution window. Wrapper pre/postchecks run even after a child failure; the original nonzero child exit is preserved. The old40/new43 existing sources, Networking sets, source-built Lua, maps, and binary sets are pinned by relative input domains. Binaries, accounts, raw wire, saves, clones, and build output are absent from this source package.

Original per-project tools/run.sh and tools/verify_inputs.py locations now delegate to the common explicit runner; adapters are new unexecuted source. All unchanged Program/helper files remain byte-identical. Artifact/evidence/output locations must be outside all supplied source/dependency trees and mutually disjoint. The source-root and dependency directory pairing is verified by exact frozen contents, not a catalog-number assumption.

## Parameterized safe export, separate from test execution

    "$PYTHON" tests/ChanyuanCandidate43/tools/export_safe_wire.py \
      --wire "$LOCAL_CAPTURE_1" --wire "$LOCAL_CAPTURE_2" \
      --output "$FRESH_SAFE_DERIVED_OUTPUT"

The exporter does not copy a directory, log, save, source file, or arbitrary sidecar. Only explicitly supplied bounded JSONL captures are read. Raw2432/2433/2434 are excluded. Raw2961/base64 is always excluded; only a clearly labeled derived JSON projection with recursively removed sensitive-named fields is emitted. Only direction-specific known binary gameplay opcodes remain, with unchanged payload bytes and original-record hash provenance. Other opcodes are excluded. Observed sensitive string values are checked against all emitted bytes and decoded retained payloads in memory, never logged. Original raw inputs are represented by ordinal, byte count, and SHA only, not paths or raw bodies. Source files may mention ContactToken members but contain no real credential/capability value.

This exporter is a new, unexecuted source adapter. It intentionally emits a new derived schema and does not claim byte-identical historical SAFE_V2 files or a complete capture. A separate permitted component check against existing local raw data must establish the retained packet/derived-value correspondence before claiming it verified. No gameplay rerun is needed merely to validate export. Historical R2 failed run and R3 SAFE_V2 result remain immutable, separately referenced.
