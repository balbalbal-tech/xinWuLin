namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private readonly ActiveSkills.SourceSkillConfiguration _sourceSkills;
    internal ActiveSkills.SourceSkillConfiguration SourceSkills => _sourceSkills;
}
