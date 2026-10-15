using Jianxia2.Gs.EventCenterStatistics;
using System.Reflection;
int checks = 0;
void Check(bool value) { if (!value) throw new Exception($"check {checks + 1}"); checks++; }
var statistics = new RecoveredEventCenterStatistics();
Check(statistics.Snapshot() == new EventCenterStatisticsSnapshot(0, 0, 0, 0));
statistics.Record(1); // D6DA36 count==0 passes 1, then returns 0.
Check(statistics.Total == 1 && statistics.Filtered == 1);
statistics.Record(0);
Check(statistics.Snapshot() == new EventCenterStatisticsSnapshot(2, 1, 1, 50));
statistics.Record(-1); // Native branches on nonzero, not positive only.
Check(statistics.Total == 3 && statistics.Filtered == 2);
Check(Math.Abs(statistics.Snapshot().FilteredPercent - 200.0 / 3) < 1e-12);
statistics.Reset();
Check(statistics.Total == 0 && statistics.Filtered == 0);
// QA boundary setup only: avoid 2^64 calls; production has no counter injection.
void Set(string field, ulong value) => typeof(RecoveredEventCenterStatistics)
    .GetField(field == "Total" ? "total" : "filteredCount", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(statistics, value);
Set("Total", ulong.MaxValue); Set("Filtered", ulong.MaxValue);
statistics.Record(1);
Check(statistics.Total == 0 && statistics.Filtered == 0);
Set("Total", ulong.MaxValue); Set("Filtered", 7);
statistics.Record(0);
Check(statistics.Total == 0 && statistics.Filtered == 7);
Check(statistics.Snapshot().TotalMinusFiltered == unchecked(0UL - 7));
Check(statistics.Snapshot().FilteredPercent == 7); // Native zero-total branch retains converted filtered.
statistics.Reset();
Check(statistics.Snapshot() == new EventCenterStatisticsSnapshot(0, 0, 0, 0));
statistics.Dispose();
bool Rejected(Action action) { try { action(); return false; } catch (ObjectDisposedException) { return true; } }
Check(Rejected(() => statistics.Record(1)));
Check(Rejected(() => statistics.Reset()));
Check(Rejected(() => statistics.Snapshot()));
Check(RecoveredString2Hash.Compute("1"u8) == 0xedcbaac7U);
Check(RecoveredString2Hash.Compute("43"u8) == 0x923462d1U);
Check(RecoveredString2Hash.Compute(new byte[] {255,0,65}) == 0x923456b4U);
Check(RecoveredString2Hash.Compute("A"u8) != RecoveredString2Hash.Compute("a"u8));
Console.WriteLine($"PASS {checks} event-center counter checks");
