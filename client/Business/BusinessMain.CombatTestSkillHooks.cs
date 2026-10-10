using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    partial void InitializeCombatTestAdditionalUi()=>InitializeCombatTestSkillUi();
    partial void ObserveCombatTestAdditionalState(CombatTestState state,bool saved,bool intentResolved)=>ObserveCombatTestSkillState(state,saved,intentResolved);
    partial void RetireCombatTestAdditionalUi()=>ResetCombatTestSkillUi();
    partial void ProcessCombatTestAdditionalUi()=>ProcessCombatTestSkillUi();
    partial void OpenCombatTestSkills(ref bool handled)=>handled=_ui.TryOpenCombatTestSkills();
    partial void CombatTestAdditionalInput(InputEvent input,ref bool handled)=>handled=_ui.CombatTestSkillsInput(input);
}
