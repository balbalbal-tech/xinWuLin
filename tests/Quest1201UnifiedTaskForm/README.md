# Quest 1201 common TaskForm adapter (NEW)

The existing 1201 execution chain now renders its task details through NewSourceTaskFormView. The original NewQuest1201ViewModel remains the sole scoped-capability/lease consumer. Policy SHA, QuestRevision, Checkpoint, exact source NPC identities and the 70-experience receipt semantics are retained; no 1202 store/aggregate fields or 200-experience assumptions are reused. Old NewQuest1201View source remains for explicit rollback but is not instantiated alongside the common form.

The original ConditionDialogueView and ConditionModel remain unchanged and retain page/nonce/visible-frame/ACK ownership. BeginTalk requests a read-only page: retiring it on close or admitting PageIssued does not complete Talk or settle a mutation. The new adapter never creates or copies a completion nonce.

## Outcome boundary

Accept/Submit delegate through the original client Execute guard. For a dialogue ACK, the original Acknowledge method first builds its existing request, then registers that exact request object before Issue. The adapter tracks object identity, not a generated capability or fabricated receipt. Only after existing response correlation, revision/checkpoint/receipt checks and the real task ViewModel successfully validate the result does the client settle the exact mutation token/action or ACK request object.

Close, weak rejection, timeout and a new Inspect do not settle a previous mutation. Same-session controls show “上次操作结果未确认” and remain blocked; read-only inspection is not proof that the old write failed. Read retirement never clears ACK or Accept/Submit uncertainty. The original ResetSession caller contract supplies the owner boundary; the adapter itself does not authenticate a session or prove a once-per-connection Join gate. Old issued snapshots and ACK identities are not marked settled by reset.

Only one task renderer is active. Typed local common-form resource failures close the presentation and preserve an error notice; there is no automatic fallback or replay. The 1203 Explore enum/flow, default1267 disable guard, recorded-log six-task protocol and task navigation are untouched.

## Validation (2026-11-14)

Direct Roslyn /noconfig compilation against .NET 8.0.34 and official GodotSharp 4.6.3 covered the complete changed 1201 Client, actual protocol, original ViewModel/ConditionModel, common contract and new adapter/wrapper. World DTOs, common renderer and unchanged dialogue View were explicit facades. Output was empty; only the facade's unused event warning was suppressed.

Pure adapter lifecycle checks passed for exact once-only intent delegation, mutation versus page-read retirement, ACK object identity, old inspection blocking, incorrect 200-experience receipt rejection, correct 70-experience settlement, expired capabilities, readonly mode and reset non-settlement. The ConditionModel was compiled, not exercised through native visible frames. No Main/Auth/Store, server/network or engine/native UI was executed. This is not a full-client build or real dialogue/receipt acceptance.

## Pure check reproduction

Use a .NET 8 console project containing Checks.cs, GlobalUsings.cs and production NewQuest1201ViewModel.cs, NewSourceTaskFormContract.cs and NewQuest1201TaskFormAdapter.cs. That pure check needs no Godot, wrapper, Main or server. Consolidated native/server acceptance still must cover actual task form layout, page visible-frame sequencing, real ACK responses, local resource failure, stale callbacks and real persistent receipts.
