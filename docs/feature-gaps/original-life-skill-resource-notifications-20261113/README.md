# Original life-skill notifications and cache boundaries

Fixed source: jian2Code@28a9d045. This follow-on comparison adds notification and cache details to the published crafting/gathering comparisons. It changes no production code or FEATURE-GAPS index. Six original source files are pinned in evidence.json; selected handlers are quoted completely.

## Clock synchronization is not a captured server guarantee
Opcode 4 reads an Int64 into the AppTime setter, which computes an offset against local Unix milliseconds. The getter returns local milliseconds plus that offset divided by 1000. Opcode 5 separately sets timezone and server start time. These client expressions establish the getter's seconds scale, not the value or timing of a real server reply, nor a monotonic clock.

## Resource notification 607 is not the recovery-time query
The handler reads five UInt32 fields, discards the fifth, and queues four resource counters. The active gathering and crafting pages copy those four values into shared daily/item-added JingLi/QiLi and refresh their own common-information display. Neither selected event case updates nextRecoverTime.

The standalone 603 cost-point query reads four UInt32 fields and then a UInt64 nextRecoverTime. Do not identify the discarded 607 UInt32 with this UInt64 without separate protocol evidence. The two active-page consumers do not establish all subscribers or hidden-page behavior.

## Upgrade notification 608 is not settlement
The complete handler reads skill ID and level, finds matching gathering or manufacture outputs in client tables, and emits chat messages. It does not itself mutate the selected skill cache or inventory. This is a bounded statement about this handler, not a claim that no other code updates state. Actual table rows, server persistence and item credit remain unverified.

## Preserve evidence, not accidental cache behavior
The combined 603 query clears the skill dictionary before sending, including when its selected mask is not skill information. Manufacture response rows append to the existing list without a visible clear in that method. Skill callbacks retain the first duplicate ID. These are source observations, not reproduced runtime defects or requirements to copy into the reconstruction.

A future NEW resource/gathering implementation should explicitly specify ownership, cache retirement, duplicate policy, timeout/retry and clock handling. Notification 607 alone must not authorize a recovery-time inference; chat 608 alone must not establish a durable upgrade or reward.

No original/native runtime, network capture, authentication/Store path, original table-row or GS54 equivalence was executed or proved here. The existing read-only life journal and these original notifications remain separate contracts.
