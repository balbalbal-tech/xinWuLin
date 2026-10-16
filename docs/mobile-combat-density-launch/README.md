# Three-target practice startup

Existing bounded equipment-cross-map, ManualLevelUp, Starter261 and CombatPractice prerequisites remain required. Add -MobileCombatDensity to the mobile launcher for both Server and Client, or set JSON MobileCombatDensity:true. The default is false. This forwards --mobile-combat-density true after the existing practice capability; it does not enable any prerequisite implicitly.

The ordinary Start-BusinessLocal launcher accepts and preserves the JSON boolean but never activates this mobile extension. String values such as "false", numbers, null, objects and arrays are rejected. Explicit PowerShell false overrides saved true.

Validation: exact production function/AST check completed naturally with exit0 and67 checks; no SDK/native/game process launched. It checks strict parsing, prerequisite rejection, exact server/client arguments, preservation and explicit overrides. First attempt failed before the test because the default PowerShell cache directory was read-only; isolated HOME/cache/config succeeded. Actual game/render/runtime coverage belongs to the paired density batch.

Official before blobs: Start-MobileRepeatedLocal.ps1 32d642510677ce59a75e2aacec65db4bb2f27643; Start-BusinessLocal.ps1 1d1101b108ac983cde0ce6ca6dd8fed829d4ad0b. Byte hashes matched the published combat-launch candidate before editing.
