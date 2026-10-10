# Combat-test World decoding checks

This small NEW client change validates the existing, default-off server combat-test policy in the same World message before allowing its one fixed test NPC. Ordinary Worlds retain their previous required fields and omit the optional policy field. The NPC validator keeps its existing two-argument/default-map call shapes; its new third argument defaults to false.

## Run from the repository root

Prerequisite: official .NET 8 SDK. No Godot or game server is required for this console suite.

    dotnet build tests/CombatTestWorldContract/CombatTestWorldContract.csproj
    dotnet run --project tests/CombatTestWorldContract/CombatTestWorldContract.csproj --no-build

The project compiles the repository's real World/NPC decoder dependencies and Shared project directly. It supplies no replacement decoder, stub resource loader, fake manifest or fake scene. The first 58 assertions exercise the pure World capability/identity contract; 33 additional assertions use synthetic wire-unit fixtures through the complete production World decoder. Success ends with `COMBAT_TEST_WORLD_DECODER_PASS 91`.

Coverage includes an ordinary legacy World and original 野叟 NPC, exact test policy and NPC identity, ordinary rejection of a test NPC, invalid policies, duplicate and missing fields, null shapes, owner/generation consistency, malformed movement session, revision/sequence and HP bounds, and map binding. Decoding a well-shaped movement session does not prove that session belongs to the current connection; the existing live controller remains responsible for that check.

No source text hash is pinned by this portable test. It builds the actual current checkout, including valid CRLF or LF source files. If reproducing the historical compiled bytes, normalize only checkout CRLF to LF before comparing the separately recorded hashes; do not alter semantic source content.

## Acceptance boundary

The three production files in this change were freshly compiled and exercised by the .NET suite on 2026-10-10. This is not a full Godot client build, live server World test, native resource/Ready test, NPC interaction test or rendered-name pixel check. `AdventureView.cs` is deliberately excluded from this release. The NPC menu, skill HUD, map travel and rendering integration are separate work.
