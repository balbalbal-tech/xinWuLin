# Original262 reward weapon /263 equipment condition

This independent source binding connects original task262 finish actions243&244, exact prize244 raw11 arguments0,0,10015,1,1,-1,-1,-1,-1,-1,-1, weapon physical988, original Lua detail0→slot2, and task263 finish condition7000 (`Equip 2 0 0 10015`). Whole tables and raw GB18030 row hash are pinned. The raw-row hash differs from the legacy SourceItemCatalog's decoded-UTF8 row hash; neither is substituted for the other.

The definition is original侠少护腕, weight35, minimumlevel1, raw physical10–20/magical9–17. These are metadata, not implemented stats. Despite its display name, the original condition and item category require source slot2, not an inferred glove slot. Current training weapon0/5/29 does not qualify. Bag possession, a matching display name or slot alone also does not qualify.

`MatchesSourceCondition` is an evidence comparison only. Its arguments are not authenticated live state. It does not prove ownership, task262 completion, instance receipt, current location, actor qualification, NPC contact or root CAS. The future authority must derive these from the same committed root; this method must never be exposed as a client-controlled task predicate. No new item is issued and no Store/protocol/admission changes.

Existing implementation was checked before adding this bridge: SourceItemCatalog already has original weapon988 grant/equip metadata and other5597 package2/96/1 grant/bag-only metadata. SourceBundleGrant exercises explicitly NEW250/251 isolated tasks, not the real264/265 prerequisite chain. Do not duplicate its catalog, treat its fixture as task completion, open the package, convert it to a wearable, or map career to original Sex1/2. Those remaining authority/model gaps stay blocked.

Necessary source/component tests compile all changed source and check independent-source reparsing, exact metadata, altered source/definition rejection, bag/wrong-slot/training-weapon negatives. Existing unchanged guard120s/1024MiB group/768MiB process and shared lock apply:
`dotnet run --project tests/StarterWeaponSourceCondition/Test.csproj -p:UseSharedCompilation=false -p:BuildInParallel=false -- "$PWD"`
No full Host/Client/Godot or live save. Parent dependency1d4d04b94 (source prerequisite audit).
