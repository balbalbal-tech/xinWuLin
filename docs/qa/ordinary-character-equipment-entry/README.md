# Ordinary character tab: read-only equipment navigation

The original inner `RoleBagForm/$RoleAttributeForm?/btn/$RoleEquip` tab opens the existing NEW training equipment page with a fresh server Read. It is labelled `装备页`, with a NEW read-only tooltip. This is navigation, not original GS multi-slot equipment: it does not automatically Claim, Prepare, Confirm, Equip, or Unequip. Empty ownership is permitted by the navigation gate; the actual window below used one owned item and an empty Weapon slot.

Three Client source files changed. Host, Shared, Store, schemas, existing journal, and ItemTips entry remain unchanged. View generation, character owner and equipment transport/local/receive/character/connection/map/epoch/life fence the callback. Normal walking may advance the world revision; the existing movement, unknown-outcome, pending-mutation and fault gates remain authoritative. Closing the character page precedes the existing equipment Open, which rechecks admission and sends a fresh Read.

## Evidence and limitations

- Actual helper/existing-state pure tests: 32 checks, synthetic identities; not UI input or server history.
- Full Client build: 105.46 seconds, zero warnings/errors. New Client `614d1d9c…` uses fixed Host `f05b2e33…`; both Shared binaries are `5f757851…`. The previous task-journal build outputs and changed source bytes were archived before the authorized isolated stage reuse. Its historical results are not relabelled as this Client.
- E01: 23 checks / 14.452 seconds, FAIL before tab click at a combined label/font/fixed-width assertion. Individual component values were not logged; this failure is retained, and no unique cause is retrospectively asserted.
- A separate same-DLL, no-Host diagnostic opened the production view with synthetic display data. Both labels were observed at font 30, size/minimum 90×36, measured width 90, runtime center (0, 5.5). The original `overflow=2` ResizeFreely behavior changes Label.Size. These are observations, not actual-character navigation or GPU proof.
- E02: independent normal entry from the complete successful journal terminal 100, not E01's terminal. Main 38 checks / 15.816 seconds, strict joint gate 16 checks and Store audit PASS. Actual original input opens the character tab, obtains a fresh confirmed Read, then closes through Cancel. Exactly two equipment Reads and one Cancel; no task, inventory, movement, travel, attack, or equipment mutation. Complete Store history 100→102 contains only two Resume transactions; three read/view markers have the same root. Owned quantity stays one, Weapon slot empty, basis 25, HP/XP/task/targets unchanged.

E02 checks text/font 30, actual/minimum/measured horizontal width within the original source width 120, and original parent/tab coordinates. It does not require a fixed Label.Size, claim that height 36 fits source height 30, or claim GPU/pixel validation. Retired controls are observed hidden/disabled; no detached callback was artificially invoked. Earlier `59d588…` was an unrun QA draft; `8e02e…` actually ran as E01 and failed; `601ac2…` ran as E02. No production source was changed to accommodate the QA geometry correction.

## Reproduction boundary

The two published pure-test files preserve their executed bytes and original relative QA-layout references. They are witnesses, not a standalone clean-checkout build recipe. Main probes contain private fixture data and are not published; safe evidence records their exact hashes and behavior. Original UI assets already exist in the repository and are not newly added by this release. No new all-map, Windows-launch, combat, or renderer validation is claimed.
