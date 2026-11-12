# NPC learning confirmation identity checks

20 assertions cover four groups: same GUID with changed creation identity, death/revival identity, replaced scope entry, and unchanged identity. Existing guards reject stale confirmation before the next UI tick. Fresh identity requires a fresh offer and explicit Learn; unchanged identity sends once and remains pending without optimistic ownership.

This project links 11 unchanged C# files from ../MobileCombatLessonLifecycle.Checks, published in main 856d211e9e9e5c41767812c37510d636fa9016de. Its extractor and SOURCE-SPANS.json remain the fixed source contract. No support files or extractor are duplicated or changed. SOURCE-IDENTITY.json pins all 12 fixture inputs, two whole client sources and the shared extractor contract. Program.cs exactly matches the actual compiled source resource and PDB document. Links preserve source bytes, not build paths or binary reproducibility.

From repository root:

    python3 tests/MobileCombatLessonLifecycle.Checks/check_excerpts.py
    dotnet run --project tests/MobileCombatLessonNpcIdentity.Checks/MobileCombatLessonNpcIdentity.Checks.csproj

The portable project recipe has NOT been run. The actual successful run used narrow direct csc compilation and reused Shared/Protocol binaries verified against their successful menu build and successful 19-test build, with PE/PDB/source resource checks. Repository ProjectReferences can rebuild dependencies and are not a claim of byte-identical output or an executed MSBuild path. Verify SOURCE-IDENTITY.json hashes before reproduction.

Real Main/selection/lesson and request correlation methods are source excerpts. NPC creation/death identity, scope entry, session and Godot controls are explicit doubles. No native spawn, death, revival, full dispatcher, full Main, Host, Store, TCP or Godot execution is claimed. Synthetic packets do not establish server authorization or persistence. No new skill permission, pending bypass or automatic Learn resend is introduced.

See docs/qa/mobile-combat-lesson-npc-identity-20261112.md for actual results.
