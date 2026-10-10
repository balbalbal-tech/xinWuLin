# Server-owned combat-test monster projection

This is a NEW pure .NET presentation contract using the real Shared DTO project.
It does not run Godot or a server, open a connection, create authoritative
monsters, calculate damage/HP, grant skills, or send an attack.

Run with .NET SDK 8.0.425, from a repository containing these new files and the
unchanged Shared project:

    dotnet build tests/CombatTestMonsterProjection --configfile tests/CombatTestNuGet.Config
    dotnet run --no-build --project tests/CombatTestMonsterProjection -- --repository-root "$PWD"

The existing tests/CombatTestNuGet.Config clears package sources. This project
uses only the installed .NET framework and the real repository Shared project;
it needs no external package or temporary root NuGet configuration.
SHARED_DEPENDENCIES.json records the 42 compiled Shared source/project inputs
and the existing NuGet configuration. Rebuild in your checkout before running;
portable-PDB checks compare the executable with those actual source bytes.

Tests cover the five published server model bindings; exact server identities,
names, positions, level, HP and life state; defensive immutable projection;
captured authentication, character, generation, movement, map and view epochs;
independently monotonic test/actor/player revisions and target revisions; conflicting/equal revisions; death;
server reset generation; target selection; retirement and stale replies.
The executing assembly, portable PDB and three actual source documents are
checked at runtime. The tests use synthetic DTO values to probe boundaries,
not a simulated authoritative server or a claim of live integration.

Bind is a LOCAL scene-lifecycle operation. The caller must first authenticate
and admit the movement owner. An invalid binding or departure from 105/10008
retires the old frame and selection. Bind must never be called to accept an
unsolicited reply. TryApply rejects stale or malformed replies atomically while
retaining the current legitimate frame. A reply carries the context captured
when its request was issued; attaching the current scene context to an old
reply defeats the boundary and is forbidden.

Target Revision is monotonic within one Generation. The server's reset-monsters
operation increments Generation and restarts Revision at 1. That transition is
accepted from a newer state, clears the old selection, and does not automatically
select the replacement. Selected is a current observation reference; a later
cast controller must validate it again against the latest admitted state/CAS.

The wire currently supplies no monster direction or movement. HeadingDegrees
and Moving are null. A later native view may retain original model default pose
as a presentation default, but cannot label it server-authoritative direction.
There is no attack, hit effect, projectile, automatic attack, AI, drop, or source
selection-ring implementation in this contract. The server's bounded five-monster
single-impact test policy remains different from original combat.

Native rendering, resource load failures, hit testing and View hooks require
separate Godot coverage. Passing these pure tests does not certify those paths.
