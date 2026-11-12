# Mobile combat per-skill hint: staged verification status

The original research at `docs/feature-gaps/skill-hud-feedback-20261112/` is a fixed historical source review. This update records subsequent implementation and measured checks without rewriting that earlier cutoff.

- Three production files change text projection only: BusinessMain.MobileCombat.cs, GameUi.MobileCombatHud.cs and new MobileCombatSlotHint.cs. Existing per-skill allowed/visible and click-authority gates remain unchanged. Shared state is explicitly not a per-skill readiness conclusion.
- Actual method16 passed with new direct-csc PE/PDB identity and exact ordered output. See `tests/MobileCombatSlotHintChecks/`. Controlled pending/unknown/resource inputs are not real transport evidence.
- Actual complete Client restore/build passed0/0, zero warnings/errors, with all analyzers and Godot generators retained. New1531 source documents plus2480 actual generated documents were verified with their recorded SHA256/SHA1 algorithms and embedded bytes. See `docs/qa/mobile-hud-client-compile-20261112/`.
- Actual GameUi hover/click/native regression remains not run. Its external fixture/loading work is separate and is not included as passing evidence here. This staged change does not await whole-project acceptance, nor claim that layer or all gameplay is complete.
- Both earlier failed attempts remain disclosed. No failure receipt is overwritten or re-labelled as success, and the original restore failure's root cause remains unknown.

Scope remains the explicit BusinessMain mobile practice mode and its existing dependencies/accepted learned-level rules, not all default main screens. No new permission, original-GS cost/refund, authentication, Host or Store completion is claimed.
