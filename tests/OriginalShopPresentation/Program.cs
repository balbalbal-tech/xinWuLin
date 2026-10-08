using Jianxia2.Client.Business;
using Jianxia2.Client.QA;
using System.Text.Json;

int checks = 0;
void Check(bool value, string name) { if (!value) throw new InvalidOperationException(name); checks++; }
var model = new OriginalShopPresentation();
Check(!model.IsOpen && !model.CanTransact && model.Rows.Count == 0, "initial_closed");
Check(!model.Open(null, 30) && model.Origin == ShopPresentationOrigin.Unknown, "unknown_source_fail_closed");
Check(!model.Select(1, model.Epoch) && !model.SetQuantity("1", model.SelectionEpoch), "closed_input_rejected");
Check(model.Open(OriginalShopUiFixture.Create(), OriginalShopUiFixture.UiType), "synthetic_open");
Check(model.Origin == ShopPresentationOrigin.SyntheticUiFixture && model.Evidence.StartsWith("SYNTHETIC UI"), "fixture_never_source_proof");
Check(model.Rows.Count == 36 && model.PageCount == 2 && model.VisibleRows.Count == 35 && model.Page == 0, "35_row_pagination");
Check(model.Rows[0].Id == 1 && model.Rows[0].Order > model.Rows[1].Order, "preserves_input_order_not_order_field");
long firstPage = model.Epoch;
Check(!model.Select(36, firstPage), "off_page_selection_rejected");
Check(model.ChangePage(1, firstPage) && model.VisibleRows.Single().Id == 36, "partial_last_page");
Check(!model.Select(1, firstPage) && !model.ChangePage(-1, firstPage), "old_page_callbacks_rejected");
Check(!model.ChangePage(1, model.Epoch), "no_page_past_end");
Check(model.ChangePage(-1, model.Epoch), "previous_page");
Check(model.Select(1, model.Epoch), "select_first");
Check(model.Quantity == 1 && model.SourceDirectModeCount == 10 && model.DisplayCost?.Total == 12345, "quantity_not_multiplied_by_direct_count");
Check(model.DisplayCost is { Gold: 1, Silver: 23, Copper: 45, Weight: 2 }, "source_10000_100_1_presentation");
Check(!model.ChangePage(1, model.Epoch) && !model.Select(2, model.Epoch), "modal_blocks_background");
long firstSelection = model.SelectionEpoch;
Check(model.SetQuantity("3", firstSelection) && model.DisplayCost?.Total == 37035 && model.DisplayCost?.Weight == 6, "selected_count_cost");
foreach (string bad in new[] { "", "-1", "+1", "1.5", "1e2", " 1", "1 ", "一", "１２", "1000", "4294967295" })
{
    Check(!model.SetQuantity(bad, firstSelection) && model.Quantity is null && model.DisplayCost is null, "invalid_quantity:" + bad);
    Check(!model.AdjustQuantity(1, firstSelection), "invalid_does_not_default_or_clamp:" + bad);
}
Check(model.SetQuantity("0", firstSelection) && model.DisplayCost?.Total == 0, "explicit_zero_display");
Check(model.AdjustQuantity(-1, firstSelection) && model.Quantity == 0, "quantity_lower_bound");
Check(model.SetQuantity("999", firstSelection) && model.Quantity == 999, "quantity_upper_bound");
Check(model.AdjustQuantity(1, firstSelection) && model.Quantity == 999, "upper_step_bound");
Check(model.CancelSelection(firstSelection) && model.Selected is null && model.Quantity is null, "cancel_clears");
Check(!model.CancelSelection(firstSelection) && !model.SetQuantity("4", firstSelection), "cancel_idempotent_and_late_edit_rejected");
Check(model.Select(2, model.Epoch), "new_selection");
Check(!model.SetQuantity("4", firstSelection) && model.Quantity == 1, "old_selection_cannot_change_new");
var previousEpoch = model.Epoch;
Check(!model.Open(null, 30) && !model.IsOpen && model.Rows.Count == 0 && model.Selected is null && model.DisplayCost is null, "bad_open_retires_previous_session");
Check(!model.Select(2, previousEpoch), "old_session_callback_rejected");
Check(model.Open(OriginalShopUiFixture.Create(0), OriginalShopUiFixture.UiType) && model.PageCount == 0 && !model.ChangePage(1, model.Epoch), "empty_catalog_no_fake_page");
var row = OriginalShopUiFixture.Create(1).Rows.Single();
ShopPresentationCatalog Fixture(params ShopDisplayRow[] rows) => ShopPresentationCatalog.SyntheticUiFixture("SYNTHETIC UI boundaries", rows);
Check(!model.Open(Fixture(row, row), row.UiType) && !model.IsOpen, "duplicate_row_rejected");
foreach (var bad in new[] { row with { Id = 0 }, row with { ItemTypeId = 0 }, row with { ItemCount = 0 }, row with { ItemStack = 0 }, row with { Name = "" } })
    Check(!model.Open(Fixture(bad), row.UiType), "malformed_row_rejected");
Check(model.Open(Fixture(row with { GoodsPrice = null, ItemWeight = null }), row.UiType) && model.Select(row.Id, model.Epoch) && model.DisplayCost is null, "unknown_price_has_no_default");
Check(model.Open(Fixture(row with { GoodsPrice = 0 }), row.UiType) && model.Select(row.Id, model.Epoch) && model.DisplayCost?.Total == 0, "known_zero_price_is_distinct");
Check(model.Open(Fixture(row with { GoodsPrice = uint.MaxValue }), row.UiType) && model.Select(row.Id, model.Epoch), "maximum_price_explicit");
Check(model.DisplayCost?.Total == uint.MaxValue && model.SetQuantity("2", model.SelectionEpoch) && model.DisplayCost is null, "cost_overflow_fail_closed");
Check(model.Open(Fixture(row with { ItemWeight = uint.MaxValue }), row.UiType) && model.Select(row.Id, model.Epoch) && model.SetQuantity("2", model.SelectionEpoch) && model.DisplayCost is null, "weight_overflow_fail_closed");
bool labelRejected = false;
try { ShopPresentationCatalog.SyntheticUiFixture("original shop", [row]); } catch (ArgumentException) { labelRejected = true; }
Check(labelRejected, "fixture_origin_cannot_be_mislabeled");
var mutable = new[] { row }; var copied = ShopPresentationCatalog.SyntheticUiFixture("SYNTHETIC UI copy", mutable);
mutable[0] = row with { GoodsPrice = 999 };
Check(copied.Rows[0].GoodsPrice == row.GoodsPrice, "catalog_defensive_copy");
Check(!model.CanTransact, "transactions_always_unavailable");
Check(typeof(OriginalShopPresentation).GetEvents().Select(e => e.Name).SequenceEqual(new[] { "Changed" }), "no_transaction_event");

if (args.Length != 1) throw new ArgumentException("Pass the exact retained joined-shop-items.json path");
byte[] source = File.ReadAllBytes(args[0]);
var catalog = ShopPresentationCatalog.LoadPinnedClientJoin(source);
Check(catalog.Rows.Count == 1520 && catalog.Origin == ShopPresentationOrigin.PinnedClientTable, "pinned_client_1520");
foreach ((uint group, int count) in new (uint, int)[] { (30, 32), (34, 44), (35, 16), (39, 16) })
{
    Check(model.Open(catalog, group) && model.Rows.Count == count && !model.CanTransact, "client_filter_not_Sale:" + group);
    Check(model.Rows.All(r => r.UiType == group && r.CostOptional == 11 && r.ItemWeight is null && r.IconKey is null), "unknown_fields_not_invented:" + group);
}
byte[] changed = (byte[])source.Clone(); changed[changed.Length - 1] ^= 1;
bool hashRejected = false;
try { ShopPresentationCatalog.LoadPinnedClientJoin(changed); } catch (InvalidDataException) { hashRejected = true; }
Check(hashRejected, "changed_source_rejected");
model.Close(); var closeEpoch = model.Epoch; model.Close();
Check(!model.IsOpen && model.Rows.Count == 0 && model.Epoch > closeEpoch && !model.CanTransact, "repeated_close_clears_session");
Console.WriteLine(JsonSerializer.Serialize(new { passed = true, checks, scope = "presentation model only; zero admitted merchants, offers or transactions" }));
