# NEW named-character directory component

This suite exercises the real normal schema-12 WorldSave factory and real named Genesis. It does not start RPC, change default startup, connect Main, grant a client Join token, or add shared-world multiplayer.

## Contract

A trusted server supplies a randomly generated 256-bit management credential and an already-existing durable parent directory. Recursive bootstrap-directory durability is not delegated to this component. Authentication binds a reference-owned management lease; neither Join account/name nor a client path chooses a root. List rows contain opaque server-created slot IDs and actual committed CharacterId/Name/Career. Only Career 1 and 2 are supported by the NEW named policy. Create uses an operation ID, exact raw validated Name/Career, revision-bound expiring permit, durable Pending intent, complete actual WorldSave creation, then immutable Committed receipt. The same operation/payload is idempotent; a different payload with that ID is rejected.

`NotFound` only describes the observation time and cannot prove a previously transmitted mutation will never arrive. A UI must not release an unknown mutation simply from this result. A committed outcome carries its original receipt revision, which can be older than the newest List revision.

Select accepts a current listing revision and owned slot, reopens the actual root for inspection, and returns a server-reference-owned handle. The handle is not serializable authorization. The server-only session exposes that same actual WorldSave while its wrapper is active; it rejects access after retirement/closure. The Host must close the wrapper rather than independently disposing its underlying save. Only one gameplay root may be open through the directory; selection, authentication replacement, creation and directory disposal are blocked until its actual root session is closed. No new network selection-success contract is claimed.

## Durability and recovery

Append-only directory snapshots bind their previous byte hash and the platform durability contract. These are private durable state integrity checks, not worktree asset/JSON byte pins. New snapshots use flush, no-replace rename and directory synchronization. Linux directory-fsync and Windows NTFS process-crash guarantees remain distinct; no Windows power-loss guarantee is added.

Any uncertain write faults the instance. Outcome/List remain observations, but neither an unrelated old receipt nor in-place Recover unlocks mutation. Dispose and cold-open rescan the published chain and synchronize the directory before recovery, including a previous rename-before-sync window. Unpublished `pending-*.json` files are retained and ignored as authority. An intent with no child root can resume the same operation. An intent with a complete validated root can publish the missing receipt without changing that root. An incomplete or foreign child fails closed and is not deleted, relabeled or rebuilt; this component provides no automatic repair or old-save migration.

Fault callbacks are controlled exceptions at explicit boundaries, not a process kill or hardware-failure simulator. The incomplete-directory negative uses a deliberately incomplete directory fixture, not a real interrupted WorldSave write. Positive creation and complete-root recovery use actual WorldSave/Store code.

## Run

```text
dotnet run --project tests/OrdinaryCharacterDirectorySmoke -- <repository-root> <fresh-suite-root> <existing-map-assets-directory>
```

The first argument supplies the ordinary configuration closure. Assets are read-only. Run from a source tree containing the Store named-policy prerequisites and this directory slice. The suite never prints credential values or root token contents.
