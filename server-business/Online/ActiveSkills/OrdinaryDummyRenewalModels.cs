using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;
// Nullable on the owner: ordinary teaching and its existing snapshot bytes are unchanged until explicit renewal.
internal sealed class StoredOrdinaryDummyRenewals
{
    [JsonRequired] public int Version{get;set;}=1;
    [JsonRequired] public string PolicyId{get;set;}="new-ordinary-dummy-renewal-v1";
    [JsonRequired] public List<StoredOrdinaryDummyRenewal> Receipts{get;set;}=[];
}
internal sealed class StoredOrdinaryDummyRenewal
{
    [JsonRequired] public string RequestId{get;set;}="";
    [JsonRequired] public string RequestSha256{get;set;}="";
    [JsonRequired] public OrdinaryDummyRenewalRequest Intent{get;set;}=null!;
    [JsonRequired] public uint CharacterId{get;set;}
    [JsonRequired] public int CharacterGeneration{get;set;}
    [JsonRequired] public string CreationSha256{get;set;}="";
    [JsonRequired] public long AcceptedUnixMs{get;set;}
    [JsonRequired] public AdventurePosition Position{get;set;}
    // Generation after is exactly Intent.TargetGeneration+1. HP before is replay-proven zero;
    // HP after is the existing profile maximum. No resource delta or event rewrite is permitted.
}
