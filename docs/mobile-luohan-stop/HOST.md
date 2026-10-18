# GS35 owner197 completion

Scope: optional owner35 / display11069 / L1 stop receipts. Existing0/166/300 presentation and400/900 committed damage timing remain unchanged. This is a NEW terminal-publication adapter using the original mobile197 format, not a recovered native GS interrupt scheduler.

## Original evidence

Fixed jian2Code `28a9d045635b830e32b03ef55364de13c1c4f6d8`, GameSessionHandler.cs:3928–3950 (blob `ef5b39ffab35c8c9971403ab4e5480fc86dd59b0`) reads197's twelve fields and calls SpellExhibitionMgr.SpellStop. SpellExhibitionMgr.cs:111–145 (blob `1b74cd49f6d628d10b0a4dbb772f0f69b52d6a5c`) clears exclusive foreground state and calls Hero's serial/instance stop callback. PositionReal/DirectionReal and SmoothMove.Abort belong only to its non-Hero branch. The owner adapter must not copy that remote-pose behavior.

The existing codec preserves caster, position, direction, instance, skill, level, target, target position, serial, flags, cancelled and interrupt reason. The original reason enum is0..5; this producer sends0/None because a durable generic cancellation does not prove one original cause.

## Capability and publication

`CombatLuohanStop` / `CombatLuohanStopAccepted`, Host `EnableCombatLuohanStop`, CLI `--mobile-combat-luohan-stop true`. Defaultfalse; requires Practice and LuohanTiming. It does not depend on RemoteCombatPreview and does not extend another skill's contract. False fields remain omitted from authentication JSON.

The already accepted Luohan presentation retains exact scope/lease, serial/instance, stage and target creation. On matching durable terminal status it is consumed before stop enqueue:

- `resolved` / `dead`: all actual176 first, then197(false), then private2435.
- `cancelled`:197(true) then private2435, with no invented damage or reason.
- Pending, retired owner, different root, or unpublished commit cannot generate a terminal receipt.

The captured target may already be dead or removed. Stop retires the accepted root only; it neither resolves a replacement target nor changes HP. The original consumer needs the caster controller rather than a living target. Current canonical caster position/direction remain on the wire but do not move Hero in the client consumer.

Existing host-gate production, single FIFO writer, selection tickets,64-frame/1MiB bounds and fail-closed transport remain. A failed stop enqueue closes the owner; a later write failure does not retry197 or committed damage. Already retired scopes use their existing cleanup rather than a late stop.

Unnegotiated peers retain their existing empty2435 completion adapter and receive no owner197. Opted-in clients use197 as the matching accepted-root end boundary; empty2435 cannot clear a new wait, synthesize a second cancellation, or replace an explicit rejection188. Fresh2435 still owns Gas/CD/readiness. Earlier issued serials cannot stop a new root. Confirmed effects retain their finite tails when the matching action ends.

## Validation

The Host/Networking test project compiled with0 warnings and0 errors on both runs. The final fresh real TCP chain completed62 checks with natural exit0:

- Real188/193/194/195, followed by both actual176 results exactly matching the durable root. The final run resolved as dead with90/54 damage.
- Holding197 at the existing writer hook retained the accepted serial and prevented the following terminal2435 from overtaking it. Releasing the writer produced final176→197(false)→2435, without a duplicate synthetic cancellation.
- An actual47 request after195 and before the first400ms damage opportunity cancelled the next root. It emitted197(true), reason0, and2435 without damage or a second cancellation event.
- A new socket resumed the same role with LuohanTiming but without LuohanStop. Its actual movement cancellation completed through the existing2435 adapter and received no197.

The first TCP run exited134 because the fixture incorrectly required a guaranteed lethal result. Its actual source RNG produced a legal first miss (HitDraw97, HitRate95), then90 damage, with resolved status. Only the test expectation changed to accept resolved/dead and compare both176 values with the committed source receipts. The production code, RNG, timing and resources were unchanged; that failed log and fresh save remain preserved.

Late-old197/new-request and retired-target replacement cases belong to the separate production-receiver fixture. This Host result does not claim GUI or original native GS interrupt timing validation.
