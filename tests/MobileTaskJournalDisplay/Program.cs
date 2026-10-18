using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.UI;
using Jianxia2.Shared;

if (args.Length != 3) throw new ArgumentException("root, exact LegacyQuestListForm.json, exact MainWindow.json required");
string root = Path.GetFullPath(args[0]); int checks = 0;
void Check(bool condition, string name) { if (!condition) throw new Exception(name); Console.WriteLine($"PASS {++checks}: {name}"); }
var task = new StarterStoryTaskState(261, "服务器任务名称", "yesou", "yesou", false, false, false,
    true, false, "", "", [], []);
var state = new StarterStoryState(7, 1, 22, 1, 0, 0, 10, 0, 100, 0, 0, [task], [], 0, "fixture", "fixture");
var reply = new StarterStoryReply { Enabled = true, Accepted = true, RequestOpcode = StarterStoryOp.StateRequest, State = state };
var snapshot = new MobileStarter261Snapshot(MobileStarter261LoadState.Ready, reply, null, "");
MobileTaskJournalDisplay View(MobileStarter261Snapshot? s = null, uint character = 7, uint map = 25,
    bool current = true, bool available = true, bool rejected = false) =>
    MobileTaskJournalDisplay.Project(s ?? snapshot, character, map, current, available, rejected);
MobileStarter261Snapshot SnapshotWithTask(StarterStoryTaskState value) => snapshot with { Reply = reply with { State = state with { Tasks = [value] } } };
var unknown = new MobileStarter261Snapshot(MobileStarter261LoadState.Unknown, null, null, "");
Check(View().Known && View().Name == task.Name && View().Status == "未接取", "received name and actual not-accepted boolean");
Check(View(SnapshotWithTask(task with { Accepted = true })).Status == "已接取，尚未完成", "accepted is not completed");
Check(View(SnapshotWithTask(task with { Accepted = true, Completed = true })).Status == "已完成", "real completed boolean");
Check(View(SnapshotWithTask(task with { ObjectiveMet = true })).Detail.Contains("已知目标条件：已满足"), "objective true without fabricated count");
Check(View().Detail.Contains("已知目标条件：未满足") && !View().Detail.Contains("0/"), "objective false is boolean only");
Check(View().Detail.Contains("修订 22") && View().Detail.Contains("角色 7"), "server identity and revision displayed");
Check(View().CanRefresh, "eligible manual read available");
Check(!View(unknown).Known && View(unknown).CanRefresh, "unknown is not unaccepted; eligible explicit refresh");
Check(!View(map: 8).Known && !View(map: 8).CanRefresh, "map8 no old task projection");
Check(!View(current: false).Known && !View(current: false).CanRefresh, "retired scope clears data and refresh");
Check(!View(available: false).Known && !View(available: false).CanRefresh, "unnegotiated or missing NPC scope is unknown");
Check(!View(snapshot with { State = MobileStarter261LoadState.Loading }).Known &&
    !View(snapshot with { State = MobileStarter261LoadState.Loading }).CanRefresh, "loading hides old reply and prevents duplicate read");
Check(!View(snapshot with { PendingOpcode = StarterStoryOp.Accept }).Known &&
    !View(snapshot with { PendingOpcode = StarterStoryOp.Accept }).CanRefresh, "existing action pending is not overwritten");
Check(!View(snapshot with { State = MobileStarter261LoadState.Error, Error = "/private/internal" }).Known &&
    !View(snapshot with { State = MobileStarter261LoadState.Error, Error = "/private/internal" }).Detail.Contains("/private"), "error unknown; no internal error text");
Check(!View(rejected: true).Known && View(rejected: true).CanRefresh, "failed dispatch does not reuse old result");
Check(!View(character: 8).Known && !View(character: 0).Known, "foreign or absent character rejects view");
Check(!View(snapshot with { Reply = reply with { Enabled = false } }).Known &&
    !View(snapshot with { Reply = reply with { Accepted = false } }).Known, "disabled and unconfirmed replies unknown");
Check(!View(snapshot with { Reply = reply with { State = state with { Generation = 0, Revision = 0 } } }).Known,
    "invalid identity generation and revision unknown");
Check(!View(SnapshotWithTask(task with { TaskId = 262 })).Known && !View(SnapshotWithTask(task with { Name = "" })).Known,
    "only real named261 entry");
Check(!View(snapshot with { Reply = reply with { State = state with { Tasks = [task, task] } } }).Known,
    "no unsupported multi-task expansion");
string business = File.ReadAllText(Path.Combine(root, "client/Business/BusinessMain.MobileTaskJournal.cs"));
Check(business.Contains("TryRequestStarter261State()") && !new[] { "TryAcceptStarter261", "TryFinishStarter261", "TryOpenStarter261", "TryCloseStarter261", "RequestRepeatedPath" }.Any(business.Contains),
    "journal only invokes existing read service");
Check(business.Contains("ReferenceEquals(owner.Presentation.Map, _mobileTaskJournalMap)") &&
    business.Contains("ReferenceEquals(owner.OrdinaryScope, _mobileTaskJournalScope)") &&
    business.Contains("_ui.TextFocused || _ui.ModalOpen") && business.Contains("Key.F6"), "scope, modal and keyboard binding retained");
string ui = File.ReadAllText(Path.Combine(root, "client/UI/GameUi.MobileTaskJournal.cs"));
Check(ui.Contains("OpenRetainedPanel(\"LegacyQuestListForm\"") && ui.Contains("button.Disabled = true") &&
    ui.Contains("\"$rewardTable\"") && !ui.Contains("StarterJournalNavigateRequested"), "retained list disables mutation and navigation");
string hud = File.ReadAllText(Path.Combine(root, "client/UI/GameUi.MobileBootstrap.cs"));
Check(hud.Contains("Bind(\"$QuestListBtn\"") && hud.Contains("MobileTaskJournalToggleRequested?.Invoke()") &&
    hud.Contains("name is \"$bagBtn\" or \"$QuestListBtn\""), "original task icon uses common toggle and full artwork");
using var questJson = JsonDocument.Parse(File.ReadAllBytes(args[1]));
Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(args[1]))).ToLowerInvariant() ==
    "d6e8a67fceec878767239e52c746f8f6aee26057e87be00f14d2fc5db5242fa0" &&
    new[] { "$Grid?", "$questName", "$questStatus", "$questDesc", "$giveUpBtn", "$closeBtn" }.All(name =>
        questJson.RootElement.GetProperty("nodes").EnumerateArray().Any(n => n.GetProperty("name").GetString() == name)),
    "exact original quest JSON and real binding nodes");
using var hudJson = JsonDocument.Parse(File.ReadAllBytes(args[2]));
Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(args[2]))).ToLowerInvariant() ==
    "67cbeab7c693046de47eb08d4f896038bc4723b7e340a430aae8d6959bfff8a8" &&
    hudJson.RootElement.GetProperty("nodes").EnumerateArray().Any(n => n.GetProperty("name").GetString() == "$QuestListBtn" &&
        n.GetProperty("components").EnumerateArray().Any(c => c.TryGetProperty("kind", out var kind) && kind.GetString() == "button")),
    "actual MainWindow task button exists; not LegacyMainWindow substitution");
Console.WriteLine($"MobileTaskJournalDisplay checks={checks}; pure production formatter/source bindings only; no TCP or rendered UI.");
