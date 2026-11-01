# Ordinary click attack: bounded pose re-observation

Two client source files change; Host pose validation/CAS, wire contracts, damage, rewards and save schemas do not. Only an authenticated, matching in-flight `Rejected:runtime_pose` non-commit result may preserve the same explicit click intent for bounded re-observation. This code is not synonymous with stale pose: capture/validation failures can also produce it.

The reply must match the captured request, transport/receive/local owner, map/epoch/instance, current world revision, and living target generation/revision. The ordinary client then waits for a strictly higher, fully admitted same-life pose and uses the original admission/range/navigation gates to issue a **new sequence**, never replaying the old packet. A newer pose already cached before the reply also works. Maximum two re-observations per intent, original 30-second deadline and 800 ms local repeat gate remain; the deadline is not reset. Other rejection codes cancel, and unknown outcomes fail closed without this retry path. Death, life replacement, scope changes and explicit new input retire the old intent.

## Fresh verification

- Final two-source Client build: 99.39 seconds, zero warnings/errors. Earlier draft hashes were not engine-tested. The frozen provenance includes an earlier runtime-pending review label; later build/Main/Store receipts establish this run separately.
- 57 pure assertions exercise the actual intent, reply matcher and selection components, including max-two, deadline/life/owner retirement, incomplete/same/older pose, and foreign/unknown result rejection. These are not real network or renderer tests.
- Two independent actual Main headless windows use genuine pointer input and an **active QA timing relay**, not passive observation. One authentic Stop pose frame (638 bytes) is briefly buffered and released byte-for-byte: after Main has processed the rejection in one case, before the rejection is delivered in the other. No pose/result/request/render-ACK is synthesized; both relay streams completed with zero unreleased frames and verified immutable frame hashes.
- After order: 26 checks / 12.4 seconds; before order: 27 checks / 11.868 seconds. Each sees request 1 with observed pose 8 explicitly rejected, retains the same original intent for one re-observation, accepts higher pose data (Stop 9, subsequent pose 10), then sends new request 2 with pose 10. Actual result is Committed, target HP 100 → 75. Exactly two attack frames occur, with no new attack click between them; Escape cancels further repetition.
- Independent full-chain Store audits verify one final 25-damage target commit in each separate branch, unchanged source identities/other targets, no new kill/reward/upgrade, and player HP ending at 50. The rejected request caused no target Damage. Legitimate AI pose and player damage commits occurred during the interval: **the whole root was not static**.

## Limits and preserved history

The eight safe evidence files are unchanged. The real Main cases cover one re-observation each; the maximum-two, unknown-outcome and other negative bounds are pure-component coverage, not claimed as additional actual Main scenarios. No new gameplay parameters, credentials, raw saves or transport payloads are published.

These controlled results do not reconstruct the missing first rejection code in the historical Main click-02 failure and do not prove its unique cause. The earlier separate click-life diagnostic observed four committed hits and a respawn/new-click path, but its fifth commit was Store-confirmed before Main consumed the result; it is not substituted for this two-order test. Those historical and standalone controlled-Host records remain separate from this release.

Headless input/transport/state checks are not GPU/pixel renderer acceptance. Renderer/default-on remain HOLD; both current cases retain default-off/null warning negotiation and zero warning frames.
