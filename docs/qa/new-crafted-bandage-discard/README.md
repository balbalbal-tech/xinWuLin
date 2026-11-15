# NEW ordinary crafted-bandage disposal

## Scope
At an existing ordinary storage keeper, select a current bag item, click “丢弃绷带(NEW)”, then explicitly confirm zero return. Only the character's unique completed recipe 2 singleton bandage is eligible. Loaves/task materials, equipment and warehouse items are excluded. No refund, reward, HP, Gas, stamina, cash, EXP or RNG change. This is NEW behavior, not recovered original disposal semantics.

The server rechecks the exact current cell, instance, generation and both owner revisions. An optional bounded 64-receipt tombstone ledger retains the item and immutable command. A detached whole-root proposal is validated and capacity checked before the existing atomic commit/publish route. Repeated IDs require identical commands; an unknown result keeps the original command for explicit manual checking, never an automatically rebuilt or retargeted disposal. Completing this action does not offer item recovery.

Source review covered recipe ownership and issuance/consumption conservation, prior warehouse/swap history, retained second-lesson/upgrade/practice/live-rabbit prefixes, and exact request replay versus current view. Cold disposal validation is reached through the common storage validator, including independent frozen-history validation. No existing conservation check is skipped. UI review led to detached button binding and post-refresh pending/connection checks; old-button cleanup does not call Hide before QueueFree.

## Actual verification
Only compiler processes ran. Source baseline retains published Gas and the complete published Client source graph 067b6232 (main 898a751f baseline). The package is independent and includes no other candidate feature. For every packaged production source, its exact SHA256 is present in its successful compile input pins. No broad synthetic fixture was added.

- shared: started 2026-11-15T05:25:56.309284+00:00; 9.091s; exit 0, no timeout, no warnings/errors; input SHA256 `bd0896db2ea6bf7e0ddd13a390ee289647547ca413ff8702637e500e14535315` (452 pins), unchanged after run, process group empty. Output SHA256 `f3afa3d6c4940bee956bc9cc8639b2bd65895ff31dbb0b0df6619865b2a8fdac`. Output not executed.
- online: started 2026-11-15T05:29:45.450383+00:00; 33.030s; exit 0, no timeout, no warnings/errors; input SHA256 `d9a543afe5263cc0a9d07d841d375aa14f15565c98805d25a68c1aa1b94a291a` (1214 pins), unchanged after run, process group empty. Output SHA256 `c6866635f41bd5811e4ed7cb876bdf8323b573dce0782feb9dd846be92228f04`. Output not executed.
- client: started 2026-11-15T05:32:21.793674+00:00; 60.310s; exit 0, no timeout, no warnings/errors; input SHA256 `b3ce2f05511e14ef214ca12595c6e45961d2161d852a76cd96ff1b82df3863b2` (1843 pins), unchanged after run, process group empty. Output SHA256 `638ad3c2c842515e59f7c040eb89b3d89f1a0e529c9f10ac569b4585d2f9f825`. Output not executed.

Compiler informational diagnostics: Shared 1, Online 1, Client 12, all existing diagnostics. The unrun earlier Client graph 545b was superseded by b3ce after the cleanup correction; it is not test evidence.

## Not verified
No Host/Store/application process, real save, crash/reconnect transaction, network session, native Godot layout, mouse/keyboard interaction or full gameplay acceptance was executed. The source review and successful complete type compilation do not prove runtime atomicity or recovery. Actual play/save acceptance remains outstanding. The 64 disposal cap does not promise unlimited disposal or capacity for future unrelated operations.
