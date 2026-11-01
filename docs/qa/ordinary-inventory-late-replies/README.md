# Actual Main: late replies to closed and reopened inventory

Evidence only; no product source changes. One actual Main headless window passed 38 checks in 10.608 seconds (driver 26.1 seconds). It uses the original inventory UI and three real readonly requests on one unchanged owner/world connection with a lawful empty, single-page inventory.

An active QA timing relay buffers only authentic inventory reply bytes and releases them in request order. It is not passive observation and does not synthesize frames, entries or server admission.

1. Request 1 is held, the original Close UI retires the view, and the real reply is then delivered. Actual Main consumes it without reopening or repopulating the closed view.
2. Request 2 is held, the view closes and reopens with request 3 pending. Delivering the old reply 2 leaves request 3 Loading, with zero received pages and no snapshot.
3. Delivering actual reply 3 confirms the current empty inventory; the original Close UI then retires it.

The joint Main/relay gate verifies exactly three actual requests and replies, three original-byte SHA checks, one connection, zero injected/rewritten bytes and zero buffered frames left over. Holds were approximately 61.51, 146.76 and 41.25 ms. The original 10,000 ms deadline is unchanged; this run is **not** timeout-boundary coverage.

Independent Store audit verifies the complete source prefix through sequence 69, only normal Resume/RootResume commits 70–71, and zero writes induced by the reads/close/reopen sequence. No Move, Attack, Travel, Revive or manual-level mutation is sent; the normal startup Manual Read remains distinct.

This upgrades earlier pure late-reply checks with a narrowly scoped actual UI/transport case. It does not establish cross-owner/map behavior, nonempty or multipage inventory handling, item grants, long-delay timeouts, or renderer/pixel acceptance. The QA probe compile had one unused observer-field warning; there was no product rebuild or product change for this evidence. Warning negotiation remains default-off/null with zero warning frames. Renderer/default-on remain HOLD.

The seven original safe records are unchanged. Private character values, credentials, raw saves and raw reply payloads are excluded.
