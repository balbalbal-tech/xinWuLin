using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW read-only projection of the existing GS actor authority. Unity's life
// skill IDs, four proficiency tiers and icon table are deliberately not joined.
internal sealed class LifeSkillJournal
{
    internal const int PageSize = 3; // ShengHuoPage.RestFuSkillGridPageData
    private uint character;
    private int generation;
    private long revision = -1;
    private BusinessSkill[] rows = [];
    internal bool Available { get; private set; }
    internal string UnavailableReason { get; private set; } = "正在同步生活技能…";
    internal IReadOnlyList<BusinessSkill> Rows => Available ? rows : [];
    internal void Clear() { character = 0; generation = 0; revision = -1; rows = []; Available = false; UnavailableReason = "正在同步生活技能…"; }
    internal bool Observe(BusinessActorState? state, bool current, bool family1Adopted = false)
    {
        UnavailableReason = "正在同步生活技能…";
        if (!current || state is null) { Available = false; return false; }
        if (!state.Saved) { Available = false; UnavailableReason = "生活技能保存待确认"; return false; }
        if (state.CharacterId == 0 || state.Generation <= 0 || state.Revision < 0 || state.Skills is null ||
            state.Skills.Count > 256 || state.Skills.Any(s => s is null || s.Id <= 0 || s.Level <= 0 || s.Maximum < s.Level || s.Maximum > 99) ||
            state.Skills.Select(s => s.Id).Distinct().Count() != state.Skills.Count)
        { Available = false; return false; }
        if (character == state.CharacterId && state.Generation < generation) { Available = false; return false; }
        // The old actor DTO omits genre. Only these two existing producers are
        // admitted; an arbitrary positive ID cannot be assigned a GS category.
        if (state.Skills.Any(s => s.Id is not (1 or 3) || s.Id == 1 && (!family1Adopted || s.Level != 1 || s.Maximum != 1)))
        { Available = false; UnavailableReason = "生活技能来源待核实"; return false; }
        var next = state.Skills.OrderBy(s => s.Id).ToArray();
        if (character == state.CharacterId && generation == state.Generation &&
            (state.Revision < revision || state.Revision == revision && !rows.SequenceEqual(next)))
        { Available = false; return false; }
        character = state.CharacterId; generation = state.Generation; revision = state.Revision; rows = next; Available = true; return true;
    }
    internal int PageCount => Math.Max(1, (Rows.Count + PageSize - 1) / PageSize);
    internal IReadOnlyList<BusinessSkill> Page(int page) => Rows.Skip(Math.Clamp(page, 0, PageCount - 1) * PageSize).Take(PageSize).ToArray();
    internal static string Name(int id) => id switch { 1 => "家传技艺", 3 => "桑耕", _ => "未核实技能" };
}
