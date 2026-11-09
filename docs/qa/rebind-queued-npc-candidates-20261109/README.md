# Negotiated source publisher candidates

## Production boundary

This is an opt-in, readonly source-data prerequisite for a later NPC Actor entry. It is not a full map roster, Actor rendering, NPC mouse picking, movement/transaction authority, or a login-scene fix. Candidates contain retained publisher entity metadata, not runtime spawn generation/combat qualification.

The actual server cross-matches guide1267–1269 publishers against its loaded population for the current map: entity, source spawn, prototype, record hash, name and XYZ must agree. It returns the genuine population record including model/heading/provenance, never client-supplied rows. The builder runs through mobile's current map owner gate and WithCurrent, binding character/connection/map/epoch/root to the selected TLS session. At most3 candidates and60KiB are encoded; malformed/noncanonical/oversized data fail closed. These source rows do not bypass later server NPC-contact or quest checks.

Deployment/PublicContract adds optional NpcIdentity. Default null keeps the existing Host behavior; Open checks any supplied identity against actual population/binding and the distinct unified identity. Serve passes its explicit permission to the unified route. Join adds a nullable NpcIdentity with null omission: old shape/order/bytes remain unchanged. Old mode still sends TaskReady followed by MovementReady only. When client explicitly requests the exact new identity and the server allows it, a third source Ready echoes the selection, negotiated identity and exact scope. A requested extension is not downgraded on failure.

The handoff does not finish Ready before the negotiated third frame. Its immutable candidate snapshot has a private owner/reference gate, immutable record copies and a ReadOnlyCollection. Copies, external owner retirement and pending actions cannot authorize selection. Confirmed actions on the same owner may retain the static source snapshot. Old sessions have no candidate capability. Duplicate or unsolicited replies retire the connection; a valid Ready completed before a later duplicate cannot be undone, but its candidate access is fenced after retirement.

This first slice exposes the handoff API; coordinator/root/Actor wiring is not added or claimed. No ordinary Main protocol, default equipment session or failed native login scene is touched.

## Independent console verification

The fixture uses actual Host.Open/Serve with an isolated synthetic persisted directory, TLS authentication, listing/selection, single receiver and real population/guide binding. No client-authored manifest substitutes for source authority. Test-only TLS interception is used only to hold/mutate/drop/repeat response frames for negative evidence.

- enabled: third frame is held; Ready remains incomplete until released. Three exact population records and immutable/private snapshot gates are verified, plus duplicate row/row count/byte budget rejection, temporary busy fencing, preserved source selection after actual Inspect and invalidation on owner loss.
- legacy: current client sends the exact historical four-field canonical Join to the extended server, which sends no third frame and exposes no NPC capability. This is legacy-shape compatibility, **not** a separately built old client binary interoperability run.
- disabled / wrong: a new request against a disabled host or wrong negotiated identity closes without fallback.
- bad-epoch: test-only alteration of an actual third frame is rejected before candidate admission.
- missing: a negotiated third frame is suppressed; the original handshake deadline retires the connection.
- duplicate / unsolicited: repeated third frame or third opcode on a non-negotiated session retires the receiver.

The first compile failed only on duplicated using directives under warnings-as-errors; exact failed sources/logs remain. Removing duplicates changed no intended behavior. The first five modes use the initial-success manifest; added negative modes use the final manifest. Production source hashes are identical across successful iterations. No stores, certificates, credential files or binaries are committed.

All runs retain the original120s/1024MiB group/768MiB process guard, runtime.lock and2.25GiB startup gate. This is console-only and does not repackage the resource-stopped native scene. All prior evidence remains.

## Results

- enabled-r2: PASS TOTAL 17 NPC_CANDIDATES enabled, exit0, 9.04s, group700956KiB/process516528KiB, guard None.
- legacy: PASS TOTAL 4 NPC_CANDIDATES legacy, exit0, 6.52s, group684692KiB/process515012KiB, guard None.
- disabled: PASS TOTAL 1 NPC_CANDIDATES disabled, exit0, 6.27s, group685180KiB/process515740KiB, guard None.
- wrong: PASS TOTAL 1 NPC_CANDIDATES wrong, exit0, 6.52s, group686560KiB/process516664KiB, guard None.
- bad-epoch: PASS TOTAL 1 NPC_CANDIDATES bad-epoch, exit0, 6.77s, group691132KiB/process523020KiB, guard None.
- missing: PASS TOTAL 1 NPC_CANDIDATES missing, exit0, 23.83s, group710000KiB/process527104KiB, guard None.
- duplicate: PASS TOTAL 1 NPC_CANDIDATES duplicate, exit0, 7.02s, group694428KiB/process524444KiB, guard None.
- unsolicited: PASS TOTAL 1 NPC_CANDIDATES unsolicited, exit0, 7.28s, group675040KiB/process507160KiB, guard None.

All72 actual Compile inputs match recorded before/after hashes. Final prepare generates exactly the executed Program. Counts include repeated setup, not a sum of unique features.
