using Jianxia2.Client.World;

int checks = 0;
void Check(bool pass, string name) { if (!pass) throw new Exception(name); Console.WriteLine("PASS " + name); checks++; }
var hp = new OverheadHealthState(105001, 1);
Check(!hp.HasValue && !hp.Show(true, false, true), "unknown_authority_hidden");
Check(!hp.TryApply(105001, 1, 1, 100, 0), "no_invented_maximum");
Check(!hp.TryApply(105001, 1, 1, 101, 100), "out_of_range_rejected");
Check(hp.TryApply(105001, 1, 1, 100, 100) && hp.Fraction == 1 && hp.ColorName == "green", "full_green");
Check(hp.TryApply(105001, 1, 2, 50, 100) && hp.ColorName == "green", "exact_half_green");
Check(hp.TryApply(105001, 1, 3, 49, 100) && hp.ColorName == "yellow", "below_half_yellow");
Check(hp.TryApply(105001, 1, 4, 20, 100) && hp.ColorName == "yellow", "exact_fifth_yellow");
Check(hp.TryApply(105001, 1, 5, 19, 100) && hp.ColorName == "red", "below_fifth_red");
Check(!hp.TryApply(105001, 1, 4, 100, 100) && hp.Hp == 19, "stale_poll_cannot_refill");
Check(!hp.TryApply(105001, 1, 5, 100, 100), "equal_revision_conflict_rejected");
Check(hp.TryApply(105001, 1, 5, 19, 100), "duplicate_receipt_idempotent");
Check(!hp.TryApply(105002, 1, 6, 100, 100), "other_entity_rejected");
Check(!hp.TryApply(105001, 2, 6, 100, 100), "other_generation_cannot_retarget_node");
Check(hp.TryApply(105001, 1, 6, 0, 100) && hp.Fraction == 0 && hp.Show(true, false, true), "held_death_empty_not_fake_sliver");
Check(!hp.Show(true, true, true), "presented_death_hidden");
Check(!hp.Show(true, false, false) && !hp.Show(false, false, true), "offscreen_and_parent_hidden");
// There is intentionally no local timer. Ten seconds alone cannot refill HP.
Check(hp.Hp == 0 && hp.Generation == 1, "waiting_does_not_invent_respawn");
var reborn = new OverheadHealthState(105001, 2);
Check(reborn.TryApply(105001, 2, 1, 100, 100) && reborn.Fraction == 1, "server_new_life_revision_reset");
Check(!reborn.TryApply(105001, 1, 999, 0, 100) && reborn.Hp == 100, "old_life_late_death_rejected");
Console.WriteLine("OVERHEAD_HEALTH_DATA_PASS " + checks);
