using Godot;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    // Synthetic owner fixture, actual retained NPC prefab and input controls.
    internal void PrepareCombatTestNpcUiFixture()
    {
        Theme=Ui.MakeTheme();Ui.Fill(this);MouseFilter=MouseFilterEnum.Ignore;Page="adventure";
        _page=new Control{MouseFilter=MouseFilterEnum.Ignore};AddChild(_page);Ui.Fill(_page);
        _modal=new Control{Visible=false,MouseFilter=MouseFilterEnum.Stop};AddChild(_modal);Ui.Fill(_modal);
        _status=new Label{Name="ProbeStatus"};_page.AddChild(_status);
    }
    internal Button[] CombatTestNpcProbeButtons(string action)=>_combatTestNpcButtons[action].ToArray();
    internal SourcePrefabView? CombatTestNpcProbePanel=>_combatTestNpcPanel;
    internal void CombatTestNpcProbeOtherNavigation(){CloseModal();_section="probe-other-modal";_modal.Visible=true;}
}
