using System.Reflection;
using System.Net;
using System.Net.Sockets;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;
using WirePacket = Jianxia2.Shared.Packet;

bool baseline = args.Contains("--expect-feedback-baseline"); int checks = 0;
void Check(bool ok, string label) { if (!ok) throw new Exception(label); ++checks; Console.WriteLine("PASS " + label); }
void Field(MobileBootstrapClient c, string name, object? value) => typeof(MobileBootstrapClient).GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(c, value);
object? Invoke(MobileBootstrapClient c, string name, params object[] values) => typeof(MobileBootstrapClient).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(c, values);
string Status(bool hp, MobileMedicineShortcutSnapshot shortcut, MobileMedicineSnapshot medicine) => (string)typeof(GameUi).GetMethod(hp ? "MobileHpMedicineShortcutStatus" : "MobileMedicineShortcutStatus", BindingFlags.NonPublic | BindingFlags.Static)!.Invoke(null, [shortcut, medicine])!;
using var c = new MobileBootstrapClient(requireGodotPresentation: true, enableRepeatedPath: true, enableOrdinaryCreature: true,
    enableEquipmentCrossMap: true, enableNativeClock: true, enableManualLevelUp: true, enableStarter261: true,
    enableCombatPractice: true, enableCombatMedicine: true, enableCombatHpMedicine: true,
    enableCombatMedicineShortcut: true, enableCombatHpMedicineShortcut: true);
using var listener = new TcpListener(IPAddress.Loopback, 0); listener.Start();
var accepting = listener.AcceptTcpClientAsync();
Check(await c.Connection.ConnectAsync("127.0.0.1", ((IPEndPoint)listener.LocalEndpoint).Port), "actual_loopback_connected");
using var peer = await accepting; peer.NoDelay = true; var stream = peer.GetStream();
async Task<WirePacket> Read() { using var timeout = new CancellationTokenSource(3000); return await FrameCodec.ReadAsync(stream, timeout.Token) ?? throw new IOException("fixture_closed"); }
void Receive<T>(ushort opcode, T value) where T : Versioned => Invoke(c, "ReceiveMedicineControl", new WirePacket(opcode, WireJson.Encode(value)));

// Admitted Hero/scope is an explicit fixture; framing, shortcut query/use and reply consumers are production.
var guid = ObjGuid.Create(42, 11);
var hero = new MobileHeroPresentation(guid, default, default, 1011, "fixture", 2, 40, 100, 0, false) { Mp = 50, MaxMp = 100 };
var raw = new long[80]; raw[3] = 40; raw[4] = 100; raw[5] = 50; raw[6] = 100;
var attributes = new MobileAttributeState(new(c.InstanceId, 1, 1, guid, hero), ObjectPropertyType.Hero, raw, new int[38]);
Field(c, "<Presentation>k__BackingField", new MobileBootstrapSnapshot(null, true, hero, new Dictionary<ObjGuid, MobileNpcPresentation>(), attributes));
Field(c, "<Phase>k__BackingField", MobileBootstrapPhase.InMap); Field(c, "_selectingCharacter", 42u);
var ownerType = typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner", BindingFlags.NonPublic)!;
Field(c, "_worldOwner", Activator.CreateInstance(ownerType, c.InstanceId, 0L, 0L, guid));
foreach (string name in new[] { "_starter261Accepted", "_combatPracticeAccepted", "_medicineAccepted", "_hpMedicineAccepted", "_medicineShortcutAccepted", "_hpMedicineShortcutAccepted" }) Field(c, name, true);
MobileMedicineInventoryItem WireItem(bool hp) => new(hp ? 2 : 1, 1, hp ? 0xc000002a : 0x8000002a, hp ? 0xc000002a : 0x8000002a, 1, hp ? 7u : 6u, 99, hp ? 34501u : 34511u);
MobileMedicineItem Item(bool hp) { var i = WireItem(hp); return new(i.SourceInstanceId, i.SourceGeneration, i.WireGuid, i.SerialNumber, i.Storage, i.Slot, i.Count, i.DisplayTypeId); }
var state = new MobileMedicineState { CharacterId = 42, Generation = 1, MovementSession = "fixture", Revision = 1, Enabled = true, Saved = true,
    Claimed = true, HpClaimed = true, CanUse = true, CanUseHp = true, Item = WireItem(false), HpItem = WireItem(true) };
Field(c, "_medicineState", MobileMedicineLoadState.Ready); Field(c, "_medicineValue", state);
Field(c, "_medicineItem", Item(false)); Field(c, "_hpMedicineItem", Item(true)); Field(c, "_medicineWireCount", 99u); Field(c, "_hpMedicineWireCount", 99u);
var slots = new uint?[33]; slots[30] = 34511; slots[31] = 34501;
Invoke(c, "TryReceiveMedicineShortcutWorld", MobileWorldCodec.EncodeClientDataSync([new ClientDataEntry(0, MobileItemShortcutCodec.Format(slots))]));
var feedback = new MobileMedicineFeedback();
var ui = new GameUi();
Check(feedback.Observe(c, hero, c.Medicine) is null, "ordinary_ready_state_has_no_spurious_notice");

async Task QueryAndUse(bool hp)
{
    Check(hp ? c.TryUseHpMedicineShortcut() : c.TryUseMedicineShortcut(), (hp ? "HP" : "MP") + "_actual_shortcut_submits_query");
    var notice = feedback.Observe(c, hero, c.Medicine);
    if (!baseline && state.UseAttemptSequence > 0) Check(notice is not null && !notice.Contains("诊断码"), "new_operation_replaces_previous_error_notice");
    var query = await Read(); Check(query.Opcode == 2900, "actual2900_query");
    state = state with { RequestId = query.Json<EmptyRequest>().RequestId, Code = "" };
    Receive(2903, state);
    notice = feedback.Observe(c, hero, c.Medicine);
    if (!baseline && state.UseAttemptSequence > 0) Check(notice?.Contains("已同步") == true, "fresh_saved_query_finishes_recovery_notice");
    Invoke(c, "TickMedicineShortcut");
    var packet = await Read(); var use = MobileWorldCodec.DecodeItemUse(new(packet.Opcode, packet.Payload));
    Check(packet.Opcode == 88 && use.Storage == 1 && use.Slot == (hp ? 7u : 6u) && use.Count == 1, "actual88_exact_single_item");
    feedback.Observe(c, hero, c.Medicine);
}

foreach (bool hp in new[] { false, true })
{
    await QueryAndUse(hp);
    string code = hp ? "mobile_hp_medicine_use_unavailable" : "mobile_medicine_use_unavailable";
    state = state with { UseAttemptSequence = state.UseAttemptSequence + 1, Code = code };
    Receive(2904, new MobileMedicineReply { RequestOpcode = 88, Accepted = false, Saved = true, Code = code, UseAttemptSequence = state.UseAttemptSequence, State = state });
    Check(!c.Medicine.UsePending && c.Medicine.State == MobileMedicineLoadState.Error && c.Medicine.Error == code &&
        c.Medicine.Item?.Count == 99 && c.Medicine.HpItem?.Count == 99, "rejected2904_keeps_real_count_and_exact_code");
    string status = Status(hp, c.MedicineShortcut, c.Medicine);
    if (baseline)
        Check(!status.Contains(code) && status.StartsWith("点击一次"), (hp ? "HP" : "MP") + "_baseline_hides_confirmed_failure");
    else
    {
        Check(status.Contains(code) && status.Contains(hp ? "续命丹" : "无常散") && !status.StartsWith("点击一次"), (hp ? "HP" : "MP") + "_actual_status_displays_readable_failure_and_code");
        Check(feedback.Observe(c, hero, c.Medicine)?.Contains(code) == true, "confirmed_failure_emits_one_notice");
        int noticesBefore = ui.Notices.Count;
        ui.Emit(c, hero, c.Medicine); ui.Emit(c, hero, c.Medicine);
        Check(ui.Notices.Count == noticesBefore + 1 && ui.Notices[^1] is { Prominent: true } notice && notice.Message.Contains(code),
            "actual_ui_hook_calls_existing_prominent_notice_once");
        Check(feedback.Observe(c, hero, c.Medicine) is null &&
            feedback.Observe(c, hero, c.Medicine with { Value = c.Medicine.Value! with { } }) is null, "repeated_and_equivalent_snapshot_do_not_spam_notice");
        Check(MobileMedicineFeedback.CanPress(c.MedicineShortcut, c.Medicine, hp), "confirmed_failure_can_explicitly_requery_existing_item");
    }
}
if (baseline) { Console.WriteLine($"BASELINE REPRODUCED {checks} checks"); return; }

await QueryAndUse(true);
Invoke(c, "TryReceiveMedicineWorld", MobileWorldCodec.EncodeInventoryCount(new(1, 7, 98, 1)));
state = state with { Revision = 2, UseAttemptSequence = 3, HpLastUseSequence = 1, HpItem = state.HpItem! with { Count = 98 }, Code = "" };
Receive(2904, new MobileMedicineReply { RequestOpcode = 88, Accepted = true, Saved = true, UseAttemptSequence = 3, State = state });
Check(c.Medicine.State == MobileMedicineLoadState.Ready && c.Medicine.Error == "" && c.Medicine.HpItem?.Count == 98 &&
    !Status(true, c.MedicineShortcut, c.Medicine).Contains("诊断码"), "actual109_then_accepted2904_clears_failure_status");
Check(feedback.Observe(c, hero, c.Medicine) is null, "normal_success_does_not_repeat_old_error");
var empty = c.Medicine with { Item = null, HpItem = null };
Check(!MobileMedicineFeedback.CanPress(c.MedicineShortcut, empty, false) && !MobileMedicineFeedback.CanPress(c.MedicineShortcut, empty, true), "empty_inventory_disables_both_existing_buttons");
Check(Status(false, c.MedicineShortcut, empty).Contains("不能使用") && Status(true, c.MedicineShortcut, empty).Contains("不能使用"), "empty_inventory_status_does_not_claim_usable");
Check(!MobileMedicineFeedback.CanPress(c.MedicineShortcut, c.Medicine with { UsePending = true }, false) &&
    !MobileMedicineFeedback.CanPress(c.MedicineShortcut, c.Medicine with { State = MobileMedicineLoadState.Loading }, true), "pending_or_loading_never_clicks_again");
var unknown = c.Medicine with { State = MobileMedicineLoadState.Error, Error = "future_server_reason" };
Check(Status(false, c.MedicineShortcut, unknown).Contains("future_server_reason") && Status(true, c.MedicineShortcut, unknown).Contains("未完成"), "unknown_code_is_diagnostic_failure_never_success");
Check(feedback.Observe(c, hero, unknown)?.Contains("future_server_reason") == true && feedback.Observe(c, hero, unknown) is null, "new_failure_is_once_per_state_change");
feedback.Reset(); Check(feedback.Observe(new object(), new object(), c.Medicine) is null, "owner_reset_carries_no_old_error_notice");
await Task.Delay(15); Check(!stream.DataAvailable, "feedback_and_empty_checks_send_no_extra_packets");
Console.WriteLine($"FINALPASS {checks} production medicine feedback checks");
