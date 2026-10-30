# Active detour cancellation through real reconnect

`dotnet run --project tests/OrdinaryRouteCancelHostWireSmoke -- /absolute/repo /absolute/nonexistent-save /absolute/maps`

Uses map1/entity100013155 and the normal public Host wire. After one real hit and
real escape, the owner has stopped at its requested endpoint. The test waits until
a new moving pose increases distance from that stationary owner, showing the monster
is following a detour corner rather than the direct pursuit vector. It disconnects
and reconnects through ordinary Join/ACK. New epoch/pose1/source idle must replace
the active route without healing, then seven200ms intervals must not resume it.
This reads authoritative state only for observation; it never edits poses, timers,
HP or saves. Fresh test save only. Use a120s process-group watchdog and shared QA lock.

Actual run:17 checks, exit0,28.83s. This does not claim Windows/Main visuals or original
GS semantics. The20s route detection window remains bounded; a no-route scenario
cannot pass merely by reconnecting from a stationary monster.
