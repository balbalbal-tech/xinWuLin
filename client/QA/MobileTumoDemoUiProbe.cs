using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using System.Reflection;
namespace Jianxia2.Client.QA;

// Synthetic already-validated display input, actual original K/HUD nodes.
// This probe does not create a server weapon, learn a skill or send any RPC.
public partial class MobileTumoDemoUiProbe : Node
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private int _checks, _requests, _reads;
    private static T Field<T>(object obj, string name) => (T)obj.GetType().GetField(name, Private)!.GetValue(obj)!;
    private static void Set(object obj, string name, object value) => obj.GetType().GetField(name, Private)!.SetValue(obj, value);
    private static IEnumerable<Node> Walk(Node root) => new[] { root }.Concat(root.GetChildren().SelectMany(Walk));
    private void Check(bool value, string name)
    { if (!value) throw new InvalidDataException(name); ++_checks; GD.Print("TUMO_UI_PASS " + name); }
    private async Task Frames(int count = 3)
    { for (int i = 0; i < count; ++i) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    public override async void _Ready()
    {
        try
        {
            var known = new MobileTumoDemoView(true, 1, 6, true, true, true, true, "无赖", false, true, "");
            Check(known.Ready && known.CostText.Contains("1") && known.MpText.Contains("6"), "known_server_values");
            Check(!(known with { SourceKnown = false }).Ready && !(known with { ManaCost = null }).Ready && !(known with { CurrentMp = null }).Ready, "unknown_not_zero");
            Check(!(known with { WeaponEligible = false }).Ready && !(known with { WeaponKnown = false }).Ready, "appearance_type_never_qualifies");
            Check(!(known with { TargetSelected = false }).Ready && !(known with { TargetKnown = false }).Ready, "empty_self_unknown_target_cannot_submit");
            Check(!(known with { Pending = true }).Ready && !(known with { CanSubmit = false }).Ready && !(known with { CurrentMp = 0 }).Ready, "pending_server_gate_and_actual_mp");
            Check((known with { ManaCost = 2 }).CostText.Contains("2") && !(known with { ManaCost = -1 }).Ready, "display_reads_cost_not_constant");
            Check(MobileTumoDemoView.SourceSkillId == 2359 && MobileTumoDemoView.DisplaySkillId == 1038 && MobileTumoDemoView.Icon == "UI_Skill:tu_mo_dao_fa", "exact_source_and_mobile_ids");
            Check(!MobileTumoDemoView.ServerReason("/internal/private/path", null, null).Contains("/internal"), "unknown_reason_no_internal_detail");
            Check(DisplayServer.GetName() == "headless", "actual_nodes_only");
            GetWindow().Size = new Vector2I(960, 600); GetWindow().ContentScaleSize = Vector2I.Zero;
            var ui = new GameUi { WantedEnvelopeProbeOnly = true }; AddChild(ui); ui.SetProcess(false);
            typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly", Private)!.SetValue(ui, false);
            typeof(GameUi).GetProperty(nameof(GameUi.Page))!.SetValue(ui, "adventure"); ui.Theme = Ui.MakeTheme(); Ui.Fill(ui);
            var page = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
            var modal = new Control { Visible = false, MouseFilter = Control.MouseFilterEnum.Stop };
            ui.AddChild(page); Ui.Fill(page); ui.AddChild(modal); Ui.Fill(modal); Set(ui, "_page", page); Set(ui, "_modal", modal);
            object owner = new(); ui.MobileTumoDemoRequested += () => ++_requests; ui.MobileTumoDemoRefreshRequested += () => ++_reads;
            ui.ObserveMobileTumoDemo(owner, known); await Frames();
            var slot = Field<Control>(ui, "_mobileTumoSlot");
            var icon = SourcePrefabView.ChildComponent<SourcePrefabImage>(slot, "$Icon");
            Check(icon?.Texture is AtlasTexture { Region.Size.X: 48, Region.Size.Y: 48, Atlas: { } atlas } && atlas.GetWidth() > 0, "original_30039_atlas_48");
            var shortcut = Walk(slot).OfType<Button>().First(b => !b.Disabled);
            var hit = shortcut.GetGlobalTransformWithCanvas() * (shortcut.Size / 2);
            Check(GetViewport().GetVisibleRect().HasPoint(hit), "original_shortcut_in_viewport");
            foreach (bool down in new[] { true, false })
            {
                GetViewport().PushInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = down, Position = hit, GlobalPosition = hit, ButtonMask = down ? MouseButtonMask.Left : 0 }, true);
                await Frames(1);
            }
            Check(_requests == 1, "one_original_pointer_click_one_request_event");
            Check(ui.ToggleMobileTumoDemo() && _reads == 1, "K_open_one_explicit_read"); await Frames();
            var panel = Field<SourcePrefabView>(ui, "_mobileTumoPanel");
            Check(panel.SourceNodeCount == 3903 && Walk(panel).OfType<Button>().Count(b => b.Name == "MobileTumoDemoSkillDetail") > 0, "original_K_nodes_single_demo_row");
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests == 1, "modal_does_not_cast");
            var book = Field<MobileCombatShortcutBook>(ui, "_mobileCombatShortcuts");
            Check(!book.Ready, "normal_six_skill_book_unmodified");
            ui.ObserveMobileTumoDemo(new object(), known); await Frames();
            Check(!ui.MobileTumoDemoOpen && _requests == 1, "new_owner_revokes_old_panel");
            ui.ResetMobileTumoDemo(); await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests == 1, "reset_revokes_shortcut");
            GD.Print("TUMO_UI_COMPLETE checks=" + _checks); GetTree().Quit(0);
        }
        catch (Exception error) { GD.PrintErr("TUMO_UI_FAILURE " + error); GetTree().Quit(1); }
    }
}
