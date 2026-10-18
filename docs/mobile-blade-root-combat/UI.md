# NEW BladeRootCombat UI and menu 23

## Scope

This is a default-off, fresh-save **single-root experimental combat** client entry. It uses the two server catalog-3 definitions (GS2359/display1038 Tumo and GS2360/display11027 Wubu), one pending root and the original K/shortcut-1 nodes. It is not a normal skill-learning grant or complete original game balance. No child-skill chain is exposed. The shared contract and server decide the actual rules, weapon eligibility, MP cost and hit/miss result; this UI does not reimplement their arithmetic.

Menu 22 remains the independent catalog-2 **no-damage action demonstration**. Its enum, helper, save directory and launch switch are unchanged. Menu 23 does not migrate any old character or item. The normal six-skill book, learned ledger, shortcut arrangement and epochs are untouched.

## Windows entry

Use the existing `Start-MobileTest-Server.bat` and `Start-MobileTest-Client.bat`, choosing **23** at both ends. Only one client/active character is supported in this profile. The initial menu recommendation remains **8**. No existing JSON or save is silently changed.

- Runtime: `new-mobile-blade-root-combat-25-8-v1`.
- Save folder: `runtime/saves-mobile-blade-root-combat-20261018-v1`.
- Explicit launcher switch: `-BladeRootCombat`; raw protocol capability argument: `--mobile-blade-root-combat true`.
- Existing transport: repeated/Godot/native clock, OrdinaryCreature, EquipmentCrossMap, MultiCornerPath, bounded portal lifetime on the server. This does not open a second-player slot.
- Maps/Native/Godot paths are reused read-only from existing configuration. Feature booleans are not imported into this fixed profile. Explicit additional per-call switches, including false overrides and menu22's BladeActionDemo, are rejected.
- The old successful-build receipt/shared-lock and exclusive build/import generation logic is retained. No build or process is started by the finite PowerShell fixture.

Create a new male1011 test character, press **I** and equip this profile's real blade from bag0. Go through the existing portal to map8, select the actual live known thug28732, open **K**, explicitly choose Tumo or Wubu, close K, then click shortcut1 or press **1** once. The interface clearly labels NEW single-root combat, possible misses, no child chain and incomplete original mechanics. It does not automatically equip, refill, approach, cast, retry or teleport.

## Authoritative projection and retirement

The business adapter uses the dedicated `CanUseBladeRootCombat`, `BladeRootCombatState/Error/Pending`, `IsBladeRootCombatTarget`, `CanCastBladeRootCombat`, `TryCastBladeRootCombat(target, displaySkillId)` and explicit read API. It accepts only the root policy/catalog3 and its two validated descriptors. The old demo path still uses its own API/policy/catalog2. The selected display ID starts at0; there is no fallback to Tumo. Changing the next selection cannot modify an already pending definition.

- Cost is read from the current server descriptor. Current MP is the existing authoritative85 projection; no prediction or local debit is performed.
- Weapon `Known/Approved` comes from the current accepted server state. Merely carrying/displaying type1001 is not eligibility.
- Target selection retains owner, scope, entry, creation and death identities. The current registry/Networking target gate must still accept it before display or input.
- Target health comes only from that current scope's `Project(entry).Health64/MaximumHealth64`. Unknown or invalid ranges are labeled unknown, never zero or clamped. A stale/nonselected target does not retain old numbers. No176 accumulation or RootImpact-derived health is performed here.
- Reconnect, leaving the map, character/hero/scope change, logout and reset revoke selection, panel, shortcut and visual ownership through the existing reset hooks. Modal/text focus and original click token guards remain. A pending/unknown result never auto-retries.
- A single scoped read on entering the accepted scope and explicit K/manual refresh reuse the current read API. There is no polling loop or write retry.

## Evidence and validation status

Base is sealed local110, now official `6887a3240365e5f8ea95fe32c14d92b8da2ac76e`; the exact local manifest is `05b74b5f3efe62df8431cc40684b0e705005d5f605d4bcd1446aff3327b12727`. The reset-recovered plan was SHA256 `040fd0eda0174bf6f65e71919c9dea5dcbcb6c3b1ed140e2e40b35ed2e7fd197`.

The candidate adds no original asset. It reuses the same source K/HUD, two original icons and real notice/font prerequisites as the earlier blade demo. The existing `MobileTumoDemoUiProbe` keeps its old demo checks and adds catalog separation, real supplied HP/MP display, unknown/invalid/stale health, explicit selection, pending definition, low MP and owner/reset checks using actual original nodes with synthetic qualified inputs. These node inputs are not a server combat test. Networking/Host/actor validation belongs to the joint feature evidence.

Author PowerShell validation:43 actual launcher-preparation checks and192 actual menu/helper/dispatch checks passed with natural exit0. The tests parsed/executed the original finite functions, used temporary configuration and a no-game launch double, and verified old22 definitions/order, default8, both BATs, fixed parent flags and separate saves. Inputs were locked before/after; no source delta occurred. An initial pwsh version query before sourcing the recovered environment failed134 on a read-only default cache path; it never entered a fixture. Using the existing environment's writable XDG directories resolved that environment issue without changing production or test code.

The newly derived and fully recovered UI prerequisite closure is25 existing official paths (4JSON and21 image/font paths),22 distinct blobs. Each OID/size/SHA and PNG/font/JSON structure was checked. The original184-byte `QA/MobileTumoDemoUiProbe.tscn` was separately restored with official blob `b38eb9fd252f5cfb5ce59c5fe0cfa61f1ea0baee` before the joint client window. These are existing resources, not new Git asset payload. This reset recovery does not claim that the unavailable historical42-resource lock was rechecked.

Integrated validation completed on2026-10-18. The joint third Godot build naturally exited0 with0 warnings/errors. Its actual compiler capture contains all six C# leaves in this UI candidate at their exact candidate SHA256; the shared run's postcheck found no source drift. Using that same DLL, the original `MobileTumoDemoUiProbe.tscn` naturally passed39 checks (the retained23 demo checks plus16 root-combat checks). No production or UI fixture changed during these checks. This was a headless original-node/pointer and synthetic-qualified-input check, not a rendered screenshot or a second end-to-end server combat run.

The joint client window retained its separate first consumer and feedback-node failures and narrow fixture corrections. In particular, the earlier feedback-node failure compared raw glTF channel count to Godot Animation track count; that separate fixture correction did not change any of these13 UI/menu leaves. The UI39 scene itself ran once and passed. Host/network/feedback results and their failure history remain in the joint feature's own evidence; they are not recounted as additional UI checks.

Validation references (original logs and natural exit files are retained):
- Author launcher43: `mobile-blade-root-combat-ui/validation/launcher-first.log`, SHA256 `3f46d72a6aa0312bca4c8dccd92da51b09945fe95dfea10629b1033298f4308d`.
- Author menu192: `mobile-blade-root-combat-ui/validation/menu-first.log`, SHA256 `1acd446a376484b794f14843e80b40f2abb21f4c3d27a2574536af27c8c96ade`.
- Joint Godot third: `mobile-blade-root-combat-client/validation/third/godot-build.log`, SHA256 `8bd8b544efd8b3b66ed14ce3db39b17c7c654ebdd36e00ad15be0b9147a0a775`.
- Original UI39: `mobile-blade-root-combat-client/validation/third/ui-node.log`, SHA256 `fa078ea0c67a4003ad5fafff18ea1d6eb8b465c3811cafabe907b104700e6c90`.
- Exact six compiler-input rows, all13 candidate postchecks,25 assets plus original scene and these log/exit hashes: author `FINAL_VALIDATION_RECEIPT.json`. The final payload changes only this document after testing; the other12 leaves remain the tested bytes.
