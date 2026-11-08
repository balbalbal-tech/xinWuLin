# Schema18 authenticated local read selection

Fixed parent296aa4efb contains the schema18 read-session factory and NPC production8641 plus Active/fault test evidence73c1e851. This slice does not change Store or any profile/manifest/default route.

`CombinedRebindAuthenticatedReadGate` owns an already-opened actual schema18 read session and a credential digest supplied by trusted server composition. Clients cannot select a root path or supply the configured digest. Canonical256-bit credential text is hashed and compared in constant time. Nothing stores or logs the test credential.

Authentication returns an in-memory reference bound to one actual duplex Stream. Selection checks the real character ID and current root hash and is single-use per authentication. The only selected operation reads the immutable descriptor. A foreign/invented capability, wrong stream, closed stream or disposed gate rejects. Both successful and failed reauthentication retire prior capabilities. Disposal releases the exclusive root and zeroes the digest.

This is a local capability component, not an account registration, authentication wire protocol or TLS implementation. Tests use MemoryStream identity, not TCP. There is no default lobby/Host handler, no schema16 identity reuse, and no task, map, equipment, reward or Store/Lease access. Equipment remains explicitly disabled in every descriptor. A future wire route must authenticate on an appropriate protected transport and bind these server-side capabilities without serializing them.

The actual-root test compiles the real gate/factory/Store/Core and checks wrong/invented ownership, character/root mismatch, stream substitution, one-use selection, successful and failed reauthentication revocation, closed stream/gate, root release and unchanged cold root. The previous actual18 creation/old16 rejection checks are also rerun; no simulated Store is used.

Validation: 59 checks passed, comprising18 new authentication-selection checks and41 existing actual-root lifecycle/profile checks. Actual-source build/run exited0 in13.30s, group peak708840KiB/process524044KiB. Unchanged120s/1024MiB/768MiB guard and shared runtime lock, no trigger. Full Host/Client, TCP authentication, graphical UI and live task execution were not run or enabled.
