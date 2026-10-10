using Godot;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    // QA-only lifecycle setup: real native Control, no synthetic resource loader.
    internal void CombatTestLifecyclePage(string page)=>Page=page;
    internal Control CombatTestLifecycleModal(string section,bool visible)
    {
        _section=section;_modal=new Control{Visible=visible};AddChild(_modal);return _modal;
    }
    internal void CombatTestLifecycleSection(string section)=>_section=section;
    internal string CombatTestLifecycleCurrentSection=>_section;
}
