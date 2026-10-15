using Recovered.GS.Configuration;
int checks = 0;
void Check(bool value) { if (!value) throw new Exception($"check {checks+1}"); checks++; }
using var owner = new New_GTaskTabFileCache(args[0], args[1]);
string[] paths = [@"\settings\gtask\gtask_main.txt",
@"\settings\gtask\gtask_condition.txt",
@"\settings\gtask\gtask_prize.txt",
@"\settings\gtask\gtask_dialog.txt",
@"\settings\gtask\gtask_tsdl.txt",
@"\settings\task\killer\killer_surname.txt",
@"\settings\task\killer\killer_firstname.txt",
@"\settings\task\killer\killer_mode.txt",
@"\settings\task\killer\killer_pos.txt",
@"\settings\task\killer\killer_par_mode.txt",
@"\settings\task\killer\award_medicine.txt",
@"\settings\task\killer\killer_top_pos.txt",
@"\settings\task\killer\killer_top_mode.txt",
@"\settings\task\killer\killer_pay.txt",
@"\settings\task\killer\topkiller_equip.txt",
@"\settings\task\killer\pos_trigger_id.txt"];
foreach (var path in paths)
{
    Check(owner.Load(path) == 1 && owner.InspectReferenceCount(path) == 1);
    Check(owner.GetRowCount(path) > 1 && owner.GetColumnCount(path) > 0);
    Check(owner.GetData(path, 1, 1).Length > 0);
    Check(owner.Load(path) == 1 && owner.InspectReferenceCount(path) == 2);
    Check(owner.Unload(path) == 1 && owner.InspectReferenceCount(path) == 1);
}
foreach (var path in paths) Check(owner.Unload(path) == 1 && owner.Unload(path) == 0);
using var old = new New_GTaskTabFileCache(args[0]);
Check(old.Load(@"\settings\gtask\gtask_main.txt") == 1);
Check(old.Load(@"\settings\task\killer\killer_surname.txt") == 0);
Console.WriteLine($"PASS {checks} actual 16-table shared-cache checks");
