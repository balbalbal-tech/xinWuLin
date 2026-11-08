# Final1269 Store and optional equipment UI integration

This integration merges equipment claim UI3c43b6c804aad79d91a076ff03eca67e91efc97d
with NPC final1269 Storebbb5837ebd6148707976e43340c43abaee6b617a. The source
hashes actually compiled are recorded in dependency-proof.json. No new migration,
Store policy, default Host route or default GameUi attachment is introduced.

The merged Store now contains the complete1267–1269 reviewed-root transaction
implementation and its existing NPC tests/evidence, alongside equipment shared
CAS. This run does not repeat those quests or award their experience in the UI
fixture. It verifies the equipment UI, factory, lifecycle, real TCP and cold
Store paths against that exact new implementation, with a fresh character and
empty reviewed-task partition. Do not describe this as a full quest-through-UI
or nonempty rewarded-character graphical acceptance test.

48 actual Godot controls plus3 actual TCP/Store checks pass: empty directory,
creation-state request, actual selection/map entry, fixed training claim with
cancel/reconfirm, equip/unequip, conservation and cold reopen. Native build/run
exit0 in18.32seconds, peak group827332KiB/process502808KiB. The wire/factory
regression reports87 PASS lines in10.78seconds, peak group676084KiB/process
510640KiB, exit0. Both use the unchanged120-second/1024-MiB group/768-MiB process
guard and original shared lock, with no guard trigger. Builds0 warnings/errors.

The source investigation of a second real equipment slot is separate: original
ring detail102 maps to slot4, but granting a source item requires its complete
reward/provenance policy and multi-instance Store model. No additional slot,
item grant or combat effect is enabled by this integration commit. Full Host,
full Client, full scene and screenshot validation remain outside this slice.
