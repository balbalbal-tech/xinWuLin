# Task283 Host registration v3, final revocation extension

Status: final04 author gates passed and source freeze prepared. Production Quest283Enabled remains default OFF. Not ready to publish or pair with the current client.

## Preserved evidence
- Fixed01/fixed02 and published internal71/97 are unchanged.
- The previous v3 group has 421 exactly matched inputs preserved under pre-ticket-revocation, including all six completed reports (720/721/564/833/188/342). Its original29ae attempt lacks a terminal result and is explicitly incomplete.
- red-tree retains fixed02 production and its original v3 tests.
- red-ticket-tree retains pre-revocation v3 production and byte-identical new test sources.

## Current scope
Host registration, its bounded post-commit publication, selection identity, final socket authority and ticket revocation; registration tests and reproducibility evidence. No client/UI/movement changes. The only added inherited hook beyond the earlier scope is the one-line RevokeTicket call in safe recovery detach. Four shared client protocol files remain byte-identical.

## Final gates
1. Prove all three original fixed02 failures again (postpublication UTC read1/2/3 owner loss, authenticated204 map-blocked known Opens, and queued ticket expiry).
2. Prove a real third resumed but unselected socket's Logout/Login revokes the shared ticket after Accept/Finish was committed and queued, with no time advance. Confirm bounded concurrent progress and independent/replacement tickets survive.
3. Run the new full registered Host suite and all old721/564/833/188/293342 suites against one Host assembly.
4. Independently complete the actual original29ae DLL's17 default-OFF Main/path recovery assertions in a fresh output directory. The interrupted old run is not evidence of success.
5. Match all before/after source inputs, PDB source bytes, shared contract hashes and final Host DLLs. Freeze immutable fixed-server04 and provide exact producer/source manifests to the client pairing worker and root publisher.
6. Await independent review and current client real-GUI pairing before release. Root alone publishes.

## Concurrency boundary
See LOCK_ORDER.md. Ticket revocation and socket-write start share one ticket-local gate; no writer takes the Host gate or reads its dictionaries, and revocation never enters a peer send gate. Unstarted queued frames lose authority immediately after successful revocation; already-started writes remain in flight. A committed durable quest cannot be rolled back or reawarded by this connection-only revocation.
