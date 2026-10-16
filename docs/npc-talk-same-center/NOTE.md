# Same-center original NPC talk entry

This finite bridge executes the pinned original `fire_event("event_npc_talk", actualNpcIndex)` in the already initialized event-center VM. It requires the complete four-module/watch owner and actual positive Player/target capabilities supplied by the companion scope/Host batch. It does not enable a substitute learning VM or skip callbacks.

## Source order and identity

D6D774 resolves the definition and virtual count first. NPC talk has two filter keys, no Player switch, no actual watches, and original virtual count 1. Admission is checked before the scope's external D6F71A Player/P875 borrow. The original converter reads fresh target name and world tuple; `_check_new_date`, all reached new-day watches, bit-task setter, mission prefix and script selection retain their original order.

D6D6FC loads the 59-byte `\settings\static_script\isolate\base\script_data_center.lua` path and F5680B stores E5435101 at center+4. Existing `Recovered_KapkArchive.FilenameHash` computes that value from original bytes; F566E9 string hashing is different. Original GetNpcWorldPos accepts world slot 0 and rejects negative/index>=capacity; it returns map ID and coordinates divided by 32 toward zero.

The reader adds complete original functions at event_impl.lua 761..806 and 836..872 plus the pinned bit-task/access definitions. The sole bit helper Import is replaced by its already loaded exact dependency. Existing pure diagnostic preparation supplies the complete original fire/trigger functions and actual stored serializer without executing a five-hour event. Ten retained function references and actual converter identity are checked before each talk call.

## Borrow and errors

Callbacks carry the same protected-call token, actual native owner and remaining instruction budget. Four-module history uses phase 3 and an exact module owner/index; target main uses separate phase 6 binding. No general active-VM reentry is admitted.

Nested D6DA36/D6DFAA FireEvent copies only PlayerIndex/SubWorld, not PlayerId/P875. Its success returns one numeric status 0; ordinary status is recorded before the finite scope escalates unsupported execution. SetPlayerScript returns no Lua values and permanently writes its source fields. SendScript2VM success returns numeric 1; ordinary script failure returns no values. Target capability failures remain mandatory failures.

Every managed callback catches before returning to native; Lua raises only after the callback returns. Preparation, source execution and reference capture are protected. The native stack/globals/hook/budget are restored on ordinary Lua return; scope then applies the external P875 restoration and fail-closed lifecycle. Earlier writes are not rolled back. Fire accounting distinguishes outer talk and nested non-talk calls.

## Verification boundary

The original executable was read statically only. Integrated 3706 exposed a missing fire-function preparation and unprotected reference capture; both were corrected. Integrated 50619 built both native libraries and Host with zero diagnostics and successfully prepared the actual center. Integrated 2117 terminated naturally with exit 0 and FINALPASS52: fresh today=0 reaches the real main boundary, real-calendar/unknown-history rejects precisely, and known history executes the complete admitted prefix to main/GetWorldPos unsupported. All six production files were byte-compared against that actual source tree before freezing. This leaf alone does not claim a completed NPC menu, unrestricted mission/script support, or Windows runtime validation.
