# NEW local character lobby wire

This is an explicit loopback-only entry tested in-process. It does not replace the normal server startup or enable Main's lobby UI. It is not simultaneous multiplayer or a shared monster world. The listener serializes one management/gameplay connection at a time.

## Authentication and selection

The server bootstrap supplies a randomly generated 256-bit management credential for an already-created NEW named-character directory. Authenticate is request 1. A successful response carries a random connection SessionId and current owned listing; later requests require that exact session, DirectoryId and monotonically increasing RequestId. Account/name text is not root identity. No request contains a filesystem path.

ConfirmCreate carries OperationId, original Name/Career and listing revision. A new operation requires the current revision. A previously durable operation may retry its original revision, but the actual directory still validates its exact immutable Name/Career before issuing and confirming its server-local permit. The same operation never creates a second root. No client-generated capability is deserialized as a directory permit.

List and Outcome use the component's unique version-1 DTOs. A Committed outcome returns its original immutable receipt revision. NotFound does not establish that another in-flight mutation can never arrive. A lost response is reconciled using the same operation ID, not a new create ID.

Select validates an owned opaque SlotId and exact current listing revision, then opens the actual WorldSave through the directory's single-active wrapper. `selected_awaiting_gameplay_join` is NOT entry completion. Its SelectionId is only a random same-stream challenge, not the character's root token. The next packet is the existing World Join with `DirectorySelectionId` equal to that challenge and **empty AccessToken**. The server reference validates its exact management/gameplay leases, stream, selected row, directory revision, actual WorldSave and persisted root hash, expires after 15 seconds, and is consumed once. Only then does the real WorldSave bind the authenticated owner and the existing Host perform its normal entry/ACK/Generic setup. The wrapper remains held throughout that real gameplay session.

The legacy direct listener still requires its actual per-root access token and a null DirectorySelectionId. A management credential cannot replace that token. Neither root token nor management credential is included in reports, logging, Select results, or published packet traces.

## Rejections and unknown outcomes

`create_rejected` and whitelisted `name_*` / `career_not_supported` codes originate before ConfirmCreate for that exact request. The NFC error is explicit: the server rejects non-NFC text rather than renaming it. A rejection never settles a different earlier unknown request. `selection_rejected` occurs before entering gameplay and leaves the authenticated lobby connection available for another List/Select.

`outcome_unknown` is only valid for ConfirmCreate. A write may have succeeded before an I/O failure, so the explicit listener stops and requires cold directory reopen; no in-memory stale snapshot is used to claim rollback or success. The client retains its operation ID. After restart the same operation can inspect/recover the complete child and publish its missing receipt. Partial roots remain fail-closed. No old root is imported, deleted, relabeled or migrated.

Malformed or duplicate-field packets close the connection. No error response is a substitute for the exact owner/request/action match. The unique Shared DecodeResult validates payload combinations, versions and error-code/operation combinations; the client must additionally validate its own connection and issued request.

## Evidence limits

The suite uses actual loopback TCP for authentication, two real named characters, creation reply loss/retry, selection, ordinary movement/normal ledger, per-root isolation, reconnect, legacy token behavior and controlled uncertain receipt recovery. Single-consume and expiry checks additionally use an actual selected WorldSave with two MemoryStreams and 15.1 seconds of real wall-clock time; those are component checks, not additional TCP cases. Result-shape negatives are pure Shared checks.

I/O failure is injected at a managed boundary after actual child creation, not by killing a process or simulating hardware power loss. The runtime honors the underlying Linux/Windows durability-contract distinction.

Private development build evidence rebuilds Shared using its original project and Host using the same source with 84 frozen dependency assemblies. Private temporary project rewrites are not published and are not a substitute for the required final full source-tree Host/Client integration build.

## Portable test

```text
dotnet run --project tests/OrdinaryCharacterLobbyWireSmoke -- <repository-root> <new-suite-root> <existing-map-assets-directory>
```

The portable project references the normal repository Host project. This does not introduce user-facing scripts, command-line modes, or a default launch change.
