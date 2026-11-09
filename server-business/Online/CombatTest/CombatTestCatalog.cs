using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.CombatTest;
internal static partial class CombatTestCatalog
{
    internal static IReadOnlyList<CombatTestSkillSource> Definitions => Skills;
    private static readonly Lazy<Dictionary<int, CombatTestSkillSource>> ById = new(() => Skills.ToDictionary(s => s.SkillId));
    private static readonly Lazy<CombatTestSkillSourceIndex> ProjectionIndex = new(() => new(Skills));
    internal static CombatTestSkillSource Single(int id) => ProjectionIndex.Value.Single(id);
    internal static bool TryGet(int id, out CombatTestSkillSource definition) => ById.Value.TryGetValue(id, out definition!);
    internal static int EarnedPotential(int from, int target) => from is < 1 or > 60 || target != 60 || from > target
        ? throw new InvalidDataException("combat_test_growth_domain") : Potential.Skip(from + 1).Take(target - from).Sum();
    internal static CombatTestSkillSnapshot View(CombatTestSkillSource s, int level) => new()
    { SkillId = s.SkillId, Name = s.Name, Faction = s.Faction, Route = s.Route, Level = level, MaxLevel = s.MaxLevel,
      Type = s.Type, Classification = s.Classification, WeaponRequirement = s.WeaponRequirement,
      Executable = false, UnavailableCode = s.IsDerived ? "combat_test_derived_stage_only" : "combat_test_executor_unimplemented" };
}
