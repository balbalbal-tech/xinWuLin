# Correlated practice-cast failure

Scope: current mobile GS35/36/46 owner requests. No damage-clock, skill, observer, or AOI expansion.

## Source and defect

At jian2Code `28a9d045635b830e32b03ef55364de13c1c4f6d8`, `GameSessionHandler.cs:3791–3804` reads188 as `U32 SN, U64 instance, I32 Error`. Only a matching foreground SN clears that request wait. Nonzero Error shows the error and invokes the response’s own serial/instance stop callbacks. An old successful SN does not clear or replace the current request. The exact handler blob is `ef5b39ffab35c8c9971403ab4e5480fc86dd59b0`; `HeroController.cs:401–435` keys and removes callbacks by their own SN/instance (blob `1ac3955964aba00a5c891c2774fd2f17d1437737`).

The reconstructed receiver previously treated any empty2435 pending field as completion, even before188. A queued old empty state delivered after a fresh187 could clear its serial, making the legitimate188 fail correlation. Simply ignoring those states would also leave rejected requests waiting forever because the Host previously sent only a notice and uncorrelated2435.

## Bounded repair

- An unreadable187 still follows the protocol-error path; no SN is guessed from partial data.
- Only a fully decoded request tied to the same live Ready selection/scope, with global Practice enabled and this peer’s Practice capability accepted, may get a precommit failure188. Unsupported unknown display IDs also receive only this correlated rejection; they gain no skill admission or client effect consumer. Basic and existing missile paths retain their own handling. Already committed or replayed roots cannot be reported as rejected.
- Error1 with instance0 is a **NEW generic adapter rejection**. The existing announcement retains the actual failure reason. This does not restore the original error dictionary or its optional formatted argument tail.
- For35/36/46, matching preacceptance188 failure clears that request wait. A later current State/Changed restores Ready.
- Before matching success188, empty2435 cannot complete the new request. After acceptance, existing stages, actual176, and terminal2435 continue unchanged.
- Old issued SN replies cannot clear or bind a newer request; future/zero SN, mismatched nonzero instance, and rejection of an accepted instance remain fail-closed. Local serials are not reused on map retirement. Existing43/disconnect scope retirement remains authoritative.

The original client separates waiting SN from stage instance; this bounded client retains its existing exact cast identity through actual effects. That lifetime and2435 completion policy remain NEW adapters. TCP FIFO supplies ordering; there is no inferred acknowledgement from a snapshot or timeout.

## Validation

All six commands exited naturally with code0 on the first run. Three builds (baseline receiver, fixed receiver, and Host/TCP) reported0 warnings and0 errors. The old production receiver reproduced the stale-empty2435 defect (4 checks); the fixed production receiver passed42 checks covering35/36/46, old/future replies, explicit rejection, accepted stages, and scope retirement. Its inbound packets are synthetic, while outgoing187 uses real loopback framing.

The separate real owner TCP chain passed50 checks: actual out-of-range187 received its correlated rejection188, committed no root, spent no Gas, and kept the connection alive; after real47 movement the next187 succeeded with one accepted instance and exact90+54 impacts. Existing166 presentation and400/900 damage timing were unchanged. All68-project/1091-file fixed inputs, the174 baseline inputs, original maps, and three native bridges matched the pre-run lock afterward. There were no production or fixture edits during validation. No Godot/GUI run or broader skill matrix is claimed.
