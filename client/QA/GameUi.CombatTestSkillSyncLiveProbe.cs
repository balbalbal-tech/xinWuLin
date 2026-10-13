namespace Jianxia2.Client.UI;
public partial class GameUi
{
    // QA exercises the actual UI-owned book; this is controller/UI integration, not physical mouse evidence.
    internal bool SkillSyncQaBind(int id) => _combatTestSkillBook.Select(id,1) && _combatTestSkillBook.Bind(0);
    internal int SkillSyncQaCount => _combatTestSkillBook.Snapshot?.Skills.Count ?? -1;
}
