# Explicit bounded NPC approach, main source validation

Fixed source base: `6b7c2dee183be7d1355b01655c60dc3c47915027`. Three production changes: coordinator becomes partial, its new Approach partial, and the existing lifetime gains an optional internal lock-held preparation callback. No default UI, Actor click hookup, ordinary Main protocol, alternate receiver, or login scene is added.

## Behavior

The caller supplies the original negotiated NPC snapshot and row. The original guide transition semaphore owns closing a previous dialogue, waiting for task reads, movement preparation, then Begin. Preparation reads actual position, requests the source NPC destination if distant, and samples actual server Advance at 100ms intervals for at most six seconds of loop time. This is not an overall six-second deadline: transition waits/command acknowledgements may take longer. The existing 15-second handoff deadline is unchanged; arbitrary-distance arrival is not promised.

The client distance calculation only decides whether to attempt Begin. The actual server retains its three-dimensional 1.5m contact, navigation segment, level, quest and owner checks. No client pose or elapsed-time injection is sent. Advance may persist MapJournal position. Begin may persist guide Genesis. This capability is not read-only and does not Accept the quest or grant rewards.

A second click, including a different target, returns false while approach is active; it does not replace the first path. Cancellation/display invalidation stops future advance requests but does not cancel a durable command already sent. After that exact reply settles, an existing path receives Stop only if its original owner is still current. Stop must return Stopped with Moving=false; otherwise the lifetime retires rather than claiming the path stopped. An already-near character with an existing path also requires Stop before Begin. Stale scope never sends cleanup to a replacement owner. No retry is made after an uncertain commit. Public NPC snapshots have no life counter: server lease/life validation remains authoritative.

## Real validation and exact limits

The independent console compiles 78 actual source inputs, including fixed main route/Level/Join/Catalog, actual client coordinator/lifetime/handoff, plus real freshly built Store/Core. One Shared DLL is pinned to `ba093232b3f5a71df671d9f96d8e4ecc23b254cdbc748f3baca3f6a1842961e6`. It does not consume the unverified directional-v2 main changes. Runtime Store bytes are compared with this run's new Store output. Official MSBuild copy-local symbolic links resolve unchanged external dependencies; no external Host depsfile selects an old Store.

Each mode uses a new isolated synthetic character directory and TLS pair. Existing fixture setup earns 70 experience through real task1207 transactions and spends30 to reach level3. Before the tested connection, setup traverses actual source navigation with elapsed-time movement and commits the resulting isolated root. That setup is not itself a test of RebindMobileMapSession. The tested approach then uses the real TLS selection, real negotiated NPC rows, real server RebindMobileMapSession stopwatch/path/UpdateWorld, and real guide route. Certificate pinning is confined to the synthetic fixture, not production PKI.

Final results, all exit0 under unchanged 120s / 1024MiB group / 768MiB process limits:

- normal-03:31 checks. Distant actor has real Advanced commits; Stop precedes Pages. Another presentation request queues during Advance and enters only after Begin returns Pages.
- cancel-01:29 checks. Cancellation is triggered after the actual server commits Advance but before that response is fully written. The acknowledgement settles, Stop is confirmed, no Pages arrive, and the same owner can Inspect.
- display-02:29 checks. The same response boundary invalidates the caller's display predicate; confirmed Stop/no Begin and subsequent same-owner Inspect pass.
- near-01:30 checks. A genuinely near character already has an authoritative Planned path. Events are Planned,State,Stopped,Pages; no Advance occurs and position remains equal.

Total119 assertions includes repeated setup checks; it is not119 independent gameplay features. Peak among final modes:573560KiB group /571628KiB process; longest final33.1s. Monitored stage allocation after normal-03 was8,638,464B below12MiB. Each run acquired the shared nonblocking runtime lock and enforced2.25GiB preflight/2.125GiB early stop/2GiB reserve.

Normal-02 passed29 before adding the two serialization assertions. Cancel-01 uses that earlier fixture too. Display/near/normal-03 use the final fixture; production source hashes are identical throughout. Both Program versions and source manifests remain in the cloud stage. normal-01 failed compilation due to a fixture local-variable name collision. display-01 stopped at source hash preflight because the changed Body hash had not been updated. Both failures are preserved; neither was a resource-guard failure or a passing gameplay run.

## Not covered / delivery

No actual UI click, native lifecycle, automatic NPC presentation integration, far/unreachable timeout, epoch/life mutation, rejected Stop injection or new Unknown injection was executed in this fixture. Those retirement paths are source-level reasoning or rely on separately validated lower-level movement behavior, not new end-to-end claims. The display case changes the explicit predicate, not a Godot node. The ordinary full Client and restricted login scene are untouched.

The accompanying text fixtures are exact executed cloud inputs with pinned absolute source/assembly paths, not a portable one-command test project. `results-and-sources.json` records all actual Compile/input/dependency/output hashes and each run's guard results. No DLL/PDB, TLS private key, synthetic save, credential, or raw network log is included. The cloud stage retains complete failed runs and fresh domains. Main application/publication belongs to the designated integrator.

The template initially retained d170 in explanatory base_main/source metadata; execution always checked actual files/deps/shared hashes and the fixed6b7 snapshots. Final metadata rechecks each source against git6b7 and corrects those explanatory fields. The original execution manifest is preserved separately; no runtime input bytes changed for this correction.
