# HP shortcut candidate: original manual slot support, NEW fixed placement

Base: published HP commit `780275389f1f5cb03ca08858a2f686388cf208fd`. This is a new independent candidate after the frozen HP46 batch, not a change to that frozen payload. The independently integrated new bytes passed the focused checks recorded below. Previous HP117, client33 or other batch results are not used to certify this batch.

## Original source and explicit placement difference

The original `SpellState` has 33 shortcut entries. `AutoSetItemInfo` (120–143) filters usable shortcut-field class4/sub0 items and selects `item3rdClass + 30`: the original HP34501 class0 automatically goes to30, while MP34511 class1 automatically goes to31. We do not silently migrate the already published MP30 binding.

The original manual selection supports each of the three medicine slots independently of that automatic classification: `SpellitemBagForm` 159–168 constructs slots30+i, 218–221 emits `UserChangeQuickUseItem`; `itemQuickUseForm` 115–116 receives it and 323–328 passes the selected slot/prototype to `SpellState.SetOneShortcutItemInfo` (104–117). That setter removes duplicate prototype bindings but imposes no class-to-slot restriction. The renderer uses k30..32 and index k−30 at `itemQuickUseForm` 275–282. Original433 kind0 saves the entire comma-paired configuration at `SpellState` 188–201. The actual use consumer resolves current inventory by the bound prototype before `ItemStorage.UseItem` at `itemQuickUseForm` 353–358.

Thus this candidate deliberately fixes MP34511 at existing slot30 and HP34501 at slot31 using the source-supported manual slot domain. HP31 is NEW practice placement, not the original automatic HP default. Slot32 and all other31 entries are outside this editor's supported domain. Exact source and original second-control pins are recorded by the client/source owner.

## Independent persisted owners and original wire

`StoredMobileMetric.HpMedicineShortcut` is a new optional, null-omitted owner. It reuses the immutable shortcut record shape but has a distinct HP policy, actual HP grant instance/generation/source SHA, initialization, successful revision and last-change receipt. The existing MP owner class, policy, receipts and original store implementation are unchanged. No migration or automatic rewriting of old MP records occurs.

HP can be claimed and its shortcut owner initialized before MP has ever been granted. Each owner stores a full33-cell single-medicine projection: MP owns only30, HP only31. Host publication composes these two verified, nonoverlapping projections into one original434 kind0 full33 snapshot. This explicitly NEW split persistence does not claim two original wire namespaces. Missing owners are unknown, not inferred old empty configuration. Initial all-null configuration is created only under the corresponding explicitly accepted capability after a real grant.

Original433 still has no request serial. The Host compares the full incoming33 snapshot with the current composite, preserves every unsupported entry, admits only the exact per-slot type, and permits at most one changed medicine slot per transaction. It then stages only that slot's independent owner in the existing whole-proposal save path. The other owner's unchanged cell is removed only from the one-owner projection after the full incoming view was checked. An HP edit cannot rewrite the MP shortcut ledger. Both owners' surviving receipt revisions, operation identities and timestamps are validated together on cold load. There is no claim of arbitrary original433 replay detection.

`CombatHpMedicineShortcut` / `CombatHpMedicineShortcutAccepted` are independent default-false, omitted-when-false authentication fields. Host `EnableCombatHpMedicineShortcut` and CLI `--mobile-hp-medicine-shortcut true` require both HP medicine and existing medicine-shortcut capabilities. Existing HP46 clients are not assumed to understand HP shortcuts. Any persistent HP shortcut owner, even cleared or exhausted, requires the new explicit capability at role admission; it is not silently hidden from an older peer. No new medicine HTTP/control-state payload is introduced: configuration remains original433/434.

## Actual use, exhaustion and scope

The client shortcut action must capture the current Hero/scope/configuration/item identity, query actual medicine state, and then submit at most one existing original88 storage1/slot7/count1. The existing HP transaction owns inventory and health; shortcut state does not heal, reduce inventory locally, bypass missing/full/dead health checks, or introduce another dose.

Original `SpellState.checkOneShortcutItemInfo` (146–185) clears a binding and saves433 when a complete current inventory lookup has no matching item. The new HP consumer follows that direction only after complete, saved, ready inventory/state proves HP unavailable; unknown/loading or pending medicine/configuration must not trigger clearing. It submits one original433 clearing31 and waits for matching434, preserving MP30 and avoiding a retry loop or an unconfirmed configuration overwrite. The Host does not secretly clear the shortcut during the medicine-consumption transaction. A temporarily persisted bound-but-exhausted HP owner is valid until the client's separate confirmed clear completes, including cold reload. New HP binding is rejected if the durable HP quantity is already zero.

HP grant/use identities and the independent shortcut receipt remain after clearing or exhaustion, preventing re-grant and preserving GUID conflict history. The already published MP shortcut retains its bounded keep-binding-on-exhaustion behavior in this batch; it is not silently altered to match the original cleanup consumer.

The executed focused real-TCP driver earned the existing story/level/skills, granted HP first, bound HP31, granted and bound MP30 without changing the HP owner, cleared/rebound HP without altering MP, obtained actual701 health loss, executed one HP shortcut refresh→88, checked independent records, rejected a real old-capability peer at cold role admission, and cold-loaded both full33 bindings. It does not run a99-dose exhaustion matrix, inject player HP/RNG/inventory, or certify graphical acceptance.

## Effect199 presentation boundary

The GS usable-row `SourceEffect=199` is currently verified metadata in `MobileHpMedicineDefinition` and source admission. The implemented HP use path publishes real inventory109/103, owner85, original89 and the NEW2904 completion. It does not emit a medicine-effect199 visual packet, resolve a199 particle asset, or drive an original HP-use visual/sound consumer. The shortcut does not change that boundary. Original item-icon recovery and a successful HP restore are not evidence that complete original medicine FX have been restored.

## New integrated validation (2026-10-17)

The formal integration included the already accepted Chase and Field changes. The 29-leaf HP shortcut batch was built and exercised serially in the isolated cloud environment. Production source required no validation repair.

- Host plus `MobileHpMedicineShortcut` build: natural exit0, zero warnings/errors.
- Real Host/client TCP: natural exit0, `FINALPASS 141`. HP source instance1 was granted before MP instance2; both own quantities ended at98, and both durable shortcut owners survived cold load. HP31 clear/rebind did not modify the complete MP owner. A real peer supporting HP medicine and the older MP shortcut, but without the new HP shortcut capability, authenticated successfully and was explicitly denied role admission without modifying the saved HP owner.
- The saved real701L2 retaliation did damage8 (HP100→92); the HP shortcut submitted real2900 then exactly one original88 slot7/count1, restored92→100 through the actual owner85 path, and left the complete MP medicine and shortcut records unchanged. HP source cooldown applied0 in the admitted nonPK/override0 branch. The final HP shortcut revision was4, slot31/type34501; MP revision2, slot30/type34511.
- Production-consumer fixture: natural exit0, `FINALPASS 47`; this is an explicitly assembled Hero/state fixture over actual TCP framing and production methods, separate from the real Host world test. It checks final1→0 inventory103/2904 then one433→matching434 cleanup, no premature clearing on unknown/loading/unsaved/unclaimed/pending state, and no timeout retry loop. It is not a99-dose real-world exhaustion run.
- Godot C# build: natural exit0, zero warnings/errors. This is compilation, not graphical or play-session acceptance.
- Production launcher function checks: natural exit0, `FINALPASS 27`; no game or SDK was launched by this script check.

The first real-TCP attempt ended naturally with exit134 at `mobile_medicine_contact_stale`: the new test saved HP31, then tried to open the MP contact using a pre-save medicine position revision. Production menu code already requests2900 before opening. The only code repair was adding that same real state refresh to the test before its MP open; no production admission check was relaxed. The first failed log remains alongside the successful second run, and the one-line test diff is retained in the validation evidence.

Successful log SHA256 pins:

- `hp-shortcut-server-build-second.log`: `0a63744a0ba38c4d59271371df7fb5e3b7c442e876b5f75d9de6eaefbb56112e`
- `hp-shortcut-server-run-second.log`: `0c5f78ef1612596cbe680371b6abcfd9534b9fc030141c238904d30f8b9994fd`
- `hp-shortcut-client-build-first.log`: `56b68dc7c4e8f9e952542e6106276d9b48db80923dbb59856faaf86f43373d8a`
- `hp-shortcut-client-run-first.log`: `e0506db6ede29a1b571e5d36f1723b9166d1e7a63fa3eae46225858df1e887e3`
- `hp-shortcut-godot-build-first.log`: `a9fb4e5b320c25868e410092dfa6c8e487a9937147d48f240f794756e13e0251`
- `hp-shortcut-launcher-first.log`: `d9a1a253bb1176b67a69d535f16de3c500edac51219eb1400213c1c983412e29`
