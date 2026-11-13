# Life-skill detail selection QA, 2026-11-13

## Change and result

One production file: GameUi.LifeSkillJournal.cs. The original skill-3 click cleared the row signature and recreated unchanged rows on the same view. The complete before-source managed check observed four clones/registrations after three clicks. The candidate preserves rows for detail-only selection; 128 repeated clicks retain the same row, button and single subscription.

All thirteen controlled candidate cases passed: unchanged/new-revision snapshots, 1-to-3 navigation, character/generation changes, admitted/unavailable records, real content/stale snapshots, close/reopen with captured old delegates, reset, invalid/disabled/queued/detached/foreign/hidden callbacks and restoration, current pager gates, and the explicitly remaining real-snapshot rebuild behavior. The model admits at most two current rows; no impossible extra page was introduced.

Four managed stages exited 0, with empty compiler diagnostics and no stderr. Official GodotSharp known-Client csc exited 0 in the fixed e61 graph, with twelve existing CS9258 informational diagnostics, zero warnings/errors and 2,480 generated files. The eighth precreated generator directory remains legitimately empty. Produced Client DLL/PDB were not run.

A pure byte reader checked PE/PDB correspondence, all 1,534 original plus 2,480 generated embedded sources, and nine methods tied to the exact candidate. This is disk metadata/source binding, not loaded-memory hashing or native behavior.

## Boundaries

- Godot tree/signal/Prefab/recipe/Close behavior in the managed test is explicitly simulated; the complete UI/admission methods are real.
- Original SourcePrefab construction, GetImage, native disposal/refcounts, rendering, layout and crafting permission execution were not tested.
- True snapshot changes and repeated life-tab opening still rebuild rows. No general registration/atlas leak fix is claimed.
- Compile uses fixed e61 plus this one file, not later main or a complete restored original resource graph.
- The prepare recipes never execute commands. No SDK, PE/PDB, image, font or original JSON binaries are committed.
