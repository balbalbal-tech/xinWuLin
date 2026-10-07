# Movement acceptance versions

`VALIDATION.json` remains the exact initial 2026-10-06 module report. Its MovementService entry is 16,694 bytes / SHA256 `90ef9d2ec99822fc9e82912ead29323da0fe5af8b916d006fcbdf5655fbb006b`; that is a historical source version, not the currently published implementation. No historical test hash has been rewritten.

The later successful checkpoint fix clears the transient movement failure code and preserves the owning tick's dirty-actor notification. The module was rerun with the same 11 scenarios / 1,686 assertions. Its report and actual source/test/DLL manifest are in `../AdventureHost/results/authority-regressions/`.

The final real-host suite additionally verifies unsaved-to-saved notification and cross-owner save-barrier recovery. `../AdventureHost/results/final-20261006/` records 10 scenarios / 725 assertions, the complete 108-file tested source closure, and actual loaded managed/native hashes. Its preserved old-growth compatibility report records 30 scenarios / 317 assertions without weakening the original prefix expectations.

The actual production-server-to-Godot run is a separate 32-assertion, seven-image record under `client/QA/adventure-results-20261006/render-current-native-r4/`. It does not change the historical module report into a rendering or original-GS-equivalence result.
