# RoleBag selected-character preview (NEXT candidate)

This candidate is separate from release1063 and storage work. Base: frozen `candidate-novice-hunting-20261008`, with source SHA-256 values in `CHARACTER_PREVIEW_BASE_MANIFEST.json`. Generated build/import caches, runtime, previous validation, verification, deliverables and private runtime were excluded from the copy. No server logic, saved character state, original GS, stopped NPC16 or Lua4 was modified or executed.

## Verified original source

- Pinned Unity commit: `10997606fbcb870f23762487239e6a5fa9f7db72`, repository `balbalbal-tech/jianxia2`.
- `Assets/Resources/RoleBagForm.prefab`: fetched through read-only GitHub blob API; exact 700974 bytes, blob `d490f22b543f42a71bbdbb0eb91602410e9de4de`, SHA-256 `6f0f50557c1d592336e8f1d82942e260faf6a6a6baca62d234641083a75f49ee`. Rechecked against existing retained conversion.
- `$RoleModel` GameObject `1974285216377724`, source line 26807, under `$RoleAttributeForm?`. Local Unity position (10,-210.03,0); authored 3D quaternion faces 180 degrees. The NGUI widget is 174×574; collider center y=226.8 gives converted interaction rect (-87,-513.8,174,574).
- Source button has empty onClick. No Camera component is serialized in this prefab. Existing complete tree audit (copied as `source/controller-tree-receipts.json`; originating audit `analysis-inputs/ordinary-storage-ui-20261008/README.md`) found no RoleBagForm controller in the pinned source. This implementation does not reconstruct an unavailable controller.
- Original male1011 and female10212 assets are the same hash-verified glTF/bin/textures and original idle animation already used by creator, selector and world, verified by `AdventureAvatarAssets`.

## NEW adapter and supported boundary

- Ordinary adventure `ShowStarterInventory` now binds the entered character's authenticated `AdventurePlayerSummary`. No synthetic/default fallback identity or equipment appearance is manufactured.
- Keep the original frame, equipment controls, stat rows, anchor parent, anchor position and 174×574 interaction rect. Remove only its incorrect 2D interpretation of the original 3D quaternion.
- Transparent 260×574 viewport uses the free central avatar region. Original inner equipment boundaries are x=-122.7 and x=149 relative to `$RoleAttributeForm?`; viewport x=-120..140 stays between them. A rejected preliminary 340px width crossed the original inner ornament controls and is not the final implementation. This render framing is NEW, not inferred from the collider width. Camera uses the already verified creator model projection; its applicability/framing in RoleBag is a NEW adapter. Clicking the original interaction control rotates 30 degrees, also NEW because its source callback is unavailable.
- No equipment model swaps are claimed. Equipping affects existing inventory/state only; preview remains the selected original base appearance.
- One isolated viewport/actor/model cache per open panel. Close/rebuild/logout removes actor ordering entries and disposes cache synchronously. Hidden panel disables rendering; resizing adjusts viewport pixel dimensions without stretching aspect or reloading the model. Identity/generation/revision checks prevent late old-character updates from restoring retired models.
- This incremental hookup is for the current ordinary adventure path. Legacy unrelated server inventory paths are not advertised as restored.

## Verification

`python tests/RoleBagPreview/verify_source.py` verifies exact source bytes and retained anchor evidence.

Build with workspace toolchain: `dotnet build client/Jianxia2.Client.csproj --no-restore` (after initial restore/import).
Run presentation fixture with `ROLE_BAG_PREVIEW_OUTPUT=<fresh output> Godot --headless --path client res://QA/RoleBagPreviewAcceptance.tscn`; omit --headless only when display ownership is granted.

The fixture is explicitly UI/model presentation evidence, not account/network/gameplay evidence. It covers both exact assets, transparent own-world viewport, original idle, rotation input, resize, stat non-overlap, repeated close/reopen, logout/reentry, current and stale identity updates, unsupported identity and selector-to-world transitions. Rendered screenshots and final counts are recorded separately after actual display validation. Headless checks cannot prove appearance, foot clearance or transparent edge quality.

## Latest non-visual results

- Source audit PASS; build PASS with 0 warnings/errors.
- Final headless fixture: 192 checks PASS (`validation/character-preview-headless-r5`), including all 25 equipment slots, stats, synchronous render-order cleanup and exact-model lifecycle.
- Existing creator/selector regression: 55 checks PASS (`validation/creator-regression`).
- All 3688 frozen base files rehashed unchanged.
- Display launcher: `scripts/check-rolebag-preview-display.sh <fresh output>`. Run only after the shared display is granted.

## Final rendered acceptance

Final source builds with 0 warnings/errors. `CHARACTER_PREVIEW_VALIDATION.json` records source hashes and all evidence. Latest headless run passes 192 checks; rendered run passes 312 checks and exits 0. Both original models were rotated through 12 headings. 28 isolated RGBA captures (12 headings plus two resized views per gender) have transparent margins on every side; see `validation/character-preview-rendered-final/pixel-audit.json`. All eight full-panel images were visually inspected for complete head/feet, original frame preservation, transparent compositing and no equipment/stat overlap. Source UI JSON/assets remain byte-identical.

Display was released after a fresh CUA inventory confirmed the Godot window was gone. No display service or settings were changed. This remains a separate NEXT candidate and has not been merged into storage, release1063, GitHub or Library.

## Separate real production wiring acceptance

`validation/character-preview-production-live-r1/live-report.json` and `runner-report.json`: **78 checks PASS**, client and production host exit0. Each gender uses a fresh normal registration and creation, actual world load and authenticated wire appearance. Real I/Esc input opens/closes inventory via server-issued context; source mouse rotation works; logout then login/reselection restores the same saved character and exact original world/bag model. Six captures show the actual world behind the bag. Both saved characters remain level1/experience0; no story progression, seed, import or synthetic reply was used. Credentials lived only in client memory; temporary private saves were removed by the runner. This is additional evidence, not a relabeling of the 312 presentation-only assertions.

No production fix was needed. Added only three QA files and two runner files for this check. Final production hunks are frozen in `CHARACTER_PREVIEW_PRODUCTION.patch`; merge those hunks rather than replacing storage-edited files wholesale. All source hashes are in `CHARACTER_PREVIEW_DELTA_MANIFEST.json`.
