# Ordinary storage client: original visual shell, NEW controller

This opt-in NEXT candidate retains pinned original `Assets/OtherAssets/Gui/WarehouseForm.prefab` at commit `10997606fbcb870f23762487239e6a5fa9f7db72`, source SHA-256 `0ad1087dcbc0b6a3f39c14c23ee0ae6ee803297058f2bcc9c6e78f78c5a8b303`. `LegacyWarehouseForm.json` preserves all 241 nodes, source transforms and components. This is not recovery of the missing original WarehouseForm item controller or original task7003 behavior.

## Visible behavior

- Existing source NPC dialogue at `storage` includes an explicitly NEW item-storage entry. Server determines source279 entitlement, contact, selected owner and transaction admission.
- Original warehouse stays at x=-597 with its 5×7, 92-pixel grid. All 35 source cells remain visible. NEW policy allows only 24 and labels the remaining11 unavailable.
- Original main bag at x601 shows existing slots0–29. Original auxiliary bag at x79 and its original paging arrows show slots30–59 or60–63. This reuses the already accepted ordinary64-slot bag mapping; no purchasing or granting expansion is implemented.
- Canonical BagItems show every owned bag stack. Only exact singleton members of canonical Depositable enable transfer. Known source food/thread use verified original icons; unknown icon identities use the actual item name within the retained cell, without invented headgear art or use effects.
- Clicking an item sends NEW transfer2421 with opaque session, exact generation/revisions and actual instance identity, quantity1. Destination selection is wholly server-owned.
- Original currency in/out, repair, lock/password and expansion actions remain disabled. Original numeric money placeholders are cleared to `—`; password/currency popups remain closed. No original currency button is reassigned to item transfer.
- Original art gaps remain explicit in generated provenance:23 null-atlas overlay references and one missing `_fm10` expression. No substitute art is fabricated.

## Safety boundaries

Nested envelope parsing rejects missing, duplicated or unknown fields; invalid capacity, policy, session, IDs, source metadata, duplicate locations, unsupported eligible quantities, or Depositable not matching BagItems. Pending ownership includes connection, authentication, character generation and modal epoch. Contact movement pins map, Q16 coordinates and movement session rather than the revision shared with inventory mutations. A successful transfer therefore cannot close its own panel merely by advancing the authoritative revision.

Rendered/page context epochs bind each item callback to the exact snapshot and canonical item. A replaced state, page switch or held pointer crossing a refresh cannot redirect a retained callback to a new occupant. Repeated clicks cannot queue another transfer. Retry reuses the exact same immutable request. Closing, moving, leaving, authentication changes or reconnect retire local ownership; late replies cannot reopen the panel. Unsaved or stale replies cannot enable further mutation. A fresh Open rotates server session. A durable replay may accept the server's renewed session only while the original pending owner, contact and fresh revision bounds still match.

## Reproducible component checks

Build the client, then run Godot .NET headlessly:

```
dotnet build client/Jianxia2.Client.csproj --nologo --verbosity quiet
$GODOT --headless --path client res://QA/OrdinaryStorageBoundaryProbe.tscn
ORDINARY_STORAGE_LAYOUT_OUTPUT=/absolute/fresh/output $GODOT --headless --path client res://QA/OrdinaryStorageLayoutProbe.tscn
```

Boundary checks cover malformed identities and nested shapes, stale/foreign sessions, duplicate or repeated intents, independent revision advancement, movement, modal close/reopen, unsaved state and scene retirement. Layout component checks cover exact source geometry, all35 cells,11 visibly unavailable cells, first/middle/last existing bag ranges, unsupported visible stacks, paging, pending/stale disabling and inert money/password controls.

These are synthetic component/controller checks, not a fresh-account gameplay completion, GUI mouse acceptance, restart-persistence acceptance or original GS parity claim. Graphical acceptance must use the final merged hunter release inputs and must be coordinated with the shared display owner.

## Final verification after upstream rebase

- Host/client builds: passed, 0 warnings / 0 errors.
- `STORAGE_BOUNDARY_PASS checks=41`, including two real loopback retransmissions whose full payload stays byte-identical.
- `STORAGE_LAYOUT_PASS checks=37` headless and38 rendered, including stale page/state callbacks, held-pointer refresh, visible fallback names and original200×60 warehouse title.
- Existing crafting boundary16, actual rabbit-input gesture10, and all5 keyed original rabbit clips passed.
- Fresh male full journey:6,469 assertions; fresh female full journey:6,336 assertions. Each includes19 storage-specific checks,45 accepted source story mutations, an actual pointer deposit/withdrawal of earned unopened headgear and real host cold restart.
- Each final save has exactly2 storage receipts,24 empty storage slots after withdrawal, the same headgear instance returned to its ordinary bag,358EXP/900copper/level10/28potential. Save SHA is identical before and after each cold restart.
- All8 requested storage screenshots were inspected. Original three panels/title/art,11 labeled unavailable cells and unsupported medicine stack remain visible. Source and binary hashes are unchanged within and across both runs.
- Reports: `verification/ordinary-storage/client-final-acceptance.json`, `validation/storage-live-male-r1/`, and `validation/storage-live-female-r1/`. Final synthetic-layout screenshot: `verification/ordinary-storage/rendered-layout-r5/warehouse-layout-component.png`.
- No original QA password export or resume checkpoint was retained by the frozen launchers. Only their own temporary fresh fixtures were read; no prior user save was read. Session tokens are omitted from storage reports.

## Renderer corrections verified visually

NEW fallback item names now draw above the original cell art; only unavailable-cell backgrounds are dimmed. The original warehouse title's generic shrink callback had captured Godot's expanded initial minimum instead of the source200×60 rectangle. Only that callback is retired, restoring its original rectangle, position, text and font. No shared renderer, original art, or source prefab was changed.

## Installed rendered journey hook

After the final accepted novice-hunting route has completed manual10 and returned to `storage`, immediately before `var finalState = State();`:

```csharp
if (noviceHunting && OS.GetEnvironment("ORDINARY_STORAGE_LIVE") == "1") await RunOrdinaryStorageLiveSlice(Talk, Close, Inventory, Capture, Check, TownPress);
```

Use `ORDINARY_STORAGE_LIVE=1` with the enclosing journey's original source/host variables and `STARTER_TOWN_LIVE_QA_OUTPUT`. The production host must opt into ordinary storage. The helper uses the actual earned unopened281 headgear; it does not open/use the pack or grant anything. It verifies a real pointer deposit and withdrawal, saved identities/revisions, repeated-click prevention, close followed by redelivery of a captured genuine reply, fresh-session reopening and the final canonical ordinary bag. It returns with the ordinary inventory visible so the enclosing cold-host-restart test snapshots the actual post-transfer state.

Source widget names: NPC option `OrdinaryStorageNpcOpen`; warehouse `OrdinaryStorageWithdrawSlot_0` through `_34`; main bag `OrdinaryStorageDepositSlot_0` through `_29`; auxiliary bag `OrdinaryStorageSecondarySlot_0` through `_29`; original pager bindings `OrdinaryStorageBagNext` / `OrdinaryStorageBagPrevious`.
