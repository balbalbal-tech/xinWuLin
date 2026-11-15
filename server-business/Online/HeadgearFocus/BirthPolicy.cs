using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.Quest293Transactions;
namespace Jianxia2.BusinessHost.HeadgearFocus;

internal static class HeadgearBirthPolicy
{
    internal static string RequestDigest(string name,uint appearance,string gender,string policy,int version,OrdinaryHeadgearFocusIntent intent)=>
        AdventureInitialPolicy.Digest(JsonSerializer.Serialize(new {Domain=OrdinaryHeadgearFocusDefinitions.Policy,Name=name,
            Appearance=appearance,Gender=gender,Policy=policy,Version=version,Intent=intent}));
    internal static string ManifestHash(HeadgearBirthManifest marker)=>AdventureInitialPolicy.Digest(JsonSerializer.Serialize(marker,BusinessStore.Json));
    private static Quest293BirthManifest Projection(HeadgearBirthManifest m)=>new(m.Intent.Quest293!,m.Account,m.NonceSha256,
        m.RequestSha256,m.CharacterId,m.Generation,m.CreationPolicy,m.CreationSha256,m.CreatedUtc);
    // Only the NEW unpublished creation pair calls this before its single durable write.
    internal static void BindFresh(StoredAdventurePlayer player,StoredAdventureCreation receipt,OrdinaryHeadgearFocusIntent intent)
    {
        if(!OrdinaryHeadgearFocusDefinitions.Known(intent)||player.HeadgearFocusBirth is not null||receipt.HeadgearFocusBirth is not null||
            player.HeadgearFocus is not null||player.RestCreation is not null||receipt.RestCreation is not null||
            player.Quest293Birth is not null||receipt.Quest293Birth is not null||player.Quest293 is not null||
            player.CharacterId==0||player.CharacterGeneration!=1||player.Revision!=1||player.AppearanceId!=1011||player.Gender!="male"||
            !AdventureInitialPolicy.ProfileValid(player)||player.CreatedUtc.Offset!=TimeSpan.Zero||player.CreatedUtc<DateTimeOffset.UnixEpoch||
            player.Tasks.GetValueOrDefault(3360)!=0||receipt.CharacterId!=player.CharacterId||receipt.CharacterGeneration!=1||
            receipt.AppearanceId!=player.AppearanceId||receipt.Gender!=player.Gender||receipt.PolicyId!=player.PolicyId||
            receipt.PolicySha256!=player.PolicySha256||receipt.CreatedUtc!=player.CreatedUtc||
            !BusinessStore.AccountNameValid(receipt.Account)||!AdventureInitialPolicy.HashValid(receipt.NonceSha256)||
            receipt.RequestSha256!=RequestDigest(receipt.Name,receipt.AppearanceId,receipt.Gender,player.PolicyId,player.PolicyVersion,intent))
            throw new InvalidDataException("headgear_creation_pair");
        var marker=new HeadgearBirthManifest(intent,receipt.Account,receipt.NonceSha256,receipt.RequestSha256,player.CharacterId,
            player.CharacterGeneration,player.PolicyId,player.PolicySha256,player.CreatedUtc);
        player.HeadgearFocusBirth=marker;receipt.HeadgearFocusBirth=marker;
        if(intent.Quest293 is not null) {var projection=Projection(marker);player.Quest293Birth=projection;receipt.Quest293Birth=projection;}
    }
    // No call to Quest293BirthPolicy.PairValid: this is the base finite-set check, never recursive.
    internal static bool PairValid(StoredAdventurePlayer player,StoredAdventureCreation receipt)
    {
        var m=player.HeadgearFocusBirth;
        if(m is null)return receipt.HeadgearFocusBirth is null&&player.HeadgearFocus is null;
        if(m!=receipt.HeadgearFocusBirth||!OrdinaryHeadgearFocusDefinitions.Known(m.Intent)||
            player.AppearanceId!=1011||player.Gender!="male"||player.CharacterGeneration!=1||!AdventureInitialPolicy.ProfileValid(player)||
            player.RestCreation is not null||receipt.RestCreation is not null||
            !BusinessStore.AccountNameValid(m.Account)||!AdventureInitialPolicy.HashValid(m.NonceSha256)||
            m.Account!=receipt.Account||m.NonceSha256!=receipt.NonceSha256||m.RequestSha256!=receipt.RequestSha256||
            m.CharacterId!=player.CharacterId||m.CharacterId!=receipt.CharacterId||m.Generation!=player.CharacterGeneration||m.Generation!=receipt.CharacterGeneration||
            receipt.AppearanceId!=player.AppearanceId||receipt.Gender!=player.Gender||receipt.PolicyId!=player.PolicyId||receipt.PolicySha256!=player.PolicySha256||
            m.CreationPolicy!=player.PolicyId||m.CreationSha256!=player.PolicySha256||m.CreatedUtc!=player.CreatedUtc||m.CreatedUtc!=receipt.CreatedUtc||
            m.CreatedUtc.Offset!=TimeSpan.Zero||m.CreatedUtc<DateTimeOffset.UnixEpoch||
            m.RequestSha256!=RequestDigest(receipt.Name,receipt.AppearanceId,receipt.Gender,player.PolicyId,player.PolicyVersion,m.Intent))return false;
        return m.Intent.Quest293 is null ? player.Quest293Birth is null&&receipt.Quest293Birth is null&&player.Quest293 is null :
            player.Quest293Birth==Projection(m)&&receipt.Quest293Birth==Projection(m);
    }
    internal static bool QuestProjectionValid(StoredAdventurePlayer player,StoredAdventureCreation receipt,string sourceSha256)=>
        PairValid(player,receipt)&&player.HeadgearFocusBirth is{} m&&
        (m.Intent.Quest293 is null ? player.Quest293Birth is null&&receipt.Quest293Birth is null&&player.Quest293 is null :
            Quest293BirthPolicy.Known(m.Intent.Quest293,sourceSha256)&&player.Quest293Birth==Projection(m)&&receipt.Quest293Birth==Projection(m));
    internal static bool Authorised(OnlineState state,StoredAdventurePlayer player)
    {
        var m=player.HeadgearFocusBirth;
        return m is not null&&state.Characters.TryGetValue(player.CharacterId,out var owner)&&owner.Account==m.Account&&
            state.AdventureCreations.TryGetValue(AdventureInitialPolicy.CreationKey(owner.Account,m.NonceSha256),out var receipt)&&
            receipt.CharacterId==player.CharacterId&&receipt.Name==owner.Name&&PairValid(player,receipt);
    }
}
