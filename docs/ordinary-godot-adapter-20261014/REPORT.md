# Ordinary Godot entity adapter — bounded acceptance

PASS: real headless Godot execution traverses encoded application 82/83 packets → existing ordinary receiver/registry → actual ActorView nodes using existing asset providers. 17 lifecycle assertions passed. Pure admission/integration tests pass 20/20 in both Debug and Release; five compiled production negative controls fail at their targeted assertions. Actual parent client Debug compilation passed with zero warnings/errors.

## Delivered behavior

The reusable adapter binds actor lifetime to the existing Entry and CreationIdentity, not a decoded snapshot. Duplicate82 refresh updates name/position/dead display in place without actor/asset recreation. An asynchronous load re-reads the newest admitted snapshot before publication.83 removes the registry entry, cancels its pending load, removes its actor, and permits a new same-GUID creation with a new token. Old completion/error/finally cannot affect the replacement. Parent view teardown revokes adapter publication rights and cancels pending work before releasing geometry. The adapter owns its semaphore and disposes it only after its pending operations drain.

Only the explicitly admitted male1011 and Creature1116/Model4075/Spawn24849 template use the existing three asset paths. Unknown assets, unsupported equipment, movement/attachment/effect state, invalid instances and malformed frames are rejected. Creature copies with different full GUIDs are an explicitly NEW controlled preview convention, not recovered world spawn data. Non-rendered numeric properties remain decoded metadata; no owner HP or additional overhead UI is introduced. Heading uses the existing finite NEW static display convention, not a recovered wire-angle conversion.

## Reachability and boundaries

Run the dedicated `res://QA/OrdinaryObjectsAcceptance.tscn` scene through run_engine.sh with a fresh absolute output directory. It attaches the same production adapter to real AdventureView after real geometry is ready, with an explicit capacity of eight ordinary objects. The normal bootstrap network path and its two-object cap are unchanged. The controlled scene passes full encoded application payloads, not constructed final registry entries; it does not exercise TCP, a Host ordinary-entity profile, remote AOI or general asset discovery. No GS distance/TTL/range rule is added.

The production adapter and render scope are reusable for a future named Host/client multi-entity profile. Such a profile must explicitly call the adapter ingress on the owner thread, attach/retire by map binding, preserve existing Hero authority and finite resource admission, and supply source-qualified object packets. It must not silently broaden the default fixture profile.

## Evidence

- Final pure Debug and Release: 20/20 each, zero build warnings/errors.
- Five isolated production mutations: unknown Creature model, unknown Player configuration, equipment, wrong instance and attachment guard removal. Every mutant compiled and failed the named test. Original source hashes did not change.
- Actual parent client Debug: success, zero warnings/errors. Current connection changes from official4b and protocol codec from official746 are included; no claim of an unrestricted full repository checkout.
- Third engine attempt: exit0, result.success=true, 17 real-node assertions. Both earlier startup attempts failed before tests due to missing isolated HOME/XDG writable paths; one attempted script correction had the wrong working-relative path. Their logs are retained, never counted as successful engine runs. Startup script now uses this workspace's own HOME/XDG directories.
- All five adapter integration/QA documents are matched to the actual client DLL/PDB. 2094 PDB documents total, 1441 generated virtual paths unavailable on disk, disclosed rather than counted as a full generated closure. Pure four DLL/PDB bindings and22 unique documents are fully checked.
- 1886 existing assets were hash-verified against the frozen owner-HP retained-assets manifest and copied only into the local validation tree. No assets/binaries/build caches are published.

The prior ordinary receiver129, publication137/145 and their manifests are unchanged. This is a separate adapter candidate. No engine ExportRelease, graphical/pixel acceptance, live Host AOI or arbitrary Player/Creature asset support is claimed. QA's fresh-output guard was independently reviewed; the filesystem race between directory existence check and directory creation is not claimed to be an atomic directory reservation. Result writing uses CreateNew and cannot overwrite a pre-existing result file.
