# Isolated rabbit damage policy candidate

Base: candidate-atomic-spell-impact-20261008. This candidate adds only:

- server-business/Online/NoviceHunting/RabbitCombatPolicy.cs
- tests/RabbitDamagePolicy/{RabbitDamagePolicy.Tests.csproj,Program.cs}
- docs/rabbit-damage-policy/API_CONTRACT.md
- this status/readme and validation/patch artifacts

It does not change the original novice policy, source arithmetic, active-engine
implementation, schema, host, scheduler, network, client, frozen ordinary
candidate or publication stage. The component returns and validates intermediate
private damage proposals. Runtime v2 saving, durable death publication and real
host activation remain unimplemented. Read the API contract before integration.

Focused suite command (only under the coordinator's build/test lease):

dotnet run --project tests/RabbitDamagePolicy/RabbitDamagePolicy.Tests.csproj -- /absolute/path/to/this/candidate /fresh/report.json

Tests use synthetic focused owner fixtures and the unchanged novice v1 validator,
plus pinned original source vectors and real reconstructed LuohanSource C# math.
They do not prove a complete ordinary gameplay journey or existing-save migration.
The full-store promotion entrypoint validates real OnlineState provenance, but
successful full normal-player promotion is not yet exercised by this suite.
