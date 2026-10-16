# Finite practice medicine launcher

Adds `MobileCombatMedicine` (strict Boolean, default false) to the existing launcher configuration and `-MobileCombatMedicine` to Start-MobileRepeatedLocal.ps1. Requires MobileCombatPractice; its existing growth/Starter261/equipment-crossmap prerequisites remain enforced. Server and client both receive `--mobile-combat-medicine true`. Existing Wenshu, Fuhu, Second, Field, Retaliation, Revive and RemoteLife switches are preserved. Start-BusinessLocal only reads/preserves this setting; it does not activate mobile medicine.

Example: add `"MobileCombatMedicine": true` beside the existing valid practice configuration, then use the normal server and client Start-MobileRepeatedLocal launch commands. An explicitly supplied PowerShell switch value takes precedence over JSON. Turning this flag off removes its pair and preserves prior arguments. Medicine source is packaged by the paired Host under Online/MobileMedicine/Resources; no extra path option is invented.

This is the explicitly NEW finite practice inventory/MP recovery capability, not the original unrestricted shop or native full UseItem chain. Actual item ownership, grant/use eligibility and persistence belong to the paired Host consumer. No automatic inventory, MP or level changes are performed by the launcher.

Exact beforeimages are the frozen Wenshu217 launcher afterimages, recorded by SHA256 in this batch's manifest; this batch does not claim an independently fetched official commit baseline. Dependency: paired medicine Host/client capability parsing must be published together.

Validation: isolated PowerShell production-function checks completed naturally with exit0, FINALPASS243. Covers parsing, strict bool rejection, explicit-switch precedence, dependency rejection, both endpoint argument generation, prior switch preservation, and ordinary-launcher nonactivation. No SDK, native binary, Godot scene or game process was launched by this check. Full gameplay validation is separate.
