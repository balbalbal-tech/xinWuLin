// Original SpellStudy/SpellInfo display export, loaded from presentation configuration; no gameplay authority.
// Original source and table validation: docs/qa/original-skill-ui-sources.md.
namespace Jianxia2.Client.Business;
public sealed record OriginalSkillCareer(int Id, string Name, int GsSect, int GsRoute, string ObjectField, string GridField, string Info, string IconKey);
public sealed record OriginalSkillStudy(int Id, int Career, int Fence, int ClientSkillId, string Name, string Description, string Detail, string IconKey, bool Passive);
public static class OriginalSkillUiCatalog
{
    public static readonly IReadOnlyList<OriginalSkillCareer> Careers = SourceSkillPresentationCatalog.Current.Careers;
    public static readonly IReadOnlyList<OriginalSkillStudy> Studies = SourceSkillPresentationCatalog.Current.Studies;
}
