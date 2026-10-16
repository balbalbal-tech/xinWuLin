# Original NPC main and issued-menu integration

This candidate builds on `31d70a293827216948897afc23b99f138a72a697`. Driver 42011 completed naturally with exit 0, Debug 0 warnings/0 errors and 84 actual Host/TCP checks. Both paired native libraries were compiled with -Wall -Wextra -Werror in driver 71031 from the same final native inputs. That first run stopped on a fixture declaration-order compile error; it is not a passing run. The corrected fixture and an allocation-failure cleanup in the named-call capability were then checked by 42011. Windows execution was not tested.

## Actual consumer

`InstallMobileOriginalNpcDialogue` is an internal, explicit bounded-test installation using the same completed original event scope, verified NPC byte-root and initialized normal subsystem owner. Its references are borrowed, and checked again on use. It does not add a command-line or default startup setting. Without an installation the existing compatibility adapter remains; after installation a failed original invocation never falls back to that adapter.

A real client 241 request enters the original event_npc_talk chain. Original main invokes the calling-Player getters and then original Say. The source current script ID and ordered callback strings are committed to the actual Player menu records. An immutable owner-bound receipt supplies the cross-version mobile text projection. All menu packets are encoded before FIFO enqueue, and the request handler alone emits its one 41 completion. Callback names are retained in the Player owner, not sent to the client.

The only admitted 240 callback is the actual captured `exit_dialog` function. Selection resolves the issued script/index against the original three saved records, clears the matched saved script ID before invocation, and executes the original named callback with zero business arguments. A fresh scoped capability, independent of the completed talk token, validates Player, loader, module and phase 7. It copies original PlayerIndex, PlayerId and SubWorld globals and retains them. Ordinary native return, including Lua error, restores actual P875 after the native stack has unwound. Unknown native return requires Player retirement. The callback is not implemented as a synthetic success and does not re-enter the talk/date/mission prefix. Other choices are explicitly unsupported and retain their original display indices.

## Explicit finite adaptations

Only life-skill `(category=0, skill=3)` is mapped from the actual complete persisted LearningActor snapshot into the original U8 address P+6094. The Host checks the actual character token, generation, revision and value before and after the write. Absence means zero only in that complete validated dictionary. This is a NEW finite data mapping, not a reconstruction of SkillManager's full 14-byte records or source character loading. Levels outside U8 and other indices are refused.

The named invocation has a NEW bounded 100000-instruction budget. Its private active capability blocks unrelated reentry and disposal while native code is active. Mandatory execution failures retire the scope after native unwind; previously committed task/menu/path effects are not falsely rolled back. An unsupported selected callback retains the original saved-ID consumption prefix.

The mobile packet projection and bounded selection/admission are cross-version adaptations. This work does not claim that all NPC scripts, every menu callback, original learning writes, or continuous production startup have been restored.

The passing fixture uses real client facade 241/240 requests, not direct calls standing in for packets. It verifies the original four labels and formatted title, real saved slot1/cursor1/exit callback bytes, actual exit execution and one response completion, known-history task synchronization to the caller only, unknown-history error handling, P875 restoration and retained target state after a real heartbeat. It covers the unlearned-skill branch; nonzero learning state and learning mutations are outside this result.
