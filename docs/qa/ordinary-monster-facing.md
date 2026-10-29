# Ordinary monster reaction facing (NEW)

The default server/client BAT path gains an authenticated server-selected facing event for a surviving positive-damage hit in ordinary manual-level combat. It is not a new launch mode and does not require additional user flags. This increment does not implement pursuit, retaliation damage, or a reconstruction of the original GS weighted multi-target AI.

The client accepts opcode63053 only for its current server connection, character, map/epoch, combat instance/checkpoint, complete health snapshot, target life/revision and increasing sequence. A real mounted eligible dynamic monster applies only its desired heading; existing hurt playback, HP and position are not rewritten. NPC/static/dead targets and stale or malformed scopes reject. The client never derives this direction merely from an HP decrease. Older server joins without the nullable capability fields leave this feature off.

## Verification boundaries

- Client admission:27 exact component checks passed (current/stale scope, sequence, target life/health and direction negatives).
- Server: separate actual TCP smoke passed four real hits, three surviving facing events and no replay/death facing; server owner/checkpoint and direction independently verified.
- Final Client full build passed115.867s with0 warnings/errors. Original native18 passed6.086s using Client050fe8ddbca1c1bd03ff7c529f85def0c569f5ead53fe2b3e7f4a64de6be819b and Sharedb407721ad2b04958a075d4ff297a348ad101eca87bcd745e3d79e53e75f060ca. Real hurt remained on the same player and advanced while rendered heading converged. All18 ordered checks passed; build/engine exited0, owned processes/groups ended, locks released, inputs and4 private DLL copies remained exact.
- Original native attempts found a real compatibility issue: immutable Godot import preserves the original Wulai33 nodes ×TRS=99 tracks in each hurt/death clip, while the old imported-motion contract expected pruned22/25. The common contract now checks all99 exact paths/types/order/31keys and original key times, preserving strict validation for both source-motion consumers. No source animation values were changed.

The native probe uses controlled health input and real engine frames, not TCP/Main or a Windows/GPU observation. Original jian2Code damage handling did not directly turn the defender in the inspected chain; GS target selection and heading are separate. This NEW minimal reaction does not claim wire or AI equivalence to either original implementation.
