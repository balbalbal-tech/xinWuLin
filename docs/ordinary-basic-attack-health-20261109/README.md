# Published target HP on the ordinary basic-attack bar

The existing NEW basic-attack notice now shows the selected entity's published HP and
MaxHP when its original selection and action gates permit the action. It reads the
current all31Client.Published row each refresh. It does not predict a hit, retain HP in
the transient selection, send an attack, modify monster AI, select an unissued target,
or introduce a learned/equipped skill slot. Waiting, unavailable and no-target messages
remain unchanged. The existing per-frame refresh updates the number when health is
published without another target selection.

Existing selection lifecycle remains authoritative: target death, changed generation,
map/connection owner changes, missing row, invalid life identity and hero death clear
selection. A later health row does not automatically select that target again.

Source-linked tests compile the actual new formatter, unchanged selection class and
shared protocol records. The scope record is extracted exactly from its production
source file; the larger state client is not rebuilt. Static production contracts keep
all existing dispatch and formula restrictions and permit only the exact new notice
expression in addition to the prior title/tooltip changes.

Verification passed: 26 source-linked behavior cases and 11 static production contracts. The unchanged shared lock and 120-second / 1024-MiB group / 768-MiB process guard completed in 3.76 seconds, with no bounded failure. Peak group/process RSS was 291144/157040 KiB. Disk free before/after was 2495877120/2495451136 bytes, above the 2-GiB reserve. No full Client build, Godot scene,
online Host or pixel-layout acceptance has been performed. Long numeric labels have
not been visually checked. This is a small presentation candidate, not a completed
original skill system or a claim that monster AI is fully integrated.

Publication is held locally pending the coordinator's review of seven pre-existing
unpublished ancestors. No alternative history or destination is used to bypass that
review. Frozen source components and previously denied AI publication remain untouched.


Follow-up: actual-theme/extracted-control layout testing found and corrected overflow
using three layout properties. See ../ordinary-basic-attack-layout-20261109/README.md
for15 passed measurements and all retained failures. This does not add full Main or
online acceptance. The original eight-commit endpoint was approved and pushed at
fb8eb6698; later layout evidence/fixes were held local outside that exact endpoint.
