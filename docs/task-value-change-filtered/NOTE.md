# Actual task-change zero-watch consumer

This partial is paired with the actual Host task setter's synchronous event sink; it is not a standalone general event executor. The Host must retain its actual selected Player lease and exact task-storage/mission owner. The setter's durable write and mission prefix remain before this event call; needSync sending remains afterward. A failed later stage does not roll back or replay that prefix.

## Source order

Fixed GS 5988037fa7f800370581c30c23d3b12a37655a9c and static ELF SHA256 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf:

D6D774 resolves the event name through D6E300 and reads the current count through D6EA10. D6D8BA..D6D8E5 returns on count<=0; exact zero invokes D6EC60(1). The Player virtual call at D6D8EA, D6EA76 switching, and D6F71A execution occur only after a positive count. No Player/context field read is needed or inserted on this zero-count branch.

The source event is event_player_taskvalue_change, format sddd, three signed integer arguments key/old/requested. The fixed definition's ID is17, but production resolves the name in the actual initialized center instead of hard-coding17. The current complete four-module graph has27 watches and none for this event. That observation is checked at each call using Inspect/InspectInitCounts, which cross-checks the native live definition/count registry.

## Admission and ownership

Only the complete original-init scope is admitted, while idle. Existing module receipts, live module watch counts, complete external target references, and the phase-three Host owner are checked. Wrong format/name, an active lifecycle/diagnostic/calendar, or a nonzero actual subscription graph is rejected before statistics change. No test-only mutation of subscriptions is exposed.

The exact zero branch updates the same owned statistics once. No Lua Fire occurs and the Lua fire-count ledger does not increase. The typed receipt preserves the resolved event ID, scope identity, original argument values, and before/after statistics. No PlayerIndex zero substitution, generic positive-Player executor, or current-script borrowing is introduced. Positive subscriptions require their original context/executor before this finite boundary can be extended.

## Verification

Driver59488 completed naturally with exit0 and managed Debug0 warnings/errors. The actual complete-scope fixture passed17 checks, including ID17/current0, one statistics increment, unchanged Lua fire ledger and signed argument preservation, wrong contract/partial owner/retired targets rejection. The paired Host fixture passed39 actual setter and TCP checks. Production partial SHA25632da714aa5549b6fd3b5dfcf4185f2bdc1bc2386aa34487afb052778de6da2cd exactly matches the compiled input. The nonzero task-watch branch has no producer in the current graph and is only statically guarded; no synthetic subscription was installed. This partial ships with that actual Host consumer, not as a standalone unused API.
