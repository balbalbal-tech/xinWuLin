using Godot;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    // The compact existing probe UI intentionally omits its page tree. The
    // ordinary-state observer still traverses a page for isolated QA buttons.
    // Supply an empty container only for the non-native controller test; the
    // native run uses the unchanged real source UI initialized by _Ready.
    internal void PrepareOrdinaryCombatLifeProbeUi()
    {
        if(!WantedEnvelopeProbeOnly||_page is not null)return;
        _page=new Control{Name="CombatLifeProbeEmptyPage"};AddChild(_page);
    }
}
