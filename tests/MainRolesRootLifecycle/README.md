# Explicit roles Root lifecycle: real TLS and Godot tree

This independent native target validates the new Root.SelectRolesAsync entry using showTaskSelector=false. It preserves the complete 349-source compilation closure, all four Root partials and all 47 ActorView partials. Only the historical compile-only Probe is replaced with this new lifecycle Probe; that old Probe is never executed. No Actor, selector, role menu or font is instantiated. This is neither a login scene rerun nor an Actor/UI integration result.

## Actual results

- normal-04: 29 checks, exit 0. A temporary isolated identity directory is created by fixture setup, then the production Host.Open/Serve uses it. Real loopback TLS, actual lobby listing and SelectRoles lead to Godot AddChild. Only the Root's real _Process calls Pump. Actual third Ready, original role snapshot/row, six roles/four groups, same cached actions and same guide Tasks are checked. A real task inspection completes through tree frames. Direct RemoveChild invokes _ExitTree, retires the handoff/actions, blocks getters, and remount cannot revive the session. No explicit Retire substitutes for ExitTree.
- early-01: 24 checks, exit 0. AddChild and RemoveChild occur in the same frame before any Ready Pump. Real _ExitTree retires the owner; Ready cannot succeed and no actions/Tasks appear. Remount does not revive it.

Both modes check server completion without the fixture's 15-second cancellation deadline firing. All 53 checks include identity/setup assertions; they are not 53 independent scenarios. The self-signed certificate and exact certificate pin are confined to this isolated fixture, not production trust configuration. No real accounts or credentials are created.

The runtime module MVID is matched to the actual output PE. PE CodeView GUID/age and normalized Portable PDB checksum bind the PDB; its selected Probe/Root/Coordinator documents match actual source bytes. An additional static Portable PDB audit verifies all 349 compile-source SHA-256 values. The running Probe checks GUID and age, not the debug entry Stamp. A separate read-only PE/PDB audit verifies the complete 20-byte ID (CodeView GUID plus debug entry Stamp) for both final output and preserved normal-03 output. See pe-pdb-binding.json and the linked dotnet/runtime PE-COFF Portable PDB Checksum specification; the whole PDB with its 20-byte ID zeroed is hashed. The unique actual roles Shared is 61014fef0cbfcd498647a7eaa8278176c9602d2c997d9aaa04ab009ae23f26cf; successful Store/Core donors are also checked by runtime MVID and SHA. No DTO is source-defined a second time.

## Preserved ordinary failures

normal-01 failed compilation because the new PDB check had an extra parenthesis. normal-02 failed compilation because the generated Probe omitted its using directives. Neither executed Godot. Their original Probe/project/manifest and logs remain.

normal-03 compiled successfully and passed runtime module identity and PE/PDB GUID checks, then failed an incorrect fixture assertion hashing the final Portable PDB file. Portable PDB checksum computation zeroes its 20-byte ID field. The correction uses DebugMetadataHeader.IdStartOffset, without weakening the comparison. The original source and PE/PDB bytes are retained in lossless gzip archives with raw-byte and archive hashes. No Root lifecycle operation was reached in that failed attempt. These failures are not counted as passed modes.

The final normal and early modes used the same final Probe and production input set. Production behavior was not changed during fixture corrections. No resource limit was hit.

## Resource and provenance limits

Original guard: 120 seconds, 1024 MiB process-group RSS, 768 MiB per process; original 2.25 GiB startup and 2.125 GiB early-stop thresholds, runtime.lock and new cumulative 24 MiB output limit.

normal-04: 16.33 seconds, peak group 757788 KiB, process 675260 KiB. early-01: 6.78 seconds, group 671848 KiB, process 669920 KiB. At final run completion allocation was 18,522,112 bytes and free space 2,530,574,336 bytes. Final packaging allocation is recorded in results.json. No model/font/viewport shrinking was used: those components are not part of this entry-only runtime path, while their complete production source remains compiled.

The before/after hashes cover compiled sources, embedded inputs, exact DLL references and inherited coordinator fixture metadata. The historical manifest key runtime_fixture_inputs names seven inherited source/project/runner files; it is not an assertion that every runtime asset was hashed before execution. Primary real runtime configuration hashes are separately captured after the runs, accurately labeled. The production loaders and negotiated identities remain real; no replacement data or server was used.

## Dependencies and remaining scope

No additional production change beyond root.patch (4ea5bad3ec0a02c7f5442f84b658127e88bfb54692483d26709f0495083c00d5) was needed. It depends on the reviewed roles/actions candidates and Coordinator.SelectRoles patch 44262803972c87c8f41791bec875791a5828ad74cf2d19f0d06a8ee880ab3d99. The compilation input set is the successful full Root baseline with those explicit reviewed replacements, not every unrelated latest local candidate.

Role Actor mounting, menu binding, four-model validation, default Main, production listener deployment, login UI, gameplay Submit and full-client acceptance are not tested here. The old publisher-v1 MountNpcActors is not a roles mount. No stopped login/full Client/v2/Item/audio/model target was rerun or replaced. This local deliverable does not authorize publication.
