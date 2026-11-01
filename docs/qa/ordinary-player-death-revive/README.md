# Ordinary player death and explicit revival: cross-window evidence

Evidence only, with no product changes. This package combines independently audited Host boundary tests and a Main continuation. It does **not** claim one complete Main window passed every death/revival/new-click step.

## Separate source branches

Raw Host tests use five independent bytecopies of the historical click-life-02 actual HP-0 terminal. Actual Main tests instead start from independent copies of the earlier pose-after HP-50 terminal. These are different lawful histories, not interchangeable fixtures; HP, death nonce, identity and inventory were not edited.

## Raw Host boundaries

- V1: three actual cases cover dead-action rejection, one explicit revival, and dead reconnect followed by revival. Join/read/reconnect do not heal. Wrong nonce/owner/life/health/world requests reject; a valid lower request ID can still revive once. The successful same-map transition increments epoch/world revision and life/health revisions, restores HP 100 and clears the death nonce, without XP/level/inventory grants. Old attacks and repeated death capabilities cannot cause a second heal.
- V2: two additional fresh cases strengthen the evidence rather than overwrite V1. Any response to queued old Read 2000 fails the test; a final current-owner Read 3000 response provides a same-TCP FIFO barrier with zero old replies and no root change. The reconnect case additionally sends the genuine old connection's scope/nonce and observes explicit rejection before using the new owner correctly.
- V1 demonstrates that the queued old read did not obstruct entry; only V2 supplies the stronger zero-old-reply/barrier proof. Raw Host tests do not establish Client intent cancellation.

## Actual Main windows, failures retained

- Main01: **FAIL**, 29 checks / 17.704 seconds. Real death and explicit original-button revival completed, but the QA character-close assertion ran before its release callback.
- Main02: **FAIL**, 33 checks / 26.269 seconds. The QA wait fixed the close observation, but the proposed new target click was consumed by HUD; no epoch-8 Attack occurred. Both windows independently reached exactly one durable revival at sequence 69, new epoch 8 / life 2, and retained the complete source prefix. Death through revival and the quiet observation interval emitted zero old attacks. These successful substeps do not change either overall FAIL.
- Continuation: a normal authenticated selector reconnect from Main02's complete already-revived terminal, **PASS**, 20 checks / 12.524 seconds. This is a new epoch 9 with the same life 2, not a repaired Main02 window. After a quiet interval, a HUD-unobstructed original 3D picker point and real input select existing target 100013714; exactly one attack commits 25 damage (target HP 100 → 75). Player HP remains 100, and this continuation sends zero Revive requests. Store verifies the complete prior prefix, normal resume and the single new damage commit.

The continuation changes only the QA input-point selection and observes actual input/transport/Store behavior. It does not invoke product gameplay methods, revive again, or replay the old intent. Natural AI writes are not assumed absent in the earlier live windows.

All seven original safe evidence files are preserved unchanged. Credentials, nonce values, character identifiers, raw saves and raw transport payloads remain excluded. Headless state/input evidence is not GPU/pixel renderer acceptance; renderer/default-on remain HOLD.
