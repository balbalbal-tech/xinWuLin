using Godot;
using System.Reflection;
using Jianxia2.Client.UI;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;

// Focused real retained-panel rendering. Network/retirement tests belong to the paired facade fixture.
public partial class MobileLifeSkillJournalCheck : Node
{
    private int checks;
    private void Check(bool value, string label) { if (!value) throw new InvalidOperationException(label); checks++; }
    private static void Field(object target, string name, object value) => target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(target, value);
    public override async void _Ready()
    {
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        GameUi? ui = null;
        try
        {
            ui = new GameUi { WantedEnvelopeProbeOnly = true, Size = new(1920,1080) }; AddChild(ui);
            var modal = new Control { Size = new(1920,1080), Visible = false }; ui.AddChild(modal); Field(ui, "_modal", modal);
            typeof(GameUi).GetProperty("Page")!.SetValue(ui, "adventure");
            var unknown = new MobileLifeSkillSnapshot(MobileLifeSkillLoadState.Unknown, [], null, null, 1, 1, 1);
            ui.OpenMobileLifeSkillJournal(unknown);
            Check(ui.MobileLifeSkillJournalOpen, "actual source panel opens");
            Check(ui.MobileLifeSkillJournalText == "生活技能尚未加载", "unknown is not empty success");
            var panel = (SourcePrefabView)typeof(GameUi).GetField("_mobileLifePanel", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(ui)!;
            Check(panel.Object("$fuSkillGrid?") is {} grid && panel.GridTemplate(grid) is { Visible: false }, "no fabricated family skill row");
            ui.UpdateMobileLifeSkillJournal(unknown with { State=MobileLifeSkillLoadState.Loading, PendingSequence=9 });
            Check(ui.MobileLifeSkillJournalText == "正在同步生活技能…", "loading remains unknown");
            ui.UpdateMobileLifeSkillJournal(unknown with { State=MobileLifeSkillLoadState.Error, Error=1 });
            Check(ui.MobileLifeSkillJournalText.Contains("加载失败"), "timeout or server failure not empty");
            ui.UpdateMobileLifeSkillJournal(unknown with { State=MobileLifeSkillLoadState.Loaded });
            Check(ui.MobileLifeSkillJournalText == "尚未学习生活技能", "only loaded empty is learned-empty");
            Check(SourcePrefabView.Descendants(panel).OfType<Label>().Any(l => l.TooltipText == "尚未学习生活技能"), "source detail title carries actual loaded result");
            ui.UpdateMobileLifeSkillJournal(unknown with { State=MobileLifeSkillLoadState.Loaded, Records=new MobileLifeSkillRecord[] { new(3,0,1) } });
            Check(ui.MobileLifeSkillJournalText == "生活技能来源待核实", "unmapped nonempty records are unsupported, not empty");
            ui.CloseMobileLifeSkillJournal();
            Check(!ui.MobileLifeSkillJournalOpen && ui.MobileLifeSkillJournalText == "", "retirement clears panel state");
            Field(ui,"_section","mobile-reconnect"); modal.Visible=true;
            var sentinel=new Control();modal.AddChild(sentinel);
            ui.OpenMobileLifeSkillJournal(unknown);
            Check(!ui.MobileLifeSkillJournalOpen && sentinel.GetParent()==modal,"foreign modal preserved");
            ui.Free(); ui=null;
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            var fonts=(Dictionary<string,FontFile>)typeof(SourceFonts).GetField("Cache",BindingFlags.NonPublic|BindingFlags.Static)!.GetValue(null)!;
            foreach(var font in fonts.Values)font.Fallbacks.Clear();foreach(var font in fonts.Values)font.Dispose();fonts.Clear();
            GD.Print($"MOBILE_LIFE_SKILL_JOURNAL_PASS checks={checks}");GetTree().Quit(0);
        }
        catch(Exception error){if(ui is not null&&GodotObject.IsInstanceValid(ui))ui.Free();GD.PushError(error.ToString());GetTree().Quit(1);}
    }
}
