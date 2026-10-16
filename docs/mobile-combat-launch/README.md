# Explicit mobile combat practice launch

In the existing `runtime/business-launcher.local.json`, set the JSON booleans `MobileManualLevelUp`, `MobileStarter261`, and `MobileCombatPractice` to `true`. Use the bounded equipment cross-map server launcher and equipment cross-map client launcher. All three default to false. The equivalent PowerShell switches are `-MobileManualLevelUp -MobileStarter261 -MobileCombatPractice`; an explicit switch value overrides its JSON value.

Both processes receive `--mobile-combat-practice true`, together with the existing growth/task capabilities. The server uses the repository's existing growth, experience and StarterStory resource directories. This adds no source download or automatic native build. Authentication must accept the capability before use. Ordinary launchers preserve the shared setting and report that it is not enabled in their mode.

This NEW practice domain requires an actual level2 role and explicit lesson request. The lesson grants GS35/L1 with separate Gas10. It does not claim original level12 eligibility or task273 completion. Existing unmarked characters are not migrated by enabling this setting. The saved growth/task flow and its dependencies remain required.

Validation: actual PowerShell parser and extracted production configuration functions, 52 checks, natural exit0. Checks retain disabled output, resource preconditions, incompatible modes, strict boolean types, CLI forwarding, explicit switch precedence, and shared configuration preservation. No Windows process, native DLL, Godot or gameplay execution is claimed by this launcher check.
