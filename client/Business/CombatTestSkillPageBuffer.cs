using System.Globalization;
using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Client.Business;

public sealed record CombatTestSkillPage(uint CharacterId, int Generation, string MovementSession,
    string CatalogHash, string LearnedHash, int Page, int PageCount, int Total, IReadOnlyList<CombatTestSkillView> Skills);

/// <summary>Bounded all-pages assembly. Never merges owners/catalogues or displays
/// a partial page as the complete learned set. Hash is supplied by the server's
/// whole learned collection, independent of unrelated combat revisions.</summary>
public sealed class CombatTestSkillPageBuffer
{
    public const int WirePageSize = 48, DenseWirePageSize = 16;
    private CombatTestSkillPage? _identity;
    private readonly Dictionary<int, IReadOnlyList<CombatTestSkillView>> _pages = [];
    public IReadOnlyList<CombatTestSkillView>? Complete { get; private set; }
    public int ReceivedPages => _pages.Count;
    public int ExpectedPages => _identity?.PageCount ?? 0;
    public int NextMissingPage => Enumerable.Range(0, ExpectedPages).FirstOrDefault(p => !_pages.ContainsKey(p), -1);
    public string LearnedHash => _identity?.LearnedHash ?? "";
    public void Clear() { _identity = null; _pages.Clear(); Complete = null; }
    private static bool Hash(string? s) => s is {Length: 64} && s.All(c => char.IsAsciiHexDigit(c));
    private static bool Same(CombatTestSkillPage a, CombatTestSkillPage b) => a.CharacterId == b.CharacterId && a.Generation == b.Generation && a.MovementSession == b.MovementSession && a.CatalogHash == b.CatalogHash && a.LearnedHash == b.LearnedHash && a.Total == b.Total && a.PageCount == b.PageCount;
    public bool Observe(CombatTestSkillPage page)
    {
        if (page.Total is < 0 or > 4096 || page.Page is < 0 or > 255 || page.PageCount is < 1 or > 256) return false;
        // The authenticated state envelope checks the deployment-specific size.
        // Assembly accepts only the two published layouts, never arbitrary pages.
        int size=page.PageCount==Math.Max(1,(page.Total+WirePageSize-1)/WirePageSize)?WirePageSize:DenseWirePageSize;
        int expectedPages = Math.Max(1, (page.Total + size - 1) / size);
        int expectedCount = page.Total == 0 ? 0 : Math.Min(size, page.Total - page.Page * size);
        if (page.CharacterId == 0 || page.Generation <= 0 || string.IsNullOrEmpty(page.MovementSession) || !Hash(page.CatalogHash) || !Hash(page.LearnedHash) ||
            page.Total is < 0 or > 4096 || page.PageCount != expectedPages || page.Page < 0 || page.Page >= page.PageCount || page.Skills is null || page.Skills.Count != expectedCount ||
            page.Skills.Any(s => s.SkillId <= 0 || s.Level <= 0 || s.MaximumLevel < s.Level) || page.Skills.Select(s => s.SkillId).Distinct().Count() != page.Skills.Count) return false;
        if (_identity is null || !Same(_identity, page)) { Clear(); _identity = page; }
        if (_pages.TryGetValue(page.Page, out var existing)) return existing.SequenceEqual(page.Skills);
        var previous = _pages.Values.SelectMany(p => p).Select(s => s.SkillId).ToHashSet();
        if (page.Skills.Any(s => previous.Contains(s.SkillId))) return false;
        _pages.Add(page.Page, page.Skills.ToArray());
        if (_pages.Count == page.PageCount)
        {
            var skills = Enumerable.Range(0, page.PageCount).SelectMany(i => _pages[i]).ToArray();
            string canonical = string.Join("\n", skills.OrderBy(s => s.SkillId).Select(s => s.SkillId.ToString(CultureInfo.InvariantCulture) + ":" + s.Level.ToString(CultureInfo.InvariantCulture)));
            string digest = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical))).ToLowerInvariant();
            if (skills.Length != page.Total || digest != page.LearnedHash) { Clear(); return false; }
            Complete = skills;
        }
        return true;
    }
}
