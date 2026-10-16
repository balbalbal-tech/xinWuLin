# Original bit-task function to negotiated task notification

## Actual bounded execution

This server-only entry borrows the existing full-initialized scope's actual baseHandler VM and executes its original `bt_SetBitTask(2,value)` for value 0 or 1. The original script calls GetTask(3123), SafeSetBit, and SetTask(3123,newValue,11). Host access is tied to the captured actual Player connection, pool index, Player lifetime/address, selected character and paired runtime. Every callback and the final return revalidate those identities. It does not invoke a complete login, NPC talk, or daily-reset chain.

The accompanying scope/native implementation owns the temporary Lua context and the narrow active-write capability. Only the same capability may enter the actual task-change event's zero-watch path during this synchronous call; the original public idle-scope API is not widened. The Host never substitutes another event center.

## One actual task state

`MobileBitTaskMemory` is a finite address adapter, not a new task dictionary. Reads go through the existing Player task read bridge; writes call the existing Store's `CommitMobileTaskValue` for key3123. The original setter remains responsible for the write, 36 actual mission slots, changed-value event, fresh owner/link and requested-value send.

Fresh-created roles already persist TaskInitializationVersion1. The existing creation/read contract represents original7e6104→7e6154 clearing65536 signed slots followed by explicit overrides, using a sparse persistent dictionary. Missing3123 therefore reads the existing fresh-role zero policy. Legacy roles without this policy remain rejected. This batch introduces no additional default-value rule or shadow storage.

The fixed configuration must report access11. Source needSync is1. Same-value assignments still reach the typed notification sink; the original SetTask Lua bridge returns no values. Capability admission happens before starting this function. No new C2S task-set opcode is exposed.

## Scope

The Host adapter and storage method are separate from the chat2012 service, while sharing the actual Player state and durable Store. Existing chat needSync0 behavior stays as-is. The NEW finite entry admits bit2 and values0/1 only. It is an integration/test-domain consumer of the original function, not evidence that all preceding original login/NPC/date side effects have been implemented.

99725 completed naturally with exit0:25 actual original-Lua/Host/TCP checks,13 scope contract checks and2 old-native rejection checks. Both Debug projects had0 warnings/0 errors. Native libraries were unchanged from19946 strict -Wall/-Wextra/-Werror builds with0 diagnostics.

The actual producer exposed the missing durable schema key in19946. The only schema expansion is3123 under existing TaskInitializationVersion1; actual saved-state validation still rejects3124, values outside signed32 and legacy initialization.51733 reached the real notification before a fixture-only out-of-Host-gate read failed;99725 uses the proper Host reader and saved-state snapshot.
