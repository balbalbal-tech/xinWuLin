# Life skill row lifecycle regression evidence
Final production changes are exactly GameUi.LifeSkillJournal.cs and GameUi.OrdinaryCrafting.cs. Life30 detail selection is already a prerequisite; the cumulative additions are unchanged-tab reuse, panel-captured tab callbacks, and a per-panel skill-ID pool capped at two for the unchanged admission model (IDs 1 and 3).

Saved layers:
- Tab: 1 before + 16 candidate checks.
- Captured tab fence: 1 before + 19 candidate checks.
- Final pool v2: 1 before + 29 candidate checks, including root-Button rows and exit unsubscription.
- Fixed db8584 known-Client API compile: 35.696 seconds, 12 informational diagnostics, zero warnings/errors; disk PE/PDB verifies 1535 original/support + 2480 generated = 4015 embedded sources and 14 selected methods. DLL was never executed.

Run the saved-evidence reader from any location:
python3 -B tests/LifeSkillRowLifecycle.Checks/verify_saved.py --selftest

Reproduction preparation only:
python3 -B tests/LifeSkillRowLifecycle.Checks/prepare.py --mode pool --repo REPO --sdk SDK_8_0_428 --libraries PINNED_LIBRARIES --out NEW_DIRECTORY
Use --mode tab or fence for their exact historical sources. Use --mode api with --nuget EXISTING_PACKAGES for the fixed known-Client graph. Inputs must match source-binding/toolchain/compile-inputs hashes. Preparation writes response/config files and a command recipe; it never executes commands, downloads tools or changes system settings. API compilation needs the exact recorded known-source graph, not any later checkout.
Execute a prepared recipe only with separate bounded supervision, isolated HOME/TMP and process-group cleanup. The API recipe is compile-only and must not load its DLL.

Managed fixtures use real Life UI/admission/DTO code with explicit Godot, prefab, icon, queue and failure collaborators. They do not construct the original SourcePrefab or call GetImage. No native rendering, pointer-release, layout, atlas lifetime, crafting authorization or complete original-resource build is claimed. See TEST-MIGRATION.md for historical assumptions and final assertion migrations.
