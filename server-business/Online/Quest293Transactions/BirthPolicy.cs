using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.Quest293Transactions;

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

internal static class Quest293BirthPolicy
{
    internal const string Id="NEW-ordinary-quest293-fresh-v1";
    internal const string SourceSha256="aa351240ca6bd6f9cc00736fd1c07a4e6e93533869933512bb44046a5d794ea0";
    internal static bool Known(OrdinaryQuest293Identity? identity,string sourceSha256)=>
        identity is {Version:1} && identity.Policy==Id &&
        sourceSha256==SourceSha256 && identity.SourceSha256==SourceSha256;
    internal static string RequestDigest(string name,uint appearance,string gender,
        string policy,int version,OrdinaryQuest293Identity identity)=>
        AdventureInitialPolicy.Digest(JsonSerializer.Serialize(new
        {Domain=Id,Name=name,Appearance=appearance,Gender=gender,Policy=policy,Version=version,Identity=identity}));
    internal static string ManifestHash(Quest293BirthManifest marker)=>
        AdventureInitialPolicy.Digest(JsonSerializer.Serialize(marker,BusinessStore.Json));

    // Invoked only on the new unpublished pair before the single creation write.
    // No load, selection, read or first-quest path is allowed to call this.
    internal static void BindFresh(StoredAdventurePlayer player,StoredAdventureCreation receipt,
        OrdinaryQuest293Identity identity,string fixedSourceSha256)
    {
        if(!Known(identity,fixedSourceSha256)||player.Quest293Birth is not null||receipt.Quest293Birth is not null||
            player.RestCreation is not null||receipt.RestCreation is not null||player.Quest293 is not null||
            player.CharacterId==0||player.CharacterGeneration!=1||player.Revision!=1||
            !AdventureInitialPolicy.ProfileValid(player)||player.Gender!="male"||
            player.CreatedUtc.Offset!=TimeSpan.Zero||player.CreatedUtc<DateTimeOffset.UnixEpoch||
            receipt.CharacterId!=player.CharacterId||receipt.CharacterGeneration!=player.CharacterGeneration||
            receipt.PolicyId!=player.PolicyId||receipt.PolicySha256!=player.PolicySha256||receipt.CreatedUtc!=player.CreatedUtc||
            receipt.AppearanceId!=player.AppearanceId||receipt.Gender!=player.Gender||
            !BusinessStore.AccountNameValid(receipt.Account)||!AdventureInitialPolicy.HashValid(receipt.NonceSha256)||
            receipt.RequestSha256!=RequestDigest(receipt.Name,receipt.AppearanceId,receipt.Gender,player.PolicyId,player.PolicyVersion,identity)||
            player.Tasks.GetValueOrDefault(3360)!=0)
            throw new InvalidDataException("quest293_creation_pair");
        var marker=new Quest293BirthManifest(identity,receipt.Account,receipt.NonceSha256,receipt.RequestSha256,
            player.CharacterId,player.CharacterGeneration,player.PolicyId,player.PolicySha256,player.CreatedUtc);
        player.Quest293Birth=marker;receipt.Quest293Birth=marker;
    }

    internal static bool PairValid(StoredAdventurePlayer player,StoredAdventureCreation receipt,string fixedSourceSha256)
    {
        if(player.HeadgearFocusBirth is not null || receipt.HeadgearFocusBirth is not null)
            return Jianxia2.BusinessHost.HeadgearFocus.HeadgearBirthPolicy.QuestProjectionValid(player,receipt,fixedSourceSha256);
        var marker=player.Quest293Birth;
        if(marker is null)return receipt.Quest293Birth is null&&player.Quest293 is null;
        return player.Gender=="male"&&player.CharacterGeneration==1&&
            marker==receipt.Quest293Birth&&Known(marker.Identity,fixedSourceSha256)&&
            player.RestCreation is null&&receipt.RestCreation is null&&
            marker.Account==receipt.Account&&marker.NonceSha256==receipt.NonceSha256&&marker.RequestSha256==receipt.RequestSha256&&
            marker.CharacterId==player.CharacterId&&marker.CharacterId==receipt.CharacterId&&
            marker.Generation==player.CharacterGeneration&&marker.Generation==receipt.CharacterGeneration&&
            marker.CreationPolicy==player.PolicyId&&marker.CreationSha256==player.PolicySha256&&marker.CreatedUtc==player.CreatedUtc&&
            receipt.RequestSha256==RequestDigest(receipt.Name,receipt.AppearanceId,receipt.Gender,player.PolicyId,player.PolicyVersion,marker.Identity);
    }
}
