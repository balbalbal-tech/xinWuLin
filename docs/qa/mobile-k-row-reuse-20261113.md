# K skill-row reuse: 2026-11-13

Changed production file: `client/UI/GameUi.MobileCombatSkills.cs`.

Within the same K panel, rows are reused by skill ID with a six-row upper bound instead of repeatedly cloning and abandoning wrappers. Rebinding disconnects the prior handler, requests ScrollBegin notification, disables the button and retires hints before adding the new callback. Panel owner, book Epoch and row revision prevent stale handlers from acting after a swap or reopen. Broken rows or partial construction failures close that panel rather than silently replacing rows inside a damaged pool.

Evidence in `tests/MobileKRowReuse.Checks`:
- One whole-source managed baseline observed the original 18 clones after three rebuilds.
- Sixteen candidate scenarios passed using the actual Skills, ShortcutBook and HudTooltip methods with explicit managed Godot/Prefab/Hint doubles.
- Official GodotSharp compile-only passed for the known fixed-f75 Client graph plus this one change: 1,530 Client/component sources + one support source, zero warnings/errors and 12 informational diagnostics.
- Disk PE/PDB metadata and embedded-source checks linked all 4,011 documents and ten selected K methods. The public record keeps only a compact summary and the relevant K binding.

The initial fake-API nullable compilation failure and the later post-compile reader's eight-directory/nonempty-category mistake remain recorded separately. Neither was hidden by a compiler rerun.

The compile graph is fixed at `f75f73c9c05a37b211e080657a943261e416431e`; it does not cover the later MapLoader change. No original Prefab/GetImage chain, rendered K page, native up-event cancellation, layout or native resource destruction was tested. The managed notification order is not a native release guarantee, and this is not a complete resource build.

Use the saved-evidence checker or the prepare-only recipes in the test README. Recipes create inputs but never execute the compiler or fixture.
