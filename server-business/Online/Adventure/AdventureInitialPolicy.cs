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
    internal const string FemaleId = "new-quanzhou-female-onboarding-v2";
    internal const int FemaleVersion = 2;
    // Original auto_create_role10212 is a female size2 visual row; only its
    // appearance is selected. Its sect/genre/equipment never become GS state.
    internal const uint FemaleAppearanceId = 10212;
    internal const string FemaleProvenance = "NEW authenticated fresh female-player policy v2: original Unity10212 cosmetic identity, GS Sex2; level1 EXP0 potential0 cash0 no sect/route, known HP100, empty owned inventory, explicit Q16.16 Quanzhou spawn; no GS Body inference; not original GS birth defaults.";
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
    internal static readonly string FemaleSha256 = Digest("new-quanzhou-female-onboarding-v2|2|base-stat-policy:" + Sha256 + "|gender:female|gs-sex:2|appearance10212-cosmetic-only|unity-unequipped-parts1143,1144,1145,1146|no-gs-body|no-source-sect-genre-item-grant|no-existing-profile-rewrite|visual-source:" + CityTour.FemaleStoryCatalog.VisualSha256);
    internal static bool GenderValid(string? gender) => gender is "male" or "female";
    internal static bool PresentationValid(uint appearance, string? gender) =>
        gender == "male" && appearance == AppearanceId || gender == "female" && appearance == FemaleAppearanceId;
    internal static bool RequestPolicyValid(string policy, int version, string? gender) =>
        gender == "male" && policy == Id && version == Version || gender == "female" && policy == FemaleId && version == FemaleVersion;
    internal static bool ProfileValid(StoredAdventurePlayer player) =>
        PresentationValid(player.AppearanceId, player.Gender) && RequestPolicyValid(player.PolicyId, player.PolicyVersion, player.Gender) &&
        player.PolicySha256 == (player.Gender == "female" ? FemaleSha256 : Sha256);
    internal static int SourceSex(string gender) => gender switch { "male" => 1, "female" => 2, _ => throw new InvalidDataException("adventure_gender_unsupported") };
    internal static string ProvenanceFor(string gender) => gender == "female" ? FemaleProvenance : Provenance;
    internal static bool HashValid(string? hash) => hash is { Length: 64 } && hash.All(c => char.IsAsciiHexDigit(c) && !char.IsAsciiLetterUpper(c));
    internal static string Digest(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
    internal static string CreationKey(string account, string nonceSha256) => account + ":" + nonceSha256;
    internal static string RequestDigest(string name, uint appearanceId, string gender) =>
        Digest(System.Text.Json.JsonSerializer.Serialize(new { Name = name, AppearanceId = appearanceId, Gender = gender }));
    internal static StoredAdventurePlayer NewPlayer(uint id, DateTimeOffset now, uint appearanceId, string gender) => new()
    {
        CharacterId = id, CharacterGeneration = 1, PolicyId = gender == "female" ? FemaleId : Id,
        PolicyVersion = gender == "female" ? FemaleVersion : Version, PolicySha256 = gender == "female" ? FemaleSha256 : Sha256,
        CreatedUtc = now, AppearanceId = appearanceId, Gender = gender, Experience = 0, Sect = 0, Route = 0,
        Hp = InitialHp, MaxHp = InitialHp, Position = Spawn, MovementProfileId = MovementId, MovementProfileRevision = MovementRevision,
        Inventory = new() { Width = BagWidth, Height = BagHeight, MaximumWeight = MaximumWeight, BagSlots = Enumerable.Repeat(0L, BagWidth * BagHeight).ToList() },
        Tasks = TaskIds.ToDictionary(id => id, _ => 0L)
    };
}
