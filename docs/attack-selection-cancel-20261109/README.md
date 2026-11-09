# NEW Escape cancels the attack selection

Ordinary/explicit All31 play now uses unmodified Escape to cancel the local click-attack intent and clear the attack selection, including the source presentation's highlight (`SelectNewCombatTarget(0)`). `[1]` therefore cannot reuse the cancelled target. Existing foreground HUD/modal/NPC/world-map and portal-intent Escape handling retains priority. Text focus and modified/repeated/released Escape are not taken by this handler.

This is a NEW convenience operation; the corresponding original-game keyboard behavior has not been established. It is not a learned skill, server stop command, rollback, or cancellation of already sent attacks. It does not touch the authoritative client's pending/committed result, HP assembly, movement queue, position, or portal state. The notice explicitly says already sent attack/walking remains server-owned. A late valid hit still reconciles damage; its result cannot recreate the cleared selection or restart the cancelled click loop.

Two production files changed: `New_ConfiguredWorldMain.BasicAttack.cs` adds the bounded Escape handler; `New_ConfiguredWorldMain.cs` dispatches it after existing Escape owners and before Q/[1]. No server, protocol, AI movement, 701, or animation change.

## Verification

Actual source-linked selection, click intent and All31 client state were composed with the real map36 registry and complete health pages. Cancellation both before and after an accepted result preserves pending transaction gating; a late result/full HP publishes the actual hit, without selection restoration/repeat or connection-rebind revival. The combined fixture passed 1,076 state/wire checks (the preceding suite had 947; the 129 additional assertions include all complete-page checks for the two cancellation orders). Existing four old-DLL JSON and five launch-parser checks also passed; no TCP scenario was rerun for this local-only change.

`cancel_wiring.py` checked the exact Main handler and ordering, input guards, actual Clear/Cancel call sites, lack of send/reset/movement writes, and the real presentation loop that deselects all admitted actors for entity 0. **This is static input/renderer wiring evidence, not an executed Main keyboard test or visual renderer acceptance.** The full Client was not rebuilt and the earlier full Client failure was not repackaged or bypassed.

Guard: 12.83s, peak group 614056KiB / process 457096KiB, no bounded failure. Original 120s/1024MiB/768MiB limits, shared runtime.lock and 2.25GiB preflight retained. The first nonblocking lock attempt did not acquire the lock and did not start a build; the unchanged command ran once the other lane released it. No journal/token/save created. Cumulative fixture byte monitor rose from previous 19,629,303 to 19,690,508 bytes (plus this small evidence directory), comfortably under the 1MiB incremental allowance. Raw log remains local; results and guard record are published.

Earlier rejected candidate: a possible miss/repeat stall was ruled out by the actual Core incrementing target revision even on a committed miss. No fabricated fix was made. Extending Q into V4 was deferred because ordinary Arrived proof has no equivalent V4 admission; its gate was not weakened.
