# Native clock across successful AuthResume

## Reachable defect

The automatic reconnect consumer constructs a fresh MobileBootstrapClient. ConnectAsync binds its native clock and sends the original empty mobile3 when monotonic time is greater than1000ms. Host admits3 before authentication and queues signed-I64 wall-time4. A successful NEW AuthResume rotates the requesting peer's session-reply stamp. If4 is still queued, the old broad session-stamp predicate discards it. The client receives AuthResult but retains NativeClock.Pending; its source-shaped probe has no retry/timeout and consequently never sends another3 on this connection.

This is a socket-local ordering defect, not an original GS frame/time substitution. Original fixed jian2Code GameSession.TestLatencyTime1457–1484 only sends while not awaiting a pong and strictly more than1second since last send. HandlePong clears the wait. Existing clock-heartbeat-source-study pins these definitions.

## Minimal correction

Only mobile opcode4 is exempt from the account-session reply stamp. It remains on the same peer/socket FIFO, subject to close, recovery and travel-terminal checks. Auth/JSON replies and gameplay publications retain their prior session/selection/ticket fences. No retry, artificial pong or client clock reset is introduced. The old socket may receive a valid connection-level4; replacement client generations still cannot consume it.

## Other audited phase consumers

Native clock pumping continues through auth, selection, asset loading and cross-map transition. Host3 admission precedes selection authority. Map retirement does not reset the connection clock. Automatic reconnect retires/disposes the previous facade and constructs a new one; GameConnection guards both enqueue and dequeue by transport generation. NEW JSON keepalive is a separate1second/5second retry/10second deadline mechanism; authentication rebinds its owner. The reconnect5second connection+auth budget is explicitly NEW. This patch changes none of those periods.

## Inputs and focused verification

Official main1e96f9a7e0e286c5644adc852e344c9225baab59 BusinessServer.cs was fetched and compared exactly to165ebb: SHA2563eee28c2d5b16cc99ac9c1d46c03bac64a2915c2cfb9f2e9a546f4f92f9d3c59. The rest of the isolated build tree reuses the previously tested scheduled-announcement95330 dependency snapshot/native binaries, with disclosed pending publications and known text-materialization EOF differences. It is not represented as a clean current-main checkout. BUILD_INPUTS records every source dependency hash.

The test uses real TCP and the public client facade. A real writer barrier holds the new connection's4 while a valid1003 transfers the ticket. Receipt of session_replaced on the old connection proves successful retirement before releasing the new writer. Baseline checks show successful authentication but a permanently pending clock; fixed checks require the original queued4 and the following source-period3/4 exchange, plus old-facade retirement. No fabricated clock packet or direct client queue injection is used.

Driver37700 ended naturally with exit0: baseline7 reproduction checks and fixed8 checks; both Debug builds had0warnings/0errors. No native rebuild or Godot run was needed. Production and fixture frozen bytes exactly match the tested fixed source. Existing AuthResume20 regression remains prior evidence, not a new rerun.
