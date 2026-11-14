# V4 controller lifecycle integration closure

No production changes. Six complete pinned production sources compile together: all four NewMapScopedFieldAiController partials, NewFieldPathCornerStep and NewFieldWindupImpactWindow. No V4 method is copied or rewritten into a test mover. The older NewFieldAiController file supplies its unchanged shared policy/owner/pose/strike type declarations only, stopping before that older controller class.

Checks enter the real V4 constructor and real PlayerAttack → TryIssueStrike → TryBeginWindup path, then combine Tick, TryImpact and TryObserveWindupPresentation. Targeted boundaries: player death clears pending windup and failed observation is not empty-success; invalid owner or missing target retires; a new monster generation resets pose/life and rejects old intent; leaving leash cancels without refunding the consumed cooldown; a due+251ms impact is rejected. A valid due-time impact once is the non-vacuous baseline. No additional gameplay behavior is introduced.

Exterior.cs explicitly substitutes WorldCombatCore (simple in-memory test hit), opaque owner/monster source data, policy containers, navigation (direct controlled line) and TimeProvider. These substitutes do NOT prove actual core authentication, damage, journaling, policy parsing or real map navigation. Real HasAggro/ClearAggro from Proactive participate; proactive acquisition and enrage are not enabled/tested. No Host/Main/Auth/Store, Godot, native resource, network or real navigation engine executes.

Bounded direct csc /noconfig plus pure executable, SDK8.0.428/net8.0.34, 512MiB heap. See VERIFICATION.json for source pins, actual diagnostics/exits and frozen hashes. This closes a controller cross-partial orchestration boundary, not full server/client or live-map acceptance.

`python qa/field-v4-lifecycle-integration-v1/run.py SDK_ROOT` uses actual repository production files, extracts only shared contracts from the older file, and uses previously committed field-ai-arrival-v1 Global.cs. Portable runner syntax-checked only; recorded invocation used local response files.
