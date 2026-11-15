using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryBandageUse;
internal sealed class StoredBandageUses
{
 [JsonRequired] public int Version{get;set;}=OrdinaryBandageUseContract.Version;
 [JsonRequired] public string Policy{get;set;}=OrdinaryBandageUseContract.Policy;
 [JsonRequired] public List<BandageUseReceipt> Receipts{get;set;}=[];
}
internal sealed record BandageUseReceipt(
 string RequestId,string RequestSha256,OrdinaryBandageUseCommand Command,
 StoredAdventureItem Consumed,string CraftRequestId,long AcceptedUnixMs,int HpAfter,int Restored);
