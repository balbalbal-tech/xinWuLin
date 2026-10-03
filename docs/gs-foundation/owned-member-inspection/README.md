# Optional owned region-member inspection

This explicit read-only mode connects the already published OwnedRegionMember composition to the same actual held RegionArrayLayout objects and PathContext created by this Bootstrap invocation. The descriptor is the internal byte-backed MapInspection descriptor; no report JSON reconstructs runtime state. Original GS/native code, Lua, callbacks, NPC/object creation, worlddb, networking and registration are not executed. No filesystem or CWD change is made by production.

## Request and compatibility

`Recovered_ConfigBootstrap.Inspect(..., layoutRequest: ..., ownedMemberRequest: new OwnedRegionMemberInspectionRequest(rawWorldField08))` adds one final optional parameter. `BootstrapReport.OwnedRegionMemberInspection` is omitted from JSON when unrequested. All earlier report fields and existing optional-map/NPC/script/point/layout semantics remain unchanged. An internal layout handoff retains the actual objects until this bounded invocation ends. The old layout report is an immutable **pre-member** snapshot; `PostMemberHeldState` and `PostMemberGrids` are separate observations after actual source-prefix writes and cleanup.

CLI adds `--owned-region-members --world-field08 SIGNED32`, requiring the existing complete `--region-layout` request with explicit root/prefix observation files and explicit map selection. The raw world+8 operand is required even for Map100 and is never filled from MapId. Existing observation validation, ownership, hashes and layout budgets remain intact. New modes and all option groups are validated before any host input is read.

```sh
GsConfigInspect --package-config "$GS_PACKAGE_INI" \
  --pak 5c646174615c73657474696e67735f732e70616b "$GS_SETTINGS_PAK" \
  --pak 5c646174615c6d6170735f732e70616b "$GS_MAPS_PAK" \
  --map-id 100 --server-count 1 --effective-server-indices 1 \
  --region-layout --layout-root-observation "$EXPLICIT_ROOT_OBSERVATION" \
  --layout-prefix-observation "$EXPLICIT_PREFIX_OBSERVATION" \
  --owned-region-members --world-field08 7
```

The source `world+8` operand7 above is an explicit example, not a recovered deployment value. Observation files contain caller-known storage, including NUL and explicit trailing bytes. Tests use labelled NEW fixtures, never invented original warm globals.

## Source ordering and canonical/raw paths

The pinned ELF shows a second `sprintf` at0x6dac5c using literal0x13cfabd (`\\maps\\%s`) and the same map-stem buffer. Each member candidate calls prefix setter0x6dac80 before loading world+8 into ESI and X/Y into EDX/ECX, then calls0x6cdf44 at0x6dacdc. This adapter executes the existing setter on the **same held context** before each candidate and reports `MemberPrefixSetCountAt6dac80`. It uses raw stem bytes, no encoding conversion or dirname manipulation.

The descriptor's canonical region path and the loader's actual raw path can differ in slash representation. Before querying FileSource, both paths must pass its existing absolute-path guard; component bytes after separator-only normalization must match; and their recovered filename IDs must match. The report includes both request spellings, the common ID and the explicit proof result for each bounded candidate. This is component equality, not a claim that equal hashes alone identify a unique filename.

FileSource is queried using that proven **raw request**. The returned `Recovered_FileOrigin` is retained unchanged, including raw RequestedPathHex, normalized OpenedPathHex, source label, retry flag, mount, configuration key and package member ID. No synthetic `with` replacement changes provenance. A selected loose observation remains `SelectedLooseUnsupported_NoFallback` because this mode owns only KPackFile resources. A selected decode error stops this inspection with no invented content hash/origin and no later-package fallback. A miss remains `SuppliedSourceUnobserved`; it is never called a whole-open failure or used to clear constructor-unknown Barrier cells.

## Bounded classification is separate from source execution

`OwnedMemberInspectionSucceeded` means only: all bounded candidates were classified without unsupported/read/admission errors, and every acquired session/resource was actually ended. `ObservationPassComplete` means every candidate received an outcome. Known nonempty NPC/object source boundaries can be fully classified, then explicitly NEW-cancelled. Neither flag says the original member loop, callback, spawn or outer function completed.

This is a **NEW independent candidate pass**. After a callback stop is captured and cancelled, the next candidate is a separate inspection, not a claim that the original blocked loop advanced. `SourceLoopCompleted`, member/world/heartbeat registration, NPC/object creation, script execution and ServerReady are always false. Source helper results and `OriginalOuterReturn` remain independent from cleanup: every positive managed release still has null original outer return.

`PendingNpcHeaderCount` and `PendingObjectHeaderCount` are raw header operands observed at the actual boundary. They are not validated, loaded or spawned record counts. A header-only fixture declares99 NPCs with no records; the owned prefix correctly stops before consuming them, captures99 and cancels. The independent old MapInspection still rejects that malformed record data, and CLI exit remains2.

Existing upstream map success/completeness/status remain visible. CLI exit0 still requires every requested old inspection plus this narrow inspection to succeed; a completed classification or cleanup cannot mask a failing old map/NPC/script/point/layout result. Exit2 indicates requested inspection failure/incompleteness;64 indicates invalid arguments/explicit file input.

## Concrete cleanup and budgets

Only one session is active at a time. At `PendingFileReleaseAt6ce270`, the adapter calls the real NEW managed completion operation. At NPC/object/unsupported stops, a `finally` path explicitly calls NEW cancellation. Each row preserves the source boundary snapshot, byte ownership at that boundary, cleanup action, ended state, zero post-cleanup ownership and the concrete release receipt separately. Unobserved sessions have no positive resource and no receipt.

The final report is admitted only when ActiveSessions, session-owned input bytes, ActiveLeaseCount and pool-owned buffer bytes are all0. Cleanup failure is propagated rather than reported as success. Dropped ownership is not memory zeroization, immediate GC, native release execution or a claim that caller/archive buffers were freed. Recycled pool metadata can remain without an owned member buffer.

Four optional NEW budget flags are supported:

- `--member-max-bytes N`: default/hard8MiB per member, nonnegative
- `--member-max-steady-bytes N`: default64MiB, hard128MiB; two retained member copies
- `--member-max-admission-bytes N`: default72MiB, hard136MiB; admission includes a third temporary copy
- `--member-total-decoded-bytes N`: default/hard64MiB cumulative decoded candidate bytes

Count is already bounded by the accepted layout and existing2048-candidate descriptor gate. Predictable per-member ownership-budget failure precedes lease acquisition and held-grid writes. Cumulative-byte rejection stops after the selected read, before ownership admission. FileSource's existing32MiB decode cap applies first, so this is a post-decode bound, not a whole-process heap/pre-decode-work guarantee. Selected decode failure stops at the first such candidate.

## Actual held state and compact evidence

The report contains bounded per-candidate metadata only, never member bytes, record bodies, grid arrays, root/prefix storage, lease objects or mutable region references. Per-candidate origin and source-stop details remain auditable. All held regions also receive the existing deterministic byte/evidence/list-state summary after the pass.

`PostMemberGrids` uses `GS-OWNED-GRID-v1`: ASCII domain plus NUL, LE32 held count, then each actual held region in array order, Barrier followed by MapTrap,512 cells each. A cell is one known flag byte followed by LE32 value (canonical0 if unknown). This distinguishes unobserved Barrier from known0. It includes all held regions, even candidates never read because of an earlier stop.

The independent Python oracle re-reads original package metadata and all301 original members, derives the540 candidates, independently reconstructs every grid cell and knowledge flag, proves all canonical/raw path mappings, checks301 present/239 unobserved/265 release boundaries/36 pending NPC headers and compares original/edited aggregate digests. It also rechecks pinned original loop bytes for formatting, per-member setter, raw world operand and member call. Test JSON is only compared as output; production never imports it.

## Reproduction and immutable delivery

Use the existing official SDK and explicit original variables documented by prior layout/point inspection, including `GS_ELF`. For staging, set `GS_BASE_REPO` and `GS_DEPENDENCY_ROOT` to a read-only baseline; all generated copies, runtime reports and edit fixtures stay under ignored runtime.

```sh
bash tests/GsConfig.OwnedMemberInspection/run-tests.sh
bash tests/GsFoundation.Bootstrap/run-tests.sh
bash tests/GsConfig.MapInspection/run-tests.sh
bash tests/GsConfig.NpcInspection/run-tests.sh
bash tests/GsConfig.ScriptInspection/run-tests.sh
bash tests/GsConfig.PointInspection/run-tests.sh
bash tests/GsConfig.LayoutInspection/run-tests.sh
```

The new runner compares exact stdout/stderr/exits against pinned baseline d3baf446a7211daa3fab1fce5ef0f468a6f5cbaf for missing inputs, default configuration, old optional modes and old optional modes including layout. Use a preserved pre-integration baseline with the same current dependency sources. The older Layout runner retains its historical609ba8 pins and explicitly reports a historical comparison skip when those older pins are unavailable; its behavior/CLI/oracle assertions still execute unchanged.

The six old runner edits only add the new dependency names. All twelve old C#/CLI assertion sources are byte-identical. Before/after hashes, dependency hashes, exact whitelist and compact acceptance evidence accompany this document. No entire staging/runtime tree, original PAK/ELF, compiled binaries or full per-candidate runtime report belongs in the delivery whitelist.

The final new-mode run passed5 scenarios/81 assertions,65 CLI checks,2,236 independent package/path/grid/ELF checks and4 exact baseline output comparisons. Actual Map100's post-member grid digest is `ac0e050494ca447b05460ed27727c34a5a7051cc0043323213f58fbf13a32829`; the one-cell edited package gives `20e055a355f8e7d39bfdb3a85253ee2d4d46ef9deb871130c59269912966b62b`. Both are independently reconstructed from original package bytes. The input contains301 observed members,239 unobserved candidates,265 managed-release boundaries and36 NPC-header boundaries requiring explicit NEW cancellation, with final owner/pool ownership0.

All six older entrypoints also passed independently against the final composition: Bootstrap54 assertions/17 CLI checks/23 ELF checks; Map97/17; NPC52/32; Script48/31; Point46/25; Layout52/47 plus3 held-state oracle checks. All builds reported0 warnings/errors. The Layout runner's unavailable older609ba8 output comparison was explicitly skipped; the new runner independently passed four exact comparisons against the current pre-integration baseline, including all old options with layout. Twelve old assertion source hashes remain unchanged.
