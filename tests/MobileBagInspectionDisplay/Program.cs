using Jianxia2.Client.UI;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;

int checks = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); Console.WriteLine("PASS " + name); ++checks; }
var owner = new object(); var next = new object();
var d = new MobileBagInspectionDisplay();
var spear = new MobileEquipmentInspection(101, 1, 40, 8, new(31, 51), new(10, 10),
    new(12345, 321, 1006, 73, new(10, 30), new(0, 0)));
var bow = new MobileEquipmentInspection(101, 1, 41, 9, new(34, 63), new(10, 10),
    new(12346, 322, 1008, 71, new(13, 42), new(0, 0)));
bool NoNumbers() => !d.Text.Contains("31–51") && !d.Text.Contains("34–63") && !d.Text.Contains("12345") && !d.Text.Contains("12346");
Check(NoNumbers() && !d.Waiting, "fresh display has no invented ranges");
d.Observe(owner, 8, true, MobileCombatPracticeLoadState.Ready, spear);
Check(NoNumbers(), "an old service cache does not appear before explicit request");
d.Requested(owner, 8, true);
Check(d.Waiting && d.Text.Contains("正在读取") && NoNumbers(), "explicit queued request shows loading only");
d.Observe(owner, 8, true, MobileCombatPracticeLoadState.Loading, null);
Check(d.Waiting && NoNumbers(), "pending read never shows stale values");
d.Observe(owner, 8, true, MobileCombatPracticeLoadState.Ready, spear);
Check(!d.Waiting && d.Text.Contains("31–51") && d.Text.Contains("12345") && d.Text.Contains("不会自动刷新"), "confirmed DTO is formatted without local projection");
d.Requested(owner, 8, true);
Check(d.Waiting && NoNumbers(), "manual refresh immediately removes prior numbers");
d.Observe(owner, 8, true, MobileCombatPracticeLoadState.Error, null);
Check(!d.Waiting && NoNumbers() && d.Text.Contains("尚未取得"), "error becomes unknown rather than stale or zero");
d.Requested(owner, 8, false);
d.Observe(owner, 8, true, MobileCombatPracticeLoadState.Ready, spear);
Check(NoNumbers() && d.Text.Contains("查询未发出"), "local refusal cannot reuse the previous service cache");
d.Requested(owner, 8, true); d.Observe(owner, 8, true, MobileCombatPracticeLoadState.Ready, null);
Check(NoNumbers() && !d.Waiting, "missing optional DTO is unknown, never zero");
d.Requested(owner, 8, true); d.Observe(owner, 8, true, MobileCombatPracticeLoadState.Ready, spear);
d.Observe(owner, 8, false, MobileCombatPracticeLoadState.Ready, spear);
Check(NoNumbers(), "busy or retired owner immediately withdraws values");
d.Observe(owner, 8, true, MobileCombatPracticeLoadState.Ready, spear);
Check(NoNumbers(), "restored eligibility does not revive old values or trigger a request");
d.Requested(owner, 8, true); d.Observe(owner, 8, true, MobileCombatPracticeLoadState.Ready, spear);
d.Observe(owner, 9, true, MobileCombatPracticeLoadState.Ready, bow);
Check(NoNumbers(), "equipment revision change withdraws both old and unsolicited new values");
d.Requested(owner, 9, true); d.Observe(owner, 9, true, MobileCombatPracticeLoadState.Ready, bow);
Check(d.Text.Contains("34–63") && d.Text.Contains("竹木弓") && !d.Text.Contains("12345"), "manual requery can confirm the new bow DTO");
d.Observe(next, 9, true, MobileCombatPracticeLoadState.Ready, bow);
Check(NoNumbers(), "new character or scope owner does not inherit the prior display");
d.Requested(next, 9, true); d.Reset(); d.Observe(next, 9, true, MobileCombatPracticeLoadState.Ready, bow);
Check(NoNumbers() && !d.Waiting, "closed display ignores a late service cache");
d.Requested(next, 9, true); d.Observe(next, 9, true, MobileCombatPracticeLoadState.Ready, bow);
for (int i = 0; i < 100; ++i) d.Observe(next, 9, true, MobileCombatPracticeLoadState.Ready, bow);
Check(d.Text.Contains("34–63") && !d.Waiting, "frame observations remain presentation-only and stable");
Console.WriteLine($"FINALPASS {checks} pure production-display assertions; no network, persistence or random calls");
