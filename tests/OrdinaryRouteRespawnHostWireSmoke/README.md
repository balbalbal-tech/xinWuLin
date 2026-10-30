# Moving detour target death and natural respawn

`dotnet run --project tests/OrdinaryRouteRespawnHostWireSmoke -- /absolute/repo /absolute/nonexistent-save /absolute/maps`

Actual public Host, actual native map1/entity100013155, ordinary TCP framing and fresh
save only. Three accepted attacks reduce target HP to25 while the client consumes
live pose messages during the750ms cooldown. The owner then escapes along real
navigation. At a moving server pose within legitimate1.5m range and valid line of
sight, the fourth current-pose attack kills. No HP, position, timer or clock is edited.
The test waits the existing configured30-second respawn and verifies generation2 at
source idle, then waits another seven chase ticks without the old route resuming.

Initial run was correctly rejected at the second strike: Task.Delay did not consume
an intervening pose update, so the test submitted a stale runtime revision. The fix
pumps the actual protocol during cooldown; it does not weaken server revision gates.

Use a shared QA lock and external120s/2GiB process-group watchdog. The Host has its
own90s cancellation budget and the moving lethal-window wait is20s. This is a test
helper, not a new normal launcher; normal launch remains server.bat/client.bat.

Actual final run:21 checks,62.67s,exit0. Respawn observed after30032ms;
repository-relative wrapper built0 warnings/errors in16.30s. All86 executed Host
dependencies match the frozen bounded-detour build.
