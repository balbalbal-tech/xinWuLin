# Dialogue dismissal retains conversation ownership

## Reproduced defect

An old DialogueView detaches and awaits session.CloseDialogueAsync. That method waited for transitions, then closed whichever dialogue was current. Under the real native view, with a controlled exchange, hold A's ACK, queue Begin(B with the same quest), then dismiss old A and release ACK. The exact29211d1ca view source (only class name changed) emits Begin,ACK,Cancel(A),Begin(B),Cancel(B). Thus this is reproduced behavior, not only a static risk.

## Fix

Each successful Begin publishes a new conversation identity object. The record's Waiting copy and subsequent page/Accept displays preserve that object. Controller Owner is unchanged. The view captures its shown display before detaching and calls the new expected-display overload. Once it acquires the original transitions lock, it closes only a current display matching both controller Owner and Conversation identity. Page revision/quest equality are not used as conversation identity. Null, foreign-session and stale-conversation intents return normally without sending Cancel; no bypass of the existing connection-health failure behavior is intended. The old explicit CloseDialogueAsync(stop) API keeps its original meaning and behavior.

17 actual Godot4.6.3 Mono native DialogueForm tests passed. Old and fixed views compile side by side against the same production controller/session. Tests cover the old/fixed sequence, unchanged live transport ownership, same-conversation queued dismissal after ACK, repeated detach, new Begin of the same quest, foreign/null intents, page and Accept-step identity preservation, and dismissal from an earlier page of the same conversation. The controlled exchange rejects Accept and Restore. No production TLS or saved-world operation occurs, and no main client entry integration is claimed.

Original stage04 reused; prior Probe/project/selector manifest retained with hashes in before-dialogue-dismiss-20261109. Existing original native/server logs and asset/reference-assembly hashes are unchanged. All compile-source hashes rechecked after run. Referenced DLL provenance not independently re-audited. Original runtime.lock,120s/1024MiB group/768MiB process guard and2.25GiB preparation gate unchanged. Exit0,4.52s,17 assertions,no bounded failure,peak410608/260972KiB,0 build warnings/errors. No new Store/assets or old-evidence deletion. Reused small build outputs and fixture evidence remain within8MiB budget.

Reproduce with tests/RebindDialogueDismissNative/prepare.py STAGE then the unchanged guard wrapping tests/RebindTaskExitNative/run.sh REPO STAGE OUTPUT under the shared lock. The prepare script verifies exact old source and requires a fresh snapshot.
