# Inventory readonly boundary evidence

Frozen independent component and actual Host checks; not a production feature change.

- Pure actual InventoryClientState source: 54 checks using controlled monotonic time and **empty** protocol snapshots.
- Actual Host: 9 requests on an independent lawful E5 copy; wrong-scope high request IDs do not poison valid lower IDs; same valid ID replay rejects.
- Store independently verified: original prefix0–155 unchanged; only normal Resume/RootResume commits156–157. No read-induced mutation; level2/70 earned/10 spent/60 available/HP100 and empty inventory retained.
- No new item/grant, no nonempty inventory test, and no actual Main delayed-network/close/reopen test. Those lifecycle checks here are pure component coverage. No graphical renderer claim.

## Test source
`client-test-source.cs` and `host-test-source.cs` are exact executed test inputs. Project files retain their original relative references as provenance; they are not standalone checkout packages. Restore the supplied layout/current source dependencies before running. Actual Host takes repo path, **independent byte-copied lawful save**, localhost port, result JSON path, and `watermark`. Do not run against the original save. No credentials, saved actors or private runtime values are bundled.

The original product file and Shared DLL are hash-pinned, not copied. Detailed raw saves and transport credentials remain local and excluded.
