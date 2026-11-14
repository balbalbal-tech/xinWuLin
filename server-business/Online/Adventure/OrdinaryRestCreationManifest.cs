using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.BusinessHost.Adventure;

// Stage A only. No wire capability, catalog version or rest service is enabled.
internal sealed record OrdinaryRestCreationIntent(
    [property: JsonRequired] string Id,
    [property: JsonRequired] int Version,
    [property: JsonRequired] string Sha256);

internal sealed record OrdinaryRestCreationManifest(
    [property: JsonRequired] OrdinaryRestCreationIntent Intent,
    [property: JsonRequired] string Account,
    [property: JsonRequired] string NonceSha256,
    [property: JsonRequired] string RequestSha256,
    [property: JsonRequired] uint Character,
    [property: JsonRequired] int Generation,
    [property: JsonRequired] string CreationPolicy,
    [property: JsonRequired] int CreationVersion,
    [property: JsonRequired] string CreationSha256,
    [property: JsonRequired] DateTimeOffset CreatedUtc);

internal static class OrdinaryRestCreationPolicy
{
    internal const string Id = "new-ordinary-crafting-rest-fresh-creation-v1";
    internal const string Canonical = Id + "|manifest1|craft-policy3|rest10s-credit20-cap100|recipe1:1/1/1:cost2|recipe2:1/0/1:cost10|recipe-source:fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812|usable-source:3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7|skill-source:9c846c5c9ba6836932f68b96fa81bd8a03a1444d874f92bbf1534bc77d56ea25|NEW-not-original-regen|same-creation-proposal|no-backfill|no-existing-character-adoption";
    internal static readonly string Sha256 = Digest(Canonical);
    internal static bool Known(OrdinaryRestCreationIntent? intent) => intent is { Version: 1 } && intent.Id == Id && intent.Sha256 == Sha256;
    internal static string Digest(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();
    internal static string RequestDigest(string name, uint appearance, string gender, string creationPolicy, int creationVersion, OrdinaryRestCreationIntent? intent)
    {
        if (intent is null) return AdventureInitialPolicy.RequestDigest(name, appearance, gender);
        if (!Known(intent) || !AdventureInitialPolicy.RequestPolicyValid(creationPolicy, creationVersion, gender))
            throw new InvalidDataException("adventure_rest_creation_intent");
        return Digest(JsonSerializer.Serialize(new { Domain = Id, Version = 2, Name = name, AppearanceId = appearance, Gender = gender,
            CreationPolicy = creationPolicy, CreationVersion = creationVersion, ManifestId = intent.Id, ManifestVersion = intent.Version, ManifestSha256 = intent.Sha256 }));
    }
    internal static bool ReplayMatches(StoredAdventureCreation prior, string requestHash, OrdinaryRestCreationIntent? intent) =>
        prior.RequestSha256 == requestHash && (intent is null ? prior.RestCreation is null : Known(intent) && prior.RestCreation?.Intent == intent);

    // Called only for a newly constructed unpublished player and matching receipt.
    // Never called from loading, first craft, selection, view or replay.
    internal static void BindFresh(StoredAdventurePlayer player, StoredAdventureCreation receipt, OrdinaryRestCreationIntent intent)
    {
        if (!Known(intent) || player.CharacterId == 0 || string.IsNullOrEmpty(receipt.Account) || !AdventureInitialPolicy.HashValid(receipt.NonceSha256) ||
            player.CreatedUtc.Offset != TimeSpan.Zero || player.CreatedUtc < DateTimeOffset.UnixEpoch ||
            player.RestCreation is not null || receipt.RestCreation is not null || player.Revision != 1 ||
            player.CharacterGeneration != 1 || player.OrdinaryCrafting is not null || !AdventureInitialPolicy.ProfileValid(player) ||
            receipt.CharacterId != player.CharacterId || receipt.CharacterGeneration != player.CharacterGeneration || receipt.PolicyId != player.PolicyId ||
            receipt.PolicySha256 != player.PolicySha256 || receipt.CreatedUtc != player.CreatedUtc || receipt.AppearanceId != player.AppearanceId || receipt.Gender != player.Gender ||
            receipt.RequestSha256 != RequestDigest(receipt.Name, receipt.AppearanceId, receipt.Gender, player.PolicyId, player.PolicyVersion, intent))
            throw new InvalidDataException("adventure_rest_creation_pair");
        var marker = new OrdinaryRestCreationManifest(intent, receipt.Account, receipt.NonceSha256, receipt.RequestSha256,
            player.CharacterId, player.CharacterGeneration, player.PolicyId, player.PolicyVersion, player.PolicySha256, player.CreatedUtc);
        player.RestCreation = marker;
        receipt.RestCreation = marker;
    }
    internal static bool PairValid(StoredAdventurePlayer player, StoredAdventureCreation receipt)
    {
        var marker = player.RestCreation;
        if (marker is null) return receipt.RestCreation is null;
        return marker == receipt.RestCreation && Known(marker.Intent) && marker.Account == receipt.Account && marker.NonceSha256 == receipt.NonceSha256 &&
            marker.RequestSha256 == receipt.RequestSha256 && marker.Character == player.CharacterId && marker.Character == receipt.CharacterId &&
            marker.Generation == player.CharacterGeneration && marker.Generation == receipt.CharacterGeneration && marker.CreationPolicy == player.PolicyId &&
            marker.CreationVersion == player.PolicyVersion && marker.CreationSha256 == player.PolicySha256 && marker.CreatedUtc == player.CreatedUtc &&
            receipt.RequestSha256 == RequestDigest(receipt.Name, receipt.AppearanceId, receipt.Gender, player.PolicyId, player.PolicyVersion, marker.Intent);
    }
}
