using Jianxia2.Client.Business;
int checks = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); checks++; }
int[] catalog = [1038, 11027, 11036, 11037, 11040, 11041, 11038, 11069, 11070, 11072, 11073, 11075, 11046];
var bar = new MobileRootSkillHotbar();
Check(bar.Snapshot().Length == 6 && bar.Snapshot().All(id => id == 0), "empty six slots");
Check(!bar.SelectSlot(-1) && !bar.SelectSlot(6), "invalid slot rejected");
Check(!bar.Bind(35, true, catalog) && !bar.Bind(1038, false, catalog), "old six-skill id and unknown catalog rejected");
for (int i = 0; i < 6; i++) { Check(bar.SelectSlot(i) && bar.Bind(catalog[i], true, catalog), "bind " + i); }
Check(bar.Snapshot().SequenceEqual(catalog.Take(6)), "independent slots");
int captured = bar[0]; var snapshot = bar.Snapshot();
Check(bar.SelectSlot(0) && bar.Bind(catalog[12], true, catalog), "thirteenth admitted skill");
Check(captured == catalog[0] && snapshot[0] == catalog[0], "captured cast id immutable across rebind");
Check(bar[1] == catalog[1], "rebind does not mutate adjacent slot");
snapshot[1] = 999; Check(bar[1] == catalog[1], "snapshot isolated");
bar.Reconcile(false, []); Check(bar[0] == catalog[12], "unknown read preserves binding but grants nothing");
bar.Reconcile(true, [catalog[12]]); Check(bar[0] == catalog[12] && bar[1] == 0, "confirmed revocation retires removed ids");
Check(bar.SelectSlot(5) && bar.Bind(catalog[12], true, catalog) && bar[0] == bar[5], "duplicate binding explicit");
Check(!bar.Contains(0) && !bar.Contains(35) && bar.Contains(catalog[12]), "bound identity only");
Check(bar[-1] == 0 && bar[6] == 0, "out of bounds fails closed");
bar.Reset(); Check(bar.EditingSlot == 0 && bar.Snapshot().All(id => id == 0), "scope reset");
Console.WriteLine($"PASS {checks} hotbar checks");
