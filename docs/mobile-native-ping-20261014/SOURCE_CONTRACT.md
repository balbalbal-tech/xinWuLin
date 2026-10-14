# Runnable mobile3/4 integration contract

2026-10-14. Implementation handoff, not an implementation/test claim. Re-read current main52e05e1a7211c3d1311354ac09c0999e02d54175's Host, mobile facade and profile. Original mobile28a9d045635b830e32b03ef55364de13c1c4f6d8 remains pinned by clock-heartbeat-source-study/PINS.json. No GS execution.

## Chosen end-to-end slice

Enable an independent native3/4 clock/latency probe inside the existing explicitly opt-in mobile bootstrap facade/profile. Server responds to each valid empty3 with4 containing the injected server clock's signed Unix milliseconds. Client exposes received server timestamp and observed full RTT. Existing correlated JSON1400/1401 remains the sole safety keepalive; native4 never acknowledges it. No native clock data influences authoritative movement, tickets, expiry, polling or business state.

This is a real host/facade path, not another codec-only deliverable. The original native GameSession has a different handshake; permitting3 in the hybrid JSON-auth mobile profile is explicitly NEW routing.

## Exact original trigger and lifecycle

Source directory: /tmp/jianxia-mobile-movement-contract-20261014/source.

- Session.OnConnected86–89 (saved under path-association-order-study/source/Session.cs) sets Running. GameSession1960–1969 calls base, enables MoveProver separately, then posts OnConnected.
- GameSession1987–1992 starts TestLatencyTime, starts WaitMmorpgLogin, then calls SendHello. There is no authenticated, selected-character, map-ready or IsInWorld gate before starting the latency coroutine. This establishes client intent before authentication; it does not recover the original server's acceptance matrix. Do not claim precise coroutine scheduling/Hello wire order from this call list alone.
- TestLatencyTime1457–1484 initializes lastTestTime=0 and waiting=false. If no pending request and monotonic seconds-lastTestTime is STRICTLY greater than1, it sends empty3, sets pending and records time. While pending it sends no additional3, raises display latency to elapsed if greater, and yields each frame. There is no native timeout, resend or failure in this function.
- The idle coroutine branches yield0.033 after sending, otherwise1.01-elapsed; this makes it a minimum-gap/request-response trigger, not exact1Hz scheduling. In the new facade use its regular Poll as scheduling opportunity and preserve strict elapsed>1000ms. Document Poll scheduling as NEW adaptation; do not add a timer thread.
- Preserve lastSend=0 in the same supplied monotonic clock domain at connection bind. At fake clock0/1000 no send;1001 sends. Do not change it to a newly invented fixed one-second-after-connect delay. If the app clock already exceeds1000, first Poll may send immediately, consistent with the original zero initialization.
- GameSessionHandler349–355 reads4 I64, assigns AppTime.RealServerTime, then RefreshLatencyTime1486–1491 computes full elapsed time and clears pending. There is no RTT/2 compensation.
- AppTime47–56 setter consumes Unix milliseconds; getter returns seconds. Preserve the server's I64 milliseconds on the wire. Expose a property clearly named LastServerUnixMilliseconds; never feed this value to a seconds property without conversion.
- GameSession1972–1980 base disconnect sets Disabled and posts event;1994–1997 stops all GameSession coroutines and resets Session. Thus native probe ownership is connection lifetime, not map or auth generation.

## Minimum production changes

### Host

1. In TryHandleMobileProfile, after confirming peer.MobileBootstrap and before the unsupported-not45 branch, recognize opcode3. Use MobileWorldCodec.DecodePing for exact-empty validation; malformed payload follows the existing protocol-close behavior. Do not parse JSON or reuse request-replay capture for3.
2. Existing host TimeProvider/Now is Unix milliseconds (`GetUtcNow().ToUnixTimeMilliseconds`). Snapshot once during handling and encode4 via EncodePong(new MobilePong(Now)). It is send-production timestamp, not guaranteed arrival time; no offset/RTT estimator runs on server.
3. Add only4 to mobile outbound allowlist. Most importantly, allow4 to be connection-only only when Peer.MobileBootstrap is true. Otherwise current selection-ticket check silently drops pre-auth/pre-selection replies. Prefer a narrow boolean in actorBound calculation or a peer-specific connection-only helper, not globally turning arbitrary opcode4 into actor-free data for every profile.
4. Keep existing channel byte/count budget, input rate limit, close/recovery/travel latches and serialized writer. Do not mark4 recoverySafe/travelSafe or bypass terminal state. It need not acquire character/map authority because it carries no actor data. It must not revive selection or refresh/reissue authentication/tickets.
5. Pre-auth3 acceptance is deliberate NEW compatible behavior supported by the source client's connection-start trigger. Also accept it during authenticated/no-selection/loading/in-map/leaving on a live nonterminal mobile peer. A retired/disconnected peer cannot publish on a replacement socket. Nonmobile profile is unchanged.

### Facade

1. Add one small native-ping state owner bound only to ConnectionGeneration, with lastSend, pending, LastRttMilliseconds, LastServerUnixMilliseconds, and counts if useful. Default API remains restricted to the existing opt-in mobile facade; no legacy global dispatcher change.
2. On regular Poll, after connectivity/failure handling, use the source strict>1000ms trigger and one pending request. Queue the existing EncodePing packet through GameConnection. Use connection-owned cancellation/disconnection handling; do not reuse map-owned token, because selection/leave must not cancel a connection-level probe.
3. Decode4 exactly once in the binary branch, before JSON control dispatch. Complete only the current connection's pending native probe. Do not touch `_pending` control requests, `_keepalive`, authentication generation, movement state, map state or server's authority clock. Ignore unsolicited4 for measurement (NEW safety restriction versus original unconditional consumer); malformed4 follows existing facade protocol-error behavior.
4. No pending retry or timeout. If4 never arrives, native probe stays pending; existing JSON keepalive can still fail the connection. Pending native latency display may grow as in original, but must not itself trigger disconnect.
5. Retire native probe on disconnect/failure; rebind on new connection. Authentication success/logout and map changes on the same socket do not reset its scope. Expose server clock as presentation/diagnostic data first. Original AppTime feeds buffs(Unit348), PvP recent-time checks(Hero566/573), day resets(Hero602+) and duel UI(GameSessionHandler2304/2382); do not silently wire experimental clock into those reconstructed gameplay features.

## Coexistence and limits

- Keep JSON1400/1401 fully operational and independently correlated.4 does not clear JSON pending;1401 does not clear native pending. No migration/removal of JSON watchdog in this slice.
- Original3/4 has no nonce. One outstanding request avoids self-generated parallel ambiguity but cannot distinguish a duplicated old4 arriving while a new native probe is pending on the SAME connection. Do not advertise precise security/liveness correlation, anti-replay or perfect RTT. Generation protects reconnect boundaries only.
- Start/no-pending/send timestamp is local API admission timing, matching original SendPing-then-record structure; it includes queue/network delay. Do not claim socket transmit timestamp accuracy.
- Do not enable5,6,7,13,14 or original HELLO/login merely because clock codec exists. No periodic6: source would Thread.Start twice. No client7 time may advance GS tick or bypass movement proof.
- No PC2160-frame timeout conversion, no new heartbeat disconnect threshold, no guessed source server period, no new field/ACK/epoch in3/4.

## Required runnable acceptance tests

1. Real production host+facade loopback before auth: clock fake UnixMs sentinel returned as exact8B signed I64, one native request and response complete. Assert no character selection required.
2. At monotonic1000 no3;1001 exactlyone3; arbitrarily advance while pending and assert no retry/new3.4 clears native pending and gives elapsed RTT. At exact lastSend+1000 no next3;strict+1001 permits one.
3. Hold4 while JSON1401 continues: JSON success does not clear native pending. Return4 while JSON pending: binary response does not clear safety watchdog. Existing JSON deadline still works unchanged.
4. Probe across login/selection/map load/leave/logout on same connection; connection owner remains valid. Disconnect/reconnect retires old generation; stale callback cannot complete new pending. Do not claim same-connection duplicate4 solved.
5. Empty3 valid; one extra byte rejected.4 every truncated prefix/extra tail rejected. Unknown5/6/7 still unsupported. Nonmobile profile unchanged.
6. Recovery/closed peer does not get bypass via4 connection-only classification. Verify rate/budget policy stays present. Tests must link production handler/writer/facade; a copied predicate is insufficient for this integration claim.
7. Negative controls: omit mobile connection-only4 exception => preauth E2E must fail; encode seconds instead of milliseconds => exact timestamp test fails; mark4 as JSON ACK => independence test fails.

Implementation worker owns source overlay, SDK runs, review and publication. This plan itself changes no production files.
