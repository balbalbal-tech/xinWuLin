# Ordinary lobby wire client adapter — isolated review

45 actual-codec pure assertions, 50 unchanged prior-state assertions, 13 original Creator/Selector native assertions passed. Both published portable suites were independently rebuilt/replayed. All final builds have 0 warnings/errors; native exits clean with no leaks.

Two production sources: exact transport/request/session routing and one-use same-stream selection handoff; minimal local state hooks for authoritative pre-execution rejection, suspending reads after prepared selection, and retiring lobby only after already-admitted gameplay Join. Frozen draftfix14 is unchanged. Server protocol and Join DTO are fixed dependencies, not duplicated or loosened.

Create unknown only queries the original operation; NotFound/Pending never unlock. Successful creation requires a fresh real directory listing. Select success is only awaiting gameplay Join: real original Enter remains disabled. Management credentials are never reused as gameplay tokens; selection ID is consumed once on the same stream with empty AccessToken. Old callbacks and old owners cannot settle current requests. Disconnect clears EnteredWorld (identified in independent static review, added regression).

## Scope and remaining work
No Main hook, default BAT change, TCP session, root creation, durable account mutation, or full Client build is claimed by this artifact. Server lane's separate actual TCP adapter integration is next. `ObserveAdmittedGameplayJoin` must only be called after the existing complete normal gameplay admission succeeds; the adapter's character/lease/position checks do not replace catalog, modes or capability validation. Unknown Select currently cannot reconcile across transports and remains locked; listing refresh or new DisplayOwner is never proof of success/failure. This conservative limitation must be resolved explicitly before a complete user-facing recovery flow is claimed.

Prerequisites: Named16, Selector11, Draftfix14 original view/model/resource closure, server Lobby shared contract and revised Join DTO. Default portable native project references a complete integrated Client; pre-integration component mode links sources against the exact baseline Client without those types. This run verified component mode, not yet the future integrated default path.
