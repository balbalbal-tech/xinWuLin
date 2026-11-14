using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    partial void InitializeCombatTestAdditionalUi(){InitializeCombatTestSkillUi();InitializeCombatTestItems();}
    partial void ObserveCombatTestAdditionalState(CombatTestState state,bool saved,bool intentResolved){ObserveCombatTestSkillState(state,saved,intentResolved);ObserveCombatTestItems(state,saved);}
    partial void RetireCombatTestAdditionalUi(bool preserveSkills){ClearCombatTestSkillRecord();RetireCombatTestSkillSync(preserveSkills);if(CombatTestUiAlive)_ui.ResetCombatTestItems();}
    partial void ProcessCombatTestAdditionalUi(){RefreshCombatTestSkillRecord();ProcessCombatTestSkillUi();ProcessCombatTestItems();}
    partial void OpenCombatTestSkills(ref bool handled)=>handled=_ui.TryOpenCombatTestSkills();
    partial void CombatTestAdditionalInput(InputEvent input,ref bool handled)=>handled=CombatTestTargetCycleInput(input)||CombatTestItemsInput(input)||_ui.CombatTestSkillsInput(input);
}
