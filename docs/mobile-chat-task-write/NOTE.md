# Actual ChatCtrl leaf with a same-Player durable task owner

This batch composes the already recovered9E6A6A leaf and7E6212 setter with the actual Ready Host Player, persisted task owner, original task access configuration and actual36-slot mission mapping. The trusted internal RunMobileChatTaskLeaf entry is a reached-leaf capability; it is not an automatic timer or evidence that the full WorkA prefix has run. Original WorkA reaches it after4E72C0 local queue processing; earlier frame%1080 notification and other requirements remain gated.

The original leaf uses three separate manager-key reads. K1 zero returns; K2 selects the task and zero value returns; nonzero value increments with low32 wrap; K3 selects the setter target. The setter receives needSync0/accessCode0. The real fixed chatctrl.ini yields task2012 and interval1044; the original taskid_status table gives2012 accessCode0. No configured key/access code is invented. The existing leaf/setter implementations are reused unchanged, including raw write followed by36 mission observations and fresh owner/null/link reads before skipping the event/native-sender branches.

## Finite binding and durable difference

NEW entry preflight requires exact Ready peer/selection/registry/runtime/PlayerLifetime, fresh task initialization version1, original fixed key2012/access0 and all36 actual mission mappings empty. This preflight is an explicit supported-domain restriction, not the original setter's read order. Nonempty missions, mismatched access or other reached services reject; event/diagnostic/sender providers throw rather than return empty success. The entry does not export a Lua SetTask, network command, arbitrary task key or general callback-install API.

A narrowly added fresh-v1 persisted key2012 is accepted by the existing save schema. Old initialization versions are not adopted. The prior four-key override still permits only825/826/2597/2598. Both use the same private Store proposal/write/publication transaction, avoiding separate persistence behavior. Real same-P task reads continue to resolve current Store state on each call.

NEW mapping: the original setter's Write32 performs the durable Store transaction and publication before returning. It is not the original immediate-memory write or an original GS persistence guarantee. Before-replacement failure leaves the proposal uncommitted; uncertain/after-replacement failure uses the existing cold-reload latch. No postcommit exception is rolled back or retried. Publication validates the exact captured actor object/revision/generation/lease under the existing Host gate; ordinary authority remains unavailable during the unpublished hold. The binding performs current-owner checks before and after the source operation, and old wrappers/leases cannot target a reused physical slot.

## Remaining login boundary

Lua SetTask E3B60B always passes needSync1. Its third argument is accessCode and fourth is optional PlayerIndex. Original bt_SetBitTask uses task3123/access11. Its mission/event/native-sync requirements are not bypassed by this separate ChatCtrl consumer. Fresh mission maps have a real empty branch; positive mission dispatch and general Player Fire are still unavailable. Native0x50 has no proven mobile task-value consumer. No full login, full Player runner or mobile task notification is enabled.

## Test input policy

The actual TCP test creates and selects a fresh character, verifies actual2012 default0 causes no write, then leaves it. A clearly labeled saved-input fixture seeds2012=INT_MAX through production Store.Write/validation while unselected; this is not evidence of an original gameplay producer for the seed. Subsequent real selection/lease runs the original leaf, verifies signed wrap and a negative nonzero increment, reads through actual same-P storage, rejects retired leases, and reopens the production Store. Unknown keys/legacy policy remain rejected.

## Validation

Final driver7237 exited normally0: Host Debug zero warnings/errors and27 actual TCP/source-leaf/same-P/durable-reopen checks passed. The first build72777 exposed the missing first-use PlayerPreCheckerLeaves project reference; the official current Host project was used to add only that reference. The next run37900 built successfully but the test directly read task backing outside the required Host gate and was correctly rejected. The final test reads hold the actual gate; production behavior was unchanged. Both failed logs remain locally in results-first/results-second; final logs are results. No Windows execution, full WorkA execution, general Lua setter or task packet output is claimed.
