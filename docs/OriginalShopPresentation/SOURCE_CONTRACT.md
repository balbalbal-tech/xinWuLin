# Original shop presentation source contract

## Scope

This additive component is a functioning, read-only presentation adapter. It is not a working original merchant or a NEW transaction policy. Nothing calls it from a production NPC, dialogue option, OpenForm handler, network client, inventory owner, cash owner, or persistence path. `OriginalShopPresentation.CanTransact` is unconditionally false. There is no purchase event, command, merchant GUID, account, socket, transaction request or save operation in the component.

The authoritative audit chain is:

1. `analysis-inputs/ordinary-shop-source-20261008`: 42 pinned original inputs; exact retained layouts; source FormUtils binding replay; atlas/font identities.
2. `analysis-inputs/shop-client-join-20261008`: 24 verified jian2Code blobs at `28a9d045635b830e32b03ef55364de13c1c4f6d8`; all 1520 client shop row/item joins.
3. `analysis-inputs/shop-stock-reconciliation-20261008`: historical conditional GS stock alternatives. Its zero-shared-tuple comparison of equal-valued Sale/uiType groups was hypothesis-dependent, not a production mapping or a current conclusion about the now verified Sale30 stock.
4. `sale-native-proof/README.md`: same-binary static Sale registration/index/default evidence and 24 exact Sale30 source rows. No transaction capability is granted by these facts.

The older ordinary-shop README's missing-buysell statement is historical. Later exact buysell/goods recovery closed the raw-input gap. The new pinned static proof closes Sale30 native indexing and the integer getter's blank quantity default1 for this original binary. Currency charging, full item construction and server OpenForm mapping remain unproved and blocked.

## Reused source layout and binding

`SourcePrefabView` performs existing source rendering and subtree cloning; `SourceFonts` supplies exact retained original fonts and the established pinned SimHei fallback. Neither is changed or forked in the additive package. `SourceFormScope` is a narrow Godot binding adapter for the exact original FormUtils collector, not a new reflection-driven form framework. It collects `$` descendants, stops descent at `?`, applies the original `@` alias/member-name rules, and fails on duplicate or missing members.

The store root's three fields are exactly:

- `m_MainBagForm`: GameObject `1563745647884904`
- `m_SubBagForm`: GameObject `1968764083412985`
- `m_NpcSotreBagForm`: GameObject `1422012382876098`

The merchant grid is GameObject `1533662763483070`, arrangement 1, 7 rows per column, 5 columns, 92×92 spacing, 35 cells per page. Main/Sub bags are each arrangement 0, 5 columns, 6 rows, 92×92. Buyback is 5 columns × 4 rows. The adapter derives positions from these serialized fields rather than borrowing MainBag ordering for merchant stock. All original graph nodes remain retained. Main/SubBag cells have no item ownership source and remain inert; no authoritative inventory is copied or created.

The BuyCost quantity subform is GameObject `1884222269845236`. Its `m_addBtn`, `m_subBtn` and `m_countLbl` belong to that sub-scope. Binding these via a global first-match lookup could pick the wrong member; the new adapter never does so.

## Client presentation facts

The pinned `joined-shop-items.json` has SHA-256 `fa60d3a52b14739b1e3bcdb0b5155fe87c86802379e7629c09680e74a3bc8624`. The model verifies the complete input bytes before accepting any audited-client row. It retains all nine shop fields, the exact itemTypeID join and itemStack. This retained join does not contain localized names, icon keys or itemWeight. The reader therefore exposes the actual numeric client item identifier as the label, leaves icons/weight unknown, and does not borrow the original template's sample sword.

Filtering by a client uiType is a client-table review operation, never a Sale-number translation. No merchant identifier is accepted by the API. Rows preserve the supplied enumeration sequence; the original NpcStoreSellForm does not sort by `row.order`. This does not claim Unity Dictionary enumeration matches a production display order.

The original ordinary quantity path passes min=0, max=999, basePrice=0 and singlePrice=goodsPrice; initial count is 1. Its display is goodsPrice times selected count. The separate direct-buy path uses itemCount. These remain distinct. All 1520 costOptional=11 values are preserved without assigning them a currency enum. The 10000/100/1 split is only the original money-label presentation.

No original buyback display fee or price is applied without an actual item record. The source BuyBack BuyData basePrice=100000 literal remains source evidence, not a fabricated fee or transaction charge in this component.

## Explicit migration differences and boundaries

- Quantity input rejects non-ASCII integers, whitespace, signs, decimals, empty input, and values outside 0–999. It does not silently replace bad input with 1 or clamp a forged value. While input is invalid, the old cost is removed.
- Arithmetic fails closed on uint overflow instead of reproducing a wrapped, misleading amount. A known source zero price is distinct from a missing price.
- A new open, invalid open, close, or page/selection retirement invalidates the corresponding old callback token. Modal quantity selection blocks page and stock selection. Form-session guards prevent retired controls from closing a later store.
- Transaction confirmation is disabled. The original buy/sell/repair/identify controls remain visibly inert. Buyback is a clearly labeled layout-only review with no service records or item actions.
- Unknown source atlas references remain absent. No fake art, selection rectangle or substitute item icon is inserted. Synthetic QA rows may use exact existing original item atlas icons solely to exercise rendering; their labels and top-of-screen banner explicitly say SYNTHETIC UI.
- Bag money fields show unknown rather than zero. The existing MainBag/inventory controller is still the only future owner of actual inventory and cash presentation. This slice neither duplicates it nor fabricates a snapshot.

- Godot initially expanded prefilled source labels beyond their serialized rectangles. The component fits BuyCost/Buyback labels into the actual source boxes and handles deferred minimum-size changes. Source fonts, frame art, parent transforms and collider rectangles remain unchanged. Page count is centered inside its authored box, and the buyback notice explicitly states that records are unbound.
- Original page arrows have a 90-degree transform. The probe now uses the full canvas transform instead of GetGlobalRect().GetCenter(). This is a test-coordinate correction, not a changed original collider.

## Exact blocked production wiring

Before a production NPC can open an actionable shop, a separate reviewed adapter must establish all of:

1. Original Sale/native stock identity and buysell row conventions: static source evidence is now established for the pinned binary and Sale30. A production fixed-origin capability must still bind this exact source contract and actual current target.
2. Goods-row resolution and blank/default quantity semantics: the pinned loader/getter chain is now established and all24 Sale30 rows are retained. This does not establish runtime item creation, item aliases, final price or currency.
3. Authoritative item creation, server currency identity/priority, funds/space checks, charge calculation, rollback, durable receipt ordering and repeat protection.
4. A proved original OpenForm("NpcStoreForm", uiType, npcGuid) bridge, or a separately declared and tested NEW policy. Equal numeric Sale/uiType IDs are specifically prohibited as proof.
5. Resolution of missing or duplicate itemCatalog-to-client prototypes in the intended stock scope.
6. Integration with the existing actor/session generation, inventory/cash authorities and lifecycle controller, not another store-owned ledger.

There is deliberately no configurable allow-transactions flag that can skip these steps. Production merchant access and all transactions remain absent even when the UI and its fixtures pass.
