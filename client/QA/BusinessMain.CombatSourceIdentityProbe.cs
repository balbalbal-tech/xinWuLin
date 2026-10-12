using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
// QA delegates to the exact production wire-to-view conversion; no duplicated mapping.
public partial class BusinessMain
{
    internal static CombatTestSkillView QaSourceIdentitySkillView(CombatTestSkillSnapshot value) => ToCombatTestSkillView(value);
}
