# Shared owner197 completion for36/46

This extends the validated owner35 terminal adapter to GS36/display11070 and GS46/display11046. There is one exact-root validator, original197 codec and FIFO enqueue path for all three skills. No damage clock, target range, native GS scheduling or private resource authority changes.

## Source and bounded adapter

Fixed jian2Code `28a9d045635b830e32b03ef55364de13c1c4f6d8`: GameSessionHandler.cs:3928–3950 (blob `ef5b39ffab35c8c9971403ab4e5480fc86dd59b0`) decodes197's twelve fields. SpellExhibitionMgr.cs:111–145 (blob `1b74cd49f6d628d10b0a4dbb772f0f69b52d6a5c`) sends Hero's exclusive action the original SN/instance stop callback. The recovered worlddb rows for11069,11070 and11046 all have `isExclusive=true`.

Hero does not execute the non-Hero position/direction/SmoothMove branch. A held target may already be dead or removed: the original stop finds the caster, so the adapter ends the accepted root without resolving a replacement target. A new request cannot be cleared by an old SN or an uncorrelated state snapshot.

The publication trigger remains a NEW durable-terminal adapter. Existing36 damage opportunities stay at300/600ms;46 keeps its existing NEW633ms settlement. These are not native GS frame-to-time claims. Original interrupt reason0/None is used rather than inventing a precise original movement/cause classification.

## Independent capabilities

- `CombatJiayeStop` / `CombatJiayeStopAccepted`, `--mobile-combat-jiaye-stop true`: requires JiayeTiming and its existing Practice/Second prerequisites.
- `CombatFuhuStop` / `CombatFuhuStopAccepted`, `--mobile-combat-fuhu-stop true`: requires FuhuTiming and its existing Practice/Fuhu prerequisites.

Both default off. Neither requires LuohanStop or a Remote capability. Unnegotiated owners retain their existing state completion. Authentication fields remain omitted when false. Each accepted root is gated by its own capability even though the197 codec and enqueue path are shared.

36 reuses its accepted timing holder.46 previously removed its holder directly after194/195; that removal point is unchanged for old-capability owners. Only opted-in46 owners retain a `CastPublished` holder through the actual176 publication until the matching durable terminal receipt is read.

Normal resolved/dead roots publish all their actual176 receipts, then197(false), then private2435. Cancelled roots publish197(true) then2435; already delivered damage remains authoritative. Each holder is consumed before publication, so enqueue/write failure cannot replay a stop or committed damage. Existing selection/scope fences, single writer and64-frame/1MiB limits remain intact. Retired owner scopes use their existing cleanup rather than a late197.

## Validation

The Host/Networking test project compiled on its first attempt with0 warnings and0 errors. One fresh real TCP chain passed96 checks with natural exit0, with no production or fixture changes:

- Both independent stop capabilities were accepted without LuohanStop or Remote. The real level2 source lessons learned36/46.
-36 retained its166ms195 and300/600ms damage opportunities. Actual70/0 damage, including a legal source miss, matched both durable176 receipts and ended as resolved. All176 preceded one matching197(false), then private2435.
-46 retained Chant through632ms and performed194/195 plus its one actual176 at633ms. Actual144 damage killed the target; the held accepted root still ended with197(false), then2435.
- A real47 after36's195 and before first damage produced197(true), reason0, with no damage or duplicate cancellation. A real47 during46's Chant similarly ended the bar without194/195/176.
- A new socket resumed the same role without either stop capability.36 retained the old2435 cancellation adapter;46 retained normal194/195/176 completion and its old holder-removal point. Neither received197.

The common35 validator/encoder body was also compared after parameter rebinding with the previously validated35 implementation and matched exactly. The separate client fixture is responsible for synthetic late-SN/creation checks and animation-tail consumption. These Host results do not claim GUI or original native GS interrupt-clock validation.
