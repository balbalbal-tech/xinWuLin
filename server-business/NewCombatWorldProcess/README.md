# NEW world inherited-pipe service

This explicitly launched local service connects the synthetic single-world state to its one durable history. It is not a replacement for the existing game's Host, account authentication, actual25/27 damage, old saves, original movement, skills or monster authority. No listener or port is created. Trust is limited to the launcher, owned local directories, inherited stdin/stdout and cooperative local processes.

## Requests and world ownership

WorldRequest contains a protocol version, exact request ID, typed action, world/map/epoch and target identity, and expected world/owner-combat/owner-movement/target-generation/target-combat/target-pose revisions. It accepts no damage, HP, numeric coordinates, timestamp, learned-skill claim or trusted flag. Unknown JSON properties, duplicate keys, noncanonical encoding and oversized requests are refused. The wire is not compatible with the earlier arena-process outbox and does not silently open its files.

Supported actions are Read, Attack, four half-unit owner directions and a due Respawn request. The service computes accepted positions from verified current state and owns its stopwatch. The half-unit step and minimum250ms movement interval after any accepted world operation are new demonstration rules, not original movement speed or collision/LOS. Existing NEW range1.5, attack cooldown750ms and respawn30000ms remain in the world aggregate. There is no claim of original per-skill/category/global cooldowns or charges.

On opening an existing world, logical time begins conservatively from its last accepted logical timestamp and advances with the new local stopwatch. Restart does not grant offline cooldown credit. A cooperative service lease outside the world directory prevents a second instance of this service from being active for that world; it does not provide adversarial exclusion, global ownership or distributed leader election. The underlying journal still owns its short writer lock and exact-revision checks. Another privileged direct writer is outside this single-service trust model.

## Exact historical request correlation

Before assigning a new timestamp, the service looks for the request's durable world receipt. For an existing receipt it obtains the exact pre-operation snapshot through the journal's new read-only ReadRevision query, which validates the entire current suffix before returning any historical state. It reconstructs the original direction/intent using that snapshot and the stored timestamp, then compares the entire command. Replaying an old movement must not calculate from the current position, and the same ID with the opposite direction must conflict.

ReadRevision adds only a result type and read-only query/capture path to the journal. It does not change its manifest, envelope, payload, world commands, source fingerprint, schema, pending/publication logic or on-disk files. The query returns historical state plus current state, not a current authorization capability. The service's lookup, optional historical query and apply are separate lock scopes; this is not one lock spanning every call or a verified multiclient transaction.

A successful command returns its exact receipt and the current authoritative local snapshot. History and current HP are different objects. Publication uncertainty and lock unavailability during ApplyTrusted return Pending without state/receipt; failure of the initial journal read instead returns Unavailable. Later verification can also return Pending. Neither status proves that the request did not commit: the caller must retain and retry the same intent. The service suite in this package does not inject these lock/Unknown branches. This module does not yet implement a client durable outbox or UI. The supplied tests reuse saved requests across real service processes, not a persistent end-user client recovery workflow. Terminal correlation trusts this local service; it is not semantic authentication of an arbitrary malicious reply.

## Running explicitly

Build with .NET8. Create only a fresh synthetic world under an existing owned parent, or reopen an exact NEW world path:

    dotnet server-business/NewCombatWorldProcess/app/bin/Debug/net8.0/App.dll create /owned/new-parent 1 1 0
    dotnet server-business/NewCombatWorldProcess/app/bin/Debug/net8.0/App.dll open /owned/new-parent/new-world-journal-v1-GUID

Creation arguments are launcher-selected owner level, target level and seed. They are NEW test profiles, not original character import. The first stdout line is a canonical Snapshot reply identifying the fresh world. Subsequent newline-delimited requests receive canonical replies. An optional final argument writes a create-new assembly witness beneath the same owned parent, useful for bounded test evidence; it is not a signature or authentication token. An overlong/unterminated input can close the process without executing it.

Tests launch the real App process twice, send movement and attacks through inherited pipes, and check range rejection, exact old movement/action identity, one history's HP/pose/revision after reopening and cooldown-respecting continuation. They also exercise historical-query suffix rejection and bounded strict JSON. Consult the recorded attempt for actual results; test source alone does not prove these cases ran. No abrupt service-loss, pending reply, client outbox, all cooldown/respawn branches, many-client race, hostile filesystem, power loss, Windows, device, GUI or real-game acceptance is claimed. The existing journal's trusted-FS, no-directory-fsync and no-trusted-tail-anchor limitations remain.
