# Bounded detour policy regression

`dotnet run --project tests/OrdinaryChaseRoutePolicy`

Links the production chase policy and route helper directly, without executing a
Host or original binary. Controlled geometry covers corner stepping, precise visible
stop, a wall inside stop radius, query rate, every cache scope field, position drift,
zero-length duplicate corners, length/corner/leash limits and invalid routes. Real
navigation and TCP are separate tests, not inferred from this fixture.
