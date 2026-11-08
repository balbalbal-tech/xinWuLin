# Explicit fixed training-weapon claim, schema16 capability v2

This replaces the old optional wire capability with the new mode
NEW-combined-owned-claim-movement-v2. Root save/profile identities do not change;
old15 protocol/Store behavior and default Host/GameUi remain unchanged. Old16
movement-only peers cannot negotiate this new capability identity silently.
The Store dependency remains019fc48d3706819d4106b3263eb138dd86d450fe.

The optional original-bag UI now exposes a clearly labeled temporary training
weapon claim, once per character. This is a new temporary gameplay rule, not a
claim that the original game distributed this item this way. It does not create
combat bonuses, money, task rewards or client-chosen items.

The client must Prepare Claim against the exact acknowledged root hash/revision,
with empty instance identity and generation0, and explicitly Confirm its short-
lived server ticket. The server requires the actual living map-owner capability,
an empty equipment partition, single-root CAS and the Store's fixed source-bound
ClaimCombinedTrainingWeapon. Confirm cannot change the captured action or item.
Closing the confirmation cancels without granting an item. Repeated claims are
rejected by authority, not only by disabling the button. Claim receipt/instance
is adopted only after the real committed reply.

The native fixture now starts with a genuinely empty character directory. The
actual client creation-state adapter sends a career3 creation request over TCP,
then selects and enters an empty equipment root. No pre-grant is performed.
Actual Godot mouse events prepare/cancel/reopen/confirm the claim and continue
through equip and unequip. The creation-state adapter is exercised; this does
not claim that the separate role-creation form's text controls were clicked.

The direct TCP component also checks claim cannot carry a chosen item identity,
second claim is rejected, stale roots and ticket replays fail, and cold Store
replay preserves the one instance and exactly two moves. Full-scene/default
activation and rendered screenshots remain outside this slice.

## Verified result

48 actual Godot control checks plus3 server/Store checks passed in20.32seconds,
exit0, group peak935648KiB/process555492KiB. A second actual wire/Store run passed
87 scenario lines (including30 wire checks) in11.03seconds, exit0, group peak
712196KiB/process546640KiB. Both use the unchanged120/1024/768 guard and existing
runtime lock; neither triggered resource protection. Builds had0 warnings/errors.
Logs, source/asset hashes and guard results are in claim-v2-evidence/.

The native proof includes no initial weapon, cancelled claim remains empty,
confirmed claim produces the server instance, repeated-claim control disabled,
and actual subsequent equip/unequip cold replay. The wire proof separately
rejects an attempted second claim at authority and client-selected item identity.
The prior README/evidence and WIRE.md describe the previous movement-only slice;
this document records the new explicit v2 capability and current native fixture.
