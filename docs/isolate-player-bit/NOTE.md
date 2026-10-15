# Real baseHandler bit-task read predecessor

The actual registered baseHandler login function calls bt_SetBitTask(2,0). That write path still requires SafeSetBit and authoritative SetTask/mission/event/send semantics and remains closed. This batch executes its original read companion bt_GetBitTask in the already constructed module2 of the same IsolatePreExportScope. It neither recreates a target VM nor claims a login event was dispatched.

VerifiedBaseHandlerRegistrationEntry already includes the entire fixed bit_task_support.lua. Original bt_GetBitTask calls _get_task_and_bit_index, uses its real one-element table3123, reads GetTask, then calls SafeGetBit. The helper's original globals n/idx assignments are retained; they are VM-local source side effects, not Player writes. Only bit indices1..32 are admitted. Invalid-input print behavior is outside this bounded entry.

Native SafeGetBit registration1e98d50 points toE33290..E3334C. Fewer than2 arguments returns number0. Argument1 converts double→signed64 then keeps low32; argument2 converts double→signed32. Valid bits1..32 use a32-bit mask and return number0/1; other bits return0. The implementation preserves the x86 indefinite conversion result for NaN/out-of-range values and avoids C undefined shifts/casts. The two ordinary math operations reached by the original helper use real floor/fmod.

The internal Host entry retains the actual Ready lease, actor selection, registry, runtime and PlayerLifetime under its existing gate before/during/after the call. The target scope additionally checks its real four-VM receipts, module2 path, completed first-three stage and inactive execution state. Its original read-helper/function-index references are captured from that actual target once and compared on every invocation; the task configuration remains exactly3123. No arbitrary function or script-text execution is exposed.

PlayerIndex/GetTask/SafeGetBit/floor/mod are borrowed only for the synchronous call and restored, along with Lua stack/hook/budget and active target state. The callback reads the already authoritative same-P fresh task bridge, never a test boolean or synthetic task dictionary. The test uses the real fresh-v1 task3123 default authorized by the persisted initialization policy. It does not extend the Store write whitelist or inject a nonzero task3123.

This is a real original function execution predecessor, not general event Fire, event-counter progress or full login. SetTask, team dispatch, cross-Player selection and incomplete business handlers remain unavailable. The original full constructor/init completion gates remain unchanged.

## Validation

The isolated native build and actual Host Debug build completed with zero warnings/errors; driver 54608 exited normally with code0 and53 actual TCP/Host→existing Isolate checks passed. These cover bits1/2/32 from the actual fresh task owner, unchanged receipts/event statistics, invalid-index recovery, retired lease rejection, reused physical slot with new wrapper, and disposed target rejection. Linux execution only; no Windows execution is claimed.

The first build (54755) failed before running tests because the copied validation project file lacked the already-published Configuration reference. The validation tree was corrected to the published BusinessScripts project; no production logic changed for the retry. Failure and final logs remain in the local candidate results-first/results directories. The changed native translation unit uses a sibling include, available from its normal repository path.
