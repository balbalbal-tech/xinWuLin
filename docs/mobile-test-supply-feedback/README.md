# NEW confirmed supply skip receipt

## Verified existing behavior and one corrected branch

The existing person-preparation panel already lists task261 persistence, real84 level2 confirmation, every negotiated skill's saved/already-learned result, and completion. The existing supply panel already lists actual new medicine grants as99 items, weapons as1 item, four per-service confirmations and completion. No new reward, skill, level or inventory system is needed.

The existing already-claimed branch incorrectly used the medicine exhaustion sentence for both weapons and medicines, and omitted the actual remaining medicine quantity. Only this branch changes. Confirmed medicine receipts display the server's remaining count at this response, including0 only when the complete confirmed inventory proves absence. Weapons say “曾领取1件，本次未新增”; that is historical receipt information and does not claim current possession. The existing “已领，跳过” result remains visible. These receipt lines are snapshots, not live counters after subsequent medicine use.

## Authority of the count

- `BusinessServer.MobileMedicineItem`: no grant returns null; with an existing grant, exactly zero remaining returns null, otherwise the original persisted ledger produces the current instance/count. `MobileMedicineView` sends that complete item plus the corresponding claimed ledger.
- `MobileMedicineInventoryPolicy.ValidatePlayer`: actual inventory contains exactly the grants whose remaining count is positive, with matching quantities and slots.
- `ReceiveMedicineControl` retains the original request/op correlation, Enabled/Saved checks and `ValidateMedicineState`. That validator checks character/generation/session/revisions and exact wire inventory count; a missing state item while a wire item exists is rejected. Only after these checks does it publish `Medicine.Value` and notify the supply coordinator.
- The existing coordinator requires this exact published current object, Enabled/Saved/emptyCode, accepted response, current living role/NPC/range/scope and original operation. Only inside that confirmed medicine branch and when the actual claimed ledger is true is an absent item converted to0. Unknown, partial, rejected or stale replies never reach this conversion. The pure formatter itself treats null/out-of-domain quantities as “当前剩余数量未确认”, never as0.

All original service calls, ordering, grant eligibility, timeout/cancel/leave fences and server persistence remain unchanged. There are no changes to shared protocol, server, RNG, skill feedback, HUD, stock refill or inventory mutation. The existing panel renders the changed Confirmed strings through its existing change signature and retained rich-text path.

## Actual local validation

Base: locally tested `integration/mobile-map-travel-guide`; tested tree: `integration/mobile-test-supply-feedback`. Git and Library publication remain paused. The full previous Remote/shortcut changes were preserved by the integrator.

- First focused build: natural exit0,0 warnings,0 errors,11.03s. It compiles all production Networking sources, including the changed supply consumer, against the actual Shared/WorldProtocol/AttributeProtocol projects.
- First run:20 pure presentation assertions, natural exit0. Both medicines cover confirmed99/98/1/0 counts, null/out-of-domain unknown counts never rendered as0; both weapons retain historical1-item wording and cannot inherit medicine counts; HP/MP names remain distinct and unknown kinds are rejected.
- No source or fixture repair was needed. The original source-only candidate manifest and patch are preserved. The only final change is this result document.
- Before compiling,180 broad Shared/Networking/fixture source/resource leaves plus1 environment input were locked and rechecked unchanged after both natural exits. This is a broad inventory, not a compiler-minimal input trace. Input lock SHA256: e09e09ca7a652ec45b75dcd60876bdbddaabc5a981d2c0331861c5424f3ac42c.
- Logs: `integration/validation/mobile-test-supply-feedback-build-first.log` and `mobile-test-supply-feedback-run-first.log`, with their corresponding natural-exit files. Their exact hashes are in the validation receipt.

This batch does not rerun a Host/grant/TCP matrix, consume medicines to exhaustion, or claim rendered UI/pointer acceptance. The existing supply49 real-service validation belongs to its original batch. The complete-inventory interpretation is grounded in the unchanged server producer and original receiver source checks above; this batch's new runtime assertions are presentation-only.
