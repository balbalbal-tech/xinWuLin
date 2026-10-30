# Bounded detour real Host wire regression

Developer regression only. Run from an actual resource-complete checkout:

`dotnet run --project tests/OrdinaryChaseRouteHostWireSmoke -- /absolute/repo /absolute/new-nonexistent-save /absolute/maps`

Uses the actual31-map catalog, native map1, source entity100013155, public Host and
framed loopback protocol. The fresh owner walks from configured entry to a valid
attack point, hits once and escapes along real navigation. The test captures pose
traffic before issuing escape, not after awaiting movement completion. It verifies
that source-to-final is itself blocked, the actual trajectory is non-collinear and
visits navigable detour segments, each step<=0.4m and inside12m leash, and endpoint
is visible at1.2m with source height, HP75 and generation unchanged. Every target
position is server-produced; there are no private calls or save mutations.

The original near-wall exploratory run failed its overly strict sample count, and
independent geometry subsequently showed its source-to-final was directly visible.
It is not counted as a successful detour test. The retained far test asserts actual
geometry and records the complete trace instead of relying on a count.

Use a serialized runtime lock and external120-second/2GiB process-group watchdog.
Host cancellation is90seconds and post-escape reach wait20seconds. Default normal
user launch remains server.bat/client.bat. This is not Windows/all-map/Main visual
acceptance or an original GS pathfinder recovery claim.
