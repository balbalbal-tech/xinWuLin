# Finite male city tutorial264→272

This isolated candidate implements the source-rule module for
`261→262→263→264→266→268→269→270→271→272`. The existing first-three catalog and
runtime remain independently usable. The added catalog is optional through
`StarterStoryCatalog.Load(firstRoot).WithCityTour(cityRoot)`.

The inherited production sources are aligned with the frozen first-slice r2
manifest8d7218f70a5bfc0bec383eac1af378fb029b2dd6376e1ec3fff86d24840e3eea.
The host/shared patch is applied; the client owner integrated and refined the
client patch. Builds passed with zero warnings/errors. City module88, original
starter99, real production TCP995, city client-wire213 and original movement-wire42
checks passed. The TCP run used857 actual production movement ticks and16 move
requests. See `docs/server-behavior/CITY_TOUR_VALIDATION.md` and retained per-round
source/binary/results evidence. Godot/rendered acceptance belongs to the separate
client lane and is not claimed by this server handoff. Historical patch manifests
retain base/proposed hashes; do not reapply them to the already integrated files.

## Source behavior

The runtime catalog validates eight complete original files by length, SHA256
and Git blob, then verifies all extracted table cells and NPC-search spans.
The source commit is `5988037fa7f800370581c30c23d3b12a37655a9c`, city contract
SHA256 `97f3b65ebf106d53e49a74495527fed4d8b5ffc8b1cfd733a6bf6b9b4ef07085`.
No original GS or Lua is executed.

- 264: weapon seller→male clothing seller, exact bag2/96/1×1, then20EXP
- 266: clothing seller→accessory seller, exact jade0/102/45×1, then20EXP
- 268: accessory seller→drug seller, exact medicine1/0/2×20, then40EXP;
  acceptance emits source MainTask_New6B
- 269: drug seller→general store,40EXP then50copper
- 270: general store→野叟,40EXP then50copper
- 271: 野叟→city guard,40EXP then50copper
- 272: city guard→martial teacher,80EXP

All seven finish-condition cells are empty. The complete male graph deliberately
skips265/267; these female source branches are not exposed to the supported male
creation policy. Original dialogue pages and empty fields are retained. `<sex>`
uses the verified male source word“大侠”; PlayerName uses the actual owned name.
The replacement safe-name display escapes angle/square brackets to fullwidth
characters. This is a documented NEW equivalent because native GetSafeName is
unproved; the canonical character name remains unchanged.

After263, this stage adds280EXP/150copper. With no consumption, spending or
growth,272 leaves310EXP,200copper,task3359=10, the original weapon, unopened bag,
jade, and one owned20-medicine stack. It does not require equipping the jade,
opening the bag, drinking medicine, changing Body or leveling up.

## One authority and explicit migration

The normal player's existing Tasks, Inventory and Experience remain canonical;
cash remains the existing actor economy. There is no new parallel inventory,
wallet or EXP balance. Transactions clone the full snapshot, apply source effects
in source order, validate, persist and publish back into the held objects under
the existing host gate. Save failure publishes none of the staged migration,
items, EXP, cash, task bits or receipts.

The nullable `StoredAdventurePlayer.CityTour` property distinguishes a validated
legacy inventoryv1 from an explicitly adopted inventoryv2. Loading city resources
or completing261–263 does not migrate. The first successful264 acceptance:

1. Requires the full known original starter schema and completed263
2. Writes the owner/generation-bound adoption kind, source hash, original creation
   policy hash, previous revision and inventory1→2 provenance
3. Preserves every existing item/instance, position, task value, balance and level
4. Performs original264 acceptance in that same durable transaction

No missing task variables or Body facts are filled. Current3016 already contains
the source completion-bit domain; its permitted bits expand only for the admitted
male graph. Inventoryv2 allows source-backed quantities above1 only for the exact
city bag/medicine identities; equipment stays singleton. An adopted save requires
the city catalog on runtime restart. Old binaries also cannot silently treat it
as inventoryv1.

Every city completion retains a bounded receipt tied to owner/generation, task,
source hash, completion revision, requested/actual EXP, cash and issued item
identity/generation/quantity. Completion bits and receipts must agree in both
directions. A held city item must match its issuance; an absent or reduced item
is allowed after legitimate later consumption. This rejects a partial save that
keeps268's reward but rewinds its completion, and rejects a second matching item
instance without issuance. Future trade/split/merge operations need an explicit
extension of this provenance contract. No such action is introduced here.

## Explicit NEW/deferred behavior

- The GS search targets are semantically paired with verified original Unity
  actors and navigation points. This is the existing NEW GS100/Unity10025
  coordinate policy, not recovered GS spawn/template authority
- Guard24854/1484 is selected from six original same-name visual placements by
  nearest projection distance. `CityTourContacts` validates finite reachable
  anchors and performs actual map/range/navigation-segment contact checks
- Bag and medicine use are unavailable. The source“上衣包”script actually grants
  level3 lower garments by an unknown Body, so the source bag remains intact
- Jade is granted but its equip operation is not enabled. Its inert catalog
  slot4 is an explicit finite ring-slot choice; only the original weapon equipment
  endpoint remains available
- Non-equipment RequiredLevel1 is inert host metadata to retain the established
  item schema; it is not a new bag/medicine requirement
- Manual1→2→3 growth and native stat/timer behavior remain outside this module
-273,274 and regional652 are unsupported. No dummy, combat, lightness or faction
  capability is manufactured by this extension

## Shared integration patches

`host-integration.patch` adds optional `CityTourRoot` / `--city-tour-data`, requires
enabled first-slice sources, wires the combined catalog and authoritative contact
list into existing sessions, emits the distinct enable policy and the two added
view fields, and packages city resources. Existing token ownership, purpose,
revision, movement and replay gates remain intact. Cold adopted saves without
city resources fail explicitly even if no starter service was requested.

`client-integration.patch` expands only the finite source hash/task/NPC allowlists,
retains strict response-envelope validation, adds exact SHA256 verification for
the21 restored visual files, binds the selected original NPC models/positions and
the guard's visual-model3069 right-hand spear, and admits the server-declared new
interaction targets. It retains source bag/medicine/jade names and quantities,
and suppresses unsupported use/equip actions with a concise availability note.
It does not represent another actor model as the missing original.

The resource lane restored and separately statically validated21 files,
1,217,945 bytes. Its manifest and full original-visual provenance are under
`analysis-inputs/next-main-story-20261007/npc-resources/`. Guard body model4139 and
spear model3069 are Unity visual IDs only. Actual Godot import, pose/heading,
right-hand attachment, click hit-testing and original UI rendering remain to test.
The run animation retains three original conversion warnings for unmatched
left-hand curves; the NPC currently uses idle, which has no such warning.

## Validation still required

`tests/CityTour` passed88 module assertions in the coordinated build. Its fixture moves actors directly to validated contact points; this is
explicitly not evidence of production movement or network behavior. It covers
the full seven-step source-rule sequence, retained legacy mode, explicit adoption,
ordered rewards, real stack counts, two cold reloads, duplicate/replayed requests,
source corruption, missing/forged reward receipts, partial-save rewind, premature
and duplicate reward instances, invalid metadata/quantity, owner/generation/
revision/contact checks, capacity, identity exhaustion and failed durable writes.

`tests/CityTourHost` passed995 assertions through real registration, creation,
source dialogue, actual movement over every city leg, bag readback, save failures,
accepted268/finished272 cold restarts, disconnect/login, old mode and cold receipt
rewind rejection. Client-envelope projects now link CityTourNpcAssets and passed
213/42 cases. Remaining work is actual Godot rendering, input and screenshot
acceptance with the client owner, followed by the parent's final integration review.
