using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

// QA fixture: actual GameUi and retained widgets, synthetic authoritative model
// input. This fixture does not emulate auth, transport, world Ready or GS damage.
public partial class GameUi
{
    internal void PrepareSkillUiFixture()
    {
        Theme=Ui.MakeTheme(); Ui.Fill(this); MouseFilter=MouseFilterEnum.Ignore;
        _page=new Control{MouseFilter=MouseFilterEnum.Ignore};AddChild(_page);Ui.Fill(_page);
        _modal=new Control{Visible=false,MouseFilter=MouseFilterEnum.Stop};AddChild(_modal);Ui.Fill(_modal);
        ShowAdventureWorld(new BusinessActorState{CharacterId=7,Generation=1,Name="技能界面合成验收",Level=60,GsMap=100,
            Adventure=new AdventurePlayerSummary{CharacterId=7,AppearanceId=1011,Gender="male",Hp=3000,MaxHp=3000}});
    }
    internal CombatTestSkillBook SkillUiProbeBook => _combatTestSkillBook;
    internal SourcePrefabView SkillUiProbePanel => _combatTestSkillPanel!;
    internal SourceScrollRegion SkillUiProbeScroll => _combatTestRowsScroll!;
    internal Control SkillUiProbeChoice => _combatTestChoice!;
    internal SourceScrollRegion SkillUiProbeLevelScroll => _combatTestLevelsScroll!;
    internal Control SkillUiProbeSlot(int index) => _combatTestSlots[index]!;
    internal Button SkillUiProbeRootButton(int index) => SkillUiProbeSlot(index).GetChildren().OfType<Button>().Single();
    internal Button SkillUiProbeIconButton(int index) => SourcePrefabView.ChildNamed(SkillUiProbeSlot(index),"$Icon")!.GetChildren().OfType<Button>().Single();
    internal int SkillUiProbeContainingSlot(Button button) => Array.FindIndex(_combatTestSlots,
        slot => slot is not null && GodotObject.IsInstanceValid(slot) && !slot.IsQueuedForDeletion() && Tree(slot).Any(node => ReferenceEquals(node,button)));
    internal bool SkillUiProbeIsRootButton(Button button) => _combatTestSlots.Any(slot =>
        slot is not null && GodotObject.IsInstanceValid(slot) && !slot.IsQueuedForDeletion() && ReferenceEquals(button.GetParent(),slot));
    internal Button[] SkillUiProbeAliases(int index) => Tree(SkillUiProbeSlot(index)).OfType<Button>().ToArray();
    internal Action SkillUiProbeSavedClick(Button button) => _combatTestPanelClicks[button];
    internal Action SkillUiProbeSavedHudClick(Button button) => _combatTestHudClicks.Single(x=>ReferenceEquals(x.Button,button)).Action;
    internal int SkillUiProbeRowCount => _combatTestSkillRows.Count;
    internal Button[] SkillUiProbeVisibleRows => _combatTestSkillRows.Where(r=>r.Visible).Select(FirstButton).OfType<Button>().ToArray();
}
