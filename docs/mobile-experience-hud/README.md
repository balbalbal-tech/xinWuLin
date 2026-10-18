# NEW bounded mobile experience HUD

## Confirmed gap

The mobile HUD already displays actual level and experience text; the bag role page already displays current experience, the admitted1→2 cost and the current2-level test cap. Those services and the upgrade request are unchanged. The retained MainWindow `$expSlider` was hidden by the mobile layout, so only the HUD's finite read-only bar/status is added.

## Authority and finite projection

Actual `MobileBootstrapSnapshot.CurrentLevel` uses current Hero84 slot4 (or the admitted82 level); `CurrentExperience` uses current Hero85 slot22 (or admitted82 experience). Attribute overlays remain attached to the same Hero creation. The existing `NextLevelExperienceCost` is already an explicitly NEW bounded adapter: accepted ManualLevelUp plus level1 yields10, otherwise unknown. The server's source-verified uplevel table has target2 cost10, and mobile server admission supports only1→2. This is not recovery of the original mobile `tblPalyLevelinfo` table or a generic60-level curve.

A new read-only `ManualLevelUpAccepted` getter exposes the existing actual accepted bit only for the current connected InMap world owner. Business passes this and the existing nullable cost to the HUD. No new capability/protocol, no query, no upgrade submission, no auto-level and no server/save change.

- Current known Hero, accepted finite profile, level1, experience0..10 and existing cost10: display `经验 X / 10（1→2）` and the corresponding fraction on the original bar.
- Level2 in that accepted profile: actual experience plus `测试2级上限`; no next-level denominator or percentage.
- Missing Hero, unknown level/experience, missing cost or unconfirmed capability: hide the entire bar and explicitly indicate unknown/synchronizing; preserve known actual experience only when it belongs to this current Hero.
- Negative experience, unsupported level, experience above10, or a non10/invalid cost: hide the bar, show a range diagnostic with the real received values. The projector never clamps values into a valid percentage. The existing network validators still reject invalid wire domains; synthetic formatter checks do not widen that admission.

## Original artwork and scope

Use actual MainWindow `$expSlider/Foreground` and `Background1`, `$lblexp`, and the existing `UI_BG_9edae7ec1a.png` atlas. The bar is a NEW304×18 retained-widget arrangement at(100,235), below the existing experience text. The shared original background uses the same fill artwork; it is darkened as existing HP/MP adapters do, to avoid showing a full background as full experience. The complete bar is hidden initially and for every unknown/cap/error state. A known zero is the only case that displays a valid zero fill.

The current portrait author's x≤92 layout and existing level badge are untouched. System task/bag/map entries and old ordinary growth HUD are untouched. Bootstrap merges must retain all other authors' precise changes.

Exact existing resources are recorded in `mobile-experience-hud/resource-proof.json`, SHA256 `64b3a56402108d5a9f74824ee446495d26123cdad49c41d7fbda1f2502b1cf4f`: actual MainWindow297772B/OID404f3b6b0736576619c85354a96102299e52c289, original atlas and actual CJK font. No resource is added to this code payload.

## Actual local validation

- First focused build:0 warnings,0 errors, natural exit0 (2.43s). The actual production projector/source-binding fixture passed22 checks, natural exit0.
- First complete Godot C# build:0 warnings,0 errors, natural exit0. No production or fixture edits occurred during validation.
- Checks cover real-value presentation inputs with synthetic cases: known0/5/10, current Hero absent, missing level/experience/cost, unaccepted capability, negative/over-threshold/large values, illegal or unsupported levels, finite level2 cap, no clamp and actual original nodes. The invalid synthetic cases only exercise display behavior; they do not bypass existing network rejection.
- Before SDK,1183 broad Shared/Client source-resource and fixture leaves plus5 external inputs were locked and rechecked immediately before invocation. Lock SHA256 `9706f6b966e5928d612a910514c268a18eb8b9e5e38b0d344ce90c801686570d`; every locked input and actual source pin was rechecked unchanged at completion. This is a broad source/resource inventory, not a compiler minimal dependency trace.
- Predecessor merge was read-only reviewed: Business Bootstrap includes owner26 flag/parse lines; UI Bootstrap preserves portrait7 Observe/Reset/x≤92 layout/Bind; the source-pinned Client includes owner26 ctor/auth/197 additions with existing manual growth admission unchanged. The actual merged bytes were the compiled inputs.
- No Host/TCP, new progression matrix, rendered UI or pointer test. Original bytes, projection checks and C# compilation do not prove runtime layout visibility. Graphical acceptance remains local to the user.

Actual fixture parameters: complete `integration/mobile-experience-hud` root and exact recovered actual `MainWindow.json`.

- `mobile-experience-hud-build-first.log` SHA256 `8b8736058da24e15a7b92c580dc5df42f9ad32493510e74135146faa9547a47c`, natural exit0.
- `mobile-experience-hud-run-first.log` SHA256 `78b4de31b8c890ccc3a03c2d72022a3a12b19f1afebf4797ffa2a245f6bf1147`, natural exit0.
- `mobile-experience-hud-godot-first.log` SHA256 `b42c64ced2f828d0d3688eb985018b403cfd0e8f480f18773002c7a128ae7398`, natural exit0.

Local development only. Git/Library publishing remains paused; the base is the locally sealed journal45 snapshot, not a new official commit.
