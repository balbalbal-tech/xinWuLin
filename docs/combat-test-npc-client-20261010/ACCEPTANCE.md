# NPC client checkpoint — 2026-10-10

This is a newly rebuilt, bounded client checkpoint against the published combat-test server protocol. It does not inherit results from the earlier lost workspace.

## Actual results

- Complete Client compilation succeeded with zero warnings and zero errors.
- Portable-PDB checks bound 432 handwritten source documents to the actual assemblies.
- 104 production envelope checks passed using synthetic wire messages.
- 30 original-NPC-control/controller checks passed in Godot headless. They use synthetic owner and incoming messages through production handlers, with a real outbound TCP loopback connection.
- Runtime/disk module identities matched. All owned processes exited; the final child-reaping boundary reported no remaining children.

The previous attempt's QA init-accessor compilation failure remains historical evidence. The successful retry changed only that QA initializer.

## Delivered behavior

The exact test policy in an accepted World enables the combat-test NPC. The original NPC panel presents five independent options. The first four use the existing server commands for level 60, learning skills, equipment grants and potion grants. No client grants progression or inventory.

The fifth travel option is displayed but **disabled in this checkpoint**. The separate map105 integration is not included. Skill panels/HUD, backpack actions and original skill effects are also not part of this patch.

Transport binds requests to RPC/opcode, connection/authentication, owner/generation and movement session. Saved replies must cover admitted canonical revision watermarks. Late Open responses cannot reclaim a newer UI navigation intent. Closing the menu does not discard an already transmitted command. An unknown command outcome requires login reconciliation; there is no new-nonce automatic retry.

The native NPC label receives render priorities 110/109 using the existing name path. Its source has compiled here. **Native town Ready and visible name pixels have not been tested in this rebuilt checkpoint.** The tests above do not prove a live authenticated Host round trip or a full map/resource load.

Server test mode remains explicitly default-off. Ordinary mode retains its existing protocol and gameplay paths. Original NPC/dialog assets remain repository dependencies and are not duplicated by this patch.

This patch also supplies the exact SourcePrefabView bytes used by the successful Client producer. Its optional exclusive-texture-lifetime API is required by the new NPC panel. The existing two-argument call sites retain their default behavior. This combination was compiled and its NPC panel exercised in the checkpoint above; no separate historical renderer lifetime result is used as proof of this combination.

See ACCEPTANCE.json for exact producer hashes and individual assertions, and RESOURCE_DEPENDENCIES.json for the original NPC fixture bytes.
