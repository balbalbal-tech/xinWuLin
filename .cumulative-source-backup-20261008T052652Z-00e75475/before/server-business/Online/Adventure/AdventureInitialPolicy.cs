using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessHost.Adventure;

// Declared NEW values for fresh authenticated creations, not original GS defaults
// and never a migration/backfill policy for old imported or unknown actors.
internal static class AdventureInitialPolicy
{
    internal const string Id = "new-quanzhou-player-onboarding-v1";
    internal const int Version = 1;
    internal const string ProvenanceKind = "new-player-onboarding";
    internal const string Provenance = "NEW authenticated fresh-player policy: level1 EXP0 potential0 cash0 no sect/route, known HP100, empty owned inventory, explicit Q16.16 Quanzhou navigation spawn; not original GS birth defaults.";
    internal const string MovementId = "new-quanzhou-gs100-unity10025-v1";
    internal const int MovementRevision = 1, InitialLevel = 1, InitialHp = 100, BagWidth = 8, BagHeight = 8, MaximumWeight = 1000;
    internal const uint AppearanceId = 1011;
    internal const int MaximumPlayers = 1000, MaximumCharactersPerAccount = 4;
    internal const int MaximumSectionBytes = 2 * 1024 * 1024, CreationAdmissionReserveBytes = 16 * 1024;
    internal const long MaximumRevision = 1_000_000_000;
    internal static readonly AdventurePosition Spawn = new(100, 1450L * AdventurePosition.Scale, 2805L * AdventurePosition.Scale);
    internal static readonly ReadOnlyCollection<int> TaskIds = Array.AsReadOnly(new[] { 2956, 3016, 3359, 3378 }.Concat(Enumerable.Range(2968, 40)).Order().ToArray());
    private const string Canonical = "new-quanzhou-player-onboarding-v1|1|level1|exp0|potential0|cash0|sect0|route0|hp100/100|appearance1011-cosmetic|gender:male|bag8x8|capacity1000|singleton|empty-equipment|spawn100,1450,2805|q16.16-floor|new-quanzhou-gs100-unity10025-v1:1|tasks2956,2968-3007,3016,3359,3378=0|no-auto-quest|no-import-backfill";
    internal static readonly string Sha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Canonical))).ToLowerInvariant();
    internal static bool PositionDomain(AdventurePosition p) => p.Map == 100 && p.XQ16 is >= AdventurePosition.Scale and <= 100000 * AdventurePosition.Scale &&
        p.YQ16 is >= AdventurePosition.Scale and <= 100000 * AdventurePosition.Scale;
    internal static bool GenderValid(string? gender) => gender == "male";
    internal static bool HashValid(string? hash) => hash is { Length: 64 } && hash.All(c => char.IsAsciiHexDigit(c) && !char.IsAsciiLetterUpper(c));
    internal static string Digest(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
    internal static string CreationKey(string account, string nonceSha256) => account + ":" + nonceSha256;
    internal static string RequestDigest(string name, uint appearanceId, string gender) =>
        Digest(System.Text.Json.JsonSerializer.Serialize(new { Name = name, AppearanceId = appearanceId, Gender = gender }));
    internal static StoredAdventurePlayer NewPlayer(uint id, DateTimeOffset now, uint appearanceId, string gender) => new()
    {
        CharacterId = id, CharacterGeneration = 1, PolicyId = Id, PolicyVersion = Version, PolicySha256 = Sha256,
        CreatedUtc = now, AppearanceId = appearanceId, Gender = gender, Experience = 0, Sect = 0, Route = 0,
        Hp = InitialHp, MaxHp = InitialHp, Position = Spawn, MovementProfileId = MovementId, MovementProfileRevision = MovementRevision,
        Inventory = new() { Width = BagWidth, Height = BagHeight, MaximumWeight = MaximumWeight, BagSlots = Enumerable.Repeat(0L, BagWidth * BagHeight).ToList() },
        Tasks = TaskIds.ToDictionary(id => id, _ => 0L)
    };
}
