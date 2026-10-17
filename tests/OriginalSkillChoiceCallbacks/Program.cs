using Jianxia2.Client.Business;
using Jianxia2.Client.UI;

int checks = 0;
void Check(bool value, string label)
{ if (!value) throw new InvalidOperationException("FAIL " + label); Console.WriteLine("PASS " + label); checks++; }

if (args.SequenceEqual(new[] { "--expect-stale-baseline" }))
{
    var ui = new GameUi(); ui.Study(104); ui.Press("CombatTestSkillLevel2");
    var oldBind = ui.Saved("CombatTestBindSlot1"); ui.Study(106); oldBind();
    Check(ui.Detail == "C-unlearned" && ui.Book.Bindings[0] == new CombatTestSkillBinding(24, 2),
        "baseline_reproduces_old_A_binding_while_C_detail_selected");
    Console.WriteLine("BASELINE REPRODUCED " + checks); return;
}
if (args.Length != 0) throw new ArgumentException("unknown_test_arguments");

foreach (var (other, label) in new[] { (106, "unlearned"), (105, "passive") })
{
    var ui = new GameUi();
    ui.Study(104);
    Check(ui.Choice.Visible && ui.Detail == "A-active", label + "_A_opens_real_choice_callback");
    ui.Press("CombatTestSkillLevel2");
    Check(ui.Equip.Visible && ui.Book.SelectedSkillId == 24 && ui.Book.SelectedLevel == 2, label + "_A_selects_level2");
    var staleLevel = ui.Saved("CombatTestSkillLevel1");
    var staleBind = ui.Saved("CombatTestBindSlot1");
    long epoch = ui.ChoiceEpoch;
    ui.Study(other);
    Check(!ui.Choice.Visible && ui.ChoiceEpoch > epoch, label + "_detail_retires_old_choice");
    Check(ui.Detail == (other == 105 ? "B-passive" : "C-unlearned"), label + "_new_detail_visible");
    staleLevel(); staleBind();
    Check(ui.Book.Bindings.All(b => b is null) && ui.Book.SelectedLevel == 2, label + "_stale_callbacks_cannot_bind");
    // Even accidental later visibility cannot revive an old callback token.
    ui.Choice.Visible = true; ui.Equip.Visible = true;
    staleLevel(); staleBind();
    Check(ui.Book.Bindings.All(b => b is null) && ui.Book.SelectedLevel == 2, label + "_epoch_fence_independent_of_visibility");
    ui.Choice.Visible = false;
    ui.Study(104); ui.Press("CombatTestSkillLevel2"); ui.Press("CombatTestBindSlot1");
    Check(ui.Book.Bindings[0] == new CombatTestSkillBinding(24, 2) && !ui.Choice.Visible, label + "_fresh_A_level2_binding_preserved");
}
{
    var ui = new GameUi(); ui.Study(104); ui.Press("CombatTestSkillLevel2");
    var staleLevel = ui.Saved("CombatTestSkillLevel1"); var staleBind = ui.Saved("CombatTestBindSlot2");
    ui.Study(107); ui.Press("CombatTestSkillLevel1"); staleLevel(); staleBind();
    Check(ui.Book.SelectedSkillId == 26 && ui.Book.Bindings.All(b => b is null), "active_to_active_old_A_cannot_override_D");
    ui.Press("CombatTestBindSlot2");
    Check(ui.Book.Bindings[1] == new CombatTestSkillBinding(26, 1), "active_to_active_current_D_binds");
}
{
    var ui = new GameUi(); ui.Study(104); ui.Press("CombatTestSkillLevel2");
    long epoch = ui.ChoiceEpoch; var staleRow = ui.SavedStudy(106); ui.HideStudy(106); staleRow();
    Check(ui.ChoiceEpoch == epoch && ui.Choice.Visible && ui.Detail == "A-active", "hidden_detail_callback_cannot_retire_current_choice");
    ui.CombatTestSkillsAvailable = false; ui.SavedStudy(105)();
    Check(ui.ChoiceEpoch == epoch && ui.Choice.Visible, "suspended_detail_callback_cannot_mutate_choice");
    ui.CombatTestSkillsAvailable = true; ui.PanelCurrent = false; ui.SavedStudy(105)();
    Check(ui.ChoiceEpoch == epoch && ui.Choice.Visible, "retired_panel_callback_cannot_mutate_choice");
}
Console.WriteLine("FINAL PASS " + checks);
