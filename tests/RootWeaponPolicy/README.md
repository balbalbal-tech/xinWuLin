# Root weapon policy and historical definitions

This narrow test references the already built current Host DLL; it never builds the Host or starts a server. Run `dotnet run --project tests/RootWeaponPolicy/RootWeaponPolicy.csproj` after the normal Host build, or supply `-p:HostSnapshot=/absolute/path/to/frozen/host/output`.

`catalog20-definitions.json` contains only non-sensitive public skill definitions. It was exported from the previously tested batch2 Host binary, SHA256 `0c3953227e8a5c792154c5d6d068e309ffa2dd8b54d0340dfd221511eb1036cf`, with Shared SHA256 `b9fcafce3c3009eec3177460a5d6253a559911eb1be0dc272f53ac38788fe8f0`. The fixture includes current catalog20 and historical catalog19 definitions for ordinary and endurance worlds. It contains no accounts, saves or authentication data.

The test checks every old definition field against the current historical lookup, distinct world digests, the exact current 18-root shape, first-cast activation, marker JSON round-trip, replay immutability, missing/orphan/corrupt markers and false source/display identities. The small cast records used for marker checks are synthetic policy-unit fixtures, not whole-store-valid saves. Real network, actual inventory, wholecommit and cold-store validation are separate acceptance stages.
