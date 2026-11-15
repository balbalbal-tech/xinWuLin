using System.Text.Json.Serialization;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.Adventure { internal static class AdventureInitialPolicy {
    internal const string Id = "new-quanzhou-player-onboarding-v1";
    internal const int Version = 1;
    internal const string FemaleId = "new-quanzhou-female-onboarding-v2";
    internal const int FemaleVersion = 2;
    internal const uint AppearanceId = 1011;
    internal const uint FemaleAppearanceId = 10212;
    private const string Canonical = "new-quanzhou-player-onboarding-v1|1|level1|exp0|potential0|cash0|sect0|route0|hp100/100|appearance1011-cosmetic|gender:male|bag8x8|capacity1000|singleton|empty-equipment|spawn100,1450,2805|q16.16-floor|new-quanzhou-gs100-unity10025-v1:1|tasks2956,2968-3007,3016,3359,3378=0|no-auto-quest|no-import-backfill";
    internal static readonly string Sha256 = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Canonical))).ToLowerInvariant();
    internal static readonly string FemaleSha256 = Digest("new-quanzhou-female-onboarding-v2|2|base-stat-policy:" + Sha256 + "|gender:female|gs-sex:2|appearance10212-cosmetic-only|unity-unequipped-parts1143,1144,1145,1146|no-gs-body|no-source-sect-genre-item-grant|no-existing-profile-rewrite|visual-source:" + CityTour.FemaleStoryCatalog.VisualSha256);
    internal static bool PresentationValid(uint appearance, string? gender) =>
        gender == "male" && appearance == AppearanceId || gender == "female" && appearance == FemaleAppearanceId;
    internal static bool RequestPolicyValid(string policy, int version, string? gender) =>
        gender == "male" && policy == Id && version == Version || gender == "female" && policy == FemaleId && version == FemaleVersion;
    internal static bool ProfileValid(StoredAdventurePlayer player) =>
        PresentationValid(player.AppearanceId, player.Gender) && RequestPolicyValid(player.PolicyId, player.PolicyVersion, player.Gender) &&
        player.PolicySha256 == (player.Gender == "female" ? FemaleSha256 : Sha256);
    internal static bool HashValid(string? hash) => hash is { Length: 64 } && hash.All(c => char.IsAsciiHexDigit(c) && !char.IsAsciiLetterUpper(c));
    internal static string Digest(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
    internal static string CreationKey(string account, string nonceSha256) => account + ":" + nonceSha256;
}
internal sealed record AdventureCreationResult(bool Accepted, bool Saved, string Code, uint CharacterId = 0, bool WasReplay = false);
}
namespace Jianxia2.BusinessHost.CityTour {internal static class FemaleStoryCatalog {
    internal const string VisualSha256 = "b9a3440a07bde164424718784c1441ea7e74c4af951cfeec99828d7354d876dc";
}}
namespace Jianxia2.BusinessHost.Quest293Transactions {
internal sealed record Quest293BirthManifest(
    [property:JsonRequired] OrdinaryQuest293Identity Identity,
    [property:JsonRequired] string Account,
    [property:JsonRequired] string NonceSha256,
    [property:JsonRequired] string RequestSha256,
    [property:JsonRequired] uint CharacterId,
    [property:JsonRequired] int Generation,
    [property:JsonRequired] string CreationPolicy,
    [property:JsonRequired] string CreationSha256,
    [property:JsonRequired] DateTimeOffset CreatedUtc);
internal static class Quest293BirthPolicy {
    internal const string Id="NEW-ordinary-quest293-fresh-v1";
    internal const string SourceSha256="aa351240ca6bd6f9cc00736fd1c07a4e6e93533869933512bb44046a5d794ea0";
    internal static bool Known(OrdinaryQuest293Identity? identity,string sourceSha256)=>
        identity is {Version:1} && identity.Policy==Id &&
        sourceSha256==SourceSha256 && identity.SourceSha256==SourceSha256;
}}
namespace Jianxia2.BusinessHost {internal static class BusinessStore {
    internal static string NormalizeAccount(string s)=>s.Trim().ToLowerInvariant();
    internal static bool AccountNameValid(string s)=>s.Length is >=3 and <=32&&s.All(c=>char.IsAsciiLetterOrDigit(c)||c is '_' or '-' or '.')&&s==NormalizeAccount(s);
internal static readonly System.Text.Json.JsonSerializerOptions Json=new(){WriteIndented=true,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
}}
namespace Jianxia2.BusinessHost.Adventure { internal sealed class CreationEntryCut {
private readonly NpcSavedDouble _npc=new();
    internal AdventureCreationResult CreateHeadgearFocus(string account,string creationId,string name,uint appearanceId,string gender,
        string policyId,int policyVersion,OrdinaryHeadgearFocusIntent? intent,bool freshProfileAllowed)=>
        intent is null?new(false,_npc.IsSaved,"headgear_creation_intent"):CreateCore(account,creationId,name,appearanceId,gender,policyId,policyVersion,null,freshProfileAllowed,null,intent);
private AdventureCreationResult CreateCore(params object?[] args)=>throw new InvalidOperationException("unreachable real creation body excluded");
private sealed class NpcSavedDouble {internal bool IsSaved=>true;}
}}
