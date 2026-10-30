# Exact old Select owner retirement (client)

Two production sources only. This slice depends on the optional shared Auth retirement contract; it does not alter Main, launcher defaults, creation, names, world movement or gameplay admission.

Select registers its actual wire SessionId/RequestId plus directory/revision/slot paired with the exact local mutation before transport sends. Disconnect preserves that unresolved request and recovery scope, not an active owner. A new Auth supplies the hint only for that exact Unknown Select. A returned proof must match the hint actually sent on this new auth flight, every old scope field, and the new authenticated SessionId. Existing directory listing validation/append-only continuity runs before the exact old selection is settled.

This means **old selection owner retired**, not **world never entered/no actions occurred**. It never sets EnteredWorld. A fresh selection still needs same-stream selection handoff and existing complete normal Join admission. CreateUnknown remains locked and uses its existing same-operation Outcome path. Missing proof, cold restart/missing server retirement record remain conservatively locked; fresh Auth/List/Close alone are not proof.

Thirty pure assertions pass, including malformed proofs, three repeated no-proof Auth attempts, legal proof with illegally changed same-revision listing, old lease late replies/new mutation isolation, and throwing/possibly partial Select sends. Existing 71 named-lobby/readonly-flight assertions also pass. The exact final thirty-test program rebuilt with old two client sources and the new Shared correctly fails first assertion (missing hint). All builds 0W0E. These are not full Client/native/Main/live TCP claims; server separately validates actual transport/root scope.

Default portable source links use repository-relative paths; current tests used explicit unchanged UI source and the actual new Shared assembly. Source/assembly/log hashes and exact receipts are in adjacent JSON; native binaries remain local and are not publication files.
