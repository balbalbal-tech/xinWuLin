using Jianxia2.Client.Business;

var state = new NewRecordedQuestJournalSelection();
int checks = 0;
void Check(uint? expected, string label)
{
    if (state.Selected != expected) throw new Exception($"{label}: expected {expected}, got {state.Selected}");
    checks++;
}
uint[] rows = [1204, 1205, 1206];
state.Present(rows); Check(1204, "First open selects first confirmed task");
state.Select(1206, rows); Check(1206, "Explicit selection");
state.Select(9999, rows); Check(1206, "Unconfirmed ID cannot be selected");
state.Present(null); Check(null, "Read pending removes displayed selection");
state.Present(null); Check(null, "Timeout or unavailable remains unconfirmed");
state.Present(rows); Check(1206, "Successful retry preserves preferred task");
state.Present(new uint[] {1205, 1206, 1204}); Check(1206, "Server row reordering preserves identity");
state.Present(new uint[] {1204, 1205}); Check(1204, "Removed task falls back to current first row");
state.Present(rows); Check(1204, "Removed preference cannot unexpectedly revive");
state.Select(1205, rows);
state.Present(Array.Empty<uint>()); Check(null, "Confirmed empty clears selection");
state.Present(rows); Check(1204, "Confirmed empty also clears preference");
state.Select(1206, rows);
state.Clear(); Check(null, "Close or owner retirement clears selection");
state.Present(rows); Check(1204, "New open cannot inherit prior owner preference");
state.Select(1205, rows);
state.Present(null);
state.Clear();
state.Present(rows); Check(1204, "Retirement during refresh clears preference");
foreach (var (category, rank, label) in new[] { ("AwaitingSubmit",0,"待提交"), ("Accepted",1,"已接取"), ("UnsupportedOrUnknown",2,"状态未知"), ("Completed",3,"已完成"), ("future",2,"状态未知") })
{
    if (NewRecordedQuestJournalPresentation.CategoryRank(category) != rank || NewRecordedQuestJournalPresentation.CategoryLabel(category) != label)
        throw new Exception($"Wrong recorded presentation: {category}");
    checks++;
}
if (NewRecordedQuestJournalPresentation.CategoryRank(null) != 2 || NewRecordedQuestJournalPresentation.CategoryLabel(null) != "状态未知") throw new Exception("Null category must remain unknown");
checks++;
Console.WriteLine($"PASS: {checks} recorded quest journal selection checks");

foreach (var (category, expected) in new (string?, string)[] { ("Accepted", "已接取"), ("AwaitingSubmit", "条件已记录，待显式提交"), ("Completed", "已完成（奖励回执已核验）"), ("UnsupportedOrUnknown", "状态未知"), ("future", "状态未知"), (null, "状态未知") })
{
    if (NewRecordedQuestJournalPresentation.RecordedPhase(category) != expected) throw new Exception("Recorded phase mismatch: " + category);
    checks++;
}
Console.WriteLine($"PASS TOTAL {checks}: recorded phase mapping and original selection regression");
