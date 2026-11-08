# Explicit completion controls on the unified task receiver

## Scope and gap

The existing optional unified presentation had acceptance dialogue and a read-only task form, while its fixture called Visit/BeginSubmit/Submit directly. The new `NewRebindGuideCompletionController` supplies a UI-bindable completion boundary over that same receiver. `WantedTurnInController` serves a different wanted-task protocol and is not a compatible implementation of this guide flow.

This is NEW business-layer integration, not an original recovered UI or a newly playable default entry. No default startup or native button is connected by this commit. Original1267/1268/1269 tasks, reward650, navigation and contact checks remain server-controlled and unchanged. There is no new wire command, equipment action, second reader, automatic arrival, automatic submission or reconnect.

## Explicit actions

- PrepareVisit captures the exact current observation; Execute sends the existing server arrival check.
- PrepareSubmission captures the exact observation and original NPC identity; Execute requests only SubmitReady, never payout.
- Only a successful SubmitReady issues a separate confirmation. Confirm sends the existing Submit operation once. Copied, replaced, consumed, dismissed and movement-staled intents are rejected locally. Generic Execute cannot submit a confirmation.
- Dismiss before sending clears the local confirmation without a packet or connection closure. Dismiss during a pending operation retires the shared client because the result may be unknown; it cannot cancel a committed reward. No failed or unknown outcome is automatically retried. Server duplicate-payout rejection remains authoritative.

The controller borrows the receiver already owned by the existing task session. It has no independent stream or read loop. Ordinary task reads and movement both invalidate old confirmations through exact observation identity.

## Verification boundaries

The real TLS fixture now uses these controls for all three guide arrival/submission flows, checks copied and replayed intents, dismissal, same-root movement invalidation, separate confirmation, no reward on contact, duplicate server rejection and final cold root/history. Existing acceptance, readonly presentation, and malformed-movement regressions still run. Preparation remains real1207 earning70XP/manual upgrades spending30 before cold selection, not fresh online earning through a new endpoint.

Use the existing shared recovery-2350/runtime.lock and tests/qa/active-click-current/run_bounded.py limits --timeout 120 --total-mib 1024 --process-mib 768 around bash docs/qa/task-guide-unified-ui-exchange/run.sh <fresh-root>. Do not run competing fixtures under a different lock. The86 pinned Host dependency DLLs were rehashed. This compiles the changed business closure, not full Host/Client, native rendering or default-entry acceptance. In-flight dismissal and timeout branches are reviewed but not exercised by this fixture.

An initial test compile found nullable-flow warnings promoted to errors after a redundant nullable observation check. It was corrected to verify reference-exact preservation. The initial failure is retained separately; no guard was triggered or relaxed.

Final run:237 checks passed, exit0, 50.41 seconds, peak group 767388 KiB/process 586276 KiB; no guard trigger.
