# Explicit 29-placement practice field

In runtime/business-launcher.local.json, set MobileCombatField=true together with MobileCombatDensity=true and its existing MobileCombatPractice/MobileManualLevelUp/MobileStarter261 prerequisites. Both server and client must enable the capability. Server uses bounded equipment-crossmap; client uses equipment-crossmap. MobileCombatSecond can remain false: the field does not grant a second skill or require it.

Start-MobileRepeatedLocal.ps1 also accepts -MobileCombatField. The launcher forwards --mobile-combat-field true to the selected server/client. Missing or false stays off; explicit -MobileCombatField:$false overrides a saved true. JSON strings/numbers/null/objects/arrays reject. This is the finite29-placement field, not a claim of full original AI, rewards or arbitrary NPC admission. Existing skills, Gas and character ownership remain unchanged.

Start-BusinessLocal preserves this known boolean and diagnoses that ordinary mode does not enable it. It retains all existing density/second keys. No added downloads, native build options or source paths are required by this launcher change.

Actual focused PowerShell session8466 natural exit0,99 production-function checks: all previous second/density checks, field dependency, server/client exact arguments, strict JSON types, independent Second=false, explicit false override and ordinary read/write retention. No SDK/native/game or actual Windows-machine execution was performed.
