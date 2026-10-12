using Godot;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    internal OptionButton OriginalSkillProbePicker => _originalSkillCareerPicker!;
    internal int OriginalSkillProbePage => _originalSkillPage;
    internal int OriginalSkillProbeCareer => _originalSkillCareer;
    internal int OriginalSkillProbeWudang => _originalWudangSlot;
    internal string OriginalSkillProbeStatus => _originalSkillState!.Text;
}
