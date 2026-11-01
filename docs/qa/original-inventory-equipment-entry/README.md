# Original item details: NEW equipment page

Four Client sources add an explicitly NEW read-entry button to the existing ItemTips template for a confirmed, unique item 1009 with quantity 1. The original 28 px label reads `NEW 装备页`. Navigation revalidates the current owner and UI generation, closes the bag and requests fresh server equipment state. It grants no capability and never automatically prepares or confirms an equipment operation. Host, Store, schema 14, damage rules and source assets are unchanged.

## Evidence and preserved failures

- Original linked Client-state tests: **80 checks**. Full Client build: **111.5 s**, successful. Tests use synthetic state, not actual UI.
- Actual Main02: **61 checks / 13.5 s**, joint gate **27 checks**. An independent copy of the complete model10021 PASS terminal 25 reached terminal 27 through two normal Resume commits only. All five subsequent Store root markers are identical; owned quantity remains 1, unequipped, HP 100.
- Real original inventory/details input opened the fresh third equipment Read without requiring an old equipment snapshot. QA held the first two original replies, delivered the third normally, then released old replies 1 and 2 FIFO. Each reached the Main observer before assertions that the confirmed snapshot and verified proof references were unchanged. Three Read requests, one Cancel and one inventory Read; no Prepare, Confirm, movement, travel or attack.
- Holds include send completion: **1265.280 ms / 797.579 ms**, **2122 B** total, two immutable frame SHA checks and zero residual frames; hard bounds remain 2 s / 64 KiB. This deliberately reorders replies relative to the third: it is not passive observation or a claim about natural TCP ordering.
- Main01 remains **FAIL, 39 checks / 11.564 s**. Its QA incorrectly treated the second inventory-background Read as the button's pending Read; the legitimate third reply had already settled the page. Its independent terminal 27 is not Main02's input. EOF fail-flush and incomplete observer remain failures, not passing late-reply coverage.

Pending-third and closed-page late replies remain **pure-state-only** coverage. Actual old controls were removed from the tree; detached callbacks were not artificially invoked. Headless node/input/layout checks are not GPU, pixel, Windows-launch or broad-map acceptance.

## Different Shared binaries

The new Client Shared DLL is `0b9b3c5b…`; the unchanged Host Shared DLL is `25dc5080…`. The original same-bytes and strict metadata comparison failures remain preserved. Independent limited comparison verified 262 Shared inputs and 87 project/build inputs, 21,320 method bodies including MaxStack/InitLocals/local-signature tokens/EH, resources and 16 initialized-field token/size/data records. Apart from the unique module MVID, metadata differences are exactly the 16 FieldRVA addresses, each shifted by -16; no other metadata or MethodDef RVA differences were found. This is bounded managed-contract evidence, **not binary identity**. Actual Main02 additionally exercised this specific Client/unchanged Host combination; earlier all-map matrices are not reassigned to it.

## Reproduction boundary

The two `tests/` files are unchanged executed witnesses. Their relative paths depend on the original QA overlay layout and matching Shared DLL; this publication is not a standalone clean-checkout test project. Safe evidence retains source, stage, binary and raw-result hashes. Raw saves, real-character Main probes, credentials and downloaded private URLs are excluded. Existing UI/font assets were restored from exact repository pins, not newly invented or submitted here. CI status is separate from these recorded local tests.
