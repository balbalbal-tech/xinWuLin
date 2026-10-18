using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Reflection;
namespace Jianxia2.Client.QA;

// Synthetic validated descriptors/common qualification, actual original K/HUD nodes.
// No server inventory, learning, cast receipt, MP mutation or RPC is produced here.
public partial class MobileTumoDemoUiProbe : Node
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    private int _checks, _requests, _reads, _selected, _sent;
    private static T Field<T>(object obj, string name) => (T)obj.GetType().GetField(name, Private)!.GetValue(obj)!;
    private static void Set(object obj, string name, object value) => obj.GetType().GetField(name, Private)!.SetValue(obj, value);
    private static IEnumerable<Node> Walk(Node root) => new[] { root }.Concat(root.GetChildren().SelectMany(Walk));
    private void Check(bool value, string name)
    { if (!value) throw new InvalidDataException(name); ++_checks; GD.Print("BLADE_UI_PASS " + name); }
    private async Task Frames(int count = 3)
    { for (int i = 0; i < count; ++i) await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame); }
    private async Task Click(Button button)
    {
        var point = button.GetGlobalTransformWithCanvas() * (button.Size / 2);
        if (!GetViewport().GetVisibleRect().HasPoint(point)) throw new InvalidDataException("blade_pointer_outside_viewport");
        foreach (bool down in new[] { true, false })
        {
            GetViewport().PushInput(new InputEventMouseButton { ButtonIndex = MouseButton.Left, Pressed = down, Position = point,
                GlobalPosition = point, ButtonMask = down ? MouseButtonMask.Left : 0 }, true);
            await Frames(1);
        }
    }
    public override async void _Ready()
    {
        try
        {
            MobileBladeActionDefinition[] definitions = [
                new() { SourceSkillId=2359,DisplaySkillId=1038,DefinitionId=MobileBladeActionContract.TumoDefinitionId,ConfigurationDigest=new('0',64),Level=1,ManaCost=1,ChannelMilliseconds=666,CastMilliseconds=266,NormalStopMilliseconds=1000 },
                new() { SourceSkillId=2360,DisplaySkillId=11027,DefinitionId=MobileBladeActionContract.WubuDefinitionId,ConfigurationDigest=new('1',64),Level=1,ManaCost=1,ChannelMilliseconds=500,CastMilliseconds=500,NormalStopMilliseconds=1000 }
            ];
            var unselected = new MobileTumoDemoView(true, definitions, 0, "", 6, true, true, true, true, "无赖", false, true, "");
            var known = unselected with { SelectedDisplaySkillId = 1038 };
            Check(MobileBladeActionContract.IsCatalogShapeValid(definitions) && !unselected.Ready && unselected.Selected is null, "explicit_selection_required_no_default");
            Check(known.Ready && known.CostText.Contains("1") && known.MpText.Contains("6"), "known_server_descriptor_values");
            Check(!(known with { SourceKnown = false }).Ready && !(known with { CurrentMp = null }).Ready, "unknown_not_zero");
            Check(!(known with { WeaponEligible = false }).Ready && !(known with { WeaponKnown = false }).Ready, "appearance_type_never_qualifies");
            Check(!(known with { TargetSelected = false }).Ready && !(known with { TargetKnown = false }).Ready, "empty_self_unknown_target_cannot_submit");
            Check(!(known with { Pending = true }).Ready && !(known with { CanSubmit = false }).Ready && !(known with { CurrentMp = 0 }).Ready, "pending_server_gate_and_actual_mp");
            Check((known with { Definitions = [definitions[0] with { ManaCost = 2 },definitions[1]] }).CostText.Contains("2"), "display_cost_reads_descriptor_not_constant");
            Check(MobileTumoDemoView.IconOf(1038)=="UI_Skill:tu_mo_dao_fa" && MobileTumoDemoView.IconOf(11027)=="UI_Skill:wu_bu_dao_fa" && (known with { SelectedDisplaySkillId=11036 }).Selected is null, "two_source_icons_not_zhanmo");
            Check(!MobileTumoDemoView.ServerReason("/internal/private/path", null, null).Contains("/internal"), "unknown_reason_no_internal_detail");
            Check(DisplayServer.GetName() == "headless", "actual_nodes_only");
            GetWindow().Size = new Vector2I(960, 600); GetWindow().ContentScaleSize = Vector2I.Zero;
            var ui = new GameUi { WantedEnvelopeProbeOnly = true }; AddChild(ui); ui.SetProcess(false);
            typeof(GameUi).GetProperty("WantedEnvelopeProbeOnly", Private)!.SetValue(ui, false);
            typeof(GameUi).GetProperty(nameof(GameUi.Page))!.SetValue(ui, "adventure"); ui.Theme = Ui.MakeTheme(); Ui.Fill(ui);
            var page = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
            var modal = new Control { Visible = false, MouseFilter = Control.MouseFilterEnum.Stop };
            ui.AddChild(page); Ui.Fill(page); ui.AddChild(modal); Ui.Fill(modal); Set(ui, "_page", page); Set(ui, "_modal", modal);
            object owner = new(); var current = unselected;
            ui.MobileTumoDemoRequested += id => { ++_requests; _sent = id; };
            ui.MobileTumoDemoRefreshRequested += () => ++_reads;
            ui.MobileTumoDemoSelectionRequested += id => { _selected = id; current = current with { SelectedDisplaySkillId=id }; ui.ObserveMobileTumoDemo(owner,current); };
            ui.ObserveMobileTumoDemo(owner,current); await Frames();
            var slot = Field<Control>(ui, "_mobileTumoSlot");
            Check(!SourcePrefabView.ChildNamed(slot,"$Icon")!.Visible && ui.HandleMobileTumoDemoShortcut() && _requests==0, "unselected_shortcut_cannot_send");
            Check(ui.ToggleMobileTumoDemo() && _reads==1, "K_open_one_explicit_read"); await Frames();
            var panel = Field<SourcePrefabView>(ui, "_mobileTumoPanel");
            var tumo = Walk(panel).OfType<Button>().First(b=>b.Name=="MobileBladeActionSelect1038");
            var wubu = Walk(panel).OfType<Button>().First(b=>b.Name=="MobileBladeActionSelect11027");
            Check(panel.SourceNodeCount==3903 && tumo.IsVisibleInTree() && wubu.IsVisibleInTree(), "original_K_two_descriptor_rows");
            await Click(wubu);
            Check(_selected==11027 && _requests==0 && ui.MobileTumoDemoOpen, "pointer_select_wubu_is_not_a_cast");
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==0, "modal_does_not_cast");
            ui.CloseMobileTumoDemo(); ui.ObserveMobileTumoDemo(owner,current); await Frames();
            var icon = SourcePrefabView.ChildComponent<SourcePrefabImage>(slot,"$Icon");
            Check(icon?.Texture is AtlasTexture { Region: var rect, Atlas: { } atlas } && rect==new Rect2(460,1476,48,48) && atlas.GetWidth()>0, "original_wubu10024_atlas_region");
            await Click(Walk(slot).OfType<Button>().First(b=>!b.Disabled));
            Check(_requests==1 && _sent==11027, "shortcut_one_explicit_wubu_id");
            current = current with { Pending=true, PendingDefinitionId=MobileBladeActionContract.TumoDefinitionId };
            ui.ObserveMobileTumoDemo(owner,current);
            Check(current.Reason.Contains("屠魔") && !current.Ready && ui.HandleMobileTumoDemoShortcut() && _requests==1, "pending_definition_not_current_selection");
            Check(ui.ToggleMobileTumoDemo() && _reads==2, "pending_K_read_does_not_release_root"); await Frames();
            panel = Field<SourcePrefabView>(ui,"_mobileTumoPanel");
            tumo = Walk(panel).OfType<Button>().First(b=>b.Name=="MobileBladeActionSelect1038");
            await Click(tumo);
            Check(_selected==1038 && current.Pending && current.PendingDefinitionId==MobileBladeActionContract.TumoDefinitionId && _requests==1, "change_next_selection_preserves_pending_input");
            Check(!Field<MobileCombatShortcutBook>(ui,"_mobileCombatShortcuts").Ready, "normal_six_skill_book_unmodified");
            ui.ObserveMobileTumoDemo(new object(),unselected); await Frames();
            Check(!ui.MobileTumoDemoOpen && _requests==1 && Field<MobileTumoDemoView>(ui,"_mobileTumoView").Selected is null, "new_owner_revokes_panel_and_choice");
            ui.ResetMobileTumoDemo(); await Frames();
            Check(!ui.HandleMobileTumoDemoShortcut() && _requests==1, "reset_revokes_shortcut");
            GD.Print("BLADE_UI_COMPLETE checks="+_checks); GetTree().Quit(0);
        }
        catch(Exception error) { GD.PrintErr("BLADE_UI_FAILURE "+error); GetTree().Quit(1); }
    }
}
