# Real GS1228 host tests

Run the Release test executable with repository root, verified maps_s.pak and a fresh report directory. Set LD_LIBRARY_PATH to the existing reviewed modern-business Lua native library directory. The test uses actual BusinessServer TCP, authentication, ordinary Adventure creation, real storage failures and cold reopen. Explicit QA setup is labeled and never touches original user saves.

The controlled TimeProvider advances only the clock; the production background LifecycleLoop calls the real18Hz admission boundary and HP port. No direct fake reply, private per-skill timer, client healing or original GS execution occurs.

An optional fourth argument `prepare-visual` makes a fresh private QA save with an unlearned1228 registry, source-valid faction10/route30, level53, prerequisite1223L1, explicit test EXP/cash and actual missing HP. Credentials remain in a private mode0600 file and are never printed. `visual-profile.json` contains the private paths for the client acceptance worker. This is a test profile, not production initial values or a recovered original character.

Final reviewed regression:191 host assertions, including53 targeted additions over the original138. The added save-recovery tests receive unsolicited2087 directly without State polling, including a separate real NPC producer becoming dirty after early combat recovery. Cold-load and actual moving-regeneration cases are covered. Final host report: verification/host-p2-r2/report.json. Separate existing suites passed46 creation assertions and1686 navigation/movement assertions against the final host DLL.
